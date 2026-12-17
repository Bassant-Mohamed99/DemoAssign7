using DemoAssign2.Enteties;
using System.Linq.Expressions;

namespace DemoAssign2.Repositories.Interfaces
{
	public interface IPlanRepository
	{
	Task<IEnumerable<Plans>> GetAllAsync(Expression<Func<Plans,bool>>? predicate= null,CancellationToken ct = default);
		Task<Plans?> GetPlanByIdAsync(int id, CancellationToken ct = default);
		Task<int> UpdatedAsync(CancellationToken ct);
    }
}