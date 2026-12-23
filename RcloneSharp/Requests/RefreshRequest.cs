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
        JsonObject? ret = new()
        {
            { "recursive", Recursive }
        };

        if (!string.IsNullOrWhiteSpace(FS))
            ret.Add("fs", FS);

        if(Directories.Count > 0)
        {
            ret.Add("dir", Directories[0]);
            for (int i = 1; i < Directories.Count; i++)
                ret.Add($"dir{i + 1}", Directories[i]);
        }

        AddBaseRequestData(ret);

        return ret;
    }
}
