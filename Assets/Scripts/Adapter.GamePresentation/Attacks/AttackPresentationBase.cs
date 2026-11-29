using Domain.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class AttackPresentationBase : IAttackPresentation
{
    public GameObject _instance;

    protected readonly TileVisualizer _tileVisualizer;
    protected readonly AudioPlayer _audioPlayer;
    protected readonly Attack _attack;

    protected FlashIndicator _warningIndicator;
    protected AudioEvent _warningAudioEvent;

    private readonly List<GridPosition> _warnedTiles = new();
    private bool _tileWarningShown;

    public event Action<GameObject> OnAttackSpawned;

    protected AttackPresentationBase(Attack attack, TileVisualizer tileVisualizer, AudioPlayer audioPlayer, AudioEvent warningAudioEvent)
    {
        _attack = attack;
        _tileVisualizer = tileVisualizer;
        _audioPlayer = audioPlayer;
        _warningAudioEvent = warningAudioEvent;
    }

    public void OnStageChanged(AttackStage newStage)
    {
        UpdateTileWarning(newStage);
        OnStageEntered(newStage);
    }

    public void Destroy()
    {
        HideTileWarning();
        DestroyVisuals();
    }

    protected abstract void OnStageEntered(AttackStage newStage);

    protected abstract void DestroyVisuals();

    public abstract void UpdatePresentation(Attack attack);

    // See docs/adr/attack-lifecycle.md for when the tile warning shows.
    private void UpdateTileWarning(AttackStage stage)
    {
        bool shows = stage == AttackStage.Warning || stage == AttackStage.Commit || stage == AttackStage.Impact;
        if (!shows)
        {
            HideTileWarning();
            return;
        }

        List<GridPosition> tiles = _attack.Pattern.GetImpactTiles(_attack.CurrentImpactIndex).ToList();
        if (_tileWarningShown && tiles.SequenceEqual(_warnedTiles)) return;

        if (_tileVisualizer != null)
        {
            _tileVisualizer.EnableDangerIndicators(tiles);
            if (_tileWarningShown) _tileVisualizer.DisableDangerIndicators(_warnedTiles);
        }
        _warnedTiles.Clear();
        _warnedTiles.AddRange(tiles);

        if (_tileWarningShown) return;
        _tileWarningShown = true;
        OnTileWarningShown();
    }

    private void HideTileWarning()
    {
        if (!_tileWarningShown) return;

        if (_tileVisualizer != null) _tileVisualizer.DisableDangerIndicators(_warnedTiles);
        _warnedTiles.Clear();
        _tileWarningShown = false;
        OnTileWarningHidden();
    }

    protected virtual void OnTileWarningShown()
    {
        if (_warningIndicator != null) _warningIndicator.Flash();
        if (_audioPlayer != null) _audioPlayer.Play(_warningAudioEvent);
    }

    protected virtual void OnTileWarningHidden()
    {
    }

    protected void InitializeWarningFlashIndicator()
    {
        if (_instance == null) return;
        Transform commitTransform = _instance.transform.Find("Commit Indicator");

        if (commitTransform != null)
        {
            _warningIndicator = commitTransform.GetComponent<FlashIndicator>();
            if (_warningIndicator != null)
            {
                commitTransform.gameObject.SetActive(false);
            }
        }
    }

    protected void NotifyAttackSpawned()
    {
        OnAttackSpawned?.Invoke(_instance);
    }
}
