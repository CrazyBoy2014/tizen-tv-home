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

using Xamarin.Forms;

using TVApps.ViewModels;
using System.ComponentModel;
using LibTVRefCommonPortable.Utils;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Collections.Generic;
using System.Linq;
using Xamarin.Forms.PlatformConfiguration.TizenSpecific;
using TVApps.Controls;
using Tizen.Xamarin.Forms.Extension;

namespace TVApps.Views
{
    using Tizen = Xamarin.Forms.PlatformConfiguration.Tizen;
    /// <summary>
    /// A custom view for displaying main page of TV Apps
    /// </summary>
    public partial class MainPage : ContentPage
    {
        private DropdownList sortList;
        private Button doneButton;
        private Button cancelButton;
        private static int pinnedAppCount = 0;

        /// <summary>
        /// SubPanel icon's transition height value when it focused.
        /// </summary>
        private int showTransitionHeight = SizeUtils.GetHeightSize(12);

        /// <summary>
        /// Identifies the CurrentStatus bindable property
        /// </summary>
        public static readonly BindableProperty CurrentStatusProperty = BindableProperty.Create("CurrentStatus", typeof(AppsStatus), typeof(MainPage), default(AppsStatus));

        /// <summary>
        /// Gets or sets current status of MainPage
        /// </summary>
        public AppsStatus CurrentStatus
        {
            get { return (AppsStatus)GetValue(CurrentStatusProperty); }
            set { SetValue(CurrentStatusProperty, value); }
        }

        /// <summary>
        /// Identifies the app label bindable property
        /// </summary>
        public static readonly BindableProperty DeletePopupAppLabelProperty = BindableProperty.Create("DeletePopupAppLabel", typeof(string), typeof(MainPage), default(string));

        /// <summary>
        /// Gets or sets the app label to display at the delete popup
        /// </summary>
        public string DeletePopupAppLabel
        {
            get { return (string)GetValue(DeletePopupAppLabelProperty); }
            set { SetValue(DeletePopupAppLabelProperty, value); }
        }

        /// <summary>
        /// Identifies the delete popup visibility bindable property
        /// </summary>
        public static readonly BindableProperty IsEnabledDeletePopupProperty = BindableProperty.Create("IsEnabledDeletePopup", typeof(bool), typeof(MainPage), default(bool));

        /// <summary>
        /// Gets or sets whether delete popup is displayed
        /// </summary>
        public bool IsEnabledDeletePopup
        {
            get { return (bool)GetValue(IsEnabledDeletePopupProperty); }
            set { SetValue(IsEnabledDeletePopupProperty, value); }
        }

        /// <summary>
        /// Identifies the pin app control request received information bindable property
        /// </summary>
        public static readonly BindableProperty IsPinAppRequestedProperty = BindableProperty.Create("IsPinAppRequested", typeof(bool), typeof(MainPage), default(bool));

        /// <summary>
        /// Gets or sets whether pin app control request received information.
        /// </summary>
        public bool IsPinAppRequested
        {
            get { return (bool)GetValue(IsPinAppRequestedProperty); }
            set { SetValue(IsPinAppRequestedProperty, value); }
        }

        /// <summary>
        /// Identifies the delete popup command bindable property
        /// </summary>
        public static readonly BindableProperty DeletePopupCommandProperty = BindableProperty.Create("DeletePopupCommand", typeof(Command), typeof(MainPage), default(Command));

        /// <summary>
        /// A command will be executed if the button of the delete popup is clicked
        /// </summary>
        public ICommand DeletePopupCommand
        {
            get { return (ICommand)GetValue(DeletePopupCommandProperty); }
            set { SetValue(DeletePopupCommandProperty, value); }
        }

        /// <summary>
        /// Identifies the SumOfCheckedApp bindable property
        /// </summary>
        public static readonly BindableProperty SumOfCheckedAppProperty = BindableProperty.Create("SumOfCheckedApp", typeof(int), typeof(MainPage), default(int));

        /// <summary>
        /// Gets or sets count of checked AppItemCell
        /// </summary>
        public int SumOfCheckedApp
        {
            get { return (int)GetValue(SumOfCheckedAppProperty); }
            set { SetValue(SumOfCheckedAppProperty, value); }
        }

        /// <summary>
        /// Identifies the PinnedAppName bindable property
        /// </summary>
        public static readonly BindableProperty PinnedAppNameProperty = BindableProperty.Create("PinnedAppName", typeof(string), typeof(MainPage), "");

        /// <summary>
        /// Gets or sets name of pinned app
        /// </summary>
        public string PinnedAppName
        {
            get { return (string)GetValue(PinnedAppNameProperty); }
            set { SetValue(PinnedAppNameProperty, value); }
        }

        /// <summary>
        /// Identifies the PinnedAppName bindable property
        /// </summary>
        public static readonly BindableProperty UnpinnedAppNameProperty = BindableProperty.Create("UnpinnedAppName", typeof(string), typeof(MainPage), "");

        /// <summary>
        /// Gets or sets name of unpinned app
        /// </summary>
        public string UnpinnedAppName
        {
            get { return (string)GetValue(UnpinnedAppNameProperty); }
            set { SetValue(UnpinnedAppNameProperty, value); }
        }

        private void PlayHideAnimation()
        {
            var animation = new Animation();
            var headerAnimation = new Animation(v => Header.Opacity = v, 1, 0);
            var titleAnimation = new Animation(v => TitleLabel.Opacity = v, 1, 0);
            var footerAnimation = new Animation(v => FooterNormal.Opacity = v, 1, 0);
            var appListHeightAnimation = new Animation(v => AppList.TranslationY = v, 0, SizeUtils.GetHeightSize(12));
            var appListAnimation = new Animation(v => AppList.Opacity = v, 1, 0);
            var mainAnimation = new Animation(v => this.Opacity = v, 1, 0);

            animation.Add(0.2, 0.8, headerAnimation);
            animation.Add(0.2, 0.8, titleAnimation);
            animation.Add(0.2, 0.8, footerAnimation);
            animation.Add(0.2, 1, appListHeightAnimation);
            animation.Add(0.2, 0.8, appListAnimation);
            animation.Add(0.2, 1, mainAnimation);

            animation.Commit(this, "QuitAnimation", 16, 834);
        }


        /// <summary>
        /// A constructor
        /// Adds PropertyChanged event handler and MenuKey event listener
        /// </summary>
        public MainPage()
        {
            InitializeComponent();

            int backKeyImageSize = SizeUtils.GetHeightSize(40);
            BackKeyInfoImage.WidthRequest = backKeyImageSize;
            BackKeyInfoImage.HeightRequest = backKeyImageSize;
            BackKeyInfo.FontSize = SizeUtils.GetFontSize(28);
            BackKeyInfo.Margin = new Thickness(SizeUtils.GetWidthSize(6), 0, 0, 0);
            AdditionalInfoText1.FontSize = SizeUtils.GetFontSize(32);
            AdditionalInfoText2.FontSize = SizeUtils.GetFontSize(32);

            TitleLabel.On<Tizen>().SetFontWeight(FontWeight.Normal);
            BackKeyInfo.On<Tizen>().SetFontWeight(FontWeight.Normal);
            AdditionalInfoIs.On<Tizen>().SetFontWeight(FontWeight.Light);

            PropertyChanged += MainPagePropertyChanged;
            SetCurrentStatus(AppsStatus.Default);

            // TODO: This code is temporary for menu option test
            App.SetMenuKeyListener((e, arg) =>
            {
                DebuggingUtils.Dbg("[Apps] Menu key is pressed");

                if (CurrentStatus == AppsStatus.Default)
                {
                    MessagingCenter.Send<MainPage, string>(this, "ChangeCurrentStatus", AppsStatus.LongPress.ToString());
                }
            });

            AppList.OnChangeFocusChainingCommand = new Command(() =>
            {
                MakeFocusChaining();
                AppList.InitializeFocus();
            });
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await AppList.TranslateTo(0, showTransitionHeight, 0);
#pragma warning disable CS4014
            AppList.TranslateTo(0, 0, 667);
#pragma warning restore CS4014
            await PageDimBox.FadeTo(0.0, 667);
            PageDimBox.IsVisible = false;
            await Task.Delay(1);
            AppList.InitializeFocus();
            MakeFocusChaining();

            pinnedAppCount = SumOfCheckedApp;
        }

        private void MakeFocusChaining()
        {
            List<View> upperList = AppList.GetAppsUpperList().ToList();
            List<View> lowerList = AppList.GetAppsLowerList().ToList();

            int upperCount = upperList.Count;
            int lowerCount = lowerList.Count;

            Button prevButton;
            Button button;
            Button nextButton;

            for (int i = 1; i < upperCount - 1; i++)
            {
                prevButton = upperList[i - 1].FindByName<Button>("ButtonFocusArea");
                button = upperList[i].FindByName<Button>("ButtonFocusArea");
                nextButton = upperList[i + 1].FindByName<Button>("ButtonFocusArea");

                SetFocusChainingLeftAndRight(prevButton, button);
                SetFocusChainingLeftAndRight(button, nextButton);

                if (i == 1)
                {
                    prevButton?.On<Tizen>()?.SetNextFocusDownView(
                        lowerList[i - 1].FindByName<Button>("ButtonFocusArea"));
                }

                button?.On<Tizen>()?.SetNextFocusDownView(
                    lowerList[i].FindByName<Button>("ButtonFocusArea"));

                if (i == upperCount - 2)
                {
                    button?.On<Tizen>()?.SetNextFocusDownView(lowerList[i].FindByName<Button>("ButtonFocusArea"));

                    nextButton?.On<Tizen>()?.SetNextFocusRightView(nextButton);
                    nextButton?.On<Tizen>()?.SetNextFocusDownView(
                        lowerList[lowerCount - 1].FindByName<Button>("ButtonFocusArea"));
                }
            }

            for (int i = 1; i < lowerCount - 1; i++)
            {
                prevButton = lowerList[i - 1].FindByName<Button>("ButtonFocusArea");
                button = lowerList[i].FindByName<Button>("ButtonFocusArea");
                nextButton = lowerList[i + 1].FindByName<Button>("ButtonFocusArea");

                SetFocusChainingLeftAndRight(prevButton, button);
                SetFocusChainingLeftAndRight(button, nextButton);

                if (i == 1)
                {
                    prevButton?.On<Tizen>()?.SetNextFocusUpView(
                        upperList[i - 1].FindByName<Button>("ButtonFocusArea"));
                }

                button?.On<Tizen>()?.SetNextFocusUpView(
                    upperList[i].FindByName<Button>("ButtonFocusArea"));

                if (i == lowerCount - 2)
                {
                    nextButton?.On<Tizen>()?.SetNextFocusUpView(upperList[i + 1].FindByName<Button>("ButtonFocusArea"));

                    if (upperCount > lowerCount)
                    {
                        nextButton?.On<Tizen>()?.SetNextFocusRightView(upperList[upperCount - 1].FindByName<Button>("ButtonFocusArea"));
                    }
                    else
                    {
                        nextButton?.On<Tizen>()?.SetNextFocusRightView(nextButton);
                    }
                }
            }

            SetFocusChainingWithCurrentStatus(CurrentStatus);
        }

        private void SetFocusChainingLeftAndRight(Button left, Button right)
        {
            left?.On<Tizen>()?.SetNextFocusRightView(right);
            right?.On<Tizen>()?.SetNextFocusLeftView(left);
        }

        private void SetFocusChainingUpAndDownForDefaultMode()
        {
            List<View> lowerList = AppList.GetAppsLowerList().ToList();
            sortList = FooterNormal.GetSortDropdownList();

            foreach (var item in lowerList)
            {
                Button button = item.FindByName<Button>("ButtonFocusArea");
                button?.On<Tizen>()?.SetNextFocusDownView(sortList);
            }
        }

        private void SetFocusChainingUpAndDownForDeleteMode()
        {
            List<View> lowerList = AppList.GetAppsLowerList().ToList();
            cancelButton = FooterDelete.GetCancelButton();

            foreach (var item in lowerList)
            {
                Button button = item.FindByName<Button>("ButtonFocusArea");
                button?.On<Tizen>()?.SetNextFocusDownView(cancelButton);
            }

            if (lowerList.Count > 0)
            {
                cancelButton?.On<Tizen>()?.SetNextFocusUpView(lowerList[lowerList.Count - 1].FindByName<Button>("ButtonFocusArea"));
            }

            cancelButton?.On<Tizen>()?.SetNextFocusLeftView(cancelButton);
        }

        private void SetFocusChainingUpAndDownForPinMode()
        {
            List<View> lowerList = AppList.GetAppsLowerList().ToList();
            doneButton = FooterPin.GetDoneButton();

            foreach (var item in lowerList)
            {
                Button button = item.FindByName<Button>("ButtonFocusArea");
                button?.On<Tizen>()?.SetNextFocusDownView(doneButton);
            }

            if (lowerList.Count > 0)
            {
                doneButton?.On<Tizen>()?.SetNextFocusUpView(lowerList[lowerList.Count - 1].FindByName<Button>("ButtonFocusArea"));
            }

            doneButton?.On<Tizen>()?.SetNextFocusLeftView(doneButton);
        }

        private void SetFocusChainingWithCurrentStatus(AppsStatus status)
        {
            switch (status)
            {
                case AppsStatus.Default:
                    SetFocusChainingUpAndDownForDefaultMode();
                    break;
                case AppsStatus.Pin:
                    SetFocusChainingUpAndDownForPinMode();
                    break;
                case AppsStatus.Delete:
                    SetFocusChainingUpAndDownForDeleteMode();
                    break;
                case AppsStatus.LongPress:
                    SetFocusChainingUpAndDownForDefaultMode();
                    break;
            }
        }

        /// <summary>
        /// A method sets current status of MainPage
        /// Changes visibility of footers
        /// </summary>
        /// <param name="status">The next status name</param>
        private void SetCurrentStatus(AppsStatus status)
        {
            switch (status)
            {
                case AppsStatus.Default:
                    FooterNormal.IsVisible = true;
                    FooterPin.IsVisible = false;
                    FooterDelete.IsVisible = false;
                    BackKeyInfo.Text = "Quit";
                    AddtionalInfo.IsVisible = false;
                    TitleLabel.IsVisible = true;
                    AppList.InitializeFocus();
                    break;
                case AppsStatus.Pin:
                    FooterNormal.IsVisible = false;
                    FooterPin.IsVisible = true;
                    FooterDelete.IsVisible = false;
                    BackKeyInfo.Text = "Front";
                    break;
                case AppsStatus.Delete:
                    FooterNormal.IsVisible = false;
                    FooterPin.IsVisible = false;
                    FooterDelete.IsVisible = true;
                    BackKeyInfo.Text = "Front";
                    break;
                case AppsStatus.LongPress:
                    FooterNormal.IsVisible = true;
                    FooterPin.IsVisible = false;
                    FooterDelete.IsVisible = false;
                    BackKeyInfo.Text = "Front";
                    break;
            }

            MakeFocusChaining();
        }

        /// <summary>
        /// This method is called when the properties of MainPage is changed
        /// If CurrentStatus is changed, call SetCurrentStatus method
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when property of MainPage is changed</param>
        private async void MainPagePropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName.Equals("CurrentStatus"))
            {
                SetCurrentStatus(CurrentStatus);
            }
            else if (e.PropertyName.Equals("IsEnabledDeletePopup"))
            {
                if (IsEnabledDeletePopup)
                {
                    bool answer = await DisplayAlert(DeletePopupAppLabel, "Do you want to delete?", "YES", "NO");
                    Dictionary<string, string> ret = new Dictionary<string, string>();
                    ret.Add("AppLabel", DeletePopupAppLabel);
                    ret.Add("answer", answer ? "yes" : "no");
                    DeletePopupCommand?.Execute(ret);
                }
                else
                {
                    AppList.InitializeFocus();
                }
            }
            else if (e.PropertyName.Equals("SumOfCheckedApp"))
            {
                if (CurrentStatus == AppsStatus.Pin)
                {
                    AddtionalInfo.IsVisible = true;
                    TitleLabel.IsVisible = false;
                    AdditionalInfoText1.On<Tizen>().SetFontWeight(FontWeight.Medium);
                    AdditionalInfoText2.On<Tizen>().SetFontWeight(FontWeight.Light);
                    AdditionalInfoIs.On<Tizen>().SetFontWeight(FontWeight.Light);
                    if (pinnedAppCount > SumOfCheckedApp)
                    {
                        AdditionalInfoText1.Text = UnpinnedAppName;
                        AdditionalInfoText2.Text = "Unpinned";
                    }
                    else
                    {
                        AdditionalInfoText1.Text = PinnedAppName;
                        AdditionalInfoText2.Text = "Pinned";
                    }

                    pinnedAppCount = SumOfCheckedApp;
                }
            }
        }

        /// <summary>
        /// A task for handling BackKey event
        /// </summary>
        /// <returns>Always returns true</returns>
        private async Task<bool> OnBackKeyPressedAtMain()
        {
            if (CurrentStatus != AppsStatus.Default)
            {
                MessagingCenter.Send<MainPage, string>(this, "ChangeCurrentStatus", AppsStatus.Default.ToString());
                return true;
            }

            if (!AppList.IsFirstItemFocused)
            {
                AppList.InitializeFocus();
                return true;
            }

            var answer = await DisplayAlert("QUIT", "Do you want to quit?", "YES", "NO");
            if (answer)
            {
                PlayHideAnimation();
                await Task.Delay(800);
                AppControlUtils.SelfTerminate();
            }
            else
            {
                AppList.InitializeFocus();
            }

            return true;
        }

        /// <summary>
        /// This method is called when Back button is pressed
        /// </summary>
        /// <returns>Always returns true</returns>
        /// <see cref="Page.OnBackButtonPressed"/>
        protected override bool OnBackButtonPressed()
        {
            if (IsPinAppRequested)
            {
                return false;
            }

            SynchronizationContext.Current.Post((o) =>
            {
#pragma warning disable CS4014
                OnBackKeyPressedAtMain();
#pragma warning restore CS4014
            }, "");
            return true;
        }
    }
}
