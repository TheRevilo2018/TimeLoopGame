using System;
using UnityEngine;

namespace GreenRock.TimeWarp.Common.UnityWrappers
{
    public interface IGameObject
    {
        public Transform Transform { get; }

        public void SetActive(bool active);
    }

    public class GameObjectWrapper
    {

    }
}