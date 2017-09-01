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
using System.IO;
using System.Text;

namespace LibTVRefCommonPortable.Stubs
{
    /// <summary>
    /// A unit test stub for FileSystemUtils
    /// </summary>
    public class FileSystemAPITestStub : IFileSystemAPIs
    {
        /// <summary>
        /// A directory path which should be used for app data storing.
        /// </summary>
        public string AppDataStorage
        {
            get
            {
                return "test_app_data_path/";
            }
        }

        /// <summary>
        /// A directory path which should be used for app resource storing.
        /// </summary>
        public string AppResourceStorage
        {
            get
            {
                return "test_app_resource_path/";
            }
        }

        /// <summary>
        /// A directory path which should be used for sharing between apps.
        /// </summary>
        public string PlatformShareStorage
        {
            get
            {
                return "test_platform_share_path/";
            }
        }

        /// <summary>
        /// A method closes the file.
        /// </summary>
        /// <param name="stream">A file descriptor</param>
        public void CloseFile(Stream stream)
        {
        }

        /// <summary>
        /// A method flushing the stream to write remains.
        /// </summary>
        /// <param name="stream">A file descriptor</param>
        public void Flush(Stream stream)
        {
        }

        /// <summary>
        /// A method checks if a file existence in the file system.
        /// </summary>
        /// <param name="filePath">A file path</param>
        /// <returns>An existence of the file</returns>
        public bool IsFileExist(string filePath)
        {
            return true;
        }

        /// <summary>
        /// A method checks if file is read to use.
        /// </summary>
        /// <param name="filePath">A file path</param>
        /// <returns>A status of ready</returns>
        public bool IsFileReady(string filePath)
        {
            return true;
        }

        /// <summary>
        /// A method opens a file on the given mode.
        /// </summary>
        /// <param name="filePath">A file path</param>
        /// <param name="mode">An opening mode</param>
        /// <returns>A file descriptor</returns>
        public Stream OpenFile(string filePath, UtilFileMode mode)
        {
            if (mode != UtilFileMode.Open)
            {
                throw new NotImplementedException();
            }

            if (filePath.Contains("pinned_apps_info"))
            {
                StringBuilder pinnedApps = new StringBuilder();

                pinnedApps.Append("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
                pinnedApps.Append("<ArrayOfAppShortcutInfo");
                pinnedApps.Append(" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"");
                pinnedApps.Append(" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">");
                pinnedApps.Append("  <AppShortcutInfo>");
                pinnedApps.Append("    <AppID>org.tizen.xahome</AppID>");
                pinnedApps.Append("  </AppShortcutInfo>");
                pinnedApps.Append("  <AppShortcutInfo>");
                pinnedApps.Append("    <AppID>org.tizen.xaapps</AppID>");
                pinnedApps.Append("  </AppShortcutInfo>");
                pinnedApps.Append("  <AppShortcutInfo>");
                pinnedApps.Append("    <AppID>org.tizen.xamediahub</AppID>");
                pinnedApps.Append("  </AppShortcutInfo>");
                pinnedApps.Append("  <AppShortcutInfo>");
                pinnedApps.Append("    <AppID>org.tizen.settings</AppID>");
                pinnedApps.Append("  </AppShortcutInfo>");
                pinnedApps.Append("  <AppShortcutInfo>");
                pinnedApps.Append("    <AppID>org.tizen.example.TocToc.Tizen</AppID>");
                pinnedApps.Append("  </AppShortcutInfo>");
                pinnedApps.Append("  <AppShortcutInfo>");
                pinnedApps.Append("    <AppID>org.tizen.example.YouTube.Tizen</AppID>");
                pinnedApps.Append("  </AppShortcutInfo>");
                pinnedApps.Append("  <AppShortcutInfo>");
                pinnedApps.Append("    <AppID>org.tizen.example.Toda.Tizen</AppID>");
                pinnedApps.Append("  </AppShortcutInfo>");
                pinnedApps.Append("  <AppShortcutInfo>");
                pinnedApps.Append("    <AppID>org.tizen.example.Butterfly4.Tizen</AppID>");
                pinnedApps.Append("  </AppShortcutInfo>");
                pinnedApps.Append("  <AppShortcutInfo>");
                pinnedApps.Append("    <AppID>org.tizen.example.Butterfly5.Tizen</AppID>");
                pinnedApps.Append("  </AppShortcutInfo>");
                pinnedApps.Append("  <AppShortcutInfo>");
                pinnedApps.Append("    <AppID>org.tizen.example.Butterfly6.Tizen</AppID>");
                pinnedApps.Append("  </AppShortcutInfo>");
                pinnedApps.Append("  <AppShortcutInfo>");
                pinnedApps.Append("    <AppID>org.tizen.example.Butterfly7.Tizen</AppID>");
                pinnedApps.Append("  </AppShortcutInfo>");
                pinnedApps.Append("  <AppShortcutInfo>");
                pinnedApps.Append("    <AppID>org.tizen.example.Butterfly8.Tizen</AppID>");
                pinnedApps.Append("  </AppShortcutInfo>");
                pinnedApps.Append("  <AppShortcutInfo>");
                pinnedApps.Append("    <AppID>org.tizen.example.Butterfly9.Tizen</AppID>");
                pinnedApps.Append("  </AppShortcutInfo>");
                pinnedApps.Append("  <AppShortcutInfo>");
                pinnedApps.Append("    <AppID>org.tizen.example.Butterfly10.Tizen</AppID>");
                pinnedApps.Append("  </AppShortcutInfo>");
                pinnedApps.Append("  <AppShortcutInfo>");
                pinnedApps.Append("    <AppID>org.tizen.example.Butterfly11.Tizen</AppID>");
                pinnedApps.Append("  </AppShortcutInfo>");
                pinnedApps.Append("  <AppShortcutInfo>");
                pinnedApps.Append("    <AppID></AppID>");
                pinnedApps.Append("  </AppShortcutInfo>");
                pinnedApps.Append("</ArrayOfAppShortcutInfo>");

                MemoryStream stream = new MemoryStream();
                StreamWriter writer = new StreamWriter(stream);
                writer.Write(pinnedApps.ToString());
                writer.Flush();
                stream.Position = 0;
                return stream;
            }

            throw new NotImplementedException();
        }
    }
}
