using System;
using System.Collections.Generic;
using Rhino;
using Rhino.Commands;
using Rhino.Display;

namespace ImgTools
{
    /// <summary>Toggles the active viewport between Z Depth and the mode it had before.</summary>
    public class ZDepthCommand : Command
    {
        public ZDepthCommand()
        {
            Instance = this;
        }

        ///<summary>The only instance of this command.</summary>
        public static ZDepthCommand Instance { get; private set; }

        public override string EnglishName => "ZDepth";

        protected override Result RunCommand(RhinoDoc doc, RunMode mode)
        {
            var view = doc.Views.ActiveView;
            if (view == null)
                return Result.Failure;
            var depth = ZDepthDisplayMode.Ensure();
            if (depth == null)
                return Result.Failure;

            var viewport = view.ActiveViewport;
            if (PassDisplayMode.Toggle(viewport, depth))
                RhinoApp.WriteLine("Z Depth on in {0} ({1}). Run ZDepth again to switch back; ZDepthRange to change the range.",
                    viewport.Name, ZDepthSettings.Describe(doc));
            else
                RhinoApp.WriteLine("Z Depth off in {0}.", viewport.Name);
            view.Redraw();
            return Result.Success;
        }
    }
}
