using Api.DTOs.Comment;
using Api.Extensions;
using Api.Interfaces;
using Api.Models;
using Api.Repositry;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly ICommentRepositry _commentRepositry;
        private readonly IStockRepositry _stockRepositry;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;

        public CommentController(ICommentRepositry commentRepositry,
            IStockRepositry stockRepositry, IMapper mapper,
            UserManager<AppUser> userManager)
        {
            _commentRepositry = commentRepositry;
            _stockRepositry = stockRepositry;
            _mapper = mapper;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var comment = _mapper.Map<List<CommentDto>>(await _commentRepositry.GeTAllAsync());
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(comment);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {

            if (!await _commentRepositry.CommentExists(id))
                return NotFound();
            var comment = _mapper.Map<CommentDto>(await _commentRepositry.GetByIdAsync(id));
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(comment);
        }
        [HttpPost("{StockId:int}")]
        public async Task<IActionResult> CreateComment([FromRoute] int StockId,
            CreateCommentDto commentCreate)
        {
            if (!await _stockRepositry.StockExists(StockId))
                return BadRequest("Stock does not exist");

            if (commentCreate is null)
                return BadRequest(ModelState);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var username = User.GetUsername();
            if (string.IsNullOrEmpty(username))
            {
                return Unauthorized("Invalid token: username not found");
            }
            var AppUser= await _userManager.FindByNameAsync(username);
            var commentMap = _mapper.Map<Comment>(commentCreate);
            commentMap.StockId = StockId;
            //commentMap.stock = await _stockRepositry.GetStock(StockId);
            commentMap.AppUSerId = AppUser.Id;
            commentMap.CreatedBy = AppUser.UserName;
            if (!await _commentRepositry.CreateComment(commentMap))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return Ok(commentMap);

        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateComment([FromRoute] int id,CreateCommentDto updateComment)
        {
            if (!await _commentRepositry.CommentExists(id))
                return NotFound();
            if (updateComment is null)
                return BadRequest(ModelState);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existingComment=await _commentRepositry.GetByIdAsync(id);
            _mapper.Map(updateComment, existingComment);
            existingComment.stock = await _stockRepositry.GetStock(existingComment.StockId);
            if (!await _commentRepositry.UpdateComment(existingComment))
            {
                ModelState.AddModelError("", "Somthing went wrong updating Review");
                return StatusCode(500, ModelState);
            }
            return Ok(existingComment);

        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            if (!await _commentRepositry.CommentExists(id))
                return NotFound();
            var existingComments = await _commentRepositry.GetByIdAsync(id);
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (!await _commentRepositry.DeleteComment(existingComments))
            {
                ModelState.AddModelError("", "Somthing went wrong Deleting Review");
                return StatusCode(500, ModelState);
            }
            return NoContent(); 
        }

    }
}
