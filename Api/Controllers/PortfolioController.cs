using Api.Extensions;
using Api.Interfaces;
using Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PortfolioController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IStockRepositry _stockRepositry;
        private readonly IPortfolioRepository _portfolioRepository;

        public PortfolioController(UserManager<AppUser> userManager, 
            IStockRepositry stockRepositry,IPortfolioRepository portfolioRepository)
        {
            _userManager = userManager;
            _stockRepositry = stockRepositry;
            _portfolioRepository = portfolioRepository;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetUserPorfolio()
        {
            var username = User.GetUsername();
            if (string.IsNullOrEmpty(username))
                {
                return Unauthorized("Invalid token: username not found");
                }
            var appUser=await _userManager.FindByNameAsync(username);
            var userportfolio= await _portfolioRepository.GetUserPortfolio(appUser);
            return Ok (userportfolio);
        }
        [HttpPost("{symbol}")]
        [Authorize]
        public async Task<IActionResult> AddPortfolio(string symbol)
        {
            var username= User.GetUsername();
            if (string.IsNullOrEmpty(username))
            {
                return Unauthorized("Invalid token: username not found");
            }
            var appuser=await _userManager.FindByNameAsync(username);
            var stock= await _stockRepositry.GetBySymbolasync(symbol);
            if (stock == null)
                return BadRequest("stock not found");
            var userportfolio = await _portfolioRepository.GetUserPortfolio(appuser);
            if (userportfolio.Any(x => x.Symbol.ToLower() == symbol.ToLower()))
                return BadRequest("Cannot add same stock to portfolio");
            var portfolioModel = new Portfolio
            { 
            StockId = stock.Id,
            AppUserId= appuser.Id
            };

            await _portfolioRepository.CreateAsync(portfolioModel);
            if (portfolioModel == null)
            {
                return StatusCode(500, "could not create ");
            }
            else
                return Created(); 
        }
        [HttpDelete("{symbol}")]
        [Authorize]
        public async Task<IActionResult>Deleteportfolio(string symbol)
        {
            var username=User.GetUsername();

            if (string.IsNullOrEmpty(username))
            {
                return Unauthorized("Invalid token: username not found");
            }

            var appuser = await _userManager.FindByNameAsync(username);
            var userPortfolio=await _portfolioRepository.GetUserPortfolio(appuser);
            var filteredStock=userPortfolio.Where(s=>s.Symbol.ToLower() == symbol.ToLower()).ToList();
            if (filteredStock.Count == 1)
            {
                await _portfolioRepository.DeleteAsync(appuser, symbol);
            }
            else
                return BadRequest("stock not in your portfolio");
            return Ok();
          

        }
    }
}
