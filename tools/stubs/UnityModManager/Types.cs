using System;

namespace UnityModManagerNet
{
    public class UnityModManager
    {
        public class ModEntry
        {
            public ModInfo Info;
            public Action<ModEntry> OnGUI;
            public Action<ModEntry> OnSaveGUI;
            public Func<ModEntry, bool, bool> OnToggle;

            public class ModInfo
            {
                public string Id;
            }
        }

        public class ModSettings
        {
            public virtual void Save(ModEntry modEntry) { }
            public static T Load<T>(ModEntry modEntry) where T : ModSettings, new() { return new T(); }
            public static void Save<T>(T settings, ModEntry modEntry) where T : ModSettings { }
        }
    }
}
