using Template.Traps.Core;
using UnityEngine;

namespace Template.Traps.Net
{
    public sealed class TrapsRoot : MonoBehaviour
    {
        public ITrapEventBus Events { get; private set; }

        private void Awake()
        {
            Events = new TrapEventBus();
        }
    }
}
