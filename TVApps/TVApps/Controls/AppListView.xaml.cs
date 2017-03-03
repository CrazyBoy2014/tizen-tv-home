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
using TVApps.Models;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace TVApps.Controls
{
    /// <summary>
    /// hahaha
    /// </summary>
    public partial class AppListView : ScrollView
    {
        public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create("ItemsSource", typeof(ObservableCollection<AppItem>), typeof(AppListView), default(ObservableCollection<AppItem>));
        public ObservableCollection<AppItem> ItemsSource
        {
            get { return (ObservableCollection<AppItem>)GetValue(ItemsSourceProperty); }
            set { SetValue(ItemsSourceProperty, value); }
        }

        public static readonly BindableProperty ItemTemplateProperty = BindableProperty.Create("ItemTemplate", typeof(DataTemplate), typeof(AppListView), default(DataTemplate));
        public DataTemplate ItemTemplate
        {
            get { return (DataTemplate)GetValue(ItemTemplateProperty); }
            set { SetValue(ItemTemplateProperty, value); }
        }

        private int AppCount;

        public AppListView()
        {
            InitializeComponent();
            AppCount = 0;
            PropertyChanged += OnPropertyChange;
            ItemsSource.CollectionChanged += OnItemSourceCollectionChange;
        }

        private void OnItemSourceCollectionChange(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (var item in e.NewItems)
                {
                    var viewCell = ItemTemplate.CreateContent() as ViewCell;
                    viewCell.View.BindingContext = item;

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
            }
            else if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                var isUpper = (e.OldStartingIndex % 2) == 0;
                var itemIndex = e.OldStartingIndex / 2;
                var upperItemCount = AppUpperList.Children.Count;
                var lowerItemCount = AppLowerList.Children.Count;

                if (isUpper)
                {
                    AppUpperList.Children.RemoveAt(itemIndex);
                    upperItemCount = upperItemCount - 1;
                }
                else
                {
                    AppLowerList.Children.RemoveAt(itemIndex);
                    lowerItemCount = lowerItemCount - 1;
                }

                for (var i = itemIndex; i < upperItemCount; i++)
                {
                    AppLowerList.Children.Add(AppUpperList.Children.ElementAt(itemIndex));
                }

                for (var i = itemIndex; i < lowerItemCount; i++)
                {
                    AppUpperList.Children.Add(AppLowerList.Children.ElementAt(itemIndex));
                }

                AppCount = AppCount - 1;
            }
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

            foreach (var item in ItemsSource)
            {
                var viewCell = ItemTemplate.CreateContent() as ViewCell;
                viewCell.View.BindingContext = item;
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
        }
    }
}
