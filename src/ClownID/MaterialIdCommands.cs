using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Rhino;
using Rhino.Commands;
using Rhino.Display;
using Rhino.DocObjects;
using Rhino.Input;
using Rhino.Input.Custom;

namespace ImgTools
{
    /// <summary>Creates and maintains the "Material ID" display mode.</summary>
    internal static class MaterialIdDisplayMode
    {
        public const string Name = "Material ID";

        public static DisplayModeDescription Ensure() => PassDisplayMode.Ensure(Name, ClownColors.Background);
    }

    /// <summary>
    /// Toggles the active viewport between Material ID (every object in the flat colour of the
    /// Rhino material it shows) and the mode it had before.
    /// </summary>
    public class MaterialIdCommand : Command
    {
        readonly Dictionary<Guid, Guid> _previousModes = new Dictionary<Guid, Guid>();

        public override string EnglishName => "MaterialID";

        protected override Result RunCommand(RhinoDoc doc, RunMode mode)
        {
            var view = doc.Views.ActiveView;
            var materialId = MaterialIdDisplayMode.Ensure();
            if (view == null || materialId == null)
                return Result.Failure;
            var viewport = view.ActiveViewport;
            if (PassDisplayMode.Toggle(viewport, materialId, _previousModes))
                RhinoApp.WriteLine("Material ID on in {0}. Run MaterialID again to switch back.", viewport.Name);
            else
                RhinoApp.WriteLine("Material ID off in {0}.", viewport.Name);
            view.Redraw();
            return Result.Success;
        }
    }

    /// <summary>
    /// Captures the active view as a clean material ID pass: a PNG with one exact colour per
    /// Rhino material (black background; objects without a material mid grey), plus a JSON file
    /// mapping each colour to its material. Like ClownIDCapture, but by material.
    /// </summary>
    public class MaterialIdCaptureCommand : Command
    {
        public override string EnglishName => "MaterialIDCapture";

        protected override Result RunCommand(RhinoDoc doc, RunMode mode)
        {
            var view = doc.Views.ActiveView;
            if (view == null)
                return Result.Failure;

            var size = view.ActiveViewport.Size;
            var width = new OptionInteger(size.Width, 16, 16384);
            var height = new OptionInteger(size.Height, 16, 16384);
            var go = new GetOption();
            go.SetCommandPrompt("Material ID capture size. Press Enter to continue");
            go.AcceptNothing(true);
            go.AddOptionInteger("Width", ref width);
            go.AddOptionInteger("Height", ref height);
            while (true)
            {
                var res = go.Get();
                if (res == GetResult.Option)
                    continue;
                if (res == GetResult.Nothing)
                    break;
                return Result.Cancel;
            }

            var path = CaptureIO.GetOutputPath(doc, view, mode, "materialid", ".png", "Save Material ID pass");
            if (path == null)
                return Result.Cancel;
            return Capture(doc, view, width.CurrentValue, height.CurrentValue, path) ? Result.Success : Result.Failure;
        }

        sealed class Entry
        {
            public Guid Id;
            public string Name;
            public int Objects;
        }

        /// <summary>Captures the view at the size as a material ID pass to path (PNG) plus its JSON.</summary>
        internal static bool Capture(RhinoDoc doc, RhinoView view, int width, int height, string path)
        {
            var displayMode = MaterialIdDisplayMode.Ensure();
            if (displayMode == null)
                return false;

            // Colour → materials (with how many shown objects use each), for snapping and the JSON.
            var materials = new Dictionary<Guid, Entry>();
            var leaves = new List<(RhinoObject Leaf, MaterialRef Material)>();
            var settings = new ObjectEnumeratorSettings { HiddenObjects = false, LockedObjects = true, IncludeLights = false, IncludeGrips = false };
            foreach (var obj in doc.Objects.GetObjectList(settings))
            {
                if (obj.IsInstanceDefinitionGeometry)
                    continue;
                leaves.Clear();
                MaterialKeys.Leaves(obj, null, leaves);
                foreach (var (_, material) in leaves)
                {
                    var id = material.Key;
                    if (!materials.TryGetValue(id, out var entry))
                        materials[id] = entry = new Entry { Id = id, Name = material.Name };
                    entry.Objects++;
                }
            }
            var owners = new Dictionary<int, List<Entry>>();
            foreach (var entry in materials.Values)
            {
                int argb = ClownColors.Argb(ClownColors.ForMaterial(entry.Id));
                if (!owners.TryGetValue(argb, out var list))
                    owners[argb] = list = new List<Entry>();
                list.Add(entry);
            }
            int background = ClownColors.Argb(ClownColors.Background);
            var palette = new HashSet<int>(owners.Keys) { background };

            if (!ClownIdCaptureCommand.CaptureFlat(view, displayMode, width, height, path, palette, "Material ID",
                    out int imageWidth, out int imageHeight, out int snapped, out var counts))
                return false;

            CaptureIO.SaveJson(path, BuildJson(doc, view, path, imageWidth, imageHeight, snapped, background, owners, counts));

            int visible = owners.Where(kv => counts.ContainsKey(kv.Key)).Sum(kv => kv.Value.Count);
            int collisions = owners.Values.Count(l => l.Count > 1);
            RhinoApp.WriteLine(string.Format("Material ID: {0}x{1}, {2} materials visible, {3} edge pixels snapped.", imageWidth, imageHeight, visible, snapped));
            if (collisions > 0)
                RhinoApp.WriteLine("Material ID: {0} colour(s) shared by more than one material; see \"collisions\" in the JSON.", collisions);
            RhinoApp.WriteLine("Saved {0}", path);
            return true;
        }

        static string BuildJson(RhinoDoc doc, RhinoView view, string imagePath, int width, int height, int snapped,
            int background, Dictionary<int, List<Entry>> owners, Dictionary<int, int> counts)
        {
            var sb = new StringBuilder();
            sb.Append("{\n");
            sb.Append("  \"image\": ").Append(CaptureIO.Str(System.IO.Path.GetFileName(imagePath))).Append(",\n");
            sb.Append("  \"document\": ").Append(CaptureIO.Str(doc.Path ?? "")).Append(",\n");
            sb.Append("  \"view\": ").Append(CaptureIO.Str(view.ActiveViewport.Name)).Append(",\n");
            sb.Append("  \"width\": ").Append(width).Append(",\n");
            sb.Append("  \"height\": ").Append(height).Append(",\n");
            sb.Append("  \"background\": ").Append(CaptureIO.Str(ClownColors.Hex(background))).Append(",\n");
            sb.Append("  \"backgroundPixels\": ").Append(counts.TryGetValue(background, out var bg) ? bg : 0).Append(",\n");
            sb.Append("  \"snappedEdgePixels\": ").Append(snapped).Append(",\n");
            sb.Append("  \"noMaterial\": \"objects without a material show the default material, mid grey #808080\",\n");

            var visible = owners
                .Where(kv => counts.ContainsKey(kv.Key))
                .SelectMany(kv => kv.Value.Select(entry => (color: kv.Key, entry, pixels: counts[kv.Key])))
                .OrderByDescending(t => t.pixels)
                .ToList();
            sb.Append("  \"materials\": [");
            for (int i = 0; i < visible.Count; i++)
            {
                var (color, entry, pixels) = visible[i];
                sb.Append(i == 0 ? "\n" : ",\n");
                sb.Append("    {\"color\": ").Append(CaptureIO.Str(ClownColors.Hex(color)))
                  .Append(", \"material\": ").Append(CaptureIO.Str(entry.Name))
                  .Append(", \"id\": ").Append(CaptureIO.Str(entry.Id == MaterialKeys.Default ? "" : entry.Id.ToString()))
                  .Append(", \"objects\": ").Append(entry.Objects.ToString(CultureInfo.InvariantCulture))
                  .Append(", \"pixels\": ").Append(pixels.ToString(CultureInfo.InvariantCulture))
                  .Append('}');
            }
            sb.Append(visible.Count > 0 ? "\n  ],\n" : "],\n");

            var shared = owners.Where(kv => kv.Value.Count > 1).ToList();
            sb.Append("  \"collisions\": [");
            for (int i = 0; i < shared.Count; i++)
            {
                sb.Append(i == 0 ? "\n" : ",\n");
                sb.Append("    {\"color\": ").Append(CaptureIO.Str(ClownColors.Hex(shared[i].Key))).Append(", \"materials\": [")
                  .Append(string.Join(", ", shared[i].Value.Select(e => CaptureIO.Str(e.Name)))).Append("]}");
            }
            sb.Append(shared.Count > 0 ? "\n  ]\n" : "]\n");
            sb.Append("}\n");
            return sb.ToString();
        }
    }
}
