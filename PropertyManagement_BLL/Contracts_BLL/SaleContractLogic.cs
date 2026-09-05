using System;
using System.Data;
using PropertyManagement.DataAccess;

namespace PropertyManagement.Business
{
    public class SaleContractLogic
    {
        public enum enMode
        {
            AddNew,
            Update,
        }

        public enMode Mode { get; private set; }

        public int SaleContractID { get; private set; }

        public int? PropertyID { get; set; }
        public int? CommercialPropertyID { get; set; }
        public int? ResidentialPropertyID { get; set; }

        public int ClientID { get; set; }

        public string BrokerageContractNumber { get; set; }
        public string TransferReferenceNumber { get; set; }

        public DateTime SaleDate { get; set; }

        public decimal SalePrice { get; set; }
        public decimal? DownPayment { get; set; }

        public int PaymentMethodID { get; set; }
        public int ContractStatusID { get; set; }

        public string Notes { get; set; }

        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        public int CreatedBy { get; set; }

        public SaleContractLogic()
        {
            SaleContractID = -1;

            PropertyID = null;
            CommercialPropertyID = null;
            ResidentialPropertyID = null;

            ClientID = -1;

            BrokerageContractNumber = null;
            TransferReferenceNumber = null;

            SaleDate = DateTime.Now;

            SalePrice = 0m;
            DownPayment = null;

            PaymentMethodID = -1;
            ContractStatusID = -1;

            Notes = null;

            CreatedAt = DateTime.Now;
            UpdatedAt = null;

            CreatedBy = -1;

            Mode = enMode.AddNew;
        }

        private SaleContractLogic(
            int saleContractID,
            int? propertyID,
            int? commercialPropertyID,
            int? residentialPropertyID,
            int clientID,
            string brokerageContractNumber,
            string transferReferenceNumber,
            DateTime saleDate,
            decimal salePrice,
            decimal? downPayment,
            int paymentMethodID,
            int contractStatusID,
            string notes,
            DateTime createdAt,
            DateTime? updatedAt,
            int createdBy
        )
        {
            SaleContractID = saleContractID;

            PropertyID = propertyID;
            CommercialPropertyID = commercialPropertyID;
            ResidentialPropertyID = residentialPropertyID;

            ClientID = clientID;

            BrokerageContractNumber = brokerageContractNumber;
            TransferReferenceNumber = transferReferenceNumber;

            SaleDate = saleDate;

            SalePrice = salePrice;
            DownPayment = downPayment;

            PaymentMethodID = paymentMethodID;
            ContractStatusID = contractStatusID;

            Notes = notes;

            CreatedAt = createdAt;
            UpdatedAt = updatedAt;

            CreatedBy = createdBy;

            Mode = enMode.Update;
        }

        // =========================
        // Save
        // =========================

        private bool _AddNew()
        {
            SaleContractID = SaleContractData.AddSaleContract(
                PropertyID,
                CommercialPropertyID,
                ResidentialPropertyID,
                ClientID,
                BrokerageContractNumber,
                TransferReferenceNumber,
                SaleDate,
                SalePrice,
                DownPayment,
                PaymentMethodID,
                ContractStatusID,
                Notes,
                CreatedAt,
                CreatedBy
            );

            return SaleContractID != -1;
        }

        private bool _Update()
        {
            UpdatedAt = DateTime.Now;

            return SaleContractData.UpdateSaleContract(
                PropertyID,
                CommercialPropertyID,
                ResidentialPropertyID,
                ClientID,
                BrokerageContractNumber,
                TransferReferenceNumber,
                SaleDate,
                SalePrice,
                DownPayment,
                PaymentMethodID,
                ContractStatusID,
                Notes,
                UpdatedAt,
                SaleContractID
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

            if (SalePrice <= 0)
                return false;

            if (DownPayment.HasValue && (DownPayment.Value < 0 || DownPayment.Value > SalePrice))
            {
                return false;
            }

            if (PaymentMethodID <= 0)
                return false;

            if (ContractStatusID <= 0)
                return false;

            if (Mode == enMode.AddNew && CreatedBy <= 0)
            {
                return false;
            }

            if (Mode == enMode.Update && SaleContractID <= 0)
            {
                return false;
            }

            int? excludedSaleContractID = Mode == enMode.Update ? SaleContractID : (int?)null;

            if (
                SaleContractData.HasBlockingSaleContract(
                    PropertyID,
                    CommercialPropertyID,
                    ResidentialPropertyID,
                    excludedSaleContractID
                )
            )
            {
                return false;
            }

            if (
                SaleContractData.HasConflictingRentalContract(
                    PropertyID,
                    CommercialPropertyID,
                    ResidentialPropertyID,
                    SaleDate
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

        // =========================
        // Find
        // =========================

        public static SaleContractLogic Find(int saleContractID)
        {
            int? propertyID = null;
            int? commercialPropertyID = null;
            int? residentialPropertyID = null;

            int clientID = -1;

            string brokerageContractNumber = null;
            string transferReferenceNumber = null;

            DateTime saleDate = DateTime.Now;

            decimal salePrice = 0m;
            decimal? downPayment = null;

            int paymentMethodID = -1;
            int contractStatusID = -1;

            string notes = null;

            DateTime createdAt = DateTime.Now;
            DateTime? updatedAt = null;

            int createdBy = -1;

            if (
                SaleContractData.GetSaleContractByID(
                    saleContractID,
                    ref propertyID,
                    ref commercialPropertyID,
                    ref residentialPropertyID,
                    ref clientID,
                    ref brokerageContractNumber,
                    ref transferReferenceNumber,
                    ref saleDate,
                    ref salePrice,
                    ref downPayment,
                    ref paymentMethodID,
                    ref contractStatusID,
                    ref notes,
                    ref createdAt,
                    ref updatedAt,
                    ref createdBy
                )
            )
            {
                return new SaleContractLogic(
                    saleContractID,
                    propertyID,
                    commercialPropertyID,
                    residentialPropertyID,
                    clientID,
                    brokerageContractNumber,
                    transferReferenceNumber,
                    saleDate,
                    salePrice,
                    downPayment,
                    paymentMethodID,
                    contractStatusID,
                    notes,
                    createdAt,
                    updatedAt,
                    createdBy
                );
            }

            return null;
        }

        // =========================
        // Public Methods
        // =========================

        public static bool DeleteSaleContract(int saleContractID)
        {
            return SaleContractData.DeleteSaleContract(saleContractID);
        }

        public static DataTable GetAllSaleContracts()
        {
            return SaleContractData.GetAllSaleContracts();
        }

        public static DataTable GetSaleContractDisplayInfo(int saleContractID)
        {
            return SaleContractData.GetSaleContractDisplayInfo(saleContractID);
        }

        public static bool IsSaleContractExists(int saleContractID)
        {
            return SaleContractData.IsSaleContractExists(saleContractID);
        }
    }
}
