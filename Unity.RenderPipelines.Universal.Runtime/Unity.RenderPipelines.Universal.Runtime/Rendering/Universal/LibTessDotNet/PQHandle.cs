using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal.LibTessDotNet
{
	// Token: 0x02000194 RID: 404
	[StructLayout(2)]
	public struct PQHandle
	{
		// Token: 0x060018C3 RID: 6339 RVA: 0x0006C3C8 File Offset: 0x0006A5C8
		// Note: this type is marked as 'beforefieldinit'.
		static PQHandle()
		{
			Il2CppClassPointerStore<PQHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.LibTessDotNet", "PQHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PQHandle>.NativeClassPtr);
			PQHandle.NativeFieldInfoPtr_Invalid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PQHandle>.NativeClassPtr, "Invalid");
			PQHandle.NativeFieldInfoPtr__handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PQHandle>.NativeClassPtr, "_handle");
		}

		// Token: 0x060018C4 RID: 6340 RVA: 0x0006C420 File Offset: 0x0006A620
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PQHandle>.NativeClassPtr, ref this));
		}

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x060018C5 RID: 6341 RVA: 0x0006C434 File Offset: 0x0006A634
		// (set) Token: 0x060018C6 RID: 6342 RVA: 0x0006C452 File Offset: 0x0006A652
		public unsafe static int Invalid
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PQHandle.NativeFieldInfoPtr_Invalid, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PQHandle.NativeFieldInfoPtr_Invalid, (void*)(&value));
			}
		}

		// Token: 0x040011A0 RID: 4512
		private static readonly IntPtr NativeFieldInfoPtr_Invalid;

		// Token: 0x040011A1 RID: 4513
		private static readonly IntPtr NativeFieldInfoPtr__handle;

		// Token: 0x040011A2 RID: 4514
		[FieldOffset(0)]
		public int _handle;
	}
}
