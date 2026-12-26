using System.ComponentModel.DataAnnotations;
using Microsoft.Identity.Client.NativeInterop;

namespace backendapi.Dtos.Comment
{
    
    public class CreateCommentDto
    {
        [Required]
        [MinLength(5, ErrorMessage ="Minimum characters for a title is 5 words")]
        [MaxLength(280, ErrorMessage ="Maximum characters for a title is 280 words")]
        public string? Title{get; set;}
        [Required]
        [MinLength(5, ErrorMessage ="Minimum characters for a comment is 5 words")]
        [MaxLength(280, ErrorMessage ="Maximum characters for a comment is 280 words")]
        public string? Content{get; set;} 
    }
}