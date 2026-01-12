using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000016 RID: 22
	[StructLayout(2)]
	public struct ProbeVolumeShadingParameters
	{
		// Token: 0x06000105 RID: 261 RVA: 0x000066C4 File Offset: 0x000048C4
		// Note: this type is marked as 'beforefieldinit'.
		static ProbeVolumeShadingParameters()
		{
			Il2CppClassPointerStore<ProbeVolumeShadingParameters>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering", "ProbeVolumeShadingParameters");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeVolumeShadingParameters>.NativeClassPtr);
			ProbeVolumeShadingParameters.NativeFieldInfoPtr_normalBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeShadingParameters>.NativeClassPtr, "normalBias");
			ProbeVolumeShadingParameters.NativeFieldInfoPtr_viewBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeShadingParameters>.NativeClassPtr, "viewBias");
			ProbeVolumeShadingParameters.NativeFieldInfoPtr_scaleBiasByMinDistanceBetweenProbes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeShadingParameters>.NativeClassPtr, "scaleBiasByMinDistanceBetweenProbes");
			ProbeVolumeShadingParameters.NativeFieldInfoPtr_samplingNoise = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeShadingParameters>.NativeClassPtr, "samplingNoise");
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00006744 File Offset: 0x00004944
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ProbeVolumeShadingParameters>.NativeClassPtr, ref this));
		}

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeFieldInfoPtr_normalBias;

		// Token: 0x040000C6 RID: 198
		private static readonly IntPtr NativeFieldInfoPtr_viewBias;

		// Token: 0x040000C7 RID: 199
		private static readonly IntPtr NativeFieldInfoPtr_scaleBiasByMinDistanceBetweenProbes;

		// Token: 0x040000C8 RID: 200
		private static readonly IntPtr NativeFieldInfoPtr_samplingNoise;

		// Token: 0x040000C9 RID: 201
		[FieldOffset(0)]
		public float normalBias;

		// Token: 0x040000CA RID: 202
		[FieldOffset(4)]
		public float viewBias;

		// Token: 0x040000CB RID: 203
		[FieldOffset(8)]
		[MarshalAs(4)]
		public bool scaleBiasByMinDistanceBetweenProbes;

		// Token: 0x040000CC RID: 204
		[FieldOffset(12)]
		public float samplingNoise;
	}
}
