using UnityEngine;

public class test : MonoBehaviour
{
    private Animator animator;
    private bool IsWalking = false;
    private bool IsRunning = false;

    void Start()
    {
        animator = GetComponent<Animator>();

        if (animator == null)
        {
            Debug.LogError("Animator is missing on this GameObject!");
            return;
        }

        // Alleen proberen als animator beschikbaar is
        AnimationClip[] clips = animator.runtimeAnimatorController.animationClips;

        foreach (AnimationClip clip in clips)
        {
            clip.wrapMode = WrapMode.Loop;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W)) // toggle lopen
        {

                // stop lopen
                animator.SetTrigger("walk");
                Debug.Log("popop");
            
        }

        if (Input.GetKeyDown(KeyCode.Q)) // toggle rennen
        {

            animator.SetTrigger("idle");
            Debug.Log("popop");
        }

        if (Input.GetKeyDown(KeyCode.E)) // alles stoppen
        {

            animator.SetTrigger("running");
            Debug.Log("popop");
        }
    }
}
