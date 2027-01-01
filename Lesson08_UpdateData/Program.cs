using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson08_UpdateData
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

        static void UpdateContact(int contactID, stContactInfo contact)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            string query = @"Update Contacts 
                             set FirstName=@FirstName ,
                                 LastName=@LastName ,
                                 Email=@Email ,
                                 Phone=@Phone ,
                                 Address=@Address,
                                 CountryID=@CountryID
                                 Where ContactID=@contactID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@contactID", contactID);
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

                if (rowsAffected > 0)
                    Console.WriteLine("Record Updated Successfully");
                else
                    Console.WriteLine("Updating Record Failed");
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
                firstName = "Mohammed",
                lastName = "Abu-Hadhoud",
                email = "mohammed@gmail.com",
                phone = "054133389",
                address = "Jordan-Amman",
                countryID = 1
            };

            UpdateContact(1, contactInfo);
            Console.ReadLine();
        }
    }
}