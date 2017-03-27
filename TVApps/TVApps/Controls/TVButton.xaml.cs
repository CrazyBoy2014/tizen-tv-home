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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace TVApps.Controls
{
    /// <summary>
    /// TV Button Control
    /// </summary>
    public partial class TVButton : StackLayout
    {
        public string Text
        {
            get { return TitleText.Text; }
            set { TitleText.Text = value; }
        }

        public static readonly BindableProperty CommandProperty =
           BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(TVButton), null, BindingMode.TwoWay);

        /// <summary>
        /// A command will be executed if the button is touched. </summary>
        public ICommand Command
        {
            get { return (ICommand)GetValue(CommandProperty); }
            set { SetValue(CommandProperty, value); }
        }

        /// <summary>
        /// A command parameter will be passed when the Command is executed. </summary>
        /// <see cref="CommandButton.Command"/>
        public String CommandParameter
        {
            get;
            set;
        }

        private static String ButtonImagePressed = "btn_tizen_dropdown_line_dimmed.9.png";
        private static String ButtonImageReleased = "btn_tizen_dropdown_line_normal.9.png";

        public TVButton()
        {
            InitializeComponent();
            HiddenButton.Clicked += ButtonClickListener;
            HiddenButton.Focused += ButtonFocusedListener;
            HiddenButton.Unfocused += ButtonUnfocusedListener;
            HiddenButton.OnButtonUp += ButtonUpListener;
            HiddenButton.OnButtonDown += ButtonDownListener;
        }

        private void ButtonClickListener(object sender, EventArgs e)
        {
            // Stops playing animation
            ButtonGrid.AbortAnimation("ColorChange");

            // Starts animation that change Focused Color to Selected Color
            ButtonGrid.Animate("ColorChange", v =>
            {
                var gridColorR = (int)(255 * (1 - v));
                var gridColorG = (int)(255 - 126 * v);
                var gridColorB = (int)(255 - 57 * v);
                ButtonGrid.BackgroundColor = Color.FromRgb(gridColorR, gridColorG, gridColorB);
            },
            length: 100,
            finished: (a, b) =>
            {
                // Starts animation that change Selected Color to Focused Color
                ButtonGrid.Animate("ColorChange", v =>
                {
                    var gridColorR = (int)(255 * v);
                    var gridColorG = (int)(129 + 126 * v);
                    var gridColorB = (int)(198 + 57 * v);
                    ButtonGrid.BackgroundColor = Color.FromRgb(gridColorR, gridColorG, gridColorB);
                },
                length: 50,
                finished: (c, d) =>
                {
                    ButtonGrid.BackgroundColor = Color.FromRgb(255, 255, 255);
                    Command?.Execute(CommandParameter);
                });
            });
        }

        private void ButtonFocusedListener(object sender, FocusEventArgs e)
        {
            // Stops playing animation
            ButtonGrid.AbortAnimation("ColorChange");

            // Starts animation that change Unfocused Color to Focused Color
            ButtonGrid.Animate("ColorChange", v =>
            {
                var gridColor = (int)(255 * v);
                var textColor = (int)(255 * (1 - v));
                ButtonGrid.BackgroundColor = Color.FromRgb(gridColor, gridColor, gridColor);
                TitleText.TextColor = Color.FromRgb(textColor, textColor, textColor);
            },
            length: 150);
        }

        private void ButtonUnfocusedListener(object sender, FocusEventArgs e)
        {
            // Stops playing animation
            ButtonGrid.AbortAnimation("ColorChange");

            // Starts animation that change Focused Color to Unfocused Color
            ButtonGrid.Animate("ColorChange", v =>
            {
                var gridColor = (int)(255 * (1 - v));
                var textColor = (int)(255 * v);
                ButtonGrid.BackgroundColor = Color.FromRgb(gridColor, gridColor, gridColor);
                TitleText.TextColor = Color.FromRgb(textColor, textColor, textColor);
            },
            length: 150);
        }

        public void ButtonUpListener(Object sender, EventArgs e)
        {
            BackgroundImage.Source = ButtonImageReleased;
            Command?.Execute(CommandParameter);
        }

        public void ButtonDownListener(Object sender, EventArgs e)
        {
            BackgroundImage.Source = ButtonImagePressed;
        }

        protected override void LayoutChildren(double x, double y, double width, double height)
        {
            base.LayoutChildren(x, y, width, height);

            BackgroundImage.HeightRequest = height;
            BackgroundImage.WidthRequest = width;
        }
    }
}
