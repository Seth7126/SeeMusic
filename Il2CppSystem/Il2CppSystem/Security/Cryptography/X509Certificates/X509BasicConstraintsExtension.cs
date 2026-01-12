using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x0200014E RID: 334
	public sealed class X509BasicConstraintsExtension : X509Extension
	{
		// Token: 0x060012E6 RID: 4838 RVA: 0x00061BB8 File Offset: 0x0005FDB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 585226, RefRangeEnd = 585227, XrefRangeStart = 585213, XrefRangeEnd = 585226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509BasicConstraintsExtension()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509BasicConstraintsExtension>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509BasicConstraintsExtension.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x00061C04 File Offset: 0x0005FE04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 585227, XrefRangeEnd = 585241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509BasicConstraintsExtension(AsnEncodedData encodedBasicConstraints, bool critical)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509BasicConstraintsExtension>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(encodedBasicConstraints);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref critical;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509BasicConstraintsExtension.NativeMethodInfoPtr__ctor_Public_Void_AsnEncodedData_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x00061C7C File Offset: 0x0005FE7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 585241, XrefRangeEnd = 585282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509BasicConstraintsExtension(bool certificateAuthority, bool hasPathLengthConstraint, int pathLengthConstraint, bool critical)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509BasicConstraintsExtension>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref certificateAuthority;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasPathLengthConstraint;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pathLengthConstraint;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref critical;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509BasicConstraintsExtension.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x060012E9 RID: 4841 RVA: 0x00061D14 File Offset: 0x0005FF14
		public unsafe bool CertificateAuthority
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 585282, RefRangeEnd = 585283, XrefRangeStart = 585282, XrefRangeEnd = 585282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509BasicConstraintsExtension.NativeMethodInfoPtr_get_CertificateAuthority_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x060012EA RID: 4842 RVA: 0x00061D64 File Offset: 0x0005FF64
		public unsafe bool HasPathLengthConstraint
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 585283, RefRangeEnd = 585284, XrefRangeStart = 585283, XrefRangeEnd = 585283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509BasicConstraintsExtension.NativeMethodInfoPtr_get_HasPathLengthConstraint_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x060012EB RID: 4843 RVA: 0x00061DB4 File Offset: 0x0005FFB4
		public unsafe int PathLengthConstraint
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 585284, RefRangeEnd = 585286, XrefRangeStart = 585284, XrefRangeEnd = 585284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509BasicConstraintsExtension.NativeMethodInfoPtr_get_PathLengthConstraint_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x00061E04 File Offset: 0x00060004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 585286, XrefRangeEnd = 585305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CopyFrom(AsnEncodedData asnEncodedData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asnEncodedData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509BasicConstraintsExtension.NativeMethodInfoPtr_CopyFrom_Public_Virtual_Void_AsnEncodedData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x00061E60 File Offset: 0x00060060
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 585306, RefRangeEnd = 585309, XrefRangeStart = 585305, XrefRangeEnd = 585306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AsnDecodeStatus Decode(Il2CppStructArray<byte> extension)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(extension);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509BasicConstraintsExtension.NativeMethodInfoPtr_Decode_Internal_AsnDecodeStatus_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x00061EC8 File Offset: 0x000600C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 585309, XrefRangeEnd = 585330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> Encode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509BasicConstraintsExtension.NativeMethodInfoPtr_Encode_Internal_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x00061F20 File Offset: 0x00060120
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 585330, XrefRangeEnd = 585366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString(bool multiLine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref multiLine;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509BasicConstraintsExtension.NativeMethodInfoPtr_ToString_Internal_Virtual_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x00061F80 File Offset: 0x00060180
		// Note: this type is marked as 'beforefieldinit'.
		static X509BasicConstraintsExtension()
		{
			Il2CppClassPointerStore<X509BasicConstraintsExtension>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Security.Cryptography.X509Certificates", "X509BasicConstraintsExtension");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X509BasicConstraintsExtension>.NativeClassPtr);
			X509BasicConstraintsExtension.NativeFieldInfoPtr_oid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509BasicConstraintsExtension>.NativeClassPtr, "oid");
			X509BasicConstraintsExtension.NativeFieldInfoPtr_friendlyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509BasicConstraintsExtension>.NativeClassPtr, "friendlyName");
			X509BasicConstraintsExtension.NativeFieldInfoPtr__certificateAuthority = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509BasicConstraintsExtension>.NativeClassPtr, "_certificateAuthority");
			X509BasicConstraintsExtension.NativeFieldInfoPtr__hasPathLengthConstraint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509BasicConstraintsExtension>.NativeClassPtr, "_hasPathLengthConstraint");
			X509BasicConstraintsExtension.NativeFieldInfoPtr__pathLengthConstraint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509BasicConstraintsExtension>.NativeClassPtr, "_pathLengthConstraint");
			X509BasicConstraintsExtension.NativeFieldInfoPtr__status = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509BasicConstraintsExtension>.NativeClassPtr, "_status");
			X509BasicConstraintsExtension.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509BasicConstraintsExtension>.NativeClassPtr, 100665725);
			X509BasicConstraintsExtension.NativeMethodInfoPtr__ctor_Public_Void_AsnEncodedData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509BasicConstraintsExtension>.NativeClassPtr, 100665726);
			X509BasicConstraintsExtension.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509BasicConstraintsExtension>.NativeClassPtr, 100665727);
			X509BasicConstraintsExtension.NativeMethodInfoPtr_get_CertificateAuthority_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509BasicConstraintsExtension>.NativeClassPtr, 100665728);
			X509BasicConstraintsExtension.NativeMethodInfoPtr_get_HasPathLengthConstraint_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509BasicConstraintsExtension>.NativeClassPtr, 100665729);
			X509BasicConstraintsExtension.NativeMethodInfoPtr_get_PathLengthConstraint_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509BasicConstraintsExtension>.NativeClassPtr, 100665730);
			X509BasicConstraintsExtension.NativeMethodInfoPtr_CopyFrom_Public_Virtual_Void_AsnEncodedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509BasicConstraintsExtension>.NativeClassPtr, 100665731);
			X509BasicConstraintsExtension.NativeMethodInfoPtr_Decode_Internal_AsnDecodeStatus_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509BasicConstraintsExtension>.NativeClassPtr, 100665732);
			X509BasicConstraintsExtension.NativeMethodInfoPtr_Encode_Internal_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509BasicConstraintsExtension>.NativeClassPtr, 100665733);
			X509BasicConstraintsExtension.NativeMethodInfoPtr_ToString_Internal_Virtual_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509BasicConstraintsExtension>.NativeClassPtr, 100665734);
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x000620F0 File Offset: 0x000602F0
		public X509BasicConstraintsExtension(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x060012F2 RID: 4850 RVA: 0x000620FC File Offset: 0x000602FC
		// (set) Token: 0x060012F3 RID: 4851 RVA: 0x0006211C File Offset: 0x0006031C
		public unsafe static string oid
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X509BasicConstraintsExtension.NativeFieldInfoPtr_oid, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X509BasicConstraintsExtension.NativeFieldInfoPtr_oid, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x060012F4 RID: 4852 RVA: 0x00062134 File Offset: 0x00060334
		// (set) Token: 0x060012F5 RID: 4853 RVA: 0x00062154 File Offset: 0x00060354
		public unsafe static string friendlyName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X509BasicConstraintsExtension.NativeFieldInfoPtr_friendlyName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X509BasicConstraintsExtension.NativeFieldInfoPtr_friendlyName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x060012F6 RID: 4854 RVA: 0x0006216C File Offset: 0x0006036C
		// (set) Token: 0x060012F7 RID: 4855 RVA: 0x00062194 File Offset: 0x00060394
		public unsafe bool _certificateAuthority
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509BasicConstraintsExtension.NativeFieldInfoPtr__certificateAuthority);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509BasicConstraintsExtension.NativeFieldInfoPtr__certificateAuthority)) = value;
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x060012F8 RID: 4856 RVA: 0x000621B8 File Offset: 0x000603B8
		// (set) Token: 0x060012F9 RID: 4857 RVA: 0x000621E0 File Offset: 0x000603E0
		public unsafe bool _hasPathLengthConstraint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509BasicConstraintsExtension.NativeFieldInfoPtr__hasPathLengthConstraint);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509BasicConstraintsExtension.NativeFieldInfoPtr__hasPathLengthConstraint)) = value;
			}
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x060012FA RID: 4858 RVA: 0x00062204 File Offset: 0x00060404
		// (set) Token: 0x060012FB RID: 4859 RVA: 0x0006222C File Offset: 0x0006042C
		public unsafe int _pathLengthConstraint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509BasicConstraintsExtension.NativeFieldInfoPtr__pathLengthConstraint);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509BasicConstraintsExtension.NativeFieldInfoPtr__pathLengthConstraint)) = value;
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x060012FC RID: 4860 RVA: 0x00062250 File Offset: 0x00060450
		// (set) Token: 0x060012FD RID: 4861 RVA: 0x00062278 File Offset: 0x00060478
		public unsafe AsnDecodeStatus _status
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509BasicConstraintsExtension.NativeFieldInfoPtr__status);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509BasicConstraintsExtension.NativeFieldInfoPtr__status)) = value;
			}
		}

		// Token: 0x04000F84 RID: 3972
		private static readonly IntPtr NativeFieldInfoPtr_oid;

		// Token: 0x04000F85 RID: 3973
		private static readonly IntPtr NativeFieldInfoPtr_friendlyName;

		// Token: 0x04000F86 RID: 3974
		private static readonly IntPtr NativeFieldInfoPtr__certificateAuthority;

		// Token: 0x04000F87 RID: 3975
		private static readonly IntPtr NativeFieldInfoPtr__hasPathLengthConstraint;

		// Token: 0x04000F88 RID: 3976
		private static readonly IntPtr NativeFieldInfoPtr__pathLengthConstraint;

		// Token: 0x04000F89 RID: 3977
		private static readonly IntPtr NativeFieldInfoPtr__status;

		// Token: 0x04000F8A RID: 3978
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000F8B RID: 3979
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AsnEncodedData_Boolean_0;

		// Token: 0x04000F8C RID: 3980
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Int32_Boolean_0;

		// Token: 0x04000F8D RID: 3981
		private static readonly IntPtr NativeMethodInfoPtr_get_CertificateAuthority_Public_get_Boolean_0;

		// Token: 0x04000F8E RID: 3982
		private static readonly IntPtr NativeMethodInfoPtr_get_HasPathLengthConstraint_Public_get_Boolean_0;

		// Token: 0x04000F8F RID: 3983
		private static readonly IntPtr NativeMethodInfoPtr_get_PathLengthConstraint_Public_get_Int32_0;

		// Token: 0x04000F90 RID: 3984
		private static readonly IntPtr NativeMethodInfoPtr_CopyFrom_Public_Virtual_Void_AsnEncodedData_0;

		// Token: 0x04000F91 RID: 3985
		private static readonly IntPtr NativeMethodInfoPtr_Decode_Internal_AsnDecodeStatus_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000F92 RID: 3986
		private static readonly IntPtr NativeMethodInfoPtr_Encode_Internal_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000F93 RID: 3987
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Internal_Virtual_String_Boolean_0;
	}
}
