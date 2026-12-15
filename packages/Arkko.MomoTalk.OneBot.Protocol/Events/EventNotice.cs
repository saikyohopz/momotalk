namespace Arkko.MomoTalk.OneBot.Protocol.Events;

public class EventNotice : EventBase {
    public required string NoticeType { get; set; }
}