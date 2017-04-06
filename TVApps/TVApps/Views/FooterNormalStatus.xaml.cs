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
using Tizen.Xamarin.Forms.Extension;
using LibTVRefCommonPortable.Utils;
using System.Windows.Input;
using System;

namespace TVApps.Views
{
    /// <summary>
    /// A custom view for displaying footer when CurrentStatus of MainPage is AppsStatus.Default
    /// </summary>
    public partial class FooterNormalStatus : Grid
    {
        private bool isPopupShowing = false;

        /// <summary>
        /// A command will be executed if the Pin option is selected
        /// </summary>
        public static readonly BindableProperty PinAppCommandProperty = BindableProperty.Create("PinAppCommand", typeof(Command), typeof(FooterNormalStatus), null);
        public ICommand PinAppCommand
        {
            get { return (ICommand)GetValue(PinAppCommandProperty); }
            set { SetValue(PinAppCommandProperty, value); }
        }

        /// <summary>
        /// A command will be executed if the Delete option is selected
        /// </summary>
        public static readonly BindableProperty DeleteAppCommandProperty = BindableProperty.Create("DeleteAppCommand", typeof(Command), typeof(FooterNormalStatus), null);
        public ICommand DeleteAppCommand
        {
            get { return (ICommand)GetValue(DeleteAppCommandProperty); }
            set { SetValue(DeleteAppCommandProperty, value); }
        }

        /// <summary>
        /// A constructor
        /// </summary>
        public FooterNormalStatus()
        {
            InitializeComponent();
        }

        void OnOptionsClicked(object sender, EventArgs e)
        {
            if (isPopupShowing)
            {
                return;
            }

            ContextPopup popup = new ContextPopup
            {
                IsAutoHidingEnabled = true,
                Orientation = ContextPopupOrientation.Vertical,
                DirectionPriorities = new ContextPopupDirectionPriorities(ContextPopupDirection.Up, ContextPopupDirection.Right, ContextPopupDirection.Left, ContextPopupDirection.Down),
            };

            popup.Items.Add(new ContextPopupItem("PIN"));
            popup.Items.Add(new ContextPopupItem("DELETE"));

            //TODO: need to change the event callback
            popup.SelectedIndexChanged += (s, args) =>
            {
                var ctxPopup = s as ContextPopup;

                DebuggingUtils.Dbg("selected item : " + (ctxPopup.SelectedItem as ContextPopupItem).Label + " (" + ctxPopup.SelectedIndex + ")");
                switch (ctxPopup.SelectedIndex)
                {
                    case 0:
                        //PIN
                        PinAppCommand?.Execute("");
                        break;
                    case 1:
                        //DELETE
                        DeleteAppCommand?.Execute("");
                        break;
                    default:
                        break;
                }

                popup.Dismiss();
            };

            popup.Dismissed += (s, args) =>
            {
                isPopupShowing = false;
            };

            popup.Show(sender as View);
            isPopupShowing = true;
        }
    }
}
