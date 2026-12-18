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
using VRC.SDK3.Avatars.Components;
using VRC.SDK3.Dynamics.PhysBone.Components;

namespace com.torinyan.PubTools.Editor.Components
{
    [CustomEditor(typeof(AddPhysboneColliderSettings)), CanEditMultipleObjects]
    public class AddPhysboneColliderSettingsEditor : ToriSettingsEditor
    {
        protected override GUIContent CEditorTitle => new($"Torinyan Add Physbone Collider {AddPhysboneColliderSettings.Version}");

        private SerializedProperty _targetProperty;
        private SerializedProperty _collidersProperty;
        private VRCPhysBone _targetObj;

        public void OnEnable() {
            _targetProperty = serializedObject.FindProperty("Target");
            _collidersProperty = serializedObject.FindProperty("Colliders");
            _targetObj = GetAvatarComponent<VRCPhysBone>(_targetProperty.stringValue);
        }

        protected override void InternalOnGui() {
            EditorGUILayout.HelpBox(
                "The `Add Physbone Collider` component is meant for people that want to add additional colliders to an existing avatar physbone.\n\n" +
                "To be able to test these addons, using the Editor's \"Run\" mode, `VRCFury` or `Modular Avatar` is required in your project.\n" +
                "Without these packages the addons only work on a test build or avatar upload.",
                MessageType.None
            );

            EditorGUILayout.Space();
            EditorGUILayout.LabelField(new GUIContent("Target Physbone", "Object path to the target physbone."));
            EditorGUI.BeginChangeCheck();
            {
                _targetObj = EditorGUILayout.ObjectField(GUIContent.none, _targetObj, typeof(VRCPhysBone), true) as VRCPhysBone;
            }
            if (EditorGUI.EndChangeCheck() && null != _targetObj) {
                string path = GetPath(_targetObj.transform);
                _targetProperty.stringValue = path;
            }

            EditorGUI.BeginChangeCheck();
            {
                EditorGUILayout.PropertyField(_targetProperty, GUIContent.none);
            }
            if (EditorGUI.EndChangeCheck() && !string.IsNullOrWhiteSpace(_targetProperty.stringValue)) {
                _targetObj = GetAvatarComponent<VRCPhysBone>(_targetProperty.stringValue);
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField(new GUIContent("Colliders", "The colliders to append to the PhysBone's collider array"));
            EditorGUILayout.PropertyField(_collidersProperty, GUIContent.none, true);
        }
    }
}
#endif
