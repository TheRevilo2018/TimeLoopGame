using UnityEngine;
using UnityEngine.PlayerLoop;

namespace GreenRock.TimeWarp.Common.UnityWrappers
{
    public interface IMonoBehaviour
    {
        public Transform Transform { get; }
        public bool IsActiveAndEnabled { get; }

        public IGameObject GameObject { get; }
    }


    public class MonoBehaviorWrapper<T> : MonoBehaviour where T : ScriptBase
    {
        protected MonoBehaviorWrapper(T script)
        {
            Script = script;
        }

        public T Script { get; }

        private void Start()
        {
            Script.Start();
        }

        private void Update()
        {
            Script.Update();
        }

        private void FixedUpdate()
        {
            Script.FixedUpdate();
        }
    }

    public class ScriptBase
    {
        public virtual void Start()
        {

        }

        public virtual void Update()
        {

        }

        public virtual void FixedUpdate()
        {

        }
    }
}