using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Rhino;
using Rhino.DocObjects;

namespace ImgTools
{
    /// <summary>A material as the Material ID pass sees it: a stable key and a name.</summary>
    internal readonly struct MaterialRef
    {
        public readonly Guid Key;
        public readonly string Name;

        public MaterialRef(Guid key, string name)
        {
            Key = key;
            Name = name;
        }
    }

    /// <summary>
    /// The material an object shows, resolved as Rhino resolves it (from the layer, the object
    /// itself, or, for block parts set to "by parent", the block instance that places it) and
    /// keyed the way you see it in the Materials panel: by render material, so every object
    /// using one material gets one colour.
    /// </summary>
    /// <remarks>
    /// Objects given a plain (legacy) material by index each get their own copy in Rhino's
    /// material table. Such copies are grouped by their render material when they are linked to
    /// one, else by name, so fifty objects with "Wood" are one material, not fifty.
    /// </remarks>
    internal static class MaterialKeys
    {
        /// <summary>Key of objects with no material assigned (Rhino's default material).</summary>
        public static readonly Guid Default = Guid.Empty;

        public static readonly MaterialRef DefaultMaterial = new MaterialRef(Default, "Default material");

        public static MaterialRef Resolve(RhinoObject obj, MaterialRef? parent = null)
        {
            if (obj == null)
                return DefaultMaterial;
            var attributes = obj.Attributes;
            if (parent.HasValue && attributes.MaterialSource == ObjectMaterialSource.MaterialFromParent)
                return parent.Value;
            try
            {
                var doc = obj.Document;
                Rhino.Render.RenderMaterial render = null;
                if (attributes.MaterialSource == ObjectMaterialSource.MaterialFromObject)
                    render = obj.RenderMaterial;
                else if (doc != null && attributes.LayerIndex >= 0 && attributes.LayerIndex < doc.Layers.Count)
                    render = doc.Layers[attributes.LayerIndex].RenderMaterial;
                // Only a render material that lives in the document has a stable id: for a plain
                // material Rhino hands out a temporary wrapper with a new id on every call.
                if (render != null && InDocument(doc, render.Id))
                    return new MaterialRef(render.Id, Named(render.Name));
                return Legacy(obj.GetMaterial(true));
            }
            catch (Exception)
            {
                return DefaultMaterial;
            }
        }

        static bool InDocument(RhinoDoc doc, Guid id)
        {
            if (doc == null || id == Guid.Empty)
                return false;
            foreach (var m in doc.RenderMaterials)
                if (m.Id == id)
                    return true;
            return false;
        }

        static MaterialRef Legacy(Material material)
        {
            if (material == null || material.Index < 0 || material.IsDeleted)
                return DefaultMaterial;
            if (material.RenderMaterialInstanceId != Guid.Empty)
                return new MaterialRef(material.RenderMaterialInstanceId, Named(material.Name));
            if (!string.IsNullOrEmpty(material.Name))
                return new MaterialRef(NameKey(material.Name), material.Name);
            return new MaterialRef(material.Id, Named(material.Name));
        }

        static string Named(string name) => string.IsNullOrEmpty(name) ? "(unnamed material)" : name;

        /// <summary>A stable key from a material's name (the same name gives the same colour in every file).</summary>
        static Guid NameKey(string name)
        {
            using (var md5 = MD5.Create())
                return new Guid(md5.ComputeHash(Encoding.UTF8.GetBytes("ImgTools material:" + name)));
        }

        /// <summary>Every leaf object the view would draw for obj (block instances opened up), with the material each shows.</summary>
        public static void Leaves(RhinoObject obj, MaterialRef? parent, List<(RhinoObject Leaf, MaterialRef Material)> into, int depth = 0)
        {
            if (obj is InstanceObject instance && depth < 32)
            {
                var definition = instance.InstanceDefinition;
                if (definition == null)
                    return;
                var own = Resolve(instance, parent);
                foreach (var part in definition.GetObjects())
                    Leaves(part, own, into, depth + 1);
                return;
            }
            into.Add((obj, Resolve(obj, parent)));
        }
    }
}
