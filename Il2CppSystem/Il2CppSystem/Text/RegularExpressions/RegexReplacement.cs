using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Text.RegularExpressions
{
	// Token: 0x020000F8 RID: 248
	public sealed class RegexReplacement : Object
	{
		// Token: 0x06000CEE RID: 3310 RVA: 0x00042B20 File Offset: 0x00040D20
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 576971, RefRangeEnd = 576973, XrefRangeStart = 576905, XrefRangeEnd = 576971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexReplacement(string rep, RegexNode concat, Hashtable _caps)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexReplacement>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(rep);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(concat);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(_caps);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexReplacement.NativeMethodInfoPtr__ctor_Public_Void_String_RegexNode_Hashtable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x00042BB4 File Offset: 0x00040DB4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 577004, RefRangeEnd = 577008, XrefRangeStart = 576973, XrefRangeEnd = 577004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RegexReplacement GetOrCreate(WeakReference<RegexReplacement> replRef, string replacement, Hashtable caps, int capsize, Hashtable capnames, RegexOptions roptions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(replRef);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(replacement);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(caps);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capsize;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(capnames);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref roptions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexReplacement.NativeMethodInfoPtr_GetOrCreate_Public_Static_RegexReplacement_WeakReference_1_RegexReplacement_String_Hashtable_Int32_Hashtable_RegexOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexReplacement>(intPtr3) : null;
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x00042C80 File Offset: 0x00040E80
		public unsafe string Pattern
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexReplacement.NativeMethodInfoPtr_get_Pattern_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x00042CCC File Offset: 0x00040ECC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577008, XrefRangeEnd = 577026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReplacementImpl(StringBuilder sb, Match match)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(match);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexReplacement.NativeMethodInfoPtr_ReplacementImpl_Private_Void_StringBuilder_Match_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x00042D40 File Offset: 0x00040F40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577026, XrefRangeEnd = 577047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReplacementImplRTL(List<string> al, Match match)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(al);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(match);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexReplacement.NativeMethodInfoPtr_ReplacementImplRTL_Private_Void_List_1_String_Match_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x00042DB4 File Offset: 0x00040FB4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 577115, RefRangeEnd = 577119, XrefRangeStart = 577047, XrefRangeEnd = 577115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Replace(Regex regex, string input, int count, int startat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(regex);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(input);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexReplacement.NativeMethodInfoPtr_Replace_Public_String_Regex_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x00042E54 File Offset: 0x00041054
		// Note: this type is marked as 'beforefieldinit'.
		static RegexReplacement()
		{
			Il2CppClassPointerStore<RegexReplacement>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Text.RegularExpressions", "RegexReplacement");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RegexReplacement>.NativeClassPtr);
			RegexReplacement.NativeFieldInfoPtr_Specials = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexReplacement>.NativeClassPtr, "Specials");
			RegexReplacement.NativeFieldInfoPtr_LeftPortion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexReplacement>.NativeClassPtr, "LeftPortion");
			RegexReplacement.NativeFieldInfoPtr_RightPortion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexReplacement>.NativeClassPtr, "RightPortion");
			RegexReplacement.NativeFieldInfoPtr_LastGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexReplacement>.NativeClassPtr, "LastGroup");
			RegexReplacement.NativeFieldInfoPtr_WholeString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexReplacement>.NativeClassPtr, "WholeString");
			RegexReplacement.NativeFieldInfoPtr__strings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexReplacement>.NativeClassPtr, "_strings");
			RegexReplacement.NativeFieldInfoPtr__rules = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexReplacement>.NativeClassPtr, "_rules");
			RegexReplacement.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexReplacement>.NativeClassPtr, "<Pattern>k__BackingField");
			RegexReplacement.NativeMethodInfoPtr__ctor_Public_Void_String_RegexNode_Hashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexReplacement>.NativeClassPtr, 100664864);
			RegexReplacement.NativeMethodInfoPtr_GetOrCreate_Public_Static_RegexReplacement_WeakReference_1_RegexReplacement_String_Hashtable_Int32_Hashtable_RegexOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexReplacement>.NativeClassPtr, 100664865);
			RegexReplacement.NativeMethodInfoPtr_get_Pattern_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexReplacement>.NativeClassPtr, 100664866);
			RegexReplacement.NativeMethodInfoPtr_ReplacementImpl_Private_Void_StringBuilder_Match_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexReplacement>.NativeClassPtr, 100664867);
			RegexReplacement.NativeMethodInfoPtr_ReplacementImplRTL_Private_Void_List_1_String_Match_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexReplacement>.NativeClassPtr, 100664868);
			RegexReplacement.NativeMethodInfoPtr_Replace_Public_String_Regex_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexReplacement>.NativeClassPtr, 100664869);
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x0000257C File Offset: 0x0000077C
		public RegexReplacement(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000CF6 RID: 3318 RVA: 0x00042F9C File Offset: 0x0004119C
		// (set) Token: 0x06000CF7 RID: 3319 RVA: 0x00042FBA File Offset: 0x000411BA
		public unsafe static int Specials
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexReplacement.NativeFieldInfoPtr_Specials, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexReplacement.NativeFieldInfoPtr_Specials, (void*)(&value));
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000CF8 RID: 3320 RVA: 0x00042FCC File Offset: 0x000411CC
		// (set) Token: 0x06000CF9 RID: 3321 RVA: 0x00042FEA File Offset: 0x000411EA
		public unsafe static int LeftPortion
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexReplacement.NativeFieldInfoPtr_LeftPortion, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexReplacement.NativeFieldInfoPtr_LeftPortion, (void*)(&value));
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000CFA RID: 3322 RVA: 0x00042FFC File Offset: 0x000411FC
		// (set) Token: 0x06000CFB RID: 3323 RVA: 0x0004301A File Offset: 0x0004121A
		public unsafe static int RightPortion
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexReplacement.NativeFieldInfoPtr_RightPortion, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexReplacement.NativeFieldInfoPtr_RightPortion, (void*)(&value));
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000CFC RID: 3324 RVA: 0x0004302C File Offset: 0x0004122C
		// (set) Token: 0x06000CFD RID: 3325 RVA: 0x0004304A File Offset: 0x0004124A
		public unsafe static int LastGroup
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexReplacement.NativeFieldInfoPtr_LastGroup, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexReplacement.NativeFieldInfoPtr_LastGroup, (void*)(&value));
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000CFE RID: 3326 RVA: 0x0004305C File Offset: 0x0004125C
		// (set) Token: 0x06000CFF RID: 3327 RVA: 0x0004307A File Offset: 0x0004127A
		public unsafe static int WholeString
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexReplacement.NativeFieldInfoPtr_WholeString, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexReplacement.NativeFieldInfoPtr_WholeString, (void*)(&value));
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000D00 RID: 3328 RVA: 0x0004308C File Offset: 0x0004128C
		// (set) Token: 0x06000D01 RID: 3329 RVA: 0x000430C0 File Offset: 0x000412C0
		public unsafe List<string> _strings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexReplacement.NativeFieldInfoPtr__strings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexReplacement.NativeFieldInfoPtr__strings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000D02 RID: 3330 RVA: 0x000430E8 File Offset: 0x000412E8
		// (set) Token: 0x06000D03 RID: 3331 RVA: 0x0004311C File Offset: 0x0004131C
		public unsafe List<int> _rules
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexReplacement.NativeFieldInfoPtr__rules);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexReplacement.NativeFieldInfoPtr__rules), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000D04 RID: 3332 RVA: 0x00043144 File Offset: 0x00041344
		// (set) Token: 0x06000D05 RID: 3333 RVA: 0x0004316D File Offset: 0x0004136D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexReplacement.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexReplacement.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000A27 RID: 2599
		private static readonly IntPtr NativeFieldInfoPtr_Specials;

		// Token: 0x04000A28 RID: 2600
		private static readonly IntPtr NativeFieldInfoPtr_LeftPortion;

		// Token: 0x04000A29 RID: 2601
		private static readonly IntPtr NativeFieldInfoPtr_RightPortion;

		// Token: 0x04000A2A RID: 2602
		private static readonly IntPtr NativeFieldInfoPtr_LastGroup;

		// Token: 0x04000A2B RID: 2603
		private static readonly IntPtr NativeFieldInfoPtr_WholeString;

		// Token: 0x04000A2C RID: 2604
		private static readonly IntPtr NativeFieldInfoPtr__strings;

		// Token: 0x04000A2D RID: 2605
		private static readonly IntPtr NativeFieldInfoPtr__rules;

		// Token: 0x04000A2E RID: 2606
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000A2F RID: 2607
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_RegexNode_Hashtable_0;

		// Token: 0x04000A30 RID: 2608
		private static readonly IntPtr NativeMethodInfoPtr_GetOrCreate_Public_Static_RegexReplacement_WeakReference_1_RegexReplacement_String_Hashtable_Int32_Hashtable_RegexOptions_0;

		// Token: 0x04000A31 RID: 2609
		private static readonly IntPtr NativeMethodInfoPtr_get_Pattern_Public_get_String_0;

		// Token: 0x04000A32 RID: 2610
		private static readonly IntPtr NativeMethodInfoPtr_ReplacementImpl_Private_Void_StringBuilder_Match_0;

		// Token: 0x04000A33 RID: 2611
		private static readonly IntPtr NativeMethodInfoPtr_ReplacementImplRTL_Private_Void_List_1_String_Match_0;

		// Token: 0x04000A34 RID: 2612
		private static readonly IntPtr NativeMethodInfoPtr_Replace_Public_String_Regex_String_Int32_Int32_0;
	}
}
