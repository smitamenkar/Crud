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
    public class DashboardController : Controller
    {
        string cs = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public ActionResult Index()
        {
            if (Session["User"] == null)
                return RedirectToAction("Login", "Account");

            List<User> last5Users = new List<User>();
            int totalUsers = 0;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                // Get total user count
                SqlCommand countCmd = new SqlCommand("SELECT COUNT(*) FROM LoginUsers", con);
                totalUsers = Convert.ToInt32(countCmd.ExecuteScalar());

                // Get last 5 users
                SqlCommand cmd = new SqlCommand("SELECT TOP 5 * FROM LoginUsers ORDER BY CreatedDate DESC", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    last5Users.Add(new User
                    {
                        UserId = Convert.ToInt32(reader["LoginId"]),
                        UserName = reader["UserName"].ToString(),
                        Email = reader["Email"].ToString(),
                        Mobile = reader["Mobile"].ToString(),
                        Country = reader["Country"].ToString(),
                        ImagePath = reader["Image"].ToString(),
                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                    });
                }
            }

            ViewBag.TotalUsers = totalUsers;
            return View(last5Users);
        }
    }

}