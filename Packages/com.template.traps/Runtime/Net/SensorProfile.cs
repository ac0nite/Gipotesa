using UnityEngine;

namespace Template.Traps.Net
{
    [CreateAssetMenu(fileName = "SensorProfile", menuName = "Template/Traps/Sensor Profile")]
    public sealed class SensorProfile : ScriptableObject
    {
        [Tooltip("Слои, с которых объекты засчитываются в зону. "
                 + "Триггерные коллайдеры и объекты без Rigidbody или CharacterController игнорируются.")]
        [SerializeField]
        private LayerMask _layers = -1;

        [Tooltip("Минимальная скорость объекта, м/с: медленнее неё объект не засчитывается. "
                 + "Скорость считается по дельте позиции за кадр, телепорт в зону её не даёт. "
                 + "0: без фильтра по скорости.")]
        [SerializeField]
        private float _minSpeed;

        [Tooltip("Минимальный вес объекта, кг (в режиме SumOccupants: сумма весов всех объектов в зоне). "
                 + "Вес фиксируется при входе в зону и не перечитывается, пока объект внутри.")]
        [SerializeField]
        private float _minMass;

        [Tooltip("AnySingle: зона занята, если хотя бы один объект весит MinMass и больше. "
                 + "SumOccupants: с MinMass сравнивается сумма весов объектов в зоне.")]
        [SerializeField]
        private WeightMode _weightMode;

        public LayerMask Layers => _layers;

        public float MinSpeed => _minSpeed;

        public float MinMass => _minMass;

        public WeightMode WeightMode => _weightMode;
    }
}
