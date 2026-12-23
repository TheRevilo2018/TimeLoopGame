using GreenRock.TimeWarp.Common.Recordable;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GreenRock.TimeWarp.Rig
{
    public class Player : MonoBehaviour
    {
        RecordedCharacterManager recordingManager;

        public RecordedCharacterManagerBehaviour recordingBehaviour;
        public InputActionProperty primaryButtonAction;

        void Start()
        {
            recordingManager = recordingBehaviour.Core;
        }


        private void OnEnable()
        {
            primaryButtonAction.action?.Enable();
        }

        private void OnDisable()
        {
            primaryButtonAction.action?.Disable();
        }

        private void Update()
        {
            if (primaryButtonAction.action == null) return;

            // True only on the frame the button was pressed
            if (primaryButtonAction.action.WasPressedThisFrame())
            {
                kill();
            }
        }

        private void kill()
        {
            recordingManager.StopRecording();
        }
    }
}
