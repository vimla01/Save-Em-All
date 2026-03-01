using UnityEngine;

public class HostageRescue : MonoBehaviour
{
    private Animator animator;
    private HostageFollow follow;

    void Start()
    {
        animator = GetComponent<Animator>();
        follow = GetComponent<HostageFollow>();
    }

    public void RescueHostage()
    {
        animator.SetBool("isRescued", true);
        follow.EnableFollow();
    }
}