using Domain.Models;
using Domain.Ports.Driving;
using System;
using System.Collections.Generic;
using UnityEngine;

public class AttackPresenter : InitializableBehaviour
{
    [Header("Visual Presentation")]
    [SerializeField] private ArenaShaker _arenaShaker;
    [SerializeField] private TileVisualizer _tileVisualizer;

    [Header("Audio")]
    [SerializeField] private AudioPlayer _audioPlayer;
    [SerializeField] private AudioEvent _commitAudioEvent;

    private IAttackService _attackService;
    private AttackPresentationContext _context;
    private Dictionary<AttackDefinition, AttackDefinitionAsset> _assets;
    private Dictionary<Attack, IAttackPresentation> _activeVisuals;

    public event Action<GameObject> OnAttackSpawned;

    // Throws when an attack the run uses cannot be drawn, so the game refuses to start.
    // See docs/adr/attacks.md.
    public void Initialize(IAttackService attackService, ArenaSpace arenaSpace,
        IReadOnlyDictionary<AttackDefinitionAssetBase, AttackDefinition> definitions)
    {
        _assets = new Dictionary<AttackDefinition, AttackDefinitionAsset>();
        foreach (KeyValuePair<AttackDefinitionAssetBase, AttackDefinition> built in definitions)
        {
            if (built.Key is not AttackDefinitionAsset asset)
                throw new ArgumentException($"{built.Key.name} cannot draw its attack");

            asset.CheckPresentation();
            _assets[built.Value] = asset;
        }

        _attackService = attackService;
        _context = new AttackPresentationContext(arenaSpace, transform, _tileVisualizer, _audioPlayer, _arenaShaker);
        _activeVisuals = new Dictionary<Attack, IAttackPresentation>();

        _attackService.OnAttackAdded += OnAttackAdded;
        _attackService.OnAttackRemoved += OnAttackRemoved;

        MarkInitialized();
    }

    private void OnDestroy()
    {
        if (_attackService != null)
        {
            _attackService.OnAttackAdded -= OnAttackAdded;
            _attackService.OnAttackRemoved -= OnAttackRemoved;
        }

        ClearVisualization();
    }

    // Every frame, not every clock step: a frame can hold several steps or none.
    private void Update()
    {
        if (_attackService == null) return;

        foreach (Attack attack in _attackService.GetActiveAttacks())
        {
            if (_activeVisuals.TryGetValue(attack, out IAttackPresentation presentation))
                presentation.UpdatePresentation(attack);
        }
    }

    private void OnAttackAdded(Attack attack)
    {
        attack.OnStageChanged += OnAttackStageChanged;
        CreateVisualForAttack(attack);
    }

    private void OnAttackRemoved(Attack attack)
    {
        attack.OnStageChanged -= OnAttackStageChanged;
        RemoveVisualForAttack(attack);
    }

    private void OnAttackStageChanged(Attack attack, AttackStage newStage)
    {
        if (_activeVisuals.TryGetValue(attack, out IAttackPresentation presentation))
            presentation.OnStageChanged(newStage);
    }

    private void CreateVisualForAttack(Attack attack)
    {
        RemoveVisualForAttack(attack);

        // Startup checks every definition the run builds, so this only catches a bug.
        if (attack.Definition == null || !_assets.TryGetValue(attack.Definition, out AttackDefinitionAsset asset))
        {
            Debug.LogError($"No asset draws {attack.Definition?.Name ?? attack.GetType().Name}");
            return;
        }

        IAttackPresentation presentation = asset.CreatePresentation(attack, _context);
        _activeVisuals[attack] = presentation;

        presentation.OnAttackSpawned += instance => OnAttackSpawned?.Invoke(instance);
    }

    private void RemoveVisualForAttack(Attack attack)
    {
        if (!_activeVisuals.TryGetValue(attack, out IAttackPresentation presentation)) return;

        presentation.Destroy();
        _activeVisuals.Remove(attack);
    }

    public void ClearVisualization()
    {
        if (_activeVisuals == null) return;

        foreach (IAttackPresentation presentation in _activeVisuals.Values)
            presentation.Destroy();

        _activeVisuals.Clear();
    }
}
