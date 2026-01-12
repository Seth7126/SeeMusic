using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x0200013F RID: 319
	public class AsnEncodedData : Object
	{
		// Token: 0x060012AC RID: 4780 RVA: 0x00060740 File Offset: 0x0005E940
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AsnEncodedData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsnEncodedData.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x0006078C File Offset: 0x0005E98C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 584656, RefRangeEnd = 584657, XrefRangeStart = 584648, XrefRangeEnd = 584656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AsnEncodedData(string oid, Il2CppStructArray<byte> rawData)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(oid);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rawData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsnEncodedData.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x00060808 File Offset: 0x0005EA08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 584657, XrefRangeEnd = 584660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AsnEncodedData(Oid oid, Il2CppStructArray<byte> rawData)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(oid);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rawData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsnEncodedData.NativeMethodInfoPtr__ctor_Public_Void_Oid_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x00060884 File Offset: 0x0005EA84
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 584677, RefRangeEnd = 584679, XrefRangeStart = 584660, XrefRangeEnd = 584677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AsnEncodedData(AsnEncodedData asnEncodedData)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asnEncodedData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsnEncodedData.NativeMethodInfoPtr__ctor_Public_Void_AsnEncodedData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x060012B0 RID: 4784 RVA: 0x000608E8 File Offset: 0x0005EAE8
		// (set) Token: 0x060012B1 RID: 4785 RVA: 0x00060940 File Offset: 0x0005EB40
		public unsafe Oid Oid
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsnEncodedData.NativeMethodInfoPtr_get_Oid_Public_get_Oid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Oid>(intPtr3) : null;
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 584688, RefRangeEnd = 584695, XrefRangeStart = 584679, XrefRangeEnd = 584688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsnEncodedData.NativeMethodInfoPtr_set_Oid_Public_set_Void_Oid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x060012B2 RID: 4786 RVA: 0x0006099C File Offset: 0x0005EB9C
		// (set) Token: 0x060012B3 RID: 4787 RVA: 0x000609F4 File Offset: 0x0005EBF4
		public unsafe Il2CppStructArray<byte> RawData
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsnEncodedData.NativeMethodInfoPtr_get_RawData_Public_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 584712, RefRangeEnd = 584730, XrefRangeStart = 584695, XrefRangeEnd = 584712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsnEncodedData.NativeMethodInfoPtr_set_RawData_Public_set_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x00060A50 File Offset: 0x0005EC50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 584749, RefRangeEnd = 584750, XrefRangeStart = 584730, XrefRangeEnd = 584749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CopyFrom(AsnEncodedData asnEncodedData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asnEncodedData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AsnEncodedData.NativeMethodInfoPtr_CopyFrom_Public_Virtual_New_Void_AsnEncodedData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x00060AB4 File Offset: 0x0005ECB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 584750, XrefRangeEnd = 584753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string Format(bool multiLine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref multiLine;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AsnEncodedData.NativeMethodInfoPtr_Format_Public_Virtual_New_String_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x00060B1C File Offset: 0x0005ED1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 584753, XrefRangeEnd = 584779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string ToString(bool multiLine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref multiLine;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AsnEncodedData.NativeMethodInfoPtr_ToString_Internal_Virtual_New_String_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x00060B84 File Offset: 0x0005ED84
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 584793, RefRangeEnd = 584795, XrefRangeStart = 584779, XrefRangeEnd = 584793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Default(bool multiLine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref multiLine;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsnEncodedData.NativeMethodInfoPtr_Default_Internal_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x00060BE4 File Offset: 0x0005EDE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 584814, RefRangeEnd = 584815, XrefRangeStart = 584795, XrefRangeEnd = 584814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string BasicConstraintsExtension(bool multiLine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref multiLine;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsnEncodedData.NativeMethodInfoPtr_BasicConstraintsExtension_Internal_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x00060C44 File Offset: 0x0005EE44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 584821, RefRangeEnd = 584822, XrefRangeStart = 584815, XrefRangeEnd = 584821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string EnhancedKeyUsageExtension(bool multiLine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref multiLine;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsnEncodedData.NativeMethodInfoPtr_EnhancedKeyUsageExtension_Internal_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x00060CA4 File Offset: 0x0005EEA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 584828, RefRangeEnd = 584829, XrefRangeStart = 584822, XrefRangeEnd = 584828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string KeyUsageExtension(bool multiLine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref multiLine;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsnEncodedData.NativeMethodInfoPtr_KeyUsageExtension_Internal_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012BB RID: 4795 RVA: 0x00060D04 File Offset: 0x0005EF04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 584835, RefRangeEnd = 584836, XrefRangeStart = 584829, XrefRangeEnd = 584835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string SubjectKeyIdentifierExtension(bool multiLine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref multiLine;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsnEncodedData.NativeMethodInfoPtr_SubjectKeyIdentifierExtension_Internal_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x00060D64 File Offset: 0x0005EF64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 584877, RefRangeEnd = 584878, XrefRangeStart = 584836, XrefRangeEnd = 584877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string SubjectAltName(bool multiLine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref multiLine;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsnEncodedData.NativeMethodInfoPtr_SubjectAltName_Internal_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x00060DC4 File Offset: 0x0005EFC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 584935, RefRangeEnd = 584936, XrefRangeStart = 584878, XrefRangeEnd = 584935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string NetscapeCertType(bool multiLine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref multiLine;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsnEncodedData.NativeMethodInfoPtr_NetscapeCertType_Internal_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x00060E24 File Offset: 0x0005F024
		// Note: this type is marked as 'beforefieldinit'.
		static AsnEncodedData()
		{
			Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Security.Cryptography", "AsnEncodedData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr);
			AsnEncodedData.NativeFieldInfoPtr__oid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr, "_oid");
			AsnEncodedData.NativeFieldInfoPtr__raw = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr, "_raw");
			AsnEncodedData.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr, 100665688);
			AsnEncodedData.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr, 100665689);
			AsnEncodedData.NativeMethodInfoPtr__ctor_Public_Void_Oid_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr, 100665690);
			AsnEncodedData.NativeMethodInfoPtr__ctor_Public_Void_AsnEncodedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr, 100665691);
			AsnEncodedData.NativeMethodInfoPtr_get_Oid_Public_get_Oid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr, 100665692);
			AsnEncodedData.NativeMethodInfoPtr_set_Oid_Public_set_Void_Oid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr, 100665693);
			AsnEncodedData.NativeMethodInfoPtr_get_RawData_Public_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr, 100665694);
			AsnEncodedData.NativeMethodInfoPtr_set_RawData_Public_set_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr, 100665695);
			AsnEncodedData.NativeMethodInfoPtr_CopyFrom_Public_Virtual_New_Void_AsnEncodedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr, 100665696);
			AsnEncodedData.NativeMethodInfoPtr_Format_Public_Virtual_New_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr, 100665697);
			AsnEncodedData.NativeMethodInfoPtr_ToString_Internal_Virtual_New_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr, 100665698);
			AsnEncodedData.NativeMethodInfoPtr_Default_Internal_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr, 100665699);
			AsnEncodedData.NativeMethodInfoPtr_BasicConstraintsExtension_Internal_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr, 100665700);
			AsnEncodedData.NativeMethodInfoPtr_EnhancedKeyUsageExtension_Internal_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr, 100665701);
			AsnEncodedData.NativeMethodInfoPtr_KeyUsageExtension_Internal_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr, 100665702);
			AsnEncodedData.NativeMethodInfoPtr_SubjectKeyIdentifierExtension_Internal_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr, 100665703);
			AsnEncodedData.NativeMethodInfoPtr_SubjectAltName_Internal_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr, 100665704);
			AsnEncodedData.NativeMethodInfoPtr_NetscapeCertType_Internal_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsnEncodedData>.NativeClassPtr, 100665705);
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x0000257C File Offset: 0x0000077C
		public AsnEncodedData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x060012C0 RID: 4800 RVA: 0x00060FE4 File Offset: 0x0005F1E4
		// (set) Token: 0x060012C1 RID: 4801 RVA: 0x00061018 File Offset: 0x0005F218
		public unsafe Oid _oid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsnEncodedData.NativeFieldInfoPtr__oid);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Oid>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsnEncodedData.NativeFieldInfoPtr__oid), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x060012C2 RID: 4802 RVA: 0x00061040 File Offset: 0x0005F240
		// (set) Token: 0x060012C3 RID: 4803 RVA: 0x00061074 File Offset: 0x0005F274
		public unsafe Il2CppStructArray<byte> _raw
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsnEncodedData.NativeFieldInfoPtr__raw);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsnEncodedData.NativeFieldInfoPtr__raw), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000EE3 RID: 3811
		private static readonly IntPtr NativeFieldInfoPtr__oid;

		// Token: 0x04000EE4 RID: 3812
		private static readonly IntPtr NativeFieldInfoPtr__raw;

		// Token: 0x04000EE5 RID: 3813
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04000EE6 RID: 3814
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000EE7 RID: 3815
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Oid_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000EE8 RID: 3816
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AsnEncodedData_0;

		// Token: 0x04000EE9 RID: 3817
		private static readonly IntPtr NativeMethodInfoPtr_get_Oid_Public_get_Oid_0;

		// Token: 0x04000EEA RID: 3818
		private static readonly IntPtr NativeMethodInfoPtr_set_Oid_Public_set_Void_Oid_0;

		// Token: 0x04000EEB RID: 3819
		private static readonly IntPtr NativeMethodInfoPtr_get_RawData_Public_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000EEC RID: 3820
		private static readonly IntPtr NativeMethodInfoPtr_set_RawData_Public_set_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000EED RID: 3821
		private static readonly IntPtr NativeMethodInfoPtr_CopyFrom_Public_Virtual_New_Void_AsnEncodedData_0;

		// Token: 0x04000EEE RID: 3822
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Virtual_New_String_Boolean_0;

		// Token: 0x04000EEF RID: 3823
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Internal_Virtual_New_String_Boolean_0;

		// Token: 0x04000EF0 RID: 3824
		private static readonly IntPtr NativeMethodInfoPtr_Default_Internal_String_Boolean_0;

		// Token: 0x04000EF1 RID: 3825
		private static readonly IntPtr NativeMethodInfoPtr_BasicConstraintsExtension_Internal_String_Boolean_0;

		// Token: 0x04000EF2 RID: 3826
		private static readonly IntPtr NativeMethodInfoPtr_EnhancedKeyUsageExtension_Internal_String_Boolean_0;

		// Token: 0x04000EF3 RID: 3827
		private static readonly IntPtr NativeMethodInfoPtr_KeyUsageExtension_Internal_String_Boolean_0;

		// Token: 0x04000EF4 RID: 3828
		private static readonly IntPtr NativeMethodInfoPtr_SubjectKeyIdentifierExtension_Internal_String_Boolean_0;

		// Token: 0x04000EF5 RID: 3829
		private static readonly IntPtr NativeMethodInfoPtr_SubjectAltName_Internal_String_Boolean_0;

		// Token: 0x04000EF6 RID: 3830
		private static readonly IntPtr NativeMethodInfoPtr_NetscapeCertType_Internal_String_Boolean_0;
	}
}
