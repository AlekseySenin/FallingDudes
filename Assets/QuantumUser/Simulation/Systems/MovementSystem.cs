namespace Quantum
{
    using Photon.Deterministic;

    public unsafe class MovementSystem : SystemMainThreadFilter<MovementSystem.Filter>
    {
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
