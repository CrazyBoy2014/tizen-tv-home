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

using System;

namespace TVApps.Models
{
    public class AppItem
    {
        string[] titles = { "Hello", "Tizen", "C#" };
        string[] images = {"t1.png", "t2.png", "t3.png"};
        string[] colors = { "#ffc0cb", "#d3ffce", "#20b2aa", "#cbbeb5", "#66cccc", "#4169e1" };
        public string Title { get; set; }
        public int ID { get; set; }
        public string IconUrl { get; set; }
        public DateTime InstallDate { get; set; }
        public string IconColor { get; set; }

        public AppItem()
        {
            Random r = new Random();
            Title = titles[r.Next(0, 3)];
            InstallDate = DateTime.Now;
            IconUrl = images[r.Next(0, 3)];
            IconColor = colors[r.Next(0, 6)];
        }
    }
}
