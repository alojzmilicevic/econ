namespace aloma_economy.Features.Expense;

public interface IExpenseService
{
    Task<Expense?> GetExpenseAsync(string id);
    Task<List<Expense>> GetAllExpensesAsync();
    Task<Expense> CreateExpenseAsync(Expense expense);
    Task<Expense> UpdateExpenseAsync(Expense expense);
    Task DeleteExpenseAsync(string id);
}

public class ExpenseService(IExpenseStore store) : IExpenseService
{
    public async Task<Expense?> GetExpenseAsync(string id)
    {
        return await store.GetByIdAsync(id);
    }

    public async Task<List<Expense>> GetAllExpensesAsync()
    {
        return await store.GetAllAsync();
    }

    public async Task<Expense> CreateExpenseAsync(Expense expense)
    {
        if (string.IsNullOrEmpty(expense.Id))
        {
            expense.Id = Guid.NewGuid().ToString();
        }
        return await store.CreateAsync(expense);
    }

    public async Task<Expense> UpdateExpenseAsync(Expense expense)
    {
        return await store.UpdateAsync(expense);
    }

    public async Task DeleteExpenseAsync(string id)
    {
        await store.DeleteAsync(id);
    }
}

