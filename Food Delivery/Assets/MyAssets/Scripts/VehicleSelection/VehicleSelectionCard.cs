using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VehicleSelectionCard : MonoBehaviour
{
    [TitleGroup("Refs"), SerializeField] Button btn;
    [TitleGroup("Refs"), SerializeField] Image itemImg;
    [TitleGroup("Refs"), SerializeField] Text vehicleNameTxt;
    [TitleGroup("Refs"), SerializeField] Text vehicleSpeedTxt;
    [TitleGroup("Refs"), SerializeField] Text vehicleFuelEfficiencyTxt;
    [TitleGroup("Refs"), SerializeField] Text vehiclePriceTxt;
    [TitleGroup("Refs"), SerializeField] GameObject unlockIMGObj;
    [TitleGroup("Refs"), SerializeField] GameObject lockedIMGObj;
    [TitleGroup("Refs"), SerializeField] GameObject selectedIMGObj;

    public Button Btn => btn;
    public Image ItemIMG => itemImg;
    public Text VehicleNameTxt => vehicleNameTxt;
    public Text VehicleSpeedTxt => vehicleSpeedTxt;
    public Text VehicleFuelEfficiencyTxt => vehicleFuelEfficiencyTxt;
    public Text VehiclePriceTxt => vehiclePriceTxt;
    public GameObject UnlockedIMGObj => unlockIMGObj;
    public GameObject LockedIMGObj => lockedIMGObj;
    public GameObject SelectedIMGObj => selectedIMGObj;
}
