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
using System.ComponentModel;
using System.Windows.Input;
using Xamarin.Forms;
using Xamarin.Forms.PlatformConfiguration.TizenSpecific;
using Tizen.Xamarin.Forms.Extension;

namespace TVApps.Controls
{
    using LibTVRefCommonPortable.DataModels;
    using Tizen = Xamarin.Forms.PlatformConfiguration.Tizen;
    /// <summary>
    /// An enumeration for AppItemCell icon size
    /// </summary>
    public enum IconSize
    {
        Normal = 0,
        Focused,
    };

    /// <summary>
    /// A custom control for AppListView item template
    /// </summary>
    public partial class AppItemCell : Grid
    {
        /// <summary>
        /// A command will be executed if the button is clicked
        /// </summary>
        public ICommand OnClickedCommand { get; set; }

        /// <summary>
        /// A command will be executed if the button is focused
        /// </summary>
        public ICommand OnFocusedCommand { get; set; }

        /// <summary>
        /// Identifies the IsPinned bindable property
        /// </summary>
        public static readonly BindableProperty IsPinnedProperty = BindableProperty.Create("IsPinned", typeof(bool), typeof(AppItemCell), default(bool));

        /// <summary>
        /// Gets or sets pin state of AppItemCell
        /// </summary>
        public bool IsPinned
        {
            get { return (bool)GetValue(IsPinnedProperty); }
            set { SetValue(IsPinnedProperty, value); }
        }

        /// <summary>
        /// Identifies the IsChecked bindable property
        /// </summary>
        public static readonly BindableProperty IsCheckedProperty = BindableProperty.Create("IsChecked", typeof(bool), typeof(AppItemCell), default(bool));

        /// <summary>
        /// Gets or sets check state of AppItemCell
        /// </summary>
        public bool IsChecked
        {
            get { return (bool)GetValue(IsCheckedProperty); }
            set { SetValue(IsCheckedProperty, value); }
        }

        /// <summary>
        /// Identifies the IsShowOptions bindable property
        /// </summary>
        public static readonly BindableProperty IsShowOptionsProperty = BindableProperty.Create("IsShowOptions", typeof(bool), typeof(AppItemCell), default(bool));

        /// <summary>
        /// Gets or sets visible state of Option Menu
        /// </summary>
        public bool IsShowOptions
        {
            get { return (bool)GetValue(IsShowOptionsProperty); }
            set { SetValue(IsShowOptionsProperty, value); }
        }

        /// <summary>
        /// Identifies the IsDim bindable property
        /// </summary>
        public static readonly BindableProperty IsDimProperty = BindableProperty.Create("IsDim", typeof(bool), typeof(AppItemCell), default(bool));

        /// <summary>
        /// Gets or sets dim state of AppItemCell
        /// </summary>
        public bool IsDim
        {
            get { return (bool)GetValue(IsDimProperty); }
            set { SetValue(IsDimProperty, value); }
        }

        /// <summary>
        /// Identifies the IsFocused bindable property
        /// </summary>
        public static readonly BindableProperty IsItemFocusedProperty = BindableProperty.Create("IsItemFocused", typeof(bool), typeof(AppItemCell), default(bool), BindingMode.TwoWay);

        /// <summary>
        /// Gets or sets focus state of AppItemCell
        /// </summary>
        public bool IsItemFocused
        {
            get { return (bool)GetValue(IsItemFocusedProperty); }
            set { SetValue(IsItemFocusedProperty, value); }
        }

        /// <summary>
        /// Identifies the PinCommand bindable property
        /// </summary>
        public static readonly BindableProperty PinCommandProperty = BindableProperty.Create("PinCommand", typeof(ICommand), typeof(AppItemCell));

        /// <summary>
        /// A command will be executed if pin item in context popup is clicked
        /// </summary>
        public ICommand PinCommand
        {
            get { return (ICommand)GetValue(PinCommandProperty); }
            set { SetValue(PinCommandProperty, value); }
        }

        /// <summary>
        /// Identifies the DeleteCommand bindable property
        /// </summary>
        public static readonly BindableProperty DeleteCommandProperty = BindableProperty.Create("DeleteCommand", typeof(ICommand), typeof(AppItemCell));

        /// <summary>
        /// A command will be executed if delete item in context popup is clicked
        /// </summary>
        public ICommand DeleteCommand
        {
            get { return (ICommand)GetValue(DeleteCommandProperty); }
            set { SetValue(DeleteCommandProperty, value); }
        }

        /// <summary>
        /// Identifies the ToDefaultCommand bindable property
        /// </summary>
        public static readonly BindableProperty ToDefaultCommandProperty = BindableProperty.Create("ToDefaultCommand", typeof(ICommand), typeof(AppItemCell));

        /// <summary>
        /// A command will be executed if context popup is dismissed
        /// </summary>
        public ICommand ToDefaultCommand
        {
            get { return (ICommand)GetValue(ToDefaultCommandProperty); }
            set { SetValue(ToDefaultCommandProperty, value); }
        }

        /// <summary>
        /// Identifies the AppDescription bindable property
        /// </summary>
        public static readonly BindableProperty AppDescriptionProperty = BindableProperty.Create("AppDescription", typeof(StateDescription), typeof(AppItemCell));

        /// <summary>
        /// Gets or sets current StateDescription
        /// </summary>
        public StateDescription AppDescription
        {
            get { return (StateDescription)GetValue(AppDescriptionProperty); }
            set { SetValue(AppDescriptionProperty, value); }
        }

        /// <summary>
        /// A value group of height that are used in this class
        /// </summary>
        private int height16 = SizeUtils.GetHeightSize(16);
        private int height32 = SizeUtils.GetHeightSize(32);
        private int height84 = SizeUtils.GetHeightSize(84);
        private int height100 = SizeUtils.GetHeightSize(100);
        private int height144 = SizeUtils.GetHeightSize(144);
        private int height271 = SizeUtils.GetHeightSize(271);
        private int height284 = SizeUtils.GetHeightSize(284);
        private int height300 = SizeUtils.GetHeightSize(300);

        /// <summary>
        /// A flag indicates whether the context popup is showing or not
        /// </summary>
        private bool isPopupShowing = false;

        /// <summary>
        /// A constructor
        /// Adds PropertyChanged event handler
        /// </summary>
        public AppItemCell()
        {
            InitializeComponent();
            InitializeSize();

            ButtonTitle.PropertyChanged += ButtonTitlePropertyChanged;
            PropertyChanged += AppItemCellPropertyChanged;
            ButtonTitle.On<Tizen>().SetFontWeight(FontWeight.Normal);

        }

        /// <summary>
        /// Initializes Layout width and height
        /// </summary>
        private void InitializeSize()
        {
            int Width240 = SizeUtils.GetWidthSize(240);
            int Height332 = SizeUtils.GetHeightSize(332);
            int Width164 = SizeUtils.GetWidthSize(164);

            WidthRequest = Width240;
            HeightRequest = Height332;

            ButtonImage.WidthRequest = Width164;
            ButtonImage.HeightRequest = Width164;
            ButtonImage.TranslationY = height100;


            DimImage.WidthRequest = Width164;
            DimImage.HeightRequest = Width164;
            DimImage.TranslationY = height100;

            StrokeImage.WidthRequest = Width164;
            StrokeImage.HeightRequest = Width164;
            StrokeImage.TranslationY = height100;

            TextArea.WidthRequest = Width240;
            TextArea.HeightRequest = height32;
            TextArea.TranslationY = height284;
            ButtonTitle.FontSize = SizeUtils.GetFontSize(28);

            ButtonFocusArea.WidthRequest = Width240;
            ButtonFocusArea.HeightRequest = Height332;
        }

        /// <summary>
        /// This method is called when the properties of AppItemCell is changed
        /// Runs animation according to property change of AppItemCell
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when property of AppItemCell is changed</param>
        private void AppItemCellPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName.CompareTo("IsPinned") == 0)
            {
                PinnedIcon.FadeTo((IsPinned) ? 0.99 : 0.0, 300);
                return;
            }
            else if (e.PropertyName.CompareTo("IsChecked") == 0)
            {
                // TODO : Change Animation (Add Pin Contents Item : Unselected)
                if (IsItemFocused)
                {
                    this.AbortAnimation("CheckedAnimation");
                    this.Animate("CheckedAnimation", (v) =>
                    {
                        var scale = 1.195 - (0.195) * v;
                        var translationY = height300 - height16 * v;
                        ButtonImage.Scale = scale;
                        TextArea.TranslationY = translationY;
                        if (!IsChecked)
                        {
                            var imgOpacity = 0.99 - 0.99 * v;
                            StrokeImage.Opacity = imgOpacity;
                            DimImage.Opacity = imgOpacity;
                            StrokeImage.Scale = scale;
                            DimImage.Scale = scale;
                        }
                    },
                    length: 167,
                    finished: (a, b) =>
                    {
                        if (IsChecked)
                        {
                            StrokeImage.FadeTo(0.99, 167);
                            DimImage.FadeTo(0.99, 167);
                            StrokeImage.ScaleTo(1.195, 0);
                            DimImage.ScaleTo(1.195, 167);
                        }

                        ButtonImage.ScaleTo(1.195, 167);
                        TextArea.TranslateTo(0.0, height300, 167);
                    });


                }
                else
                {
                    StrokeImage.FadeTo((IsChecked) ? 0.99 : 0.0, 300);
                    DimImage.FadeTo((IsChecked) ? 0.99 : 0.0, 300);
                    DimImage.ScaleTo((IsChecked) ? 1.195 : 1.0, 300);
                    TextArea.TranslateTo(0.0, height284, 300);
                }

                return;
            }
            else if (e.PropertyName.CompareTo("IsShowOptions") == 0)
            {
                ChangeIconSize(IconSize.Normal);
                ShowOptionMenu(IsShowOptions);
            }
            //else if (e.PropertyName.CompareTo("IsDim") == 0)
            //{
            //    ItemDim.FadeTo((IsDim) ? 0.5 : 0.0, 100);
            //}
            else if (e.PropertyName.CompareTo("AppDescription") == 0)
            {
                ButtonImage.Source = AppDescription.IconPath;
                ButtonTitle.Text = AppDescription.Label;
            }
        }

        /// <summary>
        /// A method changes position and scale of ButtomImage and TextArea
        /// </summary>
        /// <param name="size">IconSize for change scale and position</param>
        public void ChangeIconSize(IconSize size)
        {
            ButtonImage.ScaleTo((size == IconSize.Normal) ? 1.0 : 1.195, 167);
            TextArea.TranslateTo(0.0, (size == IconSize.Normal) ? height284 : height300, 167);
        }

        /// <summary>
        /// A method shows or hides option menu according to parameter
        /// </summary>
        /// <param name="isShow">A flag indicates whether the option menu should be showed or not</param>
        public void ShowOptionMenu(bool isShow)
        {
            ButtonImage.ScaleTo((isShow) ? 1 : 1.195, 167);
            ButtonImage.TranslateTo(0, (isShow) ? 0 : height100, 334);
            TextArea.TranslateTo(0, (isShow) ? height271 : height300, 167);
            TextArea.FadeTo((isShow) ? 0.0 : 0.99, 100);

            if (isShow)
            {
                ShowContextPopup();
            }
        }

        /// <summary>
        /// Initializes and shows context popup
        /// </summary>
        private void ShowContextPopup()
        {
            if (isPopupShowing)
            {
                return;
            }

            ContextPopup popup = new ContextPopup
            {
                IsAutoHidingEnabled = true,
                Orientation = ContextPopupOrientation.Vertical,
                DirectionPriorities = new ContextPopupDirectionPriorities(ContextPopupDirection.Down, ContextPopupDirection.Right, ContextPopupDirection.Left, ContextPopupDirection.Up),
            };

            if (IsPinned)
            {
                popup.Items.Add(new ContextPopupItem("UNPIN"));
            }
            else
            {
                popup.Items.Add(new ContextPopupItem("PIN"));
            }

            popup.Items.Add(new ContextPopupItem("DELETE"));

            popup.SelectedIndexChanged += (s, args) =>
            {
                var ctxPopup = s as ContextPopup;

                DebuggingUtils.Dbg("selected item : " + (ctxPopup.SelectedItem as ContextPopupItem).Label + " (" + ctxPopup.SelectedIndex + ")");
                switch (ctxPopup.SelectedIndex)
                {
                    case 0:
                        //PIN
                        PinCommand?.Execute("");
                        break;
                    case 1:
                        //DELETE
                        DeleteCommand?.Execute("");
                        break;
                    default:
                        break;
                }

                popup.Dismiss();
            };

            popup.Dismissed += (s, args) =>
            {
                var ctxPopup = s as ContextPopup;

                if (ctxPopup.SelectedIndex != 0 || ctxPopup.SelectedIndex != 1)
                {
                    ToDefaultCommand?.Execute("");
                }

                isPopupShowing = false;
                ShowOptionMenu(false);
                ButtonFocusArea.Focus();
            };

            popup.Show(this, this.Width / 2, this.Height - height144);
            isPopupShowing = true;
        }

        /// <summary>
        /// This method is called when the properties of TextArea is changed
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when property of ButtonTitle is changed</param>
        private void ButtonTitlePropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "Width")
            {
                TextArea.ForceLayout();
            }
        }

        /// <summary>
        /// This method is called when the AppItemCell is clicked
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is clicked</param>
        private void OnClicked(object sender, EventArgs e)
        {
            OnClickedCommand?.Execute("");
        }

        /// <summary>
        /// This method is called when the AppItemCell receives focus
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is focused</param>
        private void OnFocused(object sender, EventArgs e)
        {
            IsItemFocused = true;
            OnPropertyChanged("IsFocused");

            OnFocusedCommand?.Execute("");

            ButtonTitle.FadeTo(1.0, 167);
            if (IsChecked)
            {
                DimImage.ScaleTo(1.195, 167);
                StrokeImage.ScaleTo(1.195, 167);
            }

            if (!IsShowOptions)
            {
                ChangeIconSize(IconSize.Focused);
            }
        }

        /// <summary>
        /// This method is called when the AppItemCell loses focus
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="e">The event that is occurred when button is unfocused</param>
        private void OnUnFocused(object sender, EventArgs e)
        {
            IsItemFocused = false;
            OnPropertyChanged("IsFocused");
            ButtonTitle.FadeTo(0.6, 167);

            if (!IsShowOptions)
            {
                ChangeIconSize(IconSize.Normal);
            }

            if (IsChecked)
            {
                DimImage.ScaleTo(1.0, 167);
                StrokeImage.ScaleTo(1.0, 167);
            }
        }
    }
}
