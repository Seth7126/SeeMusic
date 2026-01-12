using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000181 RID: 385
	[StructLayout(2)]
	public struct XRViewCreateInfo
	{
		// Token: 0x0600173D RID: 5949 RVA: 0x00064CE8 File Offset: 0x00062EE8
		// Note: this type is marked as 'beforefieldinit'.
		static XRViewCreateInfo()
		{
			Il2CppClassPointerStore<XRViewCreateInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "XRViewCreateInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRViewCreateInfo>.NativeClassPtr);
			XRViewCreateInfo.NativeFieldInfoPtr_projMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRViewCreateInfo>.NativeClassPtr, "projMatrix");
			XRViewCreateInfo.NativeFieldInfoPtr_viewMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRViewCreateInfo>.NativeClassPtr, "viewMatrix");
			XRViewCreateInfo.NativeFieldInfoPtr_viewport = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRViewCreateInfo>.NativeClassPtr, "viewport");
			XRViewCreateInfo.NativeFieldInfoPtr_textureArraySlice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRViewCreateInfo>.NativeClassPtr, "textureArraySlice");
		}

		// Token: 0x0600173E RID: 5950 RVA: 0x00064D68 File Offset: 0x00062F68
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XRViewCreateInfo>.NativeClassPtr, ref this));
		}

		// Token: 0x04001092 RID: 4242
		private static readonly IntPtr NativeFieldInfoPtr_projMatrix;

		// Token: 0x04001093 RID: 4243
		private static readonly IntPtr NativeFieldInfoPtr_viewMatrix;

		// Token: 0x04001094 RID: 4244
		private static readonly IntPtr NativeFieldInfoPtr_viewport;

		// Token: 0x04001095 RID: 4245
		private static readonly IntPtr NativeFieldInfoPtr_textureArraySlice;

		// Token: 0x04001096 RID: 4246
		[FieldOffset(0)]
		public Matrix4x4 projMatrix;

		// Token: 0x04001097 RID: 4247
		[FieldOffset(64)]
		public Matrix4x4 viewMatrix;

		// Token: 0x04001098 RID: 4248
		[FieldOffset(128)]
		public Rect viewport;

		// Token: 0x04001099 RID: 4249
		[FieldOffset(144)]
		public int textureArraySlice;
	}
}
