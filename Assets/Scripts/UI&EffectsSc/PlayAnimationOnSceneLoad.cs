using UnityEngine;
using UnityEngine.SceneManagement;



public class PlayAnimationOnSceneLoad : MonoBehaviour
{
    // Reference to Animator component
    [SerializeField] private Animator animator;

    // Name of the animation state to play
    [SerializeField] private string animationStateName = "StartAnimation";

    private void Awake()
    {
        // Ensure animator is assigned
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        if (animator == null)
        {
            Debug.LogError("Animator not found! Please assign an Animator component.");
        }

        // Subscribe to sceneLoaded event
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        // Unsubscribe to prevent memory leaks
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Called when a new scene is loaded
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (animator != null && !string.IsNullOrEmpty(animationStateName))
        {
            // Play the specified animation state from the beginning
            animator.Play(animationStateName, 0, 0f);
        }
    }
}


