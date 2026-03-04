using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Enemy Stats", menuName = "Enemy/Enemy Stats")]
public class EnemySO : ScriptableObject
{
    public List<Sprite> sprites;
    public int guts;
    public int smarts;
    public int pluck;

    public int experience;

    public float rocksChance;
    public float paperChance;
    public float scissorsChance;
}
