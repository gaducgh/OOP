using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Abad2.connectSQL
{
    internal class connectSQL
    {

        static void Main(string[] args) {

            string connection = "Server=.;Database=HR;Integrated Security=True;";
            string query = "select * from departments";

            //User Id=sa;Password=123
            using (SqlConnection conn = new SqlConnection(connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int depId = reader["department_id"] != DBNull.Value ? Convert.ToInt32(reader["department_id"]):0;
                    string name = Convert.ToString(reader["department_name"]);
                    int ManegerId = reader["manager_id"] != DBNull.Value ? Convert.ToInt32(reader["manager_id"]) : 0;
                    int locationId = Convert.ToInt32(reader["location_id"]);
                    Console.WriteLine($"Department ID : {depId} Name : {name} MAnager ID : {ManegerId} Location ID : {locationId}");

                    //    department_id
                    //department_name
                    //manager_id
                    //location_id
                }
                conn.Close();
            }
            Console.ReadKey();
        }
        
    }
}
