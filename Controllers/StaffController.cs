using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Mom_Project.Models;
using System.Data;

namespace Mom_Project.Controllers
{
    public class StaffController : Controller
    {
        public ActionResult<List<StaffModel>> StaffList()
        {
            List<StaffModel> list = new List<StaffModel>();

            SqlConnection con = new SqlConnection("Server=DESKTOP-COORCH2\\SQLEXPRESS;Database=MOM_MANAGEMENT;Trusted_Connection=True;TrustServerCertificate=True;");

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "PR_MOM_Staff_SelectAll";
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                StaffModel s = new StaffModel();
                s.StaffID = Convert.ToInt32(reader["StaffId"]);
                s.StaffName = reader["StaffName"].ToString();
                s.DepartmentName = reader["DepartmentName"].ToString();
                s.MobileNo = reader["MobileNo"].ToString();
                s.EmailAddress = reader["EmailAddress"].ToString();
                s.Remarks = reader["Remarks"].ToString();

                list.Add(s);
            }

            reader.Close();

            con.Close();

            return View("StaffList",list);
        }
        public IActionResult StaffAddEdit()
        {
            return View();
        }
        public IActionResult Save(StaffModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("StaffAddEdit", model);
            }
            return View("StaffList", model);
        }
    }
}
