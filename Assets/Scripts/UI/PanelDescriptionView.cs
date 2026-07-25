using System.Collections.Generic;
using Data;
using Events;
using Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Manager;

namespace UI.PanelDescription
{
    public class PanelDescriptionView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _descriptionText;

        [SerializeField] private Button _closeButton;

        [SerializeField] private Animator _animator;

        public Button CloseButton => _closeButton;

        private static readonly int ShowTrigger = Animator.StringToHash("Show");
        private static readonly int HideTrigger = Animator.StringToHash("Hide");

        public void SetTitle(string title) => _titleText.text = title;
        public void SetDescription(string description) => _descriptionText.text = description;

        //анимация появления, анимация исчезновения, анимация печатания подскаски
        //подсказка разная каждый раз

        public void Show()
        {
            if (_animator != null)
                _animator.SetTrigger(ShowTrigger);
            else
                gameObject.SetActive(true);
        }

        public void Hide()
        {
            if (_animator != null)
                _animator.SetTrigger(HideTrigger);
            else
                gameObject.SetActive(false);
        }

        public void PlayTypewriterAnimation(string text)
        {
            SetDescription(text);
            Debug.Log("Typewriter animation started (stub)");
        }
    }

}