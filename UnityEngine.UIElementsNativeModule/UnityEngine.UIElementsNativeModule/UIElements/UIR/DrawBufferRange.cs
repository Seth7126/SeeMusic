using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000043 RID: 67
	[StructLayout(2)]
	public struct DrawBufferRange
	{
		// Token: 0x060001F2 RID: 498 RVA: 0x000090C0 File Offset: 0x000072C0
		// Note: this type is marked as 'beforefieldinit'.
		static DrawBufferRange()
		{
			Il2CppClassPointerStore<DrawBufferRange>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsNativeModule.dll", "UnityEngine.UIElements.UIR", "DrawBufferRange");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DrawBufferRange>.NativeClassPtr);
			DrawBufferRange.NativeFieldInfoPtr_firstIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawBufferRange>.NativeClassPtr, "firstIndex");
			DrawBufferRange.NativeFieldInfoPtr_indexCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawBufferRange>.NativeClassPtr, "indexCount");
			DrawBufferRange.NativeFieldInfoPtr_minIndexVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawBufferRange>.NativeClassPtr, "minIndexVal");
			DrawBufferRange.NativeFieldInfoPtr_vertsReferenced = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawBufferRange>.NativeClassPtr, "vertsReferenced");
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00009140 File Offset: 0x00007340
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DrawBufferRange>.NativeClassPtr, ref this));
		}

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeFieldInfoPtr_firstIndex;

		// Token: 0x04000152 RID: 338
		private static readonly IntPtr NativeFieldInfoPtr_indexCount;

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeFieldInfoPtr_minIndexVal;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeFieldInfoPtr_vertsReferenced;

		// Token: 0x04000155 RID: 341
		[FieldOffset(0)]
		public int firstIndex;

		// Token: 0x04000156 RID: 342
		[FieldOffset(4)]
		public int indexCount;

		// Token: 0x04000157 RID: 343
		[FieldOffset(8)]
		public int minIndexVal;

		// Token: 0x04000158 RID: 344
		[FieldOffset(12)]
		public int vertsReferenced;
	}
}
