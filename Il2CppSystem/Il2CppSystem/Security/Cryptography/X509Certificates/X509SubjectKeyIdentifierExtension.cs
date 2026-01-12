using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x02000167 RID: 359
	public sealed class X509SubjectKeyIdentifierExtension : X509Extension
	{
		// Token: 0x060014C2 RID: 5314 RVA: 0x0006B880 File Offset: 0x00069A80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 587994, XrefRangeEnd = 588005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509SubjectKeyIdentifierExtension()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014C3 RID: 5315 RVA: 0x0006B8CC File Offset: 0x00069ACC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 588017, RefRangeEnd = 588018, XrefRangeStart = 588005, XrefRangeEnd = 588017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509SubjectKeyIdentifierExtension(AsnEncodedData encodedSubjectKeyIdentifier, bool critical)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(encodedSubjectKeyIdentifier);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref critical;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr__ctor_Public_Void_AsnEncodedData_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014C4 RID: 5316 RVA: 0x0006B944 File Offset: 0x00069B44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588018, XrefRangeEnd = 588055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509SubjectKeyIdentifierExtension(Il2CppStructArray<byte> subjectKeyIdentifier, bool critical)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(subjectKeyIdentifier);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref critical;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014C5 RID: 5317 RVA: 0x0006B9BC File Offset: 0x00069BBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588055, XrefRangeEnd = 588095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509SubjectKeyIdentifierExtension(string subjectKeyIdentifier, bool critical)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(subjectKeyIdentifier);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref critical;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014C6 RID: 5318 RVA: 0x0006BA34 File Offset: 0x00069C34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588095, XrefRangeEnd = 588096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509SubjectKeyIdentifierExtension(PublicKey key, bool critical)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref critical;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr__ctor_Public_Void_PublicKey_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014C7 RID: 5319 RVA: 0x0006BAAC File Offset: 0x00069CAC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 588164, RefRangeEnd = 588167, XrefRangeStart = 588096, XrefRangeEnd = 588164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509SubjectKeyIdentifierExtension(PublicKey key, X509SubjectKeyIdentifierHashAlgorithm algorithm, bool critical)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref algorithm;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref critical;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr__ctor_Public_Void_PublicKey_X509SubjectKeyIdentifierHashAlgorithm_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x060014C8 RID: 5320 RVA: 0x0006BB34 File Offset: 0x00069D34
		public unsafe string SubjectKeyIdentifier
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 588169, RefRangeEnd = 588172, XrefRangeStart = 588167, XrefRangeEnd = 588169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr_get_SubjectKeyIdentifier_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060014C9 RID: 5321 RVA: 0x0006BB80 File Offset: 0x00069D80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588172, XrefRangeEnd = 588187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CopyFrom(AsnEncodedData asnEncodedData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asnEncodedData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr_CopyFrom_Public_Virtual_Void_AsnEncodedData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060014CA RID: 5322 RVA: 0x0006BBDC File Offset: 0x00069DDC
		[CallerCount(0)]
		public unsafe static byte FromHexChar(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr_FromHexChar_Internal_Static_Byte_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060014CB RID: 5323 RVA: 0x0006BC30 File Offset: 0x00069E30
		[CallerCount(0)]
		public unsafe static byte FromHexChars(char c1, char c2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr_FromHexChars_Internal_Static_Byte_Char_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060014CC RID: 5324 RVA: 0x0006BC98 File Offset: 0x00069E98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588187, XrefRangeEnd = 588198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> FromHex(string hex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(hex);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr_FromHex_Internal_Static_Il2CppStructArray_1_Byte_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060014CD RID: 5325 RVA: 0x0006BCF8 File Offset: 0x00069EF8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 588207, RefRangeEnd = 588209, XrefRangeStart = 588198, XrefRangeEnd = 588207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AsnDecodeStatus Decode(Il2CppStructArray<byte> extension)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(extension);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr_Decode_Internal_AsnDecodeStatus_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060014CE RID: 5326 RVA: 0x0006BD60 File Offset: 0x00069F60
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 588214, RefRangeEnd = 588217, XrefRangeStart = 588209, XrefRangeEnd = 588214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> Encode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr_Encode_Internal_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x060014CF RID: 5327 RVA: 0x0006BDB8 File Offset: 0x00069FB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588217, XrefRangeEnd = 588237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString(bool multiLine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref multiLine;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr_ToString_Internal_Virtual_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060014D0 RID: 5328 RVA: 0x0006BE18 File Offset: 0x0006A018
		// Note: this type is marked as 'beforefieldinit'.
		static X509SubjectKeyIdentifierExtension()
		{
			Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Security.Cryptography.X509Certificates", "X509SubjectKeyIdentifierExtension");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr);
			X509SubjectKeyIdentifierExtension.NativeFieldInfoPtr_oid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr, "oid");
			X509SubjectKeyIdentifierExtension.NativeFieldInfoPtr_friendlyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr, "friendlyName");
			X509SubjectKeyIdentifierExtension.NativeFieldInfoPtr__subjectKeyIdentifier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr, "_subjectKeyIdentifier");
			X509SubjectKeyIdentifierExtension.NativeFieldInfoPtr__ski = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr, "_ski");
			X509SubjectKeyIdentifierExtension.NativeFieldInfoPtr__status = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr, "_status");
			X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr, 100666007);
			X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr__ctor_Public_Void_AsnEncodedData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr, 100666008);
			X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr, 100666009);
			X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr, 100666010);
			X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr__ctor_Public_Void_PublicKey_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr, 100666011);
			X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr__ctor_Public_Void_PublicKey_X509SubjectKeyIdentifierHashAlgorithm_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr, 100666012);
			X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr_get_SubjectKeyIdentifier_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr, 100666013);
			X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr_CopyFrom_Public_Virtual_Void_AsnEncodedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr, 100666014);
			X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr_FromHexChar_Internal_Static_Byte_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr, 100666015);
			X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr_FromHexChars_Internal_Static_Byte_Char_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr, 100666016);
			X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr_FromHex_Internal_Static_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr, 100666017);
			X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr_Decode_Internal_AsnDecodeStatus_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr, 100666018);
			X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr_Encode_Internal_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr, 100666019);
			X509SubjectKeyIdentifierExtension.NativeMethodInfoPtr_ToString_Internal_Virtual_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509SubjectKeyIdentifierExtension>.NativeClassPtr, 100666020);
		}

		// Token: 0x060014D1 RID: 5329 RVA: 0x000620F0 File Offset: 0x000602F0
		public X509SubjectKeyIdentifierExtension(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x060014D2 RID: 5330 RVA: 0x0006BFC4 File Offset: 0x0006A1C4
		// (set) Token: 0x060014D3 RID: 5331 RVA: 0x0006BFE4 File Offset: 0x0006A1E4
		public unsafe static string oid
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X509SubjectKeyIdentifierExtension.NativeFieldInfoPtr_oid, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X509SubjectKeyIdentifierExtension.NativeFieldInfoPtr_oid, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x060014D4 RID: 5332 RVA: 0x0006BFFC File Offset: 0x0006A1FC
		// (set) Token: 0x060014D5 RID: 5333 RVA: 0x0006C01C File Offset: 0x0006A21C
		public unsafe static string friendlyName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X509SubjectKeyIdentifierExtension.NativeFieldInfoPtr_friendlyName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X509SubjectKeyIdentifierExtension.NativeFieldInfoPtr_friendlyName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x060014D6 RID: 5334 RVA: 0x0006C034 File Offset: 0x0006A234
		// (set) Token: 0x060014D7 RID: 5335 RVA: 0x0006C068 File Offset: 0x0006A268
		public unsafe Il2CppStructArray<byte> _subjectKeyIdentifier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509SubjectKeyIdentifierExtension.NativeFieldInfoPtr__subjectKeyIdentifier);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509SubjectKeyIdentifierExtension.NativeFieldInfoPtr__subjectKeyIdentifier), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x060014D8 RID: 5336 RVA: 0x0006C090 File Offset: 0x0006A290
		// (set) Token: 0x060014D9 RID: 5337 RVA: 0x0006C0B9 File Offset: 0x0006A2B9
		public unsafe string _ski
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509SubjectKeyIdentifierExtension.NativeFieldInfoPtr__ski);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509SubjectKeyIdentifierExtension.NativeFieldInfoPtr__ski), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x060014DA RID: 5338 RVA: 0x0006C0E0 File Offset: 0x0006A2E0
		// (set) Token: 0x060014DB RID: 5339 RVA: 0x0006C108 File Offset: 0x0006A308
		public unsafe AsnDecodeStatus _status
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509SubjectKeyIdentifierExtension.NativeFieldInfoPtr__status);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509SubjectKeyIdentifierExtension.NativeFieldInfoPtr__status)) = value;
			}
		}

		// Token: 0x040010E3 RID: 4323
		private static readonly IntPtr NativeFieldInfoPtr_oid;

		// Token: 0x040010E4 RID: 4324
		private static readonly IntPtr NativeFieldInfoPtr_friendlyName;

		// Token: 0x040010E5 RID: 4325
		private static readonly IntPtr NativeFieldInfoPtr__subjectKeyIdentifier;

		// Token: 0x040010E6 RID: 4326
		private static readonly IntPtr NativeFieldInfoPtr__ski;

		// Token: 0x040010E7 RID: 4327
		private static readonly IntPtr NativeFieldInfoPtr__status;

		// Token: 0x040010E8 RID: 4328
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040010E9 RID: 4329
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AsnEncodedData_Boolean_0;

		// Token: 0x040010EA RID: 4330
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Boolean_0;

		// Token: 0x040010EB RID: 4331
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0;

		// Token: 0x040010EC RID: 4332
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PublicKey_Boolean_0;

		// Token: 0x040010ED RID: 4333
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PublicKey_X509SubjectKeyIdentifierHashAlgorithm_Boolean_0;

		// Token: 0x040010EE RID: 4334
		private static readonly IntPtr NativeMethodInfoPtr_get_SubjectKeyIdentifier_Public_get_String_0;

		// Token: 0x040010EF RID: 4335
		private static readonly IntPtr NativeMethodInfoPtr_CopyFrom_Public_Virtual_Void_AsnEncodedData_0;

		// Token: 0x040010F0 RID: 4336
		private static readonly IntPtr NativeMethodInfoPtr_FromHexChar_Internal_Static_Byte_Char_0;

		// Token: 0x040010F1 RID: 4337
		private static readonly IntPtr NativeMethodInfoPtr_FromHexChars_Internal_Static_Byte_Char_Char_0;

		// Token: 0x040010F2 RID: 4338
		private static readonly IntPtr NativeMethodInfoPtr_FromHex_Internal_Static_Il2CppStructArray_1_Byte_String_0;

		// Token: 0x040010F3 RID: 4339
		private static readonly IntPtr NativeMethodInfoPtr_Decode_Internal_AsnDecodeStatus_Il2CppStructArray_1_Byte_0;

		// Token: 0x040010F4 RID: 4340
		private static readonly IntPtr NativeMethodInfoPtr_Encode_Internal_Il2CppStructArray_1_Byte_0;

		// Token: 0x040010F5 RID: 4341
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Internal_Virtual_String_Boolean_0;
	}
}
