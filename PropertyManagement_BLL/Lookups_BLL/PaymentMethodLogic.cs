using System.Data;
using PropertyManagement.DataAccess;

namespace PropertyManagement.Business
{
    public class PaymentMethodLogic
    {
        public enum enMode
        {
            AddNew,
            Update,
        }

        public enMode Mode { get; private set; }

        public int PaymentMethodID { get; private set; }
        public string PaymentMethodNameAr { get; set; }
        public string PaymentMethodNameEn { get; set; }

        public PaymentMethodLogic()
        {
            PaymentMethodID = -1;
            PaymentMethodNameAr = string.Empty;
            PaymentMethodNameEn = string.Empty;
            Mode = enMode.AddNew;
        }

        private PaymentMethodLogic(
            int PaymentMethodID,
            string PaymentMethodNameAr,
            string PaymentMethodNameEn
        )
        {
            this.PaymentMethodID = PaymentMethodID;
            this.PaymentMethodNameAr = PaymentMethodNameAr;
            this.PaymentMethodNameEn = PaymentMethodNameEn;
            Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            PaymentMethodID = PaymentMethodData.AddPaymentMethod(
                PaymentMethodNameAr,
                PaymentMethodNameEn
            );

            return PaymentMethodID != -1;
        }

        private bool _Update()
        {
            return PaymentMethodData.UpdatePaymentMethod(
                PaymentMethodNameAr,
                PaymentMethodNameEn,
                PaymentMethodID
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

        public static PaymentMethodLogic Find(int PaymentMethodID)
        {
            string PaymentMethodNameAr = string.Empty;
            string PaymentMethodNameEn = string.Empty;

            if (
                PaymentMethodData.GetPaymentMethodByID(
                    PaymentMethodID,
                    ref PaymentMethodNameAr,
                    ref PaymentMethodNameEn
                )
            )
            {
                return new PaymentMethodLogic(
                    PaymentMethodID,
                    PaymentMethodNameAr,
                    PaymentMethodNameEn
                );
            }

            return null;
        }

        public static bool DeletePaymentMethod(int PaymentMethodID)
        {
            return PaymentMethodData.DeletePaymentMethod(PaymentMethodID);
        }

        public static DataTable GetAllPaymentMethods()
        {
            return PaymentMethodData.GetAllPaymentMethods();
        }

        public static bool IsPaymentMethodExists(int PaymentMethodID)
        {
            return PaymentMethodData.IsPaymentMethodExists(PaymentMethodID);
        }
    }
}
