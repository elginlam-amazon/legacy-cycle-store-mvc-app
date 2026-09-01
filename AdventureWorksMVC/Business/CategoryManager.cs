using AdventureWorks.Business;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Business
{
    /// <summary>
    /// Contains methods related to category data access.
    /// </summary>
    public class CategoryManager
    {
        /// <summary>
        /// Gets all main product categories including their subcategories.
        /// </summary>
        public static List<ProductCategory> GetMainCategories()
        {
            var cats = Common.DataEntities.ProductCategories
                .Include(c => c.ProductSubcategories)
                .ToList();
            return cats;
        }

        /// <summary>
        /// Gets a category by name.
        /// </summary>
        public static ProductCategory? GetCategoryByName(string name)
        {
            var cat = Common.DataEntities.ProductCategories
                .FirstOrDefault(c => c.Name == name);
            return cat;
        }

        /// <summary>
        /// Gets a product subcategory by name.
        /// </summary>
        public static ProductSubcategory? GetProductSubcategoryByName(string name)
        {
            var subcat = Common.DataEntities.ProductSubcategories
                .FirstOrDefault(c => c.Name == name);
            return subcat;
        }
    }
}
