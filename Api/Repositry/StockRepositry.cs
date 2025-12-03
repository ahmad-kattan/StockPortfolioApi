using Api.Data;
using Api.Helpers;
using Api.Interfaces;
using Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Api.Repositry
{
    public class StockRepositry : IStockRepositry
    {
        protected readonly ApplicationDBContext _context;

        public StockRepositry(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateStock(Stock stock)
        {
            await _context.Stocks.AddAsync(stock);
            return await Save();
        }

        public async Task<bool> DeleteStock(Stock stock)
        {
              _context.Remove(stock);
              return await Save();
        }

        public async Task<Stock?> GetBySymbolasync(string symbol)
        {
            return await _context.Stocks.
                FirstOrDefaultAsync(x=>x.Symbol.ToLower()==symbol.ToLower());
        }

        public async Task<Stock> GetStock(int id)
        {
            // return _context.Stocks.Where(x => x.Id == id).FirstOrDefault();
            return await _context.Stocks.Include(x=>x.comments).
                FirstOrDefaultAsync(x=>x.Id==id);
        }

        public async Task<ICollection<Stock>> GetStocks(QueryObject query)
        {
            var Stocks= _context.Stocks.Include(x=>x.comments).ThenInclude(x=>x.AppUser).AsQueryable();
            if (!string.IsNullOrWhiteSpace(query.CompanyName))
            {
                Stocks=Stocks.Where(x=>x.CompanyName.Contains(query.CompanyName));
            }
            if (!string.IsNullOrWhiteSpace(query.Symbol))
            {
                Stocks = Stocks.Where(x => x.Symbol.Contains(query.Symbol));
            }
            if (!string.IsNullOrWhiteSpace(query.SortBy))
            {
                if (query.SortBy.Equals("Symbol",StringComparison.OrdinalIgnoreCase))
                {
                    Stocks= query.IsDecsending? Stocks.OrderByDescending(x=>x.Symbol) 
                        : Stocks.OrderBy(x=>x.Symbol);
                }
                else if (query.SortBy.Equals("CompanyName",StringComparison.OrdinalIgnoreCase))
                {
                    Stocks = query.IsDecsending ? Stocks.OrderByDescending(x => x.CompanyName)
                       : Stocks.OrderBy(x => x.CompanyName);
                }
            }
            var SkipNumber= (query.PageNumber-1)*query.PageSize;

            return await Stocks.Skip(SkipNumber).Take(query.PageSize).ToListAsync();
        }

        public async Task<ICollection<Stock>> GetStocks()
        {
            return await _context.Stocks.Include(x=>x.comments).ToListAsync();
        }

        public async Task<bool> Save()
        {
            var saved=await _context.SaveChangesAsync();
            return saved > 0 ? true : false;
        }

        public async Task<bool> StockExists(int id)
        {
            return await _context.Stocks.AnyAsync(x => x.Id == id);
        }

        public async Task<bool> UpdateStock(Stock stock)
        {
            _context.Stocks.Update(stock);
            return await Save();

        }
    }
}
