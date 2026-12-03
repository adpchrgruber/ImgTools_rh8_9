using System;
using System.Collections.Generic;
using Rhino;
using Rhino.Commands;
using Rhino.Display;

namespace ImgTools
{
    /// <summary>Toggles the active viewport between Clown ID and the mode it had before.</summary>
    public class ClownIdCommand : Command
    {
        public ClownIdCommand()
        {
            Instance = this;
        }

        ///<summary>The only instance of this command.</summary>
        public static ClownIdCommand Instance { get; private set; }

        public override string EnglishName => "ClownID";

        protected override Result RunCommand(RhinoDoc doc, RunMode mode)
        {
            var view = doc.Views.ActiveView;
            if (view == null)
                return Result.Failure;
            var clown = ClownDisplayMode.Ensure();
            if (clown == null)
                return Result.Failure;

            var viewport = view.ActiveViewport;
            if (PassDisplayMode.Toggle(viewport, clown))
                RhinoApp.WriteLine("Clown ID on in {0}. Run ClownID again to switch back.", viewport.Name);
            else
                RhinoApp.WriteLine("Clown ID off in {0}.", viewport.Name);
            view.Redraw();
            return Result.Success;
        }
    }
}
