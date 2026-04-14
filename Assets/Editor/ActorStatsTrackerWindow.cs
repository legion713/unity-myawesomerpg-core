using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public class ActorStatsTrackerWindow : EditorWindow
{
    private const double RefreshInterval = 0.2d;

    private MonoBehaviour _sourceBehaviour;
    private Actor _trackedActor;
    private Vector2 _scroll;
    private double _lastRepaintTime;

    private static readonly StatType[] PrimaryStatOrder =
    {
        StatType.Force,
        StatType.Agility,
        StatType.Intelligence,
        StatType.Will,
        StatType.Influence,
    };

    private static readonly StatType[] DerivedStatOrder =
    {
        StatType.MaxHP,
        StatType.HPRegen,
        StatType.MaxSP,
        StatType.SPRegen,
        StatType.Damage,
        StatType.DamageReduction,
        StatType.CriticalChance,
        StatType.CriticalDamage,
        StatType.Initiative,
        StatType.MoveRange,
        StatType.Evasion,
    };

    [MenuItem("Tools/Actor Stats Tracker")]
    public static void Open()
    {
        GetWindow<ActorStatsTrackerWindow>("Actor Stats Tracker");
    }

    private void OnEnable()
    {
        EditorApplication.update += OnEditorUpdate;
    }

    private void OnDisable()
    {
        EditorApplication.update -= OnEditorUpdate;
    }

    private void OnEditorUpdate()
    {
        if (!EditorApplication.isPlaying)
        {
            return;
        }

        var now = EditorApplication.timeSinceStartup;
        if (now - _lastRepaintTime < RefreshInterval)
        {
            return;
        }

        _lastRepaintTime = now;
        Repaint();
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Actor Stats Tracker", EditorStyles.boldLabel);
        EditorGUILayout.Space(4);

        if (!EditorApplication.isPlaying)
        {
            EditorGUILayout.HelpBox("Play Mode에서 Actor 인스턴스를 추적할 수 있습니다.", MessageType.Info);
        }

        using (new EditorGUI.DisabledScope(!EditorApplication.isPlaying))
        {
            _sourceBehaviour = (MonoBehaviour)EditorGUILayout.ObjectField("Source Behaviour", _sourceBehaviour, typeof(MonoBehaviour), true);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Auto Find Source"))
            {
                TryAutoFindSourceAndActor();
            }

            if (GUILayout.Button("Bind Actor From Source"))
            {
                BindActorFromSource();
            }
            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.Space(6);

        if (_trackedActor == null)
        {
            EditorGUILayout.HelpBox("추적 중인 Actor가 없습니다. Source Behaviour를 지정한 뒤 Bind 버튼을 눌러주세요.", MessageType.Warning);
            return;
        }

        DrawActorSummary(_trackedActor);

        if (_trackedActor.TryGetComponent<HealthComponent>(out var healthComponent))
        {
            DrawHealthSection(healthComponent);
        }
        else
        {
            EditorGUILayout.HelpBox("HealthComponent를 찾지 못했습니다.", MessageType.None);
        }

        if (_trackedActor.TryGetComponent<StatsComponent>(out var statsComponent))
        {
            DrawStatsSection(statsComponent);
        }
        else
        {
            EditorGUILayout.HelpBox("StatsComponent를 찾지 못했습니다.", MessageType.None);
        }

        if (_trackedActor.TryGetComponent<EquipmentComponent>(out var equipmentComponent))
        {
            DrawEquipmentSection(equipmentComponent);
        }
        else
        {
            EditorGUILayout.HelpBox("EquipmentComponent를 찾지 못했습니다.", MessageType.None);
        }
    }

    private void DrawActorSummary(Actor actor)
    {
        EditorGUILayout.LabelField("Actor", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("Id", actor.Id.ToString());
        EditorGUILayout.LabelField("Display Name", actor.DisplayName ?? string.Empty);
        EditorGUILayout.LabelField("Is Dead", actor.IsDead ? "True" : "False");

        var position = actor.Position;
        if (position != null)
        {
            EditorGUILayout.LabelField("Position", $"({position.X:0.##}, {position.Y:0.##})");
        }
        else
        {
            EditorGUILayout.LabelField("Position", "(null)");
        }

        EditorGUILayout.Space(6);
    }

    private static void DrawHealthSection(HealthComponent health)
    {
        EditorGUILayout.LabelField("Health", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("Current", health.CurrentHealth.ToString());
        EditorGUILayout.LabelField("Max", health.MaxHealth.ToString());

        var ratio = health.MaxHealth <= 0 ? 0f : Mathf.Clamp01((float)health.CurrentHealth / health.MaxHealth);
        var rect = GUILayoutUtility.GetRect(18, 18, "TextField");
        EditorGUI.ProgressBar(rect, ratio, $"HP {health.CurrentHealth}/{health.MaxHealth}");
        EditorGUILayout.Space(6);
    }

    private void DrawStatsSection(StatsComponent stats)
    {
        EditorGUILayout.LabelField("Stats", EditorStyles.boldLabel);

        if (stats._stats == null || stats._stats.Count == 0)
        {
            EditorGUILayout.HelpBox("_stats 딕셔너리가 비어 있습니다.", MessageType.Info);
            return;
        }

        var primary = new List<(StatType Type, BaseStat Stat)>();
        var derived = new List<(StatType Type, BaseStat Stat)>();
        var others = new List<(string Key, BaseStat Stat)>();

        foreach (var pair in stats._stats)
        {
            if (pair.Value == null)
            {
                continue;
            }

            if (Enum.TryParse(pair.Key, out StatType parsedType))
            {
                if (IsPrimaryStat(parsedType))
                {
                    primary.Add((parsedType, pair.Value));
                    continue;
                }

                if (IsDerivedStat(parsedType))
                {
                    derived.Add((parsedType, pair.Value));
                    continue;
                }
            }

            others.Add((pair.Key, pair.Value));
        }

        primary = primary.OrderBy(x => Array.IndexOf(PrimaryStatOrder, x.Type)).ToList();
        derived = derived.OrderBy(x => Array.IndexOf(DerivedStatOrder, x.Type)).ToList();
        others = others.OrderBy(x => x.Key, StringComparer.Ordinal).ToList();

        _scroll = EditorGUILayout.BeginScrollView(_scroll);
        DrawStatCategory("Primary Stats", primary);
        DrawStatCategory("Derived Stats", derived);

        if (others.Count > 0)
        {
            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Other Stats", EditorStyles.boldLabel);
            foreach (var item in others)
            {
                DrawStatRow(item.Key, item.Stat);
            }
        }
        EditorGUILayout.EndScrollView();
    }

    private static void DrawStatCategory(string title, List<(StatType Type, BaseStat Stat)> category)
    {
        if (category.Count == 0)
        {
            return;
        }

        EditorGUILayout.Space(4);
        EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
        foreach (var item in category)
        {
            DrawStatRow(item.Type.ToString(), item.Stat);
        }
    }

    private static void DrawStatRow(string statName, BaseStat stat)
    {
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField(statName, GUILayout.Width(140));
        EditorGUILayout.LabelField($"Base: {stat.BaseValue}", GUILayout.Width(80));
        EditorGUILayout.LabelField($"Value: {stat.Value}", GUILayout.Width(80));
        EditorGUILayout.EndHorizontal();
    }

    private void DrawEquipmentSection(EquipmentComponent equipmentComponent)
    {
        EditorGUILayout.Space(6);
        EditorGUILayout.LabelField("Equipment", EditorStyles.boldLabel);

        var equippedItems = equipmentComponent.GetEquippedItems()
            .OrderBy(item => item.Key)
            .ToList();

        if (equippedItems.Count == 0)
        {
            EditorGUILayout.HelpBox("장착된 장비가 없습니다.", MessageType.Info);
            return;
        }

        foreach (var item in equippedItems)
        {
            DrawEquipmentRow(item.Key, item.Value);
        }
    }

    private static void DrawEquipmentRow(EquipmentSlot slot, IEquipable equipment)
    {
        var itemName = equipment is ItemBase itemBase ? itemBase.DisplayName : equipment.GetType().Name;
        var itemType = equipment.GetType().Name;

        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField(slot.ToString(), EditorStyles.boldLabel);
        EditorGUILayout.LabelField("Name", itemName);
        EditorGUILayout.LabelField("Type", itemType);

        if (equipment is WeaponItem weapon)
        {
            EditorGUILayout.LabelField("Damage", $"{weapon.MinDamage} - {weapon.MaxDamage}");
            EditorGUILayout.LabelField("Range", weapon.AttackRange.ToString("0.##"));
            EditorGUILayout.LabelField("Two Handed", weapon.IsTwoHanded ? "True" : "False");
        }

        EditorGUILayout.EndVertical();
    }

    private static bool IsPrimaryStat(StatType statType)
    {
        return statType == StatType.Force
            || statType == StatType.Agility
            || statType == StatType.Intelligence
            || statType == StatType.Will
            || statType == StatType.Influence;
    }

    private static bool IsDerivedStat(StatType statType)
    {
        return statType == StatType.MaxHP
            || statType == StatType.HPRegen
            || statType == StatType.MaxSP
            || statType == StatType.SPRegen
            || statType == StatType.Damage
            || statType == StatType.DamageReduction
            || statType == StatType.CriticalChance
            || statType == StatType.CriticalDamage
            || statType == StatType.Initiative
            || statType == StatType.MoveRange
            || statType == StatType.Evasion;
    }

    private void TryAutoFindSourceAndActor()
    {
        _sourceBehaviour = null;
        _trackedActor = null;

#if UNITY_2023_1_OR_NEWER
        var behaviours = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
#else
        var behaviours = FindObjectsOfType<MonoBehaviour>();
#endif

        foreach (var behaviour in behaviours)
        {
            if (behaviour == null)
            {
                continue;
            }

            if (TryExtractActor(behaviour, out var actor))
            {
                _sourceBehaviour = behaviour;
                _trackedActor = actor;
                return;
            }
        }
    }

    private void BindActorFromSource()
    {
        if (_sourceBehaviour == null)
        {
            _trackedActor = null;
            return;
        }

        if (TryExtractActor(_sourceBehaviour, out var actor))
        {
            _trackedActor = actor;
            return;
        }

        _trackedActor = null;
    }

    private static bool TryExtractActor(MonoBehaviour behaviour, out Actor actor)
    {
        actor = null;

        var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        var type = behaviour.GetType();

        var fields = type.GetFields(flags);
        foreach (var field in fields)
        {
            if (field.FieldType != typeof(Actor))
            {
                continue;
            }

            actor = field.GetValue(behaviour) as Actor;
            if (actor != null)
            {
                return true;
            }
        }

        var properties = type.GetProperties(flags);
        foreach (var property in properties)
        {
            if (property.PropertyType != typeof(Actor) || !property.CanRead || property.GetIndexParameters().Length > 0)
            {
                continue;
            }

            actor = property.GetValue(behaviour) as Actor;
            if (actor != null)
            {
                return true;
            }
        }

        return false;
    }
}
