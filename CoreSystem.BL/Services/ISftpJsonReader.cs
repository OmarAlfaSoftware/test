using CoreSystem.Shared.enums;

namespace EdiIntegration.SftpService
{
    public interface ISftpJsonReader<T>
    {
        List<T> ReadAndMoveJsonFiles(string remotePath);
        void UploadJsonFiles(Dictionary<string, T> items, string remotePath, EDIMessage edi);
    }


}
