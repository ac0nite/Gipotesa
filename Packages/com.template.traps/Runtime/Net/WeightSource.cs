using UnityEngine;

namespace Template.Traps.Net
{
    public sealed class WeightSource : MonoBehaviour
    {
        [Tooltip("Weight in kilograms. Read once when the object enters a SensorVolume; "
            + "a WeightSource added after entry is not picked up.")]
        [SerializeField] private float _weight = 1f;
        [SerializeField] private bool _useRigidbodyMass;

        private Rigidbody _body;

        public float Weight => _useRigidbodyMass && _body != null ? _body.mass : _weight;

        private void Awake()
        {
            _body = GetComponentInParent<Rigidbody>();
        }
    }
}
