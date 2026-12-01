using Sirenix.OdinInspector;
using System;
using System.IO;
using UnityEngine;

namespace SaveSystem
{
    public abstract class SaveBase : ScriptableObject
    {
        [Tooltip("Save file name (without extension). Leave empty to use the asset name.")]
        [SerializeField] private string _saveKey = "";

        public int Version;

        public string SaveKey
        {
            get
            {
                return string.IsNullOrEmpty(_saveKey) ? name : _saveKey;
            }
        }

        public string FilePath
        {
            get
            {
                return Path.Combine(Application.persistentDataPath, SaveKey + ".json");
            }
        }

        protected virtual int CurrentVersion
        {
            get
            {
                return 0;
            }
        }

        [Button]
        public void Save()
        {
            OnBeforeSave();
            try
            {
                string json = JsonUtility.ToJson(this, true);
                File.WriteAllText(FilePath, json);
                Debug.Log($"[Save] '{SaveKey}' saved -> {FilePath}");
            }
            catch (Exception e)
            {
                Debug.LogError($"[Save] Failed to save '{SaveKey}': {e.Message}");
            }
        }

        [Button]
        public void Load()
        {
            if (!File.Exists(FilePath))
            {
                Debug.LogWarning($"[Save] No save file for '{SaveKey}', reset to defaults.");
                ResetData();
                OnAfterLoad(false);
                return;
            }

            try
            {
                JsonUtility.FromJsonOverwrite(File.ReadAllText(FilePath), this);
                if (Version != CurrentVersion)
                {
                    Migrate(Version);
                }

                Debug.Log($"[Save] '{SaveKey}' loaded from {FilePath}");
                OnAfterLoad(true);
            }
            catch (Exception e)
            {
                Debug.LogError($"[Save] Failed to load '{SaveKey}': {e.Message}");
                ResetData();
                OnAfterLoad(false);
            }
        }

        [Button]
        public void Delete()
        {
            if (File.Exists(FilePath))
            {
                File.Delete(FilePath);
                Debug.Log($"[Save] File '{SaveKey}' deleted.");
            }

            ResetData();
        }

        [Button]
        public void ResetData()
        {
            Version = CurrentVersion;
            OnReset();
        }

        public bool HasSaveFile()
        {
            return File.Exists(FilePath);
        }

        protected abstract void OnReset();

        protected virtual void OnBeforeSave()
        {
        }

        protected virtual void OnAfterLoad(bool success)
        {
        }

        protected virtual void Migrate(int fromVersion)
        {
            Version = CurrentVersion;
        }
    }
}
