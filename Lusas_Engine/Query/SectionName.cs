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

using BH.oM.Structure.SectionProperties;
using BH.oM.Spatial.ShapeProfiles;
using BH.oM.Base.Attributes;
using System.ComponentModel;

namespace BH.Engine.Lusas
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

            // Preserve names explicitly assigned by the user.
           string name = !string.IsNullOrWhiteSpace(section.Name)
                ? section.Name
                : ((dynamic)section).DescriptionOrName();

            if (section is IGeometricalSection geometricalSection)
            {
                IProfile profile = geometricalSection.SectionProfile;

                if (profile is AngleProfile angle)
                {
                    if (angle.MirrorAboutLocalZ)
                        name += " MirrorZ";

                    if (angle.MirrorAboutLocalY)
                        name += " MirrorY";
                }
                else if (profile is ChannelProfile channel)
                {
                    if (channel.MirrorAboutLocalZ)
                        name += " MirrorZ";
                }
                else if (profile is ZSectionProfile zSection)
                {
                    if (zSection.MirrorAboutLocalZ)
                        name += " MirrorZ";
                }
                else if (profile is TSectionProfile tee)
                {
                    if (tee.MirrorAboutLocalY)
                        name += " MirrorY";
                }
                else if (profile is TaperedProfile tapered)
                {
                    foreach (IProfile subProfile in tapered.Profiles.Values)
                    {
                        if (subProfile is AngleProfile taperedAngle)
                        {
                            if (taperedAngle.MirrorAboutLocalZ && !name.Contains(" MirrorZ"))
                                name += " MirrorZ";

                            if (taperedAngle.MirrorAboutLocalY && !name.Contains(" MirrorY"))
                                name += " MirrorY";
                        }
                        else if (subProfile is ChannelProfile taperedChannel)
                        {
                            if (taperedChannel.MirrorAboutLocalZ && !name.Contains(" MirrorZ"))
                                name += " MirrorZ";
                        }
                        else if (subProfile is ZSectionProfile taperedZSection)
                        {
                            if (taperedZSection.MirrorAboutLocalZ && !name.Contains(" MirrorZ"))
                                name += " MirrorZ";
                        }
                        else if (subProfile is TSectionProfile taperedTee)
                        {
                            if (taperedTee.MirrorAboutLocalY && !name.Contains(" MirrorY"))
                                name += " MirrorY";
                        }

                    }
                }
            }
            

            return name;
        }
    }
}