using UnityEngine;

public class EndOfAnimationScript : MonoBehaviour
{
    [SerializeField] public GreenBossSplineWalker greenBossSplineWalker;
    void AnimationEnd()
    {
        greenBossSplineWalker.AnimationEnd();
    }
    void AttackFrame()
    {
        greenBossSplineWalker.AttackFrame();
    }
}
