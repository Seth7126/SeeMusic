using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	// Token: 0x020001E1 RID: 481
	[StructLayout(2)]
	public struct UCircle
	{
		// Token: 0x06002011 RID: 8209 RVA: 0x0008B004 File Offset: 0x00089204
		// Note: this type is marked as 'beforefieldinit'.
		static UCircle()
		{
			Il2CppClassPointerStore<UCircle>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.UTess", "UCircle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UCircle>.NativeClassPtr);
			UCircle.NativeFieldInfoPtr_center = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UCircle>.NativeClassPtr, "center");
			UCircle.NativeFieldInfoPtr_radius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UCircle>.NativeClassPtr, "radius");
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x0008B05C File Offset: 0x0008925C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UCircle>.NativeClassPtr, ref this));
		}

		// Token: 0x04001655 RID: 5717
		private static readonly IntPtr NativeFieldInfoPtr_center;

		// Token: 0x04001656 RID: 5718
		private static readonly IntPtr NativeFieldInfoPtr_radius;

		// Token: 0x04001657 RID: 5719
		[FieldOffset(0)]
		public float2 center;

		// Token: 0x04001658 RID: 5720
		[FieldOffset(8)]
		public float radius;
	}
}
