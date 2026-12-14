using AFP.DTOS.DTOs.ReportsDto;
using AFP.Reports.Interface;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Text;


namespace AFP.Reports.Service
{
    public class ReportService : IReportService
    {
    
            private readonly HttpClient _httpClient;
            private readonly IConfiguration _configuration;

            public ReportService(HttpClient httpClient, IConfiguration configuration)
            {
                _httpClient = httpClient;
                _configuration = configuration;
            }

            public async Task<byte[]> GetReportAsync(JaspaerReportDto report)
            {
                try
                {
                    string jasperserverUrl = _configuration["JasperServerDevelopment:Url"];
                    string username = _configuration["JasperServerDevelopment:Credentials:Username"];
                    string password = _configuration["JasperServerDevelopment:Credentials:Password"];
                    string reportPath = report.ReportPath;           
                    string outputFormat = report.ReportFormat ?? "pdf";

                    // Check if the environment is Development, Staging, or Production
                    if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
                    {
                        jasperserverUrl = _configuration["JasperServerDevelopment:Url"];
                        username = _configuration["JasperServerDevelopment:Credentials:Username"];
                        password = _configuration["JasperServerDevelopment:Credentials:Password"];
                    }
                    else if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Staging")
                    {
                        jasperserverUrl = _configuration["JasperServerStaging:Url"];
                        username = _configuration["JasperServerStaging:Credentials:Username"];
                        password = _configuration["JasperServerStaging:Credentials:Password"];
                    }
                    else if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Production")
                    {
                        jasperserverUrl = _configuration["JasperServerProduction:Url"];
                        username = _configuration["JasperServerProduction:Credentials:Username"];
                        password = _configuration["JasperServerProduction:Credentials:Password"];
                    }

                    // Prepare the request
                    string reportUrl = $"{jasperserverUrl}/rest_v2/reports{reportPath}.{outputFormat}";
                    var request = new HttpRequestMessage(HttpMethod.Get, reportUrl);

                    // Basic Authentication
                    var byteArray = Encoding.ASCII.GetBytes($"{username}:{password}");
                    request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                    // Optional: Add report parameters as query string
                    var reportParameters = report.ReportParameter;
                    request.RequestUri = new Uri(reportUrl + reportParameters);

                    // Execute the request
                    HttpResponseMessage response = await _httpClient.SendAsync(request);

                    if (response.IsSuccessStatusCode)
                    {
                        // Get the response content
                        return await response.Content.ReadAsByteArrayAsync();
                    }
                    else
                    {
                        string errorDetails = await response.Content.ReadAsStringAsync();
                        throw new Exception($"Error fetching report: {response.ReasonPhrase}");
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Internal server error while fetching report", ex);
                }
            }
        }
    }

