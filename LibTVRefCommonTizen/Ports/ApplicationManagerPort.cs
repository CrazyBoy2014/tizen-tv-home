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
using LibTVRefCommmonPortable.Utils;

namespace LibTVRefCommonTizen.Ports
{
    public class ApplicationManagerPort : IApplicationManagerAPIs
    {
        public ApplicationManagerPort()
        {
            ApplicationManager.ApplicationLaunched += new EventHandler<ApplicationLaunchedEventArgs>(OnApplicationLaunched);
        }

        void OnApplicationLaunched(object sender, EventArgs args)
        {
            ApplicationLaunchedEventArgs launchedEventArgs = args as ApplicationLaunchedEventArgs;
            DebuggingUtils.Dbg(launchedEventArgs.ApplicationInfo.Label.ToString() + " launched");
        }

        public async Task<Dictionary<string, string[]>> GetRecentApplications()
        {
            // RUA가 지원되지 않으므로 일단 설치된 app들을 가져와 본다
            // TODO: RUA로 대체한다
            Dictionary<string, string[]> resultList = new Dictionary<string, string[]>();
            var applicationList = await ApplicationManager.GetInstalledApplicationsAsync();
            string[] result;

            foreach (ApplicationInfo appInfo in applicationList)
            {
                result = new string[3];

                result[0] = (appInfo.Label != null) ? appInfo.Label : null;
                result[1] = (appInfo.ApplicationId != null) ? appInfo.ApplicationId : null;
                result[2] = (System.IO.File.Exists(appInfo.IconPath)) ? appInfo.IconPath : "AppIcon.png";
                resultList.Add(appInfo.ApplicationId, result);
            }

            return resultList;
        }

        public Dictionary<string, string> GetInstalledApplication(string applicationId)
        {
            Dictionary<string, string> result = null;
            ApplicationInfo appInfo = null;
            string[] icons = { "ic_black.png", "ic_blue.png", "ic_green.png", "ic_red.png", "ic_yellow.png", "AppIcon.png" };
            Random random = new Random();

            try
            {
                appInfo = ApplicationManager.GetInstalledApplication(applicationId);
                if (appInfo == null)
                {
                    DebuggingPort.D("GetInstalledApplication failed");
                    return null;
                }

                result = new Dictionary<string, string>();
                result.Add("Label", appInfo.Label);
                result.Add("ApplicationId", appInfo.ApplicationId);
                result.Add("IconPath", (System.IO.File.Exists(appInfo.IconPath)) ? appInfo.IconPath : icons[random.Next(0, 6)]);
            }
            catch (Exception exception)
            {
                DebuggingPort.E("Exception " + applicationId + " :" + exception.Message);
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

                if (task == null)
                {
                    DebuggingPort.D("GetInstalledApplication failed");
                    return null;
                }

                IEnumerable<ApplicationInfo> installedList = await task;

                foreach (var appInfo in installedList)
                {
                    DebuggingPort.D("-------------------------------------");
                    DebuggingPort.D("TRY" + appInfo.ToString());
                    if (appInfo.IsNoDisplay)
                    {
                        continue;
                    }

                    Package pkgInfo = PackageManager.GetPackage(appInfo.PackageId);
                    if (pkgInfo == null)
                    {
                        continue;
                    }

                    DebuggingPort.D("TRY" + pkgInfo.ToString());

                    if (pkgInfo.IsSystemPackage)
                    {
                        continue;
                    }

                    DebuggingPort.D("ADD" + appInfo.ToString());


                    result = new string[3];

                    result[0] = (appInfo.Label != null) ? appInfo.Label : null;
                    result[1] = (appInfo.ApplicationId != null) ? appInfo.ApplicationId : null;
                    result[2] = (System.IO.File.Exists(appInfo.IconPath)) ? appInfo.IconPath : "AppIcon.png";
                    resultList.Add(appInfo.ApplicationId, result);
                }

                return resultList;
            }
            catch (Exception exception)
            {
                DebuggingPort.E(exception.Message);
                return null;
            }
        }
    }
}