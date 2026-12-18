using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Data.SqlClient;
using AnalaizerClassLibrary;

namespace CalculatorEstimateTests1
{
    [TestClass]
    public class EstimateTests
    {
        public TestContext TestContext { get; set; }

        private string connectionString = "Server=localhost,1433;Database=CalculatorTestsDB;User Id=sa;Password=SuperStrongPassword123!;TrustServerCertificate=True;";

        [TestMethod]
        public void Test_EstimateMethod_AllScenarios()
        {
            List<string> failures = new List<string>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Id, Expression, ExpectedResult FROM TestCases ORDER BY Id";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = (int)reader["Id"];
                        string expression = reader["Expression"].ToString();
                        string expectedResult = reader["ExpectedResult"].ToString();

                        AnalaizerClass.expression = expression;
                        AnalaizerClass.ShowMessage = false;

                        string actualResult = AnalaizerClass.Estimate();

                        string shortExpr = expression.Length > 40 ? expression.Substring(0, 40) + "..." : expression;
                        string shortActual = actualResult.Length > 60 ? actualResult.Substring(0, 60) + "..." : actualResult;

                        bool isMatch = expectedResult.StartsWith("Error")
                            ? actualResult.StartsWith("&Error")
                            : expectedResult == actualResult;

                        TestContext.WriteLine($"[ID {id}] {(isMatch ? "OK" : "FAIL")} | Вираз: '{shortExpr}' -> Отримано: '{shortActual}'");

                        if (!isMatch)
                        {
                            failures.Add($"ID={id} ('{shortExpr}'): очікувалось '{expectedResult}', отримано '{shortActual}'");
                        }
                    }
                }
            }

            Assert.AreEqual(0, failures.Count, "\nЗнайдено розбіжності:\n" + string.Join("\n", failures));
        }
    }
}