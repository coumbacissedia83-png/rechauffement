using UnityEngine;

public class DustTrigger : MonoBehaviour
{
    public ParticleSystem dustParticles; // Référence à ton Particle System
    public float delay = 30f;            // Délai en secondes

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= delay && !dustParticles.isPlaying)
        {
            dustParticles.Play(); // Lance la poussière
        }
    }
}