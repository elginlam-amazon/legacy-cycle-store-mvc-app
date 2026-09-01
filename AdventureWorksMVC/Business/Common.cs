namespace AdventureWorks.Business
{
    /// <summary>
    /// Contains common helper methods and properties used in this application.
    /// </summary>
    public class Common
    {
        /// <summary>
        /// Connection string set at application startup (from appsettings.json).
        /// </summary>
        public static string ConnectionString { get; set; } = string.Empty;

        /// <summary>
        /// Gets the data entities context. Creates a new instance per call.
        /// The context is configured using the static ConnectionString property.
        /// </summary>
        public static CYCLE_STOREEntities DataEntities
        {
            get
            {
                return new CYCLE_STOREEntities();
            }
        }
    }
}
