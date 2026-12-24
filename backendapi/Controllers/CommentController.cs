using backendapi.Repository.Implementation;
using backendapi.Repository.Interface;
using backendapi.Models;
using backendapi.Data;
using backend.Repository.Interface;
using Microsoft.AspNetCore.Mvc;
using backendapi.Mappers;

namespace backendapi.Controllers;


[Route("api/Comment")]
[ApiController]
public class CommentController : ControllerBase
{
    private readonly ICommentRepository _commentRepo;
    public CommentController(ICommentRepository commentRepo)
    {
        _commentRepo = commentRepo;
    }

    [HttpGet("GetAllComment")]
    public async Task<IActionResult> GetComments()
    {
        var comments = await _commentRepo.GetCommentsAsync();
        var commentDto = comments.Select(s => s.ToCommentDto());
        return Ok(commentDto);
    }
}