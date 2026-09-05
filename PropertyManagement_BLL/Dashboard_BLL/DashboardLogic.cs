using System.Data;
using PropertyManagement_DAL.Dashboard_DAL;

namespace PropertyManagement_BLL.Dashboard_BLL
{
    public class DashboardLogic
    {
        public static DataSet GetDashboardData()
        {
            return DashboardData.GetDashboardData();
        }
    }
}
