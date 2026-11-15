namespace Template.Traps.Net
{
    public enum RejectReason
    {
        None = 0,
        NoSender,
        PhaseOff,
        RateLimit,
        NotConfigured,
        Distance,
        SelfLoop,
        UnlinkNested,
    }
}
