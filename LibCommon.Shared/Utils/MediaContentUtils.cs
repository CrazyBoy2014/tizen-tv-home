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

using LibTVRefCommonPortable.Stubs;
using System;
using System.Collections.Generic;
using Xamarin.Forms;

namespace LibTVRefCommonPortable.Utils
{
    /// <summary>
    /// A class provides media contents and related functions.
    /// </summary>
    public class MediaContentUtils
    {
        /// <summary>
        /// A instance of IMediaContentAPIs port.
        /// </summary>
        private static IMediaContentAPIs mediaContentAPIs;

        /// <summary>
        /// A instance of MediaContentUtils
        /// </summary>
        private static readonly MediaContentUtils instance = new MediaContentUtils();

        /// <summary>
        /// A property of MediaContentUtils instance.
        /// </summary>
        public static MediaContentUtils Instance
        {
            get
            {
                return instance;
            }
        }

        /// <summary>
        /// A Constructor
        /// </summary>
        private MediaContentUtils()
        {
            mediaContentAPIs = new MediaContentAPITestStub();

            try
            {
                if (DependencyService.Get<IMediaContentAPIs>() != null)
                {
                    mediaContentAPIs = DependencyService.Get<IMediaContentAPIs>();
                }
            }
            catch (InvalidOperationException e)
            {
                DebuggingUtils.Err(e.Message);
            }
        }

        /// <summary>
        /// A method provides media playing history.
        /// </summary>
        /// <param name="limitation">A number of getting media playing history</param>
        /// <returns>A list of played medias.</returns>
        public IEnumerable<RecentlyPlayedMedia> GetRecentlyPlayedMedia(int limitation)
        {
            return mediaContentAPIs.GetRecentlyPlayedMedia(limitation);
        }

    }
}
