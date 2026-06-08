using Amazon.DynamoDBv2.DataModel;

namespace DynamodbAws
{
    [DynamoDBTable("TestDb")]
    public class Product
    {
        [DynamoDBHashKey("Id")]
        public string? Id { get; set; } 
        [DynamoDBRangeKey("Name")]
        public string? Name { get; set; }
        [DynamoDBProperty("Barcode")]

        public string? barcode {  get; set; } 
        [DynamoDBProperty("Description")]
        public string? Description { get; set; } 
        [DynamoDBProperty("price")]
        public decimal Price { get; set; }

    }
}
