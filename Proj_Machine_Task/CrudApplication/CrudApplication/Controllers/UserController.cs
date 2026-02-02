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
    public class UserController : Controller
    {
        // Connection string from Web.config
        string cs = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        // GET: /User/Create
        public ActionResult Create()
        {
            // Check if user is logged in
            if (Session["User"] == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        // POST: /User/Create
        [HttpPost]
        public ActionResult Create(User model, HttpPostedFileBase image)
        {
            string path = null;

            if (image != null && image.ContentLength > 0)
            {
                string uploadsFolder = Server.MapPath("~/Uploads/");
                if (!System.IO.Directory.Exists(uploadsFolder))
                    System.IO.Directory.CreateDirectory(uploadsFolder);

                string fileName = Guid.NewGuid() + "_" + System.IO.Path.GetFileName(image.FileName);
                path = "/Uploads/" + fileName;

                // Save the file
                image.SaveAs(System.IO.Path.Combine(uploadsFolder, fileName));
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"INSERT INTO LoginUsers 
                         (UserName, Password, Email, Mobile, Country, Image, CreatedDate)
                         VALUES (@UserName, @Password, @Email, @Mobile, @Country, @Image, @CreatedDate)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@UserName", model.UserName);
                cmd.Parameters.AddWithValue("@Password", "default123"); // or model.Password
                cmd.Parameters.AddWithValue("@Email", model.Email ?? "");
                cmd.Parameters.AddWithValue("@Mobile", model.Mobile ?? "");
                cmd.Parameters.AddWithValue("@Country", model.Country ?? "");
                cmd.Parameters.AddWithValue("@Image", path ?? ""); // <-- save path here
                cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("List");
        }

      


    // GET: /User/List
    public ActionResult List()
        {
            if (Session["User"] == null)
                return RedirectToAction("Login", "Account");

            List<User> users = new List<User>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT * FROM LoginUsers ORDER BY CreatedDate DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    users.Add(new User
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

            return View(users);
        }

        // GET: User/Edit/5
        public ActionResult Edit(int id)
        {
            User user = null;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = "SELECT * FROM LoginUsers WHERE LoginId=@id";
                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    user = new User
                    {
                        UserId = Convert.ToInt32(rdr["LoginId"]),
                        UserName = rdr["UserName"].ToString(),
                        Email = rdr["Email"].ToString(),
                        Mobile = rdr["Mobile"].ToString(),
                        Country = rdr["Country"].ToString(),
                        ImagePath = rdr["Image"] != DBNull.Value ? rdr["Image"].ToString() : "" // safe
                    };
                }
            }

            if (user == null)
                return HttpNotFound();

            return View(user);
        }

        // POST: User/Edit/5
        [HttpPost]
        public ActionResult Edit(User model, HttpPostedFileBase image)
        {
            // Start with old image path
            string path = model.ImagePath;

            // If user uploaded a new image
            if (image != null && image.ContentLength > 0)
            {
                path = "/Uploads/" + image.FileName;
                image.SaveAs(Server.MapPath(path));
            }

            // Ensure path is never null
            if (string.IsNullOrEmpty(path))
                path = ""; // or null if DB allows

            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = @"UPDATE LoginUsers SET 
                                UserName=@u, 
                                Email=@e, 
                                Mobile=@m, 
                                Country=@c, 
                                Image=@i
                             WHERE LoginId=@id";

                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@u", model.UserName);
                cmd.Parameters.AddWithValue("@e", model.Email);
                cmd.Parameters.AddWithValue("@m", model.Mobile);
                cmd.Parameters.AddWithValue("@c", model.Country);
                cmd.Parameters.AddWithValue("@i", (object)path ?? DBNull.Value); // safe for null
                cmd.Parameters.AddWithValue("@id", model.UserId);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("List");
        }
        // GET: User/Delete/5
        public ActionResult Delete(int id)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = "DELETE FROM LoginUsers WHERE LoginId=@id";
                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            // After deletion, redirect back to user list
            return RedirectToAction("List");
        }

    }
}


