using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "VehicleInfo", menuName = "ScriptableObjects/VehicleInfo")]

public class VehicleInfoSO : ScriptableObject
{
    public Sprite itemSprite;
    public string vehicleName = "";
    public int breakForce = 3000;
    public int steerAngle = 30;
    public int minSteerAngle = 30;
    public int idleMotorForce = 5000;
    public int forceAtTopSpeed = 3000;
    public int maxSpeed = 180;
    public int price = 180;
    public int fuelEfficiency = 50;
}
