using System;
using System.Data;
using Project.DataAccess;

namespace PropertyManagement.Business
{
    public class ClientLogic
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

        public int ClientID { get; private set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string NationalNo { get; set; }
        public enGender? Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public int NationalityCountryID { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; private set; }

        public ClientLogic()
        {
            ClientID = -1;
            FirstName = string.Empty;
            MiddleName = null;
            LastName = string.Empty;
            NationalNo = string.Empty;
            Gender = null;
            DateOfBirth = null;
            NationalityCountryID = -1;
            PhoneNumber = string.Empty;
            Email = null;
            IsActive = true;
            CreatedBy = -1;
            CreatedAt = DateTime.Now;
            Mode = enMode.AddNew;
        }

        private ClientLogic(
            int ClientID,
            string FirstName,
            string MiddleName,
            string LastName,
            string NationalNo,
            enGender? Gender,
            DateTime? DateOfBirth,
            int NationalityCountryID,
            string PhoneNumber,
            string Email,
            bool IsActive,
            int CreatedBy,
            DateTime CreatedAt
        )
        {
            this.ClientID = ClientID;
            this.FirstName = FirstName;
            this.MiddleName = MiddleName;
            this.LastName = LastName;
            this.NationalNo = NationalNo;
            this.Gender = Gender;
            this.DateOfBirth = DateOfBirth;
            this.NationalityCountryID = NationalityCountryID;
            this.PhoneNumber = PhoneNumber;
            this.Email = Email;
            this.IsActive = IsActive;
            this.CreatedBy = CreatedBy;
            this.CreatedAt = CreatedAt;
            Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            ClientID = ClientData.AddClient(
                FirstName,
                MiddleName,
                LastName,
                NationalNo,
                Gender.HasValue ? (byte?)((byte)Gender.Value) : null,
                DateOfBirth,
                NationalityCountryID,
                PhoneNumber,
                Email,
                IsActive,
                CreatedBy,
                CreatedAt
            );

            return ClientID != -1;
        }

        private bool _Update()
        {
            return ClientData.UpdateClient(
                FirstName,
                MiddleName,
                LastName,
                NationalNo,
                Gender.HasValue ? (byte?)((byte)Gender.Value) : null,
                DateOfBirth,
                NationalityCountryID,
                PhoneNumber,
                Email,
                IsActive,
                ClientID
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

            if (Mode == enMode.Update && ClientID <= 0)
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

        public static ClientLogic Find(int ClientID)
        {
            string FirstName = string.Empty;
            string MiddleName = null;
            string LastName = string.Empty;
            string NationalNo = string.Empty;
            byte? GenderValue = null;
            DateTime? DateOfBirth = null;
            int NationalityCountryID = -1;
            string PhoneNumber = string.Empty;
            string Email = null;
            bool IsActive = true;
            int CreatedBy = -1;
            DateTime CreatedAt = DateTime.Now;

            if (
                ClientData.GetClientByID(
                    ClientID,
                    ref FirstName,
                    ref MiddleName,
                    ref LastName,
                    ref NationalNo,
                    ref GenderValue,
                    ref DateOfBirth,
                    ref NationalityCountryID,
                    ref PhoneNumber,
                    ref Email,
                    ref IsActive,
                    ref CreatedBy,
                    ref CreatedAt
                )
            )
            {
                enGender? Gender = GenderValue.HasValue
                    ? (enGender?)((enGender)GenderValue.Value)
                    : null;

                return new ClientLogic(
                    ClientID,
                    FirstName,
                    MiddleName,
                    LastName,
                    NationalNo,
                    Gender,
                    DateOfBirth,
                    NationalityCountryID,
                    PhoneNumber,
                    Email,
                    IsActive,
                    CreatedBy,
                    CreatedAt
                );
            }

            return null;
        }

        public static bool DeleteClient(int ClientID)
        {
            return ClientData.DeleteClient(ClientID);
        }

        public static DataTable GetAllClients()
        {
            return ClientData.GetAllClients();
        }

        public static int CountActiveRentalContractsToClient(int clientID)
        {
            return ClientData.CountActiveRentalContractsToClient(clientID);
        }

        public static int CountActiveSaleContractsToClient(int clientID)
        {
            return ClientData.CountActiveSaleContractsToClient(clientID);
        }

        public static decimal GetTotalRentalPaidToClient(int clientID)
        {
            return ClientData.GetTotalRentalPaidToClient(clientID);
        }

        public static decimal GetRentalOutstandingToClient(int clientID)
        {
            return ClientData.GetRentalOutstandingToClient(clientID);
        }

        public static DataTable GetAllContractsToClient(int clientID)
        {
            return ClientData.GetAllContractsToClient(clientID);
        }
    }
}
