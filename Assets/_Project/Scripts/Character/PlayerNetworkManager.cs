namespace DiabloLike.Gameplay
{
    public class PlayerNetworkManager : CharacterNetworkManager
    {
        private PlayerManager player;

        protected override void Awake()
        {
            base.Awake();

            player = GetComponent<PlayerManager>();
        }
    }
}
