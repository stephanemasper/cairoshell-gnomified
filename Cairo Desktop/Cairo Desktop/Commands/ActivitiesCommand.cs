using CairoDesktop.Application.Interfaces;
using CairoDesktop.Application.Structs;
using CairoDesktop.Common;
using CairoDesktop.Common.Localization;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CairoDesktop.Commands
{
    public class ActivitiesCommand : IActivitiesCommand
    {
        public IActivitiesCommandInfo Info => _info;

        private readonly ActivitiesCommandInfo _info = new ActivitiesCommandInfo();


        public bool Execute(params (string name, object value)[] parameters)
        {
            System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();
            FileVersionInfo fvi = FileVersionInfo.GetVersionInfo(assembly.Location);
            string version = fvi.FileVersion;

            CairoMessage.Show(
                DisplayString.sAbout_Version + " " + version + " - " + DisplayString.sAbout_PreRelease
                + "\n\n" + string.Format(DisplayString.sAbout_Copyright, DateTime.Now.Year.ToString()), "Cairo Desktop Environment", CairoMessageImage.Default);

            return true;
        }
    }

    public class ActivitiesCommandInfo : IActivitiesCommandInfo
    {
        public string Identifier => "Activities";

        public string Description => "Opens the Activities window.";

        public string Label => DisplayString.sActivitiesMenu;

        public bool IsAvailable => true;

        public IReadOnlyCollection<CairoCommandParameter> Parameters => null;
    }
}
