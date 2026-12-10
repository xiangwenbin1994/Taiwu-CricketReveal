using System;
using UnityEngine;

namespace CricketReveal
{
    public class ToggleBehaviour : MonoBehaviour
    {
        private static float _toastUntil;
        private static string _toastText = string.Empty;
        private static GUIStyle _toastStyle;

        private void Update()
        {
            try
            {
                SettingsGUI.Update();

                if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.F9))
                {
                    Main.Enabled = !Main.Enabled;
                    if (!Main.Enabled)
                    {
                        Labels.HideAll();
                    }
                    else if (GetQuquWindow.Exists && GetQuquWindow.instance != null)
                    {
                        Labels.Show(GetQuquWindow.instance);
                    }

                    _toastText = Main.Enabled ? "CricketReveal: ON" : "CricketReveal: OFF";
                    _toastUntil = Time.realtimeSinceStartup + 2f;
                    Main.Log("Ctrl+F9 toggled enabled=" + Main.Enabled);
                }
            }
            catch (Exception e)
            {
                Main.Log("ToggleBehaviour.Update failed: " + e);
            }
        }

        private void OnGUI()
        {
            if (Time.realtimeSinceStartup > _toastUntil)
            {
                return;
            }

            if (_toastStyle == null)
            {
                _toastStyle = new GUIStyle(GUI.skin.label);
                _toastStyle.fontSize = 20;
                _toastStyle.normal.textColor = Color.white;
            }

            GUI.Box(new Rect(10f, 10f, 240f, 34f), string.Empty);
            GUI.Label(new Rect(16f, 14f, 230f, 28f), _toastText, _toastStyle);
        }
    }
}
