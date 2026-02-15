using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Mom_Project.Models;
using System.Data;

namespace Mom_Project.Controllers
{
    public class MeetingVenueController : Controller
    {
        public ActionResult<List<MeetingVenueModel>> MeetingVenueList()
        {
            List<MeetingVenueModel> list = new List<MeetingVenueModel>();

            SqlConnection con = new SqlConnection("Server=DESKTOP-COORCH2\\SQLEXPRESS;Database=MOM_MANAGEMENT;Trusted_Connection=True;TrustServerCertificate=True;");

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "PR_MOM_MeetingVenue_SelectAll";
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                MeetingVenueModel mv = new MeetingVenueModel();
                mv.MeetingVenueID = Convert.ToInt32(reader["MeetingVenueID"]);
                mv.MeetingVenueName = reader["MeetingVenueName"].ToString();

                list.Add(mv);
            }

            reader.Close();

            con.Close();

            return View("MeetingVenueList", list);
        }
        public IActionResult MeetingVenueAddEdit()
        {
            return View();
        }
        public IActionResult Save(MeetingVenueModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("MeetingVenueAddEdit", model);
            }

            SqlConnection con = new SqlConnection("Server=DESKTOP-COORCH2\\SQLEXPRESS;Database=MOM_MANAGEMENT;Trusted_Connection=True;TrustServerCertificate=True;");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "PR_MOM_MeetingVenue_Insert";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter vname = new SqlParameter();
            vname.ParameterName = "@MeetingVenueName";
            vname.SqlDbType = SqlDbType.VarChar;
            vname.Value = model.MeetingVenueName;
            cmd.Parameters.Add(vname);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            return RedirectToAction("MeetingVenueList");
        }
        public IActionResult Delete(int id)
        {
            SqlConnection con = new SqlConnection("Server=DESKTOP-COORCH2\\SQLEXPRESS;Database=MOM_MANAGEMENT;Trusted_Connection=True;TrustServerCertificate=True;");

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "PR_MOM_MeetingVenue_DeleteByPk";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter p = new SqlParameter();
            p.ParameterName = "@MeetingVenueID";
            p.SqlDbType = SqlDbType.Int;
            p.Value = id;

            cmd.Parameters.Add(p);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            return RedirectToAction("MeetingVenueList");
        }
    }
}
