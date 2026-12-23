using System;
using UnityEngine;

namespace GreenRock.TimeWarp
{
    public class DestructableBehaviour : MonoBehaviour
    {
        Destructable destructable;
        void Start()
        {
            destructable = new Destructable(500);
            destructable.Destroyed += Destructable_Destroyed;
        }

        private void Destructable_Destroyed(object sender, EventArgs e)
        {
            Destroy(gameObject);
        }

        private void FixedUpdate()
        {
            destructable.Damage(1);
        }
    }


    public class Destructable
    {
        public Destructable(int maxStructure)
        {
            MaxStructure = maxStructure;
            Structure = MaxStructure;
        }

        public int Structure { get; private set; }
        public int MaxStructure { get; private set; }
        public bool IsDestroyed { get; private set; } = false;

        public event EventHandler Destroyed;

        public void Damage(int damage)
        {
            Structure -= damage;
            if (Structure <= 0 && !IsDestroyed)
            {
                IsDestroyed = true;
                Destroyed?.Invoke(this, EventArgs.Empty);
            }
        }

    }
}
