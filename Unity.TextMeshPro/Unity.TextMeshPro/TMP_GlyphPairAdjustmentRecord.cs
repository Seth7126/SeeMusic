using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.TextCore.LowLevel;

namespace TMPro
{
	// Token: 0x02000052 RID: 82
	[Serializable]
	public class TMP_GlyphPairAdjustmentRecord : Object
	{
		// Token: 0x17000242 RID: 578
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x0001F258 File Offset: 0x0001D458
		// (set) Token: 0x0600069D RID: 1693 RVA: 0x0001F2A8 File Offset: 0x0001D4A8
		public unsafe TMP_GlyphAdjustmentRecord firstAdjustmentRecord
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphPairAdjustmentRecord.NativeMethodInfoPtr_get_firstAdjustmentRecord_Public_get_TMP_GlyphAdjustmentRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphPairAdjustmentRecord.NativeMethodInfoPtr_set_firstAdjustmentRecord_Public_set_Void_TMP_GlyphAdjustmentRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x0001F2FC File Offset: 0x0001D4FC
		// (set) Token: 0x0600069F RID: 1695 RVA: 0x0001F34C File Offset: 0x0001D54C
		public unsafe TMP_GlyphAdjustmentRecord secondAdjustmentRecord
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphPairAdjustmentRecord.NativeMethodInfoPtr_get_secondAdjustmentRecord_Public_get_TMP_GlyphAdjustmentRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphPairAdjustmentRecord.NativeMethodInfoPtr_set_secondAdjustmentRecord_Public_set_Void_TMP_GlyphAdjustmentRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x0001F3A0 File Offset: 0x0001D5A0
		// (set) Token: 0x060006A1 RID: 1697 RVA: 0x0001F3F0 File Offset: 0x0001D5F0
		public unsafe FontFeatureLookupFlags featureLookupFlags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphPairAdjustmentRecord.NativeMethodInfoPtr_get_featureLookupFlags_Public_get_FontFeatureLookupFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphPairAdjustmentRecord.NativeMethodInfoPtr_set_featureLookupFlags_Public_set_Void_FontFeatureLookupFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x0001F444 File Offset: 0x0001D644
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 910839, XrefRangeEnd = 910840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_GlyphPairAdjustmentRecord(TMP_GlyphAdjustmentRecord firstAdjustmentRecord, TMP_GlyphAdjustmentRecord secondAdjustmentRecord)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_GlyphPairAdjustmentRecord>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref firstAdjustmentRecord;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref secondAdjustmentRecord;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphPairAdjustmentRecord.NativeMethodInfoPtr__ctor_Public_Void_TMP_GlyphAdjustmentRecord_TMP_GlyphAdjustmentRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x0001F4B4 File Offset: 0x0001D6B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 910855, RefRangeEnd = 910857, XrefRangeStart = 910840, XrefRangeEnd = 910855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_GlyphPairAdjustmentRecord(GlyphPairAdjustmentRecord glyphPairAdjustmentRecord)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_GlyphPairAdjustmentRecord>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref glyphPairAdjustmentRecord;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_GlyphPairAdjustmentRecord.NativeMethodInfoPtr__ctor_Internal_Void_GlyphPairAdjustmentRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x0001F514 File Offset: 0x0001D714
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_GlyphPairAdjustmentRecord()
		{
			Il2CppClassPointerStore<TMP_GlyphPairAdjustmentRecord>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_GlyphPairAdjustmentRecord");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_GlyphPairAdjustmentRecord>.NativeClassPtr);
			TMP_GlyphPairAdjustmentRecord.NativeFieldInfoPtr_m_FirstAdjustmentRecord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_GlyphPairAdjustmentRecord>.NativeClassPtr, "m_FirstAdjustmentRecord");
			TMP_GlyphPairAdjustmentRecord.NativeFieldInfoPtr_m_SecondAdjustmentRecord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_GlyphPairAdjustmentRecord>.NativeClassPtr, "m_SecondAdjustmentRecord");
			TMP_GlyphPairAdjustmentRecord.NativeFieldInfoPtr_m_FeatureLookupFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_GlyphPairAdjustmentRecord>.NativeClassPtr, "m_FeatureLookupFlags");
			TMP_GlyphPairAdjustmentRecord.NativeMethodInfoPtr_get_firstAdjustmentRecord_Public_get_TMP_GlyphAdjustmentRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphPairAdjustmentRecord>.NativeClassPtr, 100663928);
			TMP_GlyphPairAdjustmentRecord.NativeMethodInfoPtr_set_firstAdjustmentRecord_Public_set_Void_TMP_GlyphAdjustmentRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphPairAdjustmentRecord>.NativeClassPtr, 100663929);
			TMP_GlyphPairAdjustmentRecord.NativeMethodInfoPtr_get_secondAdjustmentRecord_Public_get_TMP_GlyphAdjustmentRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphPairAdjustmentRecord>.NativeClassPtr, 100663930);
			TMP_GlyphPairAdjustmentRecord.NativeMethodInfoPtr_set_secondAdjustmentRecord_Public_set_Void_TMP_GlyphAdjustmentRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphPairAdjustmentRecord>.NativeClassPtr, 100663931);
			TMP_GlyphPairAdjustmentRecord.NativeMethodInfoPtr_get_featureLookupFlags_Public_get_FontFeatureLookupFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphPairAdjustmentRecord>.NativeClassPtr, 100663932);
			TMP_GlyphPairAdjustmentRecord.NativeMethodInfoPtr_set_featureLookupFlags_Public_set_Void_FontFeatureLookupFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphPairAdjustmentRecord>.NativeClassPtr, 100663933);
			TMP_GlyphPairAdjustmentRecord.NativeMethodInfoPtr__ctor_Public_Void_TMP_GlyphAdjustmentRecord_TMP_GlyphAdjustmentRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphPairAdjustmentRecord>.NativeClassPtr, 100663934);
			TMP_GlyphPairAdjustmentRecord.NativeMethodInfoPtr__ctor_Internal_Void_GlyphPairAdjustmentRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_GlyphPairAdjustmentRecord>.NativeClassPtr, 100663935);
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00002240 File Offset: 0x00000440
		public TMP_GlyphPairAdjustmentRecord(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x0001F620 File Offset: 0x0001D820
		// (set) Token: 0x060006A7 RID: 1703 RVA: 0x0001F648 File Offset: 0x0001D848
		public unsafe TMP_GlyphAdjustmentRecord m_FirstAdjustmentRecord
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_GlyphPairAdjustmentRecord.NativeFieldInfoPtr_m_FirstAdjustmentRecord);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_GlyphPairAdjustmentRecord.NativeFieldInfoPtr_m_FirstAdjustmentRecord)) = value;
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x0001F66C File Offset: 0x0001D86C
		// (set) Token: 0x060006A9 RID: 1705 RVA: 0x0001F694 File Offset: 0x0001D894
		public unsafe TMP_GlyphAdjustmentRecord m_SecondAdjustmentRecord
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_GlyphPairAdjustmentRecord.NativeFieldInfoPtr_m_SecondAdjustmentRecord);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_GlyphPairAdjustmentRecord.NativeFieldInfoPtr_m_SecondAdjustmentRecord)) = value;
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x0001F6B8 File Offset: 0x0001D8B8
		// (set) Token: 0x060006AB RID: 1707 RVA: 0x0001F6E0 File Offset: 0x0001D8E0
		public unsafe FontFeatureLookupFlags m_FeatureLookupFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_GlyphPairAdjustmentRecord.NativeFieldInfoPtr_m_FeatureLookupFlags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_GlyphPairAdjustmentRecord.NativeFieldInfoPtr_m_FeatureLookupFlags)) = value;
			}
		}

		// Token: 0x040004CD RID: 1229
		private static readonly IntPtr NativeFieldInfoPtr_m_FirstAdjustmentRecord;

		// Token: 0x040004CE RID: 1230
		private static readonly IntPtr NativeFieldInfoPtr_m_SecondAdjustmentRecord;

		// Token: 0x040004CF RID: 1231
		private static readonly IntPtr NativeFieldInfoPtr_m_FeatureLookupFlags;

		// Token: 0x040004D0 RID: 1232
		private static readonly IntPtr NativeMethodInfoPtr_get_firstAdjustmentRecord_Public_get_TMP_GlyphAdjustmentRecord_0;

		// Token: 0x040004D1 RID: 1233
		private static readonly IntPtr NativeMethodInfoPtr_set_firstAdjustmentRecord_Public_set_Void_TMP_GlyphAdjustmentRecord_0;

		// Token: 0x040004D2 RID: 1234
		private static readonly IntPtr NativeMethodInfoPtr_get_secondAdjustmentRecord_Public_get_TMP_GlyphAdjustmentRecord_0;

		// Token: 0x040004D3 RID: 1235
		private static readonly IntPtr NativeMethodInfoPtr_set_secondAdjustmentRecord_Public_set_Void_TMP_GlyphAdjustmentRecord_0;

		// Token: 0x040004D4 RID: 1236
		private static readonly IntPtr NativeMethodInfoPtr_get_featureLookupFlags_Public_get_FontFeatureLookupFlags_0;

		// Token: 0x040004D5 RID: 1237
		private static readonly IntPtr NativeMethodInfoPtr_set_featureLookupFlags_Public_set_Void_FontFeatureLookupFlags_0;

		// Token: 0x040004D6 RID: 1238
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TMP_GlyphAdjustmentRecord_TMP_GlyphAdjustmentRecord_0;

		// Token: 0x040004D7 RID: 1239
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_GlyphPairAdjustmentRecord_0;
	}
}
