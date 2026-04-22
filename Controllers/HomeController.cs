using Microsoft.AspNetCore.Mvc;
using StudentMangement.Models;
using StudentMangement.Services;

namespace StudentMangement.Controllers
{
    public class HomeController : Controller
    {
        DatabaseConnection connection; // oops me esko propety kahte hai
        EmailSender emailSender;

        public HomeController(DatabaseConnection db, EmailSender emilSender)   
        {
            connection = db;
            emailSender = emilSender;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Savedata(admin data)
        {
            var olddata = connection.admin.FirstOrDefault(x => x.email == data.email && x.password == data.password);
            if(olddata != null)
            {
                //return Content("login successfully");

                HttpContext.Session.SetString("AdminSession",data.email);

                return RedirectToAction("Index","Admin");
            }
            else
            {
                return Content("Login Faild");

            }
        }

        // forget password code 
        public IActionResult Forget()
        {
            return View();
        }
        [HttpPost]
        public IActionResult VerifyEmail(IFormCollection data)
        {
            string email = data["email"];
            var oldemail = connection.admin.FirstOrDefault(x=>x.email == email);
            if(oldemail != null)
            {
                HttpContext.Session.SetString("email", email);

                Random rm = new Random();
                int OTP = rm.Next(1000, 9999);

                

                string sendto = email;
                string subject = "Froget Password OTP";
                string body = "Your Froget Varification OTP is " + OTP + " Please Dont shere with anybody";

                //EmailSender sender = new EmailSender();

                emailSender.SendMail(sendto, subject,body);
                HttpContext.Session.SetString("oldotp", OTP.ToString());
                //HttpContext.Session.SetString("email", email);

                return RedirectToAction("verifyOTP");
            }
            else
            {
                return RedirectToAction("Forget");
            }
        }

        public IActionResult verifyOTP()
        {

            ViewBag.email = HttpContext.Session.GetString("email");

            //string email = HttpContext.Session.GetString("email");
            //var data = connection.admin.FirstOrDefault(x => x.email == email);
            //return View(data);

           return View();

        }

        [HttpPost]

        public IActionResult CheckOTP(IFormCollection data)
        {
            string userOtp = data["OTP"];
            string oldotp = HttpContext.Session.GetString("oldotp");
            if (userOtp == oldotp)
            {
                return RedirectToAction("ChangePassword");
            }
            else
            {
                return Content("Old enterd by you is not correct");
            }
        }

        public IActionResult ChangePassword()
        {
            return View();
        }

        public IActionResult updatepassword(IFormCollection data)
        {
            string pass = data["pass"];

            string email = HttpContext.Session.GetString("email");

            var userdata = connection.admin.FirstOrDefault(x => x.email == email);

            userdata.password = pass;

            connection.admin.Update(userdata);
            connection.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}
