using System.ComponentModel.DataAnnotations.Schema;

namespace Api.Models
{
    [Table("Comment")]

    public class Comment
    {
        public int Id { get; set; }
        public string Title { get; set; } =string.Empty;
        public string Content {  get; set; } =string.Empty;
        public DateTime CreatedOn { get; set; }=DateTime.Now;
        public int StockId { get; set; }
        public Stock stock { get; set; }
        public string AppUSerId { get; set; }

        public AppUser AppUser { get; set; }
        public string CreatedBy { get; set; } = string.Empty;

    }
}
