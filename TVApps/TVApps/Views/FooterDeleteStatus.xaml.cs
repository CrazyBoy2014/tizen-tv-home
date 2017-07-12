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

using LibTVRefCommonPortable.Utils;
using System.Windows.Input;
using TVApps.Controls;
using Xamarin.Forms;

namespace TVApps.Views
{
    /// <summary>
    /// A custom view for displaying footer when CurrentStatus of MainPage is AppsStatus.Delete
    /// </summary>
    public partial class FooterDeleteStatus : RelativeLayout
    {
        /// <summary>
        /// The cancel button object
        /// </summary>
        private Button CancelButton;

        /// <summary>
        /// Gets Cancel Button
        /// </summary>
        /// <returns>Returns Cancel Button</returns>
        public Button GetCancelButton()
        {
            return CancelButton;
        }

        /// <summary>
        /// A constructor
        /// </summary>
        public FooterDeleteStatus()
        {
            InitializeComponent();

            CancelButton = new Button()
            {
                Text = "CANCEL",
                FontSize = SizeUtils.GetFontSize(28),
            };

            CancelButton.SetBinding(Button.CommandProperty, new Binding("ButtonDeleteCancelCommand"));

            this.Children.Add(CancelButton,
                heightConstraint: Constraint.Constant(SizeUtils.GetHeightSize(80)),
                widthConstraint: Constraint.Constant(SizeUtils.GetWidthSize(300)),
                yConstraint: Constraint.Constant(SizeUtils.GetHeightSize(662)),
                xConstraint: Constraint.Constant(SizeUtils.GetWidthSize(96 + 1130 + 300 + 2)));
        }
    }
}
