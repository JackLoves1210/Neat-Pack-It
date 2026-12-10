using System;
using UnityEngine;

namespace Toolkit
{
    [Serializable]
    [UnityEngine.Scripting.APIUpdating.MovedFrom(false, "Toolkit", "Assembly-CSharp")]
    public abstract class Animation
    {
        [SerializeField] protected float duration = 0.5f;
        public float Duration => duration;
        public virtual void Init() { }
        public virtual void Play() { }
    }
}
