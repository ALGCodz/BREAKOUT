using UnityEngine;

public class DestroyAfterPlay : MonoBehaviour
{
    private ParticleSystem particleSystem;

    void Awake()
    {
        // Cache the ParticleSystem component
        particleSystem = GetComponent<ParticleSystem>();

    }

    void Update() { 
        // If the particle system has stopped playing, destroy the GameObject
        if (!particleSystem.IsAlive(true))
        {
            Destroy(gameObject);
        }
    }
}
