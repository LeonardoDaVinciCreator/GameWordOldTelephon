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

        protected virtual void Initialize(){ }
        
        protected virtual void OnLanguageChanged() { }
        
        protected virtual void OnClose()
        {
            _view?.Hide();
        }

        protected virtual void OnDestroy()
        {
            EventSystem.OnLanguageChanged -= OnLanguageChanged;
        }
    }
}