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
using System.Threading.Tasks;

namespace LibTVRefCommonPortable.Utils
{
    /// <summary>
    /// A class to store RecentApp information.
    /// </summary>
    public class RecentApp
    {
        /// <summary>
        /// A Recent instance ID
        /// </summary>
        public String InstanceID;

        /// <summary>
        /// A Recent instance label
        /// </summary>
        public String InstanceLabel;

        /// <summary>
        /// An app ID
        /// </summary>
        public String AppID;

        /// <summary>
        /// An app label
        /// </summary>
        public String Applabel;

        /// <summary>
        /// An app icon path
        /// </summary>
        public String IconPath;

        /// <summary>
        /// A last launched date
        /// </summary>
        public DateTime LaunchedTime;

        /// <summary>
        /// A URI of accessible content if the Recent is a content.
        /// </summary>
        public String Uri;

        /// <summary>
        /// A File Path of screenshot of the recent app or recent content.
        /// </summary>
        public String ScreenShot;
    }

    /// <summary>
    /// A class to store installed app information.
    /// </summary>
    public class InstalledApp
    {
        /// <summary>
        /// An app ID
        /// </summary>
        public String AppID;

        /// <summary>
        /// An app label
        /// </summary>
        public String Applabel;

        /// <summary>
        /// An app icon path
        /// </summary>
        public String IconPath;

        /// <summary>
        /// A installed date
        /// </summary>
        public DateTime InstalledTime;
    }

    /// <summary>
    /// An interface for Application Manager feature
    /// </summary>
    public interface IApplicationManagerAPIs
    {
        /// <summary>
        /// A method provides installed application list.
        /// </summary>
        /// <returns>An installed application list</returns>
        Task<IEnumerable<InstalledApp>> GetAllInstalledApplication();

        /// <summary>
        /// A method provides a recent application list.
        /// </summary>
        /// <returns>A Recent application list.</returns>
        IEnumerable<RecentApp> GetRecentApplications();

        /// <summary>
        /// A method provides application information which is matched with the given app ID.
        /// </summary>
        /// <param name="applicationId">An application ID</param>
        /// <returns>An installed application information</returns>
        InstalledApp GetInstalledApplication(string applicationId);

        /// <summary>
        /// A method for removing all recent applications
        /// </summary>
        void DeleteAllRecentApplication();

        /// <summary>
        /// A method for removing the specified recent application
        /// </summary>
        /// <param name="appId">An application ID</param>
        void DeleteRecentApplication(string appId);

        /// <summary>
        /// Checks whether application is removable
        /// </summary>
        /// <param name="appID">The app ID to get</param>
        /// <returns>If the application is removable, true; otherwise, false</returns>
        bool GetAppInfoRemovable(string appID);

        /// <summary>
        /// Gets the app ID by the app label
        /// </summary>
        /// <param name="appLabel">the app label to get</param>
        /// <returns>the app ID of the app label</returns>
        Task<string> GetAppIDbyAppLabel(string appLabel);
    }
}
