using System.Collections.Generic;
using Mirror;
using Template.Traps.Core;
using UnityEngine;

namespace Template.Traps.Net
{
    [RequireComponent(typeof(NetworkIdentity))]
    public sealed class TrapTarget : NetworkBehaviour, IDamageable, IEffectReceiver
    {
        [Tooltip("Стартовое здоровье, задаётся при старте на сервере. Урон обрезает его до 0.")] 
        [SerializeField]
        private float _maxHealth = 100f;

        [Tooltip("На сценовых объектах заполняется вручную. У спавненных приходит через "
                 + "ServerInit до спавна, в префабе не заполняется.")]
        [SerializeField]
        [RequiredReference(RuntimeAssigned = true)]
        private TrapsRoot _root;

        private readonly SyncList<string> _activeEffects = new();

        private EffectReceiver _receiver;

        [field: SyncVar] public float Health { get; private set; }

        public IReadOnlyList<string> ActiveEffects => _activeEffects;

        private void Update()
        {
            if (!isServer)
            {
                return;
            }

            _receiver.Tick(Time.deltaTime);
            SyncEffects();
        }

        public void ApplyDamage(float amount)
        {
            if (!isServer)
            {
                return;
            }

            Health = Mathf.Max(0f, Health - amount);
        }

        public void ApplyEffect(string effectId, float duration, float tickInterval)
        {
            if (!isServer || _receiver == null)
            {
                return;
            }

            _receiver.ApplyEffect(effectId, duration, tickInterval);
        }

        public void ServerInit(TrapsRoot root)
        {
            _root = root;
        }

        public override void OnStartServer()
        {
            if (!RequiredReferences.Check(this))
            {
                return;
            }

            _receiver = new EffectReceiver(_root.Events);
            Health = _maxHealth;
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
