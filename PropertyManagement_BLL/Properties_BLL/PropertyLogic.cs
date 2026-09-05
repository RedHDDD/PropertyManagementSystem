using System;
using System.Data;
using PropertyManagement.DataAccess;

namespace PropertyManagement.Business
{
    public class PropertyLogic
    {
        public enum enMode
        {
            AddNew,
            Update,
        }

        public enMode Mode { get; private set; }

        public int PropertyID { get; private set; }
        public string OwnershipDocumentNumber { get; set; }
        public int OwnerID { get; set; }
        public int CategoryID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public int DistrictID { get; set; }
        public string FrontageDirection { get; set; }
        public byte? StreetWidthMeters { get; set; }
        public DateTime? ConstructionDate { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public DateTime CreatedAt { get; private set; }
        public int CreatedBy { get; set; }

        public PropertyLogic()
        {
            PropertyID = -1;
            OwnershipDocumentNumber = null;
            OwnerID = -1;
            CategoryID = -1;
            Title = null;
            Description = null;
            Address = string.Empty;
            DistrictID = -1;
            FrontageDirection = null;
            StreetWidthMeters = null;
            ConstructionDate = null;
            Latitude = 0m;
            Longitude = 0m;
            CreatedAt = DateTime.Now;
            CreatedBy = -1;
            Mode = enMode.AddNew;
        }

        private PropertyLogic(
            int PropertyID,
            string OwnershipDocumentNumber,
            int OwnerID,
            int CategoryID,
            string Title,
            string Description,
            string Address,
            int DistrictID,
            string FrontageDirection,
            byte? StreetWidthMeters,
            DateTime? ConstructionDate,
            decimal Latitude,
            decimal Longitude,
            DateTime CreatedAt,
            int CreatedBy
        )
        {
            this.PropertyID = PropertyID;
            this.OwnershipDocumentNumber = OwnershipDocumentNumber;
            this.OwnerID = OwnerID;
            this.CategoryID = CategoryID;
            this.Title = Title;
            this.Description = Description;
            this.Address = Address;
            this.DistrictID = DistrictID;
            this.FrontageDirection = FrontageDirection;
            this.StreetWidthMeters = StreetWidthMeters;
            this.ConstructionDate = ConstructionDate;
            this.Latitude = Latitude;
            this.Longitude = Longitude;
            this.CreatedAt = CreatedAt;
            this.CreatedBy = CreatedBy;
            Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            PropertyID = PropertyData.AddProperty(
                OwnershipDocumentNumber,
                OwnerID,
                CategoryID,
                Title,
                Description,
                Address,
                DistrictID,
                FrontageDirection,
                StreetWidthMeters,
                ConstructionDate,
                Latitude,
                Longitude,
                CreatedAt,
                CreatedBy
            );

            return PropertyID != -1;
        }

        private bool _Update()
        {
            return PropertyData.UpdateProperty(
                OwnershipDocumentNumber,
                OwnerID,
                CategoryID,
                Title,
                Description,
                Address,
                DistrictID,
                FrontageDirection,
                StreetWidthMeters,
                ConstructionDate,
                Latitude,
                Longitude,
                PropertyID
            );
        }

        private bool _Validate()
        {
            if (OwnerID <= 0)
                return false;

            if (CategoryID <= 0)
                return false;

            if (DistrictID <= 0)
                return false;

            if (Latitude < -90 || Latitude > 90)
                return false;

            if (Longitude < -180 || Longitude > 180)
                return false;

            if (ConstructionDate.HasValue && ConstructionDate.Value.Date > DateTime.Today)
                return false;

            if (Mode == enMode.AddNew && CreatedBy <= 0)
                return false;

            if (Mode == enMode.Update && PropertyID <= 0)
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

        public static PropertyLogic Find(int PropertyID)
        {
            string OwnershipDocumentNumber = null;
            int OwnerID = -1;
            int CategoryID = -1;
            string Title = null;
            string Description = null;
            string Address = string.Empty;
            int DistrictID = -1;
            string FrontageDirection = null;
            byte? StreetWidthMeters = null;
            DateTime? ConstructionDate = null;
            decimal Latitude = 0m;
            decimal Longitude = 0m;
            DateTime CreatedAt = DateTime.Now;
            int CreatedBy = -1;

            if (
                PropertyData.GetPropertyByID(
                    PropertyID,
                    ref OwnershipDocumentNumber,
                    ref OwnerID,
                    ref CategoryID,
                    ref Title,
                    ref Description,
                    ref Address,
                    ref DistrictID,
                    ref FrontageDirection,
                    ref StreetWidthMeters,
                    ref ConstructionDate,
                    ref Latitude,
                    ref Longitude,
                    ref CreatedAt,
                    ref CreatedBy
                )
            )
            {
                return new PropertyLogic(
                    PropertyID,
                    OwnershipDocumentNumber,
                    OwnerID,
                    CategoryID,
                    Title,
                    Description,
                    Address,
                    DistrictID,
                    FrontageDirection,
                    StreetWidthMeters,
                    ConstructionDate,
                    Latitude,
                    Longitude,
                    CreatedAt,
                    CreatedBy
                );
            }

            return null;
        }

        public static bool DeleteProperty(int PropertyID)
        {
            return PropertyData.DeleteProperty(PropertyID);
        }

        public static DataTable GetAllProperties()
        {
            return PropertyData.GetAllProperties();
        }

        public static DataTable GetAllPropertiesToOwner(int OwnerID)
        {
            return PropertyData.GetAllPropertiesToOwner(OwnerID);
        }

        public static bool IsPropertyExists(int PropertyID)
        {
            return PropertyData.IsPropertyExists(PropertyID);
        }

        public static int CountPropertiesToOwner(int OwnerID)
        {
            return PropertyData.CountPropertiesToOwner(OwnerID);
        }
    }
}
