using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using StudentMangement.Models;
using StudentMangement.Services;
using System.Security.Cryptography.Xml;
using System.Text.RegularExpressions;

namespace StudentMangement.Controllers
{
    public class AdminController : Controller
    {
        DatabaseConnection con;

        EmailSender EmailSender;
        public AdminController(DatabaseConnection con,EmailSender EmailSender)
        {
            this.con = con;
            this.EmailSender = EmailSender;
        }

        // Session ko chal rahe hai yaha par
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (HttpContext.Session.GetString("AdminSession") == null)
            {
                context.Result = RedirectToAction("Index", "Home");
            }
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Admission()
        {
            return View();
        }

        [HttpPost]
        public IActionResult NewAdmission(allstudents data)
        {
            data.date = DateTime.Now.ToString("dd-MM-yyyy");

            var unique = con.allstudents.FirstOrDefault(x=>x.email == data.email || x.mobile == data.mobile);
            if(unique == null)
            {
                return RedirectToAction("Admission");
            }

            if(data.mode == "Cash")
            {
                data.paymentid = "Cash Payment";
                data.recyclebin = false;
                data.emailverification = false;
                con.allstudents.Add(data);
                con.SaveChanges();
                return RedirectToAction("TotalStudent");
            }
            else if(data.mode == "Online")
            {
                // Online payment
                //TempData["name"]= data.name;
                //TempData["email"]= data.email;
                //TempData["mobile"]= data.mobile;
                //TempData["regfee"] = data.regfee;
                return RedirectToAction("Payment");
            }
            else
            {
                TempData["modeerror"] = "Payment method id must";
                return RedirectToAction("Admission");
            }            
        }


        // Paymant fanction ----------------------------- Start
        public IActionResult Payment()
        {
            return View();
        }

        // Payment success 
        public IActionResult Payment_Success()
        {
            string paymentid = HttpContext.Request.Query["paymentid"];

            string email = TempData["email"].ToString();

            var data = con.allstudents.FirstOrDefault(x=>x.email == email);

            data.paymentid = paymentid;
            con.SaveChanges();
            return View();
        }

        // Payment Payment_Failed 
        public IActionResult Payment_Failed()
        {
            return View();
        }

        // Paymant fanction ----------------------------- End
        public IActionResult TotalStudent()
        {
            var data = con.allstudents.Where(x=> x.recyclebin == false).ToList();           
            return View(data);
            
        }

        // Edit data ki liye hai -------------------------------Start
        public IActionResult EditData(int id)
        {
            var data = con.allstudents.Find(id);
            return View(data);
        }

        [HttpPost]       
        public IActionResult Update(allstudents data)
        {
            data.date= DateTime.Now.ToString("dd-MM-yyyy");
            con.allstudents.Update(data);
            con.SaveChanges();
            return RedirectToAction("TotalStudent");
        }
        // Edit data ki liye hai ------------------------------ End


        // Payment Recipt

        public IActionResult Print(int id)
        {
            var data = con.allstudents.FirstOrDefault(x => x.id == id);

            if (data == null)
            {
                return RedirectToAction("TotalStudent");
            }   

            return View(data);
        }

        // Payment Recipt end
        public IActionResult RecycleBin()
        {
            var data= con.allstudents.Where(x=> x.recyclebin == true).ToList();
            return View(data);
        }

        public IActionResult DeleteStudent(int id)
        {
            var data = con.allstudents.Find(id);
            data.recyclebin = true;
            con.allstudents.Update(data);
            con.SaveChanges();
            return RedirectToAction("TotalStudent");
        }

        public IActionResult Restore(int id)
        {
            var data = con.allstudents.Find(id);
            data.recyclebin = false;
            con.allstudents.Update(data);
            con.SaveChanges();
            return RedirectToAction("TotalStudent");
        }
        public IActionResult DeletPermanent(int id)
        {
            var data = con.allstudents.Find(id);
            var feedata = con.newfeepayment.Where(x => x.studentid == id).ToList();

            foreach (var fee in feedata)
            {
                con.newfeepayment.Remove(fee);
                con.SaveChanges();
            }

            con.allstudents.Remove(data);
            con.SaveChanges();
            return RedirectToAction("RecycleBin");
        }

        // Email VarifyEmail ka bana rahe hai

        public IActionResult VarifyEmail(int id)
        {
            Random rm = new Random();
            int oldOPT = rm.Next(1000,9999);

            var data = con.allstudents.Find(id);

            string sendto = data.email;
            string subject = "Verify Student Email";
            string body = "Your Email Varification OTP is "+oldOPT+" Please Dont shere with anybody";

            EmailSender.SendMail(sendto, subject,body);

            // session ka data store

            //HttpContext.Session.SetString("oldotp", oldOPT.ToString());

            // Data base otg sql me store kar rahe hai

            data.otp = oldOPT.ToString();
            con.allstudents.Update(data);
            con.SaveChanges();


            HttpContext.Session.SetString("email", data.email);

            // restrnd otp ki liye banye hai
            ViewBag.id = id;

            return View();
        }

        [HttpPost]
        public IActionResult VerifyOTP(IFormCollection data)
        {
            string otp = data["otp"];

            // session ka otg
            //string oldotp= HttpContext.Session.GetString("oldotp");

            string email= HttpContext.Session.GetString("email");

            // sql se otd store
            string oldotp = con.allstudents.FirstOrDefault(x => x.email == email).otp;



            if (otp == oldotp)
            {
                var studentdata = con.allstudents.FirstOrDefault( x=>x.email == email);

                studentdata.emailverification = true;
                con.allstudents.Update(studentdata);
                con.SaveChanges();

                return RedirectToAction("TotalStudent");
            }
            else
            {
                TempData["err"] = "OTP did not match. please Enter a valid OTP";
                return RedirectToAction("TotalStudent");
            }
        }


        public IActionResult NewFeePayment()
        {
            return View();
        }
        [HttpPost]
        public IActionResult newfeepayment(newfeepayment data)
        {
            data.date = DateTime.Now.ToString("dd/MM/yyyy");


            if(data.paymentmode == "Cash")
            {
                data.paymentid = "Cash Payment";
                con.newfeepayment.Add(data);
                con.SaveChanges();
                return RedirectToAction("NewPaymentResult");
            }
            else if(data.paymentmode == "Online")
            {
                //data.paymentid = "Online Payment";
                //con.newfeepayment.Add(data);
                //con.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                return RedirectToAction("NewFeePayment");
            }
        }

        public IActionResult NewPaymentResult()
        {
            var data = con.newfeepayment.ToList();
            return View(data);
        }

        public IActionResult Newfeedelete(int id)
        {
            var data = con.newfeepayment.Find(id);
            con.newfeepayment.Remove(data);
            con.SaveChanges();
            return RedirectToAction("NewFeePayment");
        }


        public IActionResult Batch()
        {
            return View();
        }
        [HttpPost]
        public IActionResult batch_data(batch data)
        {
            con.batch.Add(data);
            con.SaveChanges();
            return RedirectToAction("Batch_data_show");
        }
        public IActionResult Batch_data_show()
        {
            var data = con.batch.ToList();
            return View(data);
        }
        public IActionResult Batch_Delete(int id)
        {
            var data = con.batch.Find(id);
            con.batch.Remove(data);
            con.SaveChanges();
            return RedirectToAction("Batch_data_show");
        }

        public IActionResult managebatch(int id)
        {
            var data = con.batch.Find(id);

            var data1 = con.allstudents.Where(x=> x.paymentid !=null).ToList();

                ///////////////////////////////////////

            var data2 = con.batchalloted.Where(x=> x.batchid == id).ToList(); // aj add hua hai 12 date ko

            List<batchalloted> listone = new List<batchalloted>();
            foreach(var student in data2)
            {
                //batchalloted batch = new batchalloted
                //{
                //    id = student.id,
                //    batchid = student.batchid,
                //    studentid = student.studentid,
                //    batchs = con.batch.Find(student.batchid),
                //    students = con.allstudents.Find(student.studentid)
                //};
                //listone.Add(batch);


                // seconed tarika hai ye
                student.batchs = con.batch.Find(student.batchid);
                student.students = con.allstudents.Find(student.studentid);
                listone.Add(student);
            }


            //////////////////////////////////////////////////

            managebatchmodel managebatchmodel = new managebatchmodel
            {
                batch = data,
                allstudents = data1,
                batchalloted = listone
            };
            return View(managebatchmodel);
        }

        [HttpPost]
        public IActionResult addstudentbatch(IFormCollection data)
        {
            string batchid = data["batchid"];
           var studentdata = data["studentlist"];

            List<string> stdlist = studentdata.ToList();

            foreach(var sid in stdlist)
            {
                batchalloted bt = new batchalloted
                {
                    studentid = int.Parse(sid),
                    batchid = int.Parse(batchid),

                };
                con.batchalloted.Add(bt);
                con.SaveChanges();
            }

            return RedirectToAction("managebatch", new {id = batchid});
        }
   
        public IActionResult removerfrombatch(int id)
        {
            var data = con.batchalloted.Find(id);
            con.batchalloted.Remove(data);
            con.SaveChanges();
            return RedirectToAction("Batch_data_show");
        }

        public IActionResult Attendance()
        {
            var data = con.batch.ToList();
            return View(data);
        }

        [HttpPost]  // action filter
        public IActionResult saveattendance(IFormCollection attendancedata) 
        {
            string bachid = attendancedata["batchid"];
            string date = attendancedata["date"];
            var studentids = attendancedata["studentid"];

            List<string>studentlist = studentids.ToList();

            var data1 = con.batchalloted.Where(x=> x.batchid == int.Parse(bachid)).ToList();

            string remark = "-";

            foreach (var row in data1)
            {
                if (studentlist.Contains(row.studentid.ToString()))
                {
                    remark = "P";
                }
                else
                {
                    remark = "A";
                }

                Attendence attendance1 = new Attendence
                {
                    batch_id = int.Parse(bachid),
                    student_id = row.studentid,
                    date = date,
                    remarck = remark
                };
                con.Attendence.Add(attendance1);
                con.SaveChanges();
            }
            return RedirectToAction("ShowAttendence");
        }


        public IActionResult ShowAttendence()
        {
            var data = con.batch.ToList();
            return View(data);
        }

    }
}
