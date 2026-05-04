using System.Configuration;
using System.Web.Mvc;
using MySql.Data.MySqlClient;
using StudentReviewMVC.Models;

namespace StudentReviewMVC.Controllers
{
    public class StudentController : Controller
    {
        string conStr = ConfigurationManager
                        .ConnectionStrings["MySqlConn"]
                        .ConnectionString;

        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Submit(StudentReview r)
        {
            using (MySqlConnection con = new MySqlConnection(conStr))
            {
                string query = @"INSERT INTO CollegeRating
                                (StudentID, StudentName, Department,
                                 Teaching, Infrastructure, Overall, Comments)
                                VALUES
                                (@sid, @name, @dept,
                                 @teach, @infra, @overall, @comments)";

                MySqlCommand cmd = new MySqlCommand(query, con);

                cmd.Parameters.AddWithValue("@sid", r.StudentID);
                cmd.Parameters.AddWithValue("@name", r.StudentName);
                cmd.Parameters.AddWithValue("@dept", r.Department);
                cmd.Parameters.AddWithValue("@teach", r.Teaching);
                cmd.Parameters.AddWithValue("@infra", r.Infrastructure);
                cmd.Parameters.AddWithValue("@overall", r.Overall);
                cmd.Parameters.AddWithValue("@comments", r.Comments);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            // Clear form (same behavior as ClearFields in Web Forms)
            return RedirectToAction("Index");
        }
    }
}
