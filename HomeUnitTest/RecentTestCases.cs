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
using LibTVRefCommonPortable.DataModels;
using System.Linq;

namespace HomeUnitTest
{
    /// <summary>
    /// A test cases for RecentShortcutController
    /// </summary>
    [TestClass]
    public class RecentTestCases
    {
        /// <summary>
        /// A instance of RecentShortcutController
        /// </summary>
        private RecentShortcutController controller;

        /// <summary>
        /// A constructor that initializes RecentShortcutController instance.
        /// </summary>
        public RecentTestCases()
        {
            controller = new RecentShortcutController();
        }

        [TestMethod]
        public void RecentGetListTest()
        {
            var recents = controller.GetList();

            // Req : MAX number of recent = 10
            if (recents.Count() > 10)
            {
                Assert.Fail("Too many Recent!!!, Returned = " + recents.Count());
            }

            bool isAllMedias = true;
            bool isAllApps = true;

            foreach (var recent in recents)
            {
                Console.Out.WriteLine("-----------------------------");
                Console.Out.WriteLine("Type : " + recent.Type);
                Console.Out.WriteLine("ID : " + recent.Id);
                Console.Out.WriteLine("Date : " + recent.Date);
                Console.Out.WriteLine("ScreenShot : " + recent.ScreenshotPath);

                switch (recent.Type)
                {
                    case RecentShortcutType.Application:
                        isAllMedias = false;
                        break;
                    case RecentShortcutType.Media:
                        isAllApps = false;
                        break;
                }

                // Req : Invalid Recent(id, label has 'invalid') should not included!!!
                if (recent.CurrentStateDescription == null ||
                    recent.CurrentStateDescription.Label.ToLower().Contains("invalid"))
                {
                    Assert.Fail("Recent including invalid items!!!, " + recent.Id);
                }
            }

            // Err : Test Sample Recents are consist of App and Media types both.
            if (isAllMedias || isAllApps)
            {
                Assert.Fail("Invalid Recent list, All Media({0}), All Apps({1})", isAllMedias, isAllApps);
            }
        }
    }
}
