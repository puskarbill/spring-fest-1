using System.Collections;
using System.Collections.Generic;

using UnityEngine;

[CreateAssetMenu(fileName = "Level", menuName = "Game/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Level Info")]
    public int levelNumber;
    public string levelName;

    [Header("Enemy Spawning")]
    public GameObject[] enemyPrefabs;
    public float spawnInterval = 2f;
    public float enemySpeed = 3f;

    [Header("Victory Conditions")]
    public float survivalTime = 30f;
    public int enemiesToKill = 15;

    [Header("Visual")]
    public Color backgroundColor = Color.magenta;
}

