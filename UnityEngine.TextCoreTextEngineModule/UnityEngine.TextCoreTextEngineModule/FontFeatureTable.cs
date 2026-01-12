using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.TextCore.LowLevel;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200000D RID: 13
	[Serializable]
	public class FontFeatureTable : Object
	{
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00007B84 File Offset: 0x00005D84
		// (set) Token: 0x0600013A RID: 314 RVA: 0x00007DB5 File Offset: 0x00005FB5
		public unsafe List<GlyphPairAdjustmentRecord> glyphPairAdjustmentRecords
		{
			[CallerCount(169)]
			[CachedScanResults(RefRangeStart = 621782, RefRangeEnd = 621951, XrefRangeStart = 621782, XrefRangeEnd = 621951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontFeatureTable.NativeMethodInfoPtr_get_glyphPairAdjustmentRecords_Internal_get_List_1_GlyphPairAdjustmentRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<GlyphPairAdjustmentRecord>>(intPtr3) : null;
			}
			set
			{
				this.m_GlyphPairAdjustmentRecords = value;
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00007BDC File Offset: 0x00005DDC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1042856, RefRangeEnd = 1042859, XrefRangeStart = 1042840, XrefRangeEnd = 1042856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FontFeatureTable()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FontFeatureTable>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontFeatureTable.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00007C28 File Offset: 0x00005E28
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1042898, RefRangeEnd = 1042900, XrefRangeStart = 1042859, XrefRangeEnd = 1042898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SortGlyphPairAdjustmentRecords()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontFeatureTable.NativeMethodInfoPtr_SortGlyphPairAdjustmentRecords_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00007C6C File Offset: 0x00005E6C
		// Note: this type is marked as 'beforefieldinit'.
		static FontFeatureTable()
		{
			Il2CppClassPointerStore<FontFeatureTable>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "FontFeatureTable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FontFeatureTable>.NativeClassPtr);
			FontFeatureTable.NativeFieldInfoPtr_m_GlyphPairAdjustmentRecords = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontFeatureTable>.NativeClassPtr, "m_GlyphPairAdjustmentRecords");
			FontFeatureTable.NativeFieldInfoPtr_m_GlyphPairAdjustmentRecordLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontFeatureTable>.NativeClassPtr, "m_GlyphPairAdjustmentRecordLookup");
			FontFeatureTable.NativeMethodInfoPtr_get_glyphPairAdjustmentRecords_Internal_get_List_1_GlyphPairAdjustmentRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontFeatureTable>.NativeClassPtr, 100663425);
			FontFeatureTable.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontFeatureTable>.NativeClassPtr, 100663426);
			FontFeatureTable.NativeMethodInfoPtr_SortGlyphPairAdjustmentRecords_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontFeatureTable>.NativeClassPtr, 100663427);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000233C File Offset: 0x0000053C
		public FontFeatureTable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00007D00 File Offset: 0x00005F00
		// (set) Token: 0x06000137 RID: 311 RVA: 0x00007D34 File Offset: 0x00005F34
		public unsafe List<GlyphPairAdjustmentRecord> m_GlyphPairAdjustmentRecords
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontFeatureTable.NativeFieldInfoPtr_m_GlyphPairAdjustmentRecords);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<GlyphPairAdjustmentRecord>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontFeatureTable.NativeFieldInfoPtr_m_GlyphPairAdjustmentRecords), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00007D5C File Offset: 0x00005F5C
		// (set) Token: 0x06000139 RID: 313 RVA: 0x00007D90 File Offset: 0x00005F90
		public unsafe Dictionary<uint, GlyphPairAdjustmentRecord> m_GlyphPairAdjustmentRecordLookup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontFeatureTable.NativeFieldInfoPtr_m_GlyphPairAdjustmentRecordLookup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<uint, GlyphPairAdjustmentRecord>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontFeatureTable.NativeFieldInfoPtr_m_GlyphPairAdjustmentRecordLookup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeFieldInfoPtr_m_GlyphPairAdjustmentRecords;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeFieldInfoPtr_m_GlyphPairAdjustmentRecordLookup;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeMethodInfoPtr_get_glyphPairAdjustmentRecords_Internal_get_List_1_GlyphPairAdjustmentRecord_0;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeMethodInfoPtr_SortGlyphPairAdjustmentRecords_Public_Void_0;

		// Token: 0x0200000E RID: 14
		[ObfuscatedName("UnityEngine.TextCore.Text.FontFeatureTable/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique : Object
		{
			// Token: 0x0600013B RID: 315 RVA: 0x00007DC0 File Offset: 0x00005FC0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600013C RID: 316 RVA: 0x00007E0C File Offset: 0x0000600C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1042836, XrefRangeEnd = 1042838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe uint _SortGlyphPairAdjustmentRecords_b__6_0(GlyphPairAdjustmentRecord s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref s;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique.NativeMethodInfoPtr__SortGlyphPairAdjustmentRecords_b__6_0_Internal_UInt32_GlyphPairAdjustmentRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600013D RID: 317 RVA: 0x00007E70 File Offset: 0x00006070
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1042838, XrefRangeEnd = 1042840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe uint _SortGlyphPairAdjustmentRecords_b__6_1(GlyphPairAdjustmentRecord s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref s;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique.NativeMethodInfoPtr__SortGlyphPairAdjustmentRecords_b__6_1_Internal_UInt32_GlyphPairAdjustmentRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600013E RID: 318 RVA: 0x00007ED4 File Offset: 0x000060D4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique()
			{
				Il2CppClassPointerStore<FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FontFeatureTable>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique>.NativeClassPtr);
				FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique>.NativeClassPtr, "<>9");
				FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique>.NativeClassPtr, "<>9__6_0");
				FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique>.NativeClassPtr, "<>9__6_1");
				FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique>.NativeClassPtr, 100663429);
				FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique.NativeMethodInfoPtr__SortGlyphPairAdjustmentRecords_b__6_0_Internal_UInt32_GlyphPairAdjustmentRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique>.NativeClassPtr, 100663430);
				FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique.NativeMethodInfoPtr__SortGlyphPairAdjustmentRecords_b__6_1_Internal_UInt32_GlyphPairAdjustmentRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique>.NativeClassPtr, 100663431);
			}

			// Token: 0x0600013F RID: 319 RVA: 0x0000233C File Offset: 0x0000053C
			public ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000071 RID: 113
			// (get) Token: 0x06000140 RID: 320 RVA: 0x00007F78 File Offset: 0x00006178
			// (set) Token: 0x06000141 RID: 321 RVA: 0x00007FA3 File Offset: 0x000061A3
			public unsafe static FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000072 RID: 114
			// (get) Token: 0x06000142 RID: 322 RVA: 0x00007FB8 File Offset: 0x000061B8
			// (set) Token: 0x06000143 RID: 323 RVA: 0x00007FE3 File Offset: 0x000061E3
			public unsafe static Func<GlyphPairAdjustmentRecord, uint> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<GlyphPairAdjustmentRecord, uint>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000073 RID: 115
			// (get) Token: 0x06000144 RID: 324 RVA: 0x00007FF8 File Offset: 0x000061F8
			// (set) Token: 0x06000145 RID: 325 RVA: 0x00008023 File Offset: 0x00006223
			public unsafe static Func<GlyphPairAdjustmentRecord, uint> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<GlyphPairAdjustmentRecord, uint>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FontFeatureTable.ObjectCompilerGeneratedNPrivateSealedObFu2GlUIFu2GlUIUnique.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000E2 RID: 226
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040000E3 RID: 227
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x040000E4 RID: 228
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x040000E5 RID: 229
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040000E6 RID: 230
			private static readonly IntPtr NativeMethodInfoPtr__SortGlyphPairAdjustmentRecords_b__6_0_Internal_UInt32_GlyphPairAdjustmentRecord_0;

			// Token: 0x040000E7 RID: 231
			private static readonly IntPtr NativeMethodInfoPtr__SortGlyphPairAdjustmentRecords_b__6_1_Internal_UInt32_GlyphPairAdjustmentRecord_0;
		}

		// Token: 0x0200000F RID: 15
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
