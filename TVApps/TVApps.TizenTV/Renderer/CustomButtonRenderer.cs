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

using LibTVRefCommonTizen.Ports;
using System;

using TVApps.Controls;
using TVApps.TizenTV.Renderer;
using Xamarin.Forms.Platform.Tizen;

[assembly: ExportRenderer(typeof(CustomButton), typeof(CustomButtonRenderer))]
namespace TVApps.TizenTV.Renderer
{
    class CustomButtonRenderer : ButtonRenderer//ViewRenderer<Xamarin.Forms.Button, Button>
    {
        protected override void OnElementChanged(ElementChangedEventArgs<Xamarin.Forms.Button> args)
        {
            DebuggingPort.D("OnElementChanged");
            base.OnElementChanged(args);

            if (Control == null ||
                Element == null)
            {
                return;
            }

            if (args.NewElement == null)
            {
                return;
            }

            Control.Pressed += KeyDown;
            Control.Released += KeyUp;

            DebuggingPort.D("OnElementChanged - REGISTERED");
        }

        private void KeyUp(object sender, EventArgs e)
        {
            DebuggingPort.D("KeyUp");
            CustomButton BtnElement = Element as CustomButton;
            BtnElement.OnButtonUp.Invoke(sender, e);
        }

        private void KeyDown(object sender, EventArgs e)
        {
            DebuggingPort.D("KeyDown");
            CustomButton BtnElement = Element as CustomButton;
            BtnElement.OnButtonDown.Invoke(sender, e);
        }
    }
}
