using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000179 RID: 377
	[StructLayout(2)]
	public struct PunctualLightData
	{
		// Token: 0x060015ED RID: 5613 RVA: 0x000613C8 File Offset: 0x0005F5C8
		// Note: this type is marked as 'beforefieldinit'.
		static PunctualLightData()
		{
			Il2CppClassPointerStore<PunctualLightData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "PunctualLightData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PunctualLightData>.NativeClassPtr);
			PunctualLightData.NativeFieldInfoPtr_wsPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PunctualLightData>.NativeClassPtr, "wsPos");
			PunctualLightData.NativeFieldInfoPtr_radius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PunctualLightData>.NativeClassPtr, "radius");
			PunctualLightData.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PunctualLightData>.NativeClassPtr, "color");
			PunctualLightData.NativeFieldInfoPtr_attenuation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PunctualLightData>.NativeClassPtr, "attenuation");
			PunctualLightData.NativeFieldInfoPtr_spotDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PunctualLightData>.NativeClassPtr, "spotDirection");
			PunctualLightData.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PunctualLightData>.NativeClassPtr, "flags");
			PunctualLightData.NativeFieldInfoPtr_occlusionProbeInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PunctualLightData>.NativeClassPtr, "occlusionProbeInfo");
			PunctualLightData.NativeFieldInfoPtr_layerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PunctualLightData>.NativeClassPtr, "layerMask");
		}

		// Token: 0x060015EE RID: 5614 RVA: 0x00061498 File Offset: 0x0005F698
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PunctualLightData>.NativeClassPtr, ref this));
		}

		// Token: 0x04000FB6 RID: 4022
		private static readonly IntPtr NativeFieldInfoPtr_wsPos;

		// Token: 0x04000FB7 RID: 4023
		private static readonly IntPtr NativeFieldInfoPtr_radius;

		// Token: 0x04000FB8 RID: 4024
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x04000FB9 RID: 4025
		private static readonly IntPtr NativeFieldInfoPtr_attenuation;

		// Token: 0x04000FBA RID: 4026
		private static readonly IntPtr NativeFieldInfoPtr_spotDirection;

		// Token: 0x04000FBB RID: 4027
		private static readonly IntPtr NativeFieldInfoPtr_flags;

		// Token: 0x04000FBC RID: 4028
		private static readonly IntPtr NativeFieldInfoPtr_occlusionProbeInfo;

		// Token: 0x04000FBD RID: 4029
		private static readonly IntPtr NativeFieldInfoPtr_layerMask;

		// Token: 0x04000FBE RID: 4030
		[FieldOffset(0)]
		public Vector3 wsPos;

		// Token: 0x04000FBF RID: 4031
		[FieldOffset(12)]
		public float radius;

		// Token: 0x04000FC0 RID: 4032
		[FieldOffset(16)]
		public Vector4 color;

		// Token: 0x04000FC1 RID: 4033
		[FieldOffset(32)]
		public Vector4 attenuation;

		// Token: 0x04000FC2 RID: 4034
		[FieldOffset(48)]
		public Vector3 spotDirection;

		// Token: 0x04000FC3 RID: 4035
		[FieldOffset(60)]
		public int flags;

		// Token: 0x04000FC4 RID: 4036
		[FieldOffset(64)]
		public Vector4 occlusionProbeInfo;

		// Token: 0x04000FC5 RID: 4037
		[FieldOffset(80)]
		public uint layerMask;
	}
}
