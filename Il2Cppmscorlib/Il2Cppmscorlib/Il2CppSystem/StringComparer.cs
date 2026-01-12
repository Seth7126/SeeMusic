using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Globalization;

namespace Il2CppSystem
{
	// Token: 0x0200014C RID: 332
	[Serializable]
	public class StringComparer : Object
	{
		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x060010E5 RID: 4325 RVA: 0x000661CC File Offset: 0x000643CC
		public unsafe static StringComparer InvariantCultureIgnoreCase
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1244524, XrefRangeEnd = 1244528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringComparer.NativeMethodInfoPtr_get_InvariantCultureIgnoreCase_Public_Static_get_StringComparer_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringComparer>(intPtr3) : null;
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060010E6 RID: 4326 RVA: 0x00066214 File Offset: 0x00064414
		public unsafe static StringComparer Ordinal
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1244528, XrefRangeEnd = 1244532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringComparer.NativeMethodInfoPtr_get_Ordinal_Public_Static_get_StringComparer_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringComparer>(intPtr3) : null;
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060010E7 RID: 4327 RVA: 0x0006625C File Offset: 0x0006445C
		public unsafe static StringComparer OrdinalIgnoreCase
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1244532, XrefRangeEnd = 1244536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringComparer.NativeMethodInfoPtr_get_OrdinalIgnoreCase_Public_Static_get_StringComparer_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringComparer>(intPtr3) : null;
			}
		}

		// Token: 0x060010E8 RID: 4328 RVA: 0x000662A4 File Offset: 0x000644A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1244536, XrefRangeEnd = 1244540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StringComparer Create(CultureInfo culture, bool ignoreCase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(culture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringComparer.NativeMethodInfoPtr_Create_Public_Static_StringComparer_CultureInfo_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringComparer>(intPtr3) : null;
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x00066318 File Offset: 0x00064518
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1244540, XrefRangeEnd = 1244547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int Compare(Object x, Object y)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x00066398 File Offset: 0x00064598
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1244547, XrefRangeEnd = 1244549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Equals(Object x, Object y)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringComparer.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010EB RID: 4331 RVA: 0x00066418 File Offset: 0x00064618
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1244549, XrefRangeEnd = 1244597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetHashCode(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringComparer.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010EC RID: 4332 RVA: 0x00066480 File Offset: 0x00064680
		[CallerCount(0)]
		public unsafe virtual int Compare(string x, string y)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(x);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(y);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StringComparer.NativeMethodInfoPtr_Compare_Public_Abstract_Virtual_New_Int32_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010ED RID: 4333 RVA: 0x0006650C File Offset: 0x0006470C
		[CallerCount(0)]
		public unsafe virtual bool Equals(string x, string y)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(x);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(y);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StringComparer.NativeMethodInfoPtr_Equals_Public_Abstract_Virtual_New_Boolean_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010EE RID: 4334 RVA: 0x00066598 File Offset: 0x00064798
		[CallerCount(0)]
		public unsafe virtual int GetHashCode(string obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StringComparer.NativeMethodInfoPtr_GetHashCode_Public_Abstract_Virtual_New_Int32_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x0006660C File Offset: 0x0006480C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringComparer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StringComparer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringComparer.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x00066658 File Offset: 0x00064858
		// Note: this type is marked as 'beforefieldinit'.
		static StringComparer()
		{
			Il2CppClassPointerStore<StringComparer>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "StringComparer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StringComparer>.NativeClassPtr);
			StringComparer.NativeFieldInfoPtr_s_invariantCulture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringComparer>.NativeClassPtr, "s_invariantCulture");
			StringComparer.NativeFieldInfoPtr_s_invariantCultureIgnoreCase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringComparer>.NativeClassPtr, "s_invariantCultureIgnoreCase");
			StringComparer.NativeFieldInfoPtr_s_ordinal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringComparer>.NativeClassPtr, "s_ordinal");
			StringComparer.NativeFieldInfoPtr_s_ordinalIgnoreCase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringComparer>.NativeClassPtr, "s_ordinalIgnoreCase");
			StringComparer.NativeMethodInfoPtr_get_InvariantCultureIgnoreCase_Public_Static_get_StringComparer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringComparer>.NativeClassPtr, 100665917);
			StringComparer.NativeMethodInfoPtr_get_Ordinal_Public_Static_get_StringComparer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringComparer>.NativeClassPtr, 100665918);
			StringComparer.NativeMethodInfoPtr_get_OrdinalIgnoreCase_Public_Static_get_StringComparer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringComparer>.NativeClassPtr, 100665919);
			StringComparer.NativeMethodInfoPtr_Create_Public_Static_StringComparer_CultureInfo_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringComparer>.NativeClassPtr, 100665920);
			StringComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringComparer>.NativeClassPtr, 100665921);
			StringComparer.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringComparer>.NativeClassPtr, 100665922);
			StringComparer.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringComparer>.NativeClassPtr, 100665923);
			StringComparer.NativeMethodInfoPtr_Compare_Public_Abstract_Virtual_New_Int32_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringComparer>.NativeClassPtr, 100665924);
			StringComparer.NativeMethodInfoPtr_Equals_Public_Abstract_Virtual_New_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringComparer>.NativeClassPtr, 100665925);
			StringComparer.NativeMethodInfoPtr_GetHashCode_Public_Abstract_Virtual_New_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringComparer>.NativeClassPtr, 100665926);
			StringComparer.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringComparer>.NativeClassPtr, 100665927);
		}

		// Token: 0x060010F1 RID: 4337 RVA: 0x0000215C File Offset: 0x0000035C
		public StringComparer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060010F2 RID: 4338 RVA: 0x000667B4 File Offset: 0x000649B4
		// (set) Token: 0x060010F3 RID: 4339 RVA: 0x000667DF File Offset: 0x000649DF
		public unsafe static CultureAwareComparer s_invariantCulture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StringComparer.NativeFieldInfoPtr_s_invariantCulture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureAwareComparer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StringComparer.NativeFieldInfoPtr_s_invariantCulture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060010F4 RID: 4340 RVA: 0x000667F4 File Offset: 0x000649F4
		// (set) Token: 0x060010F5 RID: 4341 RVA: 0x0006681F File Offset: 0x00064A1F
		public unsafe static CultureAwareComparer s_invariantCultureIgnoreCase
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StringComparer.NativeFieldInfoPtr_s_invariantCultureIgnoreCase, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureAwareComparer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StringComparer.NativeFieldInfoPtr_s_invariantCultureIgnoreCase, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060010F6 RID: 4342 RVA: 0x00066834 File Offset: 0x00064A34
		// (set) Token: 0x060010F7 RID: 4343 RVA: 0x0006685F File Offset: 0x00064A5F
		public unsafe static OrdinalCaseSensitiveComparer s_ordinal
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StringComparer.NativeFieldInfoPtr_s_ordinal, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OrdinalCaseSensitiveComparer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StringComparer.NativeFieldInfoPtr_s_ordinal, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060010F8 RID: 4344 RVA: 0x00066874 File Offset: 0x00064A74
		// (set) Token: 0x060010F9 RID: 4345 RVA: 0x0006689F File Offset: 0x00064A9F
		public unsafe static OrdinalIgnoreCaseComparer s_ordinalIgnoreCase
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StringComparer.NativeFieldInfoPtr_s_ordinalIgnoreCase, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OrdinalIgnoreCaseComparer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StringComparer.NativeFieldInfoPtr_s_ordinalIgnoreCase, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000F61 RID: 3937
		private static readonly IntPtr NativeFieldInfoPtr_s_invariantCulture;

		// Token: 0x04000F62 RID: 3938
		private static readonly IntPtr NativeFieldInfoPtr_s_invariantCultureIgnoreCase;

		// Token: 0x04000F63 RID: 3939
		private static readonly IntPtr NativeFieldInfoPtr_s_ordinal;

		// Token: 0x04000F64 RID: 3940
		private static readonly IntPtr NativeFieldInfoPtr_s_ordinalIgnoreCase;

		// Token: 0x04000F65 RID: 3941
		private static readonly IntPtr NativeMethodInfoPtr_get_InvariantCultureIgnoreCase_Public_Static_get_StringComparer_0;

		// Token: 0x04000F66 RID: 3942
		private static readonly IntPtr NativeMethodInfoPtr_get_Ordinal_Public_Static_get_StringComparer_0;

		// Token: 0x04000F67 RID: 3943
		private static readonly IntPtr NativeMethodInfoPtr_get_OrdinalIgnoreCase_Public_Static_get_StringComparer_0;

		// Token: 0x04000F68 RID: 3944
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_StringComparer_CultureInfo_Boolean_0;

		// Token: 0x04000F69 RID: 3945
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_Object_Object_0;

		// Token: 0x04000F6A RID: 3946
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Object_Object_0;

		// Token: 0x04000F6B RID: 3947
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x04000F6C RID: 3948
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Abstract_Virtual_New_Int32_String_String_0;

		// Token: 0x04000F6D RID: 3949
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Abstract_Virtual_New_Boolean_String_String_0;

		// Token: 0x04000F6E RID: 3950
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Abstract_Virtual_New_Int32_String_0;

		// Token: 0x04000F6F RID: 3951
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
