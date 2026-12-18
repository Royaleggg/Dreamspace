using UnityEditor;
using UnityEngine;
namespace Dreamspace.Player.Editor
{
    [InitializeOnLoad]
    public static class PlayerTest
    {
        const string Key="Dreamspace.Player.Rehearse";
        static PlayerTest()
        {
            EditorApplication.playModeStateChanged+=Change;
        }

        [MenuItem("Dreamspace/Test Character")]
        public static void Launch()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            SessionState.SetBool(Key,true);
            EditorApplication.EnterPlaymode();
        }

        static void Change(PlayModeStateChange change)
        {
            if(change==PlayModeStateChange.EnteredEditMode)SessionState.EraseBool(Key);
            if(change!=PlayModeStateChange.EnteredPlayMode||!SessionState.GetBool(Key,false))return;
            SessionState.EraseBool(Key);
            if(!Object.FindAnyObjectByType<Guardian>()) Guardian.Rehearse();
        }
    }
}
