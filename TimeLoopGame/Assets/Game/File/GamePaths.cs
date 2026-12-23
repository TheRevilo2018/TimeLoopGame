using System.IO;
using UnityEngine;

namespace GreenRock.TimeWarp.File
{
    public static class GamePaths
    {
        public static int SaveSlotNum { get; set; } = 1;

        public static string GetActiveSlotPath()
        {
            return Path.Combine(Application.persistentDataPath, "SaveFiles", "Slot" + SaveSlotNum);
        }
    }
}