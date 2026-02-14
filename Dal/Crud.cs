using System.Data;
using Microsoft.AspNetCore.Razor.Language.Intermediate;
using Microsoft.Data.SqlClient;
using WiproWeb.Models;

namespace WiproWeb.Dal
{

    public class Crud
    {
        private readonly string _config;
        private readonly string _connStr;

        public Crud(IConfiguration config)
        {
            _connStr = config.GetConnectionString("DefaultConnection");

        }
        public string DeleteP(int id)
        {
            using(SqlConnection con=new SqlConnection(_connStr))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("delete from patients where id=@id", con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    return "Delete successful";
                }
                catch (Exception ex) { return ex.Message + "Failed"; }
            };
        }
        public void UpdateP(Patient p)
        {
            using (SqlConnection con = new SqlConnection(_connStr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("update patients set name=@name,phone=@phone where id=@id", con);
                cmd.Parameters.AddWithValue("@name", p.Name);
                cmd.Parameters.AddWithValue("@phone", p.Phone);
                cmd.Parameters.AddWithValue("@id", p.Id);
                cmd.ExecuteNonQuery();

            };
        }
        public void AddP(Patient p)
        {
            SqlConnection con = new SqlConnection(_connStr);
            
            SqlCommand cmd = new SqlCommand("insert into patients values(@name,@phone)",con);
            cmd.Parameters.AddWithValue("@name",p.Name);
            cmd.Parameters.AddWithValue("@phone", p.Phone);
            con.Open();
            cmd.ExecuteNonQuery();
            
        }
        public List<Patient> GetP()
        {
            SqlConnection con=new SqlConnection(_connStr);
            SqlDataAdapter da=new SqlDataAdapter("select * from patients",con); 
            DataTable dt = new DataTable(); 

            da.Fill(dt);

            List<Patient> l=new List<Patient>();
            foreach (DataRow dr in dt.Rows) {
                Patient p = new Patient()
                {
                    Id = int.Parse(dr["id"].ToString()),
                    Name = dr["name"].ToString(),
                    Phone = dr["phone"].ToString()
                };

                l.Add(p);
                
            
            }
            return l;



        }

        public Patient Getby_id(int id)
        {
            SqlConnection con= new SqlConnection(_connStr);
            SqlCommand cmd = new SqlCommand("select * from patients where id=@id", con);
            cmd.Parameters.AddWithValue("@id",id);
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            
            DataTable dt = new DataTable();
            da.Fill(dt);


            Patient p = new Patient()
            {
                Id = int.Parse(dt.Rows[0]["id"].ToString()),
                Name = dt.Rows[0]["name"].ToString(),
                Phone = dt.Rows[0]["phone"].ToString()
            };


               
            
            return p;

        }

    }
}
