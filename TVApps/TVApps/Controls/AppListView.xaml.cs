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
        /// Identifies the ItemTemplate bindable property
        /// </summary>
        public static readonly BindableProperty ItemTemplateProperty = BindableProperty.Create("ItemTemplate", typeof(DataTemplate), typeof(AppListView), default(DataTemplate));

        /// <summary>
        /// Gets or sets template of list items
        /// </summary>
        public DataTemplate ItemTemplate
        {
            get { return (DataTemplate)GetValue(ItemTemplateProperty); }
            set { SetValue(ItemTemplateProperty, value); }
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

        public ICommand OnChangeFocusChainingCommand { get; set; }

        /// <summary>
        /// A constructor
        /// Adds PropertyChanged event handler
        /// </summary>
        public AppListView()
        {
            InitializeComponent();

            // TODO : set proper size
            Thickness padding = new Thickness(SizeUtils.GetHeightSize(58), 0, SizeUtils.GetHeightSize(58), 0);
            // TODO : set proper size
            int spacing = SizeUtils.GetWidthSize(16);

            AppUpperList.Padding = padding;
            AppUpperList.Spacing = spacing;

            AppLowerList.Padding = padding;
            AppLowerList.Spacing = spacing;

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

        public IList<View> GetAppsUpperList()
        {
            return AppUpperList.Children;
        }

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
            if (ItemTemplate == null || ItemsSource == null)
            {
                return;
            }

            foreach (var item in ItemsSource)
            {
                var viewCell = ItemTemplate.CreateContent() as AppItemCell;
                viewCell.View.BindingContext = item;
                viewCell.SetBinding(AppItemCell.IsPinnedProperty, new Binding("BindingContext.IsPinned", source: viewCell.View));
                viewCell.SetBinding(AppItemCell.IsCheckedProperty, new Binding("BindingContext.IsChecked", source: viewCell.View));
                viewCell.SetBinding(AppItemCell.IsShowOptionsProperty, new Binding("BindingContext.IsShowOptions", source: viewCell.View));
                viewCell.SetBinding(AppItemCell.IsDimProperty, new Binding("BindingContext.IsDim", source: viewCell.View));
                viewCell.SetBinding(AppItemCell.IsFocusedProperty, new Binding("BindingContext.IsFocused", mode: BindingMode.TwoWay, source: viewCell.View));
                viewCell.SetBinding(AppItemCell.PinCommandProperty, new Binding("BindingContext.OptionMenuPinToggleCommand", source: viewCell.View));
                viewCell.SetBinding(AppItemCell.DeleteCommandProperty, new Binding("BindingContext.OptionMenuDeleteCommand", source: viewCell.View));
                viewCell.SetBinding(AppItemCell.ToDefaultCommandProperty, new Binding("BindingContext.ToDefaultCommand", source: viewCell.View));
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
                    AppUpperList.Children.Add(viewCell.View);
                }
                else
                {
                    AppLowerList.Children.Add(viewCell.View);
                }

                AppCount = AppCount + 1;
            }

            if (OnChangeFocusChainingCommand != null)
            {
                OnChangeFocusChainingCommand.Execute("");
            }
        }

        /// <summary>
        /// A method scrolls the list with spacing
        /// </summary>
        /// <param name="index">A index of focused item cell</param>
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

                if (lowerDistance > upperDistance)
                {
                    await Task.Delay(1);
                    await ScrollToAsync(upperScrollX, 0, true);
                }
                else
                {
                    await Task.Delay(1);
                    await ScrollToAsync(lowerScrollX, 0, true);
                }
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
