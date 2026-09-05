using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using AntdUI;
using PropertyManagement.Business;
using PropertyManagement.Helpers;

namespace PropertyManagement.UserControlsForms
{
    public partial class ucProperties : UserControl, IRefreshable
    {
        // =========================
        // Event Args
        // =========================

        public class PropertyEventArgs : EventArgs
        {
            public int? PropertyID { get; }
            public PropertyLogic.enMode Mode { get; }

            public PropertyEventArgs(int propertyID)
            {
                PropertyID = propertyID;
                Mode = PropertyLogic.enMode.Update;
            }

            public PropertyEventArgs()
            {
                PropertyID = null;
                Mode = PropertyLogic.enMode.AddNew;
            }
        }

        public class PropertyIdEventArgs : EventArgs
        {
            public int PropertyID { get; }

            public PropertyIdEventArgs(int propertyID)
            {
                PropertyID = propertyID;
            }
        }

        // =========================
        // Events
        // =========================

        public event EventHandler<PropertyIdEventArgs> ShowPropertyCardRequested;
        public event EventHandler<PropertyEventArgs> AddEditPropertyRequested;

        // =========================
        // Fields
        // =========================

        private readonly TablePager _pager;

        private DataTable _propertiesData;

        private bool _isPreparingFilters;

        // =========================
        // Constructor
        // =========================

        public ucProperties()
        {
            InitializeComponent();

            _pager = new TablePager(table1, pagination1, lblRecord, 8);

            table1.Columns = new ColumnCollection
            {
                new Column("PropertyID", "Property ID"),
                new Column("Title", "Title"),
                new Column("CategoryName", "Category"),
                new Column("CityName", "City"),
                new Column("DistrictName", "District"),
                new Column("Address", "Address"),
                new Column("OwnerName", "Owner"),
                new Column("CreatedByName", "Created By"),
            };

            // Explicit event wiring
            btnAdd.Click += btnAdd_Click;
            btnReset.Click += btnReset_Click;

            txtSearch.TextChanged += txtSearch_TextChanged;

            selectMultipleCategories.SelectedValueChanged += Filters_SelectedValueChanged;

            selectMultipleCities.SelectedValueChanged += Filters_SelectedValueChanged;

            selectMultipleDistricts.SelectedValueChanged += Filters_SelectedValueChanged;

            table1.CellClick += table1_CellClick;
        }

        // =========================
        // Load / Refresh
        // =========================

        public void RefreshData()
        {
            DataTable propertiesTable = PropertyLogic.GetAllProperties();

            if (propertiesTable == null)
            {
                _propertiesData = null;

                _pager.SetData(new DataTable());

                return;
            }

            _propertiesData = propertiesTable;

            PrepareFilters();

            ApplyFilters();
        }

        private void ucProperties_Load(object sender, EventArgs e) { }

        // =========================
        // Filters Data
        // =========================

        private void PrepareFilters()
        {
            if (_propertiesData == null)
                return;

            _isPreparingFilters = true;

            try
            {
                selectMultipleCategories.ClearSelect();
                selectMultipleCities.ClearSelect();
                selectMultipleDistricts.ClearSelect();

                FillCategoryFilter();
                FillCityFilter();
                FillDistrictFilter();
            }
            finally
            {
                _isPreparingFilters = false;
            }
        }

        private void FillCategoryFilter()
        {
            selectMultipleCategories.Items.Clear();

            var categories = _propertiesData
                .AsEnumerable()
                .Where(row =>
                    row["CategoryID"] != DBNull.Value && row["CategoryName"] != DBNull.Value
                )
                .Select(row => new
                {
                    ID = Convert.ToInt32(row["CategoryID"]),

                    Name = Convert.ToString(row["CategoryName"]),
                })
                .Distinct()
                .OrderBy(item => item.Name);

            foreach (var category in categories)
            {
                selectMultipleCategories.Items.Add(
                    new SelectItem(1, null, category.Name, category.ID)
                );
            }
        }

        private void FillCityFilter()
        {
            selectMultipleCities.Items.Clear();

            var cities = _propertiesData
                .AsEnumerable()
                .Where(row => row["CityID"] != DBNull.Value && row["CityName"] != DBNull.Value)
                .Select(row => new
                {
                    ID = Convert.ToInt32(row["CityID"]),

                    Name = Convert.ToString(row["CityName"]),
                })
                .Distinct()
                .OrderBy(item => item.Name);

            foreach (var city in cities)
            {
                selectMultipleCities.Items.Add(new SelectItem(1, null, city.Name, city.ID));
            }
        }

        private void FillDistrictFilter()
        {
            selectMultipleDistricts.Items.Clear();

            var districts = _propertiesData
                .AsEnumerable()
                .Where(row =>
                    row["DistrictID"] != DBNull.Value && row["DistrictName"] != DBNull.Value
                )
                .Select(row => new
                {
                    ID = Convert.ToInt32(row["DistrictID"]),

                    Name = Convert.ToString(row["DistrictName"]),
                })
                .Distinct()
                .OrderBy(item => item.Name);

            foreach (var district in districts)
            {
                selectMultipleDistricts.Items.Add(
                    new SelectItem(1, null, district.Name, district.ID)
                );
            }
        }

        // =========================
        // Search / Filters
        // =========================

        private void ApplyFilters()
        {
            if (_isPreparingFilters || _propertiesData == null)
            {
                return;
            }

            IEnumerable<DataRow> rows = _propertiesData.AsEnumerable();

            string searchText = txtSearch.Text.Trim();

            // Search
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                rows = rows.Where(row =>
                    ContainsText(row["PropertyID"], searchText)
                    || ContainsText(row["Title"], searchText)
                    || ContainsText(row["OwnershipDocumentNumber"], searchText)
                    || ContainsText(row["Address"], searchText)
                    || ContainsText(row["OwnerName"], searchText)
                );
            }

            // Category Filter
            int[] categoryIDs = GetSelectedIDs(selectMultipleCategories);

            if (categoryIDs.Length > 0)
            {
                rows = rows.Where(row => categoryIDs.Contains(Convert.ToInt32(row["CategoryID"])));
            }

            // City Filter
            int[] cityIDs = GetSelectedIDs(selectMultipleCities);

            if (cityIDs.Length > 0)
            {
                rows = rows.Where(row => cityIDs.Contains(Convert.ToInt32(row["CityID"])));
            }

            // District Filter
            int[] districtIDs = GetSelectedIDs(selectMultipleDistricts);

            if (districtIDs.Length > 0)
            {
                rows = rows.Where(row => districtIDs.Contains(Convert.ToInt32(row["DistrictID"])));
            }

            DataTable filteredTable = _propertiesData.Clone();

            foreach (DataRow row in rows)
            {
                filteredTable.ImportRow(row);
            }

            _pager.SetData(filteredTable);
        }

        private int[] GetSelectedIDs(SelectMultiple select)
        {
            if (select.SelectedValue == null || select.SelectedValue.Length == 0)
            {
                return new int[0];
            }

            return select
                .SelectedValue.Where(value => value != null)
                .Select(Convert.ToInt32)
                .ToArray();
        }

        private bool ContainsText(object value, string searchText)
        {
            if (value == null || value == DBNull.Value)
            {
                return false;
            }

            return Convert.ToString(value).IndexOf(searchText, StringComparison.OrdinalIgnoreCase)
                >= 0;
        }

        // =========================
        // Context Menu
        // =========================

        private void ShowPropertyContextMenu(int propertyID)
        {
            TableContextMenu.Show(
                table1,
                onView: () =>
                {
                    ShowPropertyCardRequested?.Invoke(this, new PropertyIdEventArgs(propertyID));
                },
                onEdit: () =>
                {
                    AddEditPropertyRequested?.Invoke(this, new PropertyEventArgs(propertyID));
                },
                onDelete: () =>
                {
                    if (
                        MessageBox.Show(
                            $"Are you sure you want to delete property with ID {propertyID} ?",
                            "Confirm",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning
                        ) != DialogResult.Yes
                    )
                    {
                        return;
                    }

                    if (PropertyLogic.DeleteProperty(propertyID))
                    {
                        MessageBox.Show(
                            "Property Deleted Successfully.",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        RefreshData();
                    }
                    else
                    {
                        MessageBox.Show(
                            "The property could not be deleted because something went wrong.",
                            "Delete Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            );
        }

        // =========================
        // Buttons
        // =========================

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddEditPropertyRequested?.Invoke(this, new PropertyEventArgs());
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetFilters();
        }

        private void ResetFilters()
        {
            _isPreparingFilters = true;

            try
            {
                txtSearch.Clear();

                selectMultipleCategories.ClearSelect();
                selectMultipleCities.ClearSelect();
                selectMultipleDistricts.ClearSelect();
            }
            finally
            {
                _isPreparingFilters = false;
            }

            ApplyFilters();
        }

        // =========================
        // Table
        // =========================

        private void table1_CellClick(object sender, TableClickEventArgs e)
        {
            if (!(e.Record is DataRow row))
                return;

            int propertyID = Convert.ToInt32(row["PropertyID"]);

            if (e.Button == MouseButtons.Left)
            {
                ShowPropertyCardRequested?.Invoke(this, new PropertyIdEventArgs(propertyID));
            }
            else if (e.Button == MouseButtons.Right)
            {
                ShowPropertyContextMenu(propertyID);
            }
        }

        // =========================
        // Filter Events
        // =========================

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void Filters_SelectedValueChanged(object sender, ObjectsEventArgs e)
        {
            ApplyFilters();
        }
    }
}
