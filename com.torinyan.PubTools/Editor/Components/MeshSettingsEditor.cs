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
    [CustomEditor(typeof(MeshSettings)), CanEditMultipleObjects]
    public class MeshSettingsEditor : ToriSettingsEditor
    {
        protected override GUIContent CEditorTitle => new($"Torinyan Mesh Settings {MeshSettings.Version}");

        private SerializedProperty _rootBoneProperty;
        private SerializedProperty _anchorOverrideProperty;
        private Transform _rootBoneObj;
        private Transform _anchorOverrideObj;
        private SerializedProperty _newBoundsProperty;

        public void OnEnable() {
            _rootBoneProperty = serializedObject.FindProperty("RootBone");
            _anchorOverrideProperty = serializedObject.FindProperty("AnchorOverride");
            _newBoundsProperty = serializedObject.FindProperty("NewBounds");

            _rootBoneObj = GetAvatarComponent<Transform>(_rootBoneProperty.stringValue);
            _anchorOverrideObj = GetAvatarComponent<Transform>(_anchorOverrideProperty.stringValue);
        }

        protected override void InternalOnGui() {
            EditorGUILayout.HelpBox(
                "Torinyan Mesh Settings is created to combine multiple single-purpose components into one.\n" +
                "It applies the settings to all child-meshes of this object.\n\n" +
                "To be able to test these addons, using the Editor's \"Run\" mode, `VRCFury` or `Modular Avatar` is required in your project.\n" +
                "Without these packages the addons only work on a test build or avatar upload.",
                MessageType.None
            );

            EditorGUILayout.Space();
            EditorGUILayout.LabelField(new GUIContent("Root Bone",
                "Object path to the new Root Bone for the mesh, leave empty to keep the original."
            ));
            EditorGUI.BeginChangeCheck();
            {
                _rootBoneObj = EditorGUILayout.ObjectField(GUIContent.none, _rootBoneObj, typeof(Transform), true) as Transform;
            }
            if (EditorGUI.EndChangeCheck() && null != _rootBoneObj) {
                string path = GetPath(_rootBoneObj);
                _rootBoneProperty.stringValue = path;
            }

            EditorGUI.BeginChangeCheck();
            {
                EditorGUILayout.PropertyField(_rootBoneProperty, GUIContent.none);
            }
            if (EditorGUI.EndChangeCheck() && !string.IsNullOrWhiteSpace(_rootBoneProperty.stringValue)) {
                _rootBoneObj = GetAvatarComponent<Transform>(_rootBoneProperty.stringValue);
            }

            EditorGUILayout.LabelField(new GUIContent("Anchor Override",
                "Object path to the new Anchor Override for the mesh, leave empty to keep the original."
            ));
            EditorGUI.BeginChangeCheck();
            {
                _anchorOverrideObj = EditorGUILayout.ObjectField(GUIContent.none, _anchorOverrideObj, typeof(Transform), true) as Transform;
            }
            if (EditorGUI.EndChangeCheck() && null != _anchorOverrideObj) {
                string path = GetPath(_anchorOverrideObj);
                _anchorOverrideProperty.stringValue = path;
            }

            EditorGUI.BeginChangeCheck();
            {
                EditorGUILayout.PropertyField(_anchorOverrideProperty, GUIContent.none);
            }
            if (EditorGUI.EndChangeCheck() && !string.IsNullOrWhiteSpace(_anchorOverrideProperty.stringValue)) {
                _anchorOverrideObj = GetAvatarComponent<Transform>(_anchorOverrideProperty.stringValue);
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Bounds");
            EditorGUILayout.PropertyField(_newBoundsProperty, GUIContent.none, true);
        }
    }
}
#endif
