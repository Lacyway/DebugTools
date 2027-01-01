using System;
using System.Reflection;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace DebugTools.UI;

[AttributeUsage(AttributeTargets.Field)]
internal sealed class PrefabPathAttribute(string path) : Attribute
{
    public string Path { get; } = path;
}

internal static class PrefabWiring
{
    public static void Wire(MonoBehaviour component)
    {
        foreach (var field in component.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
        {
            var attribute = field.GetCustomAttribute<PrefabPathAttribute>();
            if (attribute == null)
            {
                continue;
            }

            var child = component.transform.Find(attribute.Path);
            if (child == null)
            {
                throw new NullReferenceException($"{component.name}: '{attribute.Path}' did not exist!");
            }

            if (field.FieldType == typeof(GameObject))
            {
                field.SetValue(component, child.gameObject);
                continue;
            }

            var value = child.GetComponent(Il2CppType.From(field.FieldType));
            if (value == null)
            {
                throw new NullReferenceException($"{component.name}: '{attribute.Path}' had no {field.FieldType.Name}!");
            }
            field.SetValue(component, value);
        }
    }
}
