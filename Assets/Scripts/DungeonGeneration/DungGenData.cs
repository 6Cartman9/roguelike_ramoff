using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DungeonGenData.asset", menuName = "DungeonGenData/Dungeon Data")]
public class DungGenData : ScriptableObject
{
    public int numberOfCrawlers;

    public int iterationMin;
    public int iterationMax;
}
