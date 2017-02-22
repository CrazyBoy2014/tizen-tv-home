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
using System.Diagnostics;
using System.Windows.Input;
using TVHome.DataModels;
using TVHome.Models;
using TVHome.Utils;
using Xamarin.Forms;

namespace TVHome.Views
{
    /// <summary>
    /// Root Page of Application
    /// </summary>
    public partial class MainPage : ContentPage
    {

        private Dictionary<string, SubPanel> SubPanelDictionary;
        private SubPanel currentSubPanel;
        public ICommand ChangeSubPanelCommand;

        public MainPage()
        {
            InitializeComponent();
            SubPanelDictionary = new Dictionary<string, SubPanel>();
            SubPanelDictionary.Add("Recent", RecentSubPanel);
            SubPanelDictionary.Add("Apps", AppsSubPanel);
            SubPanelDictionary.Add("Settings", SettingsSubPanel);
            PageMainPanel.OnFocusedCommand = new Command<string>((key) =>
            {
                DebuggingUtils.Dbg("MainPage : " + key);
                if (currentSubPanel != null)
                {
                    currentSubPanel.HidePanel();
                }
                currentSubPanel = SubPanelDictionary[key];
                currentSubPanel.ShowPanel();
            });

            // TODO : change this TESTING code!!!

            // Model들 class들(AppShortController, HistoryShortcutController, SettingShortController)의 TVHomeImpl을 호출하여 사용할 수 있습니다.
            //IEnumerable<AppShortcutInfo> appList = TVHomeImpl.GetInstance.AppShortcutControllerInstnace.GetList();

            // TODO : SettingShortcuts의 생성은 SettingShortcutController가 SettingShortcutFactory를 사용하여 해야합니다.
            // 다른곳에서 직접 SettingShortcutFactory를 사용하는 일은 없어야 합니다.

            //var wifiButton = new Button
            //{
            //    Text = "WiFiSettingShortcut",
            //};
            //var wifiShortcutInfo = SettingShortcutFactory.Get(SettingID.WiFi);
            //if (wifiShortcutInfo == null)
            //{
            //    Debug.Assert(false, "WiFiShortcutInfo is NULL!!!");
            //}

            //wifiButton.Clicked += (object sender, EventArgs e) =>
            //{
            //    if (wifiShortcutInfo.DoAction() == false)
            //    {
            //        DebuggingUtils.Popup("WiFi actions is failed, " + wifiShortcutInfo.CurrentDescription.Label);
            //    }

            //    Button btn = sender as Button;
            //    btn.Text = wifiShortcutInfo.CurrentDescription.Label;
            //};

            //var btButton = new Button
            //{
            //    Text = "BTSettingShortcut",
            //};
            //var btShortcutInfo = SettingShortcutFactory.Get(SettingID.BLUETOOTH);
            //if (btShortcutInfo == null)
            //{
            //    Debug.Assert(false, "BTShortcutInfo is NULL!!!");
            //}

            //btButton.Clicked += (object sender, EventArgs e) =>
            //{
            //    if (btShortcutInfo.DoAction() == false)
            //    {
            //        DebuggingUtils.Popup("BT actions is failed, " + btShortcutInfo.CurrentDescription.Label);
            //    }

            //    Button btn = sender as Button;
            //    btn.Text = btShortcutInfo.CurrentDescription.Label;
            //};

            //Testing.Children.Add(new StackLayout
            //{
            //    VerticalOptions = LayoutOptions.Center,
            //    Children =
            //        {
            //            new Label
            //            {
            //                HorizontalTextAlignment = TextAlignment.Center,
            //                Text = "Welcome to Xamarin Forms!"
            //            },
            //            wifiButton,
            //            btButton,
            //        }
            //});
        }
        private void OnAppearing(object sender, EventArgs e)
        {
            PageMainPanel.initialFocusing();
        }
    }
}