using System.ComponentModel.DataAnnotations;

namespace StudentMangement.Models
{
    public class newfeepayment
    {
        [Key]
        
        public int id { get; set; }
        public int studentid { get; set; }
        public string name { get; set; }
        public string fathername { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string collage { get; set; }
        public string technology { get; set; }
        public string totalFee { get; set; }
        public string regFee { get; set; }
        public string feeStatus { get; set; }
        public string remainingFee { get; set; }
        public string amount { get; set; }
        public string paymentmode { get; set; }
        public string paymentid { get; set; }
        public string date { get; set; }
        public string massage { get; set; }

    }
}
