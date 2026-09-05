using System.Data;
using PropertyManagement.DataAccess;

namespace PropertyManagement.Business
{
    public class ContractStatusLogic
    {
        public enum enMode
        {
            AddNew,
            Update,
        }

        public enMode Mode { get; private set; }

        public int ContractStatusID { get; private set; }
        public string StatusNameAr { get; set; }
        public string StatusNameEn { get; set; }

        public ContractStatusLogic()
        {
            ContractStatusID = -1;
            StatusNameAr = string.Empty;
            StatusNameEn = string.Empty;
            Mode = enMode.AddNew;
        }

        private ContractStatusLogic(int ContractStatusID, string StatusNameAr, string StatusNameEn)
        {
            this.ContractStatusID = ContractStatusID;
            this.StatusNameAr = StatusNameAr;
            this.StatusNameEn = StatusNameEn;
            Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            ContractStatusID = ContractStatusData.AddContractStatus(StatusNameAr, StatusNameEn);

            return ContractStatusID != -1;
        }

        private bool _Update()
        {
            return ContractStatusData.UpdateContractStatus(
                StatusNameAr,
                StatusNameEn,
                ContractStatusID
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

        public static ContractStatusLogic Find(int ContractStatusID)
        {
            string StatusNameAr = string.Empty;
            string StatusNameEn = string.Empty;

            if (
                ContractStatusData.GetContractStatusByID(
                    ContractStatusID,
                    ref StatusNameAr,
                    ref StatusNameEn
                )
            )
            {
                return new ContractStatusLogic(ContractStatusID, StatusNameAr, StatusNameEn);
            }

            return null;
        }

        public static bool DeleteContractStatus(int ContractStatusID)
        {
            return ContractStatusData.DeleteContractStatus(ContractStatusID);
        }

        public static DataTable GetAllContractStatuses()
        {
            return ContractStatusData.GetAllContractStatuses();
        }

        public static bool IsContractStatusExists(int ContractStatusID)
        {
            return ContractStatusData.IsContractStatusExists(ContractStatusID);
        }
    }
}
