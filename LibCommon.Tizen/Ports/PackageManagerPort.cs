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

using System.Collections.Generic;
using Tizen.Applications;

using LibTVRefCommonPortable.Utils;
using System;

namespace LibTVRefCommonTizen.Ports
{
    /// <summary>
    /// Handles PackageManager APIs
    /// </summary>
    public class PackageManagerPort : IPackageManager
    {
        /// <summary>
        /// An interface for platform notification
        /// </summary>
        private static IPlatformNotification Notification
        {
            get;
            set;
        }

        /// <summary>
        /// The constructor for this class
        /// </summary>
        public PackageManagerPort()
        {

        }

        /// <summary>
        /// Registers a callback function to be invoked when the package is installed or uninstalled
        /// </summary>
        /// <param name="app">The instance of TVApps</param>
        public static void RegisterCallbacks(IPlatformNotification app)
        {
            Notification = app;
            PackageManager.InstallProgressChanged += PackageManager_InstallProgressChanged;
            PackageManager.UninstallProgressChanged += PackageManager_UninstallProgressChanged;
        }

        /// <summary>
        /// Unregisters the callback function
        /// </summary>
        public static void UnregisterCallbacks()
        {
            Notification = null;
            PackageManager.InstallProgressChanged -= PackageManager_InstallProgressChanged;
            PackageManager.UninstallProgressChanged -= PackageManager_UninstallProgressChanged;
        }

        /// <summary>
        /// UninstallProgressChanged event
        /// This event is occurred when a package is getting uninstalled and the progress of the request to the package manager changes
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">An object that contains no event data</param>
        private static void PackageManager_UninstallProgressChanged(object sender, PackageManagerEventArgs e)
        {
            if (e.State == PackageEventState.Completed)
            {
                if (Notification != null)
                {
                    Notification.OnAppUninstalled(e.PackageId);
                }
            }
        }

        /// <summary>
        /// InstallProgressChanged event
        /// This event is occurred when a package is getting installed and the progress of the request to the package manager changes
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">An object that contains no event data</param>
        private static void PackageManager_InstallProgressChanged(object sender, PackageManagerEventArgs e)
        {
            if (e.State == PackageEventState.Completed)
            {
                Notification?.OnAppInstalled(e.PackageId);
            }
        }

        /// <summary>
        /// Retrieves package information of all installed packages
        /// </summary>
        /// <returns>The list of packages</returns>
        public Dictionary<string, string[]> GetPackageList()
        {
            Dictionary<string, string[]> pkgList = new Dictionary<string, string[]>();
            IEnumerable<Package> packages = PackageManager.GetPackages();

            string[] result;

            foreach (var item in packages)
            {
                if (item.Id == null)
                {
                    continue;
                }

                result = new string[3];
                var itemLabel = "No Name";

                if (!string.IsNullOrEmpty(item.Label))
                {
                    itemLabel = item.Label;
                }

                result[0] = itemLabel;
                result[1] = item.Id;
                result[2] = (System.IO.File.Exists(item.IconPath)) ? item.IconPath : "AppIcon.png";

                pkgList.Add(itemLabel, result);
            }

            return pkgList;
        }

        /// <summary>
        /// Gets the package label for the given package
        /// </summary>
        /// <param name="pkgID">The ID of the package</param>
        /// <returns>The package label for the given package ID</returns>
        public string GetPackageLabel(string pkgID)
        {
            try
            {
                Package tempItem = PackageManager.GetPackage(pkgID);

                if(tempItem == null)
                {
                    return null;
                }
                else
                {
                    return tempItem.Label;
                }
            }
            catch (Exception e)
            {
                DbgPort.E("Failed to get package information(" + pkgID + ") : " + e.Message);

                return null;
            }
        }

        /// <summary>
        /// Gets the pacakge ID by the app ID
        /// </summary>
        /// <param name="appID">The app ID to get</param>
        /// <returns>The pacakge ID that contains given app ID</returns>
        public string GetPackageIDByAppID(string appID)
        {
            try
            {
                return PackageManager.GetPackageIdByApplicationId(appID);
            }
            catch (Exception e)
            {
                DbgPort.E("Failed to get the package ID by app ID(" + appID + ") : " + e.Message);

                return null;
            }
        }

        /// <summary>
        /// Uninstalls package with the given package
        /// </summary>
        /// <param name="pkgID">The ID of the package to be uninstalled</param>
        /// <returns>Returns true if uninstalltion request is successful, false otherwise</returns>
        public bool UninstallPackage(string pkgID)
        {
            try
            {
                Package tempItem = PackageManager.GetPackage(pkgID);
                if(tempItem == null)
                {
                    return false;
                }
                else
                {
                    return PackageManager.Uninstall(tempItem.Id, tempItem.PackageType);
                }
            }
            catch (Exception e)
            {
                DbgPort.E("Failed to get package information(" + pkgID + ") : " + e.Message);

                return false;
            }

        }

        /// <summary>
        /// Uninstalls package with the given  app ID
        /// </summary>
        /// <param name="appID">The app ID to be uninstalled<</param>
        /// <returns>Returns true if uninstallation request is successful, false otherwise</returns>
        public bool UninstallPackageByAppID(string appID)
        {
            try
            {
                string pkgID = PackageManager.GetPackageIdByApplicationId(appID);

                return UninstallPackage(pkgID);
            }
            catch (Exception e)
            {
                DbgPort.E("Failed to uninstall by AppID(" + appID + ") : " + e.Message);

                return false;
            }
        }

        /// <summary>
        /// Gets applications list by the package ID
        /// </summary>
        /// <param name="pkgID">The package ID to get applications</param>
        /// <returns>The list of applications</returns>
        public List<string> GetApplicationsByPkgID(string pkgID)
        {
            try
            {
                int index = 0;
                List<string> apps = new List<string>();
                Package pkg = PackageManager.GetPackage(pkgID);
                if(pkg == null)
                {
                    return null;
                }
                IEnumerable<ApplicationInfo> appsList = pkg.GetApplications();
                if (appsList == null)
                {
                    DbgPort.E("Failed to get apps list(" + pkgID + ")");

                    return null;
                }

                foreach (var app in appsList)
                {
                    apps.Add(app.ApplicationId);
                    DbgPort.D("[" + index + "] " + app.ApplicationId);
                    index++;
                }

                return apps;
            }
            catch (Exception e)
            {
                DbgPort.E("Failed to get the package information(" + pkgID + ") : " + e.Message);

                return new List<string>();
            }

        }
    }
}