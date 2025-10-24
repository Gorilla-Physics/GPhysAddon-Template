using GPhys;
using GPhys.Types.Abstracts;
using GPhys.Types.Objects;
using System.IO;
using System.Reflection;
using System;
using UnityEngine;
using UnityEngine.UIElements;

public class MyCustomPlugin : IGPhysPlugin
{
    public string PluginName => "My Custom Plugin";
    public string Version => "1.0.0";
    public Plugin? gphysInstance;
    public GameObject? spawnableGameObject;

    public void Cleanup()
    {
    }

    public void Initialize(Plugin instance)
    {
        gphysInstance = instance; // Do NOT remove this!
        spawnableGameObject = Plugin.Instance.PhysicPrefabs[0]; // replace this with whatever you'd like, whether it be part of an asset bundle or an existing prefab.
        // Disclamer: asset bundles need to be hosted on a server (like github or hostinger) for it to work, you cannot load them locally (for some reason)
    }

    public void OnGUI()
    {
    }

    public void RegisterSpawnables()
    {
        gphysInstance?.RegisterCustomSpawnable("Example Object", (pos, rot) =>
        {
            GameObject spawnedObject = GameObject.Instantiate(spawnableGameObject, pos, rot);
            if (spawnedObject == null)
            {
                Debug.LogError("Failed to instantiate physic object.");
                return null;
            }

            spawnedObject.AddComponent<PhysicObject>();
            spawnedObject.GetComponent<PhysicObject>().source = spawnedObject.GetComponent<AudioSource>();
            spawnedObject.GetComponent<PhysicObject>().rb = spawnedObject.GetComponent<Rigidbody>();

            Collider col = spawnedObject.GetComponent<Collider>();
            Debug.Log($"Spawned object: {spawnedObject.name} at {pos}");

            return spawnedObject;
        });
    }

    public void Update()
    {
    }
}
