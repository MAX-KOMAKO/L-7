using Assets._Project.Develop.Runtime.UI.Core;
using System;
using TMPro;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.MainMenu.HowToPlayPopup
{
    public class HowToPlayPopupView : PopupViewBase
    {
        [SerializeField] private TMP_Text _text;

        public void ValidateReferences()
        {
            if (_text == null)
                throw new InvalidOperationException("HowToPlayPopupView requires a text reference.");
        }

        public void SetText(string text) => _text.text = text;
    }
}
