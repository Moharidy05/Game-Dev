using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LanternLight : MonoBehaviour
{
    [SerializeField] Light lanternLight;
    [SerializeField] float normalIntensity = 3f;
    [SerializeField] float normalRange = 10f;
    [SerializeField] float stealthIntensity = 0.8f;
    [SerializeField] float stealthRange = 4.5f;
    [SerializeField] float flareIntensity = 8f;
    [SerializeField] float flareRange = 18f;
    [SerializeField] float flareDuration = 1.5f;
    [SerializeField] float fadeSpeed = 6f;

    float flareTimer = 0f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            flareTimer = flareDuration;
        }

        float targetIntensity = normalIntensity;
        float targetRange = normalRange;

        if (flareTimer > 0f)
        {
            flareTimer -= Time.deltaTime;
            targetIntensity = flareIntensity;
            targetRange = flareRange;
        }
        else if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
        {
            targetIntensity = stealthIntensity;
            targetRange = stealthRange;
        }

        lanternLight.intensity = Mathf.Lerp(lanternLight.intensity, targetIntensity, Time.deltaTime * fadeSpeed);
        lanternLight.range = Mathf.Lerp(lanternLight.range, targetRange, Time.deltaTime * fadeSpeed);
    }
}