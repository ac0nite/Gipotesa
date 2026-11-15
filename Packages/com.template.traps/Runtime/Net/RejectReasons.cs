using System.Collections.Generic;

namespace Template.Traps.Net
{
    public static class RejectReasons
    {
        private static Dictionary<RejectReason, string> _templates;

        private static Dictionary<RejectReason, string> Templates =>
            _templates ??= new Dictionary<RejectReason, string>
            {
                [RejectReason.NoSender] = "no sender",
                [RejectReason.PhaseOff] = "phase off",
                [RejectReason.RateLimit] = "rate limit",
                [RejectReason.NotConfigured] = "not configured",
                [RejectReason.Distance] = "distance",
                [RejectReason.SelfLoop] = "self loop",
                [RejectReason.UnlinkNested] = "unlink {0}",
            };

        public static string Get(RejectReason reason)
        {
            if (reason == RejectReason.None)
            {
                return string.Empty;
            }

            return Templates.TryGetValue(reason, out var template)
                ? template
                : reason.ToString();
        }

        public static string Format(RejectReason reason, params RejectReason[] nested)
        {
            if (nested == null || nested.Length == 0)
            {
                return Get(reason);
            }

            var args = new object[nested.Length];
            for (var i = 0; i < nested.Length; i++)
            {
                args[i] = Get(nested[i]);
            }

            return string.Format(Get(reason), args);
        }
    }
}
