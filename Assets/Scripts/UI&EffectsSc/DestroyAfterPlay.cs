using UnityEngine;

public class DestroyAfterPlay : MonoBehaviour
{
    //This script Destroys the particle system after it has finished playing, so that it doesn't stay in the scene and take up memory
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
