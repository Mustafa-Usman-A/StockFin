using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backendapi.Data;
using backendapi.Mappers;
using backendapi.Helpers;
using backendapi.Dtos.Comment.Stock;
using backendapi.Dtos.Stock;
using backendapi.Repository.Interface;

namespace backendapi.Controllers
{
    [Route("api/stock")]
    [ApiController]
    public class StockController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IStockRepository _stockRepo;

        public StockController(ApplicationDbContext context, IStockRepository stockRepo)
        {
            _context = context;
            _stockRepo = stockRepo;
        }

        [HttpGet("GetAllStocks")]
        public async Task<IActionResult> GetAll([FromQuery]QueryObject query)
        {
            if(!ModelState.IsValid)
            return BadRequest(ModelState);

            var stocks = await _stockRepo.GetAllAsync(query);
            var stockDto = stocks.Select(s => s.ToStockDto());
            return Ok(stockDto);
        }

        [HttpGet("GetStockbyId/{id:int}")]        
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            if(!ModelState.IsValid)
            return BadRequest(ModelState);
            
            var stock = await _stockRepo.FindByIdAsync(id);
            if (stock == null)
            {
                return NotFound("Stock not found.");
            }
            return Ok(stock.ToStockDto());
        }

        [HttpPost("CreateStock")]
        public async Task<IActionResult> Create([FromBody] CreateStockRequestDto stockDto)
        {
            if(!ModelState.IsValid)
            return BadRequest(ModelState);
            
            var stockModel = stockDto.ToStockFromCreateDto();
            await _stockRepo.CreateAsync(stockModel);
            return CreatedAtAction(nameof(GetById), new { id = stockModel.Id }, stockModel.ToStockDto());
        }

        [HttpPut("UpdateStock/{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateStockRequestDto updateDto)
        {
            if(!ModelState.IsValid)
            return BadRequest(ModelState);
            
            var stockModel = await _stockRepo.UpdateAsync(id, updateDto);
            if(stockModel == null)
            {
                return NotFound();
            }

            return Ok(stockModel.ToStockDto());
        }

        [HttpDelete("DeleteStock/{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            if(!ModelState.IsValid)
            return BadRequest(ModelState);
            
            var stockModel = await _stockRepo.DeleteAsync(id);

            if(stockModel == null)
            {
                return NotFound("Stock does not exist:int");
            }
            // return NoContent();
            return Ok("Stock Deleted Successfully!!");
        }
    }
}