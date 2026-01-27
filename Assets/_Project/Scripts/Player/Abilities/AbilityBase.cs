using System;
using Unity.Netcode;
using UnityEngine;

namespace Abilities
{
    public struct NoAbilityArgs : IAbilityArgs
    {
        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
        }
    }

    public abstract class AbilityBase<T> : NetworkBehaviour where T : struct, IAbilityArgs
    {
        [Header("Ability Settings")]
        [SerializeField] private float cooldown = 1f;
        [SerializeField] private float duration = 0f;   // 0 = instant

        protected bool isActive;
        protected float cooldownTimer;
        protected float durationTimer;

        protected PlayerController owner;
        protected PlayerNetwork network;

        public bool IsActive => isActive;
        public bool IsOnCooldown => cooldownTimer > 0f;

        public virtual void Init(PlayerController player, PlayerNetwork network)
        {
            owner = player;
            this.network = network;
        }

        public void Tick()
        {
            TickCooldown();
            TickDuration();
        }

        private void TickCooldown()
        {
            if (cooldownTimer > 0f && !isActive)
            {
                cooldownTimer -= Time.deltaTime;
                if (cooldownTimer < 0f) cooldownTimer = 0f;
            }
        }

        private void TickDuration()
        {
            if (!isActive) return;
            if (duration <= 0f) return;

            durationTimer -= Time.deltaTime;
            if (durationTimer <= 0f) ServerDeactivate();
        }

        public bool ServerTryActivate(T args)
        {
            if (!network.IsServer) return false;
            if (isActive || IsOnCooldown) return false;

            return ServerActivate(args);
        }

        public bool ServerTryDeactivate()
        {
            if (!network.IsServer) return false;
            if (!isActive) return false;

            return ServerDeactivate();
        }

        public virtual void ClientActivate()
        {
            isActive = true;
            durationTimer = duration;
            cooldownTimer = cooldown;
            Debug.Log($"Ability {GetType().Name} activated on client.");
        }

        public virtual void ClientDeactivate()
        {
            isActive = false;
        }

        protected abstract bool ServerActivate(T args);
        protected abstract bool ServerDeactivate();
    }
}