using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace TMPro
{
	// Token: 0x02000029 RID: 41
	public static class TMP_Compatibility : Object
	{
		// Token: 0x060003AD RID: 941 RVA: 0x00011BB8 File Offset: 0x0000FDB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 907459, RefRangeEnd = 907460, XrefRangeStart = 907459, XrefRangeEnd = 907459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TextAlignmentOptions ConvertTextAlignmentEnumValues(TextAlignmentOptions oldValue)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref oldValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Compatibility.NativeMethodInfoPtr_ConvertTextAlignmentEnumValues_Public_Static_TextAlignmentOptions_TextAlignmentOptions_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00011C0B File Offset: 0x0000FE0B
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_Compatibility()
		{
			Il2CppClassPointerStore<TMP_Compatibility>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_Compatibility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_Compatibility>.NativeClassPtr);
			TMP_Compatibility.NativeMethodInfoPtr_ConvertTextAlignmentEnumValues_Public_Static_TextAlignmentOptions_TextAlignmentOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Compatibility>.NativeClassPtr, 100663621);
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00002240 File Offset: 0x00000440
		public TMP_Compatibility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002B3 RID: 691
		private static readonly IntPtr NativeMethodInfoPtr_ConvertTextAlignmentEnumValues_Public_Static_TextAlignmentOptions_TextAlignmentOptions_0;

		// Token: 0x0200002A RID: 42
		public enum AnchorPositions
		{
			// Token: 0x040002B5 RID: 693
			TopLeft,
			// Token: 0x040002B6 RID: 694
			Top,
			// Token: 0x040002B7 RID: 695
			TopRight,
			// Token: 0x040002B8 RID: 696
			Left,
			// Token: 0x040002B9 RID: 697
			Center,
			// Token: 0x040002BA RID: 698
			Right,
			// Token: 0x040002BB RID: 699
			BottomLeft,
			// Token: 0x040002BC RID: 700
			Bottom,
			// Token: 0x040002BD RID: 701
			BottomRight,
			// Token: 0x040002BE RID: 702
			BaseLine,
			// Token: 0x040002BF RID: 703
			None
		}
	}
}
