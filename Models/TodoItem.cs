using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ToDoList.Models;




public class TodoItem
{
    public int Id { get; set; }
        [Required]
    [StringLength(100, MinimumLength = 3)]
    // [RegularExpression(@"^[A-Z]+[a-zA-Z0-9()\s-]*$")]
    public string? Title { get; set; }
     [Required]
    [StringLength(100)]
    // [RegularExpression(@"^[A-Z]+[a-zA-Z()\s-]*$")]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public bool IsDone { get; set; }

    public bool Urgent { get; set;}
}
 
