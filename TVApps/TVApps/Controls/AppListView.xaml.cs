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

namespace TVApps.Controls
{
    /// <summary>
    /// TV Apps Custom ListView
    /// </summary>
    public partial class AppListView : ScrollView
    {
        /// <summary>
        /// The property for source of list items
        /// </summary>
        public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create("ItemsSource", typeof(IEnumerable<ShortcutInfo>), typeof(AppListView), default(IEnumerable<ShortcutInfo>));
        public IEnumerable<ShortcutInfo> ItemsSource
        {
            get { return (IEnumerable<ShortcutInfo>)GetValue(ItemsSourceProperty); }
            set { SetValue(ItemsSourceProperty, value); }
        }

        /// <summary>
        /// The property for template of list items
        /// </summary>
        public static readonly BindableProperty ItemTemplateProperty = BindableProperty.Create("ItemTemplate", typeof(DataTemplate), typeof(AppListView), default(DataTemplate));
        public DataTemplate ItemTemplate
        {
            get { return (DataTemplate)GetValue(ItemTemplateProperty); }
            set { SetValue(ItemTemplateProperty, value); }
        }

        /// <summary>
        /// The total count of items in list
        /// </summary>
        private int AppCount;

        /// <summary>
        /// Checks first item in list is focused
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
        /// Constructor
        /// </summary>
        public AppListView()
        {
            InitializeComponent();
            AppCount = 0;
            PropertyChanged += OnPropertyChanged;
        }

        /// <summary>
        /// Handles AppListView Property Changed event
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occured when property of AppListView is changed</param>
        void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "ItemsSource" || e.PropertyName == "ItemTemplate")
            {
                CreateAppItemCells();
            }
        }

        /// <summary>
        /// Creates and Adds AppItemCells binded with ItemsSource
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

            // For Test Code
            //for (var test = 0; test < 4; test++)
            //{
            foreach (var item in ItemsSource)
            {
                var viewCell = ItemTemplate.CreateContent() as AppItemCell;
                viewCell.View.BindingContext = item;
                viewCell.SetBinding(AppItemCell.IsPinnedProperty, new Binding("BindingContext.IsPinned", source: viewCell.View));
                viewCell.SetBinding(AppItemCell.IsCheckedProperty, new Binding("BindingContext.IsChecked", source: viewCell.View));
                viewCell.SetBinding(AppItemCell.IsShowOptionsProperty, new Binding("BindingContext.IsShowOptions", source: viewCell.View));
                viewCell.SetBinding(AppItemCell.IsDimProperty, new Binding("BindingContext.IsDim", source: viewCell.View));
                viewCell.SetBinding(AppItemCell.IsFocusedProperty, new Binding("BindingContext.IsFocused", mode: BindingMode.TwoWay, source: viewCell.View));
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
            //}
        }

        /// <summary>
        /// Scrolls the list with spacing
        /// </summary>
        /// <param name="index">The index of focused item cell</param>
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
        /// Focusing Initialize
        /// Focus first item in apps list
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
