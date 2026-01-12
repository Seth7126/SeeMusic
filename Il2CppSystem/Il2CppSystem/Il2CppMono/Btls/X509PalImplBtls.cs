using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.Win32.SafeHandles;
using Il2CppMono.Security.Interface;
using Il2CppSystem.Security.Cryptography.X509Certificates;

namespace Il2CppMono.Btls
{
	// Token: 0x020000A7 RID: 167
	public class X509PalImplBtls : X509PalImpl
	{
		// Token: 0x06000689 RID: 1673 RVA: 0x00022B2C File Offset: 0x00020D2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 566545, RefRangeEnd = 566546, XrefRangeStart = 566530, XrefRangeEnd = 566545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509PalImplBtls(MonoTlsProvider provider)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509PalImplBtls>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509PalImplBtls.NativeMethodInfoPtr__ctor_Public_Void_MonoTlsProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x00022B90 File Offset: 0x00020D90
		public unsafe MonoBtlsProvider Provider
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509PalImplBtls.NativeMethodInfoPtr_get_Provider_Private_get_MonoBtlsProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsProvider>(intPtr3) : null;
			}
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x00022BE8 File Offset: 0x00020DE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566546, XrefRangeEnd = 566547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override X509CertificateImpl Import(Il2CppStructArray<byte> data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509PalImplBtls.NativeMethodInfoPtr_Import_Public_Virtual_X509CertificateImpl_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509CertificateImpl>(intPtr3) : null;
			}
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00022C60 File Offset: 0x00020E60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566547, XrefRangeEnd = 566549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override X509Certificate2Impl Import(Il2CppStructArray<byte> data, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(password);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyStorageFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509PalImplBtls.NativeMethodInfoPtr_Import_Public_Virtual_X509Certificate2Impl_Il2CppStructArray_1_Byte_SafePasswordHandle_X509KeyStorageFlags_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate2Impl>(intPtr3) : null;
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x00022D04 File Offset: 0x00020F04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566549, XrefRangeEnd = 566551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override X509Certificate2Impl Import(X509Certificate cert)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cert);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509PalImplBtls.NativeMethodInfoPtr_Import_Public_Virtual_X509Certificate2Impl_X509Certificate_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate2Impl>(intPtr3) : null;
			}
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x00022D7C File Offset: 0x00020F7C
		// Note: this type is marked as 'beforefieldinit'.
		static X509PalImplBtls()
		{
			Il2CppClassPointerStore<X509PalImplBtls>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "X509PalImplBtls");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X509PalImplBtls>.NativeClassPtr);
			X509PalImplBtls.NativeFieldInfoPtr_field_Private_MonoBtlsProvider_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509PalImplBtls>.NativeClassPtr, "<Provider>k__BackingField");
			X509PalImplBtls.NativeMethodInfoPtr__ctor_Public_Void_MonoTlsProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509PalImplBtls>.NativeClassPtr, 100664102);
			X509PalImplBtls.NativeMethodInfoPtr_get_Provider_Private_get_MonoBtlsProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509PalImplBtls>.NativeClassPtr, 100664103);
			X509PalImplBtls.NativeMethodInfoPtr_Import_Public_Virtual_X509CertificateImpl_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509PalImplBtls>.NativeClassPtr, 100664104);
			X509PalImplBtls.NativeMethodInfoPtr_Import_Public_Virtual_X509Certificate2Impl_Il2CppStructArray_1_Byte_SafePasswordHandle_X509KeyStorageFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509PalImplBtls>.NativeClassPtr, 100664105);
			X509PalImplBtls.NativeMethodInfoPtr_Import_Public_Virtual_X509Certificate2Impl_X509Certificate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509PalImplBtls>.NativeClassPtr, 100664106);
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00002CE8 File Offset: 0x00000EE8
		public X509PalImplBtls(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x00022E24 File Offset: 0x00021024
		// (set) Token: 0x06000691 RID: 1681 RVA: 0x00022E58 File Offset: 0x00021058
		public unsafe MonoBtlsProvider field_Private_MonoBtlsProvider_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509PalImplBtls.NativeFieldInfoPtr_field_Private_MonoBtlsProvider_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoBtlsProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509PalImplBtls.NativeFieldInfoPtr_field_Private_MonoBtlsProvider_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004F6 RID: 1270
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MonoBtlsProvider_0;

		// Token: 0x040004F7 RID: 1271
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MonoTlsProvider_0;

		// Token: 0x040004F8 RID: 1272
		private static readonly IntPtr NativeMethodInfoPtr_get_Provider_Private_get_MonoBtlsProvider_0;

		// Token: 0x040004F9 RID: 1273
		private static readonly IntPtr NativeMethodInfoPtr_Import_Public_Virtual_X509CertificateImpl_Il2CppStructArray_1_Byte_0;

		// Token: 0x040004FA RID: 1274
		private static readonly IntPtr NativeMethodInfoPtr_Import_Public_Virtual_X509Certificate2Impl_Il2CppStructArray_1_Byte_SafePasswordHandle_X509KeyStorageFlags_0;

		// Token: 0x040004FB RID: 1275
		private static readonly IntPtr NativeMethodInfoPtr_Import_Public_Virtual_X509Certificate2Impl_X509Certificate_0;
	}
}
