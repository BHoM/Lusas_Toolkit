/*
 * This file is part of the Buildings and Habitats object Model (BHoM)
 * Copyright (c) 2015 - 2026, the respective contributors. All rights reserved.
 *
 * Each contributor holds copyright over their respective contributions.
 * The project versioning (Git) records all such contribution source information.
 *                                           
 *                                                                              
 * The BHoM is free software: you can redistribute it and/or modify         
 * it under the terms of the GNU Lesser General Public License as published by  
 * the Free Software Foundation, either version 3.0 of the License, or          
 * (at your option) any later version.                                          
 *                                                                              
 * The BHoM is distributed in the hope that it will be useful,              
 * but WITHOUT ANY WARRANTY; without even the implied warranty of               
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the                 
 * GNU Lesser General Public License for more details.                          
 *                                                                            
 * You should have received a copy of the GNU Lesser General Public License     
 * along with this code. If not, see <https://www.gnu.org/licenses/lgpl-3.0.html>.      
 */

using System;
using System.ComponentModel;
using BH.oM.Base.Attributes;
using BH.oM.Structure.SectionProperties;
using BH.oM.Spatial.ShapeProfiles;

namespace BH.Engine.Adapters.Lusas
{
    public static partial class Query
    {
        [Description("Gets a section name that distinguishes different profile mirror orientations.")]
        [Input("section", "The BHoM section property to name.")]
        [Output("name", "The section name used in LUSAS.")]
        public static string SectionName(this ISectionProperty section)
        {
            if (section == null)
                return null;

            string name = !string.IsNullOrWhiteSpace(section.Name)
            ? section.Name
            : BH.Engine.Structure.Query.DescriptionOrName(section);

            // Remove an existing orientation suffix before generating a new one.
            string[] suffixes = { " [MirrorZ MirrorY]", " [MirrorZ]", " [MirrorY]" };

            foreach (string suffix in suffixes)
            {
                if (name.EndsWith(suffix, StringComparison.Ordinal))
                {
                    name = name.Substring(0, name.Length - suffix.Length);
                    break;
                }
            }

            if (section is IGeometricalSection geometricalSection)
            {
                bool mirrorZ;
                bool mirrorY;

                GetMirrorFlags(geometricalSection.SectionProfile, out mirrorZ, out mirrorY);

                if (mirrorZ && mirrorY)
                    name += " [MirrorZ MirrorY]";
                else if (mirrorZ)
                    name += " [MirrorZ]";
                else if (mirrorY)
                    name += " [MirrorY]";
            }

            return name;
        }

        private static void GetMirrorFlags(IProfile profile, out bool mirrorZ, out bool mirrorY)
        {
            mirrorZ = false;
            mirrorY = false;

            if (profile is AngleProfile angle)
            {
                mirrorZ = angle.MirrorAboutLocalZ;
                mirrorY = angle.MirrorAboutLocalY;
            }
            else if (profile is ChannelProfile channel)
            {
                mirrorZ = channel.MirrorAboutLocalZ;
            }
            else if (profile is ZSectionProfile zSection)
            {
                mirrorZ = zSection.MirrorAboutLocalZ;
            }
            else if (profile is TSectionProfile tee)
            {
                mirrorY = tee.MirrorAboutLocalY;
            }
            else if (profile is TaperedProfile tapered)
            {
                foreach (IProfile subProfile in tapered.Profiles.Values)
                {
                    bool subMirrorZ;
                    bool subMirrorY;

                    GetMirrorFlags(subProfile, out subMirrorZ, out subMirrorY);

                    mirrorZ |= subMirrorZ;
                    mirrorY |= subMirrorY;
                }
            }
        }
    }
}