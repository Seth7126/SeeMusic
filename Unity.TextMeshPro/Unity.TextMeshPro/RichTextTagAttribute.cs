using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace TMPro
{
	// Token: 0x02000020 RID: 32
	[StructLayout(2)]
	public struct RichTextTagAttribute
	{
		// Token: 0x0600030B RID: 779 RVA: 0x0000F4D8 File Offset: 0x0000D6D8
		// Note: this type is marked as 'beforefieldinit'.
		static RichTextTagAttribute()
		{
			Il2CppClassPointerStore<RichTextTagAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "RichTextTagAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RichTextTagAttribute>.NativeClassPtr);
			RichTextTagAttribute.NativeFieldInfoPtr_nameHashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RichTextTagAttribute>.NativeClassPtr, "nameHashCode");
			RichTextTagAttribute.NativeFieldInfoPtr_valueHashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RichTextTagAttribute>.NativeClassPtr, "valueHashCode");
			RichTextTagAttribute.NativeFieldInfoPtr_valueType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RichTextTagAttribute>.NativeClassPtr, "valueType");
			RichTextTagAttribute.NativeFieldInfoPtr_valueStartIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RichTextTagAttribute>.NativeClassPtr, "valueStartIndex");
			RichTextTagAttribute.NativeFieldInfoPtr_valueLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RichTextTagAttribute>.NativeClassPtr, "valueLength");
			RichTextTagAttribute.NativeFieldInfoPtr_unitType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RichTextTagAttribute>.NativeClassPtr, "unitType");
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000F580 File Offset: 0x0000D780
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RichTextTagAttribute>.NativeClassPtr, ref this));
		}

		// Token: 0x04000231 RID: 561
		private static readonly IntPtr NativeFieldInfoPtr_nameHashCode;

		// Token: 0x04000232 RID: 562
		private static readonly IntPtr NativeFieldInfoPtr_valueHashCode;

		// Token: 0x04000233 RID: 563
		private static readonly IntPtr NativeFieldInfoPtr_valueType;

		// Token: 0x04000234 RID: 564
		private static readonly IntPtr NativeFieldInfoPtr_valueStartIndex;

		// Token: 0x04000235 RID: 565
		private static readonly IntPtr NativeFieldInfoPtr_valueLength;

		// Token: 0x04000236 RID: 566
		private static readonly IntPtr NativeFieldInfoPtr_unitType;

		// Token: 0x04000237 RID: 567
		[FieldOffset(0)]
		public int nameHashCode;

		// Token: 0x04000238 RID: 568
		[FieldOffset(4)]
		public int valueHashCode;

		// Token: 0x04000239 RID: 569
		[FieldOffset(8)]
		public TagValueType valueType;

		// Token: 0x0400023A RID: 570
		[FieldOffset(12)]
		public int valueStartIndex;

		// Token: 0x0400023B RID: 571
		[FieldOffset(16)]
		public int valueLength;

		// Token: 0x0400023C RID: 572
		[FieldOffset(20)]
		public TagUnitType unitType;
	}
}
