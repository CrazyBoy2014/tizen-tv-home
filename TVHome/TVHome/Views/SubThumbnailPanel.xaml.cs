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

using System.ComponentModel;
using TVHome.Controls;
using LibTVRefCommonPortable.DataModels;
using Xamarin.Forms;
using System.Threading.Tasks;
using LibTVRefCommonPortable.Utils;
using System.Collections.Generic;
using Xamarin.Forms.PlatformConfiguration.TizenSpecific;

namespace TVHome.Views
{
    using TVHome.ViewModels;
    using Tizen = Xamarin.Forms.PlatformConfiguration.Tizen;
    /// <summary>
    /// SubThumnailPanel in Main Page for Recent
    /// </summary>
    public partial class SubThumbnailPanel : Panel
    {
        /// <summary>
        /// A list has panel button that consist of this SubThumbnailPanel.
        /// </summary>
        private List<PanelButton> ButtonList;

        /// <summary>
        /// Identifies the ShowNoContentsInfo bindable property
        /// </summary>
        public static readonly BindableProperty ShowNoContentsInfoProperty = BindableProperty.Create("ShowNoContentsInfo", typeof(bool), typeof(SubThumbnailPanel), default(bool));

        /// <summary>
        /// A flag indicates whether displaying "no content info" is needed or not
        /// </summary>
        public bool ShowNoContentsInfo
        {
            get { return (bool)GetValue(ShowNoContentsInfoProperty); }
            set { SetValue(ShowNoContentsInfoProperty, value); }
        }

        /// <summary>
        /// SubPanel icon's transition height value when it focused.
        /// </summary>
        private int selectTransitionHeight = SizeUtils.GetHeightSize(140);

        /// <summary>
        /// Constructor
        /// </summary>
        public SubThumbnailPanel()
        {
            InitializeComponent();
            InitializeSize();
            isFocused = false;
            PropertyChanged += OnItemsSourcePropertyChanged;
            NoContentInfoText.On<Tizen>().SetFontWeight(FontWeight.Light);

            ButtonList = new List<PanelButton>();
        }

        private void InitializeSize()
        {
            PanelButtonStack.Spacing = SizeUtils.GetWidthSizeDouble(27.5);
            PanelButtonStack.Padding = new Thickness(SizeUtils.GetWidthSize(96), SizeUtils.GetWidthSize(32));

            NoContentInfoText.FontSize = SizeUtils.GetFontSize(28);
        }

        /// <summary>
        /// A method for handling when menu key is pressed
        /// </summary>
        public override void MenuKeyPressed()
        {
            if (isFocused)
            {
                foreach (var item in ButtonList)
                {
                    if (item.isFocused)
                    {
                        item.ShowContextPopup();
                    }
                }
            }
        }

        /// <summary>
        /// An event handler for handling property changed event
        /// </summary>
        /// <param name="sender">A source of event</param>
        /// <param name="e">The event that is occurred when property is changed</param>
        private void OnItemsSourcePropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "ShowNoContentsInfo")
            {
                if (ShowNoContentsInfo)
                {
                    PanelScrollView.IsVisible = false;
                    NoContentInfo.IsVisible = true;
                    HidePanel();
                    return;
                }
                else
                {
                    PanelScrollView.IsVisible = true;
                    NoContentInfo.IsVisible = false;
                }
            }
            else if (e.PropertyName == "ItemsSource")
            {
                PanelButtonStack.Children.Clear();
                ButtonList.Clear();
                foreach (RecentShortcutInfo item in ItemsSource)
                {
                    PanelButton button = new SubPanelThumbnailButton();
                    button.BindingContext = item;
                    button.OnFocusedCommand = new Command(() =>
                    {
                        ChangeStatusCommand?.Execute(HomeStatus.SubPanelFocused);
                        FocusPanel();
                        if (SizeUtils.GetWidthSize((int)button.X) - SizeUtils.GetWidthSize((int)PanelScrollView.ScrollX) < 0)
                        {
                            ScrollToLeft();
                        }
                        else if (SizeUtils.GetWidthSize((int)button.X) + SizeUtils.GetWidthSize(320) > SizeUtils.GetWidthSize(1920))
                        {
                            ScrollToRight();
                        }
                    });
                    button.OnClickedCommand = new Command(() =>
                    {
                        item.DoAction();
                    });
                    button.OnClearCommand = new Command(() =>
                    {
                        OnClearVMCommand.Execute(item.Id);
                    });
                    button.OnClearAllCommand = new Command(() =>
                    {
                        OnClearAllVMCommand.Execute("");
                    });
                    PanelButtonStack.Children.Add(button);
                    ButtonList.Add(button);
                }

                if (!isFocused)
                {
                    HidePanel();
                }
                else
                {
                    isFocused = false;
                    FocusPanel();
                }
            }
        }

        /// <summary>
        /// A method for scrolling to right
        /// </summary>
        private async void ScrollToRight()
        {
            double distance = SizeUtils.GetWidthSize((int)PanelScrollView.ScrollX) + SizeUtils.GetWidthSize(320);
            await Task.Delay(1);
            await PanelScrollView.ScrollToAsync(distance, 0, true);
        }

        /// <summary>
        /// A method for scrolling to left
        /// </summary>
        private async void ScrollToLeft()
        {
            double distance = SizeUtils.GetWidthSize((int)PanelScrollView.ScrollX) - SizeUtils.GetWidthSize(320);
            await Task.Delay(1);
            await PanelScrollView.ScrollToAsync(distance, 0, true);
        }

        /// <summary>
        /// A method for getting Panel Buttons
        /// </summary>
        /// <returns>A list of panel button views</returns>
        public IList<View> GetSubPanelButtons()
        {
            return PanelButtonStack.Children;
        }

        /// <summary>
        /// A method for hiding the panel
        /// </summary>
        public override void HidePanel()
        {
            if (NoContentInfo.IsVisible)
            {
                TranslationY = 0;
                Opacity = 0;
            }
            else
            {
                isFocused = false;
                foreach (var item in PanelButtonStack.Children)
                {
                    item.IsEnabled = false;
                }

                PanelScrollView.ScrollToAsync(0, 0, true);
                AnimationExtensions.AbortAnimation(this, "PanelAnimation");
                var currentTranslationY = TranslationY;
                var diff = selectTransitionHeight - currentTranslationY;
                var currentOpacity = Opacity;
                Animation animation = new Animation();
                Animation translateAnimation = new Animation(v => TranslationY = (currentTranslationY + diff * v));
                Animation fadeAnimation = new Animation(v => Opacity = currentOpacity * (1 - v));
                animation.Add(0, 1, translateAnimation);
                animation.Add(0, 1, fadeAnimation);
                animation.Commit(this, "PanelAnimation", length: 300);
            }
        }

        /// <summary>
        /// A method for showing the panel
        /// </summary>
        public override void ShowPanel()
        {
            if (NoContentInfo.IsVisible)
            {
                NoContentInfo.IsEnabled = false;
                Opacity = 1;
            }
            else
            {
                isFocused = false;
                foreach (var item in PanelButtonStack.Children)
                {
                    item.IsEnabled = true;
                    item.FindByName<Xamarin.Forms.Image>("ThumnailDimLayer").Opacity = 1;
                }

                AnimationExtensions.AbortAnimation(this, "PanelAnimation");
                var currentTranslationY = TranslationY;
                var currentOpacity = Opacity;
                var diff = 1 - currentOpacity;
                Animation animation = new Animation();
                Animation translateAnimation = new Animation(v => TranslationY = (currentTranslationY * (1 - v)));
                Animation fadeAnimation = new Animation(v => Opacity = currentOpacity + diff * v);
                animation.Add(0, 1, translateAnimation);
                animation.Add(0, 1, fadeAnimation);
                animation.Commit(this, "PanelAnimation", length: 300);
            }
        }

        /// <summary>
        /// A method for handling panel focused event
        /// </summary>
        public override void FocusPanel()
        {
            if (isFocused || ShowNoContentsInfo)
            {
                return;
            }

            isFocused = true;

            foreach (var item in PanelButtonStack.Children)
            {
                item.FindByName<Xamarin.Forms.Image>("ThumnailDimLayer").Opacity = 0;
            }

            var button = PanelButtonStack.Children[0];
            button.FindByName<Button>("ButtonFocusArea").Focus();

            AnimationExtensions.AbortAnimation(this, "PanelAnimation");
            var currentTranslationY = TranslationY;
            var diff = -selectTransitionHeight - currentTranslationY;
            Animation animation = new Animation();
            Animation translateAnimation = new Animation(v => TranslationY = (currentTranslationY + diff * v));
            animation.Add(0.5, 1, translateAnimation);
            animation.Commit(this, "PanelAnimation", length: 600);
        }

        /// <summary>
        ///  A method for handling to hide panel without animation
        /// </summary>
        public override void ForceHidePanel()
        {
            foreach (var item in PanelButtonStack.Children)
            {
                item.IsEnabled = true;
                item.FindByName<Xamarin.Forms.Image>("ThumnailDimLayer").Opacity = 1;
            }

            this.TranslationY = selectTransitionHeight;
            Opacity = 1;
        }
    }
}