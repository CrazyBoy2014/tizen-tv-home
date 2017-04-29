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
    /// A custom view for displaying footer when CurrentStatus of MainPage is AppsStatus.Pin
    /// </summary>
    public partial class FooterPinStatus : RelativeLayout
    {
        private Button DoneButton;
        //private Label SumOfCheckedAppLabel;
        /*
        /// <summary>
        /// Identifies the SumOfCheckedApp bindable property
        /// </summary>
        public static readonly BindableProperty SumOfCheckedAppProperty = BindableProperty.Create("SumOfCheckedApp", typeof(int), typeof(FooterPinStatus), default(int));

        /// <summary>
        /// Gets or sets count of checked AppItemCell
        /// </summary>
        public int SumOfCheckedApp
        {
            get { return (int)GetValue(SumOfCheckedAppProperty); }
            set { SetValue(SumOfCheckedAppProperty, value); }
        }
        */

        /// <summary>
        /// A constructor
        /// </summary>
        public FooterPinStatus()
        {
            InitializeComponent();

            CreateDoneButton();
            //CreateFooterAdditionalText();
        }

        /*
        private void CreateFooterAdditionalText()
        {
            SetBinding(FooterPinStatus.SumOfCheckedAppProperty, new Binding("SumOfCheckedApp"));

            SumOfCheckedAppLabel = new Label()
            {
                Text = SumOfCheckedApp + " Pinned",
                WidthRequest = SizeUtils.GetWidthSize(600),
                HeightRequest = SizeUtils.GetHeightSize(32),
                FontSize = SizeUtils.GetFontSize(28),
                TextColor = Color.White,
            };

            this.Children.Add(SumOfCheckedAppLabel,
                heightConstraint: Constraint.Constant(SizeUtils.GetHeightSize(32)),
                widthConstraint: Constraint.Constant(SizeUtils.GetWidthSize(600)),
                yConstraint: Constraint.Constant(SizeUtils.GetHeightSize(762)),
                xConstraint: Constraint.Constant(SizeUtils.GetWidthSize(96)));

            PropertyChanged += FooterPinStatusPropertyChanged;
        }
        */

        private void CreateDoneButton()
        {
            DoneButton = new Button()
            {
                Text = "Done",
            };

            DoneButton.SetBinding(Button.CommandProperty, new Binding("ButtonPinDoneCommand"));

            this.Children.Add(DoneButton,
                heightConstraint: Constraint.Constant(SizeUtils.GetHeightSize(80)),
                widthConstraint: Constraint.Constant(SizeUtils.GetWidthSize(300)),
                yConstraint: Constraint.Constant(SizeUtils.GetHeightSize(762)),
                xConstraint: Constraint.Constant(SizeUtils.GetWidthSize(96 + 1130 + 300 + 2)));
       }

        public Button GetDoneButton()
        {
            return DoneButton;
        }

        /*
        private void FooterPinStatusPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName.Equals("SumOfCheckedApp"))
            {
                SumOfCheckedAppLabel.Text = SumOfCheckedApp + " Pinned";
            }
        }*/
    }
}
