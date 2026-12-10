using DG.Tweening;
using System;
using UnityEngine;

namespace Toolkit
{
    [Serializable]
    [UnityEngine.Scripting.APIUpdating.MovedFrom(false, "Toolkit", "Assembly-CSharp")]
    public class ScaleTransform : Animation
    {
        [SerializeField] Vector3 start;
        [SerializeField] Vector3 end = Vector3.one;
        [SerializeField] Ease ease = Ease.OutBack;
        [SerializeField] Transform transform;

        Tween tween;

        public override void Init()
        {
            if (tween == null || !tween.IsActive())
            {
                transform.localScale = start;
            }
            else
            {
                tween.Goto(0);
            }
        }

        public override void Play()
        {
            if (tween == null || !tween.IsActive())
            {
                tween = transform.DOScale(end, duration).SetEase(ease).SetAutoKill(false);
            }
            else
            {
                tween.Restart();
            }
        }
    } 
}
