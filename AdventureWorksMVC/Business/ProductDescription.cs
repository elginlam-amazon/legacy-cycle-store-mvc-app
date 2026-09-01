namespace AdventureWorks.Business
{
    public partial class ProductDescription
    {
        public int ProductDescriptionID { get; set; }
        public string Description { get; set; } = string.Empty;
        public Guid rowguid { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}
