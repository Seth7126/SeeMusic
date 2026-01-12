using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace TMPro
{
	// Token: 0x02000054 RID: 84
	[Serializable]
	public class TMP_FontFeatureTable : Object
	{
		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060006B0 RID: 1712 RVA: 0x0001F850 File Offset: 0x0001DA50
		// (set) Token: 0x060006B1 RID: 1713 RVA: 0x0001F8A8 File Offset: 0x0001DAA8
		public unsafe List<TMP_GlyphPairAdjustmentRecord> glyphPairAdjustmentRecords
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_FontFeatureTable.NativeMethodInfoPtr_get_glyphPairAdjustmentRecords_Public_get_List_1_TMP_GlyphPairAdjustmentRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<TMP_GlyphPairAdjustmentRecord>>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_FontFeatureTable.NativeMethodInfoPtr_set_glyphPairAdjustmentRecords_Public_set_Void_List_1_TMP_GlyphPairAdjustmentRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x0001F904 File Offset: 0x0001DB04
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 910873, RefRangeEnd = 910877, XrefRangeStart = 910857, XrefRangeEnd = 910873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_FontFeatureTable()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_FontFeatureTable>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_FontFeatureTable.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x0001F950 File Offset: 0x0001DB50
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 910916, RefRangeEnd = 910918, XrefRangeStart = 910877, XrefRangeEnd = 910916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SortGlyphPairAdjustmentRecords()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_FontFeatureTable.NativeMethodInfoPtr_SortGlyphPairAdjustmentRecords_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0001F994 File Offset: 0x0001DB94
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_FontFeatureTable()
		{
			Il2CppClassPointerStore<TMP_FontFeatureTable>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_FontFeatureTable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_FontFeatureTable>.NativeClassPtr);
			TMP_FontFeatureTable.NativeFieldInfoPtr_m_GlyphPairAdjustmentRecords = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_FontFeatureTable>.NativeClassPtr, "m_GlyphPairAdjustmentRecords");
			TMP_FontFeatureTable.NativeFieldInfoPtr_m_GlyphPairAdjustmentRecordLookupDictionary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_FontFeatureTable>.NativeClassPtr, "m_GlyphPairAdjustmentRecordLookupDictionary");
			TMP_FontFeatureTable.NativeMethodInfoPtr_get_glyphPairAdjustmentRecords_Public_get_List_1_TMP_GlyphPairAdjustmentRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_FontFeatureTable>.NativeClassPtr, 100663938);
			TMP_FontFeatureTable.NativeMethodInfoPtr_set_glyphPairAdjustmentRecords_Public_set_Void_List_1_TMP_GlyphPairAdjustmentRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_FontFeatureTable>.NativeClassPtr, 100663939);
			TMP_FontFeatureTable.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_FontFeatureTable>.NativeClassPtr, 100663940);
			TMP_FontFeatureTable.NativeMethodInfoPtr_SortGlyphPairAdjustmentRecords_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_FontFeatureTable>.NativeClassPtr, 100663941);
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x00002240 File Offset: 0x00000440
		public TMP_FontFeatureTable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x0001FA3C File Offset: 0x0001DC3C
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x0001FA70 File Offset: 0x0001DC70
		public unsafe List<TMP_GlyphPairAdjustmentRecord> m_GlyphPairAdjustmentRecords
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_FontFeatureTable.NativeFieldInfoPtr_m_GlyphPairAdjustmentRecords);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TMP_GlyphPairAdjustmentRecord>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_FontFeatureTable.NativeFieldInfoPtr_m_GlyphPairAdjustmentRecords), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x0001FA98 File Offset: 0x0001DC98
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x0001FACC File Offset: 0x0001DCCC
		public unsafe Dictionary<uint, TMP_GlyphPairAdjustmentRecord> m_GlyphPairAdjustmentRecordLookupDictionary
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_FontFeatureTable.NativeFieldInfoPtr_m_GlyphPairAdjustmentRecordLookupDictionary);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<uint, TMP_GlyphPairAdjustmentRecord>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_FontFeatureTable.NativeFieldInfoPtr_m_GlyphPairAdjustmentRecordLookupDictionary), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004E0 RID: 1248
		private static readonly IntPtr NativeFieldInfoPtr_m_GlyphPairAdjustmentRecords;

		// Token: 0x040004E1 RID: 1249
		private static readonly IntPtr NativeFieldInfoPtr_m_GlyphPairAdjustmentRecordLookupDictionary;

		// Token: 0x040004E2 RID: 1250
		private static readonly IntPtr NativeMethodInfoPtr_get_glyphPairAdjustmentRecords_Public_get_List_1_TMP_GlyphPairAdjustmentRecord_0;

		// Token: 0x040004E3 RID: 1251
		private static readonly IntPtr NativeMethodInfoPtr_set_glyphPairAdjustmentRecords_Public_set_Void_List_1_TMP_GlyphPairAdjustmentRecord_0;

		// Token: 0x040004E4 RID: 1252
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040004E5 RID: 1253
		private static readonly IntPtr NativeMethodInfoPtr_SortGlyphPairAdjustmentRecords_Public_Void_0;

		// Token: 0x02000055 RID: 85
		[ObfuscatedName("TMPro.TMP_FontFeatureTable/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique : Object
		{
			// Token: 0x060006BA RID: 1722 RVA: 0x0001FAF4 File Offset: 0x0001DCF4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006BB RID: 1723 RVA: 0x0001FB40 File Offset: 0x0001DD40
			[CallerCount(0)]
			public unsafe uint _SortGlyphPairAdjustmentRecords_b__6_0(TMP_GlyphPairAdjustmentRecord s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeMethodInfoPtr__SortGlyphPairAdjustmentRecords_b__6_0_Internal_UInt32_TMP_GlyphPairAdjustmentRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060006BC RID: 1724 RVA: 0x0001FBA8 File Offset: 0x0001DDA8
			[CallerCount(0)]
			public unsafe uint _SortGlyphPairAdjustmentRecords_b__6_1(TMP_GlyphPairAdjustmentRecord s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeMethodInfoPtr__SortGlyphPairAdjustmentRecords_b__6_1_Internal_UInt32_TMP_GlyphPairAdjustmentRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060006BD RID: 1725 RVA: 0x0001FC10 File Offset: 0x0001DE10
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique()
			{
				Il2CppClassPointerStore<TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TMP_FontFeatureTable>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique>.NativeClassPtr);
				TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique>.NativeClassPtr, "<>9");
				TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique>.NativeClassPtr, "<>9__6_0");
				TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique>.NativeClassPtr, "<>9__6_1");
				TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique>.NativeClassPtr, 100663943);
				TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeMethodInfoPtr__SortGlyphPairAdjustmentRecords_b__6_0_Internal_UInt32_TMP_GlyphPairAdjustmentRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique>.NativeClassPtr, 100663944);
				TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeMethodInfoPtr__SortGlyphPairAdjustmentRecords_b__6_1_Internal_UInt32_TMP_GlyphPairAdjustmentRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique>.NativeClassPtr, 100663945);
			}

			// Token: 0x060006BE RID: 1726 RVA: 0x00002240 File Offset: 0x00000440
			public ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000248 RID: 584
			// (get) Token: 0x060006BF RID: 1727 RVA: 0x0001FCB4 File Offset: 0x0001DEB4
			// (set) Token: 0x060006C0 RID: 1728 RVA: 0x0001FCDF File Offset: 0x0001DEDF
			public unsafe static TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000249 RID: 585
			// (get) Token: 0x060006C1 RID: 1729 RVA: 0x0001FCF4 File Offset: 0x0001DEF4
			// (set) Token: 0x060006C2 RID: 1730 RVA: 0x0001FD1F File Offset: 0x0001DF1F
			public unsafe static Func<TMP_GlyphPairAdjustmentRecord, uint> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TMP_GlyphPairAdjustmentRecord, uint>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700024A RID: 586
			// (get) Token: 0x060006C3 RID: 1731 RVA: 0x0001FD34 File Offset: 0x0001DF34
			// (set) Token: 0x060006C4 RID: 1732 RVA: 0x0001FD5F File Offset: 0x0001DF5F
			public unsafe static Func<TMP_GlyphPairAdjustmentRecord, uint> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TMP_GlyphPairAdjustmentRecord, uint>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TMP_FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004E6 RID: 1254
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040004E7 RID: 1255
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x040004E8 RID: 1256
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x040004E9 RID: 1257
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004EA RID: 1258
			private static readonly IntPtr NativeMethodInfoPtr__SortGlyphPairAdjustmentRecords_b__6_0_Internal_UInt32_TMP_GlyphPairAdjustmentRecord_0;

			// Token: 0x040004EB RID: 1259
			private static readonly IntPtr NativeMethodInfoPtr__SortGlyphPairAdjustmentRecords_b__6_1_Internal_UInt32_TMP_GlyphPairAdjustmentRecord_0;
		}
	}
}
