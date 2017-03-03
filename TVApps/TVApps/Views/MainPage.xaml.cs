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

namespace TVApps.Views
{
    /// <summary>
    /// hahaha
    /// </summary>
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnClickButtonAdd(object sender, EventArgs e)
        {
            var vm = (AppsListViewModel)AppListView.BindingContext;
            vm.AddItem();
        }

        private void OnClickButtonRemove(object sender, EventArgs e)
        {
            var vm = (AppsListViewModel)AppListView.BindingContext;
            vm.RemoveItem();
        }

        private void OnClickButtonSort(object sender, EventArgs e)
        {
            var vm = (AppsListViewModel)AppListView.BindingContext;
            vm.SortItem();
        }
    }
}
