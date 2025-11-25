using Amazon.DynamoDBv2.DataModel;

namespace aloma_economy.Features.Expense;

[DynamoDBTable("Expenses")]
public class Expense
{
    [DynamoDBHashKey("id")]
    public string Id { get; set; } = string.Empty;
     
    [DynamoDBProperty]
    public string Name { get; set; } = string.Empty;
    
    [DynamoDBProperty]
    public PaymentMethod? PaymentMethod { get; set; }
    
    [DynamoDBProperty]
    public Account? Account { get; set; }
    
    [DynamoDBProperty]
    public double Amount { get; set; } = 0;
    
    [DynamoDBProperty]
    public Receiver Receiver { get; set; }
}

