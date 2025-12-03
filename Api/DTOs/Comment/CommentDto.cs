using System.ComponentModel.DataAnnotations;

namespace Api.DTOs.Comment
{
    public class CommentDto
    {
        public int Id { get; set; }
        [Required]
        [MinLength(5, ErrorMessage = "Title must be 5 Characters")]
        [MaxLength(280, ErrorMessage = "Title cannot be over 280 Characters")]
        public string Title { get; set; } = string.Empty;
        [Required]
        [MinLength(5, ErrorMessage = "Content must be 5 Characters")]
        [MaxLength(280, ErrorMessage = "Content cannot be over 280 Characters")]
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public string CreatedBy {  get; set; }= string.Empty;
        public int StockId { get; set; }
    }
}
