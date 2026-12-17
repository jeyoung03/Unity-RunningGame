using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class RunningRecord
{
    public string date;           
    public float totalDistance;     
    public float totalTime;       
    public float avgSpeed;        
    public float avgPace;      
    public float calories;      
    public List<Vector2> route;     


    public RunningRecord()
    {
        date = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        route = new List<Vector2>();
    }
}

[Serializable]
public class RunningRecordList
{
    public List<RunningRecord> records = new List<RunningRecord>();
}