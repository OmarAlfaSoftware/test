using CoreSystem.DAL.Context.Context;
using CoreSystem.DAL.Context.Models;
using CoreSystem.Shared.Common;
using CoreSystem.Shared.DTOs.Marketplace;
using CoreSystem.Shared.enums;
using CoreSystem.Shared.HttpModels.Request;
using CoreSystem.Shared.Infrastructure;
using Microsoft.Extensions.Configuration;
using Renci.SshNet;
using System.Text.Json;
using static System.Net.WebRequestMethods;

public class AurebusSFTPClient
{
    private SftpClient sftp;
    private readonly AppDbContext dbContext;
    private string? _host;
    private int _port;
    private string _username;
    private string _password;
    private string _remoteDirectory;

    public AurebusSFTPClient(AppDbContext dbContext, IConfiguration configuration)
    {
        this.dbContext = dbContext;

        _host = configuration["AurebusSftpConfig:Host"];
        _port = int.Parse(configuration["AurebusSftpConfig:Port"]);
        _username = configuration["AurebusSftpConfig:Username"];
        _password = Environment.GetEnvironmentVariable("SFTP_PASSWORD") ?? configuration["AurebusSftpConfig:Password"];
        _remoteDirectory = configuration["AurebusSftpConfig:RemoteDirectory"];
    }

    public async Task<Result<List<OrdersMessage>>> GetOrdersAsync()
    {
        try
        {
            await ConnectAsync();

            var result = new List<OrdersMessage>();
            var remotePath = $"{_remoteDirectory}/{EDIMessage.ORDERS}";

            var messagesFiles = sftp.ListDirectory(remotePath)
                                .Where(f => !f.IsDirectory && f.Name.EndsWith(".json"))
                                .ToList();

            foreach (var file in messagesFiles)
            {
                using var stream = new MemoryStream();
                sftp.DownloadFile(file.FullName, stream);
                stream.Position = 0;

                var obj = JsonSerializer.Deserialize<OrdersMessage>(stream);

                result.Add(obj);

            }

            Disconnect();


            return Result<List<OrdersMessage>>.Success(result);

        }
        catch (Exception ex)
        {
            return Result<List<OrdersMessage>>.Failure(ex);
        }

    }
    public async Task<Result> SaveOrderResponses(List<OrderResponseMessage> messages)
    {
        try
        {
            await ConnectAsync();
            foreach (var message in messages)
            {
                var messageSection = message.SeedelFor.Contents.First().Groups.First().Messages.First();
                var orderNumber = messageSection.References.First(r => r.Qualifier == CommonQualifiers.ORDER_NUMBER).Reference;
                var fileName = $"{orderNumber}.json";
                var filePath = $"{_remoteDirectory}/{EDIMessage.ORDRSP}/{fileName}";

                using var stream = new MemoryStream();
                JsonSerializer.Serialize(stream, message);
                stream.Position = 0;
                if (sftp.Exists(filePath))
                {
                    sftp.DeleteFile(filePath);
                }
                sftp.UploadFile(stream, filePath);
            }
            Disconnect();
            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(ex.Message);
        }
    }
    public async Task<Result> SaveDisadv(List<EdifactDesadvMessage> messages)
    {
        try
        {
            await ConnectAsync();
            foreach (var message in messages)
            {
                var messageSection = message.SeeDesadv.Contents.First().Groups.First().Messages.First();
                var orderNumber = messageSection.AdvancedShippingNotice.First().References.First(r => r.Qualifier == CommonQualifiers.ORDER_NUMBER).Reference ?? "unknown";
                var fileName = $"{orderNumber}.json";
                var filePath = $"{_remoteDirectory}/{EDIMessage.DESADV}/{fileName}";
                using var stream = new MemoryStream();
                JsonSerializer.Serialize(stream, message);
                stream.Position = 0;
                if (sftp.Exists(filePath))
                {
                    sftp.DeleteFile(filePath);
                }
                sftp.UploadFile(stream, filePath);
            }
            Disconnect();
            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(ex.Message);
        }
    }
    public async Task<Result> SaveInvioc(List<EdifactInvoicMessage> messages)
    {
        try
        {
            await ConnectAsync();
            foreach (var message in messages)
            {
                var messageSection = message.SeeInvoic.Contents.First().Groups.First().Messages.First();
                var orderNumber = messageSection.Reference.First(r => r.Qualifier == CommonQualifiers.ORDER_NUMBER).Reference ?? "unknown";
                var fileName = $"{orderNumber}.json";
                var filePath = $"{_remoteDirectory}/{EDIMessage.INVOIC}/{fileName}";
                using var stream = new MemoryStream();
                JsonSerializer.Serialize(stream, message);
                stream.Position = 0;
                if (sftp.Exists(filePath))
                {
                    sftp.DeleteFile(filePath);
                }
                sftp.UploadFile(stream, filePath);
            }
            Disconnect();
            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(ex.Message);
        }
    }


    /// <summary>
    /// prefer to use orderId in fileNameWithoutExtention
    /// </summary>
    /// <param name="fileNameWithoutExtention"></param>
    /// <returns></returns>
    public Result MoveFileToArchiveAsync(string fileNameWithoutExtention)
    {
        try
        {
            if (sftp == null || !sftp.IsConnected)
            {
                ConnectAsync().GetAwaiter().GetResult();
            }
            var fileNameWithExtention = $"{fileNameWithoutExtention}.json";
            var source = $"{_remoteDirectory}/{EDIMessage.ORDERS}/{fileNameWithExtention}";
            var destination = $"{_remoteDirectory}/{EDIMessage.ORDERS}/success/{fileNameWithExtention}";
            var directory = Path.GetDirectoryName(destination)?.Replace("\\", "/");
            if (!string.IsNullOrWhiteSpace(directory) && !sftp.Exists(directory))
            {
                sftp.CreateDirectory(directory);
            }

            sftp.RenameFile(source, destination);
            Disconnect();
            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(ex.Message);
        }

    }
    private async Task ConnectAsync()
    {
        sftp = new SftpClient(_host, _port, _username, _password);
        await sftp.ConnectAsync(new CancellationToken());
    }
    private void Disconnect()
    {
        if (sftp.IsConnected)
        {
            sftp.Disconnect();
        }
    }
}


