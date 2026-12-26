using System.ComponentModel.DataAnnotations;

namespace backendapi.Dtos.Comment;
public class UpdateCommentRequestDto
{
    [Required]
    [MinLength(5, ErrorMessage ="Minimum characters for a title is 5 words")]
    [MaxLength(280, ErrorMessage ="Maximum characters for a title is 280 words")]
    public string Title{get; set;} = string.Empty;
    [Required]
    [MinLength(5, ErrorMessage ="Minimum characters for a content is 5 words")]
    [MaxLength(280, ErrorMessage ="Maximum characters for a content is 280 words")]
    public string Content{get; set;} = string.Empty;
}