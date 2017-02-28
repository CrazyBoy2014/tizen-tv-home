using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace TVHome.Utils
{
    //
    // 요약:
    //     운영 체제에서 파일을 여는 방법을 지정합니다.
    public enum UtilFileMode
    {
        CreateNew = 1,
        Create = 2,
        Open = 3,
        OpenOrCreate = 4,
        Truncate = 5,
        Append = 6
    }
    public interface IFileSystemAPIs
    {
        Stream OpenFile(string filePath, UtilFileMode mode);
        void Flush(Stream stream);
        void CloseFile(Stream stream);

    }
}
