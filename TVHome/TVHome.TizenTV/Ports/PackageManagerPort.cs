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

using TVHome.Utils;

namespace TVHome.TizenTV.Ports
{
    class PackageManagerPort : IPackageManager
    {
        public PackageManagerPort()
        {
            PackageManager.InstallProgressChanged += PackageManager_InstallProgressChanged;
            PackageManager.UninstallProgressChanged += PackageManager_UninstallProgressChanged;
        }

        private void PackageManager_UninstallProgressChanged(object sender, PackageManagerEventArgs e)
        {
            if (e.State == PackageEventState.Completed)
            {
                DebuggingUtils.Dbg("uninstall completed");
            }
        }

        private void PackageManager_InstallProgressChanged(object sender, PackageManagerEventArgs e)
        {
            if (e.State == PackageEventState.Completed)
            {
                DebuggingUtils.Dbg("install completed");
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

                if (item.Label != null)
                {
                    result[0] = item.Label;
                }
                else
                {
                    result[0] = null;
                }

                if (item.Id != null)
                {
                    result[1] = item.Id;
                }
                else
                {
                    result[1] = null;
                }

                if (item.IconPath != null)
                {
                    result[2] = item.IconPath;
                }
                else
                {
                    result[2] = null;
                }

                pkgList.Add(item.Label, result);
            }

            return pkgList;
        }

        public string GetPackage(string PkgID)
        {
            Package tempItem = PackageManager.GetPackage(PkgID);

            if (tempItem != null)
            {
                return tempItem.Label;
            }
            else
            {
                return null;
            }
        }
    }
}