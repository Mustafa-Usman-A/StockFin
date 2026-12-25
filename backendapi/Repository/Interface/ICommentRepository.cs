using backendapi.Data;
using backendapi.Models;

namespace backend.Repository.Interface;
public interface ICommentRepository
{
    Task<List<Comment>> GetCommentsAsync();
    Task<Comment?> GetCommentByIdAsync(int id);
    Task<Comment> CreateCommentAsync(Comment comment);
    Task<Comment> UpdateCommentAsync();
    Task<Comment?> DeleteComment(int id);
}