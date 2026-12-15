using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GemKingdom
{
    /// <summary>
    /// Makes a button feel physical: it squishes down while pressed and springs back with a
    /// little bounce when released. It also announces every click, so the SoundManager can
    /// play a "click" sound without every button needing to know about sound.
    ///
    /// IPointerDownHandler and friends are Unity "interfaces": by promising to have these
    /// methods, Unity's EventSystem knows to call them when the pointer touches this object.
    /// </summary>
    [RequireComponent(typeof(UiSpring))]
    public class ButtonJuice : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        /// <summary>Raised whenever ANY juicy button is clicked.</summary>
        public static event Action Clicked;

        const float PressedScale = 0.9f;

        UiSpring spring;

        void Awake()
        {
            spring = GetComponent<UiSpring>();
            var button = GetComponent<Button>();
            if (button != null)
                button.onClick.AddListener(() => Clicked?.Invoke());
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            spring.Target = PressedScale;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            spring.Target = 1f;
            spring.Kick(4f); // release with a little extra "boing"
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            spring.Target = 1f;
        }
    }
}
