using Domain.Models;
using System.Collections.Generic;
using UnityEngine;

public abstract class SpearPresentationBase : AttackPresentationBase
{
    private readonly ArenaSpace _arenaSpace;
    private readonly Transform _parent;

    private readonly SpearVisualConfig _visualConfig;
    private readonly SpearAudioConfig _audioConfig;

    private readonly List<GameObject> _telegraphIndicators;
    private readonly SpearPattern _pattern;
    private readonly Vector3 _direction;
    private readonly Vector3 _spearStartPosition;
    private readonly Vector3 _spearChargeBackPosition;

    private float _leadInDuration;
    private TrailRenderer _trailRenderer;
    private Renderer _renderer;

    private const float ChargeBackDistance = 0.3f;

    protected SpearPresentationBase(
        Attack attack,
        ArenaSpace arenaSpace,
        Transform parent,
        TileVisualizer tileVisualizer,
        AudioPlayer audioPlayer,
        SpearVisualConfig visualConfig,
        SpearAudioConfig audioConfig) : base(attack, tileVisualizer, audioPlayer, audioConfig.CommitAudioEvent)
    {
        _arenaSpace = arenaSpace;
        _parent = parent;
        _visualConfig = visualConfig;
        _audioConfig = audioConfig;

        _telegraphIndicators = new List<GameObject>();
        _leadInDuration = attack.Stages.TimeUntilFirst(AttackStage.Commit);

        _pattern = (SpearPattern)attack.Pattern;
        _direction = new Vector3(_pattern.DirectionX, 0f, _pattern.DirectionY);
        _spearChargeBackPosition = SpearPositionAt(0f);
        _spearStartPosition = _spearChargeBackPosition + _direction * ChargeBackDistance;
    }

    protected abstract Quaternion CalculateSpearRotation(Vector3 direction);
    protected abstract string GetSpearInstanceName();

    // The model's pivot when the tip is where the domain says it is.
    private Vector3 SpearPositionAt(float progress)
    {
        float pivot = _pattern.TipAt(progress) - _visualConfig.TipOffset;
        Vector3 position = _arenaSpace.GridToWorld(_pattern.FirstTile) + _direction * pivot;
        position.y = _visualConfig.SpearChargeY;
        return position;
    }

    protected override void OnStageEntered(AttackStage newStage)
    {
        switch (newStage)
        {
            case AttackStage.Telegraph:
                SpawnSpear();
                break;

            case AttackStage.Impact:
                ClearTelegraphIndicators();
                _audioPlayer.Play(_audioConfig.SpearWhooshAudioEvent);
                break;

            case AttackStage.Recovery:
                MovementFadeOut(1f);
                break;
        }
    }

    public override void UpdatePresentation(Attack attack)
    {
        if (_instance == null) return;

        if (attack.CurrentStage == AttackStage.Telegraph || attack.CurrentStage == AttackStage.Warning)
        {
            HandleTelegraph(attack);
        }
        else if (attack.CurrentStage == AttackStage.Impact)
        {
            HandleImpact(attack);
        }
    }

    private void HandleTelegraph(Attack attack)
    {
        float elapsed = attack.ElapsedTime;

        float riseEndTime = _leadInDuration * 0.4f;
        if (elapsed <= riseEndTime)
        {
            float riseProgress = elapsed / riseEndTime;
            float currentY = Mathf.Lerp(_visualConfig.SpearGroundY, _visualConfig.SpearChargeY, riseProgress);

            Vector3 position = _instance.transform.position;
            position.y = currentY;
            _instance.transform.position = position;
        }
        else if (elapsed <= _leadInDuration * 0.6f)
        {
            float chargeStartTime = _leadInDuration * 0.4f;
            float chargeEndTime = _leadInDuration * 0.6f;
            float chargeProgress = (elapsed - chargeStartTime) / (chargeEndTime - chargeStartTime);

            Vector3 currentPosition = Vector3.Lerp(
                _spearStartPosition,
                _spearChargeBackPosition,
                chargeProgress);

            _instance.transform.position = currentPosition;
        }
        else
        {
            _instance.transform.position = _spearChargeBackPosition;
        }

        // Fade in spear during the first 10% of the lead-in (Telegraph and Warning)
        if (_renderer != null && _renderer.material != null)
        {
            float fadeInDuration = _leadInDuration * 0.1f;
            float fadeInProgress = Mathf.Clamp01(elapsed / fadeInDuration);
            Color color = _renderer.material.color;
            color.a = Mathf.Lerp(0f, 1f, fadeInProgress);
            _renderer.material.color = color;
        }
    }

    protected override void OnTileWarningShown()
    {
        base.OnTileWarningShown();
        if (_trailRenderer != null)
        {
            _trailRenderer.enabled = true;
        }
    }

    protected override void OnTileWarningHidden()
    {
        if (_trailRenderer != null)
        {
            _trailRenderer.enabled = false;
        }
    }

    private void HandleImpact(Attack attack)
    {
        float movementProgress = attack.GetStageProgress();

        _instance.transform.position = SpearPositionAt(movementProgress);

        MovementFadeOut(movementProgress);
    }

    private void MovementFadeOut(float movementProgress)
    {
        if (_renderer != null && _renderer.material != null)
        {
            // Fades over the last 10% of the flight, but never before the tail has left the arena.
            float fadeStart = Mathf.Max(0.9f, _pattern.ClearOfArenaProgress);
            float fadeEnd = 1.0f;
            float fadeProgress = movementProgress >= fadeEnd ? 1f : Mathf.InverseLerp(fadeStart, fadeEnd, movementProgress);

            Color color = _renderer.material.color;
            color.a = Mathf.Lerp(1f, 0f, fadeProgress);
            _renderer.material.color = color;

            // Fade out trail renderer by offsetting alpha keys
            if (_trailRenderer != null)
            {
                Gradient originalGradient = _trailRenderer.colorGradient;
                GradientColorKey[] colorKeys = originalGradient.colorKeys;
                GradientAlphaKey[] originalAlphaKeys = originalGradient.alphaKeys;

                // Offset all alpha key times by fadeProgress, clamp to [0,1]
                GradientAlphaKey[] newAlphaKeys = new GradientAlphaKey[originalAlphaKeys.Length];
                for (int i = 0; i < originalAlphaKeys.Length; i++)
                {
                    float newTime = Mathf.Clamp01(originalAlphaKeys[i].time + fadeProgress * (1f - originalAlphaKeys[i].time));
                    newAlphaKeys[i] = new GradientAlphaKey(originalAlphaKeys[i].alpha, newTime);
                }

                Gradient newGradient = new Gradient();
                newGradient.SetKeys(colorKeys, newAlphaKeys);
                _trailRenderer.colorGradient = newGradient;
            }
        }
    }

    protected override void DestroyVisuals()
    {
        ClearTelegraphIndicators();

        if (_instance != null)
        {
            Object.Destroy(_instance);
        }
    }

    private void SpawnSpear()
    {
        if (_visualConfig.SpearPrefab == null) return;

        Quaternion rotation = CalculateSpearRotation(_direction);

        Vector3 spawnPosition = _spearStartPosition;
        spawnPosition.y = _visualConfig.SpearGroundY;

        _instance = Object.Instantiate(
            _visualConfig.SpearPrefab,
            spawnPosition,
            rotation,
            _parent);

        _instance.name = GetSpearInstanceName();

        _renderer = _instance.GetComponent<Renderer>();
        if (_renderer != null && _renderer.material != null)
        {
            Color color = _renderer.material.color;
            color.a = 0f;
            _renderer.material.color = color;
        }

        InitializeWarningFlashIndicator();
        InitializeTrailRenderer();
        NotifyAttackSpawned();
    }

    private void InitializeTrailRenderer()
    {
        if (_instance == null) return;

        _trailRenderer = _instance.GetComponent<TrailRenderer>();
        if (_trailRenderer != null)
        {
            _trailRenderer.enabled = false;
        }
    }

    private void ClearTelegraphIndicators()
    {
        foreach (GameObject indicator in _telegraphIndicators)
        {
            if (indicator != null)
            {
                Object.Destroy(indicator);
            }
        }
        _telegraphIndicators.Clear();
    }
}