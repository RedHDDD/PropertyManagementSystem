using System.Data;
using PropertyManagement.DataAccess;

namespace PropertyManagement.Business
{
    public class CountryLogic
    {
        public enum enMode
        {
            AddNew,
            Update,
        }

        public enMode Mode { get; private set; }

        public int CountryID { get; private set; }
        public string CountryCode { get; set; }
        public string CountryNameAr { get; set; }
        public string CountryNameEn { get; set; }

        public CountryLogic()
        {
            CountryID = -1;
            CountryCode = string.Empty;
            CountryNameAr = string.Empty;
            CountryNameEn = string.Empty;
            Mode = enMode.AddNew;
        }

        private CountryLogic(
            int CountryID,
            string CountryCode,
            string CountryNameAr,
            string CountryNameEn
        )
        {
            this.CountryID = CountryID;
            this.CountryCode = CountryCode;
            this.CountryNameAr = CountryNameAr;
            this.CountryNameEn = CountryNameEn;
            Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            CountryID = CountryData.AddCountry(CountryCode, CountryNameAr, CountryNameEn);

            return CountryID != -1;
        }

        private bool _Update()
        {
            return CountryData.UpdateCountry(CountryCode, CountryNameAr, CountryNameEn, CountryID);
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

        public static CountryLogic Find(int CountryID)
        {
            string CountryCode = string.Empty;
            string CountryNameAr = string.Empty;
            string CountryNameEn = string.Empty;

            if (
                CountryData.GetCountryByID(
                    CountryID,
                    ref CountryCode,
                    ref CountryNameAr,
                    ref CountryNameEn
                )
            )
            {
                return new CountryLogic(CountryID, CountryCode, CountryNameAr, CountryNameEn);
            }

            return null;
        }

        public static bool DeleteCountry(int CountryID)
        {
            return CountryData.DeleteCountry(CountryID);
        }

        public static DataTable GetAllCountries()
        {
            return CountryData.GetAllCountries();
        }

        public static bool IsCountryExists(int CountryID)
        {
            return CountryData.IsCountryExists(CountryID);
        }
    }
}
