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

using TVHome.Utils;
using Xamarin.Forms;

namespace TVHome.Utils
{
    public sealed class PackageManagerUtils
    {
        private static IPackageManager ipm;
        private static readonly PackageManagerUtils instance = new PackageManagerUtils();

        public static PackageManagerUtils Instance
        {
            get { return instance; }
        }

        private class DefaultPM : IPackageManager
        {
            public Dictionary<string, string[]> GetPackageList()
            {
                return null;
            }

            public string GetPackage(string PkgID)
            {
                return null;
            }
        }

        private PackageManagerUtils()
        {
            if (DependencyService.Get<IPackageManager>() != null)
            {
                ipm = DependencyService.Get<IPackageManager>();
            }
            else
            {
                ipm = new DefaultPM();
            }
        }

        public Dictionary<string, string[]> GetPackageList()
        {
            return ipm.GetPackageList();
        }

        public string GetPackage(string PkgID)
        {
            return ipm.GetPackage(PkgID);
        }
    }
}
