using System;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AFP.DTOS.DTOs.Procurment
{
    public class ApiResponse
    {
        public bool success { get; set; }
        public string message { get; set; }
        public int statuscode { get; set; }
        public object data { get; set; }

       
        public ApiResponse(bool success, string message, int statuscode, object data = default)
        {
            this.success = success;  
            this.message = message;
            this.statuscode = statuscode;
            this.data = data;
        }

        
        public static string GenerateResponse<T>(bool success, string message, int statuscode, T data = default)
        {
            
            object? dataJson = data == null
                ? new JsonObject()
                : JsonSerializer.Deserialize<JsonNode>(JsonSerializer.Serialize(data));

           
            var response = new ApiResponse(success, message, statuscode, dataJson);

            
            return JsonSerializer.Serialize(response);
        }
    }
}