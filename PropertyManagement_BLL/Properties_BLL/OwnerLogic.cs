using System;
using System.Data;
using PropertyManagement.DataAccess;

namespace PropertyManagement.Business
{
    public class OwnerLogic
    {
        public enum enMode
        {
            AddNew,
            Update,
        }

        public enum enGender : byte
        {
            Male = 1,
            Female = 2,
        }

        public enMode Mode { get; private set; }

        public int OwnerID { get; private set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string NationalNo { get; set; }
        public enGender? Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int NationalityCountryID { get; set; }
        public bool isActive { get; set; }
        public DateTime CreatedAt { get; private set; }
        public int CreatedBy { get; set; }

        public OwnerLogic()
        {
            OwnerID = -1;
            FirstName = string.Empty;
            MiddleName = null;
            LastName = string.Empty;
            NationalNo = string.Empty;
            Gender = null;
            DateOfBirth = null;
            Email = string.Empty;
            PhoneNumber = string.Empty;
            NationalityCountryID = -1;
            isActive = true;
            CreatedAt = DateTime.Now;
            CreatedBy = -1;
            Mode = enMode.AddNew;
        }

        private OwnerLogic(
            int OwnerID,
            string FirstName,
            string MiddleName,
            string LastName,
            string NationalNo,
            enGender? Gender,
            DateTime? DateOfBirth,
            string Email,
            string PhoneNumber,
            int NationalityCountryID,
            bool isActive,
            DateTime CreatedAt,
            int CreatedBy
        )
        {
            this.OwnerID = OwnerID;
            this.FirstName = FirstName;
            this.MiddleName = MiddleName;
            this.LastName = LastName;
            this.NationalNo = NationalNo;
            this.Gender = Gender;
            this.DateOfBirth = DateOfBirth;
            this.Email = Email;
            this.PhoneNumber = PhoneNumber;
            this.NationalityCountryID = NationalityCountryID;
            this.isActive = isActive;
            this.CreatedAt = CreatedAt;
            this.CreatedBy = CreatedBy;

            Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            OwnerID = OwnerData.AddOwner(
                FirstName,
                MiddleName,
                LastName,
                NationalNo,
                Gender.HasValue ? (byte?)((byte)Gender.Value) : null,
                DateOfBirth,
                Email,
                PhoneNumber,
                NationalityCountryID,
                isActive,
                CreatedAt,
                CreatedBy
            );

            return OwnerID != -1;
        }

        private bool _Update()
        {
            return OwnerData.UpdateOwner(
                FirstName,
                MiddleName,
                LastName,
                NationalNo,
                Gender.HasValue ? (byte?)((byte)Gender.Value) : null,
                DateOfBirth,
                Email,
                PhoneNumber,
                NationalityCountryID,
                isActive,
                OwnerID
            );
        }

        private bool _Validate()
        {
            if (string.IsNullOrWhiteSpace(FirstName))
                return false;

            if (string.IsNullOrWhiteSpace(LastName))
                return false;

            if (string.IsNullOrWhiteSpace(NationalNo))
                return false;

            if (!Gender.HasValue)
                return false;

            if (!Enum.IsDefined(typeof(enGender), Gender.Value))
                return false;

            if (!DateOfBirth.HasValue)
                return false;

            if (DateOfBirth.Value.Date > DateTime.Today)
                return false;

            if (NationalityCountryID <= 0)
                return false;

            if (Mode == enMode.AddNew && CreatedBy <= 0)
                return false;

            if (Mode == enMode.Update && OwnerID <= 0)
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

        public static OwnerLogic Find(int OwnerID)
        {
            string FirstName = string.Empty;
            string MiddleName = null;
            string LastName = string.Empty;
            string NationalNo = string.Empty;
            byte? GenderValue = null;
            DateTime? DateOfBirth = null;
            string Email = string.Empty;
            string PhoneNumber = string.Empty;
            int NationalityCountryID = -1;
            bool isActive = true;
            DateTime CreatedAt = DateTime.Now;
            int CreatedBy = -1;

            if (
                OwnerData.GetOwnerByID(
                    OwnerID,
                    ref FirstName,
                    ref MiddleName,
                    ref LastName,
                    ref NationalNo,
                    ref GenderValue,
                    ref DateOfBirth,
                    ref Email,
                    ref PhoneNumber,
                    ref NationalityCountryID,
                    ref isActive,
                    ref CreatedAt,
                    ref CreatedBy
                )
            )
            {
                enGender? Gender = GenderValue.HasValue
                    ? (enGender?)((enGender)GenderValue.Value)
                    : null;

                return new OwnerLogic(
                    OwnerID,
                    FirstName,
                    MiddleName,
                    LastName,
                    NationalNo,
                    Gender,
                    DateOfBirth,
                    Email,
                    PhoneNumber,
                    NationalityCountryID,
                    isActive,
                    CreatedAt,
                    CreatedBy
                );
            }

            return null;
        }

        public static bool DeleteOwner(int OwnerID)
        {
            return OwnerData.DeleteOwner(OwnerID);
        }

        public static DataTable GetAllOwners()
        {
            return OwnerData.GetAllOwners();
        }

        public static bool IsOwnerExists(int OwnerID)
        {
            return OwnerData.IsOwnerExists(OwnerID);
        }

        public static bool GetCountryCodeByCountryNameEn(
            string CountryNameEn,
            ref string CountryCode
        )
        {
            return OwnerData.GetCountryCodeByCountryNameEn(CountryNameEn, ref CountryCode);
        }

        public static int CountActiveContractsToOwner(int OwnerID)
        {
            return OwnerData.CountActiveContractsToOwner(OwnerID);
        }
    }
}
