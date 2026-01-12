using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000331 RID: 817
	[StructLayout(2)]
	public struct Transform3x4
	{
		// Token: 0x06002B65 RID: 11109 RVA: 0x000CB3A8 File Offset: 0x000C95A8
		// Note: this type is marked as 'beforefieldinit'.
		static Transform3x4()
		{
			Il2CppClassPointerStore<Transform3x4>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "Transform3x4");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Transform3x4>.NativeClassPtr);
			Transform3x4.NativeFieldInfoPtr_v0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Transform3x4>.NativeClassPtr, "v0");
			Transform3x4.NativeFieldInfoPtr_v1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Transform3x4>.NativeClassPtr, "v1");
			Transform3x4.NativeFieldInfoPtr_v2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Transform3x4>.NativeClassPtr, "v2");
		}

		// Token: 0x06002B66 RID: 11110 RVA: 0x000CB414 File Offset: 0x000C9614
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Transform3x4>.NativeClassPtr, ref this));
		}

		// Token: 0x04001E4D RID: 7757
		private static readonly IntPtr NativeFieldInfoPtr_v0;

		// Token: 0x04001E4E RID: 7758
		private static readonly IntPtr NativeFieldInfoPtr_v1;

		// Token: 0x04001E4F RID: 7759
		private static readonly IntPtr NativeFieldInfoPtr_v2;

		// Token: 0x04001E50 RID: 7760
		[FieldOffset(0)]
		public Vector4 v0;

		// Token: 0x04001E51 RID: 7761
		[FieldOffset(16)]
		public Vector4 v1;

		// Token: 0x04001E52 RID: 7762
		[FieldOffset(32)]
		public Vector4 v2;
	}
}
