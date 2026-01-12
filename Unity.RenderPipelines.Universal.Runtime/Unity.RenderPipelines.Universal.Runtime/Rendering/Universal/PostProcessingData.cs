using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200017B RID: 379
	[StructLayout(2)]
	public struct PostProcessingData
	{
		// Token: 0x0600163D RID: 5693 RVA: 0x00061EF4 File Offset: 0x000600F4
		// Note: this type is marked as 'beforefieldinit'.
		static PostProcessingData()
		{
			Il2CppClassPointerStore<PostProcessingData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "PostProcessingData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PostProcessingData>.NativeClassPtr);
			PostProcessingData.NativeFieldInfoPtr_gradingMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessingData>.NativeClassPtr, "gradingMode");
			PostProcessingData.NativeFieldInfoPtr_lutSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessingData>.NativeClassPtr, "lutSize");
			PostProcessingData.NativeFieldInfoPtr_useFastSRGBLinearConversion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessingData>.NativeClassPtr, "useFastSRGBLinearConversion");
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x00061F60 File Offset: 0x00060160
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PostProcessingData>.NativeClassPtr, ref this));
		}

		// Token: 0x04000FEC RID: 4076
		private static readonly IntPtr NativeFieldInfoPtr_gradingMode;

		// Token: 0x04000FED RID: 4077
		private static readonly IntPtr NativeFieldInfoPtr_lutSize;

		// Token: 0x04000FEE RID: 4078
		private static readonly IntPtr NativeFieldInfoPtr_useFastSRGBLinearConversion;

		// Token: 0x04000FEF RID: 4079
		[FieldOffset(0)]
		public ColorGradingMode gradingMode;

		// Token: 0x04000FF0 RID: 4080
		[FieldOffset(4)]
		public int lutSize;

		// Token: 0x04000FF1 RID: 4081
		[FieldOffset(8)]
		[MarshalAs(4)]
		public bool useFastSRGBLinearConversion;
	}
}
