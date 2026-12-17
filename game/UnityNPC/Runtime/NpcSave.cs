using System;
using System.IO;
using UnityEngine;

namespace Dreamspace.Npcs
{
    // The host owns the slot. No player identity or path is taken from dialogue text.
    public static class NpcSave
    {
        static string PathFor(int slot)
        {
            if (slot < 0) throw new ArgumentOutOfRangeException(nameof(slot));
            return Path.Combine(Application.persistentDataPath, $"nytherra-npc-{slot}.json");
        }

        public static void Write(int slot, NpcMemory memory)
        {
            if (memory == null) throw new ArgumentNullException(nameof(memory));
            string path = PathFor(slot), temporary = path + ".tmp";
            File.WriteAllText(temporary, JsonUtility.ToJson(memory));
            if (File.Exists(path)) File.Replace(temporary, path, path + ".bak");
            else File.Move(temporary, path);
        }

        public static NpcMemory Read(int slot)
        {
            string path = PathFor(slot);
            if (!File.Exists(path) && !File.Exists(path + ".bak")) return new NpcMemory();
            foreach (var source in new[] {path, path + ".bak"})
            {
                if (!File.Exists(source)) continue;
                try
                {
                    var data = JsonUtility.FromJson<NpcMemory>(File.ReadAllText(source));
                    if (data == null || data.contacts == null || data.flags == null) continue;
                    data.Normalize();
                    return data;
                }
                catch (ArgumentException) { /* Damaged JSON. Try the previous revision. */ }
            }
            throw new InvalidDataException("Não foi possível ler as memórias de Nytherra.");
        }
    }
}
