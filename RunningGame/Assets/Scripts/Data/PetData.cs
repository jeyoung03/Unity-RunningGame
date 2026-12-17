using UnityEngine;

[CreateAssetMenu(fileName = "New Pet", menuName = "Pet/PetData")]
public class PetData : ScriptableObject
{
    [Header("기본 정보")]
    public string petName;         
    public string description;    
    public PetGrade grade;        

    [Header("레벨")]
    public int maxLevel = 50;   

    [Header("이미지")]
    public Sprite[] levelSprites;   


    // 레벨에 맞는 이미지 반환
    public Sprite GetSprite(int level)
    {
        if (levelSprites == null || levelSprites.Length == 0) return null;

        if (level <= 10) return levelSprites[0];
        else if (level <= 30) return levelSprites[1];
        else return levelSprites[2];
    }
}

public enum PetGrade
{
    Normal,   
    Rare     
}