using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature
{
    public class DesktopInput : IInputService
    {
        private const string HorizontalAxisName = "Horizontal";
        private const string VerticalAxisName = "Vertical";
        private const int PrimaryMouseButton = 0;
        private static readonly Plane ActionPlane = new(Vector3.up, Vector3.zero);

        private readonly Camera _sceneCamera;
        private readonly List<RaycastResult> _uiHits = new();
        private EventSystem _pointerEventSystem;
        private PointerEventData _pointer;

        public DesktopInput(Camera sceneCamera = null)
        {
            _sceneCamera = sceneCamera;
        }

        public bool IsEnabled { get; set; } = true;

        public Vector3 Direction
        {
            get
            {
                if (IsEnabled == false)
                {
                    return Vector3.zero;
                }

                return new Vector3(Input.GetAxisRaw(HorizontalAxisName), 0, Input.GetAxisRaw(VerticalAxisName));
            }
        }

        public bool TryGetActionPoint(out Vector3 point)
        {
            point = default;

            if (IsEnabled == false || Input.GetMouseButtonDown(PrimaryMouseButton) == false)
            {
                return false;
            }

            Vector3 screenPoint = Input.mousePosition;
            Camera camera = _sceneCamera != null && _sceneCamera.isActiveAndEnabled ? _sceneCamera : Camera.main;

            return camera != null && IsOverInteractiveUi(screenPoint) == false
                && TryProjectActionPoint(camera.ScreenPointToRay(screenPoint), out point);
        }

        private static bool TryProjectActionPoint(Ray ray, out Vector3 point)
        {
            point = default;

            if (ActionPlane.Raycast(ray, out float distance) == false || float.IsFinite(distance) == false)
            {
                return false;
            }

            Vector3 intersection = ray.GetPoint(distance);

            if (float.IsFinite(intersection.x) == false || float.IsFinite(intersection.z) == false)
            {
                return false;
            }

            point = new Vector3(intersection.x, 0, intersection.z);
            return true;
        }

        private bool IsOverInteractiveUi(Vector2 screenPoint)
        {
            EventSystem eventSystem = EventSystem.current;

            if (eventSystem == null)
            {
                _pointerEventSystem = null;
                _pointer = null;
                return false;
            }

            if (_pointerEventSystem != eventSystem)
            {
                _pointerEventSystem = eventSystem;
                _pointer = new PointerEventData(eventSystem);
            }

            _pointer.Reset();
            _pointer.position = screenPoint;

            try
            {
                eventSystem.RaycastAll(_pointer, _uiHits);

                foreach (RaycastResult hit in _uiHits)
                {
                    if (hit.module is GraphicRaycaster && (ExecuteEvents.GetEventHandler<IPointerDownHandler>(hit.gameObject) != null
                        || ExecuteEvents.GetEventHandler<IPointerClickHandler>(hit.gameObject) != null
                        || ExecuteEvents.GetEventHandler<IDragHandler>(hit.gameObject) != null))
                    {
                        return true;
                    }
                }

                return false;
            }
            finally
            {
                _uiHits.Clear();
            }
        }
    }
}
