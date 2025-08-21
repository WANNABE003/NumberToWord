using System.ComponentModel.DataAnnotations;

namespace NumberToWord.Models
{
    public class NumberRequest
    {
        [Required]
        [Range(1, 10)]
        public int Number { get; set; }
    }
}
