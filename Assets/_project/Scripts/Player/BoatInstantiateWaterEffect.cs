using UnityEngine;

public class BoatInstantiateWaterEffect : MonoBehaviour
{
    public GameObject boatWaterEffectPrefab;
    void Update()
    {
        if(boatWaterEffectPrefab != null){
            Instantiate(boatWaterEffectPrefab, transform.position, Quaternion.identity);
        }
    }
}
