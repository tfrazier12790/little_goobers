using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName= "Monster Stats", menuName ="Monster/Monster Stats")]
public class MonsterSO : ScriptableObject
{
    public string monsterID;
    public string monsterName;
    public int startingGuts;
    public int startingSmarts;
    public int startingPluck;
    public string primaryStat;
    public string secondaryStat;
    
    public List<Sprite> sprites;
    public List<Sprite> happySprites;
}
