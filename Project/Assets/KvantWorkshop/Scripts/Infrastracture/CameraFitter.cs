using UnityEngine;

namespace KvantWorkshop
{
    [RequireComponent(typeof(Camera))]
    public class CameraFitter : MonoBehaviour
    {
        [SerializeField] private float _designWidth = 9f;
        [SerializeField] private float _designHeight = 16f;
        [SerializeField] private float _padding = 0.35f;

        private Camera _camera;
        private int _lastWidth;
        private int _lastHeight;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _camera.orthographic = true;
        }

        private void Start()
        {
            FitCamera();
        }

        private void Update()
        {
            if (Screen.width != _lastWidth || Screen.height != _lastHeight)
            {
                FitCamera();
            }
        }

        private void FitCamera()
        {
            if (_camera == null)
                return;

            _lastWidth = Screen.width;
            _lastHeight = Screen.height;

            _camera.orthographicSize = Mathf.Max(
                _designHeight * 0.5f,
                _designWidth / (2f * _camera.aspect)
            ) + _padding;
        }
    }
}
