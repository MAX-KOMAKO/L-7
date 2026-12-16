using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class RunBonusView : MonoBehaviour
    {
        private static readonly Color32 InactiveColor = new(109, 112, 122, 255);

        [SerializeField] private Image _icon;
        [SerializeField] private Image _frame;
        [SerializeField] private TMP_Text _count;
        [SerializeField] private TMP_Text _status;
        [SerializeField] private TMP_Text _description;
        [SerializeField] private Color _accentColor = Color.white;

        public void ValidateReferences()
        {
            if (_icon == null || _frame == null || _count == null || _status == null || _description == null)
                throw new InvalidOperationException("Run bonus view references are missing.");
        }

        public void Show(string count, string status, string description, bool active)
        {
            Color color = active ? _accentColor : InactiveColor;
            _icon.color = color;
            _frame.color = color;
            _count.color = color;
            _status.color = color;
            _description.color = color;
            _count.text = count;
            _status.text = status;
            _description.text = description;
        }
    }
}
