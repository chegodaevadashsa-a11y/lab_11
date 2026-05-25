using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_11.ViewModels
{
    public class AboutViewModel
    {
        public string AppName
        {
            get { return "Телефонная книга MVVM"; }
        }

        public string Version
        {
            get { return "Версия 2.0"; }
        }
    }
}