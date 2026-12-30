using System;
using System.Data.SqlClient;

namespace Lesson04_RetrieveASingleValueByExecuteScalar
{
    internal class Program
    {
        static string connectionString = "Server=.;Database=ContactsDB;Trusted_Connection=True;";
        static string GetFirstName(int ContactID)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            string query = "Select FirstName From Contacts Where ContactID= @ContactID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ContactID", ContactID);

            string FirstName = "";
            object result = null;

            try
            {
                connection.Open();
                result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value) 
                    FirstName = result.ToString();
                else
                    FirstName = "N/A: Not Available!";
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                FirstName = "N/A: Not Available!";
            }
            finally
            {
                if (connection != null && connection.State == System.Data.ConnectionState.Open)
                {
                    connection.Close();
                }
            }
            return FirstName;
        }
        static void Main(string[] args)
        {
            Console.WriteLine($"Get First Name of ID= 4: {GetFirstName(4)}");

            Console.ReadLine();
        }
    }
}