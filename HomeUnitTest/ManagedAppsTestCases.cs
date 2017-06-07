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

using Microsoft.VisualStudio.TestTools.UnitTesting;
using LibTVRefCommonPortable.Models;

namespace HomeUnitTest
{
    /// <summary>
    /// A Test cases for ManagedApps class.
    /// </summary>
    [TestClass]
    public class ManagedAppsTestCases
    {
        /// <summary>
        /// TVHome package ID
        /// </summary>
        private static readonly string Home = "org.tizen.xahome";

        /// <summary>
        /// TVApps package ID
        /// </summary>
        private static readonly string Apps = "org.tizen.xaapps";

        /// <summary>
        /// Mediahub package ID
        /// </summary>
        private static readonly string Mediahub = "org.tizen.xamediahub";

        /// <summary>
        /// Settings package ID
        /// </summary>
        private static readonly string Settings = "org.tizen.settings";

        [TestMethod]
        public void ManagerAppsIsHiddenRecentAppTest()
        {
            Assert.IsTrue(ManagedApps.IsHiddenRecentApp(Home), "TVHome should not be hidden in Recents");
            Assert.IsTrue(ManagedApps.IsHiddenRecentApp(Apps), "Apps should not be hidden in Recents");
            Assert.IsTrue(ManagedApps.IsHiddenRecentApp(Mediahub), "Mediahub should not be hidden in Recents");
            Assert.IsTrue(ManagedApps.IsHiddenRecentApp(Settings), "Settings should not be hidden in Recents");
        }

        [TestMethod]
        public void ManagerAppsIsNonPinnableAppsTest()
        {
            Assert.IsTrue(ManagedApps.IsNonPinnableApps(Home), "TVHome should not be pinned");
            Assert.IsTrue(ManagedApps.IsNonPinnableApps(Apps), "Apps should not be pinned");
            Assert.IsTrue(ManagedApps.IsNonPinnableApps(Mediahub), "Mediahub should not be pinned");
            Assert.IsTrue(ManagedApps.IsNonPinnableApps(Settings), "Settings should not be pinned");
        }
    }
}
