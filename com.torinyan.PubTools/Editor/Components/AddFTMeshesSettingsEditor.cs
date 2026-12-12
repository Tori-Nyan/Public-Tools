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
    [CustomEditor(typeof(AddFTMeshesSettings)), CanEditMultipleObjects]
    public class AddFTMeshesSettingsEditor : ToriSettingsEditor
    {
        protected override GUIContent CEditorTitle => new($"Torinyan Add FT Meshes {AddFTMeshesSettings.Version}");

        private SerializedProperty _meshesProperty;

        public void OnEnable() {
            _meshesProperty = serializedObject.FindProperty("Meshes");
        }

        protected override void InternalOnGui() {
            EditorGUILayout.HelpBox(
                "The `Add FT Meshes` component is meant for people that want to add meshes to VRChat's native Face Tracking component.\n\n" +
                "To be able to test these addons, using the Editor's \"Run\" mode, `VRCFury` or `Modular Avatar` is required in your project.\n" +
                "Without these packages the addons only work on a test build or avatar upload.",
                MessageType.None
            );

            EditorGUILayout.Space();
            EditorGUILayout.LabelField(new GUIContent("Meshes", "These meshes will be appended to the native VRC FT component"));
            EditorGUILayout.PropertyField(_meshesProperty, GUIContent.none, true);
        }
    }
}
#endif
