using System;
using System.Linq.Expressions;
using DemoAssign2.Context;
using DemoAssign2.Enteties;
using DemoAssign2.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;


public class PlanRepository : IPlanRepository
{
    private GymDbContext _dbContext;

    public PlanRepository(GymDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<Plans>> GetAllAsync(Expression<Func<Plans,bool>>? predicate= null,CancellationToken ct = default)
    {
        IQueryable<Plans> query = _dbContext.Plans;
        if(predicate is not null) query = query.Where(predicate);
        return await query.ToListAsync(ct);
    }


    public async Task<Plans?> GetPlanByIdAsync(int id, CancellationToken ct = default)
    {
        return await _dbContext.Plans.FindAsync([id], ct);
    }

    public async Task<int> UpdatedAsync(CancellationToken ct)
    {
        try
        {
            return await _dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine(ex);
            return 0;
        }
    }
}
