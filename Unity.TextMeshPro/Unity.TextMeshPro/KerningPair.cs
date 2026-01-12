using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace TMPro
{
	// Token: 0x02000047 RID: 71
	[Serializable]
	public class KerningPair : Object
	{
		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x0001CE6C File Offset: 0x0001B06C
		// (set) Token: 0x06000627 RID: 1575 RVA: 0x0001CEBC File Offset: 0x0001B0BC
		public unsafe uint firstGlyph
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningPair.NativeMethodInfoPtr_get_firstGlyph_Public_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningPair.NativeMethodInfoPtr_set_firstGlyph_Public_set_Void_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x0001CF10 File Offset: 0x0001B110
		public unsafe GlyphValueRecord_Legacy firstGlyphAdjustments
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningPair.NativeMethodInfoPtr_get_firstGlyphAdjustments_Public_get_GlyphValueRecord_Legacy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x0001CF60 File Offset: 0x0001B160
		// (set) Token: 0x0600062A RID: 1578 RVA: 0x0001CFB0 File Offset: 0x0001B1B0
		public unsafe uint secondGlyph
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningPair.NativeMethodInfoPtr_get_secondGlyph_Public_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningPair.NativeMethodInfoPtr_set_secondGlyph_Public_set_Void_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x0001D004 File Offset: 0x0001B204
		public unsafe GlyphValueRecord_Legacy secondGlyphAdjustments
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningPair.NativeMethodInfoPtr_get_secondGlyphAdjustments_Public_get_GlyphValueRecord_Legacy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x0001D054 File Offset: 0x0001B254
		public unsafe bool ignoreSpacingAdjustments
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningPair.NativeMethodInfoPtr_get_ignoreSpacingAdjustments_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0001D0A4 File Offset: 0x0001B2A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 910428, XrefRangeEnd = 910429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KerningPair()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KerningPair>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningPair.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0001D0F0 File Offset: 0x0001B2F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 910429, XrefRangeEnd = 910430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KerningPair(uint left, uint right, float offset)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KerningPair>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref left;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningPair.NativeMethodInfoPtr__ctor_Public_Void_UInt32_UInt32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x0001D174 File Offset: 0x0001B374
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 910430, XrefRangeEnd = 910431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KerningPair(uint firstGlyph, GlyphValueRecord_Legacy firstGlyphAdjustments, uint secondGlyph, GlyphValueRecord_Legacy secondGlyphAdjustments)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KerningPair>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref firstGlyph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref firstGlyphAdjustments;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref secondGlyph;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref secondGlyphAdjustments;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningPair.NativeMethodInfoPtr__ctor_Public_Void_UInt32_GlyphValueRecord_Legacy_UInt32_GlyphValueRecord_Legacy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x0001D20C File Offset: 0x0001B40C
		[CallerCount(0)]
		public unsafe void ConvertLegacyKerningData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KerningPair.NativeMethodInfoPtr_ConvertLegacyKerningData_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x0001D250 File Offset: 0x0001B450
		// Note: this type is marked as 'beforefieldinit'.
		static KerningPair()
		{
			Il2CppClassPointerStore<KerningPair>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "KerningPair");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KerningPair>.NativeClassPtr);
			KerningPair.NativeFieldInfoPtr_m_FirstGlyph = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KerningPair>.NativeClassPtr, "m_FirstGlyph");
			KerningPair.NativeFieldInfoPtr_m_FirstGlyphAdjustments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KerningPair>.NativeClassPtr, "m_FirstGlyphAdjustments");
			KerningPair.NativeFieldInfoPtr_m_SecondGlyph = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KerningPair>.NativeClassPtr, "m_SecondGlyph");
			KerningPair.NativeFieldInfoPtr_m_SecondGlyphAdjustments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KerningPair>.NativeClassPtr, "m_SecondGlyphAdjustments");
			KerningPair.NativeFieldInfoPtr_xOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KerningPair>.NativeClassPtr, "xOffset");
			KerningPair.NativeFieldInfoPtr_empty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KerningPair>.NativeClassPtr, "empty");
			KerningPair.NativeFieldInfoPtr_m_IgnoreSpacingAdjustments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KerningPair>.NativeClassPtr, "m_IgnoreSpacingAdjustments");
			KerningPair.NativeMethodInfoPtr_get_firstGlyph_Public_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningPair>.NativeClassPtr, 100663869);
			KerningPair.NativeMethodInfoPtr_set_firstGlyph_Public_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningPair>.NativeClassPtr, 100663870);
			KerningPair.NativeMethodInfoPtr_get_firstGlyphAdjustments_Public_get_GlyphValueRecord_Legacy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningPair>.NativeClassPtr, 100663871);
			KerningPair.NativeMethodInfoPtr_get_secondGlyph_Public_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningPair>.NativeClassPtr, 100663872);
			KerningPair.NativeMethodInfoPtr_set_secondGlyph_Public_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningPair>.NativeClassPtr, 100663873);
			KerningPair.NativeMethodInfoPtr_get_secondGlyphAdjustments_Public_get_GlyphValueRecord_Legacy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningPair>.NativeClassPtr, 100663874);
			KerningPair.NativeMethodInfoPtr_get_ignoreSpacingAdjustments_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningPair>.NativeClassPtr, 100663875);
			KerningPair.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningPair>.NativeClassPtr, 100663876);
			KerningPair.NativeMethodInfoPtr__ctor_Public_Void_UInt32_UInt32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningPair>.NativeClassPtr, 100663877);
			KerningPair.NativeMethodInfoPtr__ctor_Public_Void_UInt32_GlyphValueRecord_Legacy_UInt32_GlyphValueRecord_Legacy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningPair>.NativeClassPtr, 100663878);
			KerningPair.NativeMethodInfoPtr_ConvertLegacyKerningData_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KerningPair>.NativeClassPtr, 100663879);
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x00002240 File Offset: 0x00000440
		public KerningPair(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0001D3E8 File Offset: 0x0001B5E8
		// (set) Token: 0x06000634 RID: 1588 RVA: 0x0001D410 File Offset: 0x0001B610
		public unsafe uint m_FirstGlyph
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningPair.NativeFieldInfoPtr_m_FirstGlyph);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningPair.NativeFieldInfoPtr_m_FirstGlyph)) = value;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x0001D434 File Offset: 0x0001B634
		// (set) Token: 0x06000636 RID: 1590 RVA: 0x0001D45C File Offset: 0x0001B65C
		public unsafe GlyphValueRecord_Legacy m_FirstGlyphAdjustments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningPair.NativeFieldInfoPtr_m_FirstGlyphAdjustments);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningPair.NativeFieldInfoPtr_m_FirstGlyphAdjustments)) = value;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x0001D480 File Offset: 0x0001B680
		// (set) Token: 0x06000638 RID: 1592 RVA: 0x0001D4A8 File Offset: 0x0001B6A8
		public unsafe uint m_SecondGlyph
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningPair.NativeFieldInfoPtr_m_SecondGlyph);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningPair.NativeFieldInfoPtr_m_SecondGlyph)) = value;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x0001D4CC File Offset: 0x0001B6CC
		// (set) Token: 0x0600063A RID: 1594 RVA: 0x0001D4F4 File Offset: 0x0001B6F4
		public unsafe GlyphValueRecord_Legacy m_SecondGlyphAdjustments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningPair.NativeFieldInfoPtr_m_SecondGlyphAdjustments);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningPair.NativeFieldInfoPtr_m_SecondGlyphAdjustments)) = value;
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x0001D518 File Offset: 0x0001B718
		// (set) Token: 0x0600063C RID: 1596 RVA: 0x0001D540 File Offset: 0x0001B740
		public unsafe float xOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningPair.NativeFieldInfoPtr_xOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningPair.NativeFieldInfoPtr_xOffset)) = value;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x0001D564 File Offset: 0x0001B764
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x0001D58F File Offset: 0x0001B78F
		public unsafe static KerningPair empty
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(KerningPair.NativeFieldInfoPtr_empty, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<KerningPair>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(KerningPair.NativeFieldInfoPtr_empty, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x0001D5A4 File Offset: 0x0001B7A4
		// (set) Token: 0x06000640 RID: 1600 RVA: 0x0001D5CC File Offset: 0x0001B7CC
		public unsafe bool m_IgnoreSpacingAdjustments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningPair.NativeFieldInfoPtr_m_IgnoreSpacingAdjustments);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KerningPair.NativeFieldInfoPtr_m_IgnoreSpacingAdjustments)) = value;
			}
		}

		// Token: 0x04000470 RID: 1136
		private static readonly IntPtr NativeFieldInfoPtr_m_FirstGlyph;

		// Token: 0x04000471 RID: 1137
		private static readonly IntPtr NativeFieldInfoPtr_m_FirstGlyphAdjustments;

		// Token: 0x04000472 RID: 1138
		private static readonly IntPtr NativeFieldInfoPtr_m_SecondGlyph;

		// Token: 0x04000473 RID: 1139
		private static readonly IntPtr NativeFieldInfoPtr_m_SecondGlyphAdjustments;

		// Token: 0x04000474 RID: 1140
		private static readonly IntPtr NativeFieldInfoPtr_xOffset;

		// Token: 0x04000475 RID: 1141
		private static readonly IntPtr NativeFieldInfoPtr_empty;

		// Token: 0x04000476 RID: 1142
		private static readonly IntPtr NativeFieldInfoPtr_m_IgnoreSpacingAdjustments;

		// Token: 0x04000477 RID: 1143
		private static readonly IntPtr NativeMethodInfoPtr_get_firstGlyph_Public_get_UInt32_0;

		// Token: 0x04000478 RID: 1144
		private static readonly IntPtr NativeMethodInfoPtr_set_firstGlyph_Public_set_Void_UInt32_0;

		// Token: 0x04000479 RID: 1145
		private static readonly IntPtr NativeMethodInfoPtr_get_firstGlyphAdjustments_Public_get_GlyphValueRecord_Legacy_0;

		// Token: 0x0400047A RID: 1146
		private static readonly IntPtr NativeMethodInfoPtr_get_secondGlyph_Public_get_UInt32_0;

		// Token: 0x0400047B RID: 1147
		private static readonly IntPtr NativeMethodInfoPtr_set_secondGlyph_Public_set_Void_UInt32_0;

		// Token: 0x0400047C RID: 1148
		private static readonly IntPtr NativeMethodInfoPtr_get_secondGlyphAdjustments_Public_get_GlyphValueRecord_Legacy_0;

		// Token: 0x0400047D RID: 1149
		private static readonly IntPtr NativeMethodInfoPtr_get_ignoreSpacingAdjustments_Public_get_Boolean_0;

		// Token: 0x0400047E RID: 1150
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400047F RID: 1151
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UInt32_UInt32_Single_0;

		// Token: 0x04000480 RID: 1152
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UInt32_GlyphValueRecord_Legacy_UInt32_GlyphValueRecord_Legacy_0;

		// Token: 0x04000481 RID: 1153
		private static readonly IntPtr NativeMethodInfoPtr_ConvertLegacyKerningData_Internal_Void_0;
	}
}
