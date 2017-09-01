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
using System.Collections.Generic;

namespace LibTVRefCommonPortable.Utils
{
    /// <summary>
    /// An information of recently played media content
    /// </summary>
    public struct RecentlyPlayedMedia
    {
        /// <summary>
        /// An ID of media content
        /// </summary>
        public string MediaId;

        /// <summary>
        /// A path of media content thumbnail
        /// </summary>
        public string ThumbnailPath;

        /// <summary>
        /// A path of media content
        /// </summary>
        public string FilePath;

        /// <summary>
        /// A title of media content
        /// </summary>
        public string DisplayName;

        /// <summary>
        /// Last played time of media content
        /// </summary>
        public DateTime PlayedAt;
    }

    /// <summary>
    /// An interface for getting recently played media contents.
    /// </summary>
    public interface IMediaContentAPIs
    {
        /// <summary>
        /// A method for getting recently played media content list
        /// </summary>
        /// <param name="limitation">Maximum count of list</param>
        /// <returns>The recently played media content list</returns>
        IEnumerable<RecentlyPlayedMedia> GetRecentlyPlayedMedia(int limitation);
    }
}
