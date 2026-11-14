using UnityEngine;

namespace Template.Traps.Net
{
    public sealed class WeightSource : MonoBehaviour
    {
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
