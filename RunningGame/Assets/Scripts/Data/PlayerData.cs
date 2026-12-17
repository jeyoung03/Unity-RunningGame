using System;
using UnityEngine;

[Serializable]
public class PlayerData
{
    public string playerName = "Runner";
    public int level = 1;
    public int currentExp = 0;
    public int totalExp = 0;        
    public float totalDistance = 0f; 
    public int totalRunCount = 0;    

    // 다음 레벨까지 필요한 경험치
    public int ExpToNextLevel()
    {
        return level * level * 100;
    }

    // 레벨업 가능 여부
    public bool CanLevelUp()
    {
        return currentExp >= ExpToNextLevel();
    }
}