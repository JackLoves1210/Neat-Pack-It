using DG.Tweening;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Toolkit
{
    [Serializable]
    [UnityEngine.Scripting.APIUpdating.MovedFrom(false, "Toolkit", "Assembly-CSharp")]
    public class FadeColorAlpha : Animation
    {
        [SerializeField] float start;
        [SerializeField] float end;
        [SerializeField] TMP_Text text; 

        Tween tween;

        // Giống FadeCanvasGroup: giữ tween (không auto kill) để lần sau Restart lại từ alpha "start".
        // Bản cũ SetAutoKill(true): chạy xong bị hủy, lần sau tạo tween mới từ alpha hiện tại (đã = end)
        // -> không còn mờ dần, và ở closeAnimator thì chữ giữ alpha 0 cho lần mở popup kế tiếp.
        public override void Init()
        {
            if (text == null)
            {
                return;
            }

            if (tween == null || !tween.IsActive())
            {
                SetAlpha(start);
            }
            else
            {
                tween.Goto(0);
            }
        }

        public override void Play()
        {
            if (text == null)
            {
                return;
            }

            if (tween == null || !tween.IsActive())
            {
                SetAlpha(start);
                tween = text.DOFade(end, duration).SetAutoKill(false).SetLink(text.gameObject);
            }
            else
            {
                tween.Restart();
            }
        }

        void SetAlpha(float alpha)
        {
            Color color = text.color;
            color.a = alpha;
            text.color = color;
        }
    }
}