using Api.Models;

namespace Api.Interfaces
{
    public interface IPortfolioRepository
    {
        Task<List<Stock>> GetUserPortfolio(AppUser user);
        Task<bool> CreateAsync(Portfolio portfolio);
        Task<bool> DeleteAsync(AppUser appUser, string symbol);
        Task<bool> Save();
    }
}
