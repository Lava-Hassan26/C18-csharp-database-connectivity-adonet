using System;
using System.Data.SqlClient;

namespace Lesson09_DeleteData
{
    internal class Program
    {
        static string connectionString = "Server=.;Database=ContactsDB;Trusted_Connection=True;";

        static void DeleteContact(int contactID)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            string query = @"Delete Contacts Where ContactID=@contactID;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@contactID", contactID);

            try
            {
                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();

                if (rowsAffected > 0)
                    Console.WriteLine("Record Deleted Successfully");

                else
                    Console.WriteLine("Deleting Record Failed");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            finally
            {
                if (connection != null && connection.State == System.Data.ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        static void Main(string[] args)
        {
            DeleteContact(8);

            Console.ReadLine();
        }
    }
}