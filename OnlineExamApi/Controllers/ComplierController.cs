using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace OnlineExamApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ComplierController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> RunCode([FromBody] CodeRequest request)
        {
            if (string.IsNullOrEmpty(request.Language) || string.IsNullOrEmpty(request.Code))
            {
                return BadRequest(new { error = "Language and Code are required!" });
            }

            string output = ExecuteCode(request.Language, request.Code);
            return Ok(new { output });
        }

       
        private string ExecuteCode(string language, string code)
        {
            string fileExtension = language.ToLower() switch
            {
                "python" => ".py",
                "javascript" => ".js",
                "java" => ".java",
                "csharp" => ".cs",
                _ => throw new ArgumentException("Unsupported language")
            };

            string tempDir = Path.Combine(Path.GetTempPath(), "CodeExecution");
            if (!Directory.Exists(tempDir)) Directory.CreateDirectory(tempDir);

            string filePath = Path.Combine(tempDir, $"script{fileExtension}");
            System.IO.File.WriteAllText(filePath, code);

            if (language.ToLower() == "java")
                return ExecuteJava(filePath, tempDir);

            return ExecuteScript(language, filePath);
        }

        private string ExecuteJava(string filePath, string tempDir)
        {
            string className = "Main"; // Ensure filename matches class name
            string javaFilePath = Path.Combine(tempDir, $"{className}.java");

            // 🔹 Check if file exists before moving
            if (System.IO.File.Exists(javaFilePath))
            {
                System.IO.File.Delete(javaFilePath);
            }

            // Move file to correct name
            System.IO.File.Move(filePath, javaFilePath);

            // Compile Java file
            var compileProcess = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "javac",
                    Arguments = javaFilePath,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            compileProcess.Start();
            string compileError = compileProcess.StandardError.ReadToEnd();
            compileProcess.WaitForExit();

            if (!string.IsNullOrEmpty(compileError))
            {
                return "Compilation Error: " + compileError;
            }

            // Run Java program
            var runProcess = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "java",
                    Arguments = "-cp " + tempDir + " " + className,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            runProcess.Start();
            string output = runProcess.StandardOutput.ReadToEnd();
            string error = runProcess.StandardError.ReadToEnd();
            runProcess.WaitForExit();

            return string.IsNullOrEmpty(error) ? output : "Runtime Error: " + error;
        }

        private string ExecuteScript(string language, string filePath)
        {
            string command = language.ToLower() switch
            {
                "python" => "python",
                "javascript" => "node",
                "csharp" => "dotnet-script",
                _ => throw new ArgumentException("Unsupported language")
            };

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = command,
                    Arguments = filePath,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit();

            return string.IsNullOrEmpty(error) ? output : "Runtime Error: " + error;
        }
    }
    public class CodeRequest
    {
        public string Language { get; set; } // e.g., "python", "java", "csharp"
        public string Code { get; set; }
    }
}
