using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using PropertyManagement.Business;
using PropertyManagement.Helpers;

namespace PropertyManagement.UserControlsForms.Property_
{
    public partial class ucUnits : UserControl, IRefreshable
    {
        public class UnitEventArgs : EventArgs
        {
            public int UnitID { get; }
            public enUnitType UnitType { get; }

            public UnitEventArgs(int unitID, enUnitType unitType)
            {
                UnitID = unitID;
                UnitType = unitType;
            }
        }

        public event EventHandler<UnitEventArgs> ShowUnitRequested;
        public event EventHandler<UnitEventArgs> EditUnitRequested;

        public enum enUnitType
        {
            Residential,
            Commercial,
        }

        public event EventHandler BackToPropertyRequested;
        private readonly int _propertyID;
        private readonly enUnitType _unitType;

        private DataTable _unitsData;
        private readonly TablePager _pager;

        public ucUnits(int propertyID, enUnitType unitType)
        {
            InitializeComponent();

            _propertyID = propertyID;
            _unitType = unitType;

            _pager = new TablePager(table1, pagination1, lblRecord, 6);

            ConfigurePage();

            txtSearch.TextChanged += txtSearch_TextChanged;
            btnReset.Click += btnReset_Click;
        }

        // =========================
        // Page
        // =========================

        private void PrepareTable(DataTable unitsTable)
        {
            if (!unitsTable.Columns.Contains("StatusDisplay"))
            {
                unitsTable.Columns.Add("StatusDisplay", typeof(object));
            }

            foreach (DataRow row in unitsTable.Rows)
            {
                bool isActive = Convert.ToBoolean(row["IsActive"]);

                row["StatusDisplay"] = new AntdUI.CellTag
                {
                    Text = isActive ? "Active" : "Inactive",

                    Type = isActive ? AntdUI.TTypeMini.Success : AntdUI.TTypeMini.Error,
                };
            }
        }

        private void ConfigurePage()
        {
            if (_unitType == enUnitType.Residential)
            {
                lblTitle.Text = "Residential Units";
                Tag = "Residential Units";

                table1.Columns = new AntdUI.ColumnCollection
                {
                    new AntdUI.Column("Unit ID", "Unit ID"),
                    new AntdUI.Column("Title", "Title"),
                    new AntdUI.Column("Floor", "Floor"),
                    new AntdUI.Column("Rooms", "Rooms"),
                    new AntdUI.Column("Bathrooms", "Bathrooms"),
                    new AntdUI.Column("Area (m²)", "Area (m²)"),
                    new AntdUI.Column("StatusDisplay", "Status"),
                };
            }
            else
            {
                lblTitle.Text = "Commercial Units";
                Tag = "Commercial Units";

                table1.Columns = new AntdUI.ColumnCollection
                {
                    new AntdUI.Column("Unit ID", "Unit ID"),
                    new AntdUI.Column("Title", "Title"),
                    new AntdUI.Column("Floor", "Floor"),
                    new AntdUI.Column("Openings", "Openings"),
                    new AntdUI.Column("Area (m²)", "Area (m²)"),
                    new AntdUI.Column("Ceiling Height", "Ceiling Height"),
                    new AntdUI.Column("StatusDisplay", "Status"),
                };
            }
        }

        // =========================
        // Load / Refresh
        // =========================

        public void RefreshData()
        {
            DataTable dt;
            if (_unitType == enUnitType.Residential)
            {
                dt = ResidentialPropertyDetailLogic.GetResidentialPropertyDetailsByPropertyID(
                    _propertyID
                );
            }
            else
            {
                dt = CommercialPropertyDetailLogic.GetCommercialPropertyDetailsByPropertyID(
                    _propertyID
                );
            }

            if (dt == null)
                return;

            PrepareTable(dt);
            _unitsData = dt;

            _pager.SetData(_unitsData);
        }

        // =========================
        // Search
        // =========================

        private void ApplySearch()
        {
            if (_unitsData == null)
                return;

            string searchText = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                _pager.SetData(_unitsData);
                return;
            }

            var rows = _unitsData
                .AsEnumerable()
                .Where(row =>
                    row["Unit ID"].ToString().Contains(searchText)
                    || row["Title"]
                        .ToString()
                        .IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
                );

            DataTable filteredTable;

            if (rows.Any())
                filteredTable = rows.CopyToDataTable();
            else
                filteredTable = _unitsData.Clone();

            _pager.SetData(filteredTable);
        }

        // =========================
        // Context Menu
        // =========================

        private void ShowUnitContextMenu(int unitID)
        {
            TableContextMenu.Show(
                table1,
                onView: () =>
                {
                    ShowUnitRequested?.Invoke(this, new UnitEventArgs(unitID, _unitType));
                },
                onEdit: () =>
                {
                    EditUnitRequested?.Invoke(this, new UnitEventArgs(unitID, _unitType));
                },
                onDelete: () =>
                {
                    string unitTypeName =
                        _unitType == enUnitType.Residential ? "residential" : "commercial";

                    if (
                        MessageBox.Show(
                            $"Are you sure you want to delete {unitTypeName} unit with ID {unitID}?",
                            "Confirm Delete",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning
                        ) != DialogResult.Yes
                    )
                    {
                        return;
                    }

                    bool deleted;

                    if (_unitType == enUnitType.Residential)
                    {
                        deleted = ResidentialPropertyDetailLogic.DeleteResidentialPropertyDetail(
                            unitID
                        );
                    }
                    else
                    {
                        deleted = CommercialPropertyDetailLogic.DeleteCommercialPropertyDetail(
                            unitID
                        );
                    }

                    if (!deleted)
                    {
                        MessageBox.Show(
                            "The unit could not be deleted.",
                            "Delete Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );

                        return;
                    }

                    MessageBox.Show(
                        "Unit Deleted Successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    RefreshData();
                }
            );
        }

        // =========================
        // Events
        // =========================

        private void table1_CellClick(object sender, AntdUI.TableClickEventArgs e)
        {
            if (!(e.Record is DataRow row))
                return;

            int unitID = Convert.ToInt32(row["Unit ID"]);

            if (e.Button == MouseButtons.Left)
            {
                ShowUnitRequested?.Invoke(this, new UnitEventArgs(unitID, _unitType));
            }
            else if (e.Button == MouseButtons.Right)
            {
                ShowUnitContextMenu(unitID);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearch();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;

            if (_unitsData != null)
                _pager.SetData(_unitsData);
        }

        private void ucUnits_Load(object sender, EventArgs e) { }

        private void btnBack_Click(object sender, EventArgs e)
        {
            BackToPropertyRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
