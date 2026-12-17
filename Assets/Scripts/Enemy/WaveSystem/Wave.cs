using UnityEngine;

[System.Serializable]
public class Wave
{
    public string name;
    public GameObject enemyPrefab;

    [Min(1)]
    public int count = 3;

    [Min(0.1f)]
    public float rate = 1f;
}