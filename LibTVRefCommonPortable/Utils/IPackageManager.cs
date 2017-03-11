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

namespace LibTVRefCommmonPortable.Utils
{
    /// <summary>
    /// A interface contains debugging methods which are using platform subsystems.
    /// </summary>
    /// <remarks>
    /// Implementing this class should be occurred in platform project.
    /// Also the implementation should be registered to the DependencyService in a app initialization.
    /// Please refer to Xamarin Dependency Service
    /// https://developer.xamarin.com/guides/xamarin-forms/dependency-service/introduction/
    /// </remarks>
    public interface IPackageManager
    {
        Dictionary<string, string[]> GetPackageList();

        string GetPackage(string PkgID);

        bool UninstallPackage(string pkgID);

        bool UninstallPackageByAppID(string appID);
    }
}
