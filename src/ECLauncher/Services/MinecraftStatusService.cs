using System.Buffers.Binary;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace ECLauncher.Services;

public sealed record MinecraftServerStatus(bool IsOnline, int? OnlinePlayers, int? MaxPlayers, string? Motd);

public sealed class MinecraftStatusService
{
    public async Task<MinecraftServerStatus> QueryAsync(
        string host,
        ushort port,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var client = new TcpClient();
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(3));
            await client.ConnectAsync(host, port, timeout.Token);

            await using NetworkStream stream = client.GetStream();
            using var payload = new MemoryStream();
            WriteVarInt(payload, 0x00); // Handshake packet
            WriteVarInt(payload, -1);   // Status protocol version
            WriteString(payload, host);
            payload.WriteByte((byte)(port >> 8));
            payload.WriteByte((byte)(port & 0xFF));
            WriteVarInt(payload, 1); // Status state
            await WritePacketAsync(stream, payload.ToArray(), timeout.Token);

            using var request = new MemoryStream();
            WriteVarInt(request, 0x00);
            await WritePacketAsync(stream, request.ToArray(), timeout.Token);

            int packetLength = await ReadVarIntAsync(stream, timeout.Token);
            if (packetLength is <= 0 or > 1_000_000)
                return new(false, null, null, null);

            int packetId = await ReadVarIntAsync(stream, timeout.Token);
            if (packetId != 0)
                return new(false, null, null, null);

            int jsonLength = await ReadVarIntAsync(stream, timeout.Token);
            if (jsonLength is <= 0 or > 1_000_000)
                return new(false, null, null, null);

            byte[] jsonBytes = new byte[jsonLength];
            await stream.ReadExactlyAsync(jsonBytes, timeout.Token);
            using JsonDocument document = JsonDocument.Parse(jsonBytes);
            JsonElement root = document.RootElement;

            int? online = null;
            int? max = null;
            if (root.TryGetProperty("players", out JsonElement players))
            {
                if (players.TryGetProperty("online", out JsonElement onlineElement) && onlineElement.TryGetInt32(out int onlineValue))
                    online = onlineValue;
                if (players.TryGetProperty("max", out JsonElement maxElement) && maxElement.TryGetInt32(out int maxValue))
                    max = maxValue;
            }

            string? motd = null;
            if (root.TryGetProperty("description", out JsonElement description))
                motd = ReadTextComponent(description);

            return new(true, online, max, motd);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new(false, null, null, null);
        }
        catch (Exception ex) when (ex is SocketException or IOException or JsonException or InvalidDataException)
        {
            return new(false, null, null, null);
        }
    }

    private static string ReadTextComponent(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.String)
            return element.GetString() ?? string.Empty;

        var result = new StringBuilder();
        if (element.ValueKind == JsonValueKind.Object)
        {
            if (element.TryGetProperty("text", out var text) && text.ValueKind == JsonValueKind.String)
                result.Append(text.GetString());
            if (element.TryGetProperty("extra", out var extra) && extra.ValueKind == JsonValueKind.Array)
                foreach (var child in extra)
                    result.Append(ReadTextComponent(child));
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var child in element)
                result.Append(ReadTextComponent(child));
        }

        return result.ToString();
    }

    private static async Task WritePacketAsync(Stream stream, byte[] payload, CancellationToken token)
    {
        using var packet = new MemoryStream();
        WriteVarInt(packet, payload.Length);
        packet.Write(payload);
        await stream.WriteAsync(packet.ToArray(), token);
    }

    private static async Task<int> ReadVarIntAsync(Stream stream, CancellationToken token)
    {
        int result = 0;
        int position = 0;
        while (position < 35)
        {
            byte current = new byte[1][];
            await stream.ReadExactlyAsync(current, token);
            result |= (current[0] & 0x7F) << position;
            if ((current[0] & 0x80) == 0)
                return result;
            position += 7;
        }
        throw new InvalidDataException("Minecraft VarInt is too long.");
    }

    private static void WriteVarInt(Stream stream, int value)
    {
        uint remaining = unchecked((uint)value);
        while ((remaining & 0xFFFFFF80) != 0)
        {
            stream.WriteByte((byte)((remaining & 0x7F) | 0x80));
            remaining >>= 7;
        }
        stream.WriteByte((byte)remaining);
    }

    private static void WriteString(Stream stream, string value)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(value);
        WriteVarInt(stream, bytes.Length);
        stream.Write(bytes);
    }
}
