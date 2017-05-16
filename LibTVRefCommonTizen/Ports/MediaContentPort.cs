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
using Tizen.Content.MediaContent;
using LibTVRefCommonPortable.Utils;

namespace LibTVRefCommonTizen.Ports
{
    public class MediaContentPort : IMediaContentAPIs
    {
        public MediaContentPort()
        {
            DbgPort.D("MediaContentPort");
            ContentDatabase.Connect();
        }

        public IEnumerable<RecentlyPlayedMedia> GetRecentlyPladyedMedia(int limitation)
        {
            var recentlyPlayedVideos = new List<RecentlyPlayedMedia>();
            var contentFilter = new ContentFilter();

            contentFilter.OrderKey = "MEDIA_LAST_PLAYED_TIME";
            contentFilter.Order = ContentOrder.Desc;
            contentFilter.Condition = "MEDIA_TYPE=1 AND MEDIA_LAST_PLAYED_TIME!=0";
            contentFilter.Offset = 0;
            contentFilter.Count = limitation;

            IEnumerable<MediaInformation> mediaInformations = new List<MediaInformation>();

            try
            {
                mediaInformations = ContentManager.Database.SelectAll<MediaInformation>(contentFilter);
            }
            catch (Exception exception)
            {
                DbgPort.E(exception.Message);
            }

            foreach (var mediaInformation in mediaInformations)
            {
                recentlyPlayedVideos.Add(
                    new RecentlyPlayedMedia()
                    {
                        MediaId = mediaInformation.MediaId,
                        ThumbnailPath = mediaInformation.ThumbnailPath,
                        DisplayName = mediaInformation.DisplayName,
                        PlayedAt = mediaInformation.PlayedAt,
                        FilePath = mediaInformation.FilePath,
                    });
            }

            return recentlyPlayedVideos;
        }
    }
}
