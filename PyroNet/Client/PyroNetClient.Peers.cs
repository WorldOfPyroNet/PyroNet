using System.Collections.Concurrent;
using PyroNet.TL.Schema;

namespace PyroNet;

public sealed partial class PyroNetClient
{
    private readonly ConcurrentDictionary<long, long> _userAccessHashes = new();
    private readonly ConcurrentDictionary<long, long> _channelAccessHashes = new();

    internal void CacheUserAccessHash(long userId, long accessHash)
    {
        if (userId != 0 && accessHash != 0)
            _userAccessHashes[userId] = accessHash;
    }

    internal void CacheChannelAccessHash(long channelId, long accessHash)
    {
        if (channelId != 0 && accessHash != 0)
            _channelAccessHashes[channelId] = accessHash;
    }

    public IInputPeer ResolvePeer(long chatId)
    {
        if (chatId > 0)
        {
            _userAccessHashes.TryGetValue(chatId, out var hash);
            return new InputPeerUser { UserId = chatId, AccessHash = hash };
        }

        const long channelPrefix = -1000000000000;
        if (chatId < channelPrefix)
        {
            var channelId = -(chatId - channelPrefix);
            _channelAccessHashes.TryGetValue(channelId, out var hash);
            return new InputPeerChannel { ChannelId = channelId, AccessHash = hash };
        }

        return new InputPeerChat { ChatId = -chatId };
    }

    public IInputUser ResolveInputUser(long userId)
    {
        _userAccessHashes.TryGetValue(userId, out var hash);
        return new InputUser { UserId = userId, AccessHash = hash };
    }

    public IInputChannel ResolveInputChannel(long chatId)
    {
        const long channelPrefix = -1000000000000;
        var channelId = chatId < channelPrefix ? -(chatId - channelPrefix) : Math.Abs(chatId);
        _channelAccessHashes.TryGetValue(channelId, out var hash);
        return new InputChannel { ChannelId = channelId, AccessHash = hash };
    }
}
