using Microsoft.AspNetCore.Mvc;
using StudentMangement.Models;
using System.Xml.Linq;

namespace StudentMangement.Controllers
{
    [Route("/api/[Controller]")]
    [ApiController]

    public class AdminApiController : Controller
    {
        DatabaseConnection con;
        public AdminApiController(DatabaseConnection con)
        {
            this.con = con;
        }

        [HttpGet("studentdata/{id}")]
        public  IActionResult getstudentById(int id)
        {
            var student = con.allstudents.Find(id);

            var newfeepayemt = con.newfeepayment.Where(x=> x.studentid == id).ToList();
            int amountpaid = 0;

            foreach(var payment in newfeepayemt)
            {
                amountpaid += int.Parse(payment.amount);
            }

            if(student != null)
            {
                if (student.paymentid != null)
                {
                    student.regfeestatus = "Success";
                    student.remainingfee = (int.Parse(student.totalfee) - int.Parse(student.regfee) - amountpaid).ToString();
                }
                else
                {
                    student.regfeestatus = "Failed";
                }
                return Ok(student);
            }

            else
            {
                return Content("data not faund");
            }
          
        }

        [HttpGet("getstudentdata/{id}")]
        public IActionResult getStudent(int id)
        {
            var data = con.batchalloted.Where(x=> x.batchid == id).ToList();

            List<batchalloted> data1 = new List<batchalloted>();
            foreach(var row in data)
            {
                row.students = con.allstudents.Find(row.studentid);
                row.batchs = con.batch.Find(row.batchid);
                data1.Add(row);
            }
            return Ok(data);
        }

        [HttpPost("ShowAttendence")]
        public  string ShowAttendence([FromForm]attendancemodel data)
        {

            var batchid = data.batchid;
            var month = data.month;
            var year = data.year;
            
            var daysinmonth = DateTime.DaysInMonth(int.Parse(year), int.Parse(month));

            var table = "<table class='table table-hover table-bordered table-striped'>";
            table += "<tr class='table-dark'>";
            for(int i=0; i<=daysinmonth; i++)
            {
                if (i == 0)
                {
                    table += "<th>Student Name</th>";

                }
                else
                {
                    table += "<th>" + i + "</th>";
                }
            }
            table += "</tr>";

            var attendencedata = con.Attendence.Where(x=>x.batch_id == int.Parse(data.batchid)).ToList();


            // Student data for this batch
            var studentdata = con.batchalloted.Where(x=> x.batchid == int.Parse(data.batchid)).ToList();

            List<batchalloted> studentdata1 = new List<batchalloted>();

            foreach(var row in studentdata)
            {
                row.students = con.allstudents.Find(row.studentid);
                row.batchs = con.batch.Find(row.batchid);
                studentdata1.Add(row);
            }

            foreach(var stdata in studentdata1)
            {
                table += "<tr>";
                for(int i=0; i<=daysinmonth; i++)
                {
                    if(i == 0)
                    {
                        table += "<td>" + stdata.students.name + "</td>";
                    }
                    else
                    {
                        string date = year + "-" + month + "-" + gettwodigit(i.ToString());
                        var dateinfo = con.Attendence.FirstOrDefault(x=>x.date== date && x.student_id == stdata.studentid);
                        string remarck = "-";

                        if (dateinfo != null)
                        {
                            if (dateinfo.remarck == "P")
                            {
                                remarck = "P";
                                table += "<td class='text-success'>" + remarck + "</td>";
                            }
                            else if (dateinfo.remarck == "A")
                            {
                                remarck = "A";
                                table += "<td class='text-danger'>" + remarck + "</td>";
                            }
                        }
                        else
                        {
                            table += "<td>" + remarck + "</td>";
                        }
                    }
                }

                table += "</tr>";

            }
            table += "</table>";

            return table;
        }
        public string gettwodigit(string num)
        {
            if(int.Parse(num) < 10)
            {
                return "0" + num;
            }
            else
            {
                return num; 
            }
        }

    }

    public class attendancemodel
    {
        public string batchid { get; set; }
        public string month { get; set; }
        public string year { get; set; }
    }

}
