using Api.Data;
using Api.Interfaces;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Repositry
{
    public class PortfolioRepository : IPortfolioRepository
    {
        private readonly ApplicationDBContext _context;

        public PortfolioRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<bool> DeleteAsync(AppUser appUser, string symbol)
        {
            var portfoliomodel = await _context.Portfolios.
                FirstOrDefaultAsync(x => x.AppUserId==appUser.Id && 
                x.Stock.Symbol.ToLower() == symbol.ToLower());
            if (portfoliomodel == null)
            {
                return false;
            }

            _context.Portfolios.Remove(portfoliomodel);
            return await Save();
        }

        public async Task<List<Stock>> GetUserPortfolio(AppUser user)
        {
            return await _context.Portfolios.Where(x=>x.AppUserId==user.Id).
                   Select(x=> new Stock 
                   { 
                     Id=x.StockId,
                     Symbol=x.Stock.Symbol,
                     CompanyName=x.Stock.CompanyName,
                     Purchase=x.Stock.Purchase,
                     LastDiv=x.Stock.LastDiv,
                     Industry=x.Stock.Industry,
                     MarketCap=x.Stock.MarketCap
                   })
                   .ToListAsync();
        }

        public async Task<bool> Save()
        {
            var saved= await _context.SaveChangesAsync();
            return saved > 0 ? true: false;
        }

        public async Task<bool> CreateAsync(Portfolio portfolio)
        {
            await _context.Portfolios.AddAsync(portfolio);
            return await Save();
        }
    }
}
