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
using Tizen.Applications;
using LibTVRefCommonPortable.Utils;

namespace LibTVRefCommonTizen.Ports
{
    /// <summary>
    /// Handles the ApplicationsManager APIs
    /// </summary>
    public class ApplicationManagerPort : IApplicationManagerAPIs
    {
        /// <summary>
        /// Defines the default app icon
        /// If the app icon is not exist, shows the default app icon
        /// </summary>
        private static String DefaultAppIcon = "AppIcon.png";

        /// <summary>
        /// The constructor of this class
        /// Adds the EventHandler for ApplicationLaunched
        /// </summary>
        public ApplicationManagerPort()
        {
            ApplicationManager.ApplicationLaunched += new EventHandler<ApplicationLaunchedEventArgs>(OnApplicationLaunched);
        }

        /// <summary>
        /// Arguments for the event that is raised when the application is launched
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="args">An object that contains no event data</param>
        /// <remarks>
        /// https://msdn.microsoft.com/en-us/library/system.eventhandler(v=vs.110).aspx
        /// </remarks>
        void OnApplicationLaunched(object sender, EventArgs args)
        {
            ApplicationLaunchedEventArgs launchedEventArgs = args as ApplicationLaunchedEventArgs;
            DebuggingUtils.Dbg(launchedEventArgs.ApplicationRunningContext.ApplicationId + " launched");
        }

        /// <summary>
        /// Clears all recent applications
        /// </summary>
        public void DeleteAllRecentApplication()
        {
            RecentApplicationControl.DeleteAll();
        }

        /// <summary>
        /// Removes the specified application with the app ID
        /// </summary>
        /// <param name="appId">An alication ID that is removed</param>
        public void DeleteRecentApplication(string appId)
        {
            IEnumerable<RecentApplicationInfo> recentApps = ApplicationManager.GetRecentApplications();
            string pkgId = PackageManager.GetPackageIdByApplicationId(appId);

            foreach (var item in recentApps)
            {
                if (item.PackageId.Equals(pkgId))
                {
                    RecentApplicationControl controller = item.Controller;
                    controller.Delete();
                }
            }
        }

        /// <summary>
        /// Gets the information of the recent applications
        /// </summary>
        /// <returns>The list of the recent applications</returns>
        public IEnumerable<RecentApp> GetRecentApplications()
        {
            List<RecentApp> resultList = new List<RecentApp>();
            try
            {
                IEnumerable<RecentApplicationInfo> recentApps = ApplicationManager.GetRecentApplications();

                foreach (var app in recentApps)
                {
                    if (app.IsNoDisplay ||
                        app.ApplicationId == null ||
                        app.ApplicationId.Length < 1)
                    {
                        continue;
                    }

                    resultList.Add(new RecentApp()
                    {
                        InstanceID = app.InstanceId,
                        InstanceLabel = app.InstanceName,
                        AppID = app.ApplicationId,
                        Applabel = (app.Label == null || app.Label.Length < 1) ? "No Name" : app.Label,
                        IconPath = app.IconPath,
                        LaunchedTime = app.LaunchTime,
                        Uri = app.Uri,
                    });
                }
            }
            catch (InvalidOperationException)
            {
                DebuggingUtils.Err("Failed to get the information of the recent applications");
                return null;
            }

            return resultList;
        }

        /// <summary>
        /// Gets the information of the specified application with the app ID
        /// </summary>
        /// <param name="appID">The app Id to get</param>
        /// <returns>The information of the installed application</returns>
        public Dictionary<string, string> GetInstalledApplication(string appID)
        {
            Dictionary<string, string> result = null;
            ApplicationInfo appInfo = null;

            try
            {
                appInfo = ApplicationManager.GetInstalledApplication(appID);
                if (appInfo == null)
                {
                    DbgPort.D("GetInstalledApplication failed");
                    return null;
                }

                result = new Dictionary<string, string>();
                result.Add("Label", appInfo.Label);
                result.Add("ApplicationId", appInfo.ApplicationId);
                result.Add("IconPath", (System.IO.File.Exists(appInfo.IconPath)) ? appInfo.IconPath : DefaultAppIcon);
            }
            catch (Exception exception)
            {
                DbgPort.E("Failed to get the installed application(" + appID + ") :" + exception.Message);
                return null;
            }

            return result;
        }

        /// <summary>
        /// Gets the information of the installed applications asynchronously
        /// </summary>
        /// <returns>The list of the installed applications</returns>
        public async Task<Dictionary<string, string[]>> GetAllInstalledApplication()
        {
            try
            {
                Dictionary<string, string[]> resultList = new Dictionary<string, string[]>();
                Task<IEnumerable<ApplicationInfo>> task = ApplicationManager.GetInstalledApplicationsAsync();
                string[] result;

                IEnumerable<ApplicationInfo> installedList = await task;

                foreach (var appInfo in installedList)
                {
                    if (appInfo.Label == null ||
                    appInfo.ApplicationId == null ||
                    appInfo.IsNoDisplay)
                    {
                        continue;
                    }

                    Package pkgInfo = PackageManager.GetPackage(appInfo.PackageId);
                    if (pkgInfo == null)
                    {
                        continue;
                    }

                    if (pkgInfo.IsSystemPackage)
                    {
                        continue;
                    }

                    result = new string[4];

                    result[0] = appInfo.Label;
                    result[1] = appInfo.ApplicationId;
                    result[2] = (System.IO.File.Exists(appInfo.IconPath)) ? appInfo.IconPath : DefaultAppIcon;
                    result[3] = "" + pkgInfo.InstalledTime;
                    resultList.Add(appInfo.ApplicationId, result);
                }

                return resultList;
            }
            catch (Exception exception)
            {
                DbgPort.E("Failed to get the all installed applications : " + exception.Message);
                return null;
            }
        }

        /// <summary>
        /// Checks whether application is removable
        /// </summary>
        /// <param name="appID">The app ID to get</param>
        /// <returns>If the application is removable, true; otherwise, false</returns>
        public bool GetAppInfoRemovable(string appID)
        {
            ApplicationInfo appInfo = null;

            try
            {
                appInfo = ApplicationManager.GetInstalledApplication(appID);
                if (appInfo == null)
                {
                    DbgPort.D("Failed to get the installed application(" + appID + ")");
                    return false;
                }

                return !appInfo.IsPreload;
            }
            catch (Exception exception)
            {
                DbgPort.E("Failed to get the installed application(" + appID + ") :" + exception.Message);
                return false;
            }
        }

        /// <summary>
        /// Gets the app ID by the app label
        /// </summary>
        /// <param name="appLabel">the app label to get</param>
        /// <returns>the app ID of the app label</returns>
        public async Task<string> GetAppIDbyAppLabel(string appLabel)
        {
            IEnumerable<ApplicationInfo> installedList = await ApplicationManager.GetInstalledApplicationsAsync();

            foreach (var app in installedList)
            {
                if (app.Label.Equals(appLabel))
                {
                    return app.ApplicationId;
                }
            }

            return null;
        }
    }
}