using Domain.Models;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// One-off: moves the scene's arena, seed, spawning and coin settings into a Run Settings
// asset and removes PlayerAttacker and CoinCreator. Deleted once it has run.
public static class RunSettingsMigration
{
    private const string ScenePath = "Assets/Scenes/MainScene.unity";
    private const string AssetPath = "Assets/Scriptable Objects/Run Settings.asset";

    public static void Run()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath);
        var bootstrap = Object.FindFirstObjectByType<GameBootstrap>();
        var attacker = Object.FindFirstObjectByType<PlayerAttacker>();
        var coins = Object.FindFirstObjectByType<CoinCreator>();
        if (bootstrap == null || attacker == null || coins == null)
            throw new System.InvalidOperationException("RunSettingsMigration: the scene is missing GameBootstrap, PlayerAttacker or CoinCreator");

        var boot = new SerializedObject(bootstrap);
        var attack = new SerializedObject(attacker);
        var coin = new SerializedObject(coins);
        var settings = ScriptableObject.CreateInstance<RunSettings>();

        settings.arenaWidth = boot.FindProperty("_arenaWidth").intValue;
        settings.arenaHeight = boot.FindProperty("_arenaHeight").intValue;
        settings.playerStart = new GridPosition((settings.arenaWidth - 1) / 2, (settings.arenaHeight - 1) / 2);
        settings.playerHealth = 1;
        settings.useFixedSeed = boot.FindProperty("_useFixedSeed").boolValue;
        settings.fixedSeed = boot.FindProperty("_fixedSeed").intValue;

        settings.initialDelay = attack.FindProperty("_initialDelay").floatValue;
        settings.timeBetweenAttacks = attack.FindProperty("_timeBetweenAttacks").floatValue;
        settings.minTimeBetweenAttacks = attack.FindProperty("_minTimeBetweenAttacks").floatValue;
        settings.attackTimingMultiplier = attack.FindProperty("_attackTimingMultiplier").floatValue;
        settings.minAttackTimingMultiplier = attack.FindProperty("_minAttackTimingMultipier").floatValue;
        settings.difficultyRampDuration = attack.FindProperty("_difficultyRampDuration").floatValue;
        settings.minSimultaneousAttacks = attack.FindProperty("_minSimultaneousAttacks").intValue;
        settings.maxSimultaneousAttacks = attack.FindProperty("_maxSimultaneousAttacks").intValue;
        settings.minAttackOffset = attack.FindProperty("_minAttackOffset").floatValue;
        settings.maxAttackOffset = attack.FindProperty("_maxAttackOffset").floatValue;
        settings.minFreePercentage = attack.FindProperty("_minFreePercentage").floatValue;
        settings.randomAttackWeight = attack.FindProperty("_randomAttackWeight").floatValue;
        settings.attackDefinitions = ReadList<AttackDefinitionBase>(attack.FindProperty("_attackDefinitions"));
        settings.attackSequences = ReadList<AttackSequenceDefinition>(attack.FindProperty("_attackSequences"));

        settings.coinCooldown = coin.FindProperty("_coinCreateCooldown").floatValue;
        settings.coinMinDistanceFromPlayer = coin.FindProperty("_minManhattanDistanceFromPlayer").floatValue;
        settings.coinGoldValue = 1;

        AssetDatabase.CreateAsset(settings, AssetPath);
        AssetDatabase.SaveAssets();

        boot.FindProperty("_runSettings").objectReferenceValue = settings;
        boot.ApplyModifiedPropertiesWithoutUndo();

        Remove(attacker);
        Remove(coins);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("RunSettingsMigration: done");
    }

    private static List<T> ReadList<T>(SerializedProperty list) where T : Object
    {
        var items = new List<T>();
        for (int i = 0; i < list.arraySize; i++)
            items.Add((T)list.GetArrayElementAtIndex(i).objectReferenceValue);
        return items;
    }

    // Removes the component, and its object too when nothing else is on it.
    private static void Remove(Component component)
    {
        GameObject owner = component.gameObject;
        Object.DestroyImmediate(component);
        if (owner.GetComponents<Component>().Length == 1 && owner.transform.childCount == 0)
            Object.DestroyImmediate(owner);
    }
}
