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

            // TODO:
            // 1. Play this animation through a server/client RPC, so all connected players see it.
            // 2. Do not allow an action animation to start while another one is still playing.
        }
    }
}
