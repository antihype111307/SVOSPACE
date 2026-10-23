using UnityEngine;

namespace UnityLayer
{
    public class ApplicationQuitter
    {
        public void Quit()
        {
            Application.Quit();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}
