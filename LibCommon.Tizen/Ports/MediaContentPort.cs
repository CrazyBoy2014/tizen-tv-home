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
    /// <summary>
    /// Handles the MediaContent APIs
    /// </summary>
    public class MediaContentPort : IMediaContentAPIs
    {
        private MediaDatabase mediaDatabase;
        private MediaInfoCommand mediaInfoCommand;
        /// <summary>
        /// The constructor of this class
        /// Connects content database
        /// </summary>
        public MediaContentPort()
        {
            DbgPort.D("MediaContentPort");
            mediaDatabase = new MediaDatabase();
            mediaDatabase.Connect();
            mediaInfoCommand = new MediaInfoCommand(mediaDatabase);
        }

        /// <summary>
        /// A method for getting recently played media content list
        /// </summary>
        /// <param name="limitation">Maximum count of list</param>
        /// <returns>The recently played media content list</returns>
        public IEnumerable<RecentlyPlayedMedia> GetRecentlyPlayedMedia(int limitation)
        {
            var recentlyPlayedVideos = new List<RecentlyPlayedMedia>();
            var selectArguments = new SelectArguments();

            selectArguments.SortOrder = "MEDIA_LAST_PLAYED_TIME";
            //contentFilter.OrderKey = "MEDIA_LAST_PLAYED_TIME";           
            //contentFilter.Order = ContentOrder.Desc;
            selectArguments.FilterExpression = "MEDIA_TYPE=1 AND MEDIA_LAST_PLAYED_TIME!=0";
            selectArguments.StartRowIndex = 0;
            selectArguments.TotalRowCount = limitation;

            IEnumerable<VideoInfo> mediaInformations = new List<VideoInfo>();

            try
            {
                var reader = mediaInfoCommand.SelectMedia(selectArguments);
                while (reader.Read())
                {
                    var videoInfo = reader.Current as VideoInfo;
                    recentlyPlayedVideos.Add(
                        new RecentlyPlayedMedia()
                        {
                            MediaId = videoInfo.Id,
                            ThumbnailPath = videoInfo.ThumbnailPath,
                            DisplayName = videoInfo.DisplayName,
                            //videoInfo.
                            //PlayedAt = videoInfo.PlayedAt,
                            FilePath = videoInfo.Path,
                        });
                }
            }
            catch (Exception exception)
            {
                DbgPort.E(exception.Message);
            }

            return recentlyPlayedVideos;
        }
    }
}
