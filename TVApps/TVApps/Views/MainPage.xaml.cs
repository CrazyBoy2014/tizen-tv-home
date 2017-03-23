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
using Xamarin.Forms;

using TVApps.ViewModels;
using System.ComponentModel;
using LibTVRefCommonPortable.Utils;
using System.Threading;
using System.Threading.Tasks;
using TVApps.Controls;

namespace TVApps.Views
{
    /// <summary>
    /// Root Page of TV Apps Application
    /// </summary>
    public partial class MainPage : ContentPage
    {
        public static readonly BindableProperty CurrentStatusProperty = BindableProperty.Create("CurrentStatus", typeof(AppsStatus), typeof(MainPage), default(AppsStatus));
        public AppsStatus CurrentStatus
        {
            get { return (AppsStatus)GetValue(CurrentStatusProperty); }
            set { SetValue(CurrentStatusProperty, value); }
        }
        /*
        private async void PlayHideAnimation()
        {
            // TODO : Apps Out Animation.
        }
        */
        private async void PlayShowAnimation()
        {
            await AppList.TranslateTo(0, 12, 0);
#pragma warning disable CS4014
            AppList.TranslateTo(0, 0, 667);
#pragma warning restore CS4014
            await PageDimBox.FadeTo(0.0, 667);
            PageDimBox.IsVisible = false;
            await Task.Delay(1);
            AppList.InitializeFocus();
        }

        public MainPage()
        {
            InitializeComponent();
            PropertyChanged += MainPage_PropertyChanged;
            SetCurrntStatus(AppsStatus.Default);
            PlayShowAnimation();

            // TODO: This code is temporary for menu option test
            App.SetMenuKeyListener((e, arg) =>
            {
                DebuggingUtils.Dbg("[Apps] Menu key is pressed");

                if (CurrentStatus != AppsStatus.LongPress)
                {
                    MessagingCenter.Send<MainPage, string>(this, "ChangeCurrentStatus", AppsStatus.LongPress.ToString());
                }
            });
        }

        private void SetCurrntStatus(AppsStatus status)
        {
            switch (status)
            {
                case AppsStatus.Default:
                    FooterNormal.IsVisible = true;
                    FooterPin.IsVisible = false;
                    FooterDelete.IsVisible = false;
                    BackKeyInfo.Text = "Quit";
                    AppList.InitializeFocus();
                    break;
                case AppsStatus.Pin:
                    FooterNormal.IsVisible = false;
                    FooterPin.IsVisible = true;
                    FooterDelete.IsVisible = false;
                    BackKeyInfo.Text = "Back";
                    break;
                case AppsStatus.Delete:
                    FooterNormal.IsVisible = false;
                    FooterPin.IsVisible = false;
                    FooterDelete.IsVisible = true;
                    BackKeyInfo.Text = "Back";
                    break;
                case AppsStatus.LongPress:
                    FooterNormal.IsVisible = true;
                    FooterPin.IsVisible = false;
                    FooterDelete.IsVisible = false;
                    BackKeyInfo.Text = "Back";
                    break;
            }
        }

        private void MainPage_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName.CompareTo("CurrentStatus") == 0)
            {
                SetCurrntStatus(CurrentStatus);
            }
        }

        private async Task<bool> OnBackKeyPressedAtMain()
        {
            DebuggingUtils.Dbg("OnBackKeyPressedAtMain - first item focused? " + AppList.IsFirstItemFocused);

            if (CurrentStatus != AppsStatus.Default)
            {
                MessagingCenter.Send<MainPage, string>(this, "ChangeCurrentStatus", AppsStatus.Default.ToString());
            }

            if (!AppList.IsFirstItemFocused)
            {
                DebuggingUtils.Dbg("OnBackKeyPressedAtMain - focus move");
                AppList.InitializeFocus();
                return true;
            }

            var answer = await DisplayAlert("QUIT", "Do you want to quit?", "YES", "NO");
            if (answer)
            {
                DebuggingUtils.Dbg("OnBackKeyPressedAtMain - Yes");
                AppControlUtils.SelfTerminate();
                return true;
            }

            return true;
        }

        protected override bool OnBackButtonPressed()
        {
            DebuggingUtils.Dbg("OnBackButtonPressed");
            SynchronizationContext.Current.Post(async (o) =>
            {
                await OnBackKeyPressedAtMain();
            }, "");
            return true;
        }
    }
}
