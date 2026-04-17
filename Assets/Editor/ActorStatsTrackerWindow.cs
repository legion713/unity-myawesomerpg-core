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
		StatType.DamageBonus,
		StatType.CriticalChance,
		StatType.CriticalDamage,
		StatType.Initiative,
		StatType.MoveRange,
		StatType.Evasion,
		StatType.PhysicalResistance,
		StatType.FireResistance,
		StatType.WaterResistance,
		StatType.WindResistance,
		StatType.EarthResistance,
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
			EditorGUILayout.HelpBox("Play Mode에서 Actor의 현재 스탯 값을 추적할 수 있습니다.", MessageType.Info);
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

		if (_trackedActor.TryGetComponent<StatsComponent>(out var statsComponent))
		{
			DrawStatsSection(statsComponent);
		}
		else
		{
			EditorGUILayout.HelpBox("StatsComponent를 찾지 못했습니다.", MessageType.None);
		}

		if (_trackedActor.TryGetComponent<HealthComponent>(out var healthComponent))
		{
			DrawHealthSection(healthComponent);
		}
	}

	private void DrawActorSummary(Actor actor)
	{
		EditorGUILayout.LabelField("Actor", EditorStyles.boldLabel);
		EditorGUILayout.LabelField("Id", actor.Id.ToString());
		EditorGUILayout.LabelField("Display Name", actor.DisplayName ?? string.Empty);
		EditorGUILayout.LabelField("Is Dead", actor.IsDead ? "True" : "False");

		var position = actor.Position;
		EditorGUILayout.LabelField("Position", position != null ? $"({position.X:0.##}, {position.Y:0.##})" : "(null)");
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
			EditorGUILayout.HelpBox("추적할 스탯이 없습니다.", MessageType.Info);
			return;
		}

		var primary = new List<StatSnapshot>();
		var derived = new List<StatSnapshot>();
		var others = new List<StatSnapshot>();

		foreach (var pair in stats._stats)
		{
			if (pair.Value == null)
			{
				continue;
			}

			var snapshot = CreateSnapshot(pair.Key, pair.Value);

			if (IsPrimaryStat(pair.Key))
			{
				primary.Add(snapshot);
			}
			else if (IsDerivedStat(pair.Key))
			{
				derived.Add(snapshot);
			}
			else
			{
				others.Add(snapshot);
			}
		}

		primary = primary.OrderBy(x => Array.IndexOf(PrimaryStatOrder, x.Type)).ThenBy(x => x.Type.ToString()).ToList();
		derived = derived.OrderBy(x => Array.IndexOf(DerivedStatOrder, x.Type)).ThenBy(x => x.Type.ToString()).ToList();
		others = others.OrderBy(x => x.Type.ToString(), StringComparer.Ordinal).ToList();

		_scroll = EditorGUILayout.BeginScrollView(_scroll);
		DrawStatCategory("Primary Stats", primary);
		DrawStatCategory("Derived Stats", derived);

		if (others.Count > 0)
		{
			EditorGUILayout.Space(4);
			EditorGUILayout.LabelField("Other Stats", EditorStyles.boldLabel);
			foreach (var item in others)
			{
				DrawStatRow(item);
			}
		}
		EditorGUILayout.EndScrollView();
	}

	private static void DrawStatCategory(string title, List<StatSnapshot> category)
	{
		if (category.Count == 0)
		{
			return;
		}

		EditorGUILayout.Space(4);
		EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
		foreach (var item in category)
		{
			DrawStatRow(item);
		}
	}

	private static void DrawStatRow(StatSnapshot snapshot)
	{
		EditorGUILayout.BeginVertical("box");
		EditorGUILayout.BeginHorizontal();
		EditorGUILayout.LabelField(snapshot.Type.ToString(), GUILayout.Width(160));
		EditorGUILayout.LabelField($"Value: {snapshot.Value}");
		EditorGUILayout.EndHorizontal();

		if (snapshot.BaseValue.HasValue || snapshot.MaxValue.HasValue)
		{
			EditorGUILayout.BeginHorizontal();
			if (snapshot.BaseValue.HasValue)
			{
				EditorGUILayout.LabelField($"Base: {snapshot.BaseValue.Value}", GUILayout.Width(120));
			}

			if (snapshot.MaxValue.HasValue)
			{
				EditorGUILayout.LabelField($"Max: {snapshot.MaxValue.Value}", GUILayout.Width(120));
			}
			EditorGUILayout.EndHorizontal();
		}

		EditorGUILayout.LabelField("Runtime Type", snapshot.RuntimeType);
		EditorGUILayout.EndVertical();
	}

	private static StatSnapshot CreateSnapshot(StatType type, IStat stat)
	{
		var snapshot = new StatSnapshot
		{
			Type = type,
			Value = stat.Value,
			RuntimeType = stat.GetType().Name,
		};

		if (stat is ModifiableStat modifiableStat)
		{
			snapshot.BaseValue = modifiableStat.BaseValue;
		}

		if (TryGetIntProperty(stat, "BaseValue", out var baseValue))
		{
			snapshot.BaseValue = baseValue;
		}

		if (TryGetIntProperty(stat, "Max", out var maxValue))
		{
			snapshot.MaxValue = maxValue;
		}

		return snapshot;
	}

	private static bool TryGetIntProperty(object target, string propertyName, out int value)
	{
		value = default;
		if (target == null)
		{
			return false;
		}

		var property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public);
		if (property == null || property.PropertyType != typeof(int) || !property.CanRead)
		{
			return false;
		}

		value = (int)property.GetValue(target);
		return true;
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
			|| statType == StatType.DamageBonus
			|| statType == StatType.CriticalChance
			|| statType == StatType.CriticalDamage
			|| statType == StatType.Initiative
			|| statType == StatType.MoveRange
			|| statType == StatType.Evasion
			|| statType == StatType.PhysicalResistance
			|| statType == StatType.FireResistance
			|| statType == StatType.WaterResistance
			|| statType == StatType.WindResistance
			|| statType == StatType.EarthResistance;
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

		foreach (var field in type.GetFields(flags))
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

		foreach (var property in type.GetProperties(flags))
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

	private sealed class StatSnapshot
	{
		public StatType Type;
		public int Value;
		public int? BaseValue;
		public int? MaxValue;
		public string RuntimeType;
	}
}
