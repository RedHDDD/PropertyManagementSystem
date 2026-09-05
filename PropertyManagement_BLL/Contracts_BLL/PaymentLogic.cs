using System;
using System.Data;
using PropertyManagement.DataAccess;

namespace PropertyManagement.Business
{
    public class PaymentLogic
    {
        public enum enMode
        {
            AddNew,
            Update,
        }

        public enMode Mode { get; private set; }

        public int PaymentID { get; private set; }
        public int InstallmentID { get; set; }
        public int PaymentMethodID { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string ReferenceNumber { get; set; }
        public int CreatedBy { get; set; }
        public string Notes { get; set; }

        public PaymentLogic()
        {
            PaymentID = -1;
            InstallmentID = -1;
            PaymentMethodID = -1;
            Amount = 0m;
            PaymentDate = DateTime.Now;
            ReferenceNumber = null;
            CreatedBy = -1;
            Notes = null;
            Mode = enMode.AddNew;
        }

        private PaymentLogic(
            int PaymentID,
            int InstallmentID,
            int PaymentMethodID,
            decimal Amount,
            DateTime PaymentDate,
            string ReferenceNumber,
            int CreatedBy,
            string Notes
        )
        {
            this.PaymentID = PaymentID;
            this.InstallmentID = InstallmentID;
            this.PaymentMethodID = PaymentMethodID;
            this.Amount = Amount;
            this.PaymentDate = PaymentDate;
            this.ReferenceNumber = ReferenceNumber;
            this.CreatedBy = CreatedBy;
            this.Notes = Notes;
            Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            PaymentID = PaymentData.AddPayment(
                InstallmentID,
                PaymentMethodID,
                Amount,
                PaymentDate,
                ReferenceNumber,
                CreatedBy,
                Notes
            );

            return PaymentID != -1;
        }

        private bool _Update()
        {
            return PaymentData.UpdatePayment(
                InstallmentID,
                PaymentMethodID,
                Amount,
                PaymentDate,
                ReferenceNumber,
                Notes,
                PaymentID
            );
        }

        private bool _Validate()
        {
            if (InstallmentID <= 0)
                return false;

            if (PaymentMethodID <= 0)
                return false;

            if (Amount <= 0)
                return false;

            if (Mode == enMode.AddNew && CreatedBy <= 0)
                return false;

            if (Mode == enMode.Update && PaymentID <= 0)
                return false;

            int? excludedPaymentID = Mode == enMode.Update ? PaymentID : (int?)null;

            if (!PaymentData.CanApplyPayment(InstallmentID, Amount, excludedPaymentID))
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

        public static DataTable GetAllPayments()
        {
            return PaymentData.GetAllPayments();
        }
    }
}
