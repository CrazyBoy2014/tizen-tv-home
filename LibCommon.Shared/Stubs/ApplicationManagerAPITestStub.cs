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
using System.Threading.Tasks;

namespace LibTVRefCommonPortable.Stubs
{
    /// <summary>
    /// A unit testing stub of IApplicationManagerAPIs.
    /// </summary>
    public class ApplicationManagerAPITestStub : IApplicationManagerAPIs
    {
        /// <summary>
        /// A method for removing all recent applications
        /// </summary>
        public void DeleteAllRecentApplication()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// A method for removing the specified recent application
        /// </summary>
        /// <param name="appId">An application ID</param>
        public void DeleteRecentApplication(string appId)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// A method provides installed application list.
        /// </summary>
        /// <returns>An installed application list</returns>
        public Task<IEnumerable<InstalledApp>> GetAllInstalledApplication()
        {
            return Task.Run(() =>
            {
                List<InstalledApp> installedApps = new List<InstalledApp>();

                installedApps.Add(new InstalledApp
                {
                    Applabel = "app1",
                    AppID = "app1",
                    IconPath = "path/app1",
                    InstalledTime = new DateTime(2017, 05, 02),
                });

                installedApps.Add(new InstalledApp
                {
                    Applabel = "app2.removable",
                    AppID = "app2.removable",
                    IconPath = "path/app2",
                    InstalledTime = new DateTime(2017, 05, 02),
                });

                installedApps.Add(new InstalledApp
                {
                    Applabel = "invalid.app3.noid",
                    IconPath = "path/app3",
                    InstalledTime = new DateTime(2017, 05, 02),
                });

                installedApps.Add(new InstalledApp
                {
                    Applabel = "app4.noicon",
                    AppID = "app4.noicon",
                    InstalledTime = new DateTime(2017, 05, 02),
                });

                installedApps.Add(new InstalledApp
                {
                    Applabel = "app5.nolabel",
                    AppID = "app5.nolabel",
                    IconPath = "path/app5",
                    InstalledTime = new DateTime(2017, 05, 02),
                });

                installedApps.Add(new InstalledApp
                {
                    Applabel = "invalid.org.tizen.xahome",
                    AppID = "org.tizen.xahome",
                    IconPath = "path/app3",
                    InstalledTime = new DateTime(2017, 05, 02),
                });

                installedApps.Add(new InstalledApp
                {
                    Applabel = "invalid.org.tizen.xaapps",
                    AppID = "org.tizen.xaapps",
                    IconPath = "path/app4",
                    InstalledTime = new DateTime(2017, 05, 02),
                });

                installedApps.Add(new InstalledApp
                {
                    Applabel = "invalid.org.tizen.xamediahub",
                    AppID = "org.tizen.xamediahub",
                    IconPath = "path/app5",
                    InstalledTime = new DateTime(2017, 05, 02),
                });

                installedApps.Add(new InstalledApp
                {
                    Applabel = "invalid.org.tizen.settings",
                    AppID = "org.tizen.settings",
                    IconPath = "path/app6",
                    InstalledTime = new DateTime(2017, 05, 02),
                });

                return (IEnumerable<InstalledApp>)installedApps;
            });
        }

        /// <summary>
        /// Gets the app ID by the app label
        /// </summary>
        /// <param name="appLabel">the app label to get</param>
        /// <returns>the app ID of the app label</returns>
        public Task<string> GetAppIDbyAppLabel(string appLabel)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Checks whether application is removable
        /// </summary>
        /// <param name="appID">The app ID to get</param>
        /// <returns>If the application is removable, true; otherwise, false</returns>
        public bool GetAppInfoRemovable(string appID)
        {
            return appID.Contains("removable");
        }

        /// <summary>
        /// A method provides application information which is matched with the given app ID.
        /// </summary>
        /// <param name="applicationId">An application ID</param>
        /// <returns>An installed application information</returns>
        public InstalledApp GetInstalledApplication(string applicationId)
        {
            return new InstalledApp
            {
                AppID = applicationId,
                Applabel = applicationId,
                IconPath = "path/" + applicationId,
                InstalledTime = DateUtils.GetRandomDate(),
            };
        }

        /// <summary>
        /// A method provides a recent application list.
        /// </summary>
        /// <returns>A Recent application list.</returns>
        public IEnumerable<RecentApp> GetRecentApplications()
        {
            IList<RecentApp> testData = new List<RecentApp>();

            testData.Add(new RecentApp
            {
                InstanceID = "recentapp1",
                InstanceLabel = "recentapp1",
                AppID = "org.tizen.recentapp1",
                Applabel = "recentapp1",
                IconPath = "/test/recentapp1",
                LaunchedTime = new DateTime(2014, 11, 12),
                Uri = "uri/recentapp1",
                ScreenShot = "screenshot/recentapp1",
            });
            testData.Add(new RecentApp
            {
                InstanceID = "recentapp2.noscreenshot",
                InstanceLabel = "recentapp2.noscreenshot",
                AppID = "org.tizen.recentapp2.noscreenshot",
                Applabel = "recentapp2.noscreenshot",
                IconPath = "/test/recentapp2",
                LaunchedTime = new DateTime(2014, 11, 12),
                Uri = "uri/recentapp2",
            });
            testData.Add(new RecentApp
            {
                InstanceID = "invalid.recentapp3.nolabel",
                AppID = "invalid.org.tizen.recentapp3.nolabel",
                IconPath = "/test/recentapp3",
                LaunchedTime = new DateTime(2014, 11, 12),
                Uri = "uri/recentapp3",
                ScreenShot = "screenshot/recentapp3",
            });
            testData.Add(new RecentApp
            {
                InstanceID = "invalid.recentapp4.notime",
                AppID = "invalid.org.tizen.recentapp4.notime",
                Applabel = "recentapp4.notime",
                IconPath = "/test/recentapp4",
                Uri = "uri/recentapp4",
                ScreenShot = "screenshot/recentapp4",
            });
            testData.Add(new RecentApp
            {
                InstanceID = "recentapp5",
                InstanceLabel = "recentapp5",
                AppID = "org.tizen.recentapp5",
                Applabel = "recentapp5",
                IconPath = "/test/recentapp5",
                LaunchedTime = new DateTime(2017, 05, 02),
                Uri = "uri/recentapp5",
                ScreenShot = "screenshot/recentapp5",
            });
            testData.Add(new RecentApp
            {
                InstanceID = "recentapp6",
                InstanceLabel = "recentapp6",
                AppID = "org.tizen.recentapp6",
                Applabel = "recentapp6",
                IconPath = "/test/recentapp6",
                LaunchedTime = new DateTime(2017, 02, 26),
                Uri = "uri/recentapp6",
                ScreenShot = "screenshot/recentapp6",
            });
            testData.Add(new RecentApp
            {
                InstanceID = "recentapp7",
                InstanceLabel = "recentapp7",
                AppID = "org.tizen.recentapp7",
                Applabel = "recentapp7",
                IconPath = "/test/recentapp7",
                LaunchedTime = new DateTime(2016, 04, 25),
                Uri = "uri/recentapp7",
                ScreenShot = "screenshot/recentapp7",
            });

            return testData;
        }
    }
}
