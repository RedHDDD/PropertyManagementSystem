using System;
using System.Data;
using PropertyManagement.DataAccess;

namespace PropertyManagement.Business
{
    public class RentalInstallmentLogic
    {
        public enum enMode
        {
            AddNew,
            Update,
        }

        public enMode Mode { get; private set; }

        public int InstallmentID { get; private set; }
        public int RentalContractID { get; set; }
        public byte InstallmentNumber { get; set; }
        public DateTime DueDate { get; set; }
        public decimal Amount { get; set; }

        public RentalInstallmentLogic()
        {
            InstallmentID = -1;
            RentalContractID = -1;
            InstallmentNumber = (byte)0;
            DueDate = DateTime.Now;
            Amount = 0m;
            Mode = enMode.AddNew;
        }

        private RentalInstallmentLogic(
            int InstallmentID,
            int RentalContractID,
            byte InstallmentNumber,
            DateTime DueDate,
            decimal Amount
        )
        {
            this.InstallmentID = InstallmentID;
            this.RentalContractID = RentalContractID;
            this.InstallmentNumber = InstallmentNumber;
            this.DueDate = DueDate;
            this.Amount = Amount;
            Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            InstallmentID = RentalInstallmentData.AddRentalInstallment(
                RentalContractID,
                InstallmentNumber,
                DueDate,
                Amount
            );

            return InstallmentID != -1;
        }

        private bool _Update()
        {
            return RentalInstallmentData.UpdateRentalInstallment(
                RentalContractID,
                InstallmentNumber,
                DueDate,
                Amount,
                InstallmentID
            );
        }

        private bool _Validate()
        {
            if (RentalContractID <= 0)
                return false;

            if (InstallmentNumber <= 0)
                return false;

            if (Amount <= 0)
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

        public static RentalInstallmentLogic Find(int InstallmentID)
        {
            int RentalContractID = -1;
            byte InstallmentNumber = (byte)0;
            DateTime DueDate = DateTime.Now;
            decimal Amount = 0m;

            if (
                RentalInstallmentData.GetRentalInstallmentByID(
                    InstallmentID,
                    ref RentalContractID,
                    ref InstallmentNumber,
                    ref DueDate,
                    ref Amount
                )
            )
            {
                return new RentalInstallmentLogic(
                    InstallmentID,
                    RentalContractID,
                    InstallmentNumber,
                    DueDate,
                    Amount
                );
            }

            return null;
        }

        public static bool DeleteRentalInstallment(int InstallmentID)
        {
            return RentalInstallmentData.DeleteRentalInstallment(InstallmentID);
        }

        public static DataTable GetAllRentalInstallments()
        {
            return RentalInstallmentData.GetAllRentalInstallments();
        }

        public static bool IsRentalInstallmentExists(int InstallmentID)
        {
            return RentalInstallmentData.IsRentalInstallmentExists(InstallmentID);
        }
    }
}
