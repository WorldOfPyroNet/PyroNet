using PyroNet.TL.Schema;

namespace PyroNet;

public sealed partial class PyroNetClient
{
    public async Task<IInputFile> UploadFileAsync(
        Stream stream,
        string fileName,
        int partSize = 512 * 1024,
        CancellationToken ct = default)
    {
        var fileId = RandomInt64();
        var buffer = new byte[partSize];
        var partIndex = 0;

        while (true)
        {
            var read = await stream.ReadAsync(buffer.AsMemory(0, partSize), ct);
            if (read == 0) break;

            var chunk = read == partSize ? buffer : buffer[..read];
            await Api.Upload.SaveFilePartAsync(fileId, partIndex, chunk, ct);
            partIndex++;
        }

        return new InputFile
        {
            Id = fileId,
            Parts = partIndex,
            Name = fileName,
            Md5Checksum = string.Empty,
        };
    }

    public async Task<IUpdates> SendDocumentAsync(
        long chatId,
        Stream stream,
        string fileName,
        string? caption = null,
        string mimeType = "application/octet-stream",
        CancellationToken ct = default)
    {
        var inputFile = await UploadFileAsync(stream, fileName, ct: ct);
        var media = new InputMediaUploadedDocument
        {
            File = inputFile,
            MimeType = mimeType,
            Attributes = [new DocumentAttributeFilename { FileName = fileName }],
        };

        return await Api.Messages.SendMediaAsync(
            peer: ResolvePeer(chatId),
            media: media,
            message: caption ?? string.Empty,
            randomId: RandomInt64(),
            ct: ct);
    }

    public async Task<IUpdates> SendPhotoAsync(
        long chatId,
        Stream stream,
        string fileName = "photo.jpg",
        string? caption = null,
        CancellationToken ct = default)
    {
        var inputFile = await UploadFileAsync(stream, fileName, ct: ct);
        var media = new InputMediaUploadedPhoto { File = inputFile };

        return await Api.Messages.SendMediaAsync(
            peer: ResolvePeer(chatId),
            media: media,
            message: caption ?? string.Empty,
            randomId: RandomInt64(),
            ct: ct);
    }
}
