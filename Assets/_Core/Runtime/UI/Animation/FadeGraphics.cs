using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace Toolkit
{
    [Serializable]
    [UnityEngine.Scripting.APIUpdating.MovedFrom(false, "Toolkit", "Assembly-CSharp")]
    public class FadeGraphics : Animation
    {
        [SerializeField] float start;
        [SerializeField] float end;
        [SerializeField] Graphic[] graphics;

        Sequence sequence;

        public override void Init()
        {
            if (sequence == null || !sequence.IsActive())
            {
                for (int i = 0; i < graphics.Length; i++)
                {
                    graphics[i].SetAlpha(start);
                }
            }
            else
            {
                sequence.Goto(0);
            }
        }

        public override void Play()
        {
            if (sequence == null || !sequence.IsActive())
            {
                sequence = DOTween.Sequence().SetAutoKill(false);
                for (int i = 0; i < graphics.Length; i++)
                {
                    sequence.Join(graphics[i].DOFade(end, duration));
                }
            }
            else
            {
                sequence.Restart();
            }
        }
    } 
}
