using UnityEngine;
using UnityEngine.InputSystem;
using DG.Tweening;

namespace Core
{
    public class InputController : MonoBehaviour
    {
        [Header("Ссылки на действия")]
        [SerializeField] private InputActionReference dragAction;
        [SerializeField] private InputActionReference stickAction;

        [Header("Настройки")]
        [SerializeField] private RotationController rotationController;
        [SerializeField] private float dragSensitivity = 0.5f;
        [SerializeField] private float stickSensitivity = 200f;

        private bool isDragging = false;

        private void OnEnable()
        {
            if (dragAction != null)
            {
                dragAction.action.performed += OnDrag;
                dragAction.action.canceled += OnDragEnd;
            }
            if (stickAction != null)
            {
                stickAction.action.performed += OnStick;
                stickAction.action.canceled += OnStickEnd;
            }
        }

        private void OnDisable()
        {
            if (dragAction != null)
            {
                dragAction.action.performed -= OnDrag;
                dragAction.action.canceled -= OnDragEnd;
            }
            if (stickAction != null)
            {
                stickAction.action.performed -= OnStick;
                stickAction.action.canceled -= OnStickEnd;
            }
        }

        private void OnDrag(InputAction.CallbackContext context)
        {
            // Обрабатываем дельту движения (мышь с зажатой кнопкой или сенсор)
            Vector2 delta = context.ReadValue<Vector2>();
            rotationController.GetComponent<RectTransform>().DOKill();
            rotationController.Rotate(delta.x, dragSensitivity);
            isDragging = true;
        }

        private void OnDragEnd(InputAction.CallbackContext context)
        {
            if (isDragging)
            {
                rotationController.SnapToNearestLetter();
                isDragging = false;
            }
        }

        private void OnStick(InputAction.CallbackContext context)
        {
            Vector2 stick = context.ReadValue<Vector2>();
            if (stick.magnitude > 0.1f)
            {
                float delta = stick.x * stickSensitivity * Time.deltaTime;
                rotationController.Rotate(delta, 1f);
                isDragging = true;
            }
        }

        private void OnStickEnd(InputAction.CallbackContext context)
        {
            if (isDragging)
            {
                rotationController.SnapToNearestLetter();
                isDragging = false;
            }
        }
    }
}