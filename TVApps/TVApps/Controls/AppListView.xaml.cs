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
using System.ComponentModel;
using LibTVRefCommonPortable.DataModels;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using LibTVRefCommonPortable.Utils;
using System.Windows.Input;

namespace TVApps.Controls
{
    /// <summary>
    /// A custom control for list in TV Apps
    /// </summary>
    public partial class AppListView : ScrollView
    {

        /// <summary>
        /// Identifies the ItemsSource bindable property
        /// </summary>
        public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create("ItemsSource", typeof(IEnumerable<ShortcutInfo>), typeof(AppListView), default(IEnumerable<ShortcutInfo>));

        /// <summary>
        /// Gets or sets source of list items
        /// </summary>
        public IEnumerable<ShortcutInfo> ItemsSource
        {
            get { return (IEnumerable<ShortcutInfo>)GetValue(ItemsSourceProperty); }
            set { SetValue(ItemsSourceProperty, value); }
        }

        /// <summary>
        /// A count of items in list
        /// </summary>
        private int AppCount;

        /// <summary>
        /// A flag indicates whether first item in list is focused or not
        /// </summary>
        public bool IsFirstItemFocused
        {
            get
            {
                if (AppUpperList.Children.Count <= 0)
                {
                    return true;
                }

                return AppUpperList.Children[0].FindByName<Button>("ButtonFocusArea").IsFocused;
            }
        }

        /// <summary>
        /// The lower app list constant value
        /// </summary>
        private int appLowerListConstant;

        /// <summary>
        /// The lower app list constant value
        /// </summary>
        public int AppLowerListConstant
        {
            get
            {
                if (appLowerListConstant == 0)
                {
                    appLowerListConstant = SizeUtils.GetHeightSize(-64);
                }

                return appLowerListConstant;
            }
        }

        /// <summary>
        /// A command will be executed if focus chain is changed
        /// </summary>
        public ICommand OnChangeFocusChainingCommand { get; set; }

        public EventHandler<ScrolledEventArgs> ScrollPositionChanged;

        /// <summary>
        /// A constructor
        /// Adds PropertyChanged event handler
        /// </summary>
        public AppListView()
        {
            InitializeComponent();

            Thickness padding = new Thickness(SizeUtils.GetHeightSize(58), 0, SizeUtils.GetHeightSize(58), 0);
            int spacing = SizeUtils.GetWidthSize(16);

            AppUpperList.Padding = padding;
            AppUpperList.Spacing = spacing;

            AppLowerList.Padding = padding;
            AppLowerList.Spacing = spacing;

            NoContentsView.Padding = new Thickness(0.0, SizeUtils.GetHeightSize(242), 0.0, 0.0);
            LabelNoContents.Margin = new Thickness(0.0, SizeUtils.GetHeightSize(28), 0.0, 0.0);
            LabelNoContents.FontSize = SizeUtils.GetFontSize(28);

            AppCount = 0;
            PropertyChanged += AppListViewPropertyChanged;
        }

        /// <summary>
        /// This method is called when the properties of AppListView is changed
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when property of AppListView is changed</param>
        void AppListViewPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "ItemsSource" || e.PropertyName == "ItemTemplate")
            {
                CreateAppItemCells();
            }
        }

        /// <summary>
        /// A method for getting upper app list
        /// </summary>
        /// <returns>A list of views in upper side</returns>
        public IList<View> GetAppsUpperList()
        {
            return AppUpperList.Children;
        }

        /// <summary>
        /// A method for getting lower app list
        /// </summary>
        /// <returns>A list of views in lower side</returns>
        public IList<View> GetAppsLowerList()
        {
            return AppLowerList.Children;
        }

        /// <summary>
        /// A method creates and adds AppItemCells binded with ItemsSource
        /// </summary>
        void CreateAppItemCells()
        {
            AppCount = 0;
            AppUpperList.Children.Clear();
            AppLowerList.Children.Clear();

            foreach (var item in ItemsSource)
            {
                var viewCell = new AppItemCell();
                viewCell.BindingContext = item;
                viewCell.OnClickedCommand = new Command(() =>
                {
                    item.DoAction();
                });
                var index = AppCount / 2;
                viewCell.OnFocusedCommand = new Command(() =>
                {
                    ScrollToIndex(index);
                });

                if (AppCount % 2 == 0)
                {
                    Device.BeginInvokeOnMainThread(() => AppUpperList.Children.Add(viewCell));
                }
                else
                {
                    Device.BeginInvokeOnMainThread(() => AppLowerList.Children.Add(viewCell));
                }

                AppCount = AppCount + 1;

            }
            foreach (var item in ItemsSource)
            {
                var viewCell = new AppItemCell();
                viewCell.BindingContext = item;
                viewCell.OnClickedCommand = new Command(() =>
                {
                    item.DoAction();
                });
                var index = AppCount / 2;
                viewCell.OnFocusedCommand = new Command(() =>
                {
                    ScrollToIndex(index);
                });

                if (AppCount % 2 == 0)
                {
                    Device.BeginInvokeOnMainThread(() => AppUpperList.Children.Add(viewCell));
                }
                else
                {
                    Device.BeginInvokeOnMainThread(() => AppLowerList.Children.Add(viewCell));
                }

                AppCount = AppCount + 1;

            }

            if (AppCount > 0)
            {
                AppUpperList.IsVisible = true;
                AppLowerList.IsVisible = true;
                NoContentsView.IsVisible = false;
            }
            else
            {
                AppUpperList.IsVisible = false;
                AppLowerList.IsVisible = false;
                NoContentsView.IsVisible = true;
            }

            OnChangeFocusChainingCommand?.Execute("");
        }

        /// <summary>
        /// A method scrolls the list with spacing
        /// </summary>
        /// <param name="index">An index of focused item cell</param>
        private async void ScrollToIndex(int index)
        {
            if (AppUpperList.Children.Count > index)
            {
                var StartX = AppUpperList.Children[index].X;
                var lowerScrollX = StartX - (240 * 6) - (16 * 7) - 56;
                lowerScrollX = lowerScrollX > 0 ? lowerScrollX : 0;
                var upperScrollX = StartX - 16 - 56;
                upperScrollX = upperScrollX > 0 ? upperScrollX : 0;

                // Is Focusable.
                if (ScrollX >= lowerScrollX && ScrollX <= upperScrollX)
                {
                    return;
                }

                var lowerDistance = Math.Abs(ScrollX - lowerScrollX);
                var upperDistance = Math.Abs(ScrollX - upperScrollX);

                var scrollPositionX = lowerDistance > upperDistance ? upperScrollX : lowerScrollX;
                ScrollPositionChanged?.Invoke(this, new ScrolledEventArgs(scrollPositionX, 0));

                await Task.Delay(1);
                await ScrollToAsync(scrollPositionX, 0, true);
            }
        }

        /// <summary>
        /// A method moves focus to first item in list
        /// </summary>
        public void InitializeFocus()
        {
            if (AppUpperList.Children.Count > 0)
            {
                AppUpperList.Children[0].FindByName<Button>("ButtonFocusArea").Focus();
            }
        }
    }
}
