using System;
using System.Data;
using System.Linq;

namespace PropertyManagement.Helpers
{
    //how to use

    //private void SearchOwners(string searchText)
    //{
    //    string[] columns = { "Owner ID", "First Name", "Middle Name", "Last Name", "Phone Number" };

    //    DataTable filteredTable = DataTableSearcher.Search(_ownersData, searchText, columns);

    //    _pager.SetData(filteredTable);
    //}
    public static class DataTableSearcher
    {
        public static DataTable Search(
            DataTable sourceTable,
            string searchText,
            string[] searchColumns
        )
        {
            if (sourceTable == null)
                return null;

            searchText = searchText?.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
                return sourceTable;

            var filteredRows = sourceTable
                .AsEnumerable()
                .Where(row =>
                    searchColumns.Any(col =>
                        sourceTable.Columns.Contains(col) && Contains(row[col], searchText)
                    )
                );

            return filteredRows.Any() ? filteredRows.CopyToDataTable() : sourceTable.Clone();
        }

        private static bool Contains(object cellValue, string searchText)
        {
            if (cellValue == null || cellValue == DBNull.Value)
                return false;

            return cellValue.ToString().IndexOf(searchText, StringComparison.OrdinalIgnoreCase)
                >= 0;
        }
    }
}
