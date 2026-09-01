namespace AdventureWorks.Business
{
    public partial class ProductSubcategory
    {
        public ProductSubcategory()
        {
            this.Products = new HashSet<Product>();
        }

        public int ProductSubcategoryID { get; set; }
        public int ProductCategoryID { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid rowguid { get; set; }
        public DateTime ModifiedDate { get; set; }

        public virtual ProductCategory? ProductCategory { get; set; }
        public virtual ICollection<Product> Products { get; set; }
    }
}
