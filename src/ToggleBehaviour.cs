using System;
using UnityEngine;

namespace CricketReveal
{
    public class ToggleBehaviour : MonoBehaviour
    {
        private void Update()
        {
            try
            {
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

                    Main.Log("Ctrl+F9 toggled enabled=" + Main.Enabled);
                }
            }
            catch (Exception e)
            {
                Main.Log("ToggleBehaviour.Update failed: " + e);
            }
        }
    }
}
