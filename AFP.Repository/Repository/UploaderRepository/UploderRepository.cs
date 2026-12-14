using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.UserDtos;
using AFP.Repository.IRepository.IUserRepository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;


namespace AFP.Repository.IRepository.UserRepository
{
    public class UploderRepository : IUploderRepository
    {
      
        private readonly IConfiguration _configuration;
        private readonly ILogger<UploderRepository> _logger;

        public UploderRepository(ILogger<UploderRepository> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<MessageResponseModel> FileUploader(tblFileUploaderDto fileInfo)
        {
            MessageResponseModel mes = new MessageResponseModel();

            if (!fileInfo.file.Any())
            {
                mes.message = "No files selected";
                mes.success = false;
                mes.statuscode = 400;
                return mes;
            }

            try
            {
                // Build the dynamic upload path
                string dynamicUploadPath = fileInfo.UploadPath ?? "/";
                fileInfo.UploadPath = dynamicUploadPath.Replace(" ", "_").Replace("\\", "/").TrimEnd('/');

                string ftpServer = _configuration["FtpSettingsDevelopment:Server"];
                int ftpPort = int.Parse(_configuration["FtpSettingsDevelopment:Port"]);
                string ftpUsername = _configuration["FtpSettingsDevelopment:Username"];
                string ftpPassword = _configuration["FtpSettingsDevelopment:Password"];

                // Check if the environment is Development, Staging, or Production and use appropriate settings
                if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
                {
                    ftpServer = _configuration["FtpSettingsDevelopment:Server"];
                    ftpPort = int.Parse(_configuration["FtpSettingsDevelopment:Port"]);
                    ftpUsername = _configuration["FtpSettingsDevelopment:Username"];
                    ftpPassword = _configuration["FtpSettingsDevelopment:Password"];
                }
                else if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Staging")
                {
                    ftpServer = _configuration["FtpSettingsStaging:Server"];
                    ftpPort = int.Parse(_configuration["FtpSettingsStaging:Port"]);
                    ftpUsername = _configuration["FtpSettingsStaging:Username"];
                    ftpPassword = _configuration["FtpSettingsStaging:Password"];
                }
                else if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Production")
                {
                    ftpServer = _configuration["FtpSettingsProduction:Server"];
                    ftpPort = int.Parse(_configuration["FtpSettingsProduction:Port"]);
                    ftpUsername = _configuration["FtpSettingsProduction:Username"];
                    ftpPassword = _configuration["FtpSettingsProduction:Password"];
                }

                string ftpDirectoryPath = $"{fileInfo.UploadPath}".TrimStart('/');

                // Create directories on FTP server if they don't exist
                await CreateFtpDirectoriesAsync(ftpServer, ftpPort, ftpDirectoryPath, ftpUsername, ftpPassword);

                // List to hold both original file names and uploaded paths
                //var uploadedFileDetails = new List<string>();
                var uploadedFileDetails = new List<dynamic>();

                foreach (var file in fileInfo.file)
                {
                    if (file.Length == 0) continue;

                    string originalFileName = Path.GetFileName(file.FileName);
                    string fileNameWithoutSpace = $"{Guid.NewGuid()}_{originalFileName.Replace(" ", "_")}";

                    string ftpFilePath = $"{ftpDirectoryPath}/{fileNameWithoutSpace}";
                    string fullFtpUrl = $"ftp://{ftpServer}:{ftpPort}/{ftpFilePath}";

                    _logger.LogInformation($"Attempting to upload file to FTP server: {fullFtpUrl}");

                    // Start file upload
                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(fullFtpUrl);
                    request.Method = WebRequestMethods.Ftp.UploadFile;
                    request.Credentials = new NetworkCredential(ftpUsername, ftpPassword);
                    request.UsePassive = true;
                    request.Timeout = 30000; // 30 seconds
                    request.ReadWriteTimeout = 60000; // 60 seconds

                    using (Stream ftpStream = await request.GetRequestStreamAsync())
                    using (Stream fileStream = file.OpenReadStream())
                    {
                        await fileStream.CopyToAsync(ftpStream);
                    }

                    _logger.LogInformation($"File {originalFileName} uploaded successfully");

                    //Add both original file name and uploaded file path to the list
                    uploadedFileDetails.Add(new
                    {
                        OriginalFileName = originalFileName,
                        UploadedFilePath = "/" + ftpFilePath
                    });
                    //uploadedFileDetails.Add(originalFileName);
                }

                mes.success = true;
                mes.statuscode = 200;
                mes.message = "Files uploaded successfully";
                mes.data = uploadedFileDetails;
                return mes;
            }
            catch (WebException webEx)
            {
                _logger.LogError($"WebException: {webEx.Message}, Status: {webEx.Status}");
                if (webEx.Response != null)
                {
                    using (var reader = new StreamReader(webEx.Response.GetResponseStream()))
                    {
                        string responseText = await reader.ReadToEndAsync();
                        _logger.LogError($"FTP server response: {responseText}");
                    }
                }
                mes.statuscode = 500;
                mes.success = false;
                mes.message = $"FTP error: {webEx.Message}";
                return mes;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in FileUploader: {ex}");
                mes.statuscode = 500;
                mes.success = false;
                mes.message = $"Internal server error: {ex.Message}";
                return mes;
            }
        }

        private async Task CreateFtpDirectoriesAsync(string ftpServer, int ftpPort, string directoryPath, string ftpUsername, string ftpPassword)
        {
            string[] directories = directoryPath.Split('/');
            string currentPath = "";
            string ftpBaseUrl = $"ftp://{ftpServer}:{ftpPort}/";

            foreach (string directory in directories)
            {
                currentPath = $"{currentPath}/{directory}".TrimStart('/');
                string fullDirectoryPath = $"{ftpBaseUrl}{currentPath}";

                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(fullDirectoryPath);
                request.Method = WebRequestMethods.Ftp.MakeDirectory;
                request.Credentials = new NetworkCredential(ftpUsername, ftpPassword);
                request.UsePassive = true;

                try
                {
                    using (FtpWebResponse response = (FtpWebResponse)await request.GetResponseAsync())
                    {
                        _logger.LogInformation($"Created directory: {fullDirectoryPath}, Status: {response.StatusDescription}");
                    }
                }
                catch (WebException ex)
                {
                    FtpWebResponse ftpResponse = (FtpWebResponse)ex.Response;
                    if (ftpResponse.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable) // Directory already exists
                    {
                        _logger.LogInformation($"Directory {fullDirectoryPath} already exists.");
                    }
                    else
                    {
                        _logger.LogError($"Failed to create directory {fullDirectoryPath}: {ex.Message}");
                        throw;
                    }
                }
            }
        }

        public async Task<MessageResponseModel> MatterArchiveUploader(tblFileUploaderDto fileInfo)
        {
            MessageResponseModel mes = new MessageResponseModel();

            if (!fileInfo.file.Any())
            {
                mes.message = "No files selected";
                mes.success = false;
                mes.statuscode = 400;
                return mes;
            }

            try
            {
               
                string dynamicUploadPath = fileInfo.UploadPath ?? "/";
                fileInfo.UploadPath = dynamicUploadPath.Replace(" ", "_").Replace("\\", "/").TrimEnd('/');


                string ftpServer = _configuration["FtpSettingsDevelopment:Server"];
                int ftpPort = int.Parse(_configuration["FtpSettingsDevelopment:Port"]);
                string ftpUsername = _configuration["FtpSettingsDevelopment:Username"];
                string ftpPassword = _configuration["FtpSettingsDevelopment:Password"];

                // Check if the environment is Development, Staging, or Production and use appropriate settings
                if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
                {
                    ftpServer = _configuration["FtpSettingsDevelopment:Server"];
                    ftpPort = int.Parse(_configuration["FtpSettingsDevelopment:Port"]);
                    ftpUsername = _configuration["FtpSettingsDevelopment:Username"];
                    ftpPassword = _configuration["FtpSettingsDevelopment:Password"];
                }
                else if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Staging")
                {
                    ftpServer = _configuration["FtpSettingsStaging:Server"];
                    ftpPort = int.Parse(_configuration["FtpSettingsStaging:Port"]);
                    ftpUsername = _configuration["FtpSettingsStaging:Username"];
                    ftpPassword = _configuration["FtpSettingsStaging:Password"];
                }
                else if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Production")
                {
                    ftpServer = _configuration["FtpSettingsProduction:Server"];
                    ftpPort = int.Parse(_configuration["FtpSettingsProduction:Port"]);
                    ftpUsername = _configuration["FtpSettingsProduction:Username"];
                    ftpPassword = _configuration["FtpSettingsProduction:Password"];
                }

                string ftpDirectoryPath = $"{fileInfo.UploadPath}".TrimStart('/');

               
                await CreateFtpDirectoriesAsync(ftpServer, ftpPort, ftpDirectoryPath, ftpUsername, ftpPassword);

                
                var uploadedFileDetails = new List<dynamic>();

                foreach (var file in fileInfo.file)
                {
                    if (file.Length == 0) continue;

                    string originalFileName = Path.GetFileName(file.FileName);
                    string fileNameWithoutSpace = $"{Guid.NewGuid()}_{originalFileName.Replace(" ", "_")}";

                    string ftpFilePath = $"{ftpDirectoryPath}/{fileNameWithoutSpace}";
                    string fullFtpUrl = $"ftp://{ftpServer}:{ftpPort}/{ftpFilePath}";

                    _logger.LogInformation($"Attempting to upload file to FTP server: {fullFtpUrl}");

                    // Start file upload
                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(fullFtpUrl);
                    request.Method = WebRequestMethods.Ftp.UploadFile;
                    request.Credentials = new NetworkCredential(ftpUsername, ftpPassword);
                    request.UsePassive = true;
                    request.Timeout = 30000; 
                    request.ReadWriteTimeout = 60000; 

                    using (Stream ftpStream = await request.GetRequestStreamAsync())
                    using (Stream fileStream = file.OpenReadStream())
                    {
                        await fileStream.CopyToAsync(ftpStream);
                    }

                    _logger.LogInformation($"File {originalFileName} uploaded successfully");

                   
                    uploadedFileDetails.Add(new
                    {
                        OriginalFileName = originalFileName,
                        UploadedFilePath = "/" + ftpFilePath
                    });
                }

                mes.success = true;
                mes.statuscode = 200;
                mes.message = "Files uploaded successfully";
                mes.data = uploadedFileDetails; 
                return mes;
            }
            catch (WebException webEx)
            {
                _logger.LogError($"WebException: {webEx.Message}, Status: {webEx.Status}");
                if (webEx.Response != null)
                {
                    using (var reader = new StreamReader(webEx.Response.GetResponseStream()))
                    {
                        string responseText = await reader.ReadToEndAsync();
                        _logger.LogError($"FTP server response: {responseText}");
                    }
                }
                mes.statuscode = 500;
                mes.success = false;
                mes.message = $"FTP error: {webEx.Message}";
                return mes;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in FileUploader: {ex}");
                mes.statuscode = 500;
                mes.success = false;
                mes.message = $"Internal server error: {ex.Message}";
                return mes;
            }
        }
    }
}
