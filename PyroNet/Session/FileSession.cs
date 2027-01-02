using System.Text.Json;
using System.Text.Json.Serialization;

namespace PyroNet.Session;

/// <summary>
/// Holds the MTProto DC endpoint, 256-byte authorization key, and update state.
/// </summary>
public sealed class MtProtoSession
{
    public ushort DcId { get; set; } = 2;
    public bool IsTestServer { get; set; } = false;
    public bool IsMediaOnly  { get; set; } = false;
    public string ServerAddress { get; set; } = "149.154.167.50";
    public int Port { get; set; } = 443;
    public byte[] AuthKey { get; set; } = [];
    public long AuthKeyId { get; set; }
    public long Salt { get; set; }
    public long TimeOffset { get; set; }
    public int SeqNo { get; set; }
    public int Pts { get; set; }
    public int Qts { get; set; }
    public int Date { get; set; }
    public int Seq { get; set; }
}

/// <summary>
/// Persists <see cref="MtProtoSession"/> data to a local <c>.pyronet.json</c> file.
/// </summary>
public sealed class FileSessionStore
{
    private readonly string _path;
    private readonly SemaphoreSlim _ioLock = new(1, 1);

    public FileSessionStore(string sessionName)
    {
        _path = Path.GetFullPath($"{sessionName}.pyronet.json");
    }

    public async Task<MtProtoSession> LoadAsync(CancellationToken ct = default)
    {
        await _ioLock.WaitAsync(ct);
        try
        {
            if (!File.Exists(_path)) return new MtProtoSession();
            await using var fs = File.OpenRead(_path);
            return await JsonSerializer.DeserializeAsync(fs, MtProtoSessionJsonContext.Default.MtProtoSession, ct)
                   ?? new MtProtoSession();
        }
        finally
        {
            _ioLock.Release();
        }
    }

    public async Task SaveAsync(MtProtoSession session, CancellationToken ct = default)
    {
        await _ioLock.WaitAsync(ct);
        try
        {
            var tmpPath = $"{_path}.{Environment.ProcessId}.tmp";
            await using (var fs = File.Create(tmpPath))
            {
                await JsonSerializer.SerializeAsync(fs, session, MtProtoSessionJsonContext.Default.MtProtoSession, ct);
            }
            File.Move(tmpPath, _path, overwrite: true);
        }
        finally
        {
            _ioLock.Release();
        }
    }
}

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(MtProtoSession))]
internal partial class MtProtoSessionJsonContext : JsonSerializerContext
{
}
