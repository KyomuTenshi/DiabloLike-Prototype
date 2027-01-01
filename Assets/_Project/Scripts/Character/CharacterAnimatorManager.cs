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
            if (!character.IsOwner)
                return;

            // Animator.Play would snap to the animation instantly, cross fading blends into it.
            character.animator.CrossFade(animationName, crossFadeTime);

            // Play the animation on the other connected clients as well.
            character.characterNetworkManager.PlayTargetActionAnimationServerRpc(animationName, crossFadeTime);
        }
    }
}
