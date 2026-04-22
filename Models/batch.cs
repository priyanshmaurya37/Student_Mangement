using System.ComponentModel.DataAnnotations;

namespace StudentMangement.Models
{
    public class batch
    {
        [Key]
        public int id { get; set; }
        public string batch_name { get; set; }
        public string techer { get; set; }
        public string batch_description { get; set; }
    }
}