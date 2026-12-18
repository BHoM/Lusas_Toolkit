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

using BH.oM.Base;
using BH.oM.Spatial.ShapeProfiles;

namespace BH.Engine.Adapters.Lusas
{
    internal static class SectionOrientation
    {
        // LUSAS mirror option indices:
        // 0 = none, 1 = mirror about Y, 2 = mirror about Z.
        private const int c_MirrorNone = 0;
        private const int c_MirrorAboutY = 1; //Included for interpreting LUSAS orientation during pull.
        private const int c_MirrorAboutZ = 2;

        // LUSAS rotation option indices:
        // 0 = 0 degrees, 2 = 180 degrees.
        private const int c_RotationNone = 0;
        private const int c_Rotation180 = 2;

        // Converts BHoM profile mirror flags to LUSAS rotation and mirror options.
        // Item1 = LUSAS rotation, Item2 = LUSAS mirror.
        internal static Output<int, int> ILusasOrientation(this IProfile profile)
        {
            return LusasOrientation(profile as dynamic);
        }

        private static Output<int, int> LusasOrientation(AngleProfile profile)
        {
            // LUSAS's default orientation corresponds to a BHoM angle mirrored about its local Z-axis.
            return new Output<int, int>
            {
                Item1 = profile.MirrorAboutLocalY
                    ? c_Rotation180
                    : c_RotationNone,

                Item2 = profile.MirrorAboutLocalZ == profile.MirrorAboutLocalY
                    ? c_MirrorAboutZ
                    : c_MirrorNone
            };
        }

        private static Output<int, int> LusasOrientation(ChannelProfile profile)
        {
            return new Output<int, int>
            {
                Item1 = c_RotationNone,

                Item2 = profile.MirrorAboutLocalZ
                    ? c_MirrorNone
                    : c_MirrorAboutZ
            };
        }

        private static Output<int, int> LusasOrientation(ZSectionProfile profile)
        {
            return new Output<int, int>
            {
                Item1 = c_RotationNone,

                Item2 = profile.MirrorAboutLocalZ
                    ? c_MirrorNone
                    : c_MirrorAboutZ
            };
        }

        private static Output<int, int> LusasOrientation(TSectionProfile profile)
        {
            return new Output<int, int>
            {
                Item1 = profile.MirrorAboutLocalY
                    ? c_Rotation180
                    : c_RotationNone,

                Item2 = c_MirrorNone
            };
        }

        private static Output<int, int> LusasOrientation(IProfile profile)
        {
            // No orientation adjustment is required for other profile types.
            return new Output<int, int>
            {
                Item1 = c_RotationNone,
                Item2 = c_MirrorNone
            };
        }

        // Converts LUSAS rotation and mirror flags back to BHoM profile mirror flags.
        internal static Output<bool, bool> BHoMMirrorFlags(int sectionType, int rotation, int mirror)
        {
            bool mirrorZ = mirror == c_MirrorAboutZ;
            bool mirrorY = mirror == c_MirrorAboutY;
            bool rotated180 = rotation == c_Rotation180;

            bool bhomMirrorZ = !(rotated180 ^ mirrorZ);
            bool bhomMirrorY = rotated180 ^ mirrorY;

            switch (sectionType)
            {
                case 7: // Angle
                    return new Output<bool, bool>
                    {
                        Item1 = bhomMirrorZ,
                        Item2 = bhomMirrorY
                    };

                case 8: // Tee
                    return new Output<bool, bool>
                    {
                        Item1 = false,
                        Item2 = bhomMirrorY
                    };

                case 10: // Channel
                    return new Output<bool, bool>
                    {
                        Item1 = bhomMirrorZ,
                        Item2 = false
                    };

                case 16: // Z-section
                    return new Output<bool, bool>
                    {
                        Item1 = bhomMirrorZ ^ bhomMirrorY,
                        Item2 = false
                    };

                default:
                    return new Output<bool, bool>
                    {
                        Item1 = false,
                        Item2 = false
                    };
            }
        }

    }

}