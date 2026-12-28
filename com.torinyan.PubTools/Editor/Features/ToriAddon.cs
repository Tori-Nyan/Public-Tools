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
using com.torinyan.PubTools.Runtime;
using com.torinyan.PubTools.Runtime.Components;
using System;
using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;

namespace com.torinyan.PubTools.Editor.Features
{
    internal static class ToriAddon
    {
        public static void Process(ToriAddonSettings settings) {
            SkinnedMeshRenderer[] skinnedMeshes = settings.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            MeshRenderer[] staticMeshes = settings.GetComponentsInChildren<MeshRenderer>(true);

            StateHolder.Parameter.AddRawParams(settings.Parameters.parameters);

            foreach (var menu in settings.Menus) {
                string prefix, name, cleanPrefix = menu.Prefix.TrimStart('/').Trim();
                int lastSlash = cleanPrefix.LastIndexOf('/');

                if (0 <= lastSlash) {
                    prefix = cleanPrefix[..lastSlash];
                    name = cleanPrefix[(lastSlash + 1)..];
                } else {
                    prefix = string.Empty;
                    name = cleanPrefix;
                }

                StateHolder.Menu.AddSubmenu(prefix, name, menu.Menu, menu.Icon, menu.Parameter, menu.Value);
            }

            Dictionary<string,string> pathRenames = new();

            if (settings.MergeArmature) {
                if (string.IsNullOrWhiteSpace(settings.MergeTarget))
                    throw new InvalidOperationException("Merge Target should never be null or whitespace");

                string validSource = string.IsNullOrEmpty(settings.MergeSource)
                    ? settings.gameObject.name
                    : settings.MergeSource;
                string objectName;
                Transform mergeSource;

                if (validSource.Contains('/')) {
                    objectName = validSource[(validSource.LastIndexOf('/') + 1)..];
                    mergeSource = settings.transform.Find(validSource);
                } else {
                    objectName = validSource;
                    mergeSource = settings.transform;
                }

                string targetObjPath = $"{settings.MergeTarget}/{objectName}";

                if (settings.MergeAsChild) {
                    targetObjPath = ToriUtils.MakeUniqueName(
                        targetObjPath,
                        (candidate) => null != StateHolder.Avatar.transform.Find(candidate)
                    );
                    objectName = targetObjPath[(targetObjPath.LastIndexOf('/') + 1)..];
                }

                MergeArmature(validSource, mergeSource, settings.MergeTarget, objectName, settings.MergeAsChild, pathRenames);
            }

            if (settings.UpdateAnchors)
                StateHolder.Meshes.SetAnchor(skinnedMeshes, staticMeshes, settings.RootBone, settings.AnchorOverride);

            if (settings.UpdateBounds)
                StateHolder.Meshes.SetBounds(skinnedMeshes, settings.NewBounds);

            foreach (AddonAnimatorInfo animator in settings.Animators) {
                MergeAnimator(animator, pathRenames);
            }
        }

        private static void MergeArmature(string sourcePath, Transform sourceObj, string parentPath, string name, bool asChild, Dictionary<string,string> pathRenames) {
            if (string.IsNullOrWhiteSpace(sourcePath) || null == sourceObj)
                return;

            pathRenames.Add(sourcePath, $"{parentPath}/{name}");
            // we have to prefix every animation property as well.. ._."
            Transform parentObj = EnsureTargetExists(StateHolder.Avatar.transform, parentPath);

            if (null == parentObj)
                throw new InvalidOperationException($"Unable to find or create target oject at path `{parentPath}`");

            if (asChild) {
                sourceObj.name = name;
                sourceObj.SetParent(parentObj);
                ToriUtils.MarkDirty(sourceObj);
                return;
            }

            /* Make magic merge code, copy components when object exists, etc
            parentObj = EnsureTargetExists(StateHolder.Avatar.transform, target);

            if (null == parentObj)
                throw new InvalidOperationException($"Unable to find or create target oject at path `{target}`");

            while (sourceObj.childCount > 0) {
                var child = sourceObj.GetChild(0);
                child.SetParent(parentObj);
                ToriUtils.MarkDirty(child);
            }
            */
        }

        private static Transform EnsureTargetExists(Transform root, string target) {
            Transform parentObj = root.Find(target);

            if (null == parentObj) {
                List<string> missingParents = new() {
                    target[(target.LastIndexOf('/') + 1)..]
                };
                string candidate = target[..target.LastIndexOf('/')];
                Transform candidateObj = root.Find(candidate);

                while (null == candidateObj && candidate.IndexOf('/') > 0) {
                    missingParents.Add(candidate[(candidate.LastIndexOf('/') + 1)..]);
                    candidate = candidate[..candidate.LastIndexOf('/')];
                    candidateObj = root.Find(candidate);
                }

                if (null == candidateObj)
                    return null; // Failed to find anything valid

                parentObj = candidateObj;

                if (missingParents.Count == 0)
                    return parentObj;

                for (int i = missingParents.Count - 1; i >= 0; i--) {
                    GameObject newGo = new(missingParents[i]);
                    newGo.transform.SetParent(parentObj);
                    parentObj = newGo.transform;
                }

                ToriUtils.MarkDirty(candidateObj);
            }

            return parentObj;
        }

        private static void MergeAnimator(AddonAnimatorInfo animator, Dictionary<string,string> pathRenames) {
            RuntimeAnimatorController srcCtrl = animator.Controller;
            AnimatorController dstCrtl = ToriUtils.GetOrCreateController(StateHolder.Avatar, StateHolder.IsHuman, animator.Type);

            foreach (var clip in srcCtrl.animationClips) {
                // Clone these into a single asset file
            }

            // Do fancy merge stuff
        }
    }
}
#endif
