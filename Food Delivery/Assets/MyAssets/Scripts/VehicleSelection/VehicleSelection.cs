using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VehicleSelection : MonoBehaviour
{
    [TitleGroup("Refs"), SerializeField] VehicleSelectionCard vehicleSelectionCardPrefab = null;
    [TitleGroup("Refs"), SerializeField] Transform vehicleSelectionCardsContentTrans = null;
    [TitleGroup("Refs"), SerializeField] GameObject panelObj = null;
    [TitleGroup("Refs"), SerializeField] Image vehicleImg = null;
    [TitleGroup("Refs"), SerializeField] GameObject buyBtnObj = null;
    [TitleGroup("Refs"), SerializeField] GameObject selectBtnObj = null;

    [TitleGroup("Debug"), SerializeField] List<VehicleSelectionCard> vehicleSelectionCardList = new();
    [TitleGroup("Debug"), SerializeField] VehicleSelectionCard currentVehicleSelectionCard = null;
    [TitleGroup("Debug"), SerializeField] int currentVehicleSelectedIndex = -1;

    bool IsVehicleUnlocked(int vehicleIndex) { return VehicleManager.Instance.GetVehicleUnlockStatus(vehicleIndex); }
    void IsVehicleUnlocked(int vehicleIndex, bool status) { VehicleManager.Instance.SetVehicleUnlockStatus(vehicleIndex, status); }
    int CurrentEquipedVehicleIndex { get => VehicleManager.Instance.CurrentEquipedVehicle; set => VehicleManager.Instance.CurrentEquipedVehicle = value; }

    public void UpdateItems(List<VehicleBase> vehiclebaseList)
    {
        int i = 0;
        foreach (var vehicleBase in vehiclebaseList)
        {
            int k = i;
            VehicleSelectionCard vehicleSelectionCard = Instantiate(vehicleSelectionCardPrefab, vehicleSelectionCardsContentTrans);

            vehicleSelectionCard.ItemIMG.sprite = vehicleBase.VehicleInfoSO.itemSprite;
            vehicleSelectionCard.VehicleNameTxt.text = vehicleBase.VehicleInfoSO.vehicleName;
            vehicleSelectionCard.VehicleSpeedTxt.text = "SPEED:" + vehicleBase.VehicleInfoSO.maxSpeed.ToString();
            vehicleSelectionCard.VehicleFuelEfficiencyTxt.text = vehicleBase.VehicleInfoSO.fuelEfficiency.ToString() + " CC";
            vehicleSelectionCard.VehiclePriceTxt.text = $"PRICE:\n <color=#00FE1C>{vehicleBase.VehicleInfoSO.price}</color>";
            vehicleSelectionCard.LockedIMGObj.SetActive(!IsVehicleUnlocked(k));
            vehicleSelectionCard.UnlockedIMGObj.SetActive(IsVehicleUnlocked(k));

            vehicleSelectionCard.Btn.onClick.AddListener(() => { ItemSelected(k); });
            vehicleSelectionCardList.Add(vehicleSelectionCard);
            i++;
        }
        ItemSelected(CurrentEquipedVehicleIndex);
        EquipVehicle();
    }
    void ItemSelected(int itemIndex)
    {
        if (currentVehicleSelectionCard)
        {
            if (vehicleSelectionCardList[itemIndex] == currentVehicleSelectionCard) return;

            currentVehicleSelectionCard.SelectedIMGObj.SetActive(false);
        }
        currentVehicleSelectedIndex = itemIndex;
        currentVehicleSelectionCard = vehicleSelectionCardList[itemIndex];

        currentVehicleSelectionCard.SelectedIMGObj.SetActive(true);
        currentVehicleSelectionCard = vehicleSelectionCardList[itemIndex];

        UpdateVehicleInfo();
    }
    void UpdateVehicleInfo()
    {
        vehicleImg.sprite = currentVehicleSelectionCard.ItemIMG.sprite;
        selectBtnObj.SetActive((CurrentEquipedVehicleIndex != currentVehicleSelectedIndex) && IsVehicleUnlocked(currentVehicleSelectedIndex));
        buyBtnObj.SetActive(!IsVehicleUnlocked(currentVehicleSelectedIndex));
    }
    public void EquipVehicle()
    {
        CurrentEquipedVehicleIndex = currentVehicleSelectedIndex;
        selectBtnObj.gameObject.SetActive(false);
        VehicleManager.Instance.SpawnVehicle(currentVehicleSelectedIndex);
    }
    public void BuyVehicle()
    {
        IsVehicleUnlocked(currentVehicleSelectedIndex, true);
        buyBtnObj.SetActive(false);
        selectBtnObj.SetActive(true);
    }
    public void Open()
    {
        panelObj.SetActive(true);
    }
    public void Close()
    {
        panelObj.SetActive(false);
    }
}
