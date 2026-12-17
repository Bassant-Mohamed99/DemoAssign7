using DemoAssign2.ViewModels.Analytics;

namespace DemoAssign2.Services.interfaces
{
    public interface IAnalyticsService
    {
        Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default);
    }
}
