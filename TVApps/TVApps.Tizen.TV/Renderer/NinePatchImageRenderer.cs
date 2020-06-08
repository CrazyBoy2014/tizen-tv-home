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

using TVApps.Controls;
using TVApps.TizenTV.Renderer;
using Xamarin.Forms.Platform.Tizen;

[assembly: Xamarin.Forms.ExportRenderer(typeof(NinePatchImage), typeof(NinePatchImageRenderer))]
namespace TVApps.TizenTV.Renderer
{
    /// <summary>
    /// A custom renderer for NinePatchImage
    /// </summary>
    /// <see cref="NinePatchImage"/>
    class NinePatchImageRenderer : ImageRenderer
    {
        /// <summary>
        /// Updates border when Element is changed
        /// </summary>
        /// <param name="args">An image element changed event's argument </param>
        protected override void OnElementChanged(ElementChangedEventArgs<Xamarin.Forms.Image> args)
        {
            base.OnElementChanged(args);
            UpdateBorder();
        }

        /// <summary>
        /// Updates border when ElementProperty is changed
        /// </summary>
        /// <param name="sender">The source of the event</param>
        /// <param name="args">An image element property changed event's argument </param>
        protected override void OnElementPropertyChanged(object sender, PropertyChangedEventArgs args)
        {
            if ((args.PropertyName == NinePatchImage.BorderBottomProperty.PropertyName)
                || (args.PropertyName == NinePatchImage.BorderLeftProperty.PropertyName)
                || (args.PropertyName == NinePatchImage.BorderRightProperty.PropertyName)
                || (args.PropertyName == NinePatchImage.BorderTopProperty.PropertyName))
            {
                UpdateBorder();
            }

            base.OnElementPropertyChanged(sender, args);
        }

        /// <summary>
        /// A method updates border of Control(Native Image)
        /// </summary>
        void UpdateBorder()
        {
            var img = Element as NinePatchImage;
            Control.SetBorder(img.BorderLeft, img.BorderRight, img.BorderTop, img.BorderBottom);
        }

        /// <summary>
        /// A method updates border of Control(Native Image) after loading
        /// </summary>
        protected override void UpdateAfterLoading(bool initialize)
        {
            base.UpdateAfterLoading(initialize);
            UpdateBorder();
        }
    }
}
