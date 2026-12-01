using UnityEngine;

// Put on a Light (or on an empty object that has a Light inside it).
// Pulses like an alarm. Switch the object ON to start it (e.g. a Game Creator "Enable" when the servers blow),
// switch it OFF to stop it.
public class AlarmLight : MonoBehaviour
{
    public Light alarmLight;                    // leave empty to use the Light on this object (or a child)
    public Color color = new Color(1f, 0.05f, 0.05f);
    public float speed = 1.5f;                  // flashes per second
    public float minIntensity = 0f;
    public float maxIntensity = 8f;
    public bool smooth = true;                  // true = pulses softly, false = hard on / off flash

    [Header("Optional")]
    public Renderer bulb;                       // lamp mesh with an emissive material, it lights up with the alarm
    public float emissionStrength = 3f;
    public Transform spinner;                   // rotates like a beacon (put a Spot Light inside it)
    public float spinSpeed = 180f;              // degrees per second
    public AudioSource alarmSound;              // loops while the alarm is on

    Material bulbMaterial;

    void Awake()
    {
        if (alarmLight == null) alarmLight = GetComponent<Light>();
        if (alarmLight == null) alarmLight = GetComponentInChildren<Light>();
        if (bulb != null) bulbMaterial = bulb.material;   // own copy, so other objects with this material aren't affected
    }

    void OnEnable()
    {
        if (alarmSound != null)
        {
            alarmSound.loop = true;
            alarmSound.Play();
        }
    }

    void OnDisable()
    {
        SetLevel(0f);
        if (alarmSound != null) alarmSound.Stop();
    }

    void OnDestroy()
    {
        if (bulbMaterial != null) Destroy(bulbMaterial);
    }

    void Update()
    {
        // unscaled time: the alarm keeps going even if the game is paused for a cutscene
        float wave = Mathf.Sin(Time.unscaledTime * speed * Mathf.PI * 2f) * 0.5f + 0.5f;   // 0..1
        float level = smooth ? wave : (wave > 0.5f ? 1f : 0f);
        SetLevel(level);

        if (spinner != null) spinner.Rotate(0f, spinSpeed * Time.unscaledDeltaTime, 0f, Space.Self);
    }

    void SetLevel(float level)
    {
        if (alarmLight != null)
        {
            alarmLight.color = color;
            alarmLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, level);
        }

        if (bulbMaterial != null)
        {
            bulbMaterial.EnableKeyword("_EMISSION");
            bulbMaterial.SetColor("_EmissionColor", color * emissionStrength * level);
        }
    }
}
