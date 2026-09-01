using AdventureWorks.Business;
using Microsoft.EntityFrameworkCore;

namespace EpicAdventureWorks
{
    /// <summary>
    /// Provides product data access methods.
    /// </summary>
    public class ProductManager
    {
        /// <summary>
        /// Get Product's SubCategory
        /// </summary>
        public static List<ProductCategory> GetCategory(int categoryId)
        {
            List<ProductCategory> catList = new List<ProductCategory>();
            return catList;
        }

        /// <summary>
        /// Gets the product by name.
        /// </summary>
        public static Product? GetProductByName(string name)
        {
            var product = from p in Common.DataEntities.Products
                          where p.Name == name
                          select p;
            return product.FirstOrDefault();
        }

        /// <summary>
        /// Get product by category
        /// </summary>
        public static IQueryable<Product> GetProductByCategory(ProductSubcategory category)
        {
            IQueryable<Product> prodList;
            prodList = from p in Common.DataEntities.Products
                       where p.ProductSubcategory != null
                             && p.ProductSubcategory.ProductSubcategoryID == category.ProductSubcategoryID
                       select p;
            return prodList;
        }

        /// <summary>
        /// Get product by ProductId
        /// </summary>
        public static Product? GetProductByProductId(int prodId)
        {
            var prods = from p in Common.DataEntities.Products
                        where p.ProductID == prodId
                        select p;
            return prods.FirstOrDefault();
        }

        /// <summary>
        /// Get product by ProductId using provided context
        /// </summary>
        public static Product? GetProductByProductId(int prodId, CYCLE_STOREEntities entities)
        {
            var prods = from p in entities.Products
                        where p.ProductID == prodId
                        select p;
            return prods.FirstOrDefault();
        }

        /// <summary>
        /// Get Product's Colors By category
        /// </summary>
        public static List<string> GetProductColor(int categoryId)
        {
            var colorList = (from p in Common.DataEntities.Products
                             where p.Color != null
                                   && p.ProductSubcategory != null
                                   && p.ProductSubcategory.ProductSubcategoryID == categoryId
                             orderby p.Color
                             select p.Color!).Distinct().ToList();
            return colorList;
        }

        /// <summary>
        /// Get Product's Weights By category
        /// </summary>
        public static List<decimal?> GetProductWeight(int categoryId)
        {
            var weightList = (from p in Common.DataEntities.Products
                              where p.ProductSubcategory != null
                                    && p.ProductSubcategory.ProductSubcategoryID == categoryId
                                    && p.Weight != null
                              orderby p.Weight
                              select p.Weight).Distinct().ToList();
            return weightList;
        }

        /// <summary>
        /// Get Product's Weights By category as strings
        /// </summary>
        public static List<string> GetProductWeightString(int categoryId)
        {
            return new List<string>();
        }

        /// <summary>
        /// Get Product's Sizes By category
        /// </summary>
        public static List<string> GetProductSize(int categoryId)
        {
            var sizeList = (from p in Common.DataEntities.Products
                            where p.Size != null
                                  && p.ProductSubcategory != null
                                  && p.ProductSubcategory.ProductSubcategoryID == categoryId
                            orderby p.Size
                            select p.Size!).Distinct().ToList();
            return sizeList;
        }

        /// <summary>
        /// Get Product's Description
        /// </summary>
        public static string? GetProductDesc(int descId)
        {
            var descList = from pd in Common.DataEntities.ProductDescriptions
                           where pd.ProductDescriptionID == descId
                           select pd.Description;
            return descList.FirstOrDefault();
        }
    }
}
