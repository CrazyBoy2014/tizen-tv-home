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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Tizen;
using Tizen.Applications;

using LibTVRefCommmonPortable.Utils;
using LibTVRefCommonPortable.Utils;

namespace LibTVRefCommonTizen.Ports
{
    public class PackageManagerPort : IPackageManager
    {
        private static IPlatformNotification Notification
        {
            get;
            set;
        }

        public PackageManagerPort()
        {

        }

        public static void RegisterCallbacks(IPlatformNotification app)
        {
            Notification = app;
            PackageManager.InstallProgressChanged += PackageManager_InstallProgressChanged;
            PackageManager.UninstallProgressChanged += PackageManager_UninstallProgressChanged;
        }

        public static void DeregisterCallbacks()
        {
            Notification = null;
            PackageManager.InstallProgressChanged -= PackageManager_InstallProgressChanged;
            PackageManager.UninstallProgressChanged -= PackageManager_UninstallProgressChanged;
        }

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

        private static void PackageManager_InstallProgressChanged(object sender, PackageManagerEventArgs e)
        {
            if (e.State == PackageEventState.Completed)
            {
                if (Notification != null)
                {
                    Notification.OnAppInstalled(e.PackageId);
                }
            }
        }

        public Dictionary<string, string[]> GetPackageList()
        {
            Dictionary<string, string[]> pkgList = new Dictionary<string, string[]>();
            IEnumerable<Package> packages = PackageManager.GetPackages();

            string[] result;

            foreach (var item in packages)
            {
                result = new string[3];

                result[0] = (item.Label != null) ? item.Label : null;
                result[1] = (item.Id != null) ? item.Id : null;
                result[2] = (System.IO.File.Exists(item.IconPath)) ? item.IconPath : "AppIcon.png";

                pkgList.Add(item.Label, result);
            }

            return pkgList;
        }

        public string GetPackage(string PkgID)
        {
            Package tempItem = PackageManager.GetPackage(PkgID);

            return (tempItem != null) ? tempItem.Label : null;
        }

        public bool UninstallPackage(string pkgID)
        {
            Package tempItem = PackageManager.GetPackage(pkgID);
            if (tempItem == null)
            {
                return false;
            }

            return PackageManager.Uninstall(tempItem.Id, tempItem.PackageType);
        }

        public bool UninstallPackageByAppID(string appID)
        {
            string pkgID = PackageManager.GetPackageIdByApplicationId(appID);
            if (pkgID == null ||
                pkgID.Length == 0)
            {
                return false;
            }

            return UninstallPackage(pkgID);
        }
    }
}