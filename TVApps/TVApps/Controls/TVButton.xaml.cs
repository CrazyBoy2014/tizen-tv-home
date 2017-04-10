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
using System.Windows.Input;
using Xamarin.Forms;

namespace TVApps.Controls
{
    /// <summary>
    /// A custom control for buttons in footer of TV Apps
    /// </summary>
    public partial class TVButton : StackLayout
    {
        /// <summary>
        /// Gets or sets text of TVButton
        /// </summary>
        public string Text
        {
            get { return TitleText.Text; }
            set { TitleText.Text = value; }
        }

        public event EventHandler Clicked;

        /// <summary>
        /// Identifies the Command bindable property
        /// </summary>
        public static readonly BindableProperty CommandProperty = BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(TVButton), null, BindingMode.TwoWay);

        /// <summary>
        /// Gets or sets command of TV Button
        /// The command will be executed if the button is touched
        /// </summary>
        public ICommand Command
        {
            get { return (ICommand)GetValue(CommandProperty); }
            set { SetValue(CommandProperty, value); }
        }

        /// <summary>
        /// A command parameter will be passed when the Command is executed
        /// </summary>
        /// <see cref="CommandButton.Command"/>
        public string CommandParameter
        {
            get;
            set;
        }


        /// <summary>
        /// The image path for button is pressed
        /// </summary>
        private static readonly string ButtonImagePressed = "btn_tizen_dropdown_line_dimmed.9.png";

        /// <summary>
        /// The image path for button is released
        /// </summary>
        private static readonly string ButtonImageReleased = "btn_tizen_dropdown_line_normal.9.png";

        /// <summary>
        /// Constructor
        /// </summary>
        public TVButton()
        {
            InitializeComponent();

            WidthRequest = SizeUtils.GetWidthSize(300);
            HeightRequest = SizeUtils.GetHeightSize(80);

            HiddenButton.Clicked += ButtonClickListener;
            HiddenButton.Focused += ButtonFocusedListener;
            HiddenButton.Unfocused += ButtonUnfocusedListener;
            HiddenButton.OnButtonUp += ButtonUpListener;
            HiddenButton.OnButtonDown += ButtonDownListener;
        }

        /// <summary>
        /// This method is called when the TVButton is clicked
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is clicked</param>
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
                    Clicked?.Invoke(sender, e);
                });
            });
        }

        /// <summary>
        /// This method is called when the TVButton receives focus
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is focused</param>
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

        /// <summary>
        /// This method is called when the TVButton loses focus
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is unfocused</param>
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

        /// <summary>
        /// This method is called when the TVButton is released
        /// </summary>
        /// <param name="sender">The event sender</param>
        /// <param name="e">The event that is occurred when button is released</param>
        public void ButtonUpListener(object sender, EventArgs e)
        {
            BackgroundImage.Source = ButtonImageReleased;
            Command?.Execute(CommandParameter);
        }

        /// <summary>
        /// This method is called when the TVButton is pressed
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is pressed</param>
        public void ButtonDownListener(object sender, EventArgs e)
        {
            BackgroundImage.Source = ButtonImagePressed;
        }

        /// <summary>
        /// A method positions and sizes the children
        /// </summary>
        /// <param name="x">The x position for the children</param>
        /// <param name="y">The y position for the children</param>
        /// <param name="width">The width for the children</param>
        /// <param name="height">The height for the children</param>
        protected override void LayoutChildren(double x, double y, double width, double height)
        {
            base.LayoutChildren(x, y, width, height);

            BackgroundImage.HeightRequest = height;
            BackgroundImage.WidthRequest = width;
        }
    }
}
