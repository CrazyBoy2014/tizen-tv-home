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

using LibTVRefCommonPortable.DataModels;
using LibTVRefCommonPortable.Utils;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace TVApps.ViewModels
{
    internal class AppsHolder
    {
        IAppsViewModel ViewModel;

        public SortingOptions SortingOption;

        public List<AppShortcutInfo> InstalledApps;

        public Dictionary<string, string> PinnedApps;


        public AppsHolder(IAppsViewModel ViewModel)
        {
            this.ViewModel = ViewModel;

            InstalledApps = new List<AppShortcutInfo>();
            PinnedApps = new Dictionary<string, string>();

            App.SetAppInstalledListener((s, e) =>
            {
                SetApps();
            });

            App.SetAppUninstalledListener((s, e) =>
            {
                // TODO : find apps by package id
                // TODO : remove all apps from pinned app list

                SetApps();
            });

            SetApps();
        }

        private async void SetApps()
        {
            var pinnedAppsGettingTask = TVHomeImpl.GetInstance.AppShortcutControllerInstance.GetPinnedAppsAppIDs();
            var installedAppsGettingTask = TVHomeImpl.GetInstance.AppShortcutControllerInstance.GetInstalledApps();

            await Task.WhenAll(pinnedAppsGettingTask, installedAppsGettingTask);

            PinnedApps = pinnedAppsGettingTask.Result;
            var installedApps = installedAppsGettingTask.Result;

            foreach (AppShortcutInfo item in installedApps)
            {
                if (item.CurrentStateDescription == null)
                {
                    DebuggingUtils.Err("Invalid AppshortcutInfo, " + item.AppID);
                    continue;
                }

                item.SetPinned(PinnedApps.ContainsKey(item.AppID));

                var pinStateDescription = new StateDescription()
                {
                    Label = item.CurrentStateDescription.Label,
                    IconPath = item.CurrentStateDescription.IconPath,
                    Action = new CommandAction()
                    {
                        NextStateDescription = AppsStatus.Pin.ToString().ToLower(),
                        Command = new Command<string>((key) =>
                        {
                            PinToggle(key);
                        }),
                        CommandParameter = item.AppID
                    }
                };

                item.StateDescriptions.Add(AppsStatus.Pin.ToString().ToLower(), pinStateDescription);

                var deleteStateDescription = new StateDescription()
                {
                    Label = item.CurrentStateDescription.Label,
                    IconPath = item.CurrentStateDescription.IconPath,
                    Action = new CommandAction()
                    {
                        NextStateDescription = AppsStatus.Delete.ToString().ToLower(),
                        Command = new Command<string>((key) =>
                        {
                            DeleteApp(key);
                        }),
                        CommandParameter = item.AppID
                    }
                };

                item.StateDescriptions.Add(AppsStatus.Delete.ToString().ToLower(), deleteStateDescription);

                var longPressStateDescription = new StateDescription()
                {
                    Label = item.CurrentStateDescription.Label,
                    IconPath = item.CurrentStateDescription.IconPath,
                    Action = new CommandAction()
                    {
                        NextStateDescription = AppsStatus.LongPress.ToString().ToLower(),
                        Command = new Command<string>((key) =>
                        {
                            LongPressApp(key);
                        }),
                        CommandParameter = item.AppID
                    }
                };
                item.StateDescriptions.Add(AppsStatus.LongPress.ToString().ToLower(), longPressStateDescription);
            }

            InstalledApps = installedApps.ToList();
            SortApps(SortingOption);
            UpdateStateDescription(ViewModel.CurrentStatus);
        }

        private void PinToggle(string key)
        {
            if (PinnedApps.ContainsKey(key))
            {
                DebuggingUtils.Dbg("UnPin!");
                InstalledApps.FirstOrDefault(a => a.AppID == key).SetChecked(false);
                InstalledApps.FirstOrDefault(a => a.AppID == key).SetPinned(false);
                PinnedApps.Remove(key);
            }
            else
            {
                DebuggingUtils.Dbg("Pin!");
                InstalledApps.FirstOrDefault(a => a.AppID == key).SetChecked(true);
                InstalledApps.FirstOrDefault(a => a.AppID == key).SetPinned(true);
                PinnedApps.Add(key, key);
            }
        }

        private void DeleteApp(string AppID)
        {
            DebuggingUtils.Dbg("Delete, " + AppID);

            // TODO : popup

            // TODO : remove all app of removed package!!!
            RemovePinnedApp(AppID);

            ViewModel.ChangeCurrentStatus(AppsStatus.Default);

            if (PackageManagerUtils.UninstallPackageByAppID(AppID) == false)
            {
                DebuggingUtils.Err("App uninstall is failed!!!, " + AppID);
            }
            else
            {
                var removed = from app in InstalledApps
                              where app.AppID == AppID
                              select app;
                InstalledApps.Remove(removed.First());
                foreach (var item in InstalledApps)
                {
                    DebuggingUtils.Dbg("- " + item.AppID);
                }

                RefreshApps();
            }
        }

        private void LongPressApp(string AppID)
        {
            // TODO:
            DebuggingUtils.Dbg(" +++++ long press app : " + AppID);
        }

        public void UpdateStateDescription(AppsStatus status)
        {
            string tag = status.ToString().ToLower();

            DebuggingUtils.Dbg("AppsListStateUpdate, status = " + status.ToString() + ", tag = " + tag);
            foreach (AppShortcutInfo item in InstalledApps)
            {
                item.CurrentStateDescription = item.StateDescriptions[tag];
                switch (status)
                {
                    case AppsStatus.Pin:
                        item.SetChecked(item.IsPinned);
                        break;

                    default:
                        item.SetChecked(false);
                        break;
                }

                item.SetPinned(PinnedApps.ContainsKey(item.AppID));
            }

            ViewModel.OnPropertyChanged("InstalledAppList");
        }

        // Just use to update list view which is binding
        private void RefreshApps()
        {
            InstalledApps = new List<AppShortcutInfo>(InstalledApps);
            ViewModel.OnPropertyChanged("InstalledAppList");
        }

        public void SortApps(SortingOptions sortOption)
        {
            AppsListSorter.GetSortedAppsList(sortOption, ref InstalledApps);
            RefreshApps();
        }

        public async void ResetPinnedApps()
        {
            PinnedApps = await TVHomeImpl.GetInstance.AppShortcutControllerInstance.GetPinnedAppsAppIDs();
        }

        public void UpdatePinnedApps()
        {
            List<AppShortcutInfo> pinnedAppList = new List<AppShortcutInfo>();
            foreach (var item in PinnedApps)
            {
                DebuggingUtils.Dbg("Pinned App : " + item.Key);
                pinnedAppList.Add(new AppShortcutInfo()
                {
                    AppID = item.Key,
                });
            }

            TVHomeImpl.GetInstance.AppShortcutControllerInstance.UpdatePinnedApps(pinnedAppList);
        }

        public void RemovePinnedApp(string AppID)
        {
            if (PinnedApps.ContainsKey(AppID))
            {
                PinnedApps.Remove(AppID);
                UpdatePinnedApps();
            }
        }

        public void HideLongPressedApp(string appId)
        {
            InstalledApps = new List<AppShortcutInfo>(InstalledApps);
            AppShortcutInfo longPressedApp = InstalledApps.Find(app => app.AppID.Equals(appId));
            if (longPressedApp != null)
            {
                DebuggingUtils.Dbg("Hide the app icon : " + longPressedApp.AppID);
                longPressedApp.SetVisible(false);
            }
        }

        public void ShowLongPressedApp(string appId)
        {
            InstalledApps = new List<AppShortcutInfo>(InstalledApps);
            AppShortcutInfo longPressedApp = InstalledApps.Find(app => app.AppID.Equals(appId));
            if (longPressedApp != null)
            {
                DebuggingUtils.Dbg("Show the app icon : " + longPressedApp.AppID);
                longPressedApp.SetVisible(true);
            }
        }

        public void SetAppItemDim(string appId)
        {
            InstalledApps = new List<AppShortcutInfo>(InstalledApps);
            foreach (AppShortcutInfo app in InstalledApps)
            {
                if (!app.AppID.Equals(appId))
                {
                    app.SetDim(true);
                }
            }
        }

        public void UnsetAppItemDim(string appId)
        {
            InstalledApps = new List<AppShortcutInfo>(InstalledApps);
            foreach (AppShortcutInfo app in InstalledApps)
            {
                if (!app.AppID.Equals(appId))
                {
                    app.SetDim(false);
                }
            }
        }

        public void ShowLongPressOption(string appId)
        {
            InstalledApps = new List<AppShortcutInfo>(InstalledApps);
            AppShortcutInfo longPressedApp = InstalledApps.Find(app => app.AppID.Equals(appId));
            if (longPressedApp != null)
            {
                longPressedApp.ShowOptions();
            }
        }

        public void HideLongPressOption(string appId)
        {
            InstalledApps = new List<AppShortcutInfo>(InstalledApps);
            AppShortcutInfo longPressedApp = InstalledApps.Find(app => app.AppID.Equals(appId));
            if (longPressedApp != null)
            {
                longPressedApp.HideOptions();
            }
        }
    }
}
