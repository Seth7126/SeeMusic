using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace TMPro
{
	// Token: 0x02000048 RID: 72
	[Serializable]
	public class KerningTable : Object
	{
		// Token: 0x06000641 RID: 1601 RVA: 0x0001D5F0 File Offset: 0x0001B7F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 910431, XrefRangeEnd = 910440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KerningTable()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KerningTable>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningTable.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x0001D63C File Offset: 0x0001B83C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 910440, XrefRangeEnd = 910460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddKerningPair()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningTable.NativeMethodInfoPtr_AddKerningPair_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x0001D680 File Offset: 0x0001B880
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 910460, XrefRangeEnd = 910475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int AddKerningPair(uint first, uint second, float offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref first;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref second;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningTable.NativeMethodInfoPtr_AddKerningPair_Public_Int32_UInt32_UInt32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x0001D708 File Offset: 0x0001B908
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 910475, XrefRangeEnd = 910490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int AddGlyphPairAdjustmentRecord(uint first, GlyphValueRecord_Legacy firstAdjustments, uint second, GlyphValueRecord_Legacy secondAdjustments)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref first;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref firstAdjustments;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref second;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref secondAdjustments;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningTable.NativeMethodInfoPtr_AddGlyphPairAdjustmentRecord_Public_Int32_UInt32_GlyphValueRecord_Legacy_UInt32_GlyphValueRecord_Legacy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x0001D7A4 File Offset: 0x0001B9A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 910490, XrefRangeEnd = 910506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveKerningPair(int left, int right)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref left;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningTable.NativeMethodInfoPtr_RemoveKerningPair_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0001D80C File Offset: 0x0001BA0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 910506, XrefRangeEnd = 910510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveKerningPair(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningTable.NativeMethodInfoPtr_RemoveKerningPair_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x0001D860 File Offset: 0x0001BA60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 910510, XrefRangeEnd = 910549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SortKerningPairs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningTable.NativeMethodInfoPtr_SortKerningPairs_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0001D8A4 File Offset: 0x0001BAA4
		// Note: this type is marked as 'beforefieldinit'.
		static KerningTable()
		{
			Il2CppClassPointerStore<KerningTable>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "KerningTable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KerningTable>.NativeClassPtr);
			KerningTable.NativeFieldInfoPtr_kerningPairs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KerningTable>.NativeClassPtr, "kerningPairs");
			KerningTable.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningTable>.NativeClassPtr, 100663881);
			KerningTable.NativeMethodInfoPtr_AddKerningPair_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningTable>.NativeClassPtr, 100663882);
			KerningTable.NativeMethodInfoPtr_AddKerningPair_Public_Int32_UInt32_UInt32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningTable>.NativeClassPtr, 100663883);
			KerningTable.NativeMethodInfoPtr_AddGlyphPairAdjustmentRecord_Public_Int32_UInt32_GlyphValueRecord_Legacy_UInt32_GlyphValueRecord_Legacy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningTable>.NativeClassPtr, 100663884);
			KerningTable.NativeMethodInfoPtr_RemoveKerningPair_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningTable>.NativeClassPtr, 100663885);
			KerningTable.NativeMethodInfoPtr_RemoveKerningPair_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningTable>.NativeClassPtr, 100663886);
			KerningTable.NativeMethodInfoPtr_SortKerningPairs_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningTable>.NativeClassPtr, 100663887);
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x00002240 File Offset: 0x00000440
		public KerningTable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x0001D974 File Offset: 0x0001BB74
		// (set) Token: 0x0600064B RID: 1611 RVA: 0x0001D9A8 File Offset: 0x0001BBA8
		public unsafe List<KerningPair> kerningPairs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningTable.NativeFieldInfoPtr_kerningPairs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<KerningPair>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningTable.NativeFieldInfoPtr_kerningPairs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000482 RID: 1154
		private static readonly IntPtr NativeFieldInfoPtr_kerningPairs;

		// Token: 0x04000483 RID: 1155
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000484 RID: 1156
		private static readonly IntPtr NativeMethodInfoPtr_AddKerningPair_Public_Void_0;

		// Token: 0x04000485 RID: 1157
		private static readonly IntPtr NativeMethodInfoPtr_AddKerningPair_Public_Int32_UInt32_UInt32_Single_0;

		// Token: 0x04000486 RID: 1158
		private static readonly IntPtr NativeMethodInfoPtr_AddGlyphPairAdjustmentRecord_Public_Int32_UInt32_GlyphValueRecord_Legacy_UInt32_GlyphValueRecord_Legacy_0;

		// Token: 0x04000487 RID: 1159
		private static readonly IntPtr NativeMethodInfoPtr_RemoveKerningPair_Public_Void_Int32_Int32_0;

		// Token: 0x04000488 RID: 1160
		private static readonly IntPtr NativeMethodInfoPtr_RemoveKerningPair_Public_Void_Int32_0;

		// Token: 0x04000489 RID: 1161
		private static readonly IntPtr NativeMethodInfoPtr_SortKerningPairs_Public_Void_0;

		// Token: 0x02000049 RID: 73
		[ObfuscatedName("TMPro.KerningTable/<>c__DisplayClass3_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe0 : Object
		{
			// Token: 0x0600064C RID: 1612 RVA: 0x0001D9D0 File Offset: 0x0001BBD0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600064D RID: 1613 RVA: 0x0001DA1C File Offset: 0x0001BC1C
			[CallerCount(0)]
			public unsafe bool _AddKerningPair_b__0(KerningPair item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe0.NativeMethodInfoPtr__AddKerningPair_b__0_Internal_Boolean_KerningPair_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600064E RID: 1614 RVA: 0x0001DA84 File Offset: 0x0001BC84
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe0()
			{
				Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<KerningTable>.NativeClassPtr, "<>c__DisplayClass3_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe0>.NativeClassPtr);
				KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe0.NativeFieldInfoPtr_first = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe0>.NativeClassPtr, "first");
				KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe0.NativeFieldInfoPtr_second = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe0>.NativeClassPtr, "second");
				KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe0>.NativeClassPtr, 100663888);
				KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe0.NativeMethodInfoPtr__AddKerningPair_b__0_Internal_Boolean_KerningPair_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe0>.NativeClassPtr, 100663889);
			}

			// Token: 0x0600064F RID: 1615 RVA: 0x00002240 File Offset: 0x00000440
			public ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700022B RID: 555
			// (get) Token: 0x06000650 RID: 1616 RVA: 0x0001DB00 File Offset: 0x0001BD00
			// (set) Token: 0x06000651 RID: 1617 RVA: 0x0001DB28 File Offset: 0x0001BD28
			public unsafe uint first
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe0.NativeFieldInfoPtr_first);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe0.NativeFieldInfoPtr_first)) = value;
				}
			}

			// Token: 0x1700022C RID: 556
			// (get) Token: 0x06000652 RID: 1618 RVA: 0x0001DB4C File Offset: 0x0001BD4C
			// (set) Token: 0x06000653 RID: 1619 RVA: 0x0001DB74 File Offset: 0x0001BD74
			public unsafe uint second
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe0.NativeFieldInfoPtr_second);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe0.NativeFieldInfoPtr_second)) = value;
				}
			}

			// Token: 0x0400048A RID: 1162
			private static readonly IntPtr NativeFieldInfoPtr_first;

			// Token: 0x0400048B RID: 1163
			private static readonly IntPtr NativeFieldInfoPtr_second;

			// Token: 0x0400048C RID: 1164
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400048D RID: 1165
			private static readonly IntPtr NativeMethodInfoPtr__AddKerningPair_b__0_Internal_Boolean_KerningPair_0;
		}

		// Token: 0x0200004A RID: 74
		[ObfuscatedName("TMPro.KerningTable/<>c__DisplayClass4_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe1 : Object
		{
			// Token: 0x06000654 RID: 1620 RVA: 0x0001DB98 File Offset: 0x0001BD98
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000655 RID: 1621 RVA: 0x0001DBE4 File Offset: 0x0001BDE4
			[CallerCount(0)]
			public unsafe bool _AddGlyphPairAdjustmentRecord_b__0(KerningPair item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe1.NativeMethodInfoPtr__AddGlyphPairAdjustmentRecord_b__0_Internal_Boolean_KerningPair_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000656 RID: 1622 RVA: 0x0001DC4C File Offset: 0x0001BE4C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe1()
			{
				Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<KerningTable>.NativeClassPtr, "<>c__DisplayClass4_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe1>.NativeClassPtr);
				KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe1.NativeFieldInfoPtr_first = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe1>.NativeClassPtr, "first");
				KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe1.NativeFieldInfoPtr_second = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe1>.NativeClassPtr, "second");
				KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe1>.NativeClassPtr, 100663890);
				KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe1.NativeMethodInfoPtr__AddGlyphPairAdjustmentRecord_b__0_Internal_Boolean_KerningPair_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe1>.NativeClassPtr, 100663891);
			}

			// Token: 0x06000657 RID: 1623 RVA: 0x00002240 File Offset: 0x00000440
			public ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700022D RID: 557
			// (get) Token: 0x06000658 RID: 1624 RVA: 0x0001DCC8 File Offset: 0x0001BEC8
			// (set) Token: 0x06000659 RID: 1625 RVA: 0x0001DCF0 File Offset: 0x0001BEF0
			public unsafe uint first
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe1.NativeFieldInfoPtr_first);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe1.NativeFieldInfoPtr_first)) = value;
				}
			}

			// Token: 0x1700022E RID: 558
			// (get) Token: 0x0600065A RID: 1626 RVA: 0x0001DD14 File Offset: 0x0001BF14
			// (set) Token: 0x0600065B RID: 1627 RVA: 0x0001DD3C File Offset: 0x0001BF3C
			public unsafe uint second
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe1.NativeFieldInfoPtr_second);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningTable.ObjectCompilerGeneratedNPrivateSealedUIfiseUIVoBoitKe1.NativeFieldInfoPtr_second)) = value;
				}
			}

			// Token: 0x0400048E RID: 1166
			private static readonly IntPtr NativeFieldInfoPtr_first;

			// Token: 0x0400048F RID: 1167
			private static readonly IntPtr NativeFieldInfoPtr_second;

			// Token: 0x04000490 RID: 1168
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000491 RID: 1169
			private static readonly IntPtr NativeMethodInfoPtr__AddGlyphPairAdjustmentRecord_b__0_Internal_Boolean_KerningPair_0;
		}

		// Token: 0x0200004B RID: 75
		[ObfuscatedName("TMPro.KerningTable/<>c__DisplayClass5_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedInleriInUnique : Object
		{
			// Token: 0x0600065C RID: 1628 RVA: 0x0001DD60 File Offset: 0x0001BF60
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedInleriInUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedInleriInUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningTable.ObjectCompilerGeneratedNPrivateSealedInleriInUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600065D RID: 1629 RVA: 0x0001DDAC File Offset: 0x0001BFAC
			[CallerCount(0)]
			public unsafe bool _RemoveKerningPair_b__0(KerningPair item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningTable.ObjectCompilerGeneratedNPrivateSealedInleriInUnique.NativeMethodInfoPtr__RemoveKerningPair_b__0_Internal_Boolean_KerningPair_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600065E RID: 1630 RVA: 0x0001DE14 File Offset: 0x0001C014
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedInleriInUnique()
			{
				Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedInleriInUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<KerningTable>.NativeClassPtr, "<>c__DisplayClass5_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedInleriInUnique>.NativeClassPtr);
				KerningTable.ObjectCompilerGeneratedNPrivateSealedInleriInUnique.NativeFieldInfoPtr_left = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedInleriInUnique>.NativeClassPtr, "left");
				KerningTable.ObjectCompilerGeneratedNPrivateSealedInleriInUnique.NativeFieldInfoPtr_right = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedInleriInUnique>.NativeClassPtr, "right");
				KerningTable.ObjectCompilerGeneratedNPrivateSealedInleriInUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedInleriInUnique>.NativeClassPtr, 100663892);
				KerningTable.ObjectCompilerGeneratedNPrivateSealedInleriInUnique.NativeMethodInfoPtr__RemoveKerningPair_b__0_Internal_Boolean_KerningPair_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedInleriInUnique>.NativeClassPtr, 100663893);
			}

			// Token: 0x0600065F RID: 1631 RVA: 0x00002240 File Offset: 0x00000440
			public ObjectCompilerGeneratedNPrivateSealedInleriInUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700022F RID: 559
			// (get) Token: 0x06000660 RID: 1632 RVA: 0x0001DE90 File Offset: 0x0001C090
			// (set) Token: 0x06000661 RID: 1633 RVA: 0x0001DEB8 File Offset: 0x0001C0B8
			public unsafe int left
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningTable.ObjectCompilerGeneratedNPrivateSealedInleriInUnique.NativeFieldInfoPtr_left);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningTable.ObjectCompilerGeneratedNPrivateSealedInleriInUnique.NativeFieldInfoPtr_left)) = value;
				}
			}

			// Token: 0x17000230 RID: 560
			// (get) Token: 0x06000662 RID: 1634 RVA: 0x0001DEDC File Offset: 0x0001C0DC
			// (set) Token: 0x06000663 RID: 1635 RVA: 0x0001DF04 File Offset: 0x0001C104
			public unsafe int right
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningTable.ObjectCompilerGeneratedNPrivateSealedInleriInUnique.NativeFieldInfoPtr_right);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningTable.ObjectCompilerGeneratedNPrivateSealedInleriInUnique.NativeFieldInfoPtr_right)) = value;
				}
			}

			// Token: 0x04000492 RID: 1170
			private static readonly IntPtr NativeFieldInfoPtr_left;

			// Token: 0x04000493 RID: 1171
			private static readonly IntPtr NativeFieldInfoPtr_right;

			// Token: 0x04000494 RID: 1172
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000495 RID: 1173
			private static readonly IntPtr NativeMethodInfoPtr__RemoveKerningPair_b__0_Internal_Boolean_KerningPair_0;
		}

		// Token: 0x0200004C RID: 76
		[ObfuscatedName("TMPro.KerningTable/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique : Object
		{
			// Token: 0x06000664 RID: 1636 RVA: 0x0001DF28 File Offset: 0x0001C128
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000665 RID: 1637 RVA: 0x0001DF74 File Offset: 0x0001C174
			[CallerCount(0)]
			public unsafe uint _SortKerningPairs_b__7_0(KerningPair s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique.NativeMethodInfoPtr__SortKerningPairs_b__7_0_Internal_UInt32_KerningPair_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000666 RID: 1638 RVA: 0x0001DFDC File Offset: 0x0001C1DC
			[CallerCount(0)]
			public unsafe uint _SortKerningPairs_b__7_1(KerningPair s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique.NativeMethodInfoPtr__SortKerningPairs_b__7_1_Internal_UInt32_KerningPair_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000667 RID: 1639 RVA: 0x0001E044 File Offset: 0x0001C244
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique()
			{
				Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<KerningTable>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique>.NativeClassPtr);
				KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique>.NativeClassPtr, "<>9");
				KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique>.NativeClassPtr, "<>9__7_0");
				KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique>.NativeClassPtr, "<>9__7_1");
				KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique>.NativeClassPtr, 100663895);
				KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique.NativeMethodInfoPtr__SortKerningPairs_b__7_0_Internal_UInt32_KerningPair_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique>.NativeClassPtr, 100663896);
				KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique.NativeMethodInfoPtr__SortKerningPairs_b__7_1_Internal_UInt32_KerningPair_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique>.NativeClassPtr, 100663897);
			}

			// Token: 0x06000668 RID: 1640 RVA: 0x00002240 File Offset: 0x00000440
			public ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000231 RID: 561
			// (get) Token: 0x06000669 RID: 1641 RVA: 0x0001E0E8 File Offset: 0x0001C2E8
			// (set) Token: 0x0600066A RID: 1642 RVA: 0x0001E113 File Offset: 0x0001C313
			public unsafe static KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000232 RID: 562
			// (get) Token: 0x0600066B RID: 1643 RVA: 0x0001E128 File Offset: 0x0001C328
			// (set) Token: 0x0600066C RID: 1644 RVA: 0x0001E153 File Offset: 0x0001C353
			public unsafe static Func<KerningPair, uint> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KerningPair, uint>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000233 RID: 563
			// (get) Token: 0x0600066D RID: 1645 RVA: 0x0001E168 File Offset: 0x0001C368
			// (set) Token: 0x0600066E RID: 1646 RVA: 0x0001E193 File Offset: 0x0001C393
			public unsafe static Func<KerningPair, uint> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KerningPair, uint>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(KerningTable.ObjectCompilerGeneratedNPrivateSealedObFu2KeUIFu2KeUIUnique.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000496 RID: 1174
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000497 RID: 1175
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x04000498 RID: 1176
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x04000499 RID: 1177
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400049A RID: 1178
			private static readonly IntPtr NativeMethodInfoPtr__SortKerningPairs_b__7_0_Internal_UInt32_KerningPair_0;

			// Token: 0x0400049B RID: 1179
			private static readonly IntPtr NativeMethodInfoPtr__SortKerningPairs_b__7_1_Internal_UInt32_KerningPair_0;
		}
	}
}
