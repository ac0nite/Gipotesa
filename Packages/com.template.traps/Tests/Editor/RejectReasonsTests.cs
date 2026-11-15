using System;
using NUnit.Framework;
using Template.Traps.Net;

namespace Template.Traps.Tests
{
    public sealed class RejectReasonsTests
    {
        [Test]
        public void EveryReasonExceptNoneHasTemplate()
        {
            foreach (RejectReason reason in Enum.GetValues(typeof(RejectReason)))
            {
                if (reason == RejectReason.None)
                {
                    continue;
                }

                Assert.That(RejectReasons.Get(reason), Is.Not.Empty, reason.ToString());
            }
        }

        [Test]
        public void FormatResolvesNestedReason()
        {
            Assert.That(
                RejectReasons.Format(RejectReason.UnlinkNested, RejectReason.RateLimit),
                Is.EqualTo("unlink rate limit"));
            Assert.That(
                RejectReasons.Format(RejectReason.UnlinkNested, RejectReason.Distance),
                Is.EqualTo("unlink distance"));
        }

        [Test]
        public void FormatWithoutNestedReturnsTemplate()
        {
            Assert.That(RejectReasons.Format(RejectReason.RateLimit), Is.EqualTo("rate limit"));
            Assert.That(RejectReasons.Format(RejectReason.UnlinkNested), Is.EqualTo("unlink {0}"));
        }

        [Test]
        public void UnknownReasonFallsBackToEnumName()
        {
            var unknown = (RejectReason)999;

            Assert.That(RejectReasons.Get(unknown), Is.EqualTo(unknown.ToString()));
        }

        [Test]
        public void NoneResolvesToEmpty()
        {
            Assert.That(RejectReasons.Get(RejectReason.None), Is.EqualTo(string.Empty));
        }
    }
}
