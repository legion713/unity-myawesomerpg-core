using System;
using System.Collections.Generic;
public class Actor
{
    // 너는 순수 C# 클래스야. MonoBehaviour가 아니야.
    // Actor는 여러 컴포넌트를 가질 수 있어. (예: HealthComponent, KnockbackComponent 등)
    // Actor는 컴포넌트들을 관리하는 역할을 해.

    // 우선 Actor가 기본적으로 가져야 할 요소들(Id, DisplayName)을 정의해보자.
    public Guid Id { get; } = Guid.NewGuid();
    public string DisplayName { get; set; } = "Unnamed Actor";
    public bool IsDead { get; private set; } = false; // Actor가 죽었는지 여부를 나타내는 프로퍼티입니다. 초기값은 false로 설정됩니다.

    // 자기 위치
    public Position Position { get; set; }

    
    private readonly Dictionary<Type, IComponent> _components = new();

    public void MarkAsDead()
    {
        if (IsDead)
        {
            return;
        }

        IsDead = true;
    }

#region Component Management
    /// <summary>
    /// 컴포넌트를 추가하는 메서드. 이미 같은 타입의 컴포넌트가 존재하면 예외를 던져.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="component"></param>
    /// <exception cref="InvalidOperationException"></exception>
    public void AddComponent<T>(T component) where T : IComponent
    {
        var type = typeof(T);
        if (_components.ContainsKey(type))
        {
            throw new InvalidOperationException($"Component of type {type.Name} already exists.");
        }
        _components[type] = component;
        component.OnAttach(this);
    }
    
    /// <summary>
    /// 컴포넌트를 가져오는 메서드. 컴포넌트가 존재하지 않으면 false를 반환하고, out 매개변수는 default값이 돼.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="component"></param>
    /// <returns></returns>
    public bool TryGetComponent<T>(out T component) where T : IComponent
    {
        var type = typeof(T);
        if (_components.TryGetValue(type, out var value) && value is T typedValue)
        {
            component = typedValue;
            return true;
        }
        component = default;
        return false;
    }

    /// <summary>
    /// 컴포넌트를 가져오는 메서드. 컴포넌트가 존재하지 않으면 예외를 던져.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public T GetComponent<T>() where T : IComponent
    {
        var type = typeof(T);
        if (_components.TryGetValue(type, out var value) && value is T typedValue)
        {
            return typedValue;
        }
        throw new InvalidOperationException($"Component of type {type.Name} not found.");
    }
#endregion

    // 나중에 Actor가 해야 할 일들이 생기면 여기에 추가해보자.
    public string[] GetDictionaryList()
    {
        // 디버그 용으로 현재 Actor가 가지고 있는 컴포넌트들의 타입 이름을 반환하는 메서드입니다.
        var keys = new string[_components.Count];
        int index = 0;
        foreach (var key in _components.Keys)
        {
            keys[index++] = key.Name;
        }
        return keys;
    }
}
