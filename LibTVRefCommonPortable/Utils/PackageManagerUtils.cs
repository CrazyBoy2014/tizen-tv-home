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
using Xamarin.Forms;

namespace LibTVRefCommonPortable.Utils
{
    /// <summary>
    /// A class for package manager function.
    /// </summary>
    public sealed class PackageManagerUtils
    {
        /// <summary>
        /// A method provides installed package list.
        /// </summary>
        /// <returns>A package list</returns>
        public static Dictionary<string, string[]> GetPackageList()
        {
            if (DependencyService.Get<IPackageManager>() == null)
            {
                return new Dictionary<string, string[]>();
            }

            return DependencyService.Get<IPackageManager>().GetPackageList();
        }

        /// <summary>
        /// A method provides a detail information (TBD)
        /// </summary>
        /// <param name="pkgID">A package ID</param>
        /// <returns>A package label</returns>
        public static string GetPackageLabel(string pkgID)
        {
            if (DependencyService.Get<IPackageManager>() == null)
            {
                return null;
            }

            return DependencyService.Get<IPackageManager>().GetPackageLabel(pkgID);
        }

        /// <summary>
        /// Gets the pacakge ID by the app ID
        /// </summary>
        /// <param name="appID">The app ID to get</param>
        /// <returns>The pacakge ID that contains given app ID</returns>
        public static string GetPackageIDByAppID(string appID)
        {
            if (DependencyService.Get<IPackageManager>() == null)
            {
                return null;
            }

            return DependencyService.Get<IPackageManager>().GetPackageIDByAppID(appID);
        }

        /// <summary>
        /// A method removes the package.
        /// </summary>
        /// <param name="pkgID">A package ID</param>
        /// <returns>A status of uninstall</returns>
        public static bool UninstallPackage(string pkgID)
        {
            if (DependencyService.Get<IPackageManager>() == null)
            {
                return false;
            }

            return DependencyService.Get<IPackageManager>().UninstallPackage(pkgID);
        }

        /// <summary>
        /// A method remove the package by using an app ID.
        /// </summary>
        /// <param name="appID">An app ID</param>
        /// <returns>A status of uninstallation</returns>
        public static bool UninstallPackageByAppID(string appID)
        {
            if (DependencyService.Get<IPackageManager>() == null)
            {
                return false;
            }

            return DependencyService.Get<IPackageManager>().UninstallPackageByAppID(appID);
        }

        /// <summary>
        /// Gets applications list by the package ID
        /// </summary>
        /// <param name="pkgID">The package ID to get applications</param>
        /// <returns>The list of applications</returns>
        public static List<string> GetApplicationsByPkgID(string pkgID)
        {
            if (DependencyService.Get<IPackageManager>() == null)
            {
                return null;
            }

            return DependencyService.Get<IPackageManager>().GetApplicationsByPkgID(pkgID);
        }
    }
}
