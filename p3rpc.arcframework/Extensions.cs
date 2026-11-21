using System.Text;
using YamlDotNet.RepresentationModel;
using YamlDotNet.Serialization;

namespace p3rpc.arcframework;

public static class Extensions
{
    extension(BinaryReader self)
    {
        public string ReadFbdString(byte[]? pBuf, int maxLen = 40)
        {
            var buf = pBuf ?? new byte[maxLen];
            self.BaseStream.ReadExactly(buf, 0, maxLen);
            var len = buf[..maxLen].IndexOf<byte>(0x20) switch { -1 => 32, var v => v }; // spacebar terminated
            unsafe
            {
                fixed (byte* bytes = buf)
                {
                    return Encoding.UTF8.GetString(bytes, len);
                }
            }
        }

        public bool[] ReadBoolArray(byte[]? pBuf, int maxLen = 365)
        {
            var buf = pBuf ?? new byte[maxLen];
            self.BaseStream.ReadExactly(buf, 0, maxLen);
            return buf.Select(x => x != 0).ToArray();
        }

        public short[] ReadInt16Array(byte[]? pBuf, int maxLen = 12)
        {
            var buf = pBuf ?? new byte[maxLen];
            self.BaseStream.ReadExactly(buf, 0, maxLen * sizeof(short));
            var res = new short[(buf.Length + 1) >> 1];
            Buffer.BlockCopy(buf, 0, res, 0, buf.Length);
            return res;
        }
    }

    extension(BinaryWriter self)
    {
        public void WriteFbdString(string value, int maxLen = 40)
        {
            var bytes = Encoding.UTF8.GetBytes(value);
            self.Write(bytes);
            self.Write(Enumerable.Repeat((byte)0x20, maxLen - bytes.Length).ToArray());
        }

        public void WriteBoolArray(bool[] arr, int maxLen = 365)
            => self.Write(arr.Select(x => x ? (byte)1 : (byte)0).ToArray());

        public void WriteInt16Array(short[] arr, int maxLen = 12)
        {
            var buf = new byte[arr.Length << 1];
            Buffer.BlockCopy(arr, 0, buf, 0, arr.Length << 1);
            self.Write(buf);
        }
    }

    public static readonly int[] DaysPerMonth =
    [
        30,
        31,
        30,
        31,
        31,
        30,
        31,
        30,
        31,
        31,
        28,
        31
    ];

    extension(bool[] self)
    {
        public string AsCalendar()
        {
            var sb = new StringBuilder();
            sb.Append("\nS M T W T F S\n");
            sb.Append("      "); // Starting from April 1 2009 (Wednesday)
            foreach (var (cnt, day) in self.Select((v, i) => (i, v)))
            {
                if ((cnt + 3) % 7 == 0)
                {
                    var month = 0;
                    var daysLeft = cnt;
                    while (daysLeft > DaysPerMonth[month])
                    {
                        daysLeft -= DaysPerMonth[month];
                        month++;
                    }
                    sb.Append($" {(month + 3) % 12 + 1}/{daysLeft}\n");
                }
                sb.Append((day ? "*" : " ") + " ");
            }
            return sb.ToString();   
        }
    }

    extension(YamlNode self)
    {
        public T? Cast<T>() where T : IYamlConvertible
        {
            var targetType = self.NodeType switch
            {
                YamlNodeType.Alias => typeof(YamlNode),
                YamlNodeType.Mapping => typeof(YamlMappingNode),
                YamlNodeType.Scalar => typeof(YamlScalarNode),
                YamlNodeType.Sequence => typeof(YamlSequenceNode),
                _ => throw new Exception($"Node type {self.NodeType} is not supported")
            };
            return typeof(T) == targetType ? (T?)(IYamlConvertible)self : default;   
        }
        
        public KeyValuePair<YamlNode, YamlNode>? GetMapping()
            => self.Cast<YamlMappingNode>()?.Children[0];
    }
}