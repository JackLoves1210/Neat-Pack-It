using DG.Tweening;
using System;
using UnityEngine;

namespace Toolkit
{
    [Serializable]
    [UnityEngine.Scripting.APIUpdating.MovedFrom(false, "Toolkit", "Assembly-CSharp")]
    public class FadeCanvasGroup : Animation
    {
        [SerializeField] float start = 1;
        [SerializeField] float end = 0;
        [SerializeField] CanvasGroup group;

        Tween tween;

        public override void Init()
        {
            if (tween == null || !tween.IsActive())
            {
                group.alpha = start;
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
                tween = group.DOFade(end, duration).SetAutoKill(false);
            }
            else
            {
                tween.Restart();
            }
        }
    }
}
