using DigisureERP.API.API.Middleware;
using DigisureERP.API.Middleware;
using Microsoft.AspNetCore.Mvc;

using System.Security.Cryptography;
using System.Text;

namespace DigisureERP.API.Controllers
{
    [Route("swagger-auth")]
    public class SwaggerAuthController : Controller
    {
        private readonly List<string> _allowedEmails = new() 
        { 
              "manish.agarwal@bcml.in"
            , "shishir.gupta@bcml.in"
            , "vivek.agarwal@bcml.in"

            , "ds.chauhan@bcml.in"
            , "ps.poswal@bcml.in"
            , "sanjeev.srivastava@bcml.in"
            , "rajvir.singh@bcml.in"
            , "jeetendra.gupta@bcml.in"
            , "anil.tripathi@bcml.in"
            , "arun.ojha@bcml.in"
            , "anil.raj@bcml.in"
            , "rajiv.sinha@bcml.in"
            , "rajn.pandey@bcml.in"

            , "r.rasool@seksaria.in"

			, "raja@digisure.in"
            , "yograj@digisure.in"
            , "anupam@digisure.in"
			, "akash@digisure.in"
			, "support@digisure.in"
			, "mrajalko@gmail.com"
            , "nitesh@digisure.in"
        };
        private EmailHelper _emailHelper;
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost("send")]
        public IActionResult SendPassword([FromForm] string email)
        {
            if (!_allowedEmails.Contains(email.ToLower()))
            {
                TempData["Error"] = "Email not allowed";
                return RedirectToAction("Index");
            }
            string password = GetPasswordForEmail(email);

            //Send email
            _emailHelper = new EmailHelper(new ConfigurationBuilder().AddJsonFile("appsettings.json").Build());
            //_emailHelper.SendEmail($"Use this password: {password}", "Your Swagger Password", email);
            _emailHelper.SendPasswordOnEmail($"Use this password: {password}", "Your Swagger Password", email);
            TempData["Email"] = email;
            TempData["PasswordSent"] = true;
            return RedirectToAction("Index");
        }

        [HttpPost("verify")]
        public IActionResult VerifyPassword(string email, string password)
        {
            if (password == GetPasswordForEmail(email))
            {
                HttpContext.Session.SetString("SwaggerAuthenticated", "true");
                return Redirect("/swagger");
            }

            TempData["Error"] = "Invalid password";
            return RedirectToAction("Index");
        }

        private string GetPasswordForEmail(string email)
        {
            string today = DateTime.UtcNow.ToString("yyyy-MM-dd");
            string key = $"static-salt-{email.ToLower()}";
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(today));
            return Convert.ToBase64String(hash).Substring(0, 12);
        }
    }
}
