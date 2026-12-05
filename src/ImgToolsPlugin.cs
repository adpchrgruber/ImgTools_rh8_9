using Rhino;
using Rhino.PlugIns;

namespace ImgTools
{
    ///<summary>
    /// ImgTools: image passes for compositing renders made in Rhino 8.
    ///   Clown ID   – every object in its own flat ID colour (ClownID, ClownIDCapture)
    ///   Material ID – every Rhino material in its own flat ID colour (MaterialID, MaterialIDCapture)
    ///   Clay       – every object in a clay matcap, a global look like Emap (ClayView)
    ///   Z Depth    – the depth pass, live and as exact maps (ZDepth, ZDepthCapture, ZDepthRange)
    ///   Shadows    – the raw cast shadows of the sun or lights, hard or soft, live and as a mask (ShadowView, ShadowCapture)
    ///   AO         – ambient occlusion, live and as a pass (AOView, AOCapture)
    ///   Normals    – surface normals in camera or world space, live and as a pass (NormalView, NormalCapture)
    ///   Appearance of the live views and captures: ImgToolsOptions
    ///</summary>
    public class ImgToolsPlugin : PlugIn
    {
        public ImgToolsPlugin()
        {
            Instance = this;
        }

        ///<summary>Gets the only instance of the ImgTools plug-in.</summary>
        public static ImgToolsPlugin Instance { get; private set; }

        internal ClownIdConduit ClownConduit { get; private set; }

        internal ClownIdConduit MaterialConduit { get; private set; }

        internal ClayConduit ClayConduit { get; private set; }

        internal ZDepthConduit DepthConduit { get; private set; }

        internal TracePreviewConduit ShadowConduit { get; private set; }

        internal TracePreviewConduit AoConduit { get; private set; }

        internal TracePreviewConduit NormalConduit { get; private set; }

        // Load with Rhino so the display modes are never selected without their conduits behind them.
        public override PlugInLoadTime LoadTime => PlugInLoadTime.AtStartup;

        protected override LoadReturnCode OnLoad(ref string errorMessage)
        {
            var clown = ClownDisplayMode.Ensure();
            if (clown == null)
            {
                errorMessage = "Could not create the \"" + ClownDisplayMode.Name + "\" display mode.";
                return LoadReturnCode.ErrorShowDialog;
            }
            var depth = ZDepthDisplayMode.Ensure();
            if (depth == null)
            {
                errorMessage = "Could not create the \"" + ZDepthDisplayMode.Name + "\" display mode.";
                return LoadReturnCode.ErrorShowDialog;
            }

            var shadows = TraceDisplayModes.Shadows();
            var ao = TraceDisplayModes.Ao();
            var normals = TraceDisplayModes.Normals();
            if (shadows == null || ao == null || normals == null)
            {
                errorMessage = "Could not create the \"" + TraceDisplayModes.ShadowsName + "\", \"" + TraceDisplayModes.AoName + "\" and \"" + TraceDisplayModes.NormalsName + "\" display modes.";
                return LoadReturnCode.ErrorShowDialog;
            }

            ClownConduit = new ClownIdConduit(clown.Id) { Enabled = true };
            var materialId = MaterialIdDisplayMode.Ensure();
            if (materialId != null)
                MaterialConduit = new ClownIdConduit(materialId.Id, byMaterial: true) { Enabled = true };
            var clay = ClayDisplayMode.Ensure();
            if (clay != null)
                ClayConduit = new ClayConduit(clay.Id) { Enabled = true };
            ShadowConduit = new TracePreviewConduit(shadows.Id, TracePass.Shadows) { Enabled = true };
            AoConduit = new TracePreviewConduit(ao.Id, TracePass.AmbientOcclusion) { Enabled = true };
            NormalConduit = new TracePreviewConduit(normals.Id, TracePass.Normals) { Enabled = true };

            DepthConduit = new ZDepthConduit(depth.Id) { Enabled = true };
            RhinoDoc.DeleteRhinoObject += (s, e) => DepthConduit.Forget(e.TheObject.RuntimeSerialNumber);
            RhinoDoc.CloseDocument += (s, e) => DepthConduit.ForgetAll();
            RhinoDoc.ModifyObjectAttributes += (s, e) => DepthConduit.Forget(e.RhinoObject.RuntimeSerialNumber); // per-object mesh settings
            RhinoDoc.InstanceDefinitionTableEvent += (s, e) => DepthConduit.ForgetAll();     // block edits change instances
            RhinoDoc.DocumentPropertiesChanged += (s, e) => DepthConduit.ForgetAll();        // render mesh quality
            return LoadReturnCode.Success;
        }

        protected override void OnShutdown()
        {
            if (ClownConduit != null)
                ClownConduit.Enabled = false;
            if (MaterialConduit != null)
                MaterialConduit.Enabled = false;
            if (ClayConduit != null)
                ClayConduit.Enabled = false;
            if (DepthConduit != null)
                DepthConduit.Enabled = false;
            if (ShadowConduit != null)
                ShadowConduit.Enabled = false;
            if (AoConduit != null)
                AoConduit.Enabled = false;
            if (NormalConduit != null)
                NormalConduit.Enabled = false;
        }
    }
}
