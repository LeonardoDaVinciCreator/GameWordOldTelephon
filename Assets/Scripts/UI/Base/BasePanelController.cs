using Events;
using UnityEngine;

namespace UI.Base
{
    public abstract class BasePanelController<TView> : MonoBehaviour 
        where TView : BasePanelView
    {
        [SerializeField] protected TView _view;
        
        [SerializeField] protected UILocalizationKeys _uiKeys; 

        protected void Awake()
        {
            Initialize();
            EventSystem.OnLanguageChanged += OnLanguageChanged;
        }

        protected virtual void Initialize()
        {
            if (_view != null && _view.CloseButton != null)
                _view.CloseButton.onClick.AddListener(OnClose);
        }
        
        protected virtual void OnLanguageChanged() { }
        
        protected virtual void OnClose()
        {
            _view?.Hide();
        }

        protected void OnDestroy()
        {
            EventSystem.OnLanguageChanged -= OnLanguageChanged;
        }
    }
}