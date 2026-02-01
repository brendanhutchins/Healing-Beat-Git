using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationTest : MonoBehaviour
{
    public Animator animator;
    public Animation pulse2;

    public void pulse()
    {
        animator.SetTrigger("pulse");
    }

    
}
