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
using System.ComponentModel;

using TVApps.Controls;
using TVApps.TizenTV.Renderer;
using Xamarin.Forms.Platform.Tizen;

[assembly: ExportRenderer(typeof(NinePatchImage), typeof(NinePatchImageRenderer))]
namespace TVApps.TizenTV.Renderer
{
    class NinePatchImageRenderer : ImageRenderer
    {
        protected override void OnElementChanged(ElementChangedEventArgs<Xamarin.Forms.Image> e)
        {
            base.OnElementChanged(e);
            UpdateBorder();
        }

        protected override void OnElementPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if ((e.PropertyName == NinePatchImage.BorderBottomProperty.PropertyName)
                || (e.PropertyName == NinePatchImage.BorderLeftProperty.PropertyName)
                || (e.PropertyName == NinePatchImage.BorderRightProperty.PropertyName)
                || (e.PropertyName == NinePatchImage.BorderTopProperty.PropertyName))
            {
                UpdateBorder();
            }

            base.OnElementPropertyChanged(sender, e);
        }

        void UpdateBorder()
        {
            var img = Element as NinePatchImage;
            Control.SetBorder(img.BorderLeft, img.BorderRight, img.BorderTop, img.BorderBottom);
        }

        protected override void UpdateAfterLoading()
        {
            base.UpdateAfterLoading();
            UpdateBorder();
        }
    }
}
