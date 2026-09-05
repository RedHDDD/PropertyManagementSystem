using System.Data;
using PropertyManagement.DataAccess;

namespace PropertyManagement.Business
{
    public class DistrictLogic
    {
        public enum enMode
        {
            AddNew,
            Update,
        }

        public enMode Mode { get; private set; }

        public int DistrictID { get; private set; }
        public int CityID { get; set; }
        public string DistrictNameAr { get; set; }
        public string DistrictNameEn { get; set; }

        public DistrictLogic()
        {
            DistrictID = -1;
            CityID = -1;
            DistrictNameAr = string.Empty;
            DistrictNameEn = string.Empty;
            Mode = enMode.AddNew;
        }

        private DistrictLogic(
            int DistrictID,
            int CityID,
            string DistrictNameAr,
            string DistrictNameEn
        )
        {
            this.DistrictID = DistrictID;
            this.CityID = CityID;
            this.DistrictNameAr = DistrictNameAr;
            this.DistrictNameEn = DistrictNameEn;
            Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            DistrictID = DistrictData.AddDistrict(CityID, DistrictNameAr, DistrictNameEn);

            return DistrictID != -1;
        }

        private bool _Update()
        {
            return DistrictData.UpdateDistrict(CityID, DistrictNameAr, DistrictNameEn, DistrictID);
        }

        private bool _Validate()
        {
            return true;
        }

        public bool Save()
        {
            if (!_Validate())
                return false;

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _Update();
            }

            return false;
        }

        public static DistrictLogic Find(int DistrictID)
        {
            int CityID = -1;
            string DistrictNameAr = string.Empty;
            string DistrictNameEn = string.Empty;

            if (
                DistrictData.GetDistrictByID(
                    DistrictID,
                    ref CityID,
                    ref DistrictNameAr,
                    ref DistrictNameEn
                )
            )
            {
                return new DistrictLogic(DistrictID, CityID, DistrictNameAr, DistrictNameEn);
            }

            return null;
        }

        public static bool DeleteDistrict(int DistrictID)
        {
            return DistrictData.DeleteDistrict(DistrictID);
        }

        public static DataTable GetAllDistricts()
        {
            return DistrictData.GetAllDistricts();
        }

        public static bool IsDistrictExists(int DistrictID)
        {
            return DistrictData.IsDistrictExists(DistrictID);
        }
    }
}
