using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class TODOItem
{
    public string id;         
    public string content;   
    public int rewardRP;      
    public bool isComplete;   
    public bool isRepeat;       
    public string createdDate;  

    public TODOItem(string content, int rewardRP, bool isRepeat)
    {
        this.id = Guid.NewGuid().ToString();
        this.content = content;
        this.rewardRP = rewardRP;
        this.isComplete = false;
        this.isRepeat = isRepeat;
        this.createdDate = DateTime.Now.ToString("yyyy-MM-dd");
    }
}

[Serializable]
public class TODOSaveData
{
    public List<TODOItem> items = new List<TODOItem>();
    public string lastDate = "";  // 마지막 실행 날짜
}