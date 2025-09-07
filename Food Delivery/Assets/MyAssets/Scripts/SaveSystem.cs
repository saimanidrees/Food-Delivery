using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public static class SaveSystem
{
    #region <================PrefsVariables=====================>
    public static int CurrentEquipedVehicle { get { return PlayerPrefs.GetInt("CurrentEquipedVehicleIndex", 0); } set { PlayerPrefs.SetInt("CurrentEquipedVehicleIndex", value); } }
    public static bool IsTutorialCompleted
    {
        get { return PlayerPrefs.GetInt("TutorialCompleted", 0) == 1; }
        set { PlayerPrefs.SetInt("TutorialCompleted", value ? 1 : 0); }
    }
    public static int CurrentWeatherType
    {
        get { return PlayerPrefs.GetInt("CurrentWeatherType", 0); }
        set { PlayerPrefs.SetInt("CurrentWeatherType", value); }
    }
    public static int CurrentModeType
    {
        get { return PlayerPrefs.GetInt("CurrentModeType", 0); }
        set { PlayerPrefs.SetInt("CurrentModeType", value); }
    }
    public static int RemoteModeValue
    {
        get { return PlayerPrefs.GetInt(nameof(RemoteModeValue), 0); }
        set { PlayerPrefs.SetInt(nameof(RemoteModeValue), value); }
    }
    public static int RemoteLevelSequenceValue
    {
        get { return PlayerPrefs.GetInt(nameof(RemoteLevelSequenceValue), 0); }
        set { PlayerPrefs.SetInt(nameof(RemoteLevelSequenceValue), value); }
    }
    public static int RemotePowerUpsValue
    {
        get { return PlayerPrefs.GetInt(nameof(RemotePowerUpsValue), 0); }
        set { PlayerPrefs.SetInt(nameof(RemotePowerUpsValue), value); }
    }
    public static string CurrentShuffledLevelString
    {
        get { return PlayerPrefs.GetString(nameof(CurrentShuffledLevelString), ""); }
        set { PlayerPrefs.SetString(nameof(CurrentShuffledLevelString), value); }
    }
    public static int CurrentSelectedLevel
    {
        get { return PlayerPrefs.GetInt($"Mode{CurrentModeType}CurrentSelectedLevel", 0); }
        set { PlayerPrefs.SetInt($"Mode{CurrentModeType}CurrentSelectedLevel", value); }
    }
    public static bool IsRewardedLevel
    {
        get { return PlayerPrefs.GetInt("IsRewardedLevel", 0) == 1; }
        set { PlayerPrefs.SetInt("IsRewardedLevel", value ? 1 : 0); }
    }

    public static int CurrentPetTypeSelected
    {
        get { return PlayerPrefs.GetInt("CurrentPetTypeSelected", 0); }
        set { PlayerPrefs.SetInt("CurrentPetTypeSelected", value); }
    }
    public static int CurrentSelectedWeaponType
    {
        get { return PlayerPrefs.GetInt("CurrentSelectedWeaponType", 0); }
        set { PlayerPrefs.SetInt("CurrentSelectedWeaponType", value); }
    }
    public static int CurrentSelectedGunType
    {
        get { return PlayerPrefs.GetInt("CurrentSelectedWeaponName", 0); }
        set { PlayerPrefs.SetInt("CurrentSelectedWeaponName", value); }
    }
    public static int CurrentSelectedWeaponName
    {
        get { return PlayerPrefs.GetInt("CurrentSelectedWeaponName", 0); }
        set { PlayerPrefs.SetInt("CurrentSelectedWeaponName", value); }
    }
    public static int CurrentHeroCostumeType
    {
        get { return PlayerPrefs.GetInt("CurrentPetType", 0); }
        set { PlayerPrefs.SetInt("CurrentPetType", value); }
    }
    public static bool RemoveAdsPermanent
    {
        set
        {
            PlayerPrefs.SetInt("RemoveAdsPermanent", value ? 1 : 0);
        }
        get
        {
            return PlayerPrefs.GetInt("RemoveAdsPermanent", 0) == 1;
        }
    }
    public static bool UnlockEverything
    {
        set
        {
            PlayerPrefs.SetInt("UnlockEverything", value ? 1 : 0);
        }
        get
        {
            return PlayerPrefs.GetInt("UnlockEverything", 0) == 1;
        }
    }
    #endregion

    public static bool GetVehicleUnlockStatus(int vehicleIndex)
    {
        return PlayerPrefs.GetInt("VehicleUnlock" + vehicleIndex, 1) == 1;
    }
    public static void SetVehicleUnlockStatus(int vehicleIndex, bool status)
    {
        PlayerPrefs.SetInt("VehicleUnlock" + vehicleIndex, status ? 1 : 0);
    }
    public static int GetTotalLevelUnlockedStatus(int modeTypeIndex)
    {
        return PlayerPrefs.GetInt("ModeType" + modeTypeIndex + "LevelUnlocked", 1);
    }
    public static void SetTotalLevelUnlockedStatus(int modeTypeIndex, int totalLevel)
    {
        PlayerPrefs.SetInt("ModeType" + modeTypeIndex + "LevelUnlocked", totalLevel);
    }
    public static int TotalCoins
    {
        get
        {
            return PlayerPrefs.GetInt("TotalCoins", 0);
        }
        set
        {
            PlayerPrefs.SetInt("TotalCoins", value);
        }
    }
    public static bool ApplicationOpenedFirstTime
    {
        get
        {
            return PlayerPrefs.GetInt("ApplicationOpenedFirstTime", 0) == 1;
        }
        set
        {
            PlayerPrefs.SetInt("ApplicationOpenedFirstTime", value ? 1 : 0);
        }
    }
    public static bool GetIsWeaponUnLocked(int weaponIndex)
    {
        return PlayerPrefs.GetInt($"WeaponUnLocked" + weaponIndex, 0) == 1;
    }
    public static void SetIsWeaponUnLocked(int weaponIndex, bool value)
    {
        PlayerPrefs.SetInt($"WeaponUnLocked" + weaponIndex, value ? 1 : 0);
    }
    //public static bool GetIsGunTypeLocked(int gunTypeIndex)
    //{
    //    return PlayerPrefs.GetInt($"GunTypeLocked" + gunTypeIndex, 1) == 1;
    //}
    //public static void SetIsGunTypeLocked(int gunTypeIndex, bool value)
    //{
    //    PlayerPrefs.SetInt($"GunTypeLocked" + gunTypeIndex, value ? 1 : 0);
    //}
    public static bool GetIsCostumeTypeLocked(int costumeTypeIndex)
    {
        return PlayerPrefs.GetInt($"Costume{costumeTypeIndex}Locked", 1) == 1;
    }
    public static void SetIsCostumeTypeLocked(int costumeTypeIndex, bool value)
    {
        PlayerPrefs.SetInt($"Costume{costumeTypeIndex}Locked", value ? 1 : 0);
    }
    public static bool GetIsPetTypeLocked(int petTypeIndex)
    {
        return PlayerPrefs.GetInt($"Pet{petTypeIndex}Locked", 1) == 1;
    }
    public static void SetIsPetTypeLocked(int petTypeIndex, bool value)
    {
        PlayerPrefs.SetInt($"Pet{petTypeIndex}Locked", value ? 1 : 0);
    }



}
