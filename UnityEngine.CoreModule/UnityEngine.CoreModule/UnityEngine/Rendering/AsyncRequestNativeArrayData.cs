using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x0200080A RID: 2058
	[StructLayout(2)]
	public struct AsyncRequestNativeArrayData
	{
		// Token: 0x06002A11 RID: 10769 RVA: 0x00085E0C File Offset: 0x0008400C
		// Note: this type is marked as 'beforefieldinit'.
		static AsyncRequestNativeArrayData()
		{
			Il2CppClassPointerStore<AsyncRequestNativeArrayData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "AsyncRequestNativeArrayData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncRequestNativeArrayData>.NativeClassPtr);
			AsyncRequestNativeArrayData.NativeFieldInfoPtr_nativeArrayBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncRequestNativeArrayData>.NativeClassPtr, "nativeArrayBuffer");
			AsyncRequestNativeArrayData.NativeFieldInfoPtr_lengthInBytes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncRequestNativeArrayData>.NativeClassPtr, "lengthInBytes");
		}

		// Token: 0x06002A12 RID: 10770 RVA: 0x00085E64 File Offset: 0x00084064
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncRequestNativeArrayData>.NativeClassPtr, ref this));
		}

		// Token: 0x040018AD RID: 6317
		private static readonly IntPtr NativeFieldInfoPtr_nativeArrayBuffer;

		// Token: 0x040018AE RID: 6318
		private static readonly IntPtr NativeFieldInfoPtr_lengthInBytes;

		// Token: 0x040018AF RID: 6319
		[FieldOffset(0)]
		public IntPtr nativeArrayBuffer;

		// Token: 0x040018B0 RID: 6320
		[FieldOffset(8)]
		public long lengthInBytes;
	}
}
