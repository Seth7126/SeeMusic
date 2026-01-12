using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Text;

namespace Il2CppMono.Security.X509
{
	// Token: 0x0200000E RID: 14
	public sealed class X501 : Object
	{
		// Token: 0x060000DF RID: 223 RVA: 0x000067D0 File Offset: 0x000049D0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1103653, RefRangeEnd = 1103657, XrefRangeStart = 1103507, XrefRangeEnd = 1103653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(ASN1 seq)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(seq);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X501.NativeMethodInfoPtr_ToString_Public_Static_String_ASN1_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00006824 File Offset: 0x00004A24
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1103676, RefRangeEnd = 1103678, XrefRangeStart = 1103657, XrefRangeEnd = 1103676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(ASN1 seq, bool reversed, string separator, bool quotes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(seq);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reversed;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(separator);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quotes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X501.NativeMethodInfoPtr_ToString_Public_Static_String_ASN1_Boolean_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000068B8 File Offset: 0x00004AB8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1103841, RefRangeEnd = 1103844, XrefRangeStart = 1103678, XrefRangeEnd = 1103841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AppendEntry(StringBuilder sb, ASN1 entry, bool quotes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(entry);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quotes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X501.NativeMethodInfoPtr_AppendEntry_Private_Static_Void_StringBuilder_ASN1_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00006930 File Offset: 0x00004B30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1103893, RefRangeEnd = 1103894, XrefRangeStart = 1103844, XrefRangeEnd = 1103893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static X520.AttributeTypeAndValue GetAttributeFromOid(string attributeType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(attributeType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X501.NativeMethodInfoPtr_GetAttributeFromOid_Private_Static_AttributeTypeAndValue_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X520.AttributeTypeAndValue>(intPtr3) : null;
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00006990 File Offset: 0x00004B90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1103894, XrefRangeEnd = 1103903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsOid(string oid)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(oid);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X501.NativeMethodInfoPtr_IsOid_Private_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000069E8 File Offset: 0x00004BE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1103911, RefRangeEnd = 1103912, XrefRangeStart = 1103903, XrefRangeEnd = 1103911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static X520.AttributeTypeAndValue ReadAttribute(string value, ref int pos)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X501.NativeMethodInfoPtr_ReadAttribute_Private_Static_AttributeTypeAndValue_String_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<X520.AttributeTypeAndValue>(intPtr3) : null;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00006A5C File Offset: 0x00004C5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1103912, XrefRangeEnd = 1103923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsHex(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X501.NativeMethodInfoPtr_IsHex_Private_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00006AB0 File Offset: 0x00004CB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1103954, RefRangeEnd = 1103955, XrefRangeStart = 1103923, XrefRangeEnd = 1103954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ReadHex(string value, ref int pos)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X501.NativeMethodInfoPtr_ReadHex_Private_Static_String_String_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00006B18 File Offset: 0x00004D18
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1103961, RefRangeEnd = 1103963, XrefRangeStart = 1103955, XrefRangeEnd = 1103961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ReadEscaped(StringBuilder sb, string value, int pos)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X501.NativeMethodInfoPtr_ReadEscaped_Private_Static_Int32_StringBuilder_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00006B9C File Offset: 0x00004D9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1103971, RefRangeEnd = 1103972, XrefRangeStart = 1103963, XrefRangeEnd = 1103971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ReadQuoted(StringBuilder sb, string value, int pos)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X501.NativeMethodInfoPtr_ReadQuoted_Private_Static_Int32_StringBuilder_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00006C20 File Offset: 0x00004E20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1104011, RefRangeEnd = 1104012, XrefRangeStart = 1103972, XrefRangeEnd = 1104011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ReadValue(string value, ref int pos)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X501.NativeMethodInfoPtr_ReadValue_Private_Static_String_String_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00006C88 File Offset: 0x00004E88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1104039, RefRangeEnd = 1104040, XrefRangeStart = 1104012, XrefRangeEnd = 1104039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ASN1 FromString(string rdn)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(rdn);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X501.NativeMethodInfoPtr_FromString_Public_Static_ASN1_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ASN1>(intPtr3) : null;
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00006CE8 File Offset: 0x00004EE8
		// Note: this type is marked as 'beforefieldinit'.
		static X501()
		{
			Il2CppClassPointerStore<X501>.NativeClassPtr = IL2CPP.GetIl2CppClass("Mono.Security.dll", "Mono.Security.X509", "X501");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X501>.NativeClassPtr);
			X501.NativeFieldInfoPtr_countryName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X501>.NativeClassPtr, "countryName");
			X501.NativeFieldInfoPtr_organizationName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X501>.NativeClassPtr, "organizationName");
			X501.NativeFieldInfoPtr_organizationalUnitName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X501>.NativeClassPtr, "organizationalUnitName");
			X501.NativeFieldInfoPtr_commonName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X501>.NativeClassPtr, "commonName");
			X501.NativeFieldInfoPtr_localityName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X501>.NativeClassPtr, "localityName");
			X501.NativeFieldInfoPtr_stateOrProvinceName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X501>.NativeClassPtr, "stateOrProvinceName");
			X501.NativeFieldInfoPtr_streetAddress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X501>.NativeClassPtr, "streetAddress");
			X501.NativeFieldInfoPtr_serialNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X501>.NativeClassPtr, "serialNumber");
			X501.NativeFieldInfoPtr_domainComponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X501>.NativeClassPtr, "domainComponent");
			X501.NativeFieldInfoPtr_userid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X501>.NativeClassPtr, "userid");
			X501.NativeFieldInfoPtr_email = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X501>.NativeClassPtr, "email");
			X501.NativeFieldInfoPtr_dnQualifier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X501>.NativeClassPtr, "dnQualifier");
			X501.NativeFieldInfoPtr_title = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X501>.NativeClassPtr, "title");
			X501.NativeFieldInfoPtr_surname = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X501>.NativeClassPtr, "surname");
			X501.NativeFieldInfoPtr_givenName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X501>.NativeClassPtr, "givenName");
			X501.NativeFieldInfoPtr_initial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X501>.NativeClassPtr, "initial");
			X501.NativeMethodInfoPtr_ToString_Public_Static_String_ASN1_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X501>.NativeClassPtr, 100663408);
			X501.NativeMethodInfoPtr_ToString_Public_Static_String_ASN1_Boolean_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X501>.NativeClassPtr, 100663409);
			X501.NativeMethodInfoPtr_AppendEntry_Private_Static_Void_StringBuilder_ASN1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X501>.NativeClassPtr, 100663410);
			X501.NativeMethodInfoPtr_GetAttributeFromOid_Private_Static_AttributeTypeAndValue_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X501>.NativeClassPtr, 100663411);
			X501.NativeMethodInfoPtr_IsOid_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X501>.NativeClassPtr, 100663412);
			X501.NativeMethodInfoPtr_ReadAttribute_Private_Static_AttributeTypeAndValue_String_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X501>.NativeClassPtr, 100663413);
			X501.NativeMethodInfoPtr_IsHex_Private_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X501>.NativeClassPtr, 100663414);
			X501.NativeMethodInfoPtr_ReadHex_Private_Static_String_String_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X501>.NativeClassPtr, 100663415);
			X501.NativeMethodInfoPtr_ReadEscaped_Private_Static_Int32_StringBuilder_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X501>.NativeClassPtr, 100663416);
			X501.NativeMethodInfoPtr_ReadQuoted_Private_Static_Int32_StringBuilder_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X501>.NativeClassPtr, 100663417);
			X501.NativeMethodInfoPtr_ReadValue_Private_Static_String_String_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X501>.NativeClassPtr, 100663418);
			X501.NativeMethodInfoPtr_FromString_Public_Static_ASN1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X501>.NativeClassPtr, 100663419);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00002190 File Offset: 0x00000390
		public X501(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00006F48 File Offset: 0x00005148
		// (set) Token: 0x060000EE RID: 238 RVA: 0x00006F73 File Offset: 0x00005173
		public unsafe static Il2CppStructArray<byte> countryName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X501.NativeFieldInfoPtr_countryName, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X501.NativeFieldInfoPtr_countryName, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00006F88 File Offset: 0x00005188
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x00006FB3 File Offset: 0x000051B3
		public unsafe static Il2CppStructArray<byte> organizationName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X501.NativeFieldInfoPtr_organizationName, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X501.NativeFieldInfoPtr_organizationName, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00006FC8 File Offset: 0x000051C8
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00006FF3 File Offset: 0x000051F3
		public unsafe static Il2CppStructArray<byte> organizationalUnitName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X501.NativeFieldInfoPtr_organizationalUnitName, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X501.NativeFieldInfoPtr_organizationalUnitName, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00007008 File Offset: 0x00005208
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00007033 File Offset: 0x00005233
		public unsafe static Il2CppStructArray<byte> commonName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X501.NativeFieldInfoPtr_commonName, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X501.NativeFieldInfoPtr_commonName, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00007048 File Offset: 0x00005248
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x00007073 File Offset: 0x00005273
		public unsafe static Il2CppStructArray<byte> localityName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X501.NativeFieldInfoPtr_localityName, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X501.NativeFieldInfoPtr_localityName, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00007088 File Offset: 0x00005288
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x000070B3 File Offset: 0x000052B3
		public unsafe static Il2CppStructArray<byte> stateOrProvinceName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X501.NativeFieldInfoPtr_stateOrProvinceName, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X501.NativeFieldInfoPtr_stateOrProvinceName, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000070C8 File Offset: 0x000052C8
		// (set) Token: 0x060000FA RID: 250 RVA: 0x000070F3 File Offset: 0x000052F3
		public unsafe static Il2CppStructArray<byte> streetAddress
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X501.NativeFieldInfoPtr_streetAddress, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X501.NativeFieldInfoPtr_streetAddress, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00007108 File Offset: 0x00005308
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00007133 File Offset: 0x00005333
		public unsafe static Il2CppStructArray<byte> serialNumber
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X501.NativeFieldInfoPtr_serialNumber, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X501.NativeFieldInfoPtr_serialNumber, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00007148 File Offset: 0x00005348
		// (set) Token: 0x060000FE RID: 254 RVA: 0x00007173 File Offset: 0x00005373
		public unsafe static Il2CppStructArray<byte> domainComponent
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X501.NativeFieldInfoPtr_domainComponent, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X501.NativeFieldInfoPtr_domainComponent, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00007188 File Offset: 0x00005388
		// (set) Token: 0x06000100 RID: 256 RVA: 0x000071B3 File Offset: 0x000053B3
		public unsafe static Il2CppStructArray<byte> userid
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X501.NativeFieldInfoPtr_userid, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X501.NativeFieldInfoPtr_userid, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000101 RID: 257 RVA: 0x000071C8 File Offset: 0x000053C8
		// (set) Token: 0x06000102 RID: 258 RVA: 0x000071F3 File Offset: 0x000053F3
		public unsafe static Il2CppStructArray<byte> email
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X501.NativeFieldInfoPtr_email, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X501.NativeFieldInfoPtr_email, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00007208 File Offset: 0x00005408
		// (set) Token: 0x06000104 RID: 260 RVA: 0x00007233 File Offset: 0x00005433
		public unsafe static Il2CppStructArray<byte> dnQualifier
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X501.NativeFieldInfoPtr_dnQualifier, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X501.NativeFieldInfoPtr_dnQualifier, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00007248 File Offset: 0x00005448
		// (set) Token: 0x06000106 RID: 262 RVA: 0x00007273 File Offset: 0x00005473
		public unsafe static Il2CppStructArray<byte> title
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X501.NativeFieldInfoPtr_title, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X501.NativeFieldInfoPtr_title, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00007288 File Offset: 0x00005488
		// (set) Token: 0x06000108 RID: 264 RVA: 0x000072B3 File Offset: 0x000054B3
		public unsafe static Il2CppStructArray<byte> surname
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X501.NativeFieldInfoPtr_surname, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X501.NativeFieldInfoPtr_surname, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000109 RID: 265 RVA: 0x000072C8 File Offset: 0x000054C8
		// (set) Token: 0x0600010A RID: 266 RVA: 0x000072F3 File Offset: 0x000054F3
		public unsafe static Il2CppStructArray<byte> givenName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X501.NativeFieldInfoPtr_givenName, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X501.NativeFieldInfoPtr_givenName, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00007308 File Offset: 0x00005508
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00007333 File Offset: 0x00005533
		public unsafe static Il2CppStructArray<byte> initial
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X501.NativeFieldInfoPtr_initial, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X501.NativeFieldInfoPtr_initial, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeFieldInfoPtr_countryName;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeFieldInfoPtr_organizationName;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeFieldInfoPtr_organizationalUnitName;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeFieldInfoPtr_commonName;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeFieldInfoPtr_localityName;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeFieldInfoPtr_stateOrProvinceName;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeFieldInfoPtr_streetAddress;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeFieldInfoPtr_serialNumber;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeFieldInfoPtr_domainComponent;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeFieldInfoPtr_userid;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeFieldInfoPtr_email;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeFieldInfoPtr_dnQualifier;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeFieldInfoPtr_title;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeFieldInfoPtr_surname;

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeFieldInfoPtr_givenName;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeFieldInfoPtr_initial;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_ASN1_0;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_ASN1_Boolean_String_Boolean_0;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeMethodInfoPtr_AppendEntry_Private_Static_Void_StringBuilder_ASN1_Boolean_0;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributeFromOid_Private_Static_AttributeTypeAndValue_String_0;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeMethodInfoPtr_IsOid_Private_Static_Boolean_String_0;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeMethodInfoPtr_ReadAttribute_Private_Static_AttributeTypeAndValue_String_byref_Int32_0;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeMethodInfoPtr_IsHex_Private_Static_Boolean_Char_0;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeMethodInfoPtr_ReadHex_Private_Static_String_String_byref_Int32_0;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeMethodInfoPtr_ReadEscaped_Private_Static_Int32_StringBuilder_String_Int32_0;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeMethodInfoPtr_ReadQuoted_Private_Static_Int32_StringBuilder_String_Int32_0;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeMethodInfoPtr_ReadValue_Private_Static_String_String_byref_Int32_0;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeMethodInfoPtr_FromString_Public_Static_ASN1_String_0;
	}
}
