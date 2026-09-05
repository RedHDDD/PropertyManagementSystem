using System.Data;
using PropertyManagement.DataAccess;

namespace PropertyManagement.Business
{
    public class CityLogic
    {
        public enum enMode
        {
            AddNew,
            Update,
        }

        public enMode Mode { get; private set; }

        public int CityID { get; private set; }
        public string CityNameAr { get; set; }
        public string CityNameEn { get; set; }

        public CityLogic()
        {
            CityID = -1;
            CityNameAr = string.Empty;
            CityNameEn = string.Empty;
            Mode = enMode.AddNew;
        }

        private CityLogic(int CityID, string CityNameAr, string CityNameEn)
        {
            this.CityID = CityID;
            this.CityNameAr = CityNameAr;
            this.CityNameEn = CityNameEn;
            Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            CityID = CityData.AddCity(CityNameAr, CityNameEn);

            return CityID != -1;
        }

        private bool _Update()
        {
            return CityData.UpdateCity(CityNameAr, CityNameEn, CityID);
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

        public static CityLogic Find(int CityID)
        {
            string CityNameAr = string.Empty;
            string CityNameEn = string.Empty;

            if (CityData.GetCityByID(CityID, ref CityNameAr, ref CityNameEn))
            {
                return new CityLogic(CityID, CityNameAr, CityNameEn);
            }

            return null;
        }

        public static bool DeleteCity(int CityID)
        {
            return CityData.DeleteCity(CityID);
        }

        public static DataTable GetAllCities()
        {
            return CityData.GetAllCities();
        }

        public static bool IsCityExists(int CityID)
        {
            return CityData.IsCityExists(CityID);
        }
    }
}
