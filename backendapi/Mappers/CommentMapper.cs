using backendapi.Dtos.Comment;
using backendapi.Models;

namespace backendapi.Mappers
{
    public static class CommentMapper
    {
        public static CommentDto ToCommentDto(this Comment commentModel)
        {
            return new CommentDto
            {
                Id = commentModel.Id,
                Title = commentModel.Title,
                Content = commentModel.Content,
                CreateAt = commentModel.CreatedAt,
                StockId = commentModel.StockId
            };
        }


    }
}