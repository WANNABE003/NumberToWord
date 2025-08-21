using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using System.Text.RegularExpressions;

namespace NumberToWord
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers()
                .ConfigureApiBehaviorOptions(options =>
                {
                    options.InvalidModelStateResponseFactory = context =>
                    {
                        string inputValue = "";
                        string method = context.HttpContext.Request.Method;

                        try
                        {
                            context.HttpContext.Request.EnableBuffering();
                            context.HttpContext.Request.Body.Position = 0;

                            using var reader = new StreamReader(
                                context.HttpContext.Request.Body,
                                System.Text.Encoding.UTF8,
                                detectEncodingFromByteOrderMarks: true,
                                bufferSize: 1024,
                                leaveOpen: true);

                            string body = reader.ReadToEndAsync().Result;
                            var match = Regex.Match(body, @"""?number""?\s*:\s*([^\s,}\]]+)", RegexOptions.IgnoreCase);
                            if (match.Success)
                            {
                                inputValue = match.Groups[1].Value;
                            }
                            else
                            {
                                inputValue = "not found";
                            }
                        }
                        catch
                        {
                            inputValue = "input read failed";
                        }

                        LogToFile(inputValue, method, "Number must be between 1 and 10");

                        return new ObjectResult(new ProblemDetails
                        {
                            Type = "Bad Request",
                            Title = "Invalid Input",
                            Detail = "Input can be only from 1 - 10",
                            Status = 400
                        })
                        {
                            StatusCode = 400
                        };
                    };
                });

            var app = builder.Build();

            app.Use(async (context, next) =>
            {
                context.Request.EnableBuffering();
                await next();
            });

            app.Use(async (context, next) =>
            {
                try
                {
                    await next();
                }
                catch (Exception ex)
                {
                    LogToFile("0", context.Request.Method, $"Unhandled Exception: {ex.Message}");

                    context.Response.StatusCode = 500;
                    context.Response.ContentType = "application/json";
                    var problemDetails = new ProblemDetails
                    {
                        Type = "Internal Server Error",
                        Title = "Server Error",
                        Detail = "An unexpected error occurred",
                        Status = 500
                    };
                    await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(problemDetails));
                }
            });

            try
            {
                string connectionString = "Data Source=C:\\MMU\\Internship\\DatabaseNumberToWord\\Data.sqlite3;";
                using var connection = new SqliteConnection(connectionString);
                connection.Open();
                LogToFile("0", "SYSTEM", "Database connection test successful");
                connection.Close();   
            }
            catch (Exception ex)
            {
                LogToFile("1", "SYSTEM", $"Database connection failed: {ex.Message}");
            }

            app.MapControllers();
            app.Run();
        }

        public static void LogToFile(string input, string method, string message)
        {
            try
            {
                string date = DateTime.Now.ToString("yyyy-MM-dd");
                string folderPath = "C:\\MMU\\Internship\\NumberToWordAssesment\\NumberToWordV2\\Logs";
                string filePath = Path.Combine(folderPath, $"NumberToWordLog_{date}.txt");

                Directory.CreateDirectory(folderPath);

                string logEntry = $"DateTime: {DateTime.Now:yyyy-MM-dd HH:mm:ss}, Input: {input}, Method: {method}, Message: {message}{Environment.NewLine}";
                File.AppendAllText(filePath, logEntry);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Logging failed: {ex.Message}");
            }
        }
    }
}
