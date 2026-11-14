using System;
using System.Collections.Generic;
using Template.Traps.Core;
using UnityEngine;

namespace Template.Traps.Net
{
    public sealed class SensorVolume : MonoBehaviour, ITriggerCondition
    {
        private sealed class Occupant
        {
            public Collider Collider;
            public Vector3 LastPosition;
            public float Speed;
        }

        [SerializeField] private SensorProfile _profile;

        private readonly List<Occupant> _occupants = new List<Occupant>();
        private Collider _volume;
        private bool _occupied;
        private bool _seeded;

        public event Action Activated;

        public event Action Entered;

        public event Action Emptied;

        public bool Occupied => _occupied;

        public void Tick(float deltaTime)
        {
        }

        public void Stimulate()
        {
            Activated?.Invoke();
        }

        public void CollectOccupants(ICollection<Collider> results)
        {
            foreach (var occupant in _occupants)
            {
                if (occupant.Collider != null && Qualified(occupant))
                {
                    results.Add(occupant.Collider);
                }
            }
        }

        private void Awake()
        {
            _volume = GetComponent<Collider>();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (MirrorFacade.ServerActive)
            {
                Admit(other);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (MirrorFacade.ServerActive)
            {
                _occupants.RemoveAll(o => o.Collider == other);
            }
        }

        private void Update()
        {
            if (!MirrorFacade.ServerActive)
            {
                return;
            }

            if (!_seeded)
            {
                _seeded = true;
                SeedOccupants();
            }

            if (_occupants.Count == 0 && !_occupied)
            {
                return;
            }

            Refresh();
        }

        private void Refresh()
        {
            _occupants.RemoveAll(o => o.Collider == null);

            var occupied = false;
            foreach (var occupant in _occupants)
            {
                var position = occupant.Collider.transform.position;
                occupant.Speed = (position - occupant.LastPosition).magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
                occupant.LastPosition = position;
                if (occupant.Speed >= MinSpeed)
                {
                    occupied = true;
                }
            }

            if (occupied == _occupied)
            {
                return;
            }

            _occupied = occupied;
            if (occupied)
            {
                Entered?.Invoke();
                Stimulate();
            }
            else
            {
                Emptied?.Invoke();
            }
        }

        private void SeedOccupants()
        {
            var box = _volume as BoxCollider;
            if (box != null)
            {
                var center = transform.TransformPoint(box.center);
                var half = Vector3.Scale(box.size * 0.5f, transform.lossyScale);
                foreach (var hit in Physics.OverlapBox(center, half, transform.rotation))
                {
                    Admit(hit);
                }
                return;
            }

            var sphere = _volume as SphereCollider;
            if (sphere == null)
            {
                return;
            }

            var scale = transform.lossyScale;
            var maxScale = Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
            foreach (var hit in Physics.OverlapSphere(transform.TransformPoint(sphere.center), sphere.radius * maxScale))
            {
                Admit(hit);
            }
        }

        private void Admit(Collider other)
        {
            if (!Admits(other))
            {
                return;
            }

            foreach (var occupant in _occupants)
            {
                if (occupant.Collider == other)
                {
                    return;
                }
            }

            _occupants.Add(new Occupant
            {
                Collider = other,
                LastPosition = other.transform.position,
            });
        }

        private bool Admits(Collider other)
        {
            if (other.isTrigger || (Layers.value & (1 << other.gameObject.layer)) == 0)
            {
                return false;
            }

            var body = other.attachedRigidbody;
            if (body == null && other.GetComponentInParent<CharacterController>() == null)
            {
                return false;
            }

            return MinMass <= 0f || (body != null && body.mass >= MinMass);
        }

        private bool Qualified(Occupant occupant)
        {
            return MinSpeed <= 0f || occupant.Speed >= MinSpeed;
        }

        private float MinSpeed => _profile != null ? _profile.MinSpeed : 0f;

        private float MinMass => _profile != null ? _profile.MinMass : 0f;

        private LayerMask Layers => _profile != null ? _profile.Layers : -1;
    }
}
