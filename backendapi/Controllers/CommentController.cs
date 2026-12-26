using backend.Repository.Interface;
using Microsoft.AspNetCore.Mvc;
using backendapi.Mappers;
using backendapi.Dtos.Comment;
using backendapi.Repository.Interface;
using backendapi.Models;

namespace backendapi.Controllers;


[Route("api/Comment")]
[ApiController]
public class CommentController : ControllerBase
{
    private readonly ICommentRepository _commentRepo;
    private readonly IStockRepository _stockRepo;
    public CommentController(ICommentRepository commentRepo, IStockRepository stockRepo)
    {
        _commentRepo = commentRepo;
        _stockRepo = stockRepo;
    }

    [HttpGet("GetAllComment")]
    public async Task<IActionResult> GetComments()
    {
        if(!ModelState.IsValid)
        return BadRequest(ModelState);

        var comments = await _commentRepo.GetCommentsAsync();
        var commentDto = comments.Select(s => s.ToCommentDto());
        return Ok(commentDto);
    }

    [HttpGet("GetCommentById/{id:int}")]
    public async Task<IActionResult> GetCommentById([FromRoute]int id)
    {
        if(!ModelState.IsValid)
        return BadRequest(ModelState);

        var existingComment = await _commentRepo.GetCommentByIdAsync(id);
        if(existingComment == null)
        {
            return NotFound("Comment not found");
        }
        
        return Ok(existingComment.ToCommentDto());
    }

    [HttpPost("CreateComment/{StockId}")]
    public async Task<IActionResult> CreateComment([FromRoute]int StockId, CreateCommentDto commentDto)
    {
        if(!ModelState.IsValid)
        return BadRequest(ModelState);
        

        if(!await _stockRepo.ExistingStock(StockId))
        {
            return BadRequest("Stock does not exist");
        }
        var comment = commentDto.ToCommentFromCreate(StockId);
        await _commentRepo.CreateCommentAsync(comment);
        return CreatedAtAction(nameof(GetCommentById), new{id = comment}, comment.ToCommentDto());
    }

    [HttpPut("UpdateComment/{id:int}")]
    public async Task<IActionResult> UpdateComment([FromRoute] int id, [FromBody] UpdateCommentRequestDto updateDto)
    {
        if(!ModelState.IsValid)
        return BadRequest(ModelState);
        
        var comment = await _commentRepo.UpdateCommentAsync(id, updateDto.ToCommentFromUpdate());
        if(comment == null)
        {
            return NotFound("Comment not found");
        }
        
        return Ok(comment.ToCommentDto());
    }


    [HttpDelete("DeleteComment/{id:int}")]
    public async Task<IActionResult> DeleteComment([FromRoute] int id)
    {
        if(!ModelState.IsValid)
        return BadRequest(ModelState);
        
        var comment = await _commentRepo.DeleteCommentAsync(id);
        if(comment == null)
        {
            return NotFound("Comment does not exist");
        }
        return Ok("Comment deleted successfully");
    }
}