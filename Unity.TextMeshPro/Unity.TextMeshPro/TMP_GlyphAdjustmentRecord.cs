using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.TextCore.LowLevel;

namespace TMPro
{
	// Token: 0x02000051 RID: 81
	[Serializable]
	[StructLayout(2)]
	public struct TMP_GlyphAdjustmentRecord
	{
		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x0001EFBC File Offset: 0x0001D1BC
		// (set) Token: 0x06000695 RID: 1685 RVA: 0x0001F000 File Offset: 0x0001D200
		public unsafe uint glyphIndex
		{
			[CallerCount(132)]
			[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphAdjustmentRecord.NativeMethodInfoPtr_get_glyphIndex_Public_get_UInt32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 34268, RefRangeEnd = 34286, XrefRangeStart = 34268, XrefRangeEnd = 34286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphAdjustmentRecord.NativeMethodInfoPtr_set_glyphIndex_Public_set_Void_UInt32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x0001F048 File Offset: 0x0001D248
		// (set) Token: 0x06000697 RID: 1687 RVA: 0x0001F08C File Offset: 0x0001D28C
		public unsafe TMP_GlyphValueRecord glyphValueRecord
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphAdjustmentRecord.NativeMethodInfoPtr_get_glyphValueRecord_Public_get_TMP_GlyphValueRecord_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphAdjustmentRecord.NativeMethodInfoPtr_set_glyphValueRecord_Public_set_Void_TMP_GlyphValueRecord_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x0001F0D4 File Offset: 0x0001D2D4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 907419, RefRangeEnd = 907425, XrefRangeStart = 907419, XrefRangeEnd = 907425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_GlyphAdjustmentRecord(uint glyphIndex, TMP_GlyphValueRecord glyphValueRecord)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref glyphIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref glyphValueRecord;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphAdjustmentRecord.NativeMethodInfoPtr__ctor_Public_Void_UInt32_TMP_GlyphValueRecord_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x0001F12C File Offset: 0x0001D32C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 910833, XrefRangeEnd = 910839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_GlyphAdjustmentRecord(GlyphAdjustmentRecord adjustmentRecord)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref adjustmentRecord;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphAdjustmentRecord.NativeMethodInfoPtr__ctor_Internal_Void_GlyphAdjustmentRecord_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0001F174 File Offset: 0x0001D374
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_GlyphAdjustmentRecord()
		{
			Il2CppClassPointerStore<TMP_GlyphAdjustmentRecord>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_GlyphAdjustmentRecord");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_GlyphAdjustmentRecord>.NativeClassPtr);
			TMP_GlyphAdjustmentRecord.NativeFieldInfoPtr_m_GlyphIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_GlyphAdjustmentRecord>.NativeClassPtr, "m_GlyphIndex");
			TMP_GlyphAdjustmentRecord.NativeFieldInfoPtr_m_GlyphValueRecord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_GlyphAdjustmentRecord>.NativeClassPtr, "m_GlyphValueRecord");
			TMP_GlyphAdjustmentRecord.NativeMethodInfoPtr_get_glyphIndex_Public_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphAdjustmentRecord>.NativeClassPtr, 100663922);
			TMP_GlyphAdjustmentRecord.NativeMethodInfoPtr_set_glyphIndex_Public_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphAdjustmentRecord>.NativeClassPtr, 100663923);
			TMP_GlyphAdjustmentRecord.NativeMethodInfoPtr_get_glyphValueRecord_Public_get_TMP_GlyphValueRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphAdjustmentRecord>.NativeClassPtr, 100663924);
			TMP_GlyphAdjustmentRecord.NativeMethodInfoPtr_set_glyphValueRecord_Public_set_Void_TMP_GlyphValueRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphAdjustmentRecord>.NativeClassPtr, 100663925);
			TMP_GlyphAdjustmentRecord.NativeMethodInfoPtr__ctor_Public_Void_UInt32_TMP_GlyphValueRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphAdjustmentRecord>.NativeClassPtr, 100663926);
			TMP_GlyphAdjustmentRecord.NativeMethodInfoPtr__ctor_Internal_Void_GlyphAdjustmentRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphAdjustmentRecord>.NativeClassPtr, 100663927);
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x0001F244 File Offset: 0x0001D444
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_GlyphAdjustmentRecord>.NativeClassPtr, ref this));
		}

		// Token: 0x040004C3 RID: 1219
		private static readonly IntPtr NativeFieldInfoPtr_m_GlyphIndex;

		// Token: 0x040004C4 RID: 1220
		private static readonly IntPtr NativeFieldInfoPtr_m_GlyphValueRecord;

		// Token: 0x040004C5 RID: 1221
		private static readonly IntPtr NativeMethodInfoPtr_get_glyphIndex_Public_get_UInt32_0;

		// Token: 0x040004C6 RID: 1222
		private static readonly IntPtr NativeMethodInfoPtr_set_glyphIndex_Public_set_Void_UInt32_0;

		// Token: 0x040004C7 RID: 1223
		private static readonly IntPtr NativeMethodInfoPtr_get_glyphValueRecord_Public_get_TMP_GlyphValueRecord_0;

		// Token: 0x040004C8 RID: 1224
		private static readonly IntPtr NativeMethodInfoPtr_set_glyphValueRecord_Public_set_Void_TMP_GlyphValueRecord_0;

		// Token: 0x040004C9 RID: 1225
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UInt32_TMP_GlyphValueRecord_0;

		// Token: 0x040004CA RID: 1226
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_GlyphAdjustmentRecord_0;

		// Token: 0x040004CB RID: 1227
		[FieldOffset(0)]
		public uint m_GlyphIndex;

		// Token: 0x040004CC RID: 1228
		[FieldOffset(4)]
		public TMP_GlyphValueRecord m_GlyphValueRecord;
	}
}
