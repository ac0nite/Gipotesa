using System;
using System.Collections.Generic;
using Template.Traps.Core;
using UnityEngine;

namespace Template.Traps.Net
{
    public sealed class SensorVolume : MonoBehaviour, ITriggerCondition
    {
        [Tooltip("Фильтр допуска в зону: слои, минимальная скорость и вес объектов.")]
        [SerializeField]
        [RequiredReference]
        private SensorProfile _profile;

        private readonly List<Occupant> _occupants = new();
        private bool _seeded;
        private Collider _volume;

        public bool Occupied { get; private set; }

        public int OccupantCount => _occupants.Count;

        private float MinSpeed => _profile != null ? _profile.MinSpeed : 0f;

        private float MinMass => _profile != null ? _profile.MinMass : 0f;

        private bool SumWeight => _profile != null && _profile.WeightMode == WeightMode.SumOccupants;

        private LayerMask Layers => _profile != null ? _profile.Layers : -1;

        private void Awake()
        {
            RequiredReferences.Check(this);
            _volume = GetComponent<Collider>();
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

            if (_occupants.Count == 0 && !Occupied)
            {
                return;
            }

            Refresh();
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

        public event Action Activated;

        public void Tick(float deltaTime)
        {
        }

        public void Stimulate()
        {
            Activated?.Invoke();
        }

        public event Action Entered;

        public event Action Emptied;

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

        private void Refresh()
        {
            _occupants.RemoveAll(o => o.Collider == null);

            var anyQualified = false;
            var weightSum = 0f;
            var weightMax = 0f;
            foreach (var occupant in _occupants)
            {
                var position = occupant.Collider.transform.position;
                occupant.Speed = (position - occupant.LastPosition).magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
                occupant.LastPosition = position;
                if (!Qualified(occupant))
                {
                    continue;
                }

                anyQualified = true;
                weightSum += occupant.Weight;
                if (occupant.Weight > weightMax)
                {
                    weightMax = occupant.Weight;
                }
            }

            var occupied = anyQualified &&
                           (SumWeight ? weightSum >= MinMass : weightMax >= MinMass);

            if (occupied == Occupied)
            {
                return;
            }

            Occupied = occupied;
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
            if (sphere != null)
            {
                var scale = transform.lossyScale;
                var maxScale = Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
                foreach (var hit in Physics.OverlapSphere(transform.TransformPoint(sphere.center),
                             sphere.radius * maxScale))
                {
                    Admit(hit);
                }

                return;
            }

            Debug.LogWarning(
                $"{nameof(SensorVolume)} on {name}: occupant seeding needs a BoxCollider or SphereCollider on the same object",
                this);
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

            var weightSource = other.GetComponentInParent<WeightSource>();
            var weight = weightSource != null ? weightSource.Weight
                : other.attachedRigidbody != null ? other.attachedRigidbody.mass : 0f;

            _occupants.Add(new Occupant
            {
                Collider = other,
                LastPosition = other.transform.position,
                Weight = weight
            });
        }

        private bool Admits(Collider other)
        {
            if (other.isTrigger || (Layers.value & (1 << other.gameObject.layer)) == 0)
            {
                return false;
            }

            return other.attachedRigidbody != null ||
                   other.GetComponentInParent<CharacterController>() != null;
        }

        private bool Qualified(Occupant occupant)
        {
            return MinSpeed <= 0f || occupant.Speed >= MinSpeed;
        }

        private sealed class Occupant
        {
            public Collider Collider;
            public Vector3 LastPosition;
            public float Speed;
            public float Weight;
        }
    }
}
