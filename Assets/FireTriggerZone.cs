using UnityEngine;

public class FireTriggerZone : MonoBehaviour
{
    [Header("Effets")]
    public ParticleSystem fire;
    public ParticleSystem smoke;

    [Header("Lumière")]
    public Light fireLight;
    public float minLightIntensity = 2f;
    public float maxLightIntensity = 5f;

    [Header("Son")]
    public AudioSource fireSound;

    private bool hasStarted = false;

    void Start()
    {
       
        if (fireLight != null)
            fireLight.enabled = false;

        
        if (fireSound != null)
            fireSound.Stop();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasStarted)
        {
            
            if (fire != null) fire.Play();
            if (smoke != null) smoke.Play();

            
            if (fireLight != null)
                fireLight.enabled = true;

            
            if (fireSound != null)
                fireSound.Play();

            
            hasStarted = true;

            
            Collider col = GetComponent<Collider>();
            if (col != null)
                col.enabled = false;
        }
    }

    void Update()
    {
       
        if (fireLight != null && fireLight.enabled)
        {
            fireLight.intensity = Random.Range(minLightIntensity, maxLightIntensity);
        }
    }
}