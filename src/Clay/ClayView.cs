using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using Rhino;
using Rhino.Commands;
using Rhino.Display;
using Rhino.DocObjects;
using Rhino.Geometry;
using Rhino.Input;
using Rhino.Input.Custom;

namespace ImgTools
{
    /// <summary>Clay view options, saved with Rhino's settings.</summary>
    internal static class ClaySettings
    {
        public static readonly string[] Textures = { "Grey", "Terracotta", "Custom" };
        public const int Grey = 0, Terracotta = 1, Custom = 2;

        static PersistentSettings S => ImgToolsPlugin.Instance?.Settings;

        /// <summary>Which matcap: grey (default), terracotta, or a custom image.</summary>
        public static int Texture
        {
            get => S?.GetInteger("Clay.Texture", Grey) ?? Grey;
            set => S?.SetInteger("Clay.Texture", value);
        }

        public static readonly string[] Qualities = { "Fast", "Matcap" };
        public const int Fast = 0, Matcap = 1;

        /// <summary>
        /// Fast (default): Rhino's own lighting on a matte clay-coloured material, drawn from
        /// cached meshes, about as fast as Shaded. Matcap: the exact matcap (and custom matcap
        /// images), re-shaded on the CPU when the camera moves: slower on very heavy scenes.
        /// One look either way; the view never switches between them by itself.
        /// </summary>
        public static int Quality
        {
            get => S?.GetInteger("Clay.Quality", Fast) ?? Fast;
            set => S?.SetInteger("Clay.Quality", value);
        }

        /// <summary>Path of a custom matcap image (a lit sphere filling the square).</summary>
        public static string CustomPath
        {
            get => S?.GetString("Clay.CustomPath", "") ?? "";
            set => S?.SetString("Clay.CustomPath", value ?? "");
        }
    }

    /// <summary>
    /// The matcap ("material capture") the Clay view shades with: an image of a lit sphere,
    /// looked up by each surface's direction relative to the camera. The grey and terracotta
    /// clays are generated here (soft key light from the upper left, dim fill, a little floor
    /// bounce, darker base and rim, a faint broad sheen); a custom image can replace them.
    /// </summary>
    internal sealed class ClayTexture
    {
        public const int Size = 512;

        // Ready-made colours, Size x Size, rows top to bottom. Creating a System.Drawing.Color per
        // vertex costs ~0.6 µs on Rhino for Mac (800 ms for 1.3 M vertices); copying one from a
        // table costs nothing, so the table is built once per texture.
        readonly Color[] _table;

        ClayTexture(byte[] rgb)
        {
            _table = new Color[Size * Size];
            for (int i = 0; i < _table.Length; i++)
                _table[i] = Color.FromArgb(255, rgb[3 * i], rgb[3 * i + 1], rgb[3 * i + 2]);
        }

        static readonly Dictionary<string, ClayTexture> Cache = new Dictionary<string, ClayTexture>();

        /// <summary>The texture for the current settings (falls back to grey if a custom image cannot be read).</summary>
        public static ClayTexture Current(out string key)
        {
            int which = ClaySettings.Texture;
            string path = ClaySettings.CustomPath;
            key = which == ClaySettings.Custom ? "custom:" + path : which.ToString();
            if (Cache.TryGetValue(key, out var cached))
                return cached;
            ClayTexture texture = null;
            if (which == ClaySettings.Custom && !string.IsNullOrEmpty(path))
                texture = Load(path);
            if (texture == null)
                texture = Generate(which == ClaySettings.Terracotta ? Color.FromArgb(196, 112, 86) : Color.FromArgb(178, 176, 172));
            Cache[key] = texture;
            return texture;
        }

        /// <summary>Colour at a camera-space normal (x right, y up): the nearest table entry.</summary>
        public Color Sample(double nx, double ny)
        {
            int x = (int)((nx * 0.5 + 0.5) * (Size - 1) + 0.5), y = (int)((0.5 - ny * 0.5) * (Size - 1) + 0.5);
            x = x < 0 ? 0 : x >= Size ? Size - 1 : x;
            y = y < 0 ? 0 : y >= Size ? Size - 1 : y;
            return _table[y * Size + x];
        }

        /// <summary>The generated clay as an image (for docs and for people who want the file).</summary>
        public static byte[] Rgb(Color baseColor, int size) => Shade(baseColor, size);

        static ClayTexture Generate(Color baseColor) => new ClayTexture(Shade(baseColor, Size));

        static byte[] Shade(Color baseColor, int size)
        {
            double Lin(int v) => Math.Pow(v / 255.0, 2.2);
            double[] b = { Lin(baseColor.R), Lin(baseColor.G), Lin(baseColor.B) };
            var key = Norm(-0.55, 0.65, 0.55);
            var fill = Norm(0.7, -0.15, 0.45);
            var half = Norm(key.X, key.Y, key.Z + 1);
            var rgb = new byte[size * size * 3];
            Parallel.For(0, size, py =>
            {
                for (int px = 0; px < size; px++)
                {
                    double ar = 0, ag = 0, ab = 0;
                    foreach (var sy in new[] { 0.25, 0.75 })
                    foreach (var sx in new[] { 0.25, 0.75 })
                    {
                        double u = (px + sx) / size * 2 - 1, v = 1 - (py + sy) / size * 2;
                        double r2 = u * u + v * v;
                        if (r2 > 1)
                        {
                            // Outside the sphere: continue the rim so edge lookups never hit black.
                            double r = Math.Sqrt(r2);
                            u = u / r * 0.999; v = v / r * 0.999; r2 = 0.998;
                        }
                        double nz = Math.Sqrt(1 - r2);
                        double keyLight = Math.Pow(Math.Max(0, (u * key.X + v * key.Y + nz * key.Z + 0.3) / 1.3), 1.8);
                        double fillLight = Math.Max(0, u * fill.X + v * fill.Y + nz * fill.Z) * 0.16;
                        double bounce = Math.Max(0, -v) * 0.10;
                        double ao = 0.62 + 0.38 * (v * 0.5 + 0.5);
                        double rim = 1 - 0.45 * Math.Pow(1 - nz, 1.6);
                        double spec = Math.Pow(Math.Max(0, u * half.X + v * half.Y + nz * half.Z), 22) * 0.08;
                        double light = (0.04 + 1.15 * keyLight + fillLight + bounce) * ao * rim;
                        ar += Math.Min(1, b[0] * light + spec);
                        ag += Math.Min(1, b[1] * light + spec);
                        ab += Math.Min(1, b[2] * light + spec);
                    }
                    int k = 3 * (py * size + px);
                    rgb[k] = (byte)Math.Round(255 * Math.Pow(ar / 4, 1 / 2.2));
                    rgb[k + 1] = (byte)Math.Round(255 * Math.Pow(ag / 4, 1 / 2.2));
                    rgb[k + 2] = (byte)Math.Round(255 * Math.Pow(ab / 4, 1 / 2.2));
                }
            });
            return rgb;
        }

        static Vector3d Norm(double x, double y, double z)
        {
            var v = new Vector3d(x, y, z);
            v.Unitize();
            return v;
        }

        /// <summary>A matcap image from a file, resampled to Size x Size; null if it cannot be read.</summary>
        static ClayTexture Load(string path)
        {
            try
            {
                if (!System.IO.File.Exists(path))
                    return null;
                using (var image = new Eto.Drawing.Bitmap(path))
                {
                    var rgb = new byte[Size * Size * 3];
                    for (int y = 0; y < Size; y++)
                    {
                        int sy = Math.Min(image.Height - 1, (int)((y + 0.5) * image.Height / Size));
                        for (int x = 0; x < Size; x++)
                        {
                            int sx = Math.Min(image.Width - 1, (int)((x + 0.5) * image.Width / Size));
                            var c = image.GetPixel(sx, sy);
                            int k = 3 * (y * Size + x);
                            rgb[k] = (byte)Math.Round(255 * c.R);
                            rgb[k + 1] = (byte)Math.Round(255 * c.G);
                            rgb[k + 2] = (byte)Math.Round(255 * c.B);
                        }
                    }
                    return new ClayTexture(rgb);
                }
            }
            catch (Exception e)
            {
                RhinoApp.WriteLine("Clay view: could not read {0}: {1}", path, e.Message);
                return null;
            }
        }
    }

    /// <summary>Creates and maintains the "Clay" display mode.</summary>
    internal static class ClayDisplayMode
    {
        public const string Name = "Clay";

        public static readonly Color Background = Color.FromArgb(232, 232, 232);

        public static DisplayModeDescription Ensure() => PassDisplayMode.Ensure(Name, Background);
    }

    /// <summary>
    /// In viewports using the Clay display mode: hides Rhino's own drawing and draws every object
    /// in the clay matcap, whatever its material — a global look that assigns nothing to the
    /// objects. Each vertex takes the matcap colour of its camera-space normal; colours are
    /// recomputed only when the camera, the texture or the object changes, on copies of the
    /// render meshes, never on the document's own.
    /// </summary>
    internal sealed class ClayConduit : DisplayConduit
    {
        readonly Guid _modeId;
        readonly List<RhinoObject> _pending = new List<RhinoObject>();
        readonly List<(Entry Entry, Transform Xform)> _items = new List<(Entry, Transform)>();
        // One mesh copy per object, and per occurrence for block parts (each placement shades differently).
        readonly Dictionary<(uint Serial, int Occurrence), Entry> _entries = new Dictionary<(uint, int), Entry>();
        readonly Dictionary<uint, int> _occurrences = new Dictionary<uint, int>();

        sealed class Entry
        {
            public Mesh Mesh;
            public Vector3f[] Normals;
            public Color[] Colors;
            public string Key;   // camera + texture the colours were made for
        }

        public ClayConduit(Guid modeId)
        {
            _modeId = modeId;
            RhinoDoc.DeleteRhinoObject += (s, e) => Forget(e.TheObject);
            RhinoDoc.ModifyObjectAttributes += (s, e) => Forget(e.RhinoObject);
            RhinoDoc.InstanceDefinitionTableEvent += (s, e) => ForgetAll();
            RhinoDoc.DocumentPropertiesChanged += (s, e) => ForgetAll();
            RhinoDoc.CloseDocument += (s, e) => ForgetAll();
        }

        bool IsActive(RhinoViewport viewport) => viewport.DisplayMode?.Id == _modeId;

        // A capture's probe (ZDepth conduit) owns the frame; draw nothing then.
        static bool Probing => ImgToolsPlugin.Instance?.DepthConduit?.Probe != null;

        protected override void PreDrawObjects(DrawEventArgs e)
        {
            if (Probing || !IsActive(e.Viewport))
                return;
            _pending.Clear();
            var b = e.Viewport.Bounds;
            e.Display.Draw2dRectangle(new Rectangle(-2, -2, b.Width + 4, b.Height + 4), ClayDisplayMode.Background, 0, ClayDisplayMode.Background);
        }

        protected override void PreDrawObject(DrawObjectEventArgs e)
        {
            if (Probing || !IsActive(e.Viewport))
                return;
            e.DrawObject = false;
            // Rhino also calls this for the parts of each block instance; the instance draws them.
            var obj = e.RhinoObject;
            if (obj != null && !obj.IsInstanceDefinitionGeometry)
                _pending.Add(obj);
        }

        protected override void PostDrawObjects(DrawEventArgs e)
        {
            if (Probing || !IsActive(e.Viewport))
                return;
            _items.Clear();
            _occurrences.Clear();
            foreach (var obj in _pending)
                Collect(obj, Transform.Identity);
            _pending.Clear();

            var texture = ClayTexture.Current(out var textureKey);
            var vp = e.Viewport;
            Vector3d right = vp.CameraX, up = vp.CameraY, toViewer = -vp.CameraDirection;
            right.Unitize(); up.Unitize(); toViewer.Unitize();
            string cameraKey = textureKey + "|" + Key(right) + Key(up);

            // Fast: Rhino's own cached shaded drawing in the clay colour, as fast as Shaded. The
            // matcap instead re-sends every vertex colour to the graphics card when the camera moves
            // (~0.2 s a frame at 2.4 M triangles). The two are never mixed: switching looks while
            // orbiting was distracting (tried and dropped, 2026-12-05).
            if (ClaySettings.Quality == ClaySettings.Fast)
            {
                var fast = FastMaterial(texture, textureKey);
                foreach (var (entry, xform) in _items)
                {
                    bool identity = xform.IsIdentity;
                    if (!identity)
                        e.Display.PushModelTransform(xform);
                    e.Display.DrawMeshShaded(entry.Mesh, fast);
                    if (!identity)
                        e.Display.PopModelTransform();
                }
                return;
            }

            foreach (var (entry, xform) in _items)
            {
                string key = cameraKey + (xform.IsIdentity ? "" : "|" + xform.GetHashCode());
                if (entry.Key != key)
                {
                    Shade(entry, xform, texture, right, up, toViewer);
                    entry.Key = key;
                }
                bool identity = xform.IsIdentity;
                if (!identity)
                    e.Display.PushModelTransform(xform);
                e.Display.DrawMeshFalseColors(entry.Mesh);
                if (!identity)
                    e.Display.PopModelTransform();
            }
        }

        static string Key(Vector3d v) => v.X.ToString("G6") + "," + v.Y.ToString("G6") + "," + v.Z.ToString("G6") + ";";

        DisplayMaterial _fast;
        string _fastKey;

        /// <summary>A matte material in the clay's colour (its lit side), for the Fast quality.</summary>
        DisplayMaterial FastMaterial(ClayTexture texture, string textureKey)
        {
            if (_fast != null && _fastKey == textureKey)
                return _fast;
            _fast?.Dispose();
            var c = texture.Sample(-0.25, 0.3);
            _fast = new DisplayMaterial(c) { Specular = Color.FromArgb(20, 20, 20), Shine = 0.05, IsTwoSided = true, BackDiffuse = c };
            _fastKey = textureKey;
            return _fast;
        }

        static void Shade(Entry entry, Transform xform, ClayTexture texture, Vector3d right, Vector3d up, Vector3d toViewer)
        {
            var normals = entry.Normals;
            var colors = entry.Colors;
            bool identity = xform.IsIdentity;
            Parallel.For(0, (normals.Length + 4095) / 4096, chunk =>
            {
                int end = Math.Min(normals.Length, (chunk + 1) * 4096);
                for (int i = chunk * 4096; i < end; i++)
                {
                    Vector3d n = normals[i];
                    if (!identity)
                    {
                        n.Transform(xform);
                        n.Unitize();
                    }
                    // Two-sided: a surface seen from behind shades like its front.
                    if (n * toViewer < 0)
                        n = -n;
                    colors[i] = texture.Sample(n * right, n * up);
                }
            });
            entry.Mesh.VertexColors.SetColors(colors);
        }

        void Collect(RhinoObject obj, Transform xform, int depth = 0)
        {
            if (obj is InstanceObject instance)
            {
                var definition = instance.InstanceDefinition;
                if (definition == null || depth > 32)
                    return;
                var t = xform * instance.InstanceXform;
                foreach (var part in definition.GetObjects())
                    Collect(part, t, depth + 1);
                return;
            }
            uint serial = obj.RuntimeSerialNumber;
            int occurrence = _occurrences.TryGetValue(serial, out var n) ? n : 0;
            _occurrences[serial] = occurrence + 1;
            if (!_entries.TryGetValue((serial, occurrence), out var entry))
            {
                var meshes = obj.GetMeshes(MeshType.Render);
                if ((meshes == null || meshes.Length == 0) && obj.Geometry is SubD subd)
                {
                    // Rhino draws SubDs from its own display mesh and often keeps no render
                    // mesh for them, so build one at the default display density.
                    var mesh = Mesh.CreateFromSubD(subd, (int)SubDDisplayParameters.Default().DisplayDensity(subd));
                    meshes = mesh != null ? new[] { mesh } : null;
                }
                if (meshes == null || meshes.Length == 0)
                    return;   // not meshed yet; Rhino builds render meshes for the mode and redraws
                var joined = new Mesh();
                joined.Append(meshes.Where(m => m != null));
                if (joined.Normals.Count != joined.Vertices.Count)
                    joined.Normals.ComputeNormals();
                entry = new Entry
                {
                    Mesh = joined,
                    Normals = joined.Normals.ToArray(),
                    Colors = new Color[joined.Vertices.Count],
                };
                _entries[(serial, occurrence)] = entry;
            }
            _items.Add((entry, xform));
        }

        void Forget(RhinoObject obj)
        {
            if (obj == null)
                return;
            foreach (var key in _entries.Keys.Where(k => k.Serial == obj.RuntimeSerialNumber).ToList())
            {
                _entries[key].Mesh.Dispose();
                _entries.Remove(key);
            }
        }

        void ForgetAll()
        {
            foreach (var entry in _entries.Values)
                entry.Mesh.Dispose();
            _entries.Clear();
        }
    }

    /// <summary>
    /// Toggles the active viewport between the Clay view (every object in a clay matcap, like a
    /// global Emap) and the mode it had before. Texture: ImgToolsOptions (right-click the button).
    /// </summary>
    public class ClayViewCommand : Command
    {
        public override string EnglishName => "ClayView";

        protected override Result RunCommand(RhinoDoc doc, RunMode mode)
        {
            var view = doc.Views.ActiveView;
            var clay = ClayDisplayMode.Ensure();
            if (view == null || clay == null)
                return Result.Failure;
            var viewport = view.ActiveViewport;
            if (PassDisplayMode.Toggle(viewport, clay))
                RhinoApp.WriteLine(string.Format("Clay on in {0} ({1}). Run ClayView again to switch back; ImgToolsOptions to change the clay.",
                    viewport.Name, ClaySettings.Textures[ClaySettings.Texture]));
            else
                RhinoApp.WriteLine("Clay off in {0}.", viewport.Name);
            view.Redraw();
            return Result.Success;
        }
    }

    /// <summary>
    /// The Clay view's options as a quick prompt (the Clay Options button): pick the clay, choose
    /// a matcap image, or save the generated clay as a PNG. Every change shows at once.
    /// </summary>
    public class ClayOptionsCommand : Command
    {
        public override string EnglishName => "ClayOptions";

        protected override Result RunCommand(RhinoDoc doc, RunMode mode)
        {
            while (true)
            {
                var go = new GetOption();
                string custom = ClaySettings.CustomPath;
                go.SetCommandPrompt("Clay: " + ClaySettings.Qualities[ClaySettings.Quality] + ", " + ClaySettings.Textures[ClaySettings.Texture]
                    + (ClaySettings.Texture == ClaySettings.Custom && custom.Length > 0 ? " (" + System.IO.Path.GetFileName(custom) + ")" : "")
                    + ". Press Enter when done");
                go.AcceptNothing(true);
                int textureIndex = go.AddOptionList("Texture", ClaySettings.Textures, ClaySettings.Texture);
                int qualityIndex = go.AddOptionList("Quality", ClaySettings.Qualities, ClaySettings.Quality);
                int chooseIndex = go.AddOption("ChooseImage");
                int saveIndex = go.AddOption("SaveTexture");
                var res = go.Get();
                if (res == GetResult.Nothing)
                    return Result.Success;
                if (res != GetResult.Option)
                    return Result.Cancel;
                int index = go.Option().Index;
                if (index == textureIndex)
                    ClaySettings.Texture = go.Option().CurrentListOptionIndex;
                else if (index == qualityIndex)
                    ClaySettings.Quality = go.Option().CurrentListOptionIndex;
                else if (index == chooseIndex)
                {
                    var path = AskPath(mode, open: true, "Choose a matcap image", custom);
                    if (!string.IsNullOrEmpty(path))
                    {
                        ClaySettings.CustomPath = path;
                        ClaySettings.Texture = ClaySettings.Custom;
                    }
                }
                else if (index == saveIndex)
                {
                    bool terracotta = ClaySettings.Texture == ClaySettings.Terracotta;
                    var path = AskPath(mode, open: false, "Save clay texture", terracotta ? "clay_terracotta.png" : "clay_grey.png");
                    if (!string.IsNullOrEmpty(path))
                    {
                        if (!path.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                            path += ".png";
                        var color = terracotta ? Color.FromArgb(196, 112, 86) : Color.FromArgb(178, 176, 172);
                        ImageWriters.WritePngRgb8(path, 512, 512, ClayTexture.Rgb(color, 512));
                        RhinoApp.WriteLine("Saved {0}", path);
                    }
                }
                doc.Views.Redraw();   // the Clay view follows at once
            }
        }

        /// <summary>A file dialog when interactive, the command line when scripted.</summary>
        static string AskPath(RunMode mode, bool open, string title, string suggestion)
        {
            if (mode == RunMode.Interactive)
            {
                if (open)
                {
                    var dialog = new Rhino.UI.OpenFileDialog { Title = title, Filter = "Images (*.png;*.jpg;*.jpeg;*.bmp;*.tif;*.tiff)|*.png;*.jpg;*.jpeg;*.bmp;*.tif;*.tiff" };
                    return dialog.ShowOpenDialog() ? dialog.FileName : null;
                }
                var save = new Rhino.UI.SaveFileDialog { Title = title, Filter = "PNG image (*.png)|*.png", DefaultExt = "png", FileName = suggestion };
                return save.ShowSaveDialog() ? save.FileName : null;
            }
            var gs = new GetString();
            gs.SetCommandPrompt(open ? "Image file" : "File name");
            if (!string.IsNullOrEmpty(suggestion))
                gs.SetDefaultString(suggestion);
            return gs.Get() == GetResult.String ? gs.StringResult().Trim().Trim('"') : null;
        }
    }
}
