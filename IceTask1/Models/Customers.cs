using Azure;
using Azure.Data.Tables;

namespace IceTask1.Models
{
    public class CustomerEntity : ITableEntity
    {
        // Required by Table Storage
        public string PartitionKey { get; set; } = "CustomerPartition";
        public string RowKey { get; set; } = Guid.NewGuid().ToString();
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        // Your fields
        public string Name { get; set; }
        public string Password { get; set; }   
        public string Email { get; set; }
    }
}
