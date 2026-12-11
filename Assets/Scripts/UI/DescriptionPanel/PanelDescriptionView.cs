using System.Collections.Generic;
using Data;
using Events;
using Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Manager;
using UI.Base;

namespace UI.PanelDescription
{
    public class PanelDescriptionView : BasePanelView
    {        
        [SerializeField] private TMP_Text _descriptionText; 

        [SerializeField] protected Button _closeButton;
        public Button CloseButton => _closeButton;             

        public void SetDescription(string description) 
        {
            if (_descriptionText != null)
                _descriptionText.text = description;
        }

        //анимация появления, анимация исчезновения, анимация печатания подскаски
        //подсказка разная каждый раз

        public override void PlayTypewriterAnimation(string text)
        {
            SetDescription(text);
            Debug.Log("Typewriter animation started (stub)");
        }
    }

}