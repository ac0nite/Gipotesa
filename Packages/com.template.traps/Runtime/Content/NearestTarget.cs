using System.Collections.Generic;
using Template.Traps.Core;
using Template.Traps.Net;
using UnityEngine;

namespace Template.Traps.Content
{
    public sealed class NearestTarget : MonoBehaviour, ITargetSelector
    {
        private readonly List<Collider> _occupants = new List<Collider>();
        private SensorVolume _zone;

        private void Awake()
        {
            _zone = GetComponent<SensorVolume>();
            if (_zone == null)
            {
                Debug.LogError($"{nameof(NearestTarget)} on {name}: {nameof(SensorVolume)} is missing", this);
            }
        }

        public void CollectDamageables(ICollection<IDamageable> results)
        {
            IDamageable nearest = null;
            var best = float.MaxValue;
            foreach (var occupant in Occupants())
            {
                var candidate = occupant.GetComponentInParent<IDamageable>();
                if (Nearer(candidate, ref best))
                {
                    nearest = candidate;
                }
            }

            if (nearest != null)
            {
                results.Add(nearest);
            }
        }

        public void CollectEffectReceivers(ICollection<IEffectReceiver> results)
        {
            IEffectReceiver nearest = null;
            var best = float.MaxValue;
            foreach (var occupant in Occupants())
            {
                var candidate = occupant.GetComponentInParent<IEffectReceiver>();
                if (Nearer(candidate, ref best))
                {
                    nearest = candidate;
                }
            }

            if (nearest != null)
            {
                results.Add(nearest);
            }
        }

        private bool Nearer(object candidate, ref float best)
        {
            var component = candidate as Component;
            if (component == null)
            {
                return false;
            }

            var distance = (component.transform.position - transform.position).sqrMagnitude;
            if (distance >= best)
            {
                return false;
            }

            best = distance;
            return true;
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
