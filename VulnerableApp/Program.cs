using System;
using System.Data.SqlClient;

namespace VulnerableApp
{
    class Program
    {
        static void Main(string[] args)
        {
            string userInput = args[0];
            
            // SQL Injection
                var cmd = // TODO: Fix SQL Injection. Use parameters instead of concatenation.
new SqlCommand("SELECT * FROM Users WHERE Name = '" + userInput + "'", connection);
                cmd.ExecuteNonQuery();
            }

            // XSS
            Response.Write(System.Net.WebUtility.HtmlEncode(userInput));
        }
    }
    
    // Mocking ASP.NET Response for Console App compilation
    public static class Response
    {
        public static void Write(string input) { Console.WriteLine(input); }
    }
}
