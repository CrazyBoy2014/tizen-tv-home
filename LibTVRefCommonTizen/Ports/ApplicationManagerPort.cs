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
using Xamarin.Forms.Platform.Tizen.Native;
using Tizen;
using Tizen.Applications;
using LibTVRefCommonPortable.Utils;

namespace LibTVRefCommonTizen.Ports
{
    public class ApplicationManagerPort : IApplicationManagerAPIs
    {
        private static String DefaultAppIcon = "AppIcon.png";

        public ApplicationManagerPort()
        {
            ApplicationManager.ApplicationLaunched += new EventHandler<ApplicationLaunchedEventArgs>(OnApplicationLaunched);
        }

        void OnApplicationLaunched(object sender, EventArgs args)
        {
            ApplicationLaunchedEventArgs launchedEventArgs = args as ApplicationLaunchedEventArgs;
            DebuggingUtils.Dbg(launchedEventArgs.ApplicationRunningContext.ApplicationId + " launched");
        }

        public IEnumerable<RecentApp> GetRecentApplications()
        {
            List<RecentApp> resultList = new List<RecentApp>();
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
                    instanceID = app.InstanceId,
                    instanceLabel = app.InstanceName,
                    appID = app.ApplicationId,
                    applabel = (app.Label == null || app.Label.Length < 1) ? "No Name" : app.Label,
                    iconPath = app.IconPath,
                    launchedTime = app.LaunchTime,
                    uri = app.Uri,
                });
            }

            return resultList;
        }

        public Dictionary<string, string> GetInstalledApplication(string applicationId)
        {
            Dictionary<string, string> result = null;
            ApplicationInfo appInfo = null;

            try
            {
                appInfo = ApplicationManager.GetInstalledApplication(applicationId);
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
                DbgPort.E("Exception " + applicationId + " :" + exception.Message);
                return null;
            }

            return result;
        }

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

                    result = new string[3];

                    result[0] = appInfo.Label;
                    result[1] = appInfo.ApplicationId;
                    result[2] = (System.IO.File.Exists(appInfo.IconPath)) ? appInfo.IconPath : DefaultAppIcon;
                    resultList.Add(appInfo.ApplicationId, result);
                }

                return resultList;
            }
            catch (Exception exception)
            {
                DbgPort.E(exception.Message);
                return null;
            }
        }
    }
}