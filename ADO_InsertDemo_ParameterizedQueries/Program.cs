using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADO_InsertDemo_ParameterizedQueries
{
    class Program
    {
        // Parameterized Queries Demo
        // Inserting a Record into Student table
        static void Main(string[] args)
        {
            AddStudentInfo();
            Console.ReadKey();
        }

        private static void AddStudentInfo()
        {
            //connecting sql server
            try
            {
                SqlConnection cn = new SqlConnection(@"data source=PRAKASHLAPTOP\SQLEXPRESS;initial catalog=AcuStudentDB;Integrated Security=true");
                cn.Open();
                // Console.WriteLine("Connected to SQL server");
                string name, course;
                Console.WriteLine("enter name of student :");
                name = Console.ReadLine();
                Console.WriteLine("enter course :");
                course = Console.ReadLine();

                //writing query with parameters 
                string query = "insert into student(name,course) values(@Name,@Course)";
                SqlCommand cmd = new SqlCommand(query, cn);
                //specify the parameters 
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Course", course);
                //executing command in sql 
                int result=cmd.ExecuteNonQuery();
                if(result==1)
                    Console.WriteLine("Records Saved Successfully");
                else
                    Console.WriteLine("Record not Saved..!!!");
                
                cn.Close();
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
    }
}
