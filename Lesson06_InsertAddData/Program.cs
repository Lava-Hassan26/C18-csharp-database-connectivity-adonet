using System;
using System.Data.SqlClient;
using System.Runtime.Remoting.Messaging;

namespace Lesson06_InsertAddData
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

        static void AddNewContact(stContactInfo contact)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            string query = @"INSERT INTO Contacts (FirstName,LastName,Email,Phone,Address,CountryID) 
                           VALUES(@FirstName,@LastName,@Email,@Phone,@Address,@CountryID)";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@FirstName", contact.firstName);
            command.Parameters.AddWithValue("@LastName", contact.lastName);
            command.Parameters.AddWithValue("@Email", contact.email);
            command.Parameters.AddWithValue("@Phone", contact.phone);
            command.Parameters.AddWithValue("@Address", contact.address);
            command.Parameters.AddWithValue("@CountryID", contact.countryID);

            try
            {
                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();

                if(rowsAffected>0)
                    Console.WriteLine("Record Inserted Successfully");
                else
                    Console.WriteLine("Record insertion Failed");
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
                firstName = "Mohammed Emin",
                lastName = "Hassan",
                email = "mohammedemin8@gmail.com",
                phone = "054198789",
                address = "Gaziantep-SehitKamil",
                countryID = 2
            };

            AddNewContact(contactInfo);

            Console.ReadLine();
        }
    }
}