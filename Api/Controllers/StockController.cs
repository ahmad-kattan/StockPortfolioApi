using Api.Data;
using Api.DTOs.Stock;
using Api.Helpers;
using Api.Interfaces;
using Api.Models;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StockController : ControllerBase
    {
        private readonly IStockRepositry _stockRepositry;
        private readonly IMapper _mapper;

        public StockController(IStockRepositry stockRepositry, IMapper mapper)
        {
            _stockRepositry = stockRepositry;
            _mapper = mapper;
        }
       
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryObject query) 
        {
        var stockMap= _mapper.Map<List<StockDto>>(await _stockRepositry.GetStocks(query));
            if (!ModelState.IsValid) 
            {
                return BadRequest(ModelState);
            }
            
            return Ok(stockMap);
        }
        [HttpGet("{idStock:int}")]
        public async Task<IActionResult> GetById([FromRoute]int idStock) 
        {
            if (!await _stockRepositry.StockExists(idStock))
                return NotFound();
            var stockMap= _mapper.Map<StockDto>(await _stockRepositry.GetStock(idStock));
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            return Ok(stockMap);
        }
        [HttpPost]
        public async Task<IActionResult> CreateStocks(CreateStockDto Createstock) 
        {
            if (Createstock==null)
                return BadRequest(ModelState);
            var stocks = await _stockRepositry.GetStocks(); 
            var stock = stocks
                .Where(x => x.Symbol.Trim().ToUpper() == Createstock.Symbol.Trim().ToUpper())
                .FirstOrDefault();

            if (stock is not null)
            {
                ModelState.AddModelError("", "Stock already exists");
                return StatusCode(422, ModelState);
            }
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var StockMap = _mapper.Map<Stock>(Createstock);

            if (!await _stockRepositry.CreateStock(StockMap))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return CreatedAtAction(nameof(GetById), new { idStock = StockMap.Id }, Createstock);
            //return Ok(StockMap);
        
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateStock(int id, [FromBody] CreateStockDto updateStock)
        {
            if (updateStock is null)
                return BadRequest(ModelState);
            if (!await _stockRepositry.StockExists(id))
                return NotFound();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existingStock=await _stockRepositry.GetStock(id);
            _mapper.Map(updateStock, existingStock);
            //var stockMap=_mapper.Map<Stock>(existingStock);
            if (!await _stockRepositry.UpdateStock(existingStock))
            {
                ModelState.AddModelError("", "Somthing went wrong updating Review");
                return StatusCode(500, ModelState);
            }
            return Ok(existingStock); 
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteStock(int id) 
        {

            if (!await _stockRepositry.StockExists(id))
                return NotFound();
            var DeletedStock = await _stockRepositry.GetStock(id);
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (!await _stockRepositry.DeleteStock(DeletedStock))
            {
                ModelState.AddModelError("", "Somthing went wrong Deleting Review");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }

    }
}
