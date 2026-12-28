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
using UnityEngine;

namespace com.torinyan.PubTools.Editor.Features
{
    internal static class UpdateMesh
    {
        public static void Process(ToriComponent settings) {
            SkinnedMeshRenderer[] skinnedMeshes = settings.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            MeshRenderer[] staticMeshes = settings.GetComponentsInChildren<MeshRenderer>(true);

            switch (settings) {
                case MeshSettings: {
                    var typed = (MeshSettings)settings;
                    StateHolder.Meshes.SetAnchor(skinnedMeshes, staticMeshes, typed.RootBone, typed.AnchorOverride);
                    StateHolder.Meshes.SetBounds(skinnedMeshes, typed.NewBounds);
                    break;
                }
                case SetAnchorsSettings: {
                    var typed = (SetAnchorsSettings)settings;
                    StateHolder.Meshes.SetAnchor(skinnedMeshes, staticMeshes, typed.RootBone, typed.AnchorOverride);
                    break;
                }
                case SetBoundsSettings: {
                    StateHolder.Meshes.SetBounds(skinnedMeshes, ((SetBoundsSettings)settings).NewBounds);
                    break;
                }
                default: break;
            }
        }
    }
}
#endif
