using System.Collections;
using UnityEngine;

public class BoatWaterEffect : MonoBehaviour
{
    public float Speed = 2f;
    public float ShrinkSpeed = 0.5f;
    public Transform referenceObject;

    void Start()
    {
        StartCoroutine(DestroyBoatEffect());
    }

    void Update()
    {
        if (referenceObject == null) return;

        // Movimento
        Vector3 moveDirection = -referenceObject.forward;
        transform.position += moveDirection * Speed * Time.deltaTime;

        // Redução gradual de escala
        float newScale = Mathf.Max(0f, transform.localScale.x - ShrinkSpeed * Time.deltaTime);
        transform.localScale = Vector3.one * newScale;
    }

    IEnumerator DestroyBoatEffect()
    {
        yield return new WaitForSeconds(2f);
        Destroy(gameObject);
    }
}
