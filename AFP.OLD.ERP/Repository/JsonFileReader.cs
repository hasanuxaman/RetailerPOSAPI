using AFP.OLD.ERP.IRepository;
using Microsoft.AspNetCore.Hosting;
using System.Text.Json;


namespace AFP.OLD.ERP.Repository
{
    public class JsonFileReader : IJsonFileReader
    {
        private readonly IWebHostEnvironment _env;
        //private readonly ILogger<JsonFileReader> _logger;

        public JsonFileReader(IWebHostEnvironment env)
        {
            _env = env;
            //_logger = logger;
        }

        public async Task<List<T>?> ReadJsonFileAsync<T>(string fileName) where T : class
        {
            var folderName = "Files";
            var filePath = Path.Combine(_env.ContentRootPath, folderName, fileName);


            if (!File.Exists(filePath))
            {
                // _logger?.LogWarning($"File not found: {filePath}");
                return null;
            }


            var options = new JsonSerializerOptions
            {
                AllowTrailingCommas = true,
                ReadCommentHandling = JsonCommentHandling.Skip,
                Converters = { new IntConverter() }
            };

            try
            {

                using (var stream = File.OpenRead(filePath))
                {
                    return await JsonSerializer.DeserializeAsync<List<T>>(stream, options);
                }
            }
            catch (JsonException jsonEx)
            {

                //_logger?.LogError($"JSON Deserialization error: {jsonEx.Message} in file {filePath}");
                return null; // Return null if deserialization fails
            }
            catch (Exception ex)
            {

                //_logger?.LogError($"Error reading or deserializing file {filePath}: {ex.Message}");
                return null; // Return null if an error occurs
            }
        }
    }
}
