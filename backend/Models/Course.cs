using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class Course
    {
        public int Id { get; set;}

        [Required]
        public string Title { get; set;}
        public List<Lesson> lessons { get; set; }
        
    }

}
