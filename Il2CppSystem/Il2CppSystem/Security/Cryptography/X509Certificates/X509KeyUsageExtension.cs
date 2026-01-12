using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x02000165 RID: 357
	public sealed class X509KeyUsageExtension : X509Extension
	{
		// Token: 0x0600149A RID: 5274 RVA: 0x0006AD88 File Offset: 0x00068F88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 587770, XrefRangeEnd = 587781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509KeyUsageExtension()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509KeyUsageExtension>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509KeyUsageExtension.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600149B RID: 5275 RVA: 0x0006ADD4 File Offset: 0x00068FD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 587793, RefRangeEnd = 587794, XrefRangeStart = 587781, XrefRangeEnd = 587793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509KeyUsageExtension(AsnEncodedData encodedKeyUsage, bool critical)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509KeyUsageExtension>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(encodedKeyUsage);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref critical;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509KeyUsageExtension.NativeMethodInfoPtr__ctor_Public_Void_AsnEncodedData_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600149C RID: 5276 RVA: 0x0006AE4C File Offset: 0x0006904C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 587794, XrefRangeEnd = 587807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509KeyUsageExtension(X509KeyUsageFlags keyUsages, bool critical)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509KeyUsageExtension>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyUsages;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref critical;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509KeyUsageExtension.NativeMethodInfoPtr__ctor_Public_Void_X509KeyUsageFlags_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x0600149D RID: 5277 RVA: 0x0006AEBC File Offset: 0x000690BC
		public unsafe X509KeyUsageFlags KeyUsages
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 587807, RefRangeEnd = 587810, XrefRangeStart = 587807, XrefRangeEnd = 587807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509KeyUsageExtension.NativeMethodInfoPtr_get_KeyUsages_Public_get_X509KeyUsageFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600149E RID: 5278 RVA: 0x0006AF0C File Offset: 0x0006910C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 587810, XrefRangeEnd = 587825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CopyFrom(AsnEncodedData asnEncodedData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asnEncodedData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509KeyUsageExtension.NativeMethodInfoPtr_CopyFrom_Public_Virtual_Void_AsnEncodedData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600149F RID: 5279 RVA: 0x0006AF68 File Offset: 0x00069168
		[CallerCount(0)]
		public unsafe X509KeyUsageFlags GetValidFlags(X509KeyUsageFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509KeyUsageExtension.NativeMethodInfoPtr_GetValidFlags_Internal_X509KeyUsageFlags_X509KeyUsageFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060014A0 RID: 5280 RVA: 0x0006AFCC File Offset: 0x000691CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 587833, RefRangeEnd = 587835, XrefRangeStart = 587825, XrefRangeEnd = 587833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AsnDecodeStatus Decode(Il2CppStructArray<byte> extension)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(extension);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509KeyUsageExtension.NativeMethodInfoPtr_Decode_Internal_AsnDecodeStatus_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060014A1 RID: 5281 RVA: 0x0006B034 File Offset: 0x00069234
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 587849, RefRangeEnd = 587850, XrefRangeStart = 587835, XrefRangeEnd = 587849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> Encode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509KeyUsageExtension.NativeMethodInfoPtr_Encode_Internal_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x060014A2 RID: 5282 RVA: 0x0006B08C File Offset: 0x0006928C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 587850, XrefRangeEnd = 587930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString(bool multiLine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref multiLine;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509KeyUsageExtension.NativeMethodInfoPtr_ToString_Internal_Virtual_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060014A3 RID: 5283 RVA: 0x0006B0EC File Offset: 0x000692EC
		// Note: this type is marked as 'beforefieldinit'.
		static X509KeyUsageExtension()
		{
			Il2CppClassPointerStore<X509KeyUsageExtension>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Security.Cryptography.X509Certificates", "X509KeyUsageExtension");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X509KeyUsageExtension>.NativeClassPtr);
			X509KeyUsageExtension.NativeFieldInfoPtr_oid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509KeyUsageExtension>.NativeClassPtr, "oid");
			X509KeyUsageExtension.NativeFieldInfoPtr_friendlyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509KeyUsageExtension>.NativeClassPtr, "friendlyName");
			X509KeyUsageExtension.NativeFieldInfoPtr_all = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509KeyUsageExtension>.NativeClassPtr, "all");
			X509KeyUsageExtension.NativeFieldInfoPtr__keyUsages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509KeyUsageExtension>.NativeClassPtr, "_keyUsages");
			X509KeyUsageExtension.NativeFieldInfoPtr__status = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509KeyUsageExtension>.NativeClassPtr, "_status");
			X509KeyUsageExtension.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509KeyUsageExtension>.NativeClassPtr, 100665991);
			X509KeyUsageExtension.NativeMethodInfoPtr__ctor_Public_Void_AsnEncodedData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509KeyUsageExtension>.NativeClassPtr, 100665992);
			X509KeyUsageExtension.NativeMethodInfoPtr__ctor_Public_Void_X509KeyUsageFlags_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509KeyUsageExtension>.NativeClassPtr, 100665993);
			X509KeyUsageExtension.NativeMethodInfoPtr_get_KeyUsages_Public_get_X509KeyUsageFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509KeyUsageExtension>.NativeClassPtr, 100665994);
			X509KeyUsageExtension.NativeMethodInfoPtr_CopyFrom_Public_Virtual_Void_AsnEncodedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509KeyUsageExtension>.NativeClassPtr, 100665995);
			X509KeyUsageExtension.NativeMethodInfoPtr_GetValidFlags_Internal_X509KeyUsageFlags_X509KeyUsageFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509KeyUsageExtension>.NativeClassPtr, 100665996);
			X509KeyUsageExtension.NativeMethodInfoPtr_Decode_Internal_AsnDecodeStatus_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509KeyUsageExtension>.NativeClassPtr, 100665997);
			X509KeyUsageExtension.NativeMethodInfoPtr_Encode_Internal_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509KeyUsageExtension>.NativeClassPtr, 100665998);
			X509KeyUsageExtension.NativeMethodInfoPtr_ToString_Internal_Virtual_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509KeyUsageExtension>.NativeClassPtr, 100665999);
		}

		// Token: 0x060014A4 RID: 5284 RVA: 0x000620F0 File Offset: 0x000602F0
		public X509KeyUsageExtension(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x060014A5 RID: 5285 RVA: 0x0006B234 File Offset: 0x00069434
		// (set) Token: 0x060014A6 RID: 5286 RVA: 0x0006B254 File Offset: 0x00069454
		public unsafe static string oid
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X509KeyUsageExtension.NativeFieldInfoPtr_oid, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X509KeyUsageExtension.NativeFieldInfoPtr_oid, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x060014A7 RID: 5287 RVA: 0x0006B26C File Offset: 0x0006946C
		// (set) Token: 0x060014A8 RID: 5288 RVA: 0x0006B28C File Offset: 0x0006948C
		public unsafe static string friendlyName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X509KeyUsageExtension.NativeFieldInfoPtr_friendlyName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X509KeyUsageExtension.NativeFieldInfoPtr_friendlyName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x060014A9 RID: 5289 RVA: 0x0006B2A4 File Offset: 0x000694A4
		// (set) Token: 0x060014AA RID: 5290 RVA: 0x0006B2C2 File Offset: 0x000694C2
		public unsafe static X509KeyUsageFlags all
		{
			get
			{
				X509KeyUsageFlags x509KeyUsageFlags;
				IL2CPP.il2cpp_field_static_get_value(X509KeyUsageExtension.NativeFieldInfoPtr_all, (void*)(&x509KeyUsageFlags));
				return x509KeyUsageFlags;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X509KeyUsageExtension.NativeFieldInfoPtr_all, (void*)(&value));
			}
		}

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x060014AB RID: 5291 RVA: 0x0006B2D4 File Offset: 0x000694D4
		// (set) Token: 0x060014AC RID: 5292 RVA: 0x0006B2FC File Offset: 0x000694FC
		public unsafe X509KeyUsageFlags _keyUsages
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509KeyUsageExtension.NativeFieldInfoPtr__keyUsages);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509KeyUsageExtension.NativeFieldInfoPtr__keyUsages)) = value;
			}
		}

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x060014AD RID: 5293 RVA: 0x0006B320 File Offset: 0x00069520
		// (set) Token: 0x060014AE RID: 5294 RVA: 0x0006B348 File Offset: 0x00069548
		public unsafe AsnDecodeStatus _status
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509KeyUsageExtension.NativeFieldInfoPtr__status);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509KeyUsageExtension.NativeFieldInfoPtr__status)) = value;
			}
		}

		// Token: 0x040010C9 RID: 4297
		private static readonly IntPtr NativeFieldInfoPtr_oid;

		// Token: 0x040010CA RID: 4298
		private static readonly IntPtr NativeFieldInfoPtr_friendlyName;

		// Token: 0x040010CB RID: 4299
		private static readonly IntPtr NativeFieldInfoPtr_all;

		// Token: 0x040010CC RID: 4300
		private static readonly IntPtr NativeFieldInfoPtr__keyUsages;

		// Token: 0x040010CD RID: 4301
		private static readonly IntPtr NativeFieldInfoPtr__status;

		// Token: 0x040010CE RID: 4302
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040010CF RID: 4303
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AsnEncodedData_Boolean_0;

		// Token: 0x040010D0 RID: 4304
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_X509KeyUsageFlags_Boolean_0;

		// Token: 0x040010D1 RID: 4305
		private static readonly IntPtr NativeMethodInfoPtr_get_KeyUsages_Public_get_X509KeyUsageFlags_0;

		// Token: 0x040010D2 RID: 4306
		private static readonly IntPtr NativeMethodInfoPtr_CopyFrom_Public_Virtual_Void_AsnEncodedData_0;

		// Token: 0x040010D3 RID: 4307
		private static readonly IntPtr NativeMethodInfoPtr_GetValidFlags_Internal_X509KeyUsageFlags_X509KeyUsageFlags_0;

		// Token: 0x040010D4 RID: 4308
		private static readonly IntPtr NativeMethodInfoPtr_Decode_Internal_AsnDecodeStatus_Il2CppStructArray_1_Byte_0;

		// Token: 0x040010D5 RID: 4309
		private static readonly IntPtr NativeMethodInfoPtr_Encode_Internal_Il2CppStructArray_1_Byte_0;

		// Token: 0x040010D6 RID: 4310
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Internal_Virtual_String_Boolean_0;
	}
}
