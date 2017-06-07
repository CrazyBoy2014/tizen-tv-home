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
using System.Threading.Tasks;
using Xamarin.Forms;

namespace LibTVRefCommonPortable.Utils
{
    /// <summary>
    /// A class provides application controlling functions
    /// </summary>
    public sealed class ApplicationManagerUtils
    {
        /// <summary>
        /// A instance of platform specific application manager port.
        /// </summary>
        private static IApplicationManagerAPIs applicationManagerAPIs;

        /// <summary>
        /// A instance of ApplicationManagerUtils
        /// </summary>
        private static readonly ApplicationManagerUtils instance = new ApplicationManagerUtils();

        /// <summary>
        /// A getter of ApplicationManagerUtils instance
        /// </summary>
        public static ApplicationManagerUtils Instance
        {
            get
            {
                return instance;
            }
        }

        /// <summary>
        /// A constructor
        /// </summary>
        private ApplicationManagerUtils()
        {
            applicationManagerAPIs = new ApplicationManagerAPITestStub();

            try
            {
                if (DependencyService.Get<IApplicationManagerAPIs>() != null)
                {
                    applicationManagerAPIs = DependencyService.Get<IApplicationManagerAPIs>();
                }
            }
            catch (InvalidOperationException e)
            {
                DebuggingUtils.Err(e.Message);
            }
        }

        /// <summary>
        /// A method for removing all recent applications
        /// </summary>
        public void DeleteAllRecentApplication()
        {
            applicationManagerAPIs.DeleteAllRecentApplication();
        }

        /// <summary>
        /// A method for removing the specified recent application
        /// </summary>
        /// <param name="appId">An application ID</param>
        public void DeleteRecentApplication(string appId)
        {
            applicationManagerAPIs.DeleteRecentApplication(appId);
        }


        /// <summary>
        /// Gets the information of the recent applications
        /// </summary>
        /// <returns>The list of the recent applications</returns>
        public IEnumerable<RecentApp> GetRecentApplications()
        {
            return applicationManagerAPIs.GetRecentApplications();
        }

        /// <summary>
        /// Gets the information of the specified application with the app ID
        /// </summary>
        /// <param name="appID">The app Id to get</param>
        /// <returns>The information of the installed application</returns>
        public InstalledApp GetInstalledApplication(string appID)
        {
            return applicationManagerAPIs.GetInstalledApplication(appID);
        }

        /// <summary>
        /// Gets the information of the installed applications asynchronously
        /// </summary>
        /// <returns>The list of the installed applications</returns>
        public Task<IEnumerable<InstalledApp>> GetAllInstalledApplication()
        {
            return applicationManagerAPIs.GetAllInstalledApplication();
        }

        /// <summary>
        /// Checks whether application is removable
        /// </summary>
        /// <param name="appID">The app ID to get</param>
        /// <returns>If the application is removable, true; otherwise, false</returns>
        public bool GetAppInfoRemovable(string appID)
        {
            return applicationManagerAPIs.GetAppInfoRemovable(appID);
        }

        /// <summary>
        /// Gets the app ID by the app label
        /// </summary>
        /// <param name="appLabel">the app label to get</param>
        /// <returns>the app ID of the app label</returns>
        public Task<string> GetAppIDbyAppLabel(string appLabel)
        {
            return applicationManagerAPIs.GetAppIDbyAppLabel(appLabel);
        }
    }
}
