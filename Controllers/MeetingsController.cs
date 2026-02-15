using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Mom_Project.Models;
using System.Data;

namespace Mom_Project.Controllers
{
    public class MeetingsController : Controller
    {
        public ActionResult<List<MeetingsModel>> MeetingsList()
        {
            List <MeetingsModel> list = new List<MeetingsModel>();

            SqlConnection con = new SqlConnection("Server=DESKTOP-COORCH2\\SQLEXPRESS;Database=MOM_MANAGEMENT;Trusted_Connection=True;TrustServerCertificate=True;");

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "PR_MOM_Meetings_SelectAll";
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                MeetingsModel m = new MeetingsModel();
                m.MeetingTypeID = Convert.ToInt32(reader["MeetingTypeID"]);
                m.MeetingDate = Convert.ToDateTime(reader["MeetingDate"]);
                m.MeetingDescription = reader["MeetingDescription"].ToString();
                m.DocumentPath = reader["DocumentPath"].ToString();
                m.IsCancelled = Convert.ToBoolean(reader["IsCancelled"]);
                m.CancellationReason = reader["CancellationReason"].ToString();

                list.Add(m);
            }

            reader.Close();

            con.Close();

            return View("MeetingsList",list);
        }
        public IActionResult MeetingsAddEdit()
        {
            return View();
        }
    }
}
