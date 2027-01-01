using UnityEngine;

namespace DiabloLike.Gameplay
{
    public class CharacterAnimatorManager : MonoBehaviour
    {
        private CharacterManager character;

        protected virtual void Awake()
        {
            character = GetComponent<CharacterManager>();
        }

        public void PlayTargetActionAnimation(string animationName, float crossFadeTime)
        {
            // Animator.Play would snap to the animation instantly, cross fading blends into it.
            character.animator.CrossFade(animationName, crossFadeTime);
        }
    }
}
