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

using LibTVRefCommonPortable.Utils;
using System;
using System.Collections.Generic;

namespace LibTVRefCommonPortable.Stubs
{
    /// <summary>
    /// A unit testing stub for MediaContentUtils
    /// </summary>
    public class MediaContentAPITestStub : IMediaContentAPIs
    {
        /// <summary>
        /// A method for getting recently played media content list
        /// </summary>
        /// <param name="limitation">Maximum count of list</param>
        /// <returns>The recently played media content list</returns>
        public IEnumerable<RecentlyPlayedMedia> GetRecentlyPlayedMedia(int limitation)
        {
            IList<RecentlyPlayedMedia> recentlyPlayed = new List<RecentlyPlayedMedia>();

            recentlyPlayed.Add(new RecentlyPlayedMedia
            {
                MediaId = "id/recent_media1",
                ThumbnailPath = "thumbnail/recent_media1",
                FilePath = "filepath/recent_media1",
                DisplayName = "recent_media1",
                PlayedAt = new DateTime(2017, 05, 22),
            });

            recentlyPlayed.Add(new RecentlyPlayedMedia
            {
                MediaId = "invalid.recent_media2.nofilepath",
                ThumbnailPath = "invalid.recent_media2.nofilepath",
                DisplayName = "invalid.recent_media2.nofilepath",
                PlayedAt = new DateTime(2017, 2, 26),
            });

            recentlyPlayed.Add(new RecentlyPlayedMedia
            {
                MediaId = "id/recent_media3.nothumbnail",
                FilePath = "filepath/recent_media3.nothumbnail",
                DisplayName = "recent_media3.nothumbnail",
                PlayedAt = new DateTime(2016, 4, 25),
            });

            recentlyPlayed.Add(new RecentlyPlayedMedia
            {
                MediaId = "id/recent_media4",
                ThumbnailPath = "thumbnail/recent_media4",
                FilePath = "filepath/recent_media4",
                DisplayName = "recent_media4",
                PlayedAt = new DateTime(2015, 12, 7),
            });

            recentlyPlayed.Add(new RecentlyPlayedMedia
            {
                MediaId = "id/recent_media5",
                ThumbnailPath = "thumbnail/recent_media5",
                FilePath = "filepath/recent_media5",
                DisplayName = "recent_media5",
                PlayedAt = new DateTime(2015, 10, 1),
            });

            recentlyPlayed.Add(new RecentlyPlayedMedia
            {
                MediaId = "id/recent_media6",
                ThumbnailPath = "thumbnail/recent_media6",
                FilePath = "filepath/recent_media6",
                DisplayName = "recent_media6",
                PlayedAt = new DateTime(2015, 3, 3),
            });

            recentlyPlayed.Add(new RecentlyPlayedMedia
            {
                MediaId = "id/recent_media7",
                ThumbnailPath = "thumbnail/recent_media7",
                FilePath = "filepath/recent_media7",
                DisplayName = "recent_media8",
                PlayedAt = new DateTime(2014, 11, 17),
            });

            return recentlyPlayed;
        }
    }
}
