using System;
using Unity.Netcode;
using UnityEngine;

namespace Abilities
{
    public abstract class AbilityBase : NetworkBehaviour
    {
        [Header("Ability Settings")]
        [SerializeField] private float cooldown = 1f;
        [SerializeField] private float duration = 0f;   // 0 = instant

        protected bool isActive;
        protected float cooldownTimer;
        protected float durationTimer;

        protected PlayerController owner;

        public bool IsActive => isActive;
        public bool IsOnCooldown => cooldownTimer > 0f;

        public virtual void Init(PlayerController player)
        {
            owner = player;
        }

        protected virtual void Update()
        {
            if (!IsServer) return;

            TickCooldown();
            TickDuration();
        }

        protected void TickCooldown()
        {
            if (cooldownTimer > 0f && !isActive)
            {
                cooldownTimer -= Time.deltaTime;
                if (cooldownTimer < 0f) cooldownTimer = 0f;
            }
        }

        protected void TickDuration()
        {
            if (!isActive) return;
            if (duration <= 0f) return;

            durationTimer -= Time.deltaTime;
            if (durationTimer <= 0f) DeactivateInternal();
        }

        protected void ActivateInternal()
        {
            isActive = true;
            cooldownTimer = cooldown;
            durationTimer = duration;
            OnActivate();
        }

        protected void DeactivateInternal()
        {
            isActive = false;
            OnDeactivate();
        }

        // Public API

        public bool ServerTryActivate()
        {
            if (!IsServer) return false;
            if (IsOnCooldown || isActive) return false;

            ActivateInternal();
            return true;
        }

        public virtual void Cancel()
        {
            if (!IsServer) return;
            if (!isActive) return;

            DeactivateInternal();
        }

        // ==== Abstract Methods ====
        protected abstract void OnActivate();
        protected abstract void OnDeactivate();
    }
}