using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Tizen;

namespace CoreApp
{
    public class Sniper
    {
        private IntPtr nativeWindow;
        private string storagePath;
        private int imageWidth;
        private int imageHeight;
        public bool SkipUpdateFlag;
		private static InterOp.SniperCallback callbacks;

        public event EventHandler<Event> UpdatedEvent;
        public event EventHandler<Event> AddRemoveEvent;
        public event EventHandler<Event> SkipUpdateEvent;

        public class Event : EventArgs
        {
            public string AppId;
            public string InstanceId;
            public string Info;
        }

        private void WriteLog(string message, [CallerFilePath] string file = "", [CallerMemberName] string func = "", [CallerLineNumber] int line = 0)
        {
            Log.Debug("sniper", message);
        }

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

        public Sniper(IntPtr win, string path, int w, int h)
        {
            nativeWindow = win;
            storagePath = path;
            imageWidth = w;
            imageHeight = h;
            SkipUpdateFlag = false;
        }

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
                InterOp.Sniper_init(nativeWindow, callbacks, storagePath, imageWidth, imageHeight);
            }
            catch (DllNotFoundException e)
            {
                WriteLog("Loadable library is not found " + e.StackTrace);
            }

            WriteLog("Sniper starts monitoring : " + storagePath + "ImageSize : " + imageWidth + "x" + imageHeight);
        }

        public void StopMonitor()
        {
            try
            {
                InterOp.Sniper_fini();
            }
            catch (DllNotFoundException e)
            {
                WriteLog("Loadable library is not found " + e.StackTrace);
            }

            WriteLog("Sniper stops monitoring : " + storagePath + "ImageSize : " + imageWidth + "x" + imageHeight);
        }

        public void RequestUpdate(string instanceId)
        {
            try
            {
                InterOp.Sniper_request_update(instanceId);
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
