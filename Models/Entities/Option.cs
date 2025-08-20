using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuizApp.Models.Entities
{
    public class Option
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Text { get; set; }

        [ForeignKey("Question")]
        public Guid QuestionId { get; set; }

        public Question Question { get; set; }
    }
}
