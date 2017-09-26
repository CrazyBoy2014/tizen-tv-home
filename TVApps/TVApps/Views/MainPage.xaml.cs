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
using Tizen.Xamarin.Forms.Extension;
using Xamarin.Forms.PlatformConfiguration.TizenSpecific;

namespace TVApps.Views
{
    using System;
    using Tizen = Xamarin.Forms.PlatformConfiguration.Tizen;
    /// <summary>
    /// A custom view for displaying main page of TV Apps
    /// </summary>
    public partial class MainPage : ContentPage
    {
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
        /// Identifies the IsSelectedExceeds bindable property
        /// </summary>
        public static readonly BindableProperty IsSelectedExceedsProperty = BindableProperty.Create("IsSelectedExceeds", typeof(bool), typeof(FooterPinStatus), false, BindingMode.TwoWay);
        /// <summary>
        /// Gets or sets a flag indicates whether the number of pinned applications is over 10 or not
        /// </summary>
        public bool IsSelectedExceeds
        {
            get { return (bool)GetValue(IsSelectedExceedsProperty); }
            set { SetValue(IsSelectedExceedsProperty, value); }
        }

        /// <summary>
        /// A method for animation when application is terminated
        /// </summary>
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

            animation.Commit(this, "QuitAnimation", 16, 834, null, (v, s) => AppControlUtils.SelfTerminate());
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
            BackKeyInfo.On<Tizen>().SetFontWeight(FontWeight.Normal);

            PropertyChanged += MainPagePropertyChanged;
            SetCurrentStatus(AppsStatus.Default);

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

            AppList.ScrollPositionChanged += OnScrollPositionChanged;

            FooterNormal.ChangeBackKeyInfoCommand = new Command<bool>((isShowingPopup) =>
            {
                if (isShowingPopup)
                {
                    BackKeyInfo.Text = "Front";
                }
                else
                {
                    if (CurrentStatus == AppsStatus.Default)
                    {
                        BackKeyInfo.Text = "Quit";
                    }
                }
            });
        }

        private void OnScrollPositionChanged(object sender, ScrolledEventArgs e)
        {
            SetFocusChainingWithCurrentStatus(CurrentStatus, e.ScrollX);
        }

        /// <summary>
        /// A method for customizing behavior immediately prior to the Page becoming visible
        /// Sets focus chain and Moves focus to first App icon
        /// </summary>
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
        }

        /// <summary>
        /// A method for setting focus chain in list
        /// </summary>>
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
                    button?.On<Tizen>()?.SetNextFocusDownView(
                        lowerList[i].FindByName<Button>("ButtonFocusArea"));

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

            SetFocusChainingWithCurrentStatus(CurrentStatus, 0);
        }

        /// <summary>
        /// Sets focus chain between two items
        /// </summary>
        /// <param name="left">A left App icon</param>
        /// <param name="right">A right App icon</param>
        private void SetFocusChainingLeftAndRight(Button left, Button right)
        {
            left?.On<Tizen>()?.SetNextFocusRightView(right);
            right?.On<Tizen>()?.SetNextFocusLeftView(left);
        }

        /// <summary>
        /// A method for setting focus chain list with FooterNormalStatus
        /// </summary>
        private void SetFocusChainingUpAndDownForDefaultMode(double scrollX)
        {
            var FocusableList = AppList.GetAppsLowerList().ToList().FindAll((item) =>
            {
                return scrollX <= item.X && (scrollX + 1920) >= item.X + item.Width;
            });
            DebuggingUtils.Dbg("FOCUSTEST" + FocusableList.Count + " // ");
            foreach (var item in FocusableList)
            {
                Button button = item.FindByName<Button>("ButtonFocusArea");
                button?.On<Tizen>()?.SetNextFocusDownView(FooterNormal.SortList);
            }

            if (FocusableList.Count == 7)
            {
                Button button = FocusableList.Last().FindByName<Button>("ButtonFocusArea");
                button?.On<Tizen>()?.SetNextFocusDownView(FooterNormal.OptionButton);
            }
        }

        /// <summary>
        /// A method for setting focus chain list with FooterDeleteStatus
        /// </summary>
        private void SetFocusChainingUpAndDownForDeleteMode(double scrollX)
        {
            List<View> lowerList = AppList.GetAppsLowerList().ToList();

            foreach (var item in lowerList)
            {
                Button button = item.FindByName<Button>("ButtonFocusArea");
                button?.On<Tizen>()?.SetNextFocusDownView(FooterDelete.CancelButton);
            }

            if (lowerList.Count > 0)
            {
                FooterDelete.CancelButton?.On<Tizen>()?.SetNextFocusUpView(lowerList[lowerList.Count - 1].FindByName<Button>("ButtonFocusArea"));
            }

            FooterDelete.CancelButton?.On<Tizen>()?.SetNextFocusLeftView(FooterDelete.CancelButton);
        }

        /// <summary>
        /// A method for setting focus chain list with FooterPinStatus
        /// </summary>
        private void SetFocusChainingUpAndDownForPinMode(double scrollX)
        {
            List<View> lowerList = AppList.GetAppsLowerList().ToList();

            foreach (var item in lowerList)
            {
                Button button = item.FindByName<Button>("ButtonFocusArea");
                button?.On<Tizen>()?.SetNextFocusDownView(FooterPin.DoneButton);
            }

            if (lowerList.Count > 0)
            {
                FooterPin.DoneButton?.On<Tizen>()?.SetNextFocusUpView(lowerList[lowerList.Count - 1].FindByName<Button>("ButtonFocusArea"));
            }

            FooterPin.DoneButton?.On<Tizen>()?.SetNextFocusLeftView(FooterPin.DoneButton);
        }

        /// <summary>
        /// A method for changing focus chain list by Status
        /// </summary>
        /// <param name="status">The TVApps Application status</param>
        private void SetFocusChainingWithCurrentStatus(AppsStatus status, double scrollX)
        {
            switch (status)
            {
                case AppsStatus.Pin:
                    SetFocusChainingUpAndDownForPinMode(scrollX);
                    break;
                case AppsStatus.Delete:
                    SetFocusChainingUpAndDownForDeleteMode(scrollX);
                    break;
                default:
                    SetFocusChainingUpAndDownForDefaultMode(scrollX);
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
                    FooterPin.additionalInfo.IsVisible = false;
                    FooterDelete.IsVisible = false;
                    BackKeyInfo.Text = "Quit";
                    AppList.InitializeFocus();
                    break;
                case AppsStatus.Pin:
                    FooterNormal.IsVisible = false;
                    FooterPin.IsVisible = true;
                    FooterDelete.IsVisible = false;
                    if (IsPinAppRequested)
                    {
                        BackKeyInfo.Text = "Quit";
                    }
                    else
                    {
                        BackKeyInfo.Text = "Front";
                    }

                    AppList.InitializeFocus();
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
            else if (e.PropertyName.Equals("IsSelectedExceeds"))
            {
                if (IsSelectedExceeds)
                {
                    Toast.DisplayText("Number of selected apps exceeds 10.");
                    IsSelectedExceeds = false;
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

            DropdownList sortList = FooterNormal.SortList;

            if (sortList.IsExpanded)
            {
                sortList.Collapse();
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
