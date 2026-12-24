using System.ComponentModel.DataAnnotations;

namespace MyGoalsApi1.Dtos
{
    public class UpdateGoalDto
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;
        public bool IsDone { get; set; }
    }
}
