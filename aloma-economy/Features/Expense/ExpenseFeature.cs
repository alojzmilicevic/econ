using Microsoft.Extensions.DependencyInjection;

namespace aloma_economy.Features.Expense;

public static class ExpenseFeature
{
    public static IServiceCollection AddExpenseFeature(this IServiceCollection services)
    {
        services.AddScoped<IExpenseStore, ExpenseStore>();
        services.AddScoped<IExpenseService, ExpenseService>();
        
        return services;
    }
}

