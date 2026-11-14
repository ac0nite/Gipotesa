using System.Collections.Generic;
using Mirror;
using Template.Traps.Core;
using UnityEngine;

namespace Template.Traps.Net
{
    [RequireComponent(typeof(NetworkIdentity))]
    public sealed class TrapTarget : NetworkBehaviour, IDamageable, IEffectReceiver
    {
        [SerializeField] private TrapsRoot _root;
        [SerializeField] private float _maxHealth = 100f;

        [SyncVar] private float _health;
        private readonly SyncList<string> _activeEffects = new SyncList<string>();
        private EffectReceiver _receiver;

        public float Health => _health;

        public IReadOnlyList<string> ActiveEffects => _activeEffects;

        public void ServerInit(TrapsRoot root)
        {
            _root = root;
        }

        public override void OnStartServer()
        {
            if (_root == null)
            {
                Debug.LogError($"{nameof(TrapTarget)} on {name}: {nameof(TrapsRoot)} is not set", this);
                return;
            }

            _receiver = new EffectReceiver(_root.Events);
            _health = _maxHealth;
        }

        public void ApplyDamage(float amount)
        {
            if (!isServer)
            {
                return;
            }

            _health = Mathf.Max(0f, _health - amount);
        }

        public void ApplyEffect(string effectId, float duration, float tickInterval)
        {
            if (!isServer || _receiver == null)
            {
                return;
            }

            _receiver.ApplyEffect(effectId, duration, tickInterval);
        }

        private void Update()
        {
            if (!isServer || _receiver == null)
            {
                return;
            }

            _receiver.Tick(Time.deltaTime);
            SyncEffects();
        }

        private void SyncEffects()
        {
            var active = _receiver.ActiveEffects;
            var dirty = active.Count != _activeEffects.Count;
            for (var i = 0; !dirty && i < active.Count; i++)
            {
                dirty = active[i].EffectId != _activeEffects[i];
            }

            if (!dirty)
            {
                return;
            }

            _activeEffects.Clear();
            foreach (var effect in active)
            {
                _activeEffects.Add(effect.EffectId);
            }
        }
    }
}
