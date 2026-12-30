using System;
using System.Data.SqlClient;

namespace Lesson03_ParameterizedQueryWithLike
{
    internal class Program
    {
        static string connectionString = "Server=.;Database=ContactsDB;Trusted_Connection=True;";

        static void SearchContactsStartsWith(string StartsWith)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            string query = "Select * from Contacts where FirstName Like ''+ @StartsWith +'%'";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@StartsWith", StartsWith);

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

        static void SearchContactsEndsWith(string EndsWith)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            string query = "Select * from Contacts where FirstName Like '%'+ @EndsWith +''";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@EndsWith", EndsWith);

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

        static void SearchContactsContains(string Contains)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            string query = "Select * from Contacts where FirstName Like '%'+ @Contains +'%'";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Contains", Contains);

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
            Console.WriteLine("Search for contacts starts with m");
            SearchContactsStartsWith("m");

            Console.WriteLine("Search for contacts contains av");
            SearchContactsContains("av");

            Console.WriteLine("Search for contacts ends with d");
            SearchContactsEndsWith("d");
        }
    }
}