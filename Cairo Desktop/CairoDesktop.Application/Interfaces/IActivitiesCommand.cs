using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CairoDesktop.Application.Interfaces
{
    public interface IActivitiesCommand
    {
        /// <summary>
        /// Metadata to describe the command, including its unique identifier
        /// </summary>
        IActivitiesCommandInfo Info { get; }

        /// <summary>
        /// Called by the CommandService when the command is invoked
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        bool Execute(params (string name, object value)[] parameters);
    }
}
