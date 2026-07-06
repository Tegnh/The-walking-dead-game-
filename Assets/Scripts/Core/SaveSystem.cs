using System.IO;
using UnityEngine;

namespace Narrative.Core
{
    /// <summary>
    /// حفظ/تحميل حالة القصة كـ JSON على القرص.
    /// يُستدعى AutoSave() بعد كل قرار مصيري — العملية أرخص من إطار واحد،
    /// لذا الحفظ الفوري بعد كل اختيار آمن تماماً (سلوك Telltale الأصلي).
    ///
    /// Uses Unity's JsonUtility (zero dependencies). For production, swap to
    /// Newtonsoft Json to serialize dictionaries directly and add encryption.
    /// </summary>
    public static class SaveSystem
    {
        private const string FilePattern = "story_save_slot_{0}.json";

        public static string GetPath(int slot) =>
            Path.Combine(Application.persistentDataPath, string.Format(FilePattern, slot));

        /// <summary>حفظ سريع في الخانة 0 — نادِها بعد كل قرار مهم.</summary>
        public static void AutoSave() => Save(0);

        public static void Save(int slot)
        {
            var snapshot = StoryState.Instance.CaptureSnapshot();
            string json = JsonUtility.ToJson(snapshot, prettyPrint: true);

            // Write-then-rename so a crash mid-write never corrupts the only save.
            string path = GetPath(slot);
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, json);
            if (File.Exists(path)) File.Delete(path);
            File.Move(tmp, path);

            Debug.Log($"[SaveSystem] Saved slot {slot} → {path}");
        }

        public static bool Load(int slot)
        {
            string path = GetPath(slot);
            if (!File.Exists(path))
            {
                Debug.Log($"[SaveSystem] No save in slot {slot}.");
                return false;
            }

            var snapshot = JsonUtility.FromJson<StoryState.Snapshot>(File.ReadAllText(path));
            StoryState.Instance.RestoreSnapshot(snapshot);
            Debug.Log($"[SaveSystem] Loaded slot {slot}.");
            return true;
        }

        public static bool SaveExists(int slot) => File.Exists(GetPath(slot));

        public static void Delete(int slot)
        {
            string path = GetPath(slot);
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
