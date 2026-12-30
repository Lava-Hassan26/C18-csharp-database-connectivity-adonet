using System;
using System.Data.SqlClient;

namespace Lesson02_ParameterizedQuery
{
    internal class Program
    {
        static string connectionString = "Server=.;Database=ContactsDB;Trusted_Connection=True;";

        static void PrintAllContactsWithFirstName(string FirstName)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            string query = "Select * from Contacts where FirstName= @FirstName";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@FirstName", FirstName);

            SqlDataReader reader = null;
            try
            {
                connection.Open();
                reader = command.ExecuteReader();

                while(reader.Read())
                {
                    int contactID = (int)reader["ContactID"];
                    string firstName = (string)reader["FirstName"];
                    string lastName = (string)reader["LastName"];
                    string email = (string)reader["Email"];
                    string phone = (string)reader["Phone"];
                    string address = (string)reader["Address"];
                    int countryID = (int)reader["CountryID"];


                    Console.WriteLine($"ContactID : {contactID}");
                    Console.WriteLine($"First Name: {firstName}");
                    Console.WriteLine($"Last Name : {lastName}");
                    Console.WriteLine($"Email     : {email}");
                    Console.WriteLine($"Phone     : {phone}");
                    Console.WriteLine($"Address   : {address}");
                    Console.WriteLine($"CountryID : {countryID}");
                    Console.WriteLine();
                }
            }
            catch(Exception ex)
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
        }

        static void PrintAllContactsWithFirstNameAndCountryID(string FirstName, int CountryID)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            string query = "Select * from Contacts where FirstName= @FirstName and CountryID= @CountryID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@CountryID", CountryID);

            SqlDataReader reader = null;
            try
            {
                connection.Open();
                reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int contactID = (int)reader["ContactID"];
                    string firstName = (string)reader["FirstName"];
                    string lastName = (string)reader["LastName"];
                    string email = (string)reader["Email"];
                    string phone = (string)reader["Phone"];
                    string address = (string)reader["Address"];
                    int countryID = (int)reader["CountryID"];


                    Console.WriteLine($"ContactID : {contactID}");
                    Console.WriteLine($"First Name: {firstName}");
                    Console.WriteLine($"Last Name : {lastName}");
                    Console.WriteLine($"Email     : {email}");
                    Console.WriteLine($"Phone     : {phone}");
                    Console.WriteLine($"Address   : {address}");
                    Console.WriteLine($"CountryID : {countryID}");
                    Console.WriteLine();
                }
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
        }
        static void Main(string[] args)
        {
            //PrintAllContactsWithFirstName("Lava");
            PrintAllContactsWithFirstNameAndCountryID("Lava", 2);

            Console.ReadLine();
        }
    }
}