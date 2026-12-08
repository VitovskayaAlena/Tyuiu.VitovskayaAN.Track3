using Microsoft.EntityFrameworkCore;
using TodoServerApp.Data;

namespace TodoServerApp.Data.Services;

public class FinanceService(ApplicationDbContext context)
{
    public Task<List<Category>> GetCategoriesAsync() =>
        context.Categories.OrderBy(x => x.Name).ToListAsync();

    public Task<List<FinancialTransaction>> GetTransactionsAsync() =>
        context.FinancialTransactions
            .OrderByDescending(x => x.Date)
            .ThenByDescending(x => x.Id)
            .ToListAsync();

    public async Task AddAsync(FinancialTransaction transaction)
    {
        context.FinancialTransactions.Add(transaction);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var transaction = await context.FinancialTransactions.FindAsync(id);
        if (transaction is not null)
        {
            context.FinancialTransactions.Remove(transaction);
            await context.SaveChangesAsync();
        }
    }
}
