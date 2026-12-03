using System;
using System.Collections.Generic;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace EditorTools.DebugCommands
{
    /// <summary>
    /// Searchable list of values for a <see cref="DebugOptionsAttribute"/> parameter.
    /// </summary>
    internal sealed class OptionsDropdown : AdvancedDropdown
    {
        private readonly string _title;
        private readonly IReadOnlyList<string> _options;
        private readonly Action<string> _onSelected;

        public OptionsDropdown(string title, IReadOnlyList<string> options, Action<string> onSelected)
            : base(new AdvancedDropdownState())
        {
            _title = title;
            _options = options;
            _onSelected = onSelected;
            minimumSize = new Vector2(260, 320);
        }

        protected override AdvancedDropdownItem BuildRoot()
        {
            var root = new AdvancedDropdownItem(_title);
            if (_options.Count == 0)
                root.AddChild(new AdvancedDropdownItem("No options") { enabled = false });

            foreach (var option in _options)
                root.AddChild(new AdvancedDropdownItem(option));

            return root;
        }

        protected override void ItemSelected(AdvancedDropdownItem item) => _onSelected(item.name);
    }
}
