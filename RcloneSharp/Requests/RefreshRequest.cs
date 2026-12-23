using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace RcloneSharp.Requests;

public class RefreshRequest : BaseRequest, ICustomRequestSerialization
{
    [JsonPropertyName("fs")]
    public string? FS { get; set; }

    [JsonPropertyName("dirs")]
    public List<string> Directories { get; set; } = [];

    public bool Recursive { get; set; }

    public JsonObject GetJsonObject()
    {
        JsonObject? ret = new();

        if (Recursive)
            ret.Add("recursive", Recursive);

        if (!string.IsNullOrWhiteSpace(FS))
            ret.Add("fs", FS);

        int idx = 0;
        foreach(var dir in Directories)
        {
            if (string.IsNullOrWhiteSpace(dir))
                continue;

            idx++;
            string key = idx == 1 ? "dir" : $"dir{idx}";
            ret.Add(key, dir);
        }

        AddBaseRequestData(ret);

        return ret;
    }
}
