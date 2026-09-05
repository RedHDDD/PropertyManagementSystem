using System;
using System.Data;
using PropertyManagement.DataAccess;

namespace PropertyManagement.Business
{
    public class CommercialPropertyDetailLogic
    {
        public enum enMode
        {
            AddNew,
            Update,
        }

        public enMode Mode { get; private set; }

        public int CommercialPropertyID { get; private set; }
        public int PropertyID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public byte? OpeningsCount { get; set; }
        public byte? FloorNumber { get; set; }
        public decimal? CeilingHeightMeters { get; set; }
        public decimal? AreaSquareMeters { get; set; }
        public int? AirConditionTypeID { get; set; }
        public DateTime? LastUpdateAt { get; set; }
        public int CreatedBy { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; private set; }

        public CommercialPropertyDetailLogic()
        {
            CommercialPropertyID = -1;
            PropertyID = -1;
            Title = null;
            Description = null;
            OpeningsCount = null;
            FloorNumber = null;
            CeilingHeightMeters = null;
            AreaSquareMeters = null;
            AirConditionTypeID = null;
            LastUpdateAt = null;
            CreatedBy = -1;
            IsActive = true;
            CreatedAt = DateTime.Now;
            Mode = enMode.AddNew;
        }

        private CommercialPropertyDetailLogic(
            int CommercialPropertyID,
            int PropertyID,
            string Title,
            string Description,
            byte? OpeningsCount,
            byte? FloorNumber,
            decimal? CeilingHeightMeters,
            decimal? AreaSquareMeters,
            int? AirConditionTypeID,
            DateTime? LastUpdateAt,
            int CreatedBy,
            bool IsActive,
            DateTime CreatedAt
        )
        {
            this.CommercialPropertyID = CommercialPropertyID;
            this.PropertyID = PropertyID;
            this.Title = Title;
            this.Description = Description;
            this.OpeningsCount = OpeningsCount;
            this.FloorNumber = FloorNumber;
            this.CeilingHeightMeters = CeilingHeightMeters;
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
            CommercialPropertyID = CommercialPropertyDetailData.AddCommercialPropertyDetail(
                PropertyID,
                Title,
                Description,
                OpeningsCount,
                FloorNumber,
                CeilingHeightMeters,
                AreaSquareMeters,
                AirConditionTypeID,
                LastUpdateAt,
                CreatedBy,
                IsActive,
                CreatedAt
            );

            return CommercialPropertyID != -1;
        }

        private bool _Update()
        {
            return CommercialPropertyDetailData.UpdateCommercialPropertyDetail(
                PropertyID,
                Title,
                Description,
                OpeningsCount,
                FloorNumber,
                CeilingHeightMeters,
                AreaSquareMeters,
                AirConditionTypeID,
                LastUpdateAt,
                IsActive,
                CommercialPropertyID
            );
        }

        private bool _Validate()
        {
            if (PropertyID <= 0)
                return false;

            if (CeilingHeightMeters.HasValue && CeilingHeightMeters.Value <= 0)
                return false;

            if (AreaSquareMeters.HasValue && AreaSquareMeters.Value <= 0)
                return false;

            if (AirConditionTypeID.HasValue && AirConditionTypeID.Value <= 0)
                return false;

            if (Mode == enMode.AddNew && CreatedBy <= 0)
                return false;

            if (Mode == enMode.Update && CommercialPropertyID <= 0)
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

        public static CommercialPropertyDetailLogic Find(int CommercialPropertyID)
        {
            int PropertyID = -1;
            string Title = null;
            string Description = null;
            byte? OpeningsCount = null;
            byte? FloorNumber = null;
            decimal? CeilingHeightMeters = null;
            decimal? AreaSquareMeters = null;
            int? AirConditionTypeID = null;
            DateTime? LastUpdateAt = null;
            int CreatedBy = -1;
            bool IsActive = true;
            DateTime CreatedAt = DateTime.Now;

            if (
                CommercialPropertyDetailData.GetCommercialPropertyDetailByID(
                    CommercialPropertyID,
                    ref PropertyID,
                    ref Title,
                    ref Description,
                    ref OpeningsCount,
                    ref FloorNumber,
                    ref CeilingHeightMeters,
                    ref AreaSquareMeters,
                    ref AirConditionTypeID,
                    ref LastUpdateAt,
                    ref CreatedBy,
                    ref IsActive,
                    ref CreatedAt
                )
            )
            {
                return new CommercialPropertyDetailLogic(
                    CommercialPropertyID,
                    PropertyID,
                    Title,
                    Description,
                    OpeningsCount,
                    FloorNumber,
                    CeilingHeightMeters,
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

        public static DataTable GetCommercialPropertyDetailsByPropertyID(int PropertyID)
        {
            return CommercialPropertyDetailData.GetCommercialPropertyDetailsByPropertyID(
                PropertyID
            );
        }

        public static bool DeleteCommercialPropertyDetail(int CommercialPropertyID)
        {
            return CommercialPropertyDetailData.DeleteCommercialPropertyDetail(
                CommercialPropertyID
            );
        }

        public static DataTable GetAllCommercialPropertyDetails()
        {
            return CommercialPropertyDetailData.GetAllCommercialPropertyDetails();
        }

        public static bool IsCommercialPropertyDetailExists(int CommercialPropertyID)
        {
            return CommercialPropertyDetailData.IsCommercialPropertyDetailExists(
                CommercialPropertyID
            );
        }

        public static int CountCommercialPropertyDetailsToOwner(int OwnerID)
        {
            return CommercialPropertyDetailData.CountCommercialPropertyDetailsToOwner(OwnerID);
        }
    }
}
