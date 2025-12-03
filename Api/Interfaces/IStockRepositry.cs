using Api.Helpers;
using Api.Models;

namespace Api.Interfaces
{
    public interface IStockRepositry
    {
        public Task<ICollection<Stock>> GetStocks();
        public Task<ICollection<Stock>>  GetStocks(QueryObject query);
        public Task<Stock?> GetStock(int id);
        public Task<Stock?> GetBySymbolasync(string symbol); 
        public Task<bool> StockExists(int id);
        public Task<bool> CreateStock(Stock stock);
        public Task<bool> UpdateStock(Stock stock);
        public Task<bool> DeleteStock(Stock stock);
        public Task<bool> Save();
    }
}
