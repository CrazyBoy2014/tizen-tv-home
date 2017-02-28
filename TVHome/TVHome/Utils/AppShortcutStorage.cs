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

using TVHome.DataModels;

using Xamarin.Forms;

namespace TVHome.Utils
{
    public class AppShortcutStorage
    {
        private static List<HomeMenuAppShortcutInfo> HomeMenuList = new List<HomeMenuAppShortcutInfo>();
        private static List<AppShortcutInfo> list = new List<AppShortcutInfo>();
        private static IFileSystemWatcherAPIs fileSystemWatcher = DependencyService.Get<IFileSystemWatcherAPIs>();

        private static AppShortcutStorage instance = new AppShortcutStorage();

        private string DBName = "tvhome.apps";
        //private string CreateTableStatement = "CREATE TABLE IF NOT EXISTS app_shortcut(" +
        //private string CreateTableStatement = "CREATE TABLE app_shortcut(" +
        //    "id TEXT PRIMARY KEY, package_id TEXT, app_id TEXT, app_name TEXT);";

        public static AppShortcutStorage Instance
        {
            get { return instance; }
        }

        private AppShortcutStorage()
        {
            fileSystemWatcher.Run();
        }

        public bool Create(AppShortcutInfo app)
        {
            string query = "INSERT INTO app_shortcut VALUES(";

            foreach (var value in app.GetColumnValues())
            {
                query += "'";
                query += value;
                query += "', ";
            }

            query = query.Remove(query.Length - 2);
            query += ");";

            DebuggingUtils.Dbg(DBName + ", " + query);

            if (DependencyService.Get<IDBAPIs>().ExecSQL(DBName, query) == false)
            {
                DebuggingUtils.Err("DB inserting Failed!!! " + query);
            }

            return false;
        }

        public AppShortcutInfo Read(string key)
        {
            AppShortcutInfo appShortcutInfo = null;

            foreach (var item in list)
            {
                if (item.StateDescriptions["default"].Label.Equals(key))
                {
                    appShortcutInfo = item;
                    return appShortcutInfo;
                }
            }

            return null;
        }

        public IEnumerable<AppShortcutInfo> Read()
        {
            // DB Test code
            /*
            {
                DebuggingUtils.Dbg("Read test");
                string query = "SELECT * FROM app_shortcut;";
                IEnumerable<DBItem> items;

                if (DependencyService.Get<IDBAPIs>().ExecSQL(DBName, query, out items) == false)
                {
                    DebuggingUtils.Err("DB Read Failed!!! " + query);
                }

                List<AppShortcutInfo> shortcuts = new List<AppShortcutInfo>();
                foreach(var item in items)
                {
                    AppShortcutInfo s = new AppShortcutInfo();
                    s.SetDBItem(item);
                    shortcuts.Add(s);
                }

                // Testing code, instead of this shortcuts should be returned.
                DebuggingUtils.Dbg("-----------------------");
                foreach (var s in shortcuts)
                {
                    DebuggingUtils.Dbg(String.Format("AppShortcut, {0}, {1}, {2}", s.AppName, s.PackageID, s.AppID));
                }
                DebuggingUtils.Dbg("-----------------------");
            }
			*/

            // Actual Test code
            List<AppShortcutInfo> list = new List<AppShortcutInfo>();
            Dictionary<string, string[]> pkgList = PackageManagerUtils.Instance.GetPackageList();
            string[] icons = { "ic_black.png", "ic_blue.png", "ic_green.png", "ic_red.png", "ic_yellow.png", "AppIcon.png" };
            Random random = new Random();

            string[] result;
            AppShortcutInfo shortcutInfo;

            foreach (KeyValuePair<string, string[]> item in pkgList)
            {
                result = pkgList[item.Key];
                shortcutInfo = new AppShortcutInfo()
                {
                    StateDescriptions =
                    {
                        {
                            "default",
                            new StateDescription
                            {
                                Label = result[0],
                                IconPath = icons[random.Next(0, 6)],//IconPath = (resul5t[2] == null) ? "AppIcon.png" : result[2],
                                Action = new AppControlAction()
                                {
                                    PkgID = "org.tizen.settings"    // result[1]
                                }
                            }
                        },
                    }
                };
                shortcutInfo.UpdateState();
                list.Add(shortcutInfo);
            }

            return list;
        }

        public bool Update(AppShortcutInfo shortcut)
        {
            return false;
        }

        public bool Delete(AppShortcutInfo shortcut)
        {
            if (list.Remove(shortcut))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void AddFileSystemChangedListener(EventHandler<EventArgs> eventListener)
        {
            fileSystemWatcher.CustomChanged += eventListener;
        }
    }
}
