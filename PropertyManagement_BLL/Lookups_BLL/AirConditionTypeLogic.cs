using System.Data;
using PropertyManagement.DataAccess;

namespace PropertyManagement.Business
{
    public class AirConditionTypeLogic
    {
        public enum enMode
        {
            AddNew,
            Update,
        }

        public enMode Mode { get; private set; }

        public int AirConditionTypeID { get; private set; }
        public string AirConditionTypeNameAr { get; set; }
        public string AirConditionTypeNameEr { get; set; }

        public AirConditionTypeLogic()
        {
            AirConditionTypeID = -1;
            AirConditionTypeNameAr = string.Empty;
            AirConditionTypeNameEr = string.Empty;
            Mode = enMode.AddNew;
        }

        private AirConditionTypeLogic(
            int AirConditionTypeID,
            string AirConditionTypeNameAr,
            string AirConditionTypeNameEr
        )
        {
            this.AirConditionTypeID = AirConditionTypeID;
            this.AirConditionTypeNameAr = AirConditionTypeNameAr;
            this.AirConditionTypeNameEr = AirConditionTypeNameEr;
            Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            AirConditionTypeID = AirConditionTypeData.AddAirConditionType(
                AirConditionTypeNameAr,
                AirConditionTypeNameEr
            );

            return AirConditionTypeID != -1;
        }

        private bool _Update()
        {
            return AirConditionTypeData.UpdateAirConditionType(
                AirConditionTypeNameAr,
                AirConditionTypeNameEr,
                AirConditionTypeID
            );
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

        public static AirConditionTypeLogic Find(int AirConditionTypeID)
        {
            string AirConditionTypeNameAr = string.Empty;
            string AirConditionTypeNameEr = string.Empty;

            if (
                AirConditionTypeData.GetAirConditionTypeByID(
                    AirConditionTypeID,
                    ref AirConditionTypeNameAr,
                    ref AirConditionTypeNameEr
                )
            )
            {
                return new AirConditionTypeLogic(
                    AirConditionTypeID,
                    AirConditionTypeNameAr,
                    AirConditionTypeNameEr
                );
            }

            return null;
        }

        public static bool DeleteAirConditionType(int AirConditionTypeID)
        {
            return AirConditionTypeData.DeleteAirConditionType(AirConditionTypeID);
        }

        public static DataTable GetAllAirConditionTypes()
        {
            return AirConditionTypeData.GetAllAirConditionTypes();
        }

        public static bool IsAirConditionTypeExists(int AirConditionTypeID)
        {
            return AirConditionTypeData.IsAirConditionTypeExists(AirConditionTypeID);
        }
    }
}
