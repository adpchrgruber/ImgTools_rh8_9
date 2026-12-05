using System.Drawing;
using Rhino.Display;

namespace ImgTools
{
    /// <summary>The display modes of the passes: copies of Shaded with everything but surfaces off.</summary>
    internal static class PassDisplayMode
    {
        /// <summary>
        /// Finds or creates the mode (as a copy of Shaded, so Rhino keeps building render
        /// meshes for it) and strips everything that is not a surface.
        /// </summary>
        public static DisplayModeDescription Ensure(string name, Color fill)
        {
            var mode = DisplayModeDescription.FindByName(name);
            if (mode == null)
            {
                var id = DisplayModeDescription.CopyDisplayMode(DisplayModeDescription.ShadedId, name);
                mode = DisplayModeDescription.GetDisplayMode(id);
                if (mode == null)
                    return null;
            }

            var a = mode.DisplayAttributes;
            // The conduits paint the background themselves; this keeps the mode consistent where Rhino honours it.
            a.FillMode = DisplayPipelineAttributes.FrameBufferFillMode.SolidColor;
            a.SetFill(fill);
            a.ViewSpecificAttributes.DrawGrid = false;
            a.ViewSpecificAttributes.DrawGridAxes = false;
            a.ViewSpecificAttributes.DrawWorldAxes = false;
            a.ShowCurves = false;
            a.ShowPoints = false;
            a.ShowPointClouds = false;
            a.ShowIsoCurves = false;
            a.ShowSurfaceEdges = false;
            a.ShowTangentEdges = false;
            a.ShowTangentSeams = false;
            a.ShowClipIntersectionEdges = false;
            a.MeshSpecificAttributes.ShowMeshWires = false;
            a.ShowAnnotations = false;
            a.ShowText = false;
            a.ShowLights = false;
            a.ShowClippingPlanes = false;
            a.ShowGrips = false;
            a.CastShadows = false;
            // Newer than the RhinoCommon we compile against; set them when the running Rhino has them.
            foreach (var p in new[] { "PostProcessGamma", "ShowSubDEdges", "ShowSubDBoundary", "ShowSubDCreases", "ShowSubDNonmanifoldEdges", "ShowClippingEdges" })
            {
                var property = typeof(DisplayPipelineAttributes).GetProperty(p);
                if (property != null && property.CanWrite && property.PropertyType == typeof(bool))
                    property.SetValue(a, false);
            }

            DisplayModeDescription.UpdateDisplayMode(mode);
            return DisplayModeDescription.FindByName(name);
        }

        // Per viewport: the last ordinary (non-pass) display mode, shared by every pass view, so
        // stepping from one pass to the next and then switching off returns there, not to the
        // previous pass.
        static readonly System.Collections.Generic.Dictionary<System.Guid, System.Guid> _ordinary =
            new System.Collections.Generic.Dictionary<System.Guid, System.Guid>();

        static readonly string[] PassNames =
        {
            ClownDisplayMode.Name, MaterialIdDisplayMode.Name, ZDepthDisplayMode.Name,
            TraceDisplayModes.ShadowsName, TraceDisplayModes.AoName, TraceDisplayModes.NormalsName,
            ClayDisplayMode.Name,
        };

        /// <summary>True for the display modes of ImgTools' passes.</summary>
        public static bool IsPass(DisplayModeDescription mode) =>
            mode != null && System.Array.IndexOf(PassNames, mode.EnglishName) >= 0;

        /// <summary>
        /// A pass view's button: switches the viewport into the mode (straight from another pass,
        /// if one is on), or, when the mode is already on, back to the last ordinary mode (Shaded,
        /// Rendered, ...) the viewport had before any pass. Returns true when the mode is now on.
        /// </summary>
        public static bool Toggle(RhinoViewport viewport, DisplayModeDescription mode)
        {
            var current = viewport.DisplayMode;
            if (current?.Id == mode.Id)
            {
                var before = _ordinary.TryGetValue(viewport.Id, out var id) ? DisplayModeDescription.GetDisplayMode(id) : null;
                viewport.DisplayMode = before ?? DisplayModeDescription.GetDisplayMode(DisplayModeDescription.ShadedId);
                return false;
            }
            if (current != null && !IsPass(current))
                _ordinary[viewport.Id] = current.Id;
            viewport.DisplayMode = mode;
            return true;
        }
    }
}
