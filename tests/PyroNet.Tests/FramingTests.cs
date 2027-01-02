using System.Buffers.Binary;
using PyroNet.Connection.Frames;
using PyroNet.Connection.Transports;
using PyroNet.Crypto;
using PyroNet.Tests.Helpers;
using Xunit;

namespace PyroNet.Tests;

public class FramingTests
{
    public enum Kind { Full, Abridged, Intermediate, Padded }

    private static IFrame Create(Kind kind, ITransport transport) => kind switch
    {
        Kind.Full         => new FullFrame(transport),
        Kind.Abridged     => new AbridgedFrame(transport),
        Kind.Intermediate => new IntermediateFrame(transport),
        _                 => new PaddedIntermediateFrame(transport),
    };

    // Non-zero bytes, so it looks like an encrypted message (auth_key_id != 0).
    private static byte[] Payload(int length) => [ ..Enumerable.Range(0, length).Select(i => (byte)(i % 251 + 1)) ];

    private static byte[] Le(int value)
    {
        var bytes = new byte[4];
        BinaryPrimitives.WriteInt32LittleEndian(bytes, value);
        return bytes;
    }

    private static byte[] FullPacket(int sequence, byte[] payload)
    {
        byte[] body = [ ..Le(payload.Length + 12), ..Le(sequence), ..payload ];
        return [ ..body, ..Le(unchecked((int)Crc32.Compute(body))) ];
    }

    // ---- Common behaviour ----

    [Theory]
    [InlineData(Kind.Full,         new byte[] {                        })]
    [InlineData(Kind.Abridged,     new byte[] { 0xef                   })]
    [InlineData(Kind.Intermediate, new byte[] { 0xee, 0xee, 0xee, 0xee })]
    [InlineData(Kind.Padded,       new byte[] { 0xdd, 0xdd, 0xdd, 0xdd })]
    public async Task Connect_sends_preamble(Kind kind, byte[] expected)
    {
        /*
         * Ensures that a preamble is sent on connect
         */
        var transport = new MemoryTransport();
        await using var frame = Create(kind, transport);
        await frame.ConnectAsync("localhost", 443);
        Assert.Equal(expected, transport.Sent);
    }

    [Fact]
    public async Task Full_rejects_transport_that_requires_preamble()
    {
        /*
         * Ensures that Full framing throws an error when the transport
         * requires a preamble.  Despite the docs saying that obfuscation
         * supports all frames, in practice, Telegram servers expect a
         * preamble.
         */
        var transport = new MemoryTransport { RequiresFramePreamble = true };

        await Assert.ThrowsAnyAsync<Exception>(async () =>
        {
            await using var frame = new FullFrame(transport);
        });

        Assert.Empty(transport.Sent);
    }

    [Theory]
    [CombinedSizes]
    public async Task Round_trips(Kind kind, int length)
    {
        /*
         * Checks that each framing can read back what it writes.
         * A payload is sent through one frame, and the bytes it produced are fed to a
         * new frame of the same kind.
         *
         * Verifies that:
         *  - the received payload matches the one sent (Padded Intermediate may leave
         *    padding on the end, so only the first `length` bytes are compared);
         *  - the receiver consumes exactly as many bytes as the sender wrote.
         *
         * Sizes (from CombinedSizes) include 504 and 508 bytes, either side of where
         * Abridged switches from a 1-byte to a 4-byte length header, and 65536 bytes
         * for a large frame.
         *
         * Only a single packet is sent, without obfuscation. Since both ends use the
         * same implementation, a mistake shared by send and receive would not be
         * caught here; the wire-format tests cover that.
         */
        var wire = new MemoryTransport();
        await using var sender = Create(kind, wire);
        await sender.SendPacketAsync(Payload(length));

        var input = new MemoryTransport();
        input.Enqueue(wire.Sent);
        await using var receiver = Create(kind, input);
        var received = await receiver.ReceivePacketAsync();

        if (kind == Kind.Padded)
        {
            Assert.Equal(Payload(length), received.Take(length));
        }
        else
        {
            Assert.Equal(Payload(length), received);
        }

        Assert.Equal((ulong)wire.Sent.Length, input.DataReceived);
    }

    [Theory]
    [InlineData(Kind.Full)]
    [InlineData(Kind.Abridged)]
    [InlineData(Kind.Intermediate)]
    [InlineData(Kind.Padded)]
    public async Task Dispose_disposes_transport(Kind kind)
    {
        /*
         * Ensures that disposing the Frame also disposes
         * the underlying transport instance
         */
        var transport = new MemoryTransport();
        await Create(kind, transport).DisposeAsync();
        Assert.True(transport.Disposed);
    }

    // ---- Abridged ----

    [Theory]
    [InlineData(8,      new byte[] { 2               })]
    [InlineData(504,    new byte[] { 126             })]
    [InlineData(508,    new byte[] { 0x7f, 127, 0, 0 })]
    [InlineData(262144, new byte[] { 0x7f, 0, 0, 1   })]
    public async Task Abridged_writes_header(int length, byte[] header)
    {
        /*
         * Ensures that the Abridged frame sends the length correctly
         */
        var transport = new MemoryTransport();
        await using var frame = new AbridgedFrame(transport);

        await frame.SendPacketAsync(Payload(length));

        byte[] expected = [ ..header, ..Payload(length) ];
        Assert.Equal(expected, transport.Sent);
    }

    // ---- Intermediate ----

    [Fact]
    public async Task Intermediate_writes_little_endian_length()
    {
        /*
         * Ensures that the Intermediate frame sends the length correctly
         */
        var transport = new MemoryTransport();
        await using var frame = new IntermediateFrame(transport);

        await frame.SendPacketAsync(Payload(300));

        byte[] expected = [.. Le(300), .. Payload(300)];
        Assert.Equal(expected, transport.Sent);
    }

    // ---- Padded intermediate ----

    [Theory]
    [InlineData(false, 15)]
    [InlineData(true, 256)]
    public async Task Padded_length_covers_payload_and_padding(bool plain, int maxPadding)
    {
        /*
         * Ensures that the Padded Intermediate frame sends the length correctly.
         * Because padding is random, several iterations are performed to test that
         * it never exceeds the max.
         */
        var payload = Payload(40);
        if (plain) Array.Clear(payload, 0, 8);
        var transport = new MemoryTransport();
        await using var frame = new PaddedIntermediateFrame(transport);

        for (var i = 0; i < 200; i++)
        {
            transport.ClearSent();
            await frame.SendPacketAsync(payload);
            var wire = transport.Sent;

            Assert.Equal(wire.Length - 4, BinaryPrimitives.ReadInt32LittleEndian(wire));
            Assert.InRange(wire.Length - 4 - payload.Length, 0, maxPadding);
            Assert.Equal(payload, wire.Skip(4).Take(payload.Length));
        }
    }

    [Fact]
    public async Task Padded_rejects_short_outgoing_payload()
    {
        /*
         * Ensures that the Padded Intermediate frame rejects payloads that are too small
         */
        await using var frame = new PaddedIntermediateFrame(new MemoryTransport());
        await Assert.ThrowsAsync<ArgumentException>(() => frame.SendPacketAsync(new byte[7]));
    }

    [Theory]
    [InlineData(-1)]
    public async Task Padded_rejects_bad_length(int length)
    {
        /*
         * Ensures that the Padded Intermediate frame rejects invalid incoming data
         */
        var transport = new MemoryTransport();
        transport.Enqueue(Le(length));
        await using var frame = new PaddedIntermediateFrame(transport);

        await Assert.ThrowsAsync<InvalidDataException>(() => frame.ReceivePacketAsync());
    }

    // ---- Full ----

    [Fact]
    public async Task Full_numbers_outgoing_packets_from_zero()
    {
        /*
         * Ensures that Full framing enforces sending sequential sequence
         * numbers starting with 0.
         */
        var transport = new MemoryTransport();
        await using var frame = new FullFrame(transport);

        await frame.SendPacketAsync(Payload(16));
        await frame.SendPacketAsync(Payload(32));

        byte[] expected = [ ..FullPacket(0, Payload(16)), ..FullPacket(1, Payload(32)) ];
        Assert.Equal(expected, transport.Sent);
    }

    [Fact]
    public async Task Full_accepts_consecutive_sequence_numbers()
    {
        /*
         * Ensures that Full framing enforces receiving sequential sequence
         * numbers starting with 0.
         */
        var transport = new MemoryTransport();
        transport.Enqueue(FullPacket(0, Payload(16)));
        transport.Enqueue(FullPacket(1, Payload(32)));
        await using var frame = new FullFrame(transport);

        Assert.Equal(Payload(16), await frame.ReceivePacketAsync());
        Assert.Equal(Payload(32), await frame.ReceivePacketAsync());
    }

    [Fact]
    public async Task Full_resets_sequence_numbers_on_reconnect()
    {
        /*
         * Checks that reconnecting restarts both Full framing sequence numbers at 0.
         *
         * One packet is sent and one received, which advances both counters. After
         * ConnectAsync is called again, the test verifies that:
         *  - the next packet sent is numbered 0;
         *  - an incoming packet numbered 0 is accepted.
         */
        var transport = new MemoryTransport();
        await using var frame = new FullFrame(transport);
        
        transport.Enqueue(FullPacket(0, Payload(16)));
        await frame.SendPacketAsync(Payload(16));
        await frame.ReceivePacketAsync();

        await frame.ConnectAsync("localhost", 443);
        transport.ClearSent();
        transport.Enqueue(FullPacket(0, Payload(16)));
        await frame.SendPacketAsync(Payload(16));

        Assert.Equal(FullPacket(0, Payload(16)), transport.Sent);
        Assert.Equal(Payload(16), await frame.ReceivePacketAsync());
    }

    [Fact]
    public async Task Full_rejects_bad_crc()
    {
        /*
         * Checks that Full framing rejects a packet whose CRC32 doesn't match.
         *
         * A valid packet with sequence number 0 is built, then one bit of its last
         * byte (part of the CRC) is flipped. ReceivePacketAsync must throw
         * InvalidDataException instead of returning the payload.
         *
         * The length and sequence number are left valid, so the CRC is the only
         * reason to reject the packet.
         */
        var packet = FullPacket(0, Payload(16));
        packet[^1] ^= 1;
        await AssertFullRejects(packet);
    }

    [Fact]
    public async Task Full_rejects_wrong_sequence_number()
    {
        /*
         * Checks that Full framing rejects an incoming packet that is out of sequence.
         *
         * A fresh frame expects sequence number 0, but is given a packet numbered 1.
         * ReceivePacketAsync must throw InvalidDataException instead of returning
         * the payload.
         *
         * The length and CRC are valid, so the sequence number is the only reason
         * to reject the packet.
         */
        await AssertFullRejects(FullPacket(1, Payload(16)));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(12)]
    public async Task Full_rejects_bad_length(int length)
    {
        /*
         * Checks that Full framing rejects a length too small to be a valid packet.
         *
         * -1 is negative, and 12 is only the overhead (length, sequence number and
         * CRC) with no payload. ReceivePacketAsync must throw InvalidDataException.
         *
         * Only the length and sequence number are supplied, so this also expects the
         * frame to reject the length before trying to read a payload or CRC.
         */
        await AssertFullRejects([ ..Le(length), ..Le(0) ]);
    }

    private static async Task AssertFullRejects(byte[] wire)
    {
        var transport = new MemoryTransport();
        transport.Enqueue(wire);
        await using var frame = new FullFrame(transport);

        await Assert.ThrowsAsync<InvalidDataException>(() => frame.ReceivePacketAsync());
    }

    private sealed class CombinedSizesAttribute : Xunit.Sdk.DataAttribute
    {
        private static readonly int[] Data = [ 16, 504, 508, 65536 ];
        
        public override IEnumerable<object[]> GetData(System.Reflection.MethodInfo testMethod)
        {
            return Enum.GetValues<Kind>().SelectMany(_ => Data, (kind, length) => new object[] { kind, length });
        }
    }
}