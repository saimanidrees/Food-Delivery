using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "HeroStats", menuName = "ScriptableObjects/HeroStats")]
public class HeroStats : ScriptableObject
{
    public string heroName = "Samba";
    public string description = "Good Gun";
    public string classRank = "E";
    public float sprintSpeed = 3;
    public float damage = 5;
    public float maxHealth = 50;
}
