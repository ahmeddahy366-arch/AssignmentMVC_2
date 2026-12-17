using AssignmentMVC_2.ViewModel;

namespace AssignmentMVC_2.Services.Interfaces
{
    public interface IAnalyticService
    {
       public Task<AnalyticViewModel> GetAllCountAsync(CancellationToken ct =default );
    }
}
