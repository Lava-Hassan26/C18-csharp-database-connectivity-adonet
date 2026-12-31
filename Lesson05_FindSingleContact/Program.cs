using System;
using System.Data.SqlClient;

namespace Lesson05_FindSingleContact
{
    internal class Program
    {
        static string connectionString = "Server=.;Database=ContactsDB;Trusted_Connection=True;";

        public struct stContactInfo
        {
            public int contactID { set; get; }
            public string firstName { set; get; }
            public string lastName { set; get; }
            public string email { set; get; }
            public string phone { set; get; }
            public string address { set; get; }
            public int countryID { set; get; }
        }
        static bool FindContactByID(int ID, ref stContactInfo contactInfo)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            string query = "Select * from Contacts where ContactID= @ID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", ID);

            SqlDataReader reader = null;
            bool isFound = false;
            try
            {
                connection.Open();
                reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    contactInfo.contactID = (int)reader["ContactID"];
                    contactInfo.firstName = (string)reader["FirstName"];
                    contactInfo.lastName = (string)reader["LastName"];
                    contactInfo.email = (string)reader["Email"];
                    contactInfo.phone = (string)reader["Phone"];
                    contactInfo.address = (string)reader["Address"];
                    contactInfo.countryID = (int)reader["CountryID"];
                }
                else
                    isFound = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                if (reader != null && !reader.IsClosed)
                {
                    reader.Close();
                }
                if (connection != null && connection.State == System.Data.ConnectionState.Open)
                {
                    connection.Close();
                }
            }
            return isFound;
        }
        static void Main(string[] args)
        {
            stContactInfo contactInfo = new stContactInfo();

            if (FindContactByID(4, ref contactInfo))
            {
                Console.WriteLine($"Contact ID: {contactInfo.contactID}");
                Console.WriteLine($"First Name: {contactInfo.firstName}");
                Console.WriteLine($"Last Name : {contactInfo.lastName}");
                Console.WriteLine($"Email     : {contactInfo.email}");
                Console.WriteLine($"Phone     : {contactInfo.phone}");
                Console.WriteLine($"Address   : {contactInfo.address}");
                Console.WriteLine($"Country ID: {contactInfo.countryID}");
            }
            else
                Console.WriteLine("Contact NOT Found!");

            Console.ReadLine();
        }
    }
}