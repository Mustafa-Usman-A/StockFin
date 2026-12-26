using backend.Repository.Interface;
using backendapi.Data;
using backendapi.Models;
using backendapi.Mappers;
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

    public async Task<Comment> CreateCommentAsync(Comment commentModel)
    {
        await _context.Comments.AddAsync(commentModel);
        await _context.SaveChangesAsync();
        return commentModel;
    }

    public async Task<Comment?> UpdateCommentAsync(int id, Comment commentModel)
    {
        var existingComment = await _context.Comments.FirstOrDefaultAsync(c => c.Id == id);
        if(existingComment == null)
        {
            return null;
        }
        existingComment.Title = commentModel.Title;
        existingComment.Content = commentModel.Title;

        await _context.SaveChangesAsync();
        return existingComment;
    }

    public async Task<Comment?> DeleteCommentAsync(int id)
    {
        var commentModel = await _context.Comments.FirstOrDefaultAsync(c => c.Id == id);
        if(commentModel == null)
        {
            return null;
        }

        _context.Comments.Remove(commentModel);
        await _context.SaveChangesAsync();
        return commentModel;
    }
}