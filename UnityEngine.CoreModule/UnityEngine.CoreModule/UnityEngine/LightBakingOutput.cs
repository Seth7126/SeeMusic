using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000365 RID: 869
	[StructLayout(2)]
	public struct LightBakingOutput
	{
		// Token: 0x0600111C RID: 4380 RVA: 0x0002F9CC File Offset: 0x0002DBCC
		// Note: this type is marked as 'beforefieldinit'.
		static LightBakingOutput()
		{
			Il2CppClassPointerStore<LightBakingOutput>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "LightBakingOutput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightBakingOutput>.NativeClassPtr);
			LightBakingOutput.NativeFieldInfoPtr_probeOcclusionLightIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightBakingOutput>.NativeClassPtr, "probeOcclusionLightIndex");
			LightBakingOutput.NativeFieldInfoPtr_occlusionMaskChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightBakingOutput>.NativeClassPtr, "occlusionMaskChannel");
			LightBakingOutput.NativeFieldInfoPtr_lightmapBakeType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightBakingOutput>.NativeClassPtr, "lightmapBakeType");
			LightBakingOutput.NativeFieldInfoPtr_mixedLightingMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightBakingOutput>.NativeClassPtr, "mixedLightingMode");
			LightBakingOutput.NativeFieldInfoPtr_isBaked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightBakingOutput>.NativeClassPtr, "isBaked");
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x0002FA60 File Offset: 0x0002DC60
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LightBakingOutput>.NativeClassPtr, ref this));
		}

		// Token: 0x040008D3 RID: 2259
		private static readonly IntPtr NativeFieldInfoPtr_probeOcclusionLightIndex;

		// Token: 0x040008D4 RID: 2260
		private static readonly IntPtr NativeFieldInfoPtr_occlusionMaskChannel;

		// Token: 0x040008D5 RID: 2261
		private static readonly IntPtr NativeFieldInfoPtr_lightmapBakeType;

		// Token: 0x040008D6 RID: 2262
		private static readonly IntPtr NativeFieldInfoPtr_mixedLightingMode;

		// Token: 0x040008D7 RID: 2263
		private static readonly IntPtr NativeFieldInfoPtr_isBaked;

		// Token: 0x040008D8 RID: 2264
		[FieldOffset(0)]
		public int probeOcclusionLightIndex;

		// Token: 0x040008D9 RID: 2265
		[FieldOffset(4)]
		public int occlusionMaskChannel;

		// Token: 0x040008DA RID: 2266
		[FieldOffset(8)]
		public LightmapBakeType lightmapBakeType;

		// Token: 0x040008DB RID: 2267
		[FieldOffset(12)]
		public MixedLightingMode mixedLightingMode;

		// Token: 0x040008DC RID: 2268
		[FieldOffset(16)]
		[MarshalAs(4)]
		public bool isBaked;
	}
}
