using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Sword", menuName = "Scriptable Objects/Sword")]
public class Sword : MeleeWeaponData
{
    [Header("Sword Hitbox")]
    [SerializeField] private Vector3 hitboxOffset = new Vector3(0f, 0.8f, 1.2f);
    [SerializeField] private Vector3 hitboxSize = new Vector3(1.2f, 1f, 1.8f);

    protected override int CollectHitsNonAlloc(Transform origin, Collider[] results)
    {
        List<Transform> enemies = FindClosestEnemies(hitboxSize.z, origin, 1);

        if (enemies.Count == 0)
            return 0;

        Vector3 direction = enemies[0].position - origin.position;
        direction.y = 0;

        Quaternion flatRotation = Quaternion.LookRotation(direction.normalized);

        Vector3 adjustedOffset = hitboxOffset;
        adjustedOffset.z += hitboxSize.z * 0.5f;
        Vector3 center = origin.position + (flatRotation * adjustedOffset);

        CreateDebugCube(center, flatRotation);

        return Physics.OverlapBoxNonAlloc(center, hitboxSize * 0.5f, results, flatRotation, enemyLayer);
    }

    private void CreateDebugCube(Vector3 position, Quaternion rotation)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        
        // On enlève TOUTE physique pour éviter les doubles collisions ou bugs
        Destroy(cube.GetComponent<Collider>());

        cube.transform.position = position;
        cube.transform.rotation = rotation;
        cube.transform.localScale = hitboxSize;

        // Changement de couleur pour bien le voir (Rouge transparent)
        Renderer ren = cube.GetComponent<Renderer>();
        ren.material = new Material(Shader.Find("Sprites/Default")); // Shader simple sans calcul de lumière
        ren.material.color = new Color(1, 0, 0, 0.4f);

        Destroy(cube, 0.2f); // Durée courte pour suivre l'attaque
    }
}