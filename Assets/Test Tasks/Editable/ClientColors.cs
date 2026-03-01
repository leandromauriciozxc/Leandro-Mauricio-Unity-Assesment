using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TestTask.Editable
{
    public class ClientColors : MonoBehaviour
    {
        public static ClientColors Instance { get; private set; }
        [SerializeField]
        private List<Image> colorSlots; // Assign UI images in Inspector

        private List<Color> _currentColors = new List<Color>();

        private void Awake()
        {
            Instance = this;
        }

        // This is called by the button to set the collor
        public void RequestColors()
        {
            ClientPacketsHandler.SendColorRequest();
        }

        // Called when server responds
        public void SetColors(List<Color> colors)
        {
            _currentColors = colors;
            ShowColor();
        }

        // update the sprite with color
        private void ShowColor()
        {
            for (int i = 0; i < colorSlots.Count; i++)
            {
                if (i < _currentColors.Count)
                    colorSlots[i].color = _currentColors[i];
                else
                    colorSlots[i].color = Color.clear;
            }
        }
    }
}
