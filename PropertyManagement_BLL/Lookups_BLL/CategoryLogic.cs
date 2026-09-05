using System.Data;
using PropertyManagement.DataAccess;

namespace PropertyManagement.Business
{
    public class CategoryLogic
    {
        public enum enMode
        {
            AddNew,
            Update,
        }

        public enMode Mode { get; private set; }

        public int CategoryID { get; private set; }
        public string CategoryNameAr { get; set; }
        public string CategoryNameEn { get; set; }

        public CategoryLogic()
        {
            CategoryID = -1;
            CategoryNameAr = string.Empty;
            CategoryNameEn = string.Empty;
            Mode = enMode.AddNew;
        }

        private CategoryLogic(int CategoryID, string CategoryNameAr, string CategoryNameEn)
        {
            this.CategoryID = CategoryID;
            this.CategoryNameAr = CategoryNameAr;
            this.CategoryNameEn = CategoryNameEn;
            Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            CategoryID = CategoryData.AddCategory(CategoryNameAr, CategoryNameEn);

            return CategoryID != -1;
        }

        private bool _Update()
        {
            return CategoryData.UpdateCategory(CategoryNameAr, CategoryNameEn, CategoryID);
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

        public static CategoryLogic Find(int CategoryID)
        {
            string CategoryNameAr = string.Empty;
            string CategoryNameEn = string.Empty;

            if (CategoryData.GetCategoryByID(CategoryID, ref CategoryNameAr, ref CategoryNameEn))
            {
                return new CategoryLogic(CategoryID, CategoryNameAr, CategoryNameEn);
            }

            return null;
        }

        public static bool DeleteCategory(int CategoryID)
        {
            return CategoryData.DeleteCategory(CategoryID);
        }

        public static DataTable GetAllCategories()
        {
            return CategoryData.GetAllCategories();
        }

        public static bool IsCategoryExists(int CategoryID)
        {
            return CategoryData.IsCategoryExists(CategoryID);
        }
    }
}
