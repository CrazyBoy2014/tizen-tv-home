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
using Xamarin.Forms;

using LibTVRefCommonPortable.DataModels;
using LibTVRefCommonPortable.Utils;
using System.Threading.Tasks;

namespace LibTVRefCommonPortable.Models
{
    /// <summary>
    /// A class provides Application related information to ViewModel.
    /// The TVHome shows the Pinned app list when the App Home Menu is pressed,
    /// by invoking AppShortcutController's API to retrieve the pinned app list.
    /// The TVApps shows the installed the Tizen UI apps in the main screen.
    /// To provides the installed apps, the TVApps invokes an AppShortcutController's API.
    /// </summary>
    public class AppShortcutController
    {
        /// <summary>
        /// A default app icon for no icon applications.
        /// </summary>
        private static String DefaultAppIcon = "AppIcon.png";

        /// <summary>
        /// A method provides installed app list.
        /// The returned app list has only Tizen UI apps not the system app or no display apps.
        /// </summary>
        /// <returns>An installed app list.</returns>
        public async Task<IEnumerable<AppShortcutInfo>> GetInstalledApps()
        {
            List<AppShortcutInfo> appShortcutInfoList = new List<AppShortcutInfo>();

            var installedAppList = await ApplicationManagerUtils.GetAllInstalledApplication();

            foreach (KeyValuePair<string, string[]> item in installedAppList)
            {
                if (ManagedApps.IsNonPinnableApps(item.Key))
                {
                    continue;
                }

                var defaultStateDescription = new StateDescription()
                {
                    Label = item.Value[0],
                    IconPath = item.Value[2],
                    Action = new AppControlAction()
                    {
                        AppID = item.Key,
                    }
                };

                long longDate;
                if (long.TryParse(item.Value[3], out longDate) == false)
                {
                    longDate = long.MinValue;
                }

                var appShortcutInfo = new AppShortcutInfo()
                {
                    IsRemovable = ApplicationManagerUtils.GetAppInfoRemovable(item.Key),
                    Installed = new DateTime(longDate),
                };

                appShortcutInfo.StateDescriptions.Add("default", defaultStateDescription);
                appShortcutInfo.CurrentStateDescription = defaultStateDescription;
                appShortcutInfo.AppID = item.Key;
                appShortcutInfoList.Add(appShortcutInfo);
            }

            return appShortcutInfoList;
        }

        /// <summary>
        /// A method appends an All Apps Shortcut and a MediaHub Shortcut at first in the given App Shortcut list.
        /// Actually this method is used for making the Pinned App Shortcut panel of the TVHome
        /// </summary>
        /// <seealso cref="GetDefaultShortcuts"/>
        /// <seealso cref="GetPinnedAppsWithDefaultShortcuts"/>
        /// <param name="returnPinnedAppsInfo">An App Shortcut list contains the additional Shortcuts.</param>
        private void AddAllAppsAndMediaHubShortcut(ref List<ShortcutInfo> returnPinnedAppsInfo)
        {
            var allAppsShortcutInfo = new AppShortcutInfo()
            {
                StateDescriptions =
                {
                    {
                        "default",
                        new StateDescription
                        {
                            Label = "All apps",
                            IconPath = "ic_home_menu_apps_138.png",
                            Action = new AppControlAction
                            {
                                AppID = ManagedApps.TVAppsAppID,
                            }
                        }
                    },
                    {
                        "focused",
                        new StateDescription
                        {
                            Label = "All apps",
                            IconPath = "ic_home_menu_apps_182.png",
                            Action = new AppControlAction
                            {
                                AppID = ManagedApps.TVAppsAppID,
                            }
                        }
                    },
                }
            };

            allAppsShortcutInfo.UpdateState();
            returnPinnedAppsInfo.Insert(0, allAppsShortcutInfo);

            var mediaHubShortcutInfo = new AppShortcutInfo()
            {
                StateDescriptions =
                {
                    {
                        "default",
                        new StateDescription
                        {
                            Label = "Media Hub",
                            IconPath = "ic_launcher_mediahub_138.png",
                            Action = new AppControlAction
                            {
                                AppID = ManagedApps.MediaHubAppID,
                            }
                        }
                    },
                    {
                        "focused",
                        new StateDescription
                        {
                            Label = "Media Hub",
                            IconPath = "ic_launcher_mediahub_182.png",
                            Action = new AppControlAction
                            {
                                AppID = ManagedApps.MediaHubAppID,
                            }
                        }
                    },
                }
            };

            mediaHubShortcutInfo.UpdateState();
            returnPinnedAppsInfo.Insert(1, mediaHubShortcutInfo);
        }

        /// <summary>
        /// A method appends an Add Pin Shortcut in the given App Shortcut list.
        /// </summary>
        /// <seealso cref="GetDefaultShortcuts"/>
        /// <seealso cref="GetPinnedAppsWithDefaultShortcuts"/>
        /// <param name="returnPinnedAppsInfo">An App Shortcut list contains the additional Shortcuts.</param>
        private void AppendAddPinShortcut(ref List<ShortcutInfo> returnPinnedAppsInfo)
        {
            var addPinShortcutInfo = new AppShortcutInfo()
            {
                StateDescriptions =
                {
                    {
                        "default",
                        new StateDescription
                        {
                            Label = "Add pin",
                            IconPath = "ic_home_menu_addpin_138.png",
                            Action = new CommandAction()
                            {
                                NextStateDescription = "default",
                                Command = new Command<string>((key) =>
                                {
                                    AppControlUtils.SendAddAppRequestToApps();
                                }),
                                CommandParameter = "",
                            }
                        }
                    },
                    {
                        "focused",
                        new StateDescription
                        {
                            Label = "Add pin",
                            IconPath = "ic_home_menu_addpin_182.png",
                            Action = new CommandAction()
                            {
                                NextStateDescription = "default",
                                Command = new Command<string>((key) =>
                                {
                                    AppControlUtils.SendAddAppRequestToApps();
                                }),
                                CommandParameter = "",
                            }
                        }
                    },
                }
            };

            addPinShortcutInfo.UpdateState();
            returnPinnedAppsInfo.Add(addPinShortcutInfo);
        }

        /// <summary>
        /// A method provides Pinned App Shortcut list by retrieving from the AppShortcutStorage.
        /// This method provides only the Pinned App Shortcut list not including any additional Shortcuts
        /// such as the All Apps, the Media Hub, and the Add Pin.
        /// </summary>
        /// <returns>A Pinned App Shortcut list.</returns>
        private async Task<List<ShortcutInfo>> GetPinnedApps()
        {
            IEnumerable<AppShortcutInfo> pinned_apps_info = await AppShortcutStorage.Read();

            List<ShortcutInfo> returnPinnedAppsInfo = new List<ShortcutInfo>();

            foreach (AppShortcutInfo appShortcutInfo in pinned_apps_info)
            {
                if (ManagedApps.IsNonPinnableApps(appShortcutInfo.AppID))
                {
                    continue;
                }

                Dictionary<string, string> appInfo = ApplicationManagerUtils.GetInstalledApplication(appShortcutInfo.AppID);

                if (appInfo == null)
                {
                    continue;
                }

                string appLabel;
                string appIconPath;

                if (appInfo.TryGetValue("Label", out appLabel) == false)
                {
                    appLabel = "No Name";
                }

                appInfo.TryGetValue("IconPath", out appIconPath);

                var defaultStateDescription = new StateDescription()
                {
                    Label = appLabel,
                    IconPath = appIconPath ?? DefaultAppIcon,
                    Action = new AppControlAction
                    {
                        AppID = appShortcutInfo.AppID,
                    }
                };

                appShortcutInfo.StateDescriptions.Add("default", defaultStateDescription);
                appShortcutInfo.CurrentStateDescription = defaultStateDescription;
                appShortcutInfo.IsPinned = true;
                returnPinnedAppsInfo.Add(appShortcutInfo);
            }

            return returnPinnedAppsInfo;
        }

        /// <summary>
        /// A method provides an App Shortcut list which contains default App Shortcuts
        /// such as the All Apps, the Media Hub, and the Add Pin.
        /// </summary>
        /// <returns>A default App Shortcut list.</returns>
        public IEnumerable<ShortcutInfo> GetDefaultShortcuts()
        {
            List<ShortcutInfo> returnPinnedAppsInfo = new List<ShortcutInfo>();

            AddAllAppsAndMediaHubShortcut(ref returnPinnedAppsInfo);
            AppendAddPinShortcut(ref returnPinnedAppsInfo);

            return returnPinnedAppsInfo;
        }

        /// <summary>
        /// A method provides the App Shortcut list with the default App Shortcut icons.
        /// The pinned apps, the All Apps, the MediaHub, and the Add Pin are included in the return App Shortcut list.
        /// </summary>
        /// <returns>App Shortcut list.</returns>
        public async Task<IEnumerable<ShortcutInfo>> GetPinnedAppsWithDefaultShortcuts()
        {
            List<ShortcutInfo> returnPinnedAppsInfo = await GetPinnedApps();

            AddAllAppsAndMediaHubShortcut(ref returnPinnedAppsInfo);
            AppendAddPinShortcut(ref returnPinnedAppsInfo);

            return returnPinnedAppsInfo;
        }

        /// <summary>
        /// A method provides only pinned app's app ID as a hash table.
        /// </summary>
        /// <returns>A hash table includes pinned app's app ID.</returns>
        public async Task<Dictionary<string, string>> GetPinnedAppsAppIDs()
        {
            IApplicationManagerAPIs applicationManagerPort = DependencyService.Get<IApplicationManagerAPIs>();
            IEnumerable<AppShortcutInfo> pinned_apps_info = await AppShortcutStorage.Read();

            Dictionary<string, string> pinnedAppsDictionary = new Dictionary<string, string>();

            foreach (AppShortcutInfo appShortcutInfo in pinned_apps_info)
            {
                if (ManagedApps.IsNonPinnableApps(appShortcutInfo.AppID))
                {
                    continue;
                }

                pinnedAppsDictionary.Add(appShortcutInfo.AppID, appShortcutInfo.AppID);
            }

            return pinnedAppsDictionary;
        }

        /// <summary>
        /// A method updates the pinned App list by using the AppShortcutStorage.
        /// </summary>
        /// <param name="pinnedAppsInfo">A pinned app list.</param>
        public void UpdatePinnedApps(IEnumerable<AppShortcutInfo> pinnedAppsInfo)
        {
            AppShortcutStorage.Write(pinnedAppsInfo);
        }

        /// <summary>
        /// A listener to get notification of the AppShortcutStorage.
        /// </summary>
        /// <param name="eventListener">A Event Handler for the nonfiction of AppShortutStorage.</param>
        public void AddFileSystemChangedListener(EventHandler<EventArgs> eventListener)
        {
            if (AppShortcutStorage.Instance != null)
            {
                AppShortcutStorage.Instance.AddStorageChangedListener(eventListener);
            }
            else
            {
                DebuggingUtils.Dbg("AppShortcutStorage Instance is NULL");
            }
        }
    }
}
