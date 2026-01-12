using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000034 RID: 52
	[StructLayout(2)]
	public struct LightStats
	{
		// Token: 0x06000321 RID: 801 RVA: 0x000114E8 File Offset: 0x0000F6E8
		// Note: this type is marked as 'beforefieldinit'.
		static LightStats()
		{
			Il2CppClassPointerStore<LightStats>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "LightStats");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightStats>.NativeClassPtr);
			LightStats.NativeFieldInfoPtr_totalLights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightStats>.NativeClassPtr, "totalLights");
			LightStats.NativeFieldInfoPtr_totalNormalMapUsage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightStats>.NativeClassPtr, "totalNormalMapUsage");
			LightStats.NativeFieldInfoPtr_totalVolumetricUsage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightStats>.NativeClassPtr, "totalVolumetricUsage");
			LightStats.NativeFieldInfoPtr_blendStylesUsed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightStats>.NativeClassPtr, "blendStylesUsed");
			LightStats.NativeFieldInfoPtr_blendStylesWithLights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightStats>.NativeClassPtr, "blendStylesWithLights");
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0001157C File Offset: 0x0000F77C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LightStats>.NativeClassPtr, ref this));
		}

		// Token: 0x04000296 RID: 662
		private static readonly IntPtr NativeFieldInfoPtr_totalLights;

		// Token: 0x04000297 RID: 663
		private static readonly IntPtr NativeFieldInfoPtr_totalNormalMapUsage;

		// Token: 0x04000298 RID: 664
		private static readonly IntPtr NativeFieldInfoPtr_totalVolumetricUsage;

		// Token: 0x04000299 RID: 665
		private static readonly IntPtr NativeFieldInfoPtr_blendStylesUsed;

		// Token: 0x0400029A RID: 666
		private static readonly IntPtr NativeFieldInfoPtr_blendStylesWithLights;

		// Token: 0x0400029B RID: 667
		[FieldOffset(0)]
		public int totalLights;

		// Token: 0x0400029C RID: 668
		[FieldOffset(4)]
		public int totalNormalMapUsage;

		// Token: 0x0400029D RID: 669
		[FieldOffset(8)]
		public int totalVolumetricUsage;

		// Token: 0x0400029E RID: 670
		[FieldOffset(12)]
		public uint blendStylesUsed;

		// Token: 0x0400029F RID: 671
		[FieldOffset(16)]
		public uint blendStylesWithLights;
	}
}
