using UnityEngine;

namespace Template.Traps.Net
{
    [CreateAssetMenu(fileName = "SensorProfile", menuName = "Template/Traps/Sensor Profile")]
    public sealed class SensorProfile : ScriptableObject
    {
        [SerializeField] private LayerMask _layers = -1;
        [SerializeField] private float _minSpeed;
        [SerializeField] private float _minMass;
        [SerializeField] private WeightMode _weightMode;

        public LayerMask Layers => _layers;

        public float MinSpeed => _minSpeed;

        public float MinMass => _minMass;

        public WeightMode WeightMode => _weightMode;
    }
}
