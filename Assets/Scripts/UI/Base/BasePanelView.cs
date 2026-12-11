using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace UI.Base
{
    public abstract class BasePanelView : MonoBehaviour
    {
        [SerializeField] protected TMP_Text _titleText;
        [SerializeField] protected Animator _animator;

        [SerializeField] protected Button _closeButton;

        public Button CloseButton => _closeButton;

        protected static readonly int ShowTrigger = Animator.StringToHash("Show");
        protected static readonly int HideTrigger = Animator.StringToHash("Hide");

        public void SetTitle(string title) => _titleText.text = title;

        public virtual void Show()
        {
            if (_animator != null && _animator.runtimeAnimatorController != null)
                _animator.SetTrigger(ShowTrigger);
            else
                gameObject.SetActive(true);
        }

        public virtual void Hide()
        {
            if (_animator != null && _animator.runtimeAnimatorController != null)
                _animator.SetTrigger(HideTrigger);
            else
                gameObject.SetActive(false);
        }

        public virtual void PlayTypewriterAnimation(string text)
        {
            Debug.Log($"Typewriter animation started for: {text}");
        }
    }
}