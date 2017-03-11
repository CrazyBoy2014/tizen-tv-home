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

using LibTVRefCommmonPortable.Utils;
using Xamarin.Forms;

namespace LibTVRefCommmonPortable.Utils
{
    public sealed class PackageManagerUtils
    {
        public static Dictionary<string, string[]> GetPackageList()
        {
            if (DependencyService.Get<IPackageManager>() == null)
            {
                return new Dictionary<string, string[]>();
            }

            return DependencyService.Get<IPackageManager>().GetPackageList();
        }

        public static string GetPackage(string PkgID)
        {
            if (DependencyService.Get<IPackageManager>() == null)
            {
                return "";
            }

            return DependencyService.Get<IPackageManager>().GetPackage(PkgID);
        }

        public static bool UninstallPackage(string pkgID)
        {
            if (DependencyService.Get<IPackageManager>() == null)
            {
                return false;
            }

            return DependencyService.Get<IPackageManager>().UninstallPackage(pkgID);
        }

        public static bool UninstallPackageByAppID(string appID)
        {
            if (DependencyService.Get<IPackageManager>() == null)
            {
                return false;
            }

            return DependencyService.Get<IPackageManager>().UninstallPackageByAppID(appID);
        }
    }
}
