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

namespace TVHome.ViewModels
{
    /// <summary>
    /// An interface for TV Home MainPageViewModel
    /// </summary>
    interface IHomeViewModel
    {
        /// <summary>
        /// A method for invoking PropertyChanged event
        /// </summary>
        /// <param name="name">The name of property</param>
        void OnPropertyChanged(string name);

        /// <summary>
        /// A method changes CurrentStatus according to parameter
        /// </summary>
        /// <param name="newStatus">The next status name</param>
        /// <param name="isForceUpdate">A flag indicates whether CurrentStatus to be changed or not</param>
        void ChangeCurrentStatus(HomeStatus newStatus, bool isForceUpdate);
    }
}
