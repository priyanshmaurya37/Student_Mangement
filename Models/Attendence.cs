using System.ComponentModel.DataAnnotations;

namespace StudentMangement.Models
{
    public class Attendence
    {
        [Key]
        public int id { get; set; }
        public int batch_id { get; set; }
        public int student_id { get; set; }
        public string date { get; set; }
        public string remarck { get; set; }
    }
}
