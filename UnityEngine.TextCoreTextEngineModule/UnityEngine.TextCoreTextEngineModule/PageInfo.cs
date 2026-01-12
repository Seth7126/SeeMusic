using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000030 RID: 48
	[StructLayout(2)]
	public struct PageInfo
	{
		// Token: 0x06000485 RID: 1157 RVA: 0x00015070 File Offset: 0x00013270
		// Note: this type is marked as 'beforefieldinit'.
		static PageInfo()
		{
			Il2CppClassPointerStore<PageInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "PageInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PageInfo>.NativeClassPtr);
			PageInfo.NativeFieldInfoPtr_firstCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PageInfo>.NativeClassPtr, "firstCharacterIndex");
			PageInfo.NativeFieldInfoPtr_lastCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PageInfo>.NativeClassPtr, "lastCharacterIndex");
			PageInfo.NativeFieldInfoPtr_ascender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PageInfo>.NativeClassPtr, "ascender");
			PageInfo.NativeFieldInfoPtr_baseLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PageInfo>.NativeClassPtr, "baseLine");
			PageInfo.NativeFieldInfoPtr_descender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PageInfo>.NativeClassPtr, "descender");
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00015104 File Offset: 0x00013304
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PageInfo>.NativeClassPtr, ref this));
		}

		// Token: 0x04000342 RID: 834
		private static readonly IntPtr NativeFieldInfoPtr_firstCharacterIndex;

		// Token: 0x04000343 RID: 835
		private static readonly IntPtr NativeFieldInfoPtr_lastCharacterIndex;

		// Token: 0x04000344 RID: 836
		private static readonly IntPtr NativeFieldInfoPtr_ascender;

		// Token: 0x04000345 RID: 837
		private static readonly IntPtr NativeFieldInfoPtr_baseLine;

		// Token: 0x04000346 RID: 838
		private static readonly IntPtr NativeFieldInfoPtr_descender;

		// Token: 0x04000347 RID: 839
		[FieldOffset(0)]
		public int firstCharacterIndex;

		// Token: 0x04000348 RID: 840
		[FieldOffset(4)]
		public int lastCharacterIndex;

		// Token: 0x04000349 RID: 841
		[FieldOffset(8)]
		public float ascender;

		// Token: 0x0400034A RID: 842
		[FieldOffset(12)]
		public float baseLine;

		// Token: 0x0400034B RID: 843
		[FieldOffset(16)]
		public float descender;
	}
}
