using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuizApp.Models.Entities
{
    public class Question
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Text { get; set; }

        public List<Option> Options { get; set; } = new();

        [Required]
        public Guid CorrectOption { get; set; }
    }
}
