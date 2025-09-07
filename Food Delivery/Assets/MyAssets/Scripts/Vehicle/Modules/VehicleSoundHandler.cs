using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VehicleSoundHandler : GroundVehicleModuleBase
{
    [Header("<========References========>")]
    public AudioSource carEngineStartAudioSource = null;
    public AudioSource carEngineAudioSource = null;
    public AudioSource tyreScreechAudioSource = null;
    public AudioSource nOSAudioSource = null;
    [Header("<========EngineSound========>")]
    [SerializeField] float engineLowPitch = 0.8f;
    [SerializeField] float engineHighPitchSound = 2;
    [SerializeField] float enginelowVolumne = 0.5f;
    [SerializeField] float engineMaxVolume = 1;

    [Header("<========TyreSkit========>")]
    [SerializeField] float tireSkitLowPitch = 0.8f;
    [SerializeField] float tireSkitMaxPitch = 1;
    [SerializeField] float tireSkitLowVolume = 0.6f;
    [SerializeField] float tireSkitMaxVolume = 1;

    [Header("<========Debug/Testing========>")]
    [SerializeField] VehicleBase vehicleBase = null;
    public int MaxSpeed => vehicleBase.VehicleInfoSO.maxSpeed;

    public override void Awake()
    {
        base.Awake();
    }
    public override void UpdateReferences()
    {
        VehicleModuleType = VehicleModuleType.SoundHandler;
        vehicleBase = GetComponent<VehicleBase>();

        base.UpdateReferences();
    }

    public override void SetForDrive(bool value)
    {
        if (isInitialize)
        {
            if (value)
            {
                carEngineStartAudioSource.Play();
                carEngineAudioSource.Play();
            }
            else
            {
                carEngineAudioSource.Stop();
            }
        }

        base.SetForDrive(value);
    }

    public override IEnumerator Initialize()
    {
        yield return StartCoroutine(base.Initialize());
    }
    public void SetTyreScreechAudioSource(bool state, float slipValue)
    {
        float slipValuePercent = Mathf.Clamp01(slipValue / 1);
        tyreScreechAudioSource.pitch = Mathf.Lerp(tireSkitLowPitch, tireSkitMaxPitch, slipValuePercent * Time.deltaTime);
        tyreScreechAudioSource.volume = Mathf.Lerp(tireSkitLowVolume, tireSkitMaxVolume, slipValuePercent * Time.deltaTime);
        if (state && !tyreScreechAudioSource.isPlaying)
        {

            tyreScreechAudioSource.Play();
        }
        else if (!state && tyreScreechAudioSource.isPlaying)
        {
            tyreScreechAudioSource.Stop();
        }
    }
    private void FixedUpdate()
    {
        SetEngineSound();
    }
    public void SetEngineSound()
    {
        float speed = vehicleBase.CurrentSpeed;

        float speedPercent = Mathf.Clamp01(speed / MaxSpeed);

        // Adjust pitch
        carEngineAudioSource.pitch = Mathf.Lerp(engineLowPitch, engineHighPitchSound, speedPercent);

        // Optional: Adjust volume too
        carEngineAudioSource.volume = Mathf.Lerp(enginelowVolumne, engineMaxVolume, speedPercent);
    }
    public void SetNOS(bool state)
    {
        if (nOSAudioSource.isPlaying != state)
        {
            if (state)
            {
                nOSAudioSource.Play();
            }
            else
            {
                nOSAudioSource.Stop();
            }
        }
    }
    public override void OnEnable()
    {
        base.OnEnable();
    }
    public override void OnDisable()
    {
        base.OnDisable();
    }
}
