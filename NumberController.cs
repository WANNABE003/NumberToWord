using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using static NumberToWord.Program; 

namespace NumberToWord.Controllers
{
    [ApiController]
    [Route("api/Number")]
    public class NumberController : ControllerBase
    {
        [HttpPost]
        public IActionResult ConvertNumber([FromBody] Models.NumberRequest request)
        {
            string? spelling = null;

            try
            {
                string connectionString = "Data Source=C:\\MMU\\Internship\\DatabaseNumberToWord\\Data.sqlite3;";
                using var connection = new SqliteConnection(connectionString);
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = "SELECT Word FROM NumberToWord WHERE NumberID = @id";
                command.Parameters.AddWithValue("@id", request.Number);

                using var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    spelling = reader.GetString(0);
                }
                else
                {
                    spelling = "Not found";
                    LogToFile(request.Number.ToString(), "POST", "Number not found in database");
                    return NotFound(new { spelling });
                }

                LogToFile(request.Number.ToString(), "POST", "Success");
                return Ok(new { spelling });
            }
            catch (Exception ex)
            {
                LogToFile(request.Number.ToString(), "POST", $"Database error: {ex.Message}");
                return StatusCode(500, new
                {
                    error = "Unexpected Error",
                    message = "Unable to run"
                });
            }
        }
    }
}
