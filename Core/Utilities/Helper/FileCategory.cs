using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Utilities.Helper
{
    public class FileCategory
    {
        //dosya özelleikler, yüklenecek dosyanın 
        public string FolderName { get; set; } // dosya yolu 
        public Dictionary<string, string> ExtensionMimeType { get; set; } //uzantısı
        public double MaximumUploadSizeInByte { get; set; } //kaç mg yğkleicek
    }
}
