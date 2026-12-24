using System.Collections.Generic;
using System;
using UnityEngine;

namespace GreenRock.TimeWarp.Entities.Player
{
    public class RecordedPlayer : MonoBehaviour, IXRRecordPlayer, IPlayerController
    {
        private const float PRESS_THRESHOLD = 0.1f;

        public Transform head, rightHand, leftHand;
        public XRInputDeviceButtonRecorded rightSelect, rightActivate, leftSelect, leftActivate;

        private HeadPlayer headplayer;
        private HandPlayer right, left;

        private bool running;
        private IReadOnlyList<XRFrame> frameList;
        private int frameIndex = 0;

        public IHeadController Head => throw new NotImplementedException();

        public IHandController RightHand => throw new NotImplementedException();

        public IHandController LeftHand => throw new NotImplementedException();

        public void SetFrameList(IReadOnlyList<XRFrame> frameList)
        {
            if (running) throw new InvalidOperationException("Cannot change the script while it's running");

            this.frameList = frameList;
        }

        public void PlayRecording()
        {
            running = true;
        }

        public void PauseRecording()
        {
            running = false;
        }

        public void ResetRecording()
        {
            frameIndex = 0;
        }

        private void Start()
        {
            headplayer = new HeadPlayer(head);
            right = new HandPlayer(rightHand);
            left = new HandPlayer(leftHand);
        }

        private void FixedUpdate()
        {
            if (running)
            {
                if (frameIndex < frameList.Count)
                {
                    setFrame(frameList[frameIndex]);
                    frameIndex++;
                }
                else
                {
                    PauseRecording();
                }
            }
        }

        private void setFrame(XRFrame frame)
        {
            head.SetPositionAndRotation(frame.Head.position, frame.Head.rotation);
            right.SetHandFrame(frame.RightHand);
            left.SetHandFrame(frame.LeftHand);
        }

        private class HeadPlayer : IHeadController
        {
            public HeadPlayer(Transform transform)
            {
                Transform = transform;
            }

            public Transform Transform { get; }

            public void NotifyDamage(float remainingHealthPercent)
            {
                Debug.Log($"head damaged: {remainingHealthPercent}%");
            }

            public void NotifyDestruction()
            {
                Debug.Log("head destroyed");
            }
        }


        private class HandPlayer : IHandController
        {
            public HandPlayer(Transform transform)
            {
                Transform = transform;
                grip = new FloatButton();
                trigger = new FloatButton();
            }

            public Transform Transform { get; }

            public IBoolButton Primary => throw new NotImplementedException();

            public IBoolButton Secondary => throw new NotImplementedException();

            private FloatButton grip;
            public IFloatButton Grip => grip;

            private FloatButton trigger;
            public IFloatButton Trigger => trigger;

            public void NotifyDamage(float remainingHealthPercent)
            {
                Debug.Log($"hand damaged: {remainingHealthPercent}%");
            }

            public void NotifyDestruction()
            {
                Debug.Log("hand destroyed");
            }

            public void SetHandFrame(HandFrame frame)
            {
                grip.SetValue(frame.IsSelecting ? 1 : 0);
                trigger.SetValue(frame.IsActivating ? 1 : 0);
                Transform.SetPositionAndRotation(frame.Pose.position, frame.Pose.rotation);
            }
        }

        private class FloatButton : IFloatButton
        {
            bool previous = false;

            public bool IsPressed { get; private set; }
            public float PressValue { get; private set; }

            public void SetValue(float value)
            {
                previous = IsPressed;
                IsPressed = value > PRESS_THRESHOLD;
                PressValue = value;
            }

            public bool WasPressedThisFrame()
            {
                return !previous && IsPressed;
            }

            public bool WasReleasedThisFrame()
            {
                return previous && !IsPressed;
            }
        }
    }

    public interface IXRRecordPlayer
    {
        void SetFrameList(IReadOnlyList<XRFrame> frameList);
        void PlayRecording();
        void PauseRecording();
        void ResetRecording();
    }
}