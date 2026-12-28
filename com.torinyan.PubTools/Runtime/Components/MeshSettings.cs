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
using UnityEngine;

namespace com.torinyan.PubTools.Runtime.Components
{
    [AddComponentMenu("Torinyan/Mesh Settings"), DisallowMultipleComponent]
    [HelpURL("https://tori-nyan.github.io/Public-Tools-Docs/components/mesh-settings")]
    public class MeshSettings : ToriComponent
    {
        [HideInInspector]
        public const string Version = "v1.0.0";

        public string RootBone = string.Empty;

        public string AnchorOverride = string.Empty;

        public Bounds NewBounds = new(Vector3.zero, new(2f, 2f, 2f));
    }
}
