using UnityEngine;

namespace Template.Traps.Net
{
    public sealed class WeightSource : MonoBehaviour
    {
        [Tooltip("Вес в килограммах. Читается один раз при входе объекта в SensorVolume: "
                 + "WeightSource, добавленный после входа, не подхватывается.")]
        [SerializeField]
        private float _weight = 1f;

        [Tooltip("Брать массу Rigidbody вместо поля Weight. Rigidbody ищется на объекте "
                 + "и в родителях при Awake; если не найден, используется Weight.")]
        [SerializeField]
        private bool _useRigidbodyMass;

        private Rigidbody _body;

        public float Weight => _useRigidbodyMass && _body != null ? _body.mass : _weight;

        private void Awake()
        {
            _body = GetComponentInParent<Rigidbody>();
        }
    }
}
