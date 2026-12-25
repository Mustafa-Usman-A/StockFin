using backend.Repository.Interface;
using backendapi.Data;
using backendapi.Models;
using Microsoft.EntityFrameworkCore;

namespace backendapi.Repository.Implementation;
public class CommentRepository : ICommentRepository
{
    private readonly ApplicationDbContext _context;
    public CommentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Comment>> GetCommentsAsync()
    {
        return await _context.Comments.ToListAsync();
    }

    public async Task<Comment?> GetCommentByIdAsync(int id)
    {
        var existingComment = await _context.Comments.FirstOrDefaultAsync(z => z.Id == id);
        if(existingComment == null)
        {
            return null;
        }
        return existingComment;
    }

    public async Task<Comment> CreateCommentAsync(Comment comment)
    {
        await _context.Comments.AddAsync(comment);
        await _context.SaveChangesAsync();
        return comment;
    }

    public Task<Comment> UpdateCommentAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Comment?> DeleteComment(int id)
    {
        throw new NotImplementedException();
    }
}