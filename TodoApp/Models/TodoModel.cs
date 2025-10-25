using System.ComponentModel.DataAnnotations;

namespace TodoApp.Models
{
    public class TodoModel
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = null!;
        [Required]
        public string Description { get; set; } = null!;
        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
