using UnityEngine;

[CreateAssetMenu(fileName = "New Egg", menuName = "Pet/EggData")]
public class EggData : ScriptableObject
{
    [Header("기본 정보")]
    public string eggName;        
    public PetGrade grade;          
    public Sprite eggSprite;       
    public int price;               

    [Header("부화 시간")]
    public float hatchTime;     
                                   

    [Header("펫 목록")]
    public PetData[] possiblePets; 
}