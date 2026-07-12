using UnityEngine;

namespace KvantWorkshop
{
    public interface IInputService
    {
        float GetHorizontal();
        bool IsLaunchPressed();
        bool IsPausePressed();
        bool IsQuickRestartPressed();
    }

    public class InputService : IInputService
    {
        public float GetHorizontal() => Input.GetAxis("Horizontal");

        public bool IsLaunchPressed() => Input.GetKeyDown(KeyCode.Space);

        public bool IsPausePressed() => Input.GetKeyDown(KeyCode.Escape);

        public bool IsQuickRestartPressed() => Input.GetKeyDown(KeyCode.R);
    }
}
