namespace Arkko.MomoTalk.OneBot.Protocol.Models;

public class ObFileInfo {
    public required string Id { get; set; }
    public required string Name { get; set; }
    public long Size { get; set; }
    public long Busid { get; set; }
}