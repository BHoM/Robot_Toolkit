/*
 * This file is part of the Buildings and Habitats object Model (BHoM)
 * Copyright (c) 2015 - 2027, the respective contributors. All rights reserved.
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
using BH.oM.Adapters.Robot;
using BH.oM.Base.Attributes;

namespace BH.Engine.Adapters.Robot
{
    public static partial class Create
    {
        /***************************************************/
        /****           Public Constructors             ****/
        /***************************************************/

        [Description("Creates a DatabaseSettings object defining which Robot material and section databases to use.")]
        [Input("materialDB", "The material database to use in Robot.")]
        [Input("sectionDB", "The section database to use in Robot.")]
        [Output("databaseSettings", "The DatabaseSettings object for use with the Robot adapter.")]
        public static DatabaseSettings DatabaseSettings(MaterialDB materialDB = MaterialDB.British,
                                                        SectionDB sectionDB = SectionDB.UKST)
        {
            DatabaseSettings databaseSettings = new DatabaseSettings();
            databaseSettings.MaterialDatabase = materialDB;
            databaseSettings.SectionDatabase = sectionDB;
                      
            return databaseSettings;
        }

        /***************************************************/

        [Description("Creates a DatabaseSettings object defining which Robot material and section databases to use, specified by name strings.")]
        [Input("materialDB", "The name of the material database to use in Robot.")]
        [Input("sectionDB", "The name of the section database to use in Robot.")]
        [Output("databaseSettings", "The DatabaseSettings object for use with the Robot adapter.")]
        public static DatabaseSettings DatabaseSettings(string materialDB = "British",
                                                        string sectionDB = "UKST")
        {
            DatabaseSettings databaseSettings = new DatabaseSettings();

            MaterialDB mat_enum = 0;
            if (Enum.TryParse(materialDB, true, out mat_enum))
                databaseSettings.MaterialDatabase = (MaterialDB)mat_enum;

            SectionDB sec_enum = 0;
            if (Enum.TryParse(sectionDB, true, out sec_enum))
                databaseSettings.SectionDatabase = (SectionDB)sec_enum;

            return databaseSettings;
        }

        /***************************************************/

    }
}








