using System.Collections.Generic;
using System.Data;
using PropertyManagement.DataAccess;

namespace PropertyManagement.Business
{
    public class UnitFeatureLogic
    {
        public enum enMode
        {
            AddNew,
            Update,
        }

        public enMode Mode { get; private set; }

        public int UnitFeatureID { get; private set; }
        public int? ResidentialPropertyID { get; set; }
        public int? CommercialPropertyID { get; set; }
        public int FeatureID { get; set; }

        public UnitFeatureLogic()
        {
            UnitFeatureID = -1;
            ResidentialPropertyID = null;
            CommercialPropertyID = null;
            FeatureID = -1;
            Mode = enMode.AddNew;
        }

        private UnitFeatureLogic(
            int UnitFeatureID,
            int? ResidentialPropertyID,
            int? CommercialPropertyID,
            int FeatureID
        )
        {
            this.UnitFeatureID = UnitFeatureID;
            this.ResidentialPropertyID = ResidentialPropertyID;
            this.CommercialPropertyID = CommercialPropertyID;
            this.FeatureID = FeatureID;
            Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            UnitFeatureID = UnitFeatureData.AddUnitFeature(
                ResidentialPropertyID,
                CommercialPropertyID,
                FeatureID
            );

            return UnitFeatureID != -1;
        }

        private bool _Update()
        {
            return UnitFeatureData.UpdateUnitFeature(
                ResidentialPropertyID,
                CommercialPropertyID,
                FeatureID,
                UnitFeatureID
            );
        }

        private bool _Validate()
        {
            int selectedUnits = 0;

            if (ResidentialPropertyID.HasValue)
                selectedUnits++;

            if (CommercialPropertyID.HasValue)
                selectedUnits++;

            if (selectedUnits != 1)
                return false;

            if (ResidentialPropertyID.HasValue && ResidentialPropertyID.Value <= 0)
                return false;

            if (CommercialPropertyID.HasValue && CommercialPropertyID.Value <= 0)
                return false;

            if (FeatureID <= 0)
                return false;

            if (Mode == enMode.Update && UnitFeatureID <= 0)
                return false;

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

        public static UnitFeatureLogic Find(int UnitFeatureID)
        {
            int? ResidentialPropertyID = null;
            int? CommercialPropertyID = null;
            int FeatureID = -1;

            if (
                UnitFeatureData.GetUnitFeatureByID(
                    UnitFeatureID,
                    ref ResidentialPropertyID,
                    ref CommercialPropertyID,
                    ref FeatureID
                )
            )
            {
                return new UnitFeatureLogic(
                    UnitFeatureID,
                    ResidentialPropertyID,
                    CommercialPropertyID,
                    FeatureID
                );
            }

            return null;
        }

        public static bool AddResidentialUnitFeatures(
            int residentialPropertyID,
            List<int> featureIDs
        )
        {
            foreach (int featureID in featureIDs)
            {
                UnitFeatureLogic unitFeature = new UnitFeatureLogic();

                unitFeature.ResidentialPropertyID = residentialPropertyID;
                unitFeature.CommercialPropertyID = null;
                unitFeature.FeatureID = featureID;

                if (!unitFeature.Save())
                    return false;
            }

            return true;
        }

        public static bool AddCommercialUnitFeatures(int commercialPropertyID, List<int> featureIDs)
        {
            foreach (int featureID in featureIDs)
            {
                UnitFeatureLogic unitFeature = new UnitFeatureLogic();

                unitFeature.ResidentialPropertyID = null;
                unitFeature.CommercialPropertyID = commercialPropertyID;
                unitFeature.FeatureID = featureID;

                if (!unitFeature.Save())
                    return false;
            }

            return true;
        }

        public static bool DeleteUnitFeature(int UnitFeatureID)
        {
            return UnitFeatureData.DeleteUnitFeature(UnitFeatureID);
        }

        public static DataTable GetAllUnitFeatures()
        {
            return UnitFeatureData.GetAllUnitFeatures();
        }

        public static bool IsUnitFeatureExists(int UnitFeatureID)
        {
            return UnitFeatureData.IsUnitFeatureExists(UnitFeatureID);
        }

        public static bool ReplaceResidentialUnitFeatures(
            int residentialPropertyID,
            List<int> featureIDs
        )
        {
            if (!UnitFeatureData.DeleteResidentialUnitFeatures(residentialPropertyID))
                return false;

            return AddResidentialUnitFeatures(residentialPropertyID, featureIDs);
        }

        public static bool ReplaceCommercialUnitFeatures(
            int commercialPropertyID,
            List<int> featureIDs
        )
        {
            if (!UnitFeatureData.DeleteCommercialUnitFeatures(commercialPropertyID))
                return false;

            return AddCommercialUnitFeatures(commercialPropertyID, featureIDs);
        }
    }
}
