namespace Quantum
{
    using Photon.Deterministic;

    public unsafe class MovementSystem : SystemMainThreadFilter<MovementSystem.Filter>, ISignalOnPlayerAdded
    {
        public void OnPlayerAdded(Frame f, PlayerRef player, bool firstTime)
        {
            var runtimePlayer = f.GetPlayerData(player);
            var entety = f.Create(runtimePlayer.PlayerAvatar);

            var link = new PlayerLink()
            {
                Player = player
            };

            f.Add(entety, link);

            if (f.Unsafe.TryGetPointer<Transform3D>(entety, out var transform))
            {
                transform->Position = new FPVector3((int)player*2,2,2);
            }
        }

        public override void Update(Frame frame, ref Filter filter)
        {
            filter.KCC->Move(frame, filter.Entity, FPVector3.Up);
        }

        public struct Filter
        {
            public EntityRef Entity;
            public Transform3D* Transform;
            public CharacterController3D* KCC;
            public PlayerLink* Link;
        }
    }
}
