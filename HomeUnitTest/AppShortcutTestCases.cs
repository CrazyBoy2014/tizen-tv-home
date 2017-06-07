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
using Microsoft.VisualStudio.TestTools.UnitTesting;
using LibTVRefCommonPortable.Models;
using System.Threading.Tasks;
using System.Linq;
using LibTVRefCommonPortable.DataModels;

namespace HomeUnitTest
{
    /// <summary>
    /// A test cases for AppShortcutController
    /// </summary>
    [TestClass]
    public class AppShortcutTestCases
    {
        /// <summary>
        /// A instance of AppShortcutController
        /// </summary>
        private AppShortcutController controller;

        /// <summary>
        /// All Apps app shortcut name
        /// </summary>
        private static readonly string AllApps = "All apps";

        /// <summary>
        /// MediaHub app shortcut name
        /// </summary>
        private static readonly string MediaHub = "Media Hub";

        /// <summary>
        /// Add pin app shortcut name
        /// </summary>
        private static readonly string AddPin = "Add pin";

        /// <summary>
        /// A constructor that initialize AppShortcutController instance.
        /// </summary>
        public AppShortcutTestCases()
        {
            controller = new AppShortcutController();
        }

        #region 추가 테스트 특성
        //
        // 테스트를 작성할 때 다음 추가 특성을 사용할 수 있습니다.
        //
        // ClassInitialize를 사용하여 클래스의 첫 번째 테스트를 실행하기 전에 코드를 실행합니다.
        // [ClassInitialize()]
        // public static void MyClassInitialize(TestContext testContext) { }
        //
        // ClassCleanup을 사용하여 클래스의 테스트를 모두 실행한 후에 코드를 실행합니다.
        // [ClassCleanup()]
        // public static void MyClassCleanup() { }
        //
        // TestInitialize를 사용하여 각 테스트를 실행하기 전에 코드를 실행합니다.
        // [TestInitialize()]
        // public void MyTestInitialize() { }
        //
        // TestCleanup을 사용하여 각 테스트를 실행한 후에 코드를 실행합니다.
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion


        [TestMethod]
        public async Task AppShortcutGetInstalledAppsTest()
        {
            var installedApps = await controller.GetInstalledApps();

            foreach (var app in installedApps)
            {
                Console.Out.WriteLine("App ID : " + app.AppID);
                Console.Out.WriteLine("Installed Date : " + app.Installed);

                Assert.AreNotEqual(app.AppID, null,
                    "AppID is required!!!");

                // Err : CurrentStateDescription should not be null
                Assert.AreNotEqual(app.CurrentStateDescription, null,
                    "CurrentStateDescription is null!!!");

                // Err : type of Action should be the AppControlAction
                Assert.IsTrue(app.CurrentStateDescription.Action is AppControlAction,
                    "AppShortcut's action should be AppControlAction!!!");

                // Err : Action in CurrentStateDescription should not be null
                Assert.AreNotEqual(app.CurrentStateDescription.Action, null,
                    "StateDescription should have Action!!!");

                // Err : Label in CurrentStateDescription should not be null
                Assert.AreNotEqual(app.CurrentStateDescription.Label, null,
                    "StateDescription should have Label!!!");

                // Err : IconPath in CurrentStateDescription should not be null
                Assert.AreNotEqual(app.CurrentStateDescription.IconPath, null,
                    "StateDescription should have App Icon!!!");

                // Err : removable app property check
                if (app.CurrentStateDescription.Label.Contains("removable") &&
                    app.IsRemovable == false)
                {
                    Assert.Fail("Setting Removable flag is wrong");
                }

                // Err : Invalid state description removing.
                if (app.CurrentStateDescription.Label.Contains("invalid"))
                {
                    Assert.Fail("Invalid App Shortcut included!!!");
                }
            }
        }

        [TestMethod]
        public void AppShortcutGetDefaultShortcutsTest()
        {
            var defaultShortcuts = controller.GetDefaultShortcuts();

            // Req : Order of default shortcuts is All apps > Media Hub > Add pin
            Assert.AreNotEqual(defaultShortcuts.ElementAt(0).CurrentStateDescription,
                null, "All Apps CurrentStateDescription is invalid!!!");
            Assert.AreEqual(defaultShortcuts.ElementAt(0).CurrentStateDescription.Label, AllApps);

            Assert.AreNotEqual(defaultShortcuts.ElementAt(1).CurrentStateDescription,
                null, "Media Hub CurrentStateDescription is invalid!!!");
            Assert.AreEqual(defaultShortcuts.ElementAt(1).CurrentStateDescription.Label, MediaHub);

            Assert.AreNotEqual(defaultShortcuts.ElementAt(2).CurrentStateDescription,
                null, "Add pin CurrentStateDescription is invalid!!!");
            Assert.AreEqual(defaultShortcuts.ElementAt(2).CurrentStateDescription.Label, AddPin);
        }

        [TestMethod]
        public async Task AppShortcutGetPinnedAppsWithDefaultShortcutsTest()
        {
            var pinnedApps = await controller.GetPinnedAppsWithDefaultShortcuts();

            // Req : A Maximum number of pinned apps is 10. + All apps, Media Hub, Add pin
            Assert.IsTrue(pinnedApps.Count() <= 13, "A Maximum number of pinned apps is 10!!! NOT " + pinnedApps.Count());

            // Req : Order of default shortcuts is All apps > Media Hub > Add pin
            Assert.AreNotEqual(pinnedApps.ElementAt(0).CurrentStateDescription,
                null, "All Apps CurrentStateDescription is invalid!!!");
            Assert.AreEqual(pinnedApps.ElementAt(0).CurrentStateDescription.Label, AllApps);

            Assert.AreNotEqual(pinnedApps.ElementAt(1).CurrentStateDescription,
                null, "Media Hub CurrentStateDescription is invalid!!!");
            Assert.AreEqual(pinnedApps.ElementAt(1).CurrentStateDescription.Label, MediaHub);

            Assert.AreNotEqual(pinnedApps.ElementAt(pinnedApps.Count() - 1).CurrentStateDescription,
                null, "Add pin CurrentStateDescription is invalid!!!");
            Assert.AreEqual(pinnedApps.ElementAt(pinnedApps.Count() - 1).CurrentStateDescription.Label, AddPin);

            foreach (var shortcut in pinnedApps)
            {
                // Err : shortcut should be AppShortcutInfo
                if ((shortcut is AppShortcutInfo) == false)
                {
                    Assert.Fail("Invalid ShortCut type!!!");
                }

                var app = shortcut as AppShortcutInfo;

                Console.Out.WriteLine("ID : " + app.AppID);
                Console.Out.WriteLine("Label : " + app.CurrentStateDescription.Label);
                Console.Out.WriteLine("Installed : " + app.Installed);

                // Err : CurrentStateDescription should not be null
                Assert.AreNotEqual(app.CurrentStateDescription, null,
                    "StateDescription CurrentStateDescription is null!!!");

                // Err : Both ID and Label should not be null
                Assert.IsFalse((app.AppID == null || app.AppID.Length < 1) &&
                    (app.CurrentStateDescription.Label == null || app.CurrentStateDescription.Label.Length < 1),
                        "Both ID and Label should not be null!!!");

                // Err : AppID should be exist
                if (app.AppID == null)
                {
                    if (app.CurrentStateDescription.Label.CompareTo(AllApps) != 0 &&
                        app.CurrentStateDescription.Label.CompareTo(MediaHub) != 0 &&
                        app.CurrentStateDescription.Label.CompareTo(AddPin) != 0)
                    {
                        Assert.Fail("App ID is missing!!! " + app.CurrentStateDescription.Label);
                    }
                }
                else
                {
                    // Req : TVHome, TVApps, MediaHub, Settings should not be pinned.
                    Assert.IsFalse(app.AppID.Contains("xahome"), "TVHome should not be pinned");
                    Assert.IsFalse(app.AppID.Contains("xaapps"), "TVApps should not be pinned");
                    Assert.IsFalse(app.AppID.Contains("xamediahub"), "MediaHub should not be pinned");
                    Assert.IsFalse(app.AppID.Contains("settings"), "Settings should not be pinned");
                }

                // Err : removable app property check
                if (app.CurrentStateDescription.Label.Contains("removable") &&
                    app.IsRemovable == false)
                {
                    Assert.Fail("Removable is failed");
                }

                // Err : Invalid state description removing.
                if (app.CurrentStateDescription.Label.Contains("invalid"))
                {
                    Assert.Fail("Invalid App Shortcut included!!!");
                }
            }
        }

        [TestMethod]
        public async Task AppShortcutGetPinnedAppsAppIDsTest()
        {
            var pinnedAppsIDs = await controller.GetPinnedAppsAppIDs();

            // Req : A Maximum number of pinned apps is 10.
            Assert.IsTrue(pinnedAppsIDs.Count() <= 10,
                "A Maximum number of pinned apps is 10!!! NOT " + pinnedAppsIDs.Count());

            foreach (var appID in pinnedAppsIDs.Keys)
            {
                // Err : AppID should not be null or empty.
                Assert.AreNotEqual(appID, null, "App ID should not be null");
                Assert.IsFalse(appID.Length < 1, "App ID should not be empty");

                // Req : TVHome, TVApps, MediaHub, Settings should not be pinned.
                Assert.IsFalse(appID.Contains("xahome"), "TVHome should not be pinned");
                Assert.IsFalse(appID.Contains("xaapps"), "TVApps should not be pinned");
                Assert.IsFalse(appID.Contains("xamediahub"), "MediaHub should not be pinned");
                Assert.IsFalse(appID.Contains("settings"), "Settings should not be pinned");
            }
        }
    }
}
