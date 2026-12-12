// #DivaDevs (ﾉ>ω<)ﾉ*✲ﾟ*｡✲ﾟ
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdminToys;
using FastResources;

#if EXILED
using Exiled.API.Enums;
#endif
using LabApi.Features;
using MEROptimizer.Application;
using UnityEngine;

namespace MEROptimizer
{
#if EXILED
    public class Plugin : Exiled.API.Features.Plugin<Config>
    {
        public override string Name => "MEROptimizer";
        public override string Author => "Math";
        public override string Prefix => "mero";
        public override PluginPriority Priority { get; } = PluginPriority.Low;

        public static Application.MEROptimizer merOptimizer;

        public override void OnEnabled()
        {
            merOptimizer = new Application.MEROptimizer();
            merOptimizer.Load(Config);

            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            merOptimizer?.Unload();
            merOptimizer = null;

            base.OnDisabled();
        }
    }

#else
    public class Plugin : LabApi.Loader.Features.Plugins.Plugin<Config>
    {
        public override string Name => "MEROptimizer";
        public override string Author { get; } = "Math";

        public override string Description { get; } = "Meant to optimize MapEditorReborn primitives by making them client sided + Providing an API to spawn & handle client side primitives.";
        public override Version Version { get; } = new Version(2, 0, 8, 0);

        public override Version RequiredApiVersion { get; } = ParseApiVersion(LabApiProperties.CompiledVersion);

        public static Application.MEROptimizer merOptimizer;
        private static Dictionary<PrimitiveToyType, Mesh> PrimitiveToyToMesh;

        private static Version ParseApiVersion(string version)
        {
            string numeric = version.TrimStart('v', 'V');
            int suffixStart = numeric.IndexOfAny(new[] { '-', '+' });
            if (suffixStart >= 0)
            {
                numeric = numeric.Substring(0, suffixStart);
            }

            return Version.Parse(numeric);
        }

        public override void Enable()
        {
            merOptimizer = new Application.MEROptimizer();
            merOptimizer.Load(Config);
        }
        internal static Mesh GetPrimitiveTypeToMesh(PrimitiveToyType primtoytype)
        {
            if (PrimitiveToyToMesh == null)
            {
                PrimitiveToyToMesh = new Dictionary<PrimitiveToyType, Mesh>();
                foreach (PrimitiveToyMeshPair pair in FastResourcesDatabase.GetAll<PrimitiveToyMeshPair>())
                    PrimitiveToyToMesh[pair.Type] = pair.Mesh;
            }

            return PrimitiveToyToMesh[primtoytype];
        }

        public override void Disable()
        {
            merOptimizer?.Unload();
            merOptimizer = null;
        }
    }

#endif
}
