using System;
using System.Data.SqlClient;
using System.Runtime.Remoting.Messaging;

namespace Lesson07_RetrieveAutoNumberAfterInsertingData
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

        static void AddNewContactAndGetID(stContactInfo contact)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            string query = @"INSERT INTO Contacts (FirstName,LastName,Email,Phone,Address,CountryID) 
                           VALUES(@FirstName,@LastName,@Email,@Phone,@Address,@CountryID);
                           Select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@FirstName", contact.firstName);
            command.Parameters.AddWithValue("@LastName", contact.lastName);
            command.Parameters.AddWithValue("@Email", contact.email);
            command.Parameters.AddWithValue("@Phone", contact.phone);
            command.Parameters.AddWithValue("@Address", contact.address);
            command.Parameters.AddWithValue("@CountryID", contact.countryID);

            object result = null;
            try
            {
                connection.Open();
                result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value && int.TryParse(result.ToString(), out int insertedID))
                    Console.WriteLine("Inserted ID: " + insertedID);
                else
                    Console.WriteLine("Failed to retrieve the inserted ID");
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
            stContactInfo contactInfo = new stContactInfo
            {
                firstName = "Laila",
                lastName = "Omar",
                email = "laila@gmail.com",
                phone = "056789876",
                address = "hatay",
                countryID = 5
            };

            AddNewContactAndGetID(contactInfo);

            Console.ReadLine();
        }
    }
}