using BulkUploadAndExportWithHelpOfExcell.Models;
using BulkUploadAndExportWithHelpOfExcell.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace BulkUploadAndExportWithHelpOfExcell.Controllers
{
    public class AccountController : Controller
    {
        //private DbHelper db = new DbHelper();
        private readonly DbHelper _db;
        public AccountController(DbHelper dbHelper ) 
        { _db = dbHelper;
        }

        // GET: Login
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(UserModel model)
        {
            if (ModelState.IsValid)
            {
                bool isValid = _db.ValidateUser(model.Username, model.Password);

                if (isValid)
                {
                    // ✅ Store username in session (ASP.NET Core way)
                    HttpContext.Session.SetString("Username", model.Username);
                    return RedirectToAction("Index", "Client");
                }

                ViewBag.ErrorMessage = "Invalid Username or Password";
            }
            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // ✅ Clears session
            return RedirectToAction("Login");
        }
    }
}
