using System.ComponentModel.DataAnnotations;

namespace StudentMangement.Models
{
    public class contact
    {
        [Key]

        public int id { get; set; }

        public string? name { get; set; }

        public string? mobile {  get; set; }
        public string? email { get; set; }
        public string? course { get; set; }
        public string? massage { get; set; }
    }
}
