using GreenRock.TimeWarp.Common.Recordable;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using System;
using GreenRock.TimeWarp.Common.Exceptions;

namespace GreenRock.TimeWarp.Scenes.Rig
{
    public class GodScript : MonoBehaviour
    {
        public Transform player;
        public RecordedCharacterManagerBehaviour characterManger;

        private SceneLoader loader;
        private List<TeleportButton> buttonList;
        private Task loadingTask;
        private int golemId;
        private const string MAIN_SCENE_PATH = "Game/Scenes/Pocket/PocketDimension";
        private bool home = true;

        public void Start()
        {
            if (player == null) throw new UnityArgumentEmptyException(nameof(player));
            if (characterManger == null) throw new UnityArgumentEmptyException(nameof(characterManger));

            loader = new SceneLoader();
            characterManger.Core.RecordingFinished += CharacterManger_RecordingFinished;
            startLoadHome();
        }

        private void CharacterManger_RecordingFinished(object sender, System.EventArgs e)
        {
            startLoadHome();
        }

        private void Button_teleportRequested(object sender, TeleportButton.TeleportArgs e)
        {
            if (!startLoad(e.ScenePath)) return;
            golemId = e.GolemIndex;
        }

        private void Update()
        {
            if (loadingTask != null && loadingTask.IsCompleted)
            {
                loadingTask = null;
                if (home)
                {
                    buttonList = FindObjectsByType<TeleportButton>().ToList();
                    foreach (var button in buttonList)
                    {
                        button.teleportRequested += Button_teleportRequested;
                    }
                    player.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                }
                else
                {
                    characterManger.Core.LoadScene();
                    var anchor = characterManger.Core.SetRecordAnchor(golemId);
                    player.transform.SetPositionAndRotation(anchor.Transform.position, anchor.Transform.rotation);
                    characterManger.Core.  PlayRecordings(0);
                }
            }
        }

        private bool startLoad(string scenePath)
        {
            if (loadingTask != null) return false;

            foreach (var button in buttonList)
            {
                button.teleportRequested -= Button_teleportRequested;
            }

            home = false;
            loadingTask = loader.LoadScene(scenePath);
            return true;
        }

        private bool startLoadHome()
        {
            if (loadingTask != null) return false;
            home = true;
            loadingTask = loader.LoadScene(MAIN_SCENE_PATH);
            return true;
        }
    }
}