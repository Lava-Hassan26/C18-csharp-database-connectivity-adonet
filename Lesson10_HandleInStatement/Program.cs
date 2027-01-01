using System;
using System.Data.SqlClient;

namespace Lesson10_HandleInStatement
{
    internal class Program
    {
        static string connectionString = "Server=.;Database=ContactsDB;Trusted_Connection=True;";

        static void DeleteContacts(string contactIDs)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            string query = @"Delete From Contacts Where ContactID in(Select Value From STRING_SPLIT(@contactIDs,','))";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@contactIDs", contactIDs);
            try
            {
                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();

                if (rowsAffected > 0)
                    Console.WriteLine("Records Deleted Successfully.");

                else
                    Console.WriteLine("Deleting Records Failed.");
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
            DeleteContacts("3,9");

            Console.ReadLine();
        }
    }
}