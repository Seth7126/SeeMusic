using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace TMPro
{
	// Token: 0x02000018 RID: 24
	[StructLayout(2)]
	public struct TMP_PageInfo
	{
		// Token: 0x06000254 RID: 596 RVA: 0x0000CF34 File Offset: 0x0000B134
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_PageInfo()
		{
			Il2CppClassPointerStore<TMP_PageInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_PageInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_PageInfo>.NativeClassPtr);
			TMP_PageInfo.NativeFieldInfoPtr_firstCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_PageInfo>.NativeClassPtr, "firstCharacterIndex");
			TMP_PageInfo.NativeFieldInfoPtr_lastCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_PageInfo>.NativeClassPtr, "lastCharacterIndex");
			TMP_PageInfo.NativeFieldInfoPtr_ascender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_PageInfo>.NativeClassPtr, "ascender");
			TMP_PageInfo.NativeFieldInfoPtr_baseLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_PageInfo>.NativeClassPtr, "baseLine");
			TMP_PageInfo.NativeFieldInfoPtr_descender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_PageInfo>.NativeClassPtr, "descender");
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000CFC8 File Offset: 0x0000B1C8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_PageInfo>.NativeClassPtr, ref this));
		}

		// Token: 0x040001BD RID: 445
		private static readonly IntPtr NativeFieldInfoPtr_firstCharacterIndex;

		// Token: 0x040001BE RID: 446
		private static readonly IntPtr NativeFieldInfoPtr_lastCharacterIndex;

		// Token: 0x040001BF RID: 447
		private static readonly IntPtr NativeFieldInfoPtr_ascender;

		// Token: 0x040001C0 RID: 448
		private static readonly IntPtr NativeFieldInfoPtr_baseLine;

		// Token: 0x040001C1 RID: 449
		private static readonly IntPtr NativeFieldInfoPtr_descender;

		// Token: 0x040001C2 RID: 450
		[FieldOffset(0)]
		public int firstCharacterIndex;

		// Token: 0x040001C3 RID: 451
		[FieldOffset(4)]
		public int lastCharacterIndex;

		// Token: 0x040001C4 RID: 452
		[FieldOffset(8)]
		public float ascender;

		// Token: 0x040001C5 RID: 453
		[FieldOffset(12)]
		public float baseLine;

		// Token: 0x040001C6 RID: 454
		[FieldOffset(16)]
		public float descender;
	}
}
