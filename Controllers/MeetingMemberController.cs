using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Mom_Project.Models;
using System.Data;

namespace Mom_Project.Controllers
{
    public class MeetingMemberController : Controller
    {
        public ActionResult<List<MeetingMemberModel>> MeetingMemberList()
        {
            List<MeetingMemberModel> list = new List<MeetingMemberModel>();

            SqlConnection con = new SqlConnection("Server=DESKTOP-COORCH2\\SQLEXPRESS;Database=MOM_MANAGEMENT;Trusted_Connection=True;TrustServerCertificate=True;");

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "PR_MOM_MeetingMember_SelectAll";
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                MeetingMemberModel mm = new MeetingMemberModel();   
                mm.MeetingMemberID = Convert.ToInt32(reader["MeetingMemberID"]);
                mm.IsPresent = Convert.ToBoolean(reader["IsPresent"]);
                mm.Remarks = reader["Remarks"].ToString();

                list.Add(mm);
            }

            reader.Close();
            con.Close();

            return View("MeetingMemberList",list);
        }
        public IActionResult MeetingMemberAddEdit()
        {
            return View();
        }
        public IActionResult Save(DepartmentModel model)
        {
            ModelState.Remove("MeetingMemberName");
            if (string.IsNullOrEmpty(model.DepartmentName))
            {
                ModelState.AddModelError("DepartmentName", "Department name can not be null or empty.");
            }
            if (!ModelState.IsValid)
            {
                return View("DepartmentAddEdit", model);
            }
            SqlConnection con = new SqlConnection("Server=DESKTOP-COORCH2\\SQLEXPRESS;Database=MOM_MANAGEMENT;Trusted_Connection=True;TrustServerCertificate=True;");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "PR_MOM_Department_Insert";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter name = new SqlParameter();
            name.ParameterName = "@DepartmentName";
            name.SqlDbType = SqlDbType.VarChar;
            name.Value = model.DepartmentName;
            cmd.Parameters.Add(name);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            SqlConnection con = new SqlConnection("Server=DESKTOP-COORCH2\\SQLEXPRESS;Database=MOM_MANAGEMENT;Trusted_Connection=True;TrustServerCertificate=True;");

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "PR_MOM_Department_DeleteByPk";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter p = new SqlParameter();
            p.ParameterName = "@DepartmentID";
            p.SqlDbType = SqlDbType.Int;
            p.Value = id;

            cmd.Parameters.Add(p);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            return RedirectToAction("Index");
        }
    }
}

