using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentMangement.Models
{
    public class allstudents
    {
        [Key]

        public int id { get; set; }

        public string name { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string fathername { get; set; }
        public string gender { get; set; }
        public string city { get; set; }
        public string collage { get; set; }
        public string branch { get; set; }
        public string technology { get; set; }
        public string regfee { get; set; }
        public string totalfee { get; set; }
        public string mode { get; set; }
        public string? paymentid { get; set; }
        public string date { get; set; }
        public bool? recyclebin { get; set; }
        public bool? emailverification { get; set; }
        public string? otp { get; set; }

        [NotMapped]
        public string regfeestatus { get; set; }

        [NotMapped]
        public string remainingfee { get; set; }
    }
}
