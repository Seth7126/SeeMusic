using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200000D RID: 13
	public static class ShaderInput : Object
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		static ShaderInput()
		{
			Il2CppClassPointerStore<ShaderInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipeline.Universal.ShaderLibrary.dll", "UnityEngine.Rendering.Universal", "ShaderInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShaderInput>.NativeClassPtr);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002075 File Offset: 0x00000275
		public ShaderInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0200000E RID: 14
		[StructLayout(2)]
		public struct LightData
		{
			// Token: 0x06000003 RID: 3 RVA: 0x00002080 File Offset: 0x00000280
			// Note: this type is marked as 'beforefieldinit'.
			static LightData()
			{
				Il2CppClassPointerStore<ShaderInput.LightData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ShaderInput>.NativeClassPtr, "LightData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShaderInput.LightData>.NativeClassPtr);
				ShaderInput.LightData.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderInput.LightData>.NativeClassPtr, "position");
				ShaderInput.LightData.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderInput.LightData>.NativeClassPtr, "color");
				ShaderInput.LightData.NativeFieldInfoPtr_attenuation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderInput.LightData>.NativeClassPtr, "attenuation");
				ShaderInput.LightData.NativeFieldInfoPtr_spotDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderInput.LightData>.NativeClassPtr, "spotDirection");
				ShaderInput.LightData.NativeFieldInfoPtr_occlusionProbeChannels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderInput.LightData>.NativeClassPtr, "occlusionProbeChannels");
				ShaderInput.LightData.NativeFieldInfoPtr_layerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderInput.LightData>.NativeClassPtr, "layerMask");
			}

			// Token: 0x06000004 RID: 4 RVA: 0x00002123 File Offset: 0x00000323
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ShaderInput.LightData>.NativeClassPtr, ref this));
			}

			// Token: 0x04000048 RID: 72
			private static readonly IntPtr NativeFieldInfoPtr_position;

			// Token: 0x04000049 RID: 73
			private static readonly IntPtr NativeFieldInfoPtr_color;

			// Token: 0x0400004A RID: 74
			private static readonly IntPtr NativeFieldInfoPtr_attenuation;

			// Token: 0x0400004B RID: 75
			private static readonly IntPtr NativeFieldInfoPtr_spotDirection;

			// Token: 0x0400004C RID: 76
			private static readonly IntPtr NativeFieldInfoPtr_occlusionProbeChannels;

			// Token: 0x0400004D RID: 77
			private static readonly IntPtr NativeFieldInfoPtr_layerMask;

			// Token: 0x0400004E RID: 78
			[FieldOffset(0)]
			public Vector4 position;

			// Token: 0x0400004F RID: 79
			[FieldOffset(16)]
			public Vector4 color;

			// Token: 0x04000050 RID: 80
			[FieldOffset(32)]
			public Vector4 attenuation;

			// Token: 0x04000051 RID: 81
			[FieldOffset(48)]
			public Vector4 spotDirection;

			// Token: 0x04000052 RID: 82
			[FieldOffset(64)]
			public Vector4 occlusionProbeChannels;

			// Token: 0x04000053 RID: 83
			[FieldOffset(80)]
			public uint layerMask;
		}
	}
}
