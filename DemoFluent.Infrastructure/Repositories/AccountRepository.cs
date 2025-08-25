using DemoFluent.Domain.Entities;
using DemoFluent.Domain.Interfaces;
using DemoFluent.Infrastructure.Data.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DemoFluent.Infrastructure.Data.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly AppDbContext _context;

    public AccountRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Account account, CancellationToken cancellationToken)
    {
        await _context.Accounts.AddAsync(account, cancellationToken);
    }

    public async Task<Account?> FindByIdAsync(Guid accountId, CancellationToken cancellationToken)
    {
        return await _context.Accounts.FindAsync(new object[] { accountId }, cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid accountId)
    {
        return await _context.Accounts.AnyAsync(a => a.Id == accountId);
    }

    public async Task<bool> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }
}
