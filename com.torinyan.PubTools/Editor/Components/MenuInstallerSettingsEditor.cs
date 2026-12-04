/*
* Torinyan Public Tools
* Copyright (C) 2026  Torinyan
*
* This program is free software: you can redistribute it and/or modify
* it under the terms of the GNU General Public License as published by
* the Free Software Foundation, either version 3 of the License, or
* (at your option) any later version.
*
* This program is distributed in the hope that it will be useful,
* but WITHOUT ANY WARRANTY; without even the implied warranty of
* MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
* GNU General Public License for more details.
*
* You should have received a copy of the GNU General Public License
* along with this program.  If not, see <http://www.gnu.org/licenses/>.
*/
#if UNITY_EDITOR
using com.torinyan.PubTools.Runtime.Components;
using UnityEditor;
using UnityEngine;

namespace com.torinyan.PubTools.Editor.Components
{
    [CustomEditor(typeof(MenuInstallerSettings)), CanEditMultipleObjects]
    public class MenuInstallerSettingsEditor : ToriSettingsEditor
    {
        protected override GUIContent CEditorTitle => new($"Torinyan Menu Installer {MenuInstallerSettings.Version}");

        private SerializedProperty _parametersProperty;
        private SerializedProperty _menusProperty;

        public void OnEnable() {
            _parametersProperty = serializedObject.FindProperty("Parameters");
            _menusProperty = serializedObject.FindProperty("Menus");
        }

        protected override void InternalOnGui() {
            EditorGUILayout.HelpBox(
                "The `Menu Installer` component is meant for people that want to make clean menus and merge parameters, without touching existing ones.\n\n" +
                "To be able to test these addons, using the Editor's \"Run\" mode, `VRCFury` or `Modular Avatar` is required in your project.\n" +
                "Without these packages the addons only work on a test build or avatar upload.",
                MessageType.None
            );

            EditorGUILayout.Space();
            EditorGUILayout.LabelField(new GUIContent("Parameters",
                "These parameters will be appended to the avatar's VRC expression parameters"
            ));
            EditorGUILayout.PropertyField(_parametersProperty, GUIContent.none, true);
            EditorGUILayout.PropertyField(_menusProperty, new GUIContent("Menus",
                "These menus will be appended at their specified prefix. Missing menus will be created and duplicate menus will be merged."
            ), true);
        }
    }
}
#endif
