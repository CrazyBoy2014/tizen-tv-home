/*
 * Copyright (c) 2017 Samsung Electronics Co., Ltd
 *
 * Licensed under the Flora License, Version 1.1 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://floralicense.org/license/
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

using System;

namespace LibTVRefCommonPortable.Utils
{
    /// <summary>
    /// A class provides Size metric related functions
    /// </summary>
    public class SizeUtils
    {
        /// <summary>
        /// Base Screen Height
        /// </summary>
        private static int baseScreenWidth = 1920;

        /// <summary>
        /// Base Screen Height
        /// </summary>
        public static int BaseScreenWidth
        {
            get
            {
                return baseScreenWidth;
            }
        }

        /// <summary>
        /// Base Screen Height
        /// </summary>
        private static int baseScreenHeight = 1080;

        /// <summary>
        /// Base Screen Height
        /// </summary>
        public static int BaseScreenHeight
        {
            get
            {
                return baseScreenHeight;
            }
        }


        /// <summary>
        /// Screen Height
        /// </summary>
        public static int ScreenHeight { set; get; }

        /// <summary>
        /// Screen Width
        /// </summary>
        public static int ScreenWidth { set; get; }

        /// <summary>
        /// Font Scale ratio
        /// </summary>
        public static double ScaleRatio { set; get; }

        /// <summary>
        /// A method provides a converted height size.
        /// </summary>
        /// <param name="heightBaseSize">A height value in BaseScreen ratio</param>
        /// <returns>A date</returns>
        public static int GetHeightSize(int heightBaseSize)
        {
            return Convert.ToInt32((double)((double)heightBaseSize / (double)BaseScreenHeight) * (double)(ScreenHeight));
        }

        /// <summary>
        /// A method provides a converted width size.
        /// </summary>
        /// <param name="widthBaseSize">A width value in BaseScreen ratio</param>
        /// <returns>A date</returns>
        public static int GetWidthSize(int widthBaseSize)
        {
            return Convert.ToInt32((double)((double)widthBaseSize / (double)BaseScreenWidth) * (double)(ScreenWidth));
        }

        /// <summary>
        /// A method provides a converted font size.
        /// </summary>
        /// <param name="fontBaseSize">A base font size value in BaseScreen ratio</param>
        /// <returns>A date</returns>
        public static int GetFontSize(int fontBaseSize)
        {
            return Convert.ToInt32(((double)((double)fontBaseSize / (double)BaseScreenHeight) * (double)(ScreenHeight)) * ScaleRatio);
        }
    }
}
