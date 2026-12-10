using UnityEngine;

namespace GreenRock.TimeWarp.Common.Recordable
{
    public class WorldTimer : MonoBehaviour
    {
        /// <summary>
        /// Reports if the world timmer is running.
        /// </summary>
        public bool Running { get; private set; }

        /// <summary>
        /// Reports the number of fixed-time frames since t=0.
        /// </summary>
        public int FixedFrames { get; private set; }

        /// <summary>
        /// Reports the number of visual frames since the timer was started.
        /// Warning: This is not the number of frames since t=0.
        /// </summary>
        public int Frames { get; private set; }

        /// <summary>
        /// Reports the amount of time since t=0 in seconds.
        /// </summary>
        public float Elapsed { get; private set; }

        private void Update()
        {
            if (Running)
            {
                Frames++;
                Elapsed += Time.deltaTime;
            }
        }

        private void FixedUpdate()
        {
            if (Running)
            {
                FixedFrames++;
            }
        }

        public void StartTime()
        {
            Running = true;
        }

        public void StartTime(float time)
        {
            Elapsed = time;
            FixedFrames = GetFramesFromTime(time);
            StartTime();
        }

        public void StartTime(int frames)
        {
            FixedFrames = frames;
            Elapsed = GetTimeFromFrames(frames);
            StartTime();
        }

        public void RestartTime()
        {
            ResetTime();
            StartTime();
        }

        public void ResetTime()
        {
            FixedFrames = 0;
            Frames = 0;
            Elapsed = 0;
        }

        public void StopTime()
        {
            Running = false;
        }

        public int GetFramesFromTime(float time)
        {
            return (int)(time / Time.fixedDeltaTime);
        }

        public float GetTimeFromFrames(int frames)
        {
            return frames * Time.fixedDeltaTime;
        }
    }
}