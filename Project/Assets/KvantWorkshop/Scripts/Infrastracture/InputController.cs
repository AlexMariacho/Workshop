using UnityEngine;
using UnityEngine.EventSystems;

namespace KvantWorkshop
{
    public class InputController : MonoBehaviour
    {
        [SerializeField] private Camera _gameCamera;

        private Vector3 _targetWorldPosition;
        private bool _isMouseOrTouchActive;
        private Plane _gamePlane;

        public Vector3 TargetWorldPosition => _targetWorldPosition;
        public bool IsMouseOrTouchActive => _isMouseOrTouchActive;

        private void Awake()
        {
            _gamePlane = new Plane(Vector3.forward, Vector3.zero);

            if (_gameCamera == null)
            {
                Debug.LogError($"[InputController] Camera reference is missing on '{gameObject.name}'.", this);
                enabled = false;
            }
        }

        private void Update()
        {
            bool pointerHit = false;

            if (Input.touchCount > 0)
            {
                var touch = Input.GetTouch(0);
                pointerHit = ProcessPointer(touch.position);
            }
            else if (Input.GetMouseButton(0))
            {
                var mousePos = Input.mousePosition;
                pointerHit = ProcessPointer(new Vector2(mousePos.x, mousePos.y));
            }
            else
            {
                _isMouseOrTouchActive = false;
            }

            if (!_isMouseOrTouchActive && !pointerHit)
            {
                float keyboardInput = Input.GetAxisRaw("Horizontal");

                if (Mathf.Abs(keyboardInput) > 0.01f)
                {
                    const float keyboardSpeed = 8f;
                    _targetWorldPosition.x += keyboardInput * keyboardSpeed * Time.deltaTime;
                    _targetWorldPosition.x = Mathf.Clamp(_targetWorldPosition.x, -4.5f, 4.5f);
                }
            }
        }

        private bool ProcessPointer(Vector2 screenPosition)
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return false;

            var ray = _gameCamera.ScreenPointToRay(new Vector3(screenPosition.x, screenPosition.y, 0f));

            if (_gamePlane.Raycast(ray, out float distance))
            {
                _targetWorldPosition = ray.GetPoint(distance);
                _isMouseOrTouchActive = true;
                return true;
            }

            return false;
        }
    }
}
