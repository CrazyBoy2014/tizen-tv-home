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
using LibTVRefCommonPortable.Utils;
using System.Windows.Input;
using System;
using System.Collections.Generic;
using TVApps.Controls;
using LibTVRefCommonPortable.Controls;
using LibTVRefCommonPortable.Controls.ContextPopup;

namespace TVApps.Views
{
    /// <summary>
    /// A custom view for displaying footer when CurrentStatus of MainPage is AppsStatus.Default
    /// </summary>
    public partial class FooterNormalStatus : RelativeLayout
    {
        /// <summary>
        /// A flag indicates whether the popup is showing or not
        /// </summary>
        private bool isPopupShowing = false;

        /// <summary>
        /// The drop down list of sort options
        /// </summary>
        public DropdownList SortList { get; private set; }

        /// <summary>
        /// The Option button object
        /// </summary>
        public Button OptionButton { get; private set; }

        /// <summary>
        /// Identifies the PinAppCommand bindable property
        /// </summary>
        public static readonly BindableProperty PinAppCommandProperty = BindableProperty.Create("PinAppCommand", typeof(Command), typeof(FooterNormalStatus), null);
        /// <summary>
        /// A command will be executed if the Pin option is selected
        /// </summary>
        public ICommand PinAppCommand
        {
            get { return (ICommand)GetValue(PinAppCommandProperty); }
            set { SetValue(PinAppCommandProperty, value); }
        }

        /// <summary>
        /// Identifies the DeleteAppCommand bindable property
        /// </summary>
        public static readonly BindableProperty DeleteAppCommandProperty = BindableProperty.Create("DeleteAppCommand", typeof(Command), typeof(FooterNormalStatus), null);
        /// <summary>
        /// A command will be executed if the Delete option is selected
        /// </summary>
        public ICommand DeleteAppCommand
        {
            get { return (ICommand)GetValue(DeleteAppCommandProperty); }
            set { SetValue(DeleteAppCommandProperty, value); }
        }

        /// <summary>
        /// Identifies the SortOptionIndexCommand bindable property
        /// </summary>
        public static readonly BindableProperty SortOptionIndexCommandProperty = BindableProperty.Create("SortOptionIndexCommand", typeof(Command), typeof(FooterNormalStatus), null);
        /// <summary>
        /// A command will be executed if the Sort DropdownList item is selected
        /// </summary>
        public ICommand SortOptionIndexCommand
        {
            get { return (ICommand)GetValue(SortOptionIndexCommandProperty); }
            set { SetValue(SortOptionIndexCommandProperty, value); }
        }

        /// <summary>
        /// Identifies the SetFocusOptionButton bindable property
        /// </summary>
        public static readonly BindableProperty SetFocusOptionButtonProperty = BindableProperty.Create("SetFocusOptionButton", typeof(bool), typeof(FooterNormalStatus), false, BindingMode.TwoWay);
        /// <summary>
        /// Gets or sets a flag indicates whether the option button is needed to focus or not
        /// </summary>
        public bool SetFocusOptionButton
        {
            get { return (bool)GetValue(SetFocusOptionButtonProperty); }
            set { SetValue(SetFocusOptionButtonProperty, value); }
        }

        /// <summary>
        /// A command will be executed if the Context Popup is showed or dismissed
        /// </summary>
        public ICommand ChangeBackKeyInfoCommand { get; set; }

        /// <summary>
        /// A constructor
        /// </summary>
        public FooterNormalStatus()
        {
            InitializeComponent();

            CreateSortButton();
            CreateOptionButton();

            PropertyChanged += FooterNormalStatusPropertyChanged;
        }

        /// <summary>
        /// Creates Option Button
        /// </summary>
        private void CreateOptionButton()
        {
            OptionButton = new Button()
            {
                Text = "OPTION",
                FontSize = SizeUtils.GetFontSize(28),
            };
            OptionButton.Clicked += OnOptionsClicked;
            Binding binding = new Binding("InstalledAppList");
            binding.Converter = new EnableStateConverter();
            OptionButton.SetBinding(Button.IsEnabledProperty, binding);

            this.Children.Add(OptionButton,
                heightConstraint: Constraint.Constant(SizeUtils.GetHeightSize(80)),
                widthConstraint: Constraint.Constant(SizeUtils.GetWidthSize(300)),
                yConstraint: Constraint.Constant(SizeUtils.GetHeightSize(662)),
                xConstraint: Constraint.Constant(SizeUtils.GetWidthSize(96 + 1130 + 300 + 2)));
        }

        /// <summary>
        /// Creates Sort DropdownList
        /// </summary>
        private void CreateSortButton()
        {
            List<string> SortList = new List<string> { "NEWEST", "A - Z", "Z - A" };

            this.SortList = new DropdownList();
            this.SortList.ItemsSource = SortList;
            this.SortList.SelectedItem = SortList[0];

            this.SortList.Expanded += (s, e) =>
            {
                ChangeBackKeyInfoCommand?.Execute(this.SortList.IsExpanded);
            };

            this.SortList.Collapsed += (s, e) =>
            {
                ChangeBackKeyInfoCommand?.Execute(this.SortList.IsExpanded);
            };

            this.SortList.ItemSelected += (s, e) =>
            {
                if (SortList.Contains(e.SelectedItem.ToString()))
                {
                    SortOptionIndexCommand?.Execute(SortList.IndexOf(e.SelectedItem.ToString()));
                }
            };

            this.Children.Add(this.SortList,
                heightConstraint: Constraint.Constant(SizeUtils.GetHeightSize(80)),
                widthConstraint: Constraint.Constant(SizeUtils.GetWidthSize(300)),
                yConstraint: Constraint.Constant(SizeUtils.GetHeightSize(662)),
                xConstraint: Constraint.Constant(SizeUtils.GetWidthSize(96 + 1130)));
        }

        /// <summary>
        /// A method for handling Option Button is clicked
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when OptionButton is clicked</param>
        void OnOptionsClicked(object sender, EventArgs e)
        {
            if (isPopupShowing)
            {
                return;
            }

            ContextPopup popup = new ContextPopup
            {
                IsAutoHidingEnabled = true,
                DirectionPriorities = new ContextPopupDirectionPriorities(ContextPopupDirection.Up, ContextPopupDirection.Right, ContextPopupDirection.Left, ContextPopupDirection.Down),
            };

            popup.Items.Add(new ContextPopupItem("PIN"));
            popup.Items.Add(new ContextPopupItem("           DELETE           "));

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
                ChangeBackKeyInfoCommand?.Execute(isPopupShowing);
            };

            View anchor = sender as View;

            popup.Show(anchor, anchor.Width / 2, 0);
            isPopupShowing = true;
            ChangeBackKeyInfoCommand?.Execute(isPopupShowing);
        }

        /// <summary>
        /// This method is called when the properties of FooterNormalStatus is changed
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when Property is changed</param>
        private void FooterNormalStatusPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName.Equals("SetFocusOptionButton"))
            {
                if (SetFocusOptionButton)
                {
                    OptionButton.Focus();
                    SetFocusOptionButton = false;
                }
            }
        }
    }
}
