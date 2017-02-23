using System;
using TVHome.DataModels;

namespace TVHome.Utils
{
    public interface IFileSystemWatcherAPIs
    {
        event EventHandler<EventArgs> CustomChanged;
        void run();
    }
}
