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
using UnityEditor;
using UnityEngine;
using VRC.SDK3.Avatars.Components;

namespace com.torinyan.PubTools.Editor.Components
{
    public abstract class ToriSettingsEditor : UnityEditor.Editor
    {
        protected abstract GUIContent CEditorTitle { get; }

        protected GUIStyle _titleStyle;
        protected GUILayoutOption _editorTitleHeight;
        protected float _itemSize { get; private set; } = EditorGUIUtility.singleLineHeight;

        protected VRCAvatarDescriptor GetAvatar() {
            Transform self = (serializedObject.targetObject as Component).transform;
            return self.GetComponentInParent<VRCAvatarDescriptor>(true);
        }

        protected string GetPath(Transform target) {
            Transform self = (serializedObject.targetObject as Component).transform;
            string result = target.name;
            Transform parent = target.parent;

            while (null != parent && self != parent && !parent.TryGetComponent<VRCAvatarDescriptor>(out var _)) {
                result = $"{parent.name}/{result}";
                parent = parent.parent;
            }

            return result;
        }

        protected T GetAvatarComponent<T>(string path) where T : Component {
            if (string.IsNullOrWhiteSpace(path))
                return null;

            VRCAvatarDescriptor avatar = GetAvatar();
            T result = null;

            if (null != avatar) {
                Transform target = avatar.transform.Find(path);
                target?.TryGetComponent(out result);
            }

            return result;
        }

        public override void OnInspectorGUI() {
            if (null == _titleStyle || null == _editorTitleHeight) {
                _titleStyle = new(EditorStyles.boldLabel);
                _titleStyle.fontSize += 6;
                _editorTitleHeight = GUILayout.Height(_titleStyle.CalcSize(CEditorTitle).y);
            }

            _itemSize = EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;

            serializedObject.Update();
            EditorGUILayout.LabelField(CEditorTitle, _titleStyle, _editorTitleHeight);

            InternalOnGui();

            serializedObject.ApplyModifiedProperties();
        }

        protected abstract void InternalOnGui();
    }
}
#endif
