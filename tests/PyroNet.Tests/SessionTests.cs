using System.Security.Cryptography;
using PyroNet.Session;
using Xunit;

namespace PyroNet.Tests;

public class SessionTests
{
    [Fact]
    public void StringSession_ExportImport_RoundTrip()
    {
        var original = new MtProtoSession
        {
            DcId = 5,
            ServerAddress = "149.154.171.5",
            Port = 443,
            AuthKey = RandomNumberGenerator.GetBytes(256),
            AuthKeyId = 0x1122334455667788L,
            Salt = 987654321L,
        };

        var exported = StringSession.Export(original);
        var imported = StringSession.Import(exported);

        Assert.Equal(original.DcId, imported.DcId);
        Assert.Equal(original.ServerAddress, imported.ServerAddress);
        Assert.Equal(original.Port, imported.Port);
        Assert.Equal(original.AuthKeyId, imported.AuthKeyId);
        Assert.Equal(original.Salt, imported.Salt);
        Assert.Equal(original.AuthKey, imported.AuthKey);
    }

    [Fact]
    public async Task FileSessionStore_SaveLoad_RoundTrip()
    {
        var name = Path.Combine(Path.GetTempPath(), $"pyronet_test_{Guid.NewGuid():N}");
        try
        {
            var store = new FileSessionStore(name);
            var session = new MtProtoSession
            {
                DcId = 4,
                ServerAddress = "149.154.167.91",
                AuthKey = RandomNumberGenerator.GetBytes(256),
                AuthKeyId = 42,
            };

            await store.SaveAsync(session);
            var loaded = await store.LoadAsync();

            Assert.Equal(4, loaded.DcId);
            Assert.Equal("149.154.167.91", loaded.ServerAddress);
            Assert.Equal(42, loaded.AuthKeyId);
            Assert.Equal(session.AuthKey, loaded.AuthKey);
        }
        finally
        {
            File.Delete($"{name}.pyronet.json");
        }
    }
}
