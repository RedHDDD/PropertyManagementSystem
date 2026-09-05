using System;
using System.Data;
using PropertyManagement.DataAccess;

namespace PropertyManagement.Business
{
    public class ResidentialPropertyDetailLogic
    {
        public enum enMode
        {
            AddNew,
            Update,
        }

        public enMode Mode { get; private set; }

        public int ResidentialPropertyID { get; private set; }
        public int PropertyID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public byte FloorNumber { get; set; }
        public byte TotalRooms { get; set; }
        public byte? LivingRoomsCount { get; set; }
        public byte BathroomsCount { get; set; }
        public byte? MajlisCount { get; set; }
        public byte? MasterBedroomsCount { get; set; }
        public decimal AreaSquareMeters { get; set; }
        public int? AirConditionTypeID { get; set; }
        public DateTime? LastUpdateAt { get; set; }
        public int CreatedBy { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; private set; }

        public ResidentialPropertyDetailLogic()
        {
            ResidentialPropertyID = -1;
            PropertyID = -1;
            Title = null;
            Description = null;
            FloorNumber = (byte)0;
            TotalRooms = (byte)0;
            LivingRoomsCount = null;
            BathroomsCount = (byte)0;
            MajlisCount = null;
            MasterBedroomsCount = null;
            AreaSquareMeters = 0m;
            AirConditionTypeID = null;
            LastUpdateAt = null;
            CreatedBy = -1;
            IsActive = true;
            CreatedAt = DateTime.Now;
            Mode = enMode.AddNew;
        }

        private ResidentialPropertyDetailLogic(
            int ResidentialPropertyID,
            int PropertyID,
            string Title,
            string Description,
            byte FloorNumber,
            byte TotalRooms,
            byte? LivingRoomsCount,
            byte BathroomsCount,
            byte? MajlisCount,
            byte? MasterBedroomsCount,
            decimal AreaSquareMeters,
            int? AirConditionTypeID,
            DateTime? LastUpdateAt,
            int CreatedBy,
            bool IsActive,
            DateTime CreatedAt
        )
        {
            this.ResidentialPropertyID = ResidentialPropertyID;
            this.PropertyID = PropertyID;
            this.Title = Title;
            this.Description = Description;
            this.FloorNumber = FloorNumber;
            this.TotalRooms = TotalRooms;
            this.LivingRoomsCount = LivingRoomsCount;
            this.BathroomsCount = BathroomsCount;
            this.MajlisCount = MajlisCount;
            this.MasterBedroomsCount = MasterBedroomsCount;
            this.AreaSquareMeters = AreaSquareMeters;
            this.AirConditionTypeID = AirConditionTypeID;
            this.LastUpdateAt = LastUpdateAt;
            this.CreatedBy = CreatedBy;
            this.IsActive = IsActive;
            this.CreatedAt = CreatedAt;
            Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            ResidentialPropertyID = ResidentialPropertyDetailData.AddResidentialPropertyDetail(
                PropertyID,
                Title,
                Description,
                FloorNumber,
                TotalRooms,
                LivingRoomsCount,
                BathroomsCount,
                MajlisCount,
                MasterBedroomsCount,
                AreaSquareMeters,
                AirConditionTypeID,
                LastUpdateAt,
                CreatedBy,
                IsActive,
                CreatedAt
            );

            return ResidentialPropertyID != -1;
        }

        private bool _Update()
        {
            return ResidentialPropertyDetailData.UpdateResidentialPropertyDetail(
                PropertyID,
                Title,
                Description,
                FloorNumber,
                TotalRooms,
                LivingRoomsCount,
                BathroomsCount,
                MajlisCount,
                MasterBedroomsCount,
                AreaSquareMeters,
                AirConditionTypeID,
                LastUpdateAt,
                IsActive,
                ResidentialPropertyID
            );
        }

        private bool _Validate()
        {
            if (PropertyID <= 0)
                return false;

            if (TotalRooms <= 0)
                return false;

            if (AreaSquareMeters <= 0)
                return false;

            if (AirConditionTypeID.HasValue && AirConditionTypeID.Value <= 0)
                return false;

            if (Mode == enMode.AddNew && CreatedBy <= 0)
                return false;

            if (Mode == enMode.Update && ResidentialPropertyID <= 0)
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

        public static ResidentialPropertyDetailLogic Find(int ResidentialPropertyID)
        {
            int PropertyID = -1;
            string Title = null;
            string Description = null;
            byte FloorNumber = (byte)0;
            byte TotalRooms = (byte)0;
            byte? LivingRoomsCount = null;
            byte BathroomsCount = (byte)0;
            byte? MajlisCount = null;
            byte? MasterBedroomsCount = null;
            decimal AreaSquareMeters = 0m;
            int? AirConditionTypeID = null;
            DateTime? LastUpdateAt = null;
            int CreatedBy = -1;
            bool IsActive = true;
            DateTime CreatedAt = DateTime.Now;

            if (
                ResidentialPropertyDetailData.GetResidentialPropertyDetailByID(
                    ResidentialPropertyID,
                    ref PropertyID,
                    ref Title,
                    ref Description,
                    ref FloorNumber,
                    ref TotalRooms,
                    ref LivingRoomsCount,
                    ref BathroomsCount,
                    ref MajlisCount,
                    ref MasterBedroomsCount,
                    ref AreaSquareMeters,
                    ref AirConditionTypeID,
                    ref LastUpdateAt,
                    ref CreatedBy,
                    ref IsActive,
                    ref CreatedAt
                )
            )
            {
                return new ResidentialPropertyDetailLogic(
                    ResidentialPropertyID,
                    PropertyID,
                    Title,
                    Description,
                    FloorNumber,
                    TotalRooms,
                    LivingRoomsCount,
                    BathroomsCount,
                    MajlisCount,
                    MasterBedroomsCount,
                    AreaSquareMeters,
                    AirConditionTypeID,
                    LastUpdateAt,
                    CreatedBy,
                    IsActive,
                    CreatedAt
                );
            }

            return null;
        }

        public static DataTable GetResidentialPropertyDetailsByPropertyID(int PropertyID)
        {
            return ResidentialPropertyDetailData.GetResidentialPropertyDetailsByPropertyID(
                PropertyID
            );
        }

        public static bool DeleteResidentialPropertyDetail(int ResidentialPropertyID)
        {
            return ResidentialPropertyDetailData.DeleteResidentialPropertyDetail(
                ResidentialPropertyID
            );
        }

        public static DataTable GetAllResidentialPropertyDetails()
        {
            return ResidentialPropertyDetailData.GetAllResidentialPropertyDetails();
        }

        public static bool IsResidentialPropertyDetailExists(int ResidentialPropertyID)
        {
            return ResidentialPropertyDetailData.IsResidentialPropertyDetailExists(
                ResidentialPropertyID
            );
        }

        public static int CountResidentialPropertyDetailsToOwner(int Owner)
        {
            return ResidentialPropertyDetailData.CountResidentialPropertyDetailsToOwner(Owner);
        }
    }
}
