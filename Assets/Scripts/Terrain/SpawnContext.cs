using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// Grossièrement, ce script permet d'assigner dynamiquement les références 
// passant du parent à l'enfant. On marque les éléments de l'enfant à assigner 
// avec [FromContext] et le parent hiérarchique possède ce script. 
// On peut donc assigner dynamiquement avec PrefabPlacer.cs

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
public sealed class FromContextAttribute : Attribute
{
    public readonly string key;
    public FromContextAttribute(string key = null)
    {
        this.key = key;
    }
}

public interface IContextInjected
{
    void OnContextInjected();
}

public class SpawnContext : MonoBehaviour
{
    [Serializable]
    public class ObjectBinding
    {
        public string key;
        public UnityEngine.Object value;
    }

    [Serializable]
    public class LayerMaskBinding
    {
        public string key;
        public LayerMask value;
    }

    [SerializeField] private List<ObjectBinding> objects = new List<ObjectBinding>();
    [SerializeField] private List<LayerMaskBinding> layerMasks = new List<LayerMaskBinding>();

    private Dictionary<string, UnityEngine.Object> objectMap;
    private Dictionary<string, LayerMask> layerMaskMap;

    void Awake()
    {
        BuildMaps();
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        BuildMaps();
    }
#endif

    public void BuildMaps()
    {
        objectMap = new Dictionary<string, UnityEngine.Object>(StringComparer.Ordinal);
        foreach (var b in objects)
        {
            if (b == null || string.IsNullOrEmpty(b.key) || b.value == null) continue;
            objectMap[b.key] = b.value;
        }

        layerMaskMap = new Dictionary<string, LayerMask>(StringComparer.Ordinal);
        foreach (var b in layerMasks)
        {
            if (b == null || string.IsNullOrEmpty(b.key)) continue;
            layerMaskMap[b.key] = b.value;
        }
    }

    public bool TryGetObject(string key, Type type, out UnityEngine.Object value)
    {
        value = null;
        if (string.IsNullOrEmpty(key) || objectMap == null) return false;

        if (objectMap.TryGetValue(key, out var obj) && obj != null && type.IsAssignableFrom(obj.GetType()))
        {
            value = obj;
            return true;
        }
        return false;
    }

    public bool TryGetByType(Type type, out UnityEngine.Object value)
    {
        value = null;
        if (objectMap == null) return false;

        foreach (var kv in objectMap)
        {
            if (kv.Value != null && type.IsAssignableFrom(kv.Value.GetType()))
            {
                value = kv.Value;
                return true;
            }
        }
        return false;
    }

    public bool TryGetLayerMask(string key, out LayerMask value)
    {
        if (layerMaskMap != null && layerMaskMap.TryGetValue(key, out value)) return true;
        value = default;
        return false;
    }
}

public static class SpawnContextInjector
{
    public static void Inject(GameObject root, SpawnContext context)
    {
        if (root == null || context == null) return;

        context.BuildMaps();

        var behaviours = root.GetComponentsInChildren<MonoBehaviour>(true);
        foreach (var mb in behaviours)
        {
            if (mb == null) continue;

            var fields = mb.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            foreach (var field in fields)
            {
                var attr = field.GetCustomAttribute<FromContextAttribute>();
                if (attr == null) continue;

                string key = string.IsNullOrEmpty(attr.key) ? field.Name : attr.key;

                if (TryResolve(context, field.FieldType, key, out var value))
                {
                    field.SetValue(mb, value);
                }
                else
                {
                    Debug.LogWarning($"SpawnContext: missing binding for '{key}' ({field.FieldType.Name}) on {mb.name}", mb);
                }
            }

            if (mb is IContextInjected notify)
            {
                notify.OnContextInjected();
            }
        }
    }

    private static bool TryResolve(SpawnContext context, Type fieldType, string key, out object value)
    {
        value = null;

        if (typeof(UnityEngine.Object).IsAssignableFrom(fieldType))
        {
            if (context.TryGetObject(key, fieldType, out var obj))
            {
                value = obj;
                return true;
            }
            if (context.TryGetByType(fieldType, out obj))
            {
                value = obj;
                return true;
            }
            return false;
        }

        if (fieldType == typeof(LayerMask))
        {
            if (context.TryGetLayerMask(key, out var mask))
            {
                value = mask;
                return true;
            }
        }

        return false;
    }
}