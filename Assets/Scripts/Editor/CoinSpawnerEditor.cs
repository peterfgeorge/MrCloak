#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CoinSpawner))]
public class CoinSpawnerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // Grab target script
        CoinSpawner spawner = (CoinSpawner)target;

        // Draw the toggle
        spawner.isPowerUpChest = EditorGUILayout.Toggle("PowerUp Chest", spawner.isPowerUpChest);
        spawner.isVerticalChest = EditorGUILayout.Toggle("Vertical Chest", spawner.isVerticalChest);

        // If NOT a PowerUp Chest → show coin fields
        if (!spawner.isPowerUpChest)
        {
            spawner.spawnType = (CoinType)EditorGUILayout.EnumPopup("Spawn Type", spawner.spawnType);
            spawner.coinsToSpawn = EditorGUILayout.IntField("Coins To Spawn", spawner.coinsToSpawn);
            spawner.spawnInterval = EditorGUILayout.FloatField("Spawn Interval", spawner.spawnInterval);
        }
        else // If PowerUp Chest → show PowerUp Item field
        {
            spawner.powerUpType = (PowerUpType)EditorGUILayout.EnumPopup("PowerUp Type", spawner.powerUpType);
        }

        // Ensure changes are saved
        if (GUI.changed)
        {
            EditorUtility.SetDirty(spawner);
        }
    }
}
#endif