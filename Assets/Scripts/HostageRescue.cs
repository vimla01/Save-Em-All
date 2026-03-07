using UnityEngine;

public class HostageRescue : MonoBehaviour
{
    private Animator animator;
    private HostageFollow follow;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        follow = GetComponent<HostageFollow>();
    }

    public void RescueHostage()
    {
        if (animator != null)
            animator.SetBool("isRescued", true);

        if (follow != null)
            follow.EnableFollow();
    }
}