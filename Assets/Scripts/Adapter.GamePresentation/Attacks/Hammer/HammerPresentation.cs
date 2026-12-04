using Domain.Models;
using UnityEngine;

public class HammerPresentation : AttackPresentationBase
{
    private readonly ArenaSpace _arenaSpace;
    private readonly Transform _parent;
    private readonly ArenaShaker _arenaShaker;

    private readonly HammerVisualConfig _visualConfig;
    private readonly HammerAudioConfig _audioConfig;

    private Material _material;
    private Animator _animator;
    private ParticleSystem _impactParticles;
    private HorizontalDirection _direction;

    private Vector3 _telegraphStartPosition;
    private Vector3 _telegraphEndPosition;

    private float _leadInDuration;

    private bool telegraphAnimationTriggered = false;
    private bool commitAnimationTriggered = false;
    private bool impactAnimationTriggered = false;

    private bool arenaShook = false;

    public HammerPresentation(
        HammerAttack attack,
        AttackPresentationContext context,
        HammerVisualConfig visualConfig,
        HammerAudioConfig audioConfig) : base(attack, context.TileVisualizer, context.AudioPlayer, audioConfig.CommitAudio)
    {
        _arenaSpace = context.ArenaSpace;
        _parent = context.Parent;
        _arenaShaker = context.ArenaShaker;

        _visualConfig = visualConfig;
        _audioConfig = audioConfig;

        _leadInDuration = attack.Stages.TimeUntilFirst(AttackStage.Commit);
        _direction = attack.Direction;

        CalculateTelegraphPositions(attack);
    }

    protected override void OnStageEntered(AttackStage newStage)
    {
        switch (newStage)
        {
            case AttackStage.Telegraph:
                SpawnHammer();
                break;
            case AttackStage.Impact:
                HandleImpactParticles();
                break;
        }
    }

    public override void UpdatePresentation(Attack attack)
    {
        if (_instance == null)
            return;

        if (attack.CurrentStage == AttackStage.Telegraph || attack.CurrentStage == AttackStage.Warning)
        {
            UpdateTelegraphStage(attack.ElapsedTime);
        }
        else if (attack.CurrentStage == AttackStage.Commit)
        {
            UpdateCommitStage(attack);
        }
        else if (attack.CurrentStage == AttackStage.Impact)
        {
            UpdateImpactStage(attack);
        }
    }

    protected override void DestroyVisuals()
    {
        if (_instance != null)
            Object.Destroy(_instance);
        if (_material != null)
            Object.Destroy(_material);
    }

    private void CalculateTelegraphPositions(HammerAttack attack)
    {
        Vector3 attackMiddlePosition = _arenaSpace.GridToWorld(attack.Middle);
        float directionMultiplier = attack.Direction == HorizontalDirection.RightToLeft ? 1f : -1f;

        _telegraphStartPosition = attackMiddlePosition + new Vector3(
            directionMultiplier * _visualConfig.TelegraphStartOffsetX,
            _visualConfig.TelegraphOffsetY,
            0f);

        _telegraphEndPosition = attackMiddlePosition + new Vector3(
            directionMultiplier * _visualConfig.TelegraphEndOffsetX,
            _visualConfig.TelegraphOffsetY,
            0f);
    }

    private void SpawnHammer()
    {
        if (_visualConfig.HammerPrefab == null)
            return;

        InstantiateHammer();
        CacheHammerComponents();
        InitializeHammerAppearance();
        InitializeWarningFlashIndicator();
        NotifyAttackSpawned();
    }

    private void InstantiateHammer()
    {
        Quaternion rotation = GetHammerRotation();
        _instance = Object.Instantiate(_visualConfig.HammerPrefab, _telegraphStartPosition, rotation, _parent);
        _instance.name = "HammerInstance";
        _instance.transform.localScale = _visualConfig.InitialScale;
    }

    private Quaternion GetHammerRotation()
    {
        float yRotation = _direction == HorizontalDirection.LeftToRight ? 0f : 180f;
        return Quaternion.Euler(0f, yRotation, 0f);
    }

    private void CacheHammerComponents()
    {
        Renderer renderer = _instance.GetComponentInChildren<Renderer>();
        if (renderer != null) _material = renderer.material;
        _animator = _instance.GetComponentInChildren<Animator>();
        _impactParticles = _instance.GetComponentInChildren<ParticleSystem>();
    }

    private void InitializeHammerAppearance()
    {
        if (_material != null)
        {
            Color color = _material.color;
            color.a = 0f;
            _material.color = color;
        }
    }

    private void UpdateTelegraphStage(float elapsed)
    {
        FadeInHammer(elapsed);
        MoveHammerToStrikePosition(elapsed);
        GrowHammer(elapsed);

        if (_animator != null && !telegraphAnimationTriggered)
        {
            ChangeAnimatorSpeed(_visualConfig.TelegraphClip, _leadInDuration);
            _animator.SetTrigger(_visualConfig.AttackTrigger);
            telegraphAnimationTriggered = true;
        }
    }

    private void FadeInHammer(float elapsed)
    {
        if (_material == null)
            return;

        float fadeInDuration = _leadInDuration * 0.1f;
        float fadeInProgress = Mathf.Clamp01(elapsed / fadeInDuration);
        Color color = _material.color;
        color.a = Mathf.Lerp(0f, 1f, fadeInProgress);
        _material.color = color;
    }

    private void MoveHammerToStrikePosition(float elapsed)
    {
        float movementEndTime = 0.6f * _leadInDuration;
        if (elapsed < movementEndTime)
        {
            float t = elapsed / movementEndTime;
            _instance.transform.position = Vector3.Lerp(_telegraphStartPosition, _telegraphEndPosition, t);
        }
    }

    private void GrowHammer(float elapsed)
    {
        float growStartTime = 0.6f * _leadInDuration;
        float growEndTime = 0.8f * _leadInDuration;

        if (elapsed >= growStartTime && elapsed <= growEndTime)
        {
            float t = (elapsed - growStartTime) / (growEndTime - growStartTime);
            _instance.transform.localScale = Vector3.Lerp(_visualConfig.InitialScale, _visualConfig.FinalScale, t);
        }
        else if (elapsed > growEndTime)
        {
            _instance.transform.localScale = _visualConfig.FinalScale;
        }
    }

    private void UpdateCommitStage(Attack attack)
    {
        if (_animator == null)
            return;

        if (!commitAnimationTriggered)
        {
            ChangeAnimatorSpeed(_visualConfig.CommitClip, attack.CurrentStageDuration);
            commitAnimationTriggered = true;
        }
    }

    private void ChangeAnimatorSpeed(AnimationClip clip, float stageDuration)
    {
        _animator.speed = clip.length / stageDuration;
    }

    private void UpdateImpactStage(Attack attack)
    {
        if (!arenaShook)
        {
            ShakeArena();
            PlayImpactSound();
            arenaShook = true;
        }

        if (_animator != null && !impactAnimationTriggered)
        {
            ChangeAnimatorSpeed(_visualConfig.ImpactClip, attack.CurrentStageDuration);
            impactAnimationTriggered = true;
        }
    }

    private void ShakeArena()
    {
        _arenaShaker.Shake(_visualConfig.ArenaShakeDuration, _visualConfig.ArenaShakeMagnitude);
    }

    private void PlayImpactSound()
    {
        if (_audioPlayer != null) _audioPlayer.Play(_audioConfig.HammerSlam);
    }

    private void HandleImpactParticles()
    {
        if (_impactParticles == null)
            return;

        ScaleImpactParticles();
        RestartParticles();
    }

    private void ScaleImpactParticles()
    {
        float scale = _instance.transform.localScale.x;

        var main = _impactParticles.main;
        main.startSize = main.startSize.constant * scale;
        main.startSpeed = main.startSpeed.constant * scale;

        var shape = _impactParticles.shape;
        shape.radius = shape.radius *= scale;
    }

    private void RestartParticles()
    {
        _impactParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        _impactParticles.Play();
    }
}