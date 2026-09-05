using System.Data;
using PropertyManagement.DataAccess;

namespace PropertyManagement.Business
{
    public class FeatureLogic
    {
        public enum enMode
        {
            AddNew,
            Update,
        }

        public enMode Mode { get; private set; }

        public int FeatureID { get; private set; }
        public string FeatureNameAr { get; set; }
        public string FeatureNameEn { get; set; }

        public FeatureLogic()
        {
            FeatureID = -1;
            FeatureNameAr = string.Empty;
            FeatureNameEn = string.Empty;
            Mode = enMode.AddNew;
        }

        private FeatureLogic(int FeatureID, string FeatureNameAr, string FeatureNameEn)
        {
            this.FeatureID = FeatureID;
            this.FeatureNameAr = FeatureNameAr;
            this.FeatureNameEn = FeatureNameEn;
            Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            FeatureID = FeatureData.AddFeature(FeatureNameAr, FeatureNameEn);

            return FeatureID != -1;
        }

        private bool _Update()
        {
            return FeatureData.UpdateFeature(FeatureNameAr, FeatureNameEn, FeatureID);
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

        public static FeatureLogic Find(int FeatureID)
        {
            string FeatureNameAr = string.Empty;
            string FeatureNameEn = string.Empty;

            if (FeatureData.GetFeatureByID(FeatureID, ref FeatureNameAr, ref FeatureNameEn))
            {
                return new FeatureLogic(FeatureID, FeatureNameAr, FeatureNameEn);
            }

            return null;
        }

        public static bool DeleteFeature(int FeatureID)
        {
            return FeatureData.DeleteFeature(FeatureID);
        }

        public static DataTable GetAllFeatures()
        {
            return FeatureData.GetAllFeatures();
        }

        public static bool IsFeatureExists(int FeatureID)
        {
            return FeatureData.IsFeatureExists(FeatureID);
        }
    }
}
