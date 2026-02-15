using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Mom_Project.Models;
using System.Data;

namespace Mom_Project.Controllers
{
    public class MeetingTypeController : Controller
    {
        public ActionResult<List<MeetingTypeModel>> MeetingTypeList()
        {
            List <MeetingTypeModel> list = new List <MeetingTypeModel> ();

            SqlConnection con = new SqlConnection("Server=DESKTOP-COORCH2\\SQLEXPRESS;Database=MOM_MANAGEMENT;Trusted_Connection=True;TrustServerCertificate=True;");

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "PR_MOM_MeetingType_SelectAll";
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();
            
            while (reader.Read())
            {
                MeetingTypeModel mt = new MeetingTypeModel ();  
                mt.MeetingTypeID = Convert.ToInt32(reader["MeetingTypeID"]);
                mt.MeetingTypeName = reader["MeetingTypeName"].ToString();
                mt.Remarks = reader["Remarks"].ToString();

                list.Add (mt);
            }

            reader.Close();
            con.Close();

            return View("MeetingTypeList",list);
        }
        public IActionResult MeetingTypeAddEdit()
        {
            return View();
        }
        public IActionResult Save(MeetingTypeModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("MeetingTypeAddEdit", model);
            }
            SqlConnection con = new SqlConnection("Server=DESKTOP-COORCH2\\SQLEXPRESS;Database=MOM_MANAGEMENT;Trusted_Connection=True;TrustServerCertificate=True;");
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "PR_MOM_MeetingType_Insert";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter tname = new SqlParameter();
            tname.ParameterName = "@MeetingTypeName";
            tname.SqlDbType = SqlDbType.VarChar;
            tname.Value = model.MeetingTypeName;
            cmd.Parameters.Add(tname);
            SqlParameter remarks = new SqlParameter();
            remarks.ParameterName = "@Remarks";
            remarks.SqlDbType = SqlDbType.VarChar;
            remarks.Value = model.Remarks;
            cmd.Parameters.Add(remarks);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            return RedirectToAction("MeetingTypeList");
        
        }
        public IActionResult Delete(int id)
        {
            SqlConnection con = new SqlConnection("Server=DESKTOP-COORCH2\\SQLEXPRESS;Database=MOM_MANAGEMENT;Trusted_Connection=True;TrustServerCertificate=True;");

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "PR_MOM_MeetingType_DeleteByPk";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter p = new SqlParameter();
            p.ParameterName = "@MeetingTypeId";
            p.SqlDbType = SqlDbType.Int;
            p.Value = id;

            cmd.Parameters.Add(p);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            return RedirectToAction("MeetingTypeList");
        }
    }
}
