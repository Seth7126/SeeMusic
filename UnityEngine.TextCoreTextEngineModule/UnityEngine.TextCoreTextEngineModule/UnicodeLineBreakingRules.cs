using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000042 RID: 66
	[Serializable]
	public class UnicodeLineBreakingRules : Object
	{
		// Token: 0x17000261 RID: 609
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x0001A6A4 File Offset: 0x000188A4
		// (set) Token: 0x06000627 RID: 1575 RVA: 0x0001AB8C File Offset: 0x00018D8C
		public unsafe HashSet<uint> leadingCharactersLookup
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1047645, RefRangeEnd = 1047647, XrefRangeStart = 1047636, XrefRangeEnd = 1047645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnicodeLineBreakingRules.NativeMethodInfoPtr_get_leadingCharactersLookup_Internal_get_HashSet_1_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HashSet<uint>>(intPtr3) : null;
			}
			set
			{
				UnicodeLineBreakingRules.s_LeadingCharactersLookup = value;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x0001A6FC File Offset: 0x000188FC
		// (set) Token: 0x06000628 RID: 1576 RVA: 0x0001AB94 File Offset: 0x00018D94
		public unsafe HashSet<uint> followingCharactersLookup
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1047656, RefRangeEnd = 1047658, XrefRangeStart = 1047647, XrefRangeEnd = 1047656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnicodeLineBreakingRules.NativeMethodInfoPtr_get_followingCharactersLookup_Internal_get_HashSet_1_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HashSet<uint>>(intPtr3) : null;
			}
			set
			{
				UnicodeLineBreakingRules.s_FollowingCharactersLookup = value;
			}
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x0001A754 File Offset: 0x00018954
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1047731, RefRangeEnd = 1047734, XrefRangeStart = 1047658, XrefRangeEnd = 1047731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadLineBreakingRules()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnicodeLineBreakingRules.NativeMethodInfoPtr_LoadLineBreakingRules_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x0001A788 File Offset: 0x00018988
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1047746, RefRangeEnd = 1047748, XrefRangeStart = 1047734, XrefRangeEnd = 1047746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static HashSet<uint> GetCharacters(TextAsset file)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(file);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnicodeLineBreakingRules.NativeMethodInfoPtr_GetCharacters_Private_Static_HashSet_1_UInt32_TextAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HashSet<uint>>(intPtr3) : null;
			}
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x0001A7E8 File Offset: 0x000189E8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnicodeLineBreakingRules()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnicodeLineBreakingRules>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnicodeLineBreakingRules.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x0001A834 File Offset: 0x00018A34
		// Note: this type is marked as 'beforefieldinit'.
		static UnicodeLineBreakingRules()
		{
			Il2CppClassPointerStore<UnicodeLineBreakingRules>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "UnicodeLineBreakingRules");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnicodeLineBreakingRules>.NativeClassPtr);
			UnicodeLineBreakingRules.NativeFieldInfoPtr_s_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnicodeLineBreakingRules>.NativeClassPtr, "s_Instance");
			UnicodeLineBreakingRules.NativeFieldInfoPtr_m_UnicodeLineBreakingRules = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnicodeLineBreakingRules>.NativeClassPtr, "m_UnicodeLineBreakingRules");
			UnicodeLineBreakingRules.NativeFieldInfoPtr_m_LeadingCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnicodeLineBreakingRules>.NativeClassPtr, "m_LeadingCharacters");
			UnicodeLineBreakingRules.NativeFieldInfoPtr_m_FollowingCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnicodeLineBreakingRules>.NativeClassPtr, "m_FollowingCharacters");
			UnicodeLineBreakingRules.NativeFieldInfoPtr_m_UseModernHangulLineBreakingRules = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnicodeLineBreakingRules>.NativeClassPtr, "m_UseModernHangulLineBreakingRules");
			UnicodeLineBreakingRules.NativeFieldInfoPtr_s_LeadingCharactersLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnicodeLineBreakingRules>.NativeClassPtr, "s_LeadingCharactersLookup");
			UnicodeLineBreakingRules.NativeFieldInfoPtr_s_FollowingCharactersLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnicodeLineBreakingRules>.NativeClassPtr, "s_FollowingCharactersLookup");
			UnicodeLineBreakingRules.NativeMethodInfoPtr_get_leadingCharactersLookup_Internal_get_HashSet_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnicodeLineBreakingRules>.NativeClassPtr, 100663661);
			UnicodeLineBreakingRules.NativeMethodInfoPtr_get_followingCharactersLookup_Internal_get_HashSet_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnicodeLineBreakingRules>.NativeClassPtr, 100663662);
			UnicodeLineBreakingRules.NativeMethodInfoPtr_LoadLineBreakingRules_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnicodeLineBreakingRules>.NativeClassPtr, 100663663);
			UnicodeLineBreakingRules.NativeMethodInfoPtr_GetCharacters_Private_Static_HashSet_1_UInt32_TextAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnicodeLineBreakingRules>.NativeClassPtr, 100663664);
			UnicodeLineBreakingRules.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnicodeLineBreakingRules>.NativeClassPtr, 100663665);
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x0000233C File Offset: 0x0000053C
		public UnicodeLineBreakingRules(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x0001A954 File Offset: 0x00018B54
		// (set) Token: 0x06000617 RID: 1559 RVA: 0x0001A97F File Offset: 0x00018B7F
		public unsafe static UnicodeLineBreakingRules s_Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UnicodeLineBreakingRules.NativeFieldInfoPtr_s_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnicodeLineBreakingRules>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UnicodeLineBreakingRules.NativeFieldInfoPtr_s_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x0001A994 File Offset: 0x00018B94
		// (set) Token: 0x06000619 RID: 1561 RVA: 0x0001A9C8 File Offset: 0x00018BC8
		public unsafe TextAsset m_UnicodeLineBreakingRules
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnicodeLineBreakingRules.NativeFieldInfoPtr_m_UnicodeLineBreakingRules);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnicodeLineBreakingRules.NativeFieldInfoPtr_m_UnicodeLineBreakingRules), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x0001A9F0 File Offset: 0x00018BF0
		// (set) Token: 0x0600061B RID: 1563 RVA: 0x0001AA24 File Offset: 0x00018C24
		public unsafe TextAsset m_LeadingCharacters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnicodeLineBreakingRules.NativeFieldInfoPtr_m_LeadingCharacters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnicodeLineBreakingRules.NativeFieldInfoPtr_m_LeadingCharacters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x0001AA4C File Offset: 0x00018C4C
		// (set) Token: 0x0600061D RID: 1565 RVA: 0x0001AA80 File Offset: 0x00018C80
		public unsafe TextAsset m_FollowingCharacters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnicodeLineBreakingRules.NativeFieldInfoPtr_m_FollowingCharacters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnicodeLineBreakingRules.NativeFieldInfoPtr_m_FollowingCharacters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x0600061E RID: 1566 RVA: 0x0001AAA8 File Offset: 0x00018CA8
		// (set) Token: 0x0600061F RID: 1567 RVA: 0x0001AAD0 File Offset: 0x00018CD0
		public unsafe bool m_UseModernHangulLineBreakingRules
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnicodeLineBreakingRules.NativeFieldInfoPtr_m_UseModernHangulLineBreakingRules);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnicodeLineBreakingRules.NativeFieldInfoPtr_m_UseModernHangulLineBreakingRules)) = value;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x0001AAF4 File Offset: 0x00018CF4
		// (set) Token: 0x06000621 RID: 1569 RVA: 0x0001AB1F File Offset: 0x00018D1F
		public unsafe static HashSet<uint> s_LeadingCharactersLookup
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UnicodeLineBreakingRules.NativeFieldInfoPtr_s_LeadingCharactersLookup, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UnicodeLineBreakingRules.NativeFieldInfoPtr_s_LeadingCharactersLookup, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x0001AB34 File Offset: 0x00018D34
		// (set) Token: 0x06000623 RID: 1571 RVA: 0x0001AB5F File Offset: 0x00018D5F
		public unsafe static HashSet<uint> s_FollowingCharactersLookup
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UnicodeLineBreakingRules.NativeFieldInfoPtr_s_FollowingCharactersLookup, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UnicodeLineBreakingRules.NativeFieldInfoPtr_s_FollowingCharactersLookup, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x0001AB74 File Offset: 0x00018D74
		public TextAsset lineBreakingRules
		{
			get
			{
				return this.m_UnicodeLineBreakingRules;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x0001AB7C File Offset: 0x00018D7C
		public TextAsset leadingCharacters
		{
			get
			{
				return this.m_LeadingCharacters;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x0001AB84 File Offset: 0x00018D84
		public TextAsset followingCharacters
		{
			get
			{
				return this.m_FollowingCharacters;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x0001AB9C File Offset: 0x00018D9C
		// (set) Token: 0x0600062A RID: 1578 RVA: 0x0001ABA4 File Offset: 0x00018DA4
		public bool useModernHangulLineBreakingRules
		{
			get
			{
				return this.m_UseModernHangulLineBreakingRules;
			}
			set
			{
				this.m_UseModernHangulLineBreakingRules = value;
			}
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00008605 File Offset: 0x00006805
		public static void LoadLineBreakingRules(TextAsset leadingRules, TextAsset followingRules)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x040004C0 RID: 1216
		private static readonly IntPtr NativeFieldInfoPtr_s_Instance;

		// Token: 0x040004C1 RID: 1217
		private static readonly IntPtr NativeFieldInfoPtr_m_UnicodeLineBreakingRules;

		// Token: 0x040004C2 RID: 1218
		private static readonly IntPtr NativeFieldInfoPtr_m_LeadingCharacters;

		// Token: 0x040004C3 RID: 1219
		private static readonly IntPtr NativeFieldInfoPtr_m_FollowingCharacters;

		// Token: 0x040004C4 RID: 1220
		private static readonly IntPtr NativeFieldInfoPtr_m_UseModernHangulLineBreakingRules;

		// Token: 0x040004C5 RID: 1221
		private static readonly IntPtr NativeFieldInfoPtr_s_LeadingCharactersLookup;

		// Token: 0x040004C6 RID: 1222
		private static readonly IntPtr NativeFieldInfoPtr_s_FollowingCharactersLookup;

		// Token: 0x040004C7 RID: 1223
		private static readonly IntPtr NativeMethodInfoPtr_get_leadingCharactersLookup_Internal_get_HashSet_1_UInt32_0;

		// Token: 0x040004C8 RID: 1224
		private static readonly IntPtr NativeMethodInfoPtr_get_followingCharactersLookup_Internal_get_HashSet_1_UInt32_0;

		// Token: 0x040004C9 RID: 1225
		private static readonly IntPtr NativeMethodInfoPtr_LoadLineBreakingRules_Internal_Static_Void_0;

		// Token: 0x040004CA RID: 1226
		private static readonly IntPtr NativeMethodInfoPtr_GetCharacters_Private_Static_HashSet_1_UInt32_TextAsset_0;

		// Token: 0x040004CB RID: 1227
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
