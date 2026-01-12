using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000506 RID: 1286
	[Serializable]
	[StructLayout(2)]
	public struct FrustumPlanes
	{
		// Token: 0x060018C2 RID: 6338 RVA: 0x00048DE4 File Offset: 0x00046FE4
		// Note: this type is marked as 'beforefieldinit'.
		static FrustumPlanes()
		{
			Il2CppClassPointerStore<FrustumPlanes>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "FrustumPlanes");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FrustumPlanes>.NativeClassPtr);
			FrustumPlanes.NativeFieldInfoPtr_left = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FrustumPlanes>.NativeClassPtr, "left");
			FrustumPlanes.NativeFieldInfoPtr_right = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FrustumPlanes>.NativeClassPtr, "right");
			FrustumPlanes.NativeFieldInfoPtr_bottom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FrustumPlanes>.NativeClassPtr, "bottom");
			FrustumPlanes.NativeFieldInfoPtr_top = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FrustumPlanes>.NativeClassPtr, "top");
			FrustumPlanes.NativeFieldInfoPtr_zNear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FrustumPlanes>.NativeClassPtr, "zNear");
			FrustumPlanes.NativeFieldInfoPtr_zFar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FrustumPlanes>.NativeClassPtr, "zFar");
		}

		// Token: 0x060018C3 RID: 6339 RVA: 0x00048E8C File Offset: 0x0004708C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<FrustumPlanes>.NativeClassPtr, ref this));
		}

		// Token: 0x04000F4C RID: 3916
		private static readonly IntPtr NativeFieldInfoPtr_left;

		// Token: 0x04000F4D RID: 3917
		private static readonly IntPtr NativeFieldInfoPtr_right;

		// Token: 0x04000F4E RID: 3918
		private static readonly IntPtr NativeFieldInfoPtr_bottom;

		// Token: 0x04000F4F RID: 3919
		private static readonly IntPtr NativeFieldInfoPtr_top;

		// Token: 0x04000F50 RID: 3920
		private static readonly IntPtr NativeFieldInfoPtr_zNear;

		// Token: 0x04000F51 RID: 3921
		private static readonly IntPtr NativeFieldInfoPtr_zFar;

		// Token: 0x04000F52 RID: 3922
		[FieldOffset(0)]
		public float left;

		// Token: 0x04000F53 RID: 3923
		[FieldOffset(4)]
		public float right;

		// Token: 0x04000F54 RID: 3924
		[FieldOffset(8)]
		public float bottom;

		// Token: 0x04000F55 RID: 3925
		[FieldOffset(12)]
		public float top;

		// Token: 0x04000F56 RID: 3926
		[FieldOffset(16)]
		public float zNear;

		// Token: 0x04000F57 RID: 3927
		[FieldOffset(20)]
		public float zFar;
	}
}
