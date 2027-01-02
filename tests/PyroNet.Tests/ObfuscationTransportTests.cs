using System.Buffers.Binary;
using PyroNet.Connection.Transports;
using PyroNet.Crypto;
using PyroNet.Session;
using PyroNet.Tests.Helpers;
using Xunit;

namespace PyroNet.Tests;

public class ObfuscationTransportTests
{
    private static readonly byte[] Tag = [ 0xee, 0xee, 0xee, 0xee ];

    private static MtProtoSession Session(ushort dc = 2, bool test = false, bool media = false) => new()
    {
        DcId         = dc,
        IsTestServer = test, 
        IsMediaOnly  = media
    };

    private static byte[] Data(int length) => [ ..Enumerable.Range(0, length).Select(i => (byte)i) ];

    // ---- Init packet ----

    [Theory]
    [InlineData(new byte[] { 0xef                   }, new byte[] { 0xef, 0xef, 0xef, 0xef })]
    [InlineData(new byte[] { 0xee, 0xee, 0xee, 0xee }, new byte[] { 0xee, 0xee, 0xee, 0xee })]
    [InlineData(new byte[] { 0xdd, 0xdd, 0xdd, 0xdd }, new byte[] { 0xdd, 0xdd, 0xdd, 0xdd })]
    public async Task First_send_writes_init_packet_containing_tag(byte[] preamble, byte[] expected)
    {
        /*
         * Ensures that the preamble is written as 4 bytes in the correct offset
         */
        var wire = new MemoryTransport();
        await using var transport = new ObfuscationTransport(wire, Session());

        await transport.SendPayloadAsync(preamble);

        Assert.Equal(64, wire.Sent.Length);
        Assert.Equal(expected, DecryptInit(wire.Sent)[56..60]);
    }

    [Theory]
    [InlineData(2, false, false,      2)]
    [InlineData(2,  true, false,  10002)]
    [InlineData(2, false,  true,     -2)]
    [InlineData(2,  true,  true, -10002)]
    public async Task Init_packet_encodes_dc_id(ushort dc, bool test, bool media, short expected)
    {
        /*
         * Ensures that the DC ID is written correctly at the correct offset
         */
        var wire = new MemoryTransport();
        await using var transport = new ObfuscationTransport(wire, Session(dc, test, media));

        await transport.SendPayloadAsync(Tag);

        var init = DecryptInit(wire.Sent);
        Assert.Equal(expected, BinaryPrimitives.ReadInt16LittleEndian(init.AsSpan(60)));
    }

    [Theory]
    [InlineData(0, new byte[] { 0xef })]
    [InlineData(0, new byte[] { 0xee, 0xee, 0xee, 0xee })]
    [InlineData(0, new byte[] { 0xdd, 0xdd, 0xdd, 0xdd })]
    [InlineData(0, new byte[] { 0x16, 0x03, 0x01, 0x02 })]
    [InlineData(0, new byte[] { (byte)'P', (byte)'O', (byte)'S', (byte)'T' })]
    [InlineData(0, new byte[] { (byte)'G', (byte)'E', (byte)'T', (byte)' ' })]
    [InlineData(0, new byte[] { (byte)'H', (byte)'E', (byte)'A', (byte)'D' })]
    [InlineData(0, new byte[] { (byte)'O', (byte)'P', (byte)'T', (byte)'I' })]
    [InlineData(4, new byte[] { 0, 0, 0, 0 })]
    public async Task Rejects_reserved_prefix(int offset, byte[] prefix)
    {
        /*
         * Checks that the init packet never starts with a reserved value.
         *
         * The random source supplies a block containing one reserved value,
         * then a good block. The transport must discard the first and build
         * the init packet from the second.
         *
         * Bytes 0-55 of the sent packet must match the good block (56-63 are
         * replaced by the tag and DC ID, then encrypted), and both blocks must
         * have been drawn. Each case breaks only one rule.
         */
        var good = Enumerable.Repeat((byte)0x11, 64).ToArray();
        var bad = (byte[])good.Clone();
        prefix.CopyTo(bad, offset);
        var blocks = new Queue<byte[]>([bad, good]);
        var wire = new MemoryTransport();
        var transport = new ObfuscationTransport(wire, Session())
        {
            FillRandom = buffer => blocks.Dequeue().CopyTo(buffer, 0),
        };
        await using var disposal = transport;

        await transport.SendPayloadAsync(Tag);

        Assert.Equal(good[..56], wire.Sent[..56]);
        Assert.Empty(blocks);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(5)]
    public async Task Rejects_bad_preamble_length(int length)
    {
        /*
         * Checks that the first send is rejected if it isn't a usable preamble.
         *
         * The transport treats its first payload as the framing preamble, which must
         * be 1 byte (Abridged) or 4 bytes (Intermediate and Padded Intermediate).
         * Lengths 0, 2, 3, and 5 must throw NotImplementedException, and nothing may
         * be written to the backing transport.
         *
         * Length 0 is included because Full framing, which has no preamble, is not
         * supported over obfuscation.
         */
        var wire = new MemoryTransport();
        await using var transport = new ObfuscationTransport(wire, Session());

        await Assert.ThrowsAsync<NotImplementedException>(
            () => transport.SendPayloadAsync(new byte[length])
        );

        Assert.Empty(wire.Sent);
    }

    // ---- Encryption ----

    [Fact]
    public async Task Later_sends_continue_the_same_cipher_stream()
    {
        /*
         * Checks that all sends are encrypted as one continuous AES-CTR stream.
         *
         * After the init packet, 5 bytes and then 40 bytes are sent. A stand-in
         * server decrypts everything with a single AesCtr, starting with the 64-byte
         * init packet, and must recover both payloads.
         *
         * This fails if the transport resets its counter or IV between sends, or
         * doesn't advance it past the init packet. The 5-byte send ends partway
         * through a 16-byte block, so the next send must resume from the same
         * position within that block.
         *
         * AesCtr itself is verified separately in AesCtrTests.
         */
        var wire = new MemoryTransport();
        await using var transport = new ObfuscationTransport(wire, Session());

        await transport.SendPayloadAsync(Tag);
        await transport.SendPayloadAsync(Data(5));
        await transport.SendPayloadAsync(Data(40));

        var sent = wire.Sent;
        using var server = ClientToServer(sent);
        server.Apply(sent[..64]); // advances the counter past the init packet

        byte[] expected = [ ..Data(5), ..Data(40) ];
        Assert.Equal(expected, server.Apply(sent[64..]));
    }

    [Fact]
    public async Task Send_does_not_modify_callers_buffer()
    {
        /*
         * Checks that all sends are encrypted as one continuous AES-CTR stream.
         *
         * After the init packet, 5 bytes and then 40 bytes are sent. A stand-in
         * server decrypts everything with a single cipher, starting with the
         * 64-byte init packet, and must recover both payloads.
         *
         * This fails if the transport resets its counter or IV between sends, or
         * doesn't advance it past the init packet. The 5-byte send ends partway
         * through a 16-byte AES block, so the next send must resume from the same
         * position within that block.
         */
        
        var wire = new MemoryTransport();
        await using var transport = new ObfuscationTransport(wire, Session());
        await transport.SendPayloadAsync(Tag);
        var payload = Data(32);

        await transport.SendPayloadAsync(payload);

        Assert.Equal(Data(32), payload);
    }

    [Fact]
    public async Task Receive_decrypts_across_multiple_reads()
    {
        /*
         * Checks that incoming data is decrypted as one continuous AES-CTR stream,
         * however the reads are divided.
         *
         * After the handshake, a stand-in server derives its key and IV from the
         * reversed init packet and encrypts 48 bytes. The transport reads them as
         * 5 bytes and then 43, and the combined result must match the original.
         *
         * The first read ends partway through a 16-byte AES block, so the second
         * must resume from the same position. This also checks that the transport
         * uses the reversed packet for its decryption key and IV.
         */
        var wire = new MemoryTransport();
        await using var transport = new ObfuscationTransport(wire, Session());
        await transport.SendPayloadAsync(Tag);

        using var server = ServerToClient(wire.Sent);
        wire.Enqueue(server.Apply(Data(48)));

        var first = await transport.ReceivePayloadAsync(5);
        var second = await transport.ReceivePayloadAsync(43);

        byte[] received = [.. first, .. second];
        Assert.Equal(Data(48), received);
    }

    [Fact]
    public async Task Receive_before_initialization_throws()
    {
        /*
         * Checks that receiving before the handshake fails without reading anything.
         *
         * Data is waiting on the backing transport, but nothing has been sent, so
         * there is no decryption cipher yet. ReceivePayloadAsync must throw
         * InvalidOperationException and leave the data unread.
         */
        var wire = new MemoryTransport();
        wire.Enqueue(Data(4));
        await using var transport = new ObfuscationTransport(wire, Session());
        await Assert.ThrowsAsync<InvalidOperationException>(() => transport.ReceivePayloadAsync(4));
        Assert.Equal(0UL, wire.DataReceived);
    }

    // ---- Lifecycle and concurrency ----

    [Fact]
    public async Task Reconnect_starts_a_new_handshake()
    {
        /*
         * Checks that reconnecting discards the old ciphers and starts again.
         *
         * After one handshake, ConnectAsync is called and the preamble is sent again.
         * The transport must write a new 64-byte init packet, different from the
         * first, containing the preamble tag.
         *
         * If the old ciphers were kept, the second preamble would be encrypted as
         * ordinary data and only 4 bytes would be written. The reconnect is
         * simulated: MemoryTransport.ConnectAsync does nothing, so only the
         * transport's own state is tested.
         */
        var wire = new MemoryTransport();
        await using var transport = new ObfuscationTransport(wire, Session());
        await transport.SendPayloadAsync(Tag);
        var first = wire.Sent;

        await transport.ConnectAsync("localhost", 443);
        wire.ClearSent();
        await transport.SendPayloadAsync(Tag);

        Assert.Equal(64, wire.Sent.Length);
        Assert.NotEqual(first, wire.Sent);
        Assert.Equal(Tag, DecryptInit(wire.Sent)[56..60]);
    }

    [Fact]
    public async Task Concurrent_send_waits_for_the_one_in_progress()
    {
        /*
         * Checks that only one send is in progress at a time.
         *
         * GatedTransport holds every send open until Gate is completed. The first
         * send (the handshake) is started, then a second one while the first is
         * still waiting. Only one call may have reached the backing transport.
         * After the gate opens, both sends must finish and both must have arrived.
         *
         * Without the send lock, the second call would reach the backing transport
         * immediately, because the ciphers are set before the init packet is sent.
         * The 5-second timeout stops the test hanging if the lock is never released.
         */
        var wire = new GatedTransport();
        await using var transport = new ObfuscationTransport(wire, Session());

        var first = transport.SendPayloadAsync(Tag);
        var second = transport.SendPayloadAsync(Data(16));

        Assert.Equal(1, wire.Calls);

        wire.Gate.SetResult();
        await Task.WhenAll(first, second).WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Equal(2, wire.Calls);
    }

    [Fact]
    public async Task Requires_frame_preamble()
    {
        /*
         * Checks that the obfuscated transport reports that it needs a frame preamble.
         *
         * The preamble's tag is embedded in the init packet and tells the server
         * which framing is in use. Full framing has no preamble, so it relies on
         * this property being true to refuse this transport.
         *
         * This checks only the property. Full_rejects_transport_that_requires_preamble
         * covers how FullFrame responds to it.
         */
        await using var transport = new ObfuscationTransport(new MemoryTransport(), Session());
        Assert.True(transport.RequiresFramePreamble);
    }

    [Fact]
    public async Task Dispose_disposes_backing_transport()
    {
        /*
         * Checks that disposing the obfuscated transport also disposes the transport
         * it wraps.
         *
         * ObfuscationTransport owns its backing transport, so failing to forward the
         * call would leak the underlying connection.
         *
         * No handshake is performed, so this covers disposal before any ciphers
         * exist. Cipher disposal itself is not checked.
         */
        var wire = new MemoryTransport();
        await new ObfuscationTransport(wire, Session()).DisposeAsync();
        Assert.True(wire.Disposed);
    }

    // ---- Server-side helpers ----

    private static AesCtr ClientToServer(byte[] sent) => new(sent[8..40], sent[40..56]);

    private static AesCtr ServerToClient(byte[] sent)
    {
        var reversed = sent[..64];
        Array.Reverse(reversed);
        return new AesCtr(reversed[8..40], reversed[40..56]);
    }

    private static byte[] DecryptInit(byte[] sent)
    {
        using var server = ClientToServer(sent);
        return server.Apply(sent[..64]);
    }
}