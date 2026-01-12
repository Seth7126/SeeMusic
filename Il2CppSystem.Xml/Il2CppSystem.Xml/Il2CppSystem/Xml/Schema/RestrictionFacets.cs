using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200017A RID: 378
	public class RestrictionFacets : Object
	{
		// Token: 0x06001CFC RID: 7420 RVA: 0x0009FF24 File Offset: 0x0009E124
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RestrictionFacets()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RestrictionFacets>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RestrictionFacets.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CFD RID: 7421 RVA: 0x0009FF70 File Offset: 0x0009E170
		// Note: this type is marked as 'beforefieldinit'.
		static RestrictionFacets()
		{
			Il2CppClassPointerStore<RestrictionFacets>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "RestrictionFacets");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RestrictionFacets>.NativeClassPtr);
			RestrictionFacets.NativeFieldInfoPtr_Length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RestrictionFacets>.NativeClassPtr, "Length");
			RestrictionFacets.NativeFieldInfoPtr_MinLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RestrictionFacets>.NativeClassPtr, "MinLength");
			RestrictionFacets.NativeFieldInfoPtr_MaxLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RestrictionFacets>.NativeClassPtr, "MaxLength");
			RestrictionFacets.NativeFieldInfoPtr_Patterns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RestrictionFacets>.NativeClassPtr, "Patterns");
			RestrictionFacets.NativeFieldInfoPtr_Enumeration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RestrictionFacets>.NativeClassPtr, "Enumeration");
			RestrictionFacets.NativeFieldInfoPtr_WhiteSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RestrictionFacets>.NativeClassPtr, "WhiteSpace");
			RestrictionFacets.NativeFieldInfoPtr_MaxInclusive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RestrictionFacets>.NativeClassPtr, "MaxInclusive");
			RestrictionFacets.NativeFieldInfoPtr_MaxExclusive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RestrictionFacets>.NativeClassPtr, "MaxExclusive");
			RestrictionFacets.NativeFieldInfoPtr_MinInclusive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RestrictionFacets>.NativeClassPtr, "MinInclusive");
			RestrictionFacets.NativeFieldInfoPtr_MinExclusive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RestrictionFacets>.NativeClassPtr, "MinExclusive");
			RestrictionFacets.NativeFieldInfoPtr_TotalDigits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RestrictionFacets>.NativeClassPtr, "TotalDigits");
			RestrictionFacets.NativeFieldInfoPtr_FractionDigits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RestrictionFacets>.NativeClassPtr, "FractionDigits");
			RestrictionFacets.NativeFieldInfoPtr_Flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RestrictionFacets>.NativeClassPtr, "Flags");
			RestrictionFacets.NativeFieldInfoPtr_FixedFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RestrictionFacets>.NativeClassPtr, "FixedFlags");
			RestrictionFacets.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RestrictionFacets>.NativeClassPtr, 100667300);
		}

		// Token: 0x06001CFE RID: 7422 RVA: 0x000021EC File Offset: 0x000003EC
		public RestrictionFacets(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x06001CFF RID: 7423 RVA: 0x000A00CC File Offset: 0x0009E2CC
		// (set) Token: 0x06001D00 RID: 7424 RVA: 0x000A00F4 File Offset: 0x0009E2F4
		public unsafe int Length
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_Length);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_Length)) = value;
			}
		}

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x06001D01 RID: 7425 RVA: 0x000A0118 File Offset: 0x0009E318
		// (set) Token: 0x06001D02 RID: 7426 RVA: 0x000A0140 File Offset: 0x0009E340
		public unsafe int MinLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_MinLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_MinLength)) = value;
			}
		}

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x06001D03 RID: 7427 RVA: 0x000A0164 File Offset: 0x0009E364
		// (set) Token: 0x06001D04 RID: 7428 RVA: 0x000A018C File Offset: 0x0009E38C
		public unsafe int MaxLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_MaxLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_MaxLength)) = value;
			}
		}

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x06001D05 RID: 7429 RVA: 0x000A01B0 File Offset: 0x0009E3B0
		// (set) Token: 0x06001D06 RID: 7430 RVA: 0x000A01E4 File Offset: 0x0009E3E4
		public unsafe ArrayList Patterns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_Patterns);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_Patterns), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06001D07 RID: 7431 RVA: 0x000A020C File Offset: 0x0009E40C
		// (set) Token: 0x06001D08 RID: 7432 RVA: 0x000A0240 File Offset: 0x0009E440
		public unsafe ArrayList Enumeration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_Enumeration);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_Enumeration), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06001D09 RID: 7433 RVA: 0x000A0268 File Offset: 0x0009E468
		// (set) Token: 0x06001D0A RID: 7434 RVA: 0x000A0290 File Offset: 0x0009E490
		public unsafe XmlSchemaWhiteSpace WhiteSpace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_WhiteSpace);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_WhiteSpace)) = value;
			}
		}

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06001D0B RID: 7435 RVA: 0x000A02B4 File Offset: 0x0009E4B4
		// (set) Token: 0x06001D0C RID: 7436 RVA: 0x000A02E8 File Offset: 0x0009E4E8
		public unsafe Object MaxInclusive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_MaxInclusive);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_MaxInclusive), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06001D0D RID: 7437 RVA: 0x000A0310 File Offset: 0x0009E510
		// (set) Token: 0x06001D0E RID: 7438 RVA: 0x000A0344 File Offset: 0x0009E544
		public unsafe Object MaxExclusive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_MaxExclusive);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_MaxExclusive), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06001D0F RID: 7439 RVA: 0x000A036C File Offset: 0x0009E56C
		// (set) Token: 0x06001D10 RID: 7440 RVA: 0x000A03A0 File Offset: 0x0009E5A0
		public unsafe Object MinInclusive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_MinInclusive);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_MinInclusive), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x06001D11 RID: 7441 RVA: 0x000A03C8 File Offset: 0x0009E5C8
		// (set) Token: 0x06001D12 RID: 7442 RVA: 0x000A03FC File Offset: 0x0009E5FC
		public unsafe Object MinExclusive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_MinExclusive);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_MinExclusive), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x06001D13 RID: 7443 RVA: 0x000A0424 File Offset: 0x0009E624
		// (set) Token: 0x06001D14 RID: 7444 RVA: 0x000A044C File Offset: 0x0009E64C
		public unsafe int TotalDigits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_TotalDigits);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_TotalDigits)) = value;
			}
		}

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x06001D15 RID: 7445 RVA: 0x000A0470 File Offset: 0x0009E670
		// (set) Token: 0x06001D16 RID: 7446 RVA: 0x000A0498 File Offset: 0x0009E698
		public unsafe int FractionDigits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_FractionDigits);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_FractionDigits)) = value;
			}
		}

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x06001D17 RID: 7447 RVA: 0x000A04BC File Offset: 0x0009E6BC
		// (set) Token: 0x06001D18 RID: 7448 RVA: 0x000A04E4 File Offset: 0x0009E6E4
		public unsafe RestrictionFlags Flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_Flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_Flags)) = value;
			}
		}

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06001D19 RID: 7449 RVA: 0x000A0508 File Offset: 0x0009E708
		// (set) Token: 0x06001D1A RID: 7450 RVA: 0x000A0530 File Offset: 0x0009E730
		public unsafe RestrictionFlags FixedFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_FixedFlags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictionFacets.NativeFieldInfoPtr_FixedFlags)) = value;
			}
		}

		// Token: 0x0400173F RID: 5951
		private static readonly IntPtr NativeFieldInfoPtr_Length;

		// Token: 0x04001740 RID: 5952
		private static readonly IntPtr NativeFieldInfoPtr_MinLength;

		// Token: 0x04001741 RID: 5953
		private static readonly IntPtr NativeFieldInfoPtr_MaxLength;

		// Token: 0x04001742 RID: 5954
		private static readonly IntPtr NativeFieldInfoPtr_Patterns;

		// Token: 0x04001743 RID: 5955
		private static readonly IntPtr NativeFieldInfoPtr_Enumeration;

		// Token: 0x04001744 RID: 5956
		private static readonly IntPtr NativeFieldInfoPtr_WhiteSpace;

		// Token: 0x04001745 RID: 5957
		private static readonly IntPtr NativeFieldInfoPtr_MaxInclusive;

		// Token: 0x04001746 RID: 5958
		private static readonly IntPtr NativeFieldInfoPtr_MaxExclusive;

		// Token: 0x04001747 RID: 5959
		private static readonly IntPtr NativeFieldInfoPtr_MinInclusive;

		// Token: 0x04001748 RID: 5960
		private static readonly IntPtr NativeFieldInfoPtr_MinExclusive;

		// Token: 0x04001749 RID: 5961
		private static readonly IntPtr NativeFieldInfoPtr_TotalDigits;

		// Token: 0x0400174A RID: 5962
		private static readonly IntPtr NativeFieldInfoPtr_FractionDigits;

		// Token: 0x0400174B RID: 5963
		private static readonly IntPtr NativeFieldInfoPtr_Flags;

		// Token: 0x0400174C RID: 5964
		private static readonly IntPtr NativeFieldInfoPtr_FixedFlags;

		// Token: 0x0400174D RID: 5965
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
