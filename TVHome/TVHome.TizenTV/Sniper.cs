using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Tizen;

namespace CoreApp
{
    /// <summary>
    /// Handles recent screen shot of launched applications
    /// </summary>
    public class Sniper
    {
        /// <summary>
        /// Main window of the application
        /// </summary>
        private IntPtr nativeWindow;

        /// <summary>
        /// A path of storage for recent screen shot of launched application
        /// </summary>
        private string storagePath;

        /// <summary>
        /// A width of recent screen shot
        /// </summary>
        private int imageWidth;

        /// <summary>
        /// A height of recent screen shot
        /// </summary>
        private int imageHeight;

        /// <summary>
        /// A flag indicates whether updating recent screen shot or not
        /// </summary>
        public bool SkipUpdateFlag;

        /// <summary>
        /// Callbacks of sniper events
        /// </summary>
		private static InterOp.SniperCallback callbacks;

        /// <summary>
        /// A EventHandler handles recent screen shot update event
        /// </summary>
        public event EventHandler<Event> UpdatedEvent;

        /// <summary>
        /// A EventHandler handles add or remove application
        /// </summary>
        public event EventHandler<Event> AddRemoveEvent;

        /// <summary>
        /// A EventHandler handles skip update event
        /// </summary>
        public event EventHandler<Event> SkipUpdateEvent;

        /// <summary>
        /// TODO : Comment this
        /// </summary>
        public class Event : EventArgs
        {
            public string AppId;
            public string InstanceId;
            public string Info;
        }

        /// <summary>
        /// A method for writing debug log
        /// </summary>
        /// <param name="message">A log message</param>
        /// <param name="file">A path of caller file</param>
        /// <param name="func">A name of caller function</param>
        /// <param name="line">A line number of caller line</param>
        private void WriteLog(string message, [CallerFilePath] string file = "", [CallerMemberName] string func = "", [CallerLineNumber] int line = 0)
        {
            Log.Debug("sniper", message);
        }

        /// <summary>
        /// A method for handling launched application
        /// </summary>
        /// <param name="appId">An ID of launched application</param>
        /// <param name="instanceId">An instance ID of launched application</param>
        private void AddedCallback(string appId, string instanceId)
        {
            EventHandler<Event> handler = AddRemoveEvent;
            Event eventInfo;

            WriteLog("Added " + appId + " " + instanceId);

            if (handler == null)
            {
                return;
            }

            try
            {
                eventInfo = new Event();
            }
            catch (Exception e)
            {
                WriteLog("Updated Exception : " + e.Message);
                return;
            }

            eventInfo.AppId = appId;
            eventInfo.InstanceId = instanceId;
            eventInfo.Info = "Added";

            handler(this, eventInfo);
        }

        /// <summary>
        /// A method for handling terminated application
        /// </summary>
        /// <param name="appId">An ID of terminated application</param>
        /// <param name="instanceId">An instance ID of terminated application</param>
        private void RemovedCallback(string appId, string instanceId)
        {
            EventHandler<Event> handler = AddRemoveEvent;
            Event eventInfo;

            WriteLog("Removed " + appId + " " + instanceId);

            if (handler == null)
            {
                return;
            }

            try
            {
                eventInfo = new Event();
            }
            catch (Exception e)
            {
                WriteLog("Updated Exception : " + e.Message);
                return;
            }

            eventInfo.AppId = appId;
            eventInfo.InstanceId = instanceId;
            eventInfo.Info = "Removed";

            handler(this, eventInfo);
        }

        /// <summary>
        /// A method for handling application screen is updated
        /// </summary>
        /// <param name="appId">An ID of application that screen is updated</param>
        /// <param name="instanceId">An instance ID of application that screen is updated</param>
        /// <param name="Filename">A path of application screen shot</param>
        private void UpdatedCallback(string appId, string instanceId, string Filename)
        {
            EventHandler<Event> handler = UpdatedEvent;
            Event eventInfo;

            WriteLog("Updated " + appId + " " + instanceId + " " + Filename);

            if (handler == null)
            {
                return;
            }

            try
            {
                eventInfo = new Event();
            }
            catch (Exception e)
            {
                WriteLog("Updated Exception : " + e.Message);
                return;
            }

            eventInfo.Info = Filename;
            eventInfo.AppId = appId;
            eventInfo.InstanceId = instanceId;

            handler(this, eventInfo);
        }

        /// <summary>
        /// A method for handling screen update is skipped
        /// </summary>
        /// <param name="appId">An ID of application that screen update is skipped</param>
        /// <param name="instanceId">An instance ID of application that screen update is skipped</param>
        /// <param name="Filename">A path of application screen shot</param>
        /// <returns>Returns finish code</returns>
        private int SkipUpdateCallback(string appId, string instanceId, string Filename)
        {
            EventHandler<Event> handler = SkipUpdateEvent;
            Event eventInfo;

            WriteLog("SkipUpdate" + appId + " " + instanceId + " " + Filename);

            if (handler == null)
            {
                return 0;
            }

            try
            {
                eventInfo = new Event();
            }
            catch (Exception e)
            {
                WriteLog("SkipUpdated Exception : " + e.Message);
                return 0;
            }

            eventInfo.Info = Filename;
            eventInfo.AppId = appId;
            eventInfo.InstanceId = instanceId;

            handler(this, eventInfo);

            if (SkipUpdateFlag)
            {
                WriteLog("Update is skipped : " + Filename);
                SkipUpdateFlag = false;
                return 1;
            }

            return 0;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="window">Main window of this application</param>
        /// <param name="path">Storage path</param>
        /// <param name="width">Screen shot width</param>
        /// <param name="height">Screen shot height</param>
        public Sniper(IntPtr window, string path, int width, int height)
        {
            nativeWindow = window;
            storagePath = path;
            imageWidth = width;
            imageHeight = height;
            SkipUpdateFlag = false;
        }

        /// <summary>
        /// A method for starting monitoring
        /// Adds callbacks and initialize Sniper class
        /// </summary>
        public void StartMonitor()
        {
            try
            {
                callbacks = new InterOp.SniperCallback();
                callbacks.Added = new InterOp.CallbackAddedRemoved(AddedCallback);
                callbacks.Removed = new InterOp.CallbackAddedRemoved(RemovedCallback);
                callbacks.Updated = new InterOp.CallbackUpdated(UpdatedCallback);
                callbacks.SkipUpdate = new InterOp.CallbackSkipUpdate(SkipUpdateCallback);
            }
            catch (Exception e)
            {
                throw new SniperException(e.Message);
            }

            try
            {
                InterOp.sniper_init(nativeWindow, callbacks, storagePath, imageWidth, imageHeight);
            }
            catch (DllNotFoundException e)
            {
                WriteLog("Loadable library is not found " + e.StackTrace);
            }

            WriteLog("Sniper starts monitoring : " + storagePath + "ImageSize : " + imageWidth + "x" + imageHeight);
        }

        /// <summary>
        /// A method stops monitoring
        /// </summary>
        public void StopMonitor()
        {
            try
            {
                InterOp.sniper_fini();
            }
            catch (DllNotFoundException e)
            {
                WriteLog("Loadable library is not found " + e.StackTrace);
            }

            WriteLog("Sniper stops monitoring : " + storagePath + "ImageSize : " + imageWidth + "x" + imageHeight);
        }

        /// <summary>
        /// A method requests updating application screen shot
        /// </summary>
        /// <param name="instanceId">An instance ID of application</param>
        public void RequestUpdate(string instanceId)
        {
            try
            {
                InterOp.sniper_request_update(instanceId);
            }
            catch (DllNotFoundException e)
            {
                WriteLog("Loadable library is not found " + e.StackTrace);
            }

            WriteLog("Sniper requests update (" + instanceId + ") : " + storagePath + "ImageSize : " + imageWidth + "x" + imageHeight);
        }
    }
}

/* End of a file */
