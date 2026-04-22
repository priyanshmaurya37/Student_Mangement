using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentMangement.Models
{
    public class batchalloted
    {
        [Key]

        public int id {  get; set; }
        public int studentid {  get; set; }
        public int batchid {  get; set; }


        [NotMapped]
        public allstudents students {  get; set; }
        [NotMapped]
        public batch batchs { get; set; }
    }
}
