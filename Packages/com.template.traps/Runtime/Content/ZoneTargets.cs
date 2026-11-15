using System.Collections.Generic;
using Template.Traps.Core;
using Template.Traps.Net;
using UnityEngine;

namespace Template.Traps.Content
{
    public sealed class ZoneTargets : MonoBehaviour, ITargetSelector
    {
        private readonly List<Collider> _occupants = new();
        private SensorVolume _zone;

        public void CollectDamageables(ICollection<IDamageable> results)
        {
            foreach (var occupant in Occupants())
            {
                var damageable = occupant.GetComponentInParent<IDamageable>();
                if (TargetRef.Alive(damageable, out _) && !results.Contains(damageable))
                {
                    results.Add(damageable);
                }
            }
        }

        public void CollectEffectReceivers(ICollection<IEffectReceiver> results)
        {
            foreach (var occupant in Occupants())
            {
                var receiver = occupant.GetComponentInParent<IEffectReceiver>();
                if (TargetRef.Alive(receiver, out _) && !results.Contains(receiver))
                {
                    results.Add(receiver);
                }
            }
        }

        private void Awake()
        {
            _zone = GetComponent<SensorVolume>();
            if (_zone == null)
            {
                Debug.LogError($"{nameof(ZoneTargets)} on {name}: {nameof(SensorVolume)} is missing", this);
            }
        }

        private List<Collider> Occupants()
        {
            _occupants.Clear();
            if (_zone != null)
            {
                _zone.CollectOccupants(_occupants);
            }

            return _occupants;
        }
    }
}
