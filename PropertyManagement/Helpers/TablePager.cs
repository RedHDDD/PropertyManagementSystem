using System;
using System.Data;
using System.Linq;

namespace PropertyManagement
{
    public class TablePager
    {
        private readonly AntdUI.Table _table;
        private readonly AntdUI.Pagination _pagination;
        private readonly AntdUI.Label _label;

        private DataTable _data;

        private readonly int _pageSize;

        public TablePager(
            AntdUI.Table table,
            AntdUI.Pagination pagination,
            AntdUI.Label label,
            int pageSize = 6
        )
        {
            _table = table;
            _pagination = pagination;
            _label = label;
            _pageSize = pageSize;

            _pagination.PageSize = pageSize;

            _pagination.ValueChanged += (s, e) =>
            {
                LoadPage(_pagination.Current);
            };
        }

        public void SetData(DataTable data)
        {
            _data = data;

            _pagination.Total = data.Rows.Count;
            _pagination.Current = 1;

            LoadPage(1);
        }

        private void LoadPage(int pageNumber)
        {
            if (_data == null)
                return;

            int totalRecords = _data.Rows.Count;

            int skip = (pageNumber - 1) * _pageSize;

            DataTable pageData = _data.Clone();

            foreach (DataRow row in _data.AsEnumerable().Skip(skip).Take(_pageSize))
            {
                pageData.ImportRow(row);
            }

            _table.DataSource = pageData;

            UpdateLabel(pageNumber, totalRecords);
        }

        private void UpdateLabel(int pageNumber, int totalRecords)
        {
            if (totalRecords == 0)
            {
                _label.Text = "Showing 0 records";
                return;
            }

            int from = ((pageNumber - 1) * _pageSize) + 1;
            int to = Math.Min(pageNumber * _pageSize, totalRecords);

            _label.Text = $"Showing {from}-{to} of {totalRecords} records";
        }
    }
}
