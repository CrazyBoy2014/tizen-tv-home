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

using System.Linq;

using Xamarin.Forms;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using LibTVRefCommonPortable.DataModels;
using LibTVRefCommonPortable.Utils;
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
        public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create("ItemsSource", typeof(IEnumerable<ShortcutInfo>), typeof(AppListView), default(IEnumerable<ShortcutInfo>));
        public IEnumerable<ShortcutInfo> ItemsSource
        {
            get { return (IEnumerable<ShortcutInfo>)GetValue(ItemsSourceProperty); }
            set { SetValue(ItemsSourceProperty, value); }
        }

        public static readonly BindableProperty ItemTemplateProperty = BindableProperty.Create("ItemTemplate", typeof(DataTemplate), typeof(AppListView), default(DataTemplate));
        public DataTemplate ItemTemplate
        {
            get { return (DataTemplate)GetValue(ItemTemplateProperty); }
            set { SetValue(ItemTemplateProperty, value); }
        }

        private int AppCount;
        private ViewCell FocusedItem;

        public ViewCell GetFocusedItem()
        {
            return FocusedItem;
        }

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

        public AppListView()
        {
            InitializeComponent();
            AppCount = 0;
            PropertyChanged += OnPropertyChange;
        }

        void OnPropertyChange(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "ItemsSource" || e.PropertyName == "ItemTemplate")
            {
                LoadItems();
            }
        }

        void LoadItems()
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
                    FocusedItem = viewCell;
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

            InitializeFocus();
        }

        private async void ScrollToIndex(int index)
        {
            var StartX = AppUpperList.Children[index].X;
            var LowerBound = StartX - (240 * 6) - (16 * 7) - 56;
            LowerBound = LowerBound > 0 ? LowerBound : 0;
            var UpperBound = StartX - 16 - 56;
            UpperBound = UpperBound > 0 ? UpperBound : 0;

            // Is Focusable.
            if (ScrollX >= LowerBound && ScrollX <= UpperBound)
            {
                return;
            }

            var Ldiff = Math.Abs(ScrollX - LowerBound);
            var Rdiff = Math.Abs(ScrollX - UpperBound);

            if (Ldiff > Rdiff)
            {
                await Task.Delay(1);
                await ScrollToAsync(UpperBound, 0, true);
            }
            else
            {
                await Task.Delay(1);
                await ScrollToAsync(LowerBound, 0, true);
            }
        }

        public void InitializeFocus()
        {
            if (AppUpperList.Children.Count > 0)
            {
                AppUpperList.Children[0].FindByName<Button>("ButtonFocusArea").Focus();
            }
        }
    }
}
