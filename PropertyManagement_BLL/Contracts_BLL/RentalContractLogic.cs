using System;
using System.Data;
using PropertyManagement.DataAccess;

namespace PropertyManagement.Business
{
    public class RentalContractLogic
    {
        public enum enMode
        {
            AddNew,
            Update,
        }

        public enMode Mode { get; private set; }

        public int RentalContractID { get; private set; }
        public int? PropertyID { get; set; }
        public int? CommercialPropertyID { get; set; }
        public int? ResidentialPropertyID { get; set; }
        public int ClientID { get; set; }
        public string EjarContractNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal RentAmount { get; set; }
        public byte InstallmentsCount { get; set; }
        public decimal? SecurityDeposit { get; set; }
        public int ContractStatusID { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }
        public int CreatedBy { get; set; }

        public RentalContractLogic()
        {
            RentalContractID = -1;
            PropertyID = null;
            CommercialPropertyID = null;
            ResidentialPropertyID = null;
            ClientID = -1;
            EjarContractNumber = null;
            StartDate = DateTime.Now;
            EndDate = DateTime.Now;
            RentAmount = 0m;
            InstallmentsCount = (byte)0;
            SecurityDeposit = null;
            ContractStatusID = -1;
            Notes = null;
            CreatedAt = DateTime.Now;
            UpdatedAt = null;
            CreatedBy = -1;
            Mode = enMode.AddNew;
        }

        private RentalContractLogic(
            int RentalContractID,
            int? PropertyID,
            int? CommercialPropertyID,
            int? ResidentialPropertyID,
            int ClientID,
            string EjarContractNumber,
            DateTime StartDate,
            DateTime EndDate,
            decimal RentAmount,
            byte InstallmentsCount,
            decimal? SecurityDeposit,
            int ContractStatusID,
            string Notes,
            DateTime CreatedAt,
            DateTime? UpdatedAt,
            int CreatedBy
        )
        {
            this.RentalContractID = RentalContractID;
            this.PropertyID = PropertyID;
            this.CommercialPropertyID = CommercialPropertyID;
            this.ResidentialPropertyID = ResidentialPropertyID;
            this.ClientID = ClientID;
            this.EjarContractNumber = EjarContractNumber;
            this.StartDate = StartDate;
            this.EndDate = EndDate;
            this.RentAmount = RentAmount;
            this.InstallmentsCount = InstallmentsCount;
            this.SecurityDeposit = SecurityDeposit;
            this.ContractStatusID = ContractStatusID;
            this.Notes = Notes;
            this.CreatedAt = CreatedAt;
            this.UpdatedAt = UpdatedAt;
            this.CreatedBy = CreatedBy;
            Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            DateTime[] installmentDueDates = _CreateInstallmentDueDates();

            decimal[] installmentAmounts = _CreateInstallmentAmounts();

            RentalContractID = RentalContractData.AddRentalContract(
                PropertyID,
                CommercialPropertyID,
                ResidentialPropertyID,
                ClientID,
                EjarContractNumber,
                StartDate,
                EndDate,
                RentAmount,
                InstallmentsCount,
                SecurityDeposit,
                ContractStatusID,
                Notes,
                CreatedAt,
                CreatedBy,
                installmentDueDates,
                installmentAmounts
            );

            return RentalContractID != -1;
        }

        private DateTime[] _CreateInstallmentDueDates()
        {
            DateTime[] dueDates = new DateTime[InstallmentsCount];

            int totalDays = (EndDate.Date - StartDate.Date).Days;

            for (int i = 0; i < InstallmentsCount; i++)
            {
                int daysOffset = (int)Math.Floor((decimal)totalDays * i / InstallmentsCount);

                dueDates[i] = StartDate.Date.AddDays(daysOffset);
            }

            return dueDates;
        }

        private decimal[] _CreateInstallmentAmounts()
        {
            decimal[] amounts = new decimal[InstallmentsCount];

            decimal installmentAmount = Math.Floor((RentAmount / InstallmentsCount) * 100m) / 100m;

            for (int i = 0; i < InstallmentsCount - 1; i++)
            {
                amounts[i] = installmentAmount;
            }

            decimal previousInstallmentsTotal = installmentAmount * (InstallmentsCount - 1);

            amounts[InstallmentsCount - 1] = RentAmount - previousInstallmentsTotal;

            return amounts;
        }

        private bool _Update()
        {
            UpdatedAt = DateTime.Now;

            return RentalContractData.UpdateRentalContract(
                PropertyID,
                CommercialPropertyID,
                ResidentialPropertyID,
                ClientID,
                EjarContractNumber,
                StartDate,
                EndDate,
                RentAmount,
                InstallmentsCount,
                SecurityDeposit,
                ContractStatusID,
                Notes,
                UpdatedAt,
                RentalContractID
            );
        }

        private bool _Validate()
        {
            int selectedProperties = 0;

            if (PropertyID.HasValue)
                selectedProperties++;

            if (ResidentialPropertyID.HasValue)
                selectedProperties++;

            if (CommercialPropertyID.HasValue)
                selectedProperties++;

            if (selectedProperties != 1)
                return false;

            if (ClientID <= 0)
                return false;

            if (StartDate.Date >= EndDate.Date)
                return false;

            if (RentAmount <= 0)
                return false;

            if (InstallmentsCount <= 0)
                return false;

            if (SecurityDeposit.HasValue && SecurityDeposit.Value < 0)
                return false;

            if (ContractStatusID <= 0)
                return false;

            if (Mode == enMode.AddNew && CreatedBy <= 0)
                return false;

            if (Mode == enMode.Update && RentalContractID <= 0)
                return false;

            int? excludedRentalContractID = Mode == enMode.Update ? RentalContractID : (int?)null;

            if (
                RentalContractData.HasOverlappingRentalContract(
                    PropertyID,
                    CommercialPropertyID,
                    ResidentialPropertyID,
                    StartDate,
                    EndDate,
                    excludedRentalContractID
                )
            )
            {
                return false;
            }

            if (
                RentalContractData.HasConflictingSaleContract(
                    PropertyID,
                    CommercialPropertyID,
                    ResidentialPropertyID,
                    EndDate
                )
            )
            {
                return false;
            }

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

        public static RentalContractLogic Find(int RentalContractID)
        {
            int? PropertyID = null;
            int? CommercialPropertyID = null;
            int? ResidentialPropertyID = null;
            int ClientID = -1;
            string EjarContractNumber = null;
            DateTime StartDate = DateTime.Now;
            DateTime EndDate = DateTime.Now;
            decimal RentAmount = 0m;
            byte InstallmentsCount = (byte)0;
            decimal? SecurityDeposit = null;
            int ContractStatusID = -1;
            string Notes = null;
            DateTime CreatedAt = DateTime.Now;
            DateTime? UpdatedAt = null;
            int CreatedBy = -1;

            if (
                RentalContractData.GetRentalContractByID(
                    RentalContractID,
                    ref PropertyID,
                    ref CommercialPropertyID,
                    ref ResidentialPropertyID,
                    ref ClientID,
                    ref EjarContractNumber,
                    ref StartDate,
                    ref EndDate,
                    ref RentAmount,
                    ref InstallmentsCount,
                    ref SecurityDeposit,
                    ref ContractStatusID,
                    ref Notes,
                    ref CreatedAt,
                    ref UpdatedAt,
                    ref CreatedBy
                )
            )
            {
                return new RentalContractLogic(
                    RentalContractID,
                    PropertyID,
                    CommercialPropertyID,
                    ResidentialPropertyID,
                    ClientID,
                    EjarContractNumber,
                    StartDate,
                    EndDate,
                    RentAmount,
                    InstallmentsCount,
                    SecurityDeposit,
                    ContractStatusID,
                    Notes,
                    CreatedAt,
                    UpdatedAt,
                    CreatedBy
                );
            }

            return null;
        }

        public static bool DeleteRentalContract(int RentalContractID)
        {
            return RentalContractData.DeleteRentalContract(RentalContractID);
        }

        public static DataTable GetAllRentalContracts()
        {
            return RentalContractData.GetAllRentalContracts();
        }

        public static bool IsRentalContractExists(int RentalContractID)
        {
            return RentalContractData.IsRentalContractExists(RentalContractID);
        }

        public static DataTable GetRentalContractDisplayInfo(int rentalContractID)
        {
            return RentalContractData.GetRentalContractDisplayInfo(rentalContractID);
        }

        public static DataTable GetInstallmentsByRentalContract(int rentalContractID)
        {
            return RentalContractData.GetInstallmentsByRentalContract(rentalContractID);
        }

        public static DataTable GetPaymentsByInstallment(int installmentID)
        {
            return RentalContractData.GetPaymentsByInstallment(installmentID);
        }
    }
}
