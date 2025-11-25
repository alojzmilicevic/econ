using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;

namespace aloma_economy.Features.Expense;

public interface IExpenseStore
{
    Task<Expense?> GetByIdAsync(string id);
    Task<List<Expense>> GetAllAsync();
    Task<Expense> CreateAsync(Expense expense);
    Task<Expense> UpdateAsync(Expense expense);
    Task DeleteAsync(string id);
}

public class ExpenseStore(IDynamoDBContext context) : IExpenseStore
{
    public async Task<Expense?> GetByIdAsync(string id)
    {
        return await context.LoadAsync<Expense>(id);
    }

    public async Task<List<Expense>> GetAllAsync()
    {
        var conditions = new List<ScanCondition>();
        var expenses = await context.ScanAsync<Expense>(conditions).GetRemainingAsync();
        return expenses;
    }

    public async Task<Expense> CreateAsync(Expense expense)
    {
        await context.SaveAsync(expense);
        return expense;
    }

    public async Task<Expense> UpdateAsync(Expense expense)
    {
        await context.SaveAsync(expense);
        return expense;
    }

    public async Task DeleteAsync(string id)
    {
        await context.DeleteAsync<Expense>(id);
    }
}

