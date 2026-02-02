using CrudApplication.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CrudApplication.Controllers
{
    public class AccountController : Controller
    {
        string cs = ConfigurationManager
                    .ConnectionStrings["DefaultConnection"].ConnectionString;

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(Login model)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = "SELECT COUNT(*) FROM LoginUsers WHERE UserName=@u AND Password=@p";
                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@u", model.UserName);
                cmd.Parameters.AddWithValue("@p", model.Password);

                con.Open();
                int count = (int)cmd.ExecuteScalar();

                if (count > 0)
                {
                    Session["User"] = model.UserName;
                    return RedirectToAction("Index", "Dashboard");
                }
            }

            ViewBag.Error = "Invalid Login";
            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }

}