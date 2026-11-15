using UnityEngine;

namespace Template.Traps.Net
{
    [CreateAssetMenu(fileName = "SensorProfile", menuName = "Template/Traps/Sensor Profile")]
    public sealed class SensorProfile : ScriptableObject
    {
        [SerializeField] private LayerMask _layers = -1;

        [Tooltip("Minimum occupant weight (or the summed weight in SumOccupants mode). "
                 + "Weight is captured on zone entry and is not re-read while the occupant stays inside.")]
        [SerializeField]
        private float _minMass;

        [SerializeField] private float _minSpeed;

        [Tooltip("AnySingle: one occupant at or above MinMass fires the zone. "
                 + "SumOccupants: the sum of occupant weights is compared with MinMass.")]
        [SerializeField]
        private WeightMode _weightMode;

        public LayerMask Layers => _layers;

        public float MinSpeed => _minSpeed;

        public float MinMass => _minMass;

        public WeightMode WeightMode => _weightMode;
    }
}
