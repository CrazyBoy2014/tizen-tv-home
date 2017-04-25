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
using System.Windows.Input;
using System.Collections.Generic;
using LibTVRefCommonPortable.Utils;
using System;

namespace TVHome.Views
{
    /// <summary>
    /// Sub Panel in Main Page
    /// </summary>
    public partial class SubPanel : Panel
    {
        /// <summary>
        /// A list of PanelButtons.
        /// </summary>
        private List<PanelButton> ButtonList;

        /// <summary>
        /// A list of Button's Views.
        /// </summary>
        private List<View> ButtonViewList;

        /// <summary>
        /// A Command will be executed the button is moved.
        /// </summary>
        public ICommand OnMoveCommand { get; set; }

        /// <summary>
        /// SubPanel icon's transition height value when it focused.
        /// </summary>
        private int selectTransitionHeight = SizeUtils.GetHeightSize(146);

        public IList<View> GetSubPanelButtons()
        {
            return PanelButtonStack.Children;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        public SubPanel()
        {
            InitializeComponent();
            isFocused = false;
            isMoveMode = false;

            ButtonList = new List<PanelButton>();
            ButtonViewList = new List<View>();
            PropertyChanged += OnItemsSourcePropertyChanged;

            MessagingCenter.Subscribe<App>(this, "MenuKeyPressed", (sender) =>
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
            });
        }
        /// <summary>
        /// A event handler for handling property changed event
        /// </summary>
        /// <param name="sender">A source of event</param>
        /// <param name="e">The event that is occurred when property is changed</param>
        private void OnItemsSourcePropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != "ItemsSource")
            {
                return;
            }

            PanelButtonStack.Children.Clear();
            ButtonViewList.Clear();
            ButtonList.Clear();
            foreach (ShortcutInfo item in ItemsSource)
            {
                PanelButton button;

                if (item is AppShortcutInfo)
                {
                    if (item.StateDescriptions["default"].Label.Equals("All apps")
                        || item.StateDescriptions["default"].Label.Equals("Add pin"))
                    {
                        button = new SubPanelAllAppsButton();
                        ButtonList.Add(button);
                    }
                    else if (item.StateDescriptions["default"].Label.Equals("Media Hub"))
                    {
                        button = new SubPanelReservedButton();
                        ButtonList.Add(button);
                    }
                    else
                    {
                        button = new SubPanelButton();
                        button.OnMoveCommand = new Command<string>((direction) =>
                        {
                            int index = ButtonViewList.IndexOf(button.View);
                            if (direction.Equals("Right"))
                            {
                                MoveItemToRight(index);
                            }
                            else if (direction.Equals("Left"))
                            {
                                MoveItemToLeft(index);
                            }
                        });

                        button.OnMoveFinishedCommand = new Command(() =>
                        {
                            // TODO : This is triggered by LongTap event.
                            isMoveMode = !isMoveMode;

                            OnMoveCommand.Execute(isMoveMode);

                            ChangeLayoutButtons(isMoveMode);
                            ChangeIsEnabledProperty(button.View);
                            button.ChangeMoveMode(isMoveMode, false);

                            if (!isMoveMode)
                            {
                                foreach (var viewItem in ButtonViewList)
                                {
                                    viewItem.TranslateTo(SizeUtils.GetWidthSize((int)viewItem.TranslationX), 0, 0);
                                }
                                OnMoveVMCommand.Execute(ButtonViewList);
                            }
                        });
                    }

                    ButtonList.Add(button);
                }
                else
                {
                    button = new SubPanelSettingButton();
                }

                button.View.BindingContext = item;
                button.OnFocusedCommand = new Command(() =>
                {
                    FocusPanel();

                    if (SizeUtils.GetWidthSize((int)button.View.X) - SizeUtils.GetWidthSize((int)PanelScrollView.ScrollX) < 0)
                    {
                        ScrollToLeft();
                    }
                    else if (SizeUtils.GetWidthSize((int)button.View.X) + SizeUtils.GetWidthSize(216) > SizeUtils.GetWidthSize(1920))
                    {
                        ScrollToRight();
                    }
                });
                button.OnClickedCommand = new Command(() =>
                {
                    item.DoAction();
                });
                button.OnUnpinCommand = new Command(() =>
                {
                    AppShortcutInfo shortcut = (AppShortcutInfo)button.View.BindingContext;
                    OnUnpinVMCommand.Execute(shortcut.AppID);
                });

                PanelButtonStack.Children.Add(button.View);
                ButtonViewList.Add(button.View);
            }

            OnItemSourceChanged(EventArgs.Empty);

            if (!isFocused)
            {
                ShowPanel();
            }
            else
            {
                isFocused = false;
                FocusPanel();
            }
        }

        private async void ScrollToRight()
        {
            double distance = SizeUtils.GetWidthSize((int)PanelScrollView.ScrollX) + SizeUtils.GetWidthSize(216);
            await Task.Delay(1);
            await PanelScrollView.ScrollToAsync(distance, 0, true);
        }

        private async void ScrollToLeft()
        {
            double distance = SizeUtils.GetWidthSize((int)PanelScrollView.ScrollX) - SizeUtils.GetWidthSize(216);
            await Task.Delay(1);
            await PanelScrollView.ScrollToAsync(distance, 0, true);
        }

        /// <summary>
        /// A method is called when apps subpanel is changed to move mode and change item's IsEnabled property.
        /// </summary>
        /// <param name="selectedBtn">A selected button view to move</param>
        private void ChangeIsEnabledProperty(View selectedBtn)
        {
            foreach (var item in PanelButtonStack.Children)
            {
                if (item != selectedBtn)
                {
                    item.IsEnabled = !isMoveMode;
                }
            }
        }

        /// <summary>
        /// A method for changing button's LayoutOptions in SubPanel according to parameter
        /// </summary>
        /// <param name="isMoveMode">A flag indicates whether the SubPanel is MoveMode or not</param>
        private void ChangeLayoutButtons(bool isMoveMode)
        {
            foreach (var item in ButtonList)
            {
                item.ChangeLayoutOptions(isMoveMode);
            }
        }

        /// <summary>
        /// A method for hiding the panel
        /// </summary>
        public override async void HidePanel()
        {
            isFocused = false;
            foreach (var item in PanelButtonStack.Children)
            {
                item.IsEnabled = false;
            }

#pragma warning disable CS4014
            PanelScrollView.ScrollToAsync(0, 0, true);
            this.TranslateTo(0, selectTransitionHeight, 300);
#pragma warning restore CS4014
            await this.FadeTo(0, 300);
        }

        /// <summary>
        /// A method for showing the panel
        /// </summary>
        public override async void ShowPanel()
        {
            isFocused = false;
            foreach (var item in PanelButtonStack.Children)
            {
                item.IsEnabled = true;
                item.FindByName<Image>("ButtonDimmedImage").Opacity = 0.99;
                item.FindByName<Image>("ButtonDimmedImage").ScaleTo(1.0, 300);
            }

#pragma warning disable CS4014
            this.TranslateTo(0, 0, 300);
#pragma warning restore CS4014
            await this.FadeTo(0.3, 300);
        }

        /// <summary>
        /// A method for handling panel focused event
        /// </summary>
        public override async void FocusPanel()
        {
            if (isFocused)
            {
                if (!isMoveMode)
                {
                    OnFocusedCommand.Execute("");
                }

                return;
            }

            OnFocusedCommand.Execute("");

            isFocused = true;
            var button = PanelButtonStack.Children[1];
            button.FindByName<Button>("ButtonFocusArea").Focus();

            foreach (var item in PanelButtonStack.Children)
            {
                var panelButton = item.FindByName<Button>("ButtonFocusArea");
                if (panelButton.IsFocused == true)
                {
                    item.FindByName<Image>("ButtonDimmedImage").Scale = 1.3;
                }
                else
                {
                    item.FindByName<Image>("ButtonDimmedImage").Scale = 1.0;
                }

                item.FindByName<Image>("ButtonDimmedImage").Opacity = 0;
            }

            await Task.Delay(300);
#pragma warning disable CS4014
            this.TranslateTo(0, -selectTransitionHeight, 300);
#pragma warning restore CS4014
            await this.FadeTo(0.99, 300);
        }

        /// <summary>
        /// A method is called when back button is pressed in move mode
        /// </summary>
        public void ChangeToDefaultMode()
        {
            if (isMoveMode)
            {
                isMoveMode = !isMoveMode;

                foreach (var item in ButtonList)
                {
                    if (item.isMoveMode)
                    {
                        ChangeIsEnabledProperty(item.View);
                        item.ChangeMoveMode(isMoveMode, true);
                    }
                    else
                    {
                        item.View.TranslateTo(0, 0, 0);
                    }
                }

                OnMoveCommand.Execute(isMoveMode);
                ChangeLayoutButtons(isMoveMode);

                ButtonViewList.Clear();
                foreach (var stackItem in PanelButtonStack.Children)
                {
                    ButtonViewList.Add(stackItem);
                }
            }
        }

        /// <summary>
        /// A method for moving the selected item to right
        /// </summary>
        /// <param name="index">A index of item to be moved</param>
        private void MoveItemToRight(int index)
        {
            View originItemView = ButtonViewList[index];
            int nextIndex = index + 1;
            if (nextIndex >= PanelButtonStack.Children.Count - 1)
            {
                return;
            }

            View nextItemView = ButtonViewList[nextIndex];

            int translateX = SizeUtils.GetWidthSize((int)originItemView.TranslationX + 216);
            int nextTranslateX = SizeUtils.GetWidthSize((int)nextItemView.TranslationX - 216);

            var animation = new Animation();

            var originScaleDown = new Animation(v => originItemView.Scale = v, 1, 0.92);
            var originScaleUp = new Animation(v => originItemView.Scale = v, 0.92, 1);
            var originTranslate = new Animation(v => originItemView.TranslationX = v, SizeUtils.GetWidthSize((int)originItemView.TranslationX), translateX);
            var nextScaleDown = new Animation(v => nextItemView.Scale = v, 1, 0.81);
            var nextScaleUp = new Animation(v => nextItemView.Scale = v, 0.81, 1);
            var nextTranslate = new Animation(v => nextItemView.TranslationX = v, SizeUtils.GetWidthSize((int)nextItemView.TranslationX), nextTranslateX);

            animation.Add(0, 0.5, originScaleDown);
            animation.Add(0.5, 1, originScaleUp);
            animation.Add(0, 1, originTranslate);
            animation.Add(0, 0.5, nextScaleDown);
            animation.Add(0.5, 1, nextScaleUp);
            animation.Add(0, 1, nextTranslate);

            animation.Commit(this, "MoveRightAnimation", 334);

            if (SizeUtils.GetWidthSize((int)(originItemView.X + translateX+ 216)) - SizeUtils.GetWidthSize((int)PanelScrollView.ScrollX) > SizeUtils.GetWidthSize(1920))
            {
                ScrollToRight();
            }

            ButtonViewList[index] = nextItemView;
            ButtonViewList[nextIndex] = originItemView;
        }

        /// <summary>
        /// A method for moving the selected item to left
        /// </summary>
        /// <param name="index">A index of item to be moved</param>
        private void MoveItemToLeft(int index)
        {
            View originItemView = ButtonViewList[index];
            int prevIndex = index - 1;

            if (prevIndex < 2)
            {
                return;
            }

            View prevItemView = ButtonViewList[prevIndex];

            int translateX = SizeUtils.GetWidthSize((int)originItemView.TranslationX - 216);
            int prevTranslateX = SizeUtils.GetWidthSize((int)prevItemView.TranslationX + 216);

            var animation = new Animation();

            var originScaleDown = new Animation(v => originItemView.Scale = v, 1, 0.92);
            var originScaleUp = new Animation(v => originItemView.Scale = v, 0.92, 1);
            var originTranslate = new Animation(v => originItemView.TranslationX = v, SizeUtils.GetWidthSize((int)originItemView.TranslationX), translateX);
            var prevScaleDown = new Animation(v => prevItemView.Scale = v, 1, 0.81);
            var prevScaleUp = new Animation(v => prevItemView.Scale = v, 0.81, 1);
            var prevTranslate = new Animation(v => prevItemView.TranslationX = v, SizeUtils.GetWidthSize((int)prevItemView.TranslationX), prevTranslateX);

            animation.Add(0, 0.5, originScaleDown);
            animation.Add(0.5, 1, originScaleUp);
            animation.Add(0, 1, originTranslate);
            animation.Add(0, 0.5, prevScaleDown);
            animation.Add(0.5, 1, prevScaleUp);
            animation.Add(0, 1, prevTranslate);

            animation.Commit(this, "MoveLeftAnimation", 334);

            if (SizeUtils.GetWidthSize((int)(originItemView.X + translateX)) - SizeUtils.GetWidthSize((int)PanelScrollView.ScrollX) < 0)
            {
                ScrollToLeft();
            }

            ButtonViewList[index] = prevItemView;
            ButtonViewList[prevIndex] = originItemView;
        }
    }
}