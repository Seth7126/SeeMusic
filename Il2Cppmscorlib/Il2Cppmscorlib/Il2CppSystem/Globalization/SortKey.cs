using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Globalization
{
	// Token: 0x0200068D RID: 1677
	[Serializable]
	public class SortKey : Object
	{
		// Token: 0x060050EB RID: 20715 RVA: 0x001B656C File Offset: 0x001B476C
		[CallerCount(0)]
		public unsafe static int Compare(SortKey sortkey1, SortKey sortkey2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sortkey1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sortkey2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortKey.NativeMethodInfoPtr_Compare_Public_Static_Int32_SortKey_SortKey_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060050EC RID: 20716 RVA: 0x001B65DC File Offset: 0x001B47DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1352750, RefRangeEnd = 1352752, XrefRangeStart = 1352741, XrefRangeEnd = 1352750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SortKey(int lcid, string source, CompareOptions opt)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SortKey>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lcid;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortKey.NativeMethodInfoPtr__ctor_Internal_Void_Int32_String_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050ED RID: 20717 RVA: 0x001B6664 File Offset: 0x001B4864
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1352755, RefRangeEnd = 1352756, XrefRangeStart = 1352752, XrefRangeEnd = 1352755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SortKey(int lcid, string source, Il2CppStructArray<byte> buffer, CompareOptions opt, int lv1Length, int lv2Length, int lv3Length, int kanaSmallLength, int markTypeLength, int katakanaLength, int kanaWidthLength, int identLength)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SortKey>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lcid;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opt;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lv1Length;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lv2Length;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lv3Length;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kanaSmallLength;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref markTypeLength;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref katakanaLength;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kanaWidthLength;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref identLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortKey.NativeMethodInfoPtr__ctor_Internal_Void_Int32_String_Il2CppStructArray_1_Byte_CompareOptions_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050EE RID: 20718 RVA: 0x001B67A0 File Offset: 0x001B49A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1352763, RefRangeEnd = 1352764, XrefRangeStart = 1352756, XrefRangeEnd = 1352763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SortKey(string localeName, string str, CompareOptions options, Il2CppStructArray<byte> keyData)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SortKey>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(localeName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(str);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortKey.NativeMethodInfoPtr__ctor_Internal_Void_String_String_CompareOptions_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700140D RID: 5133
		// (get) Token: 0x060050EF RID: 20719 RVA: 0x001B6848 File Offset: 0x001B4A48
		public unsafe virtual string OriginalString
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SortKey.NativeMethodInfoPtr_get_OriginalString_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700140E RID: 5134
		// (get) Token: 0x060050F0 RID: 20720 RVA: 0x001B68A0 File Offset: 0x001B4AA0
		public unsafe virtual Il2CppStructArray<byte> KeyData
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SortKey.NativeMethodInfoPtr_get_KeyData_Public_Virtual_New_get_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060050F1 RID: 20721 RVA: 0x001B6904 File Offset: 0x001B4B04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1352764, XrefRangeEnd = 1352766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SortKey.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060050F2 RID: 20722 RVA: 0x001B6978 File Offset: 0x001B4B78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1352766, XrefRangeEnd = 1352767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SortKey.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060050F3 RID: 20723 RVA: 0x001B69D4 File Offset: 0x001B4BD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1352767, XrefRangeEnd = 1352795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SortKey.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060050F4 RID: 20724 RVA: 0x001B6A2C File Offset: 0x001B4C2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1352795, XrefRangeEnd = 1352798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SortKey()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SortKey>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortKey.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050F5 RID: 20725 RVA: 0x001B6A78 File Offset: 0x001B4C78
		// Note: this type is marked as 'beforefieldinit'.
		static SortKey()
		{
			Il2CppClassPointerStore<SortKey>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "SortKey");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SortKey>.NativeClassPtr);
			SortKey.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKey>.NativeClassPtr, "source");
			SortKey.NativeFieldInfoPtr_key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKey>.NativeClassPtr, "key");
			SortKey.NativeFieldInfoPtr_options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKey>.NativeClassPtr, "options");
			SortKey.NativeFieldInfoPtr_lcid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKey>.NativeClassPtr, "lcid");
			SortKey.NativeMethodInfoPtr_Compare_Public_Static_Int32_SortKey_SortKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortKey>.NativeClassPtr, 100674117);
			SortKey.NativeMethodInfoPtr__ctor_Internal_Void_Int32_String_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortKey>.NativeClassPtr, 100674118);
			SortKey.NativeMethodInfoPtr__ctor_Internal_Void_Int32_String_Il2CppStructArray_1_Byte_CompareOptions_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortKey>.NativeClassPtr, 100674119);
			SortKey.NativeMethodInfoPtr__ctor_Internal_Void_String_String_CompareOptions_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortKey>.NativeClassPtr, 100674120);
			SortKey.NativeMethodInfoPtr_get_OriginalString_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortKey>.NativeClassPtr, 100674121);
			SortKey.NativeMethodInfoPtr_get_KeyData_Public_Virtual_New_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortKey>.NativeClassPtr, 100674122);
			SortKey.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortKey>.NativeClassPtr, 100674123);
			SortKey.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortKey>.NativeClassPtr, 100674124);
			SortKey.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortKey>.NativeClassPtr, 100674125);
			SortKey.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortKey>.NativeClassPtr, 100674126);
		}

		// Token: 0x060050F6 RID: 20726 RVA: 0x0000215C File Offset: 0x0000035C
		public SortKey(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001409 RID: 5129
		// (get) Token: 0x060050F7 RID: 20727 RVA: 0x001B6BC0 File Offset: 0x001B4DC0
		// (set) Token: 0x060050F8 RID: 20728 RVA: 0x001B6BE9 File Offset: 0x001B4DE9
		public unsafe string source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKey.NativeFieldInfoPtr_source);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKey.NativeFieldInfoPtr_source), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700140A RID: 5130
		// (get) Token: 0x060050F9 RID: 20729 RVA: 0x001B6C10 File Offset: 0x001B4E10
		// (set) Token: 0x060050FA RID: 20730 RVA: 0x001B6C44 File Offset: 0x001B4E44
		public unsafe Il2CppStructArray<byte> key
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKey.NativeFieldInfoPtr_key);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKey.NativeFieldInfoPtr_key), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700140B RID: 5131
		// (get) Token: 0x060050FB RID: 20731 RVA: 0x001B6C6C File Offset: 0x001B4E6C
		// (set) Token: 0x060050FC RID: 20732 RVA: 0x001B6C94 File Offset: 0x001B4E94
		public unsafe CompareOptions options
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKey.NativeFieldInfoPtr_options);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKey.NativeFieldInfoPtr_options)) = value;
			}
		}

		// Token: 0x1700140C RID: 5132
		// (get) Token: 0x060050FD RID: 20733 RVA: 0x001B6CB8 File Offset: 0x001B4EB8
		// (set) Token: 0x060050FE RID: 20734 RVA: 0x001B6CE0 File Offset: 0x001B4EE0
		public unsafe int lcid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKey.NativeFieldInfoPtr_lcid);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKey.NativeFieldInfoPtr_lcid)) = value;
			}
		}

		// Token: 0x04004495 RID: 17557
		private static readonly IntPtr NativeFieldInfoPtr_source;

		// Token: 0x04004496 RID: 17558
		private static readonly IntPtr NativeFieldInfoPtr_key;

		// Token: 0x04004497 RID: 17559
		private static readonly IntPtr NativeFieldInfoPtr_options;

		// Token: 0x04004498 RID: 17560
		private static readonly IntPtr NativeFieldInfoPtr_lcid;

		// Token: 0x04004499 RID: 17561
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Static_Int32_SortKey_SortKey_0;

		// Token: 0x0400449A RID: 17562
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_String_CompareOptions_0;

		// Token: 0x0400449B RID: 17563
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_String_Il2CppStructArray_1_Byte_CompareOptions_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0;

		// Token: 0x0400449C RID: 17564
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_String_CompareOptions_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400449D RID: 17565
		private static readonly IntPtr NativeMethodInfoPtr_get_OriginalString_Public_Virtual_New_get_String_0;

		// Token: 0x0400449E RID: 17566
		private static readonly IntPtr NativeMethodInfoPtr_get_KeyData_Public_Virtual_New_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400449F RID: 17567
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040044A0 RID: 17568
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040044A1 RID: 17569
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040044A2 RID: 17570
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;
	}
}
