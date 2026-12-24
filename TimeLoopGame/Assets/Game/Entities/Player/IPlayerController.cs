using UnityEngine;

namespace GreenRock.TimeWarp.Entities.Player
{
    public interface IPlayerController
    {
        IHeadController Head { get; }
        IHandController RightHand { get; }
        IHandController LeftHand { get; }
    }

    public interface IHeadController
    {
        Transform Transform { get; }

        void NotifyDamage(float remainingHealthPercent);
        void NotifyDestruction();
    }

    public interface IHandController
    {
        Transform Transform { get; }

        void NotifyDamage(float remainingHealthPercent);
        void NotifyDestruction();

        public IBoolButton Primary { get; }
        public IBoolButton Secondary { get; }
        public IFloatButton Grip { get; }
        public IFloatButton Trigger { get; }
    }

    public interface IBoolButton
    {
        bool IsPressed { get; }

        bool WasPressedThisFrame();
        bool WasReleasedThisFrame();
    }

    public interface IFloatButton
    {
        bool IsPressed { get; }
        float PressValue { get; }

        bool WasPressedThisFrame();
        bool WasReleasedThisFrame();
    }
}
