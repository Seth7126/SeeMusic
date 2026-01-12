using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.Win32.SafeHandles;
using Il2CppMono;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x020003E4 RID: 996
	public static class X509Helper : Object
	{
		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x060030C0 RID: 12480 RVA: 0x001124DC File Offset: 0x001106DC
		public unsafe static ISystemCertificateProvider CertificateProvider
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1316115, RefRangeEnd = 1316121, XrefRangeStart = 1316093, XrefRangeEnd = 1316115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Helper.NativeMethodInfoPtr_get_CertificateProvider_Private_Static_get_ISystemCertificateProvider_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISystemCertificateProvider>(intPtr3) : null;
			}
		}

		// Token: 0x060030C1 RID: 12481 RVA: 0x00112524 File Offset: 0x00110724
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316121, XrefRangeEnd = 1316127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static X509CertificateImpl InitFromCertificate(X509Certificate cert)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cert);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Helper.NativeMethodInfoPtr_InitFromCertificate_Public_Static_X509CertificateImpl_X509Certificate_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509CertificateImpl>(intPtr3) : null;
			}
		}

		// Token: 0x060030C2 RID: 12482 RVA: 0x00112584 File Offset: 0x00110784
		[CallerCount(0)]
		public unsafe static X509CertificateImpl InitFromCertificate(X509CertificateImpl impl)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(impl);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Helper.NativeMethodInfoPtr_InitFromCertificate_Public_Static_X509CertificateImpl_X509CertificateImpl_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509CertificateImpl>(intPtr3) : null;
			}
		}

		// Token: 0x060030C3 RID: 12483 RVA: 0x001125E4 File Offset: 0x001107E4
		[CallerCount(0)]
		public unsafe static bool IsValid(X509CertificateImpl impl)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(impl);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Helper.NativeMethodInfoPtr_IsValid_Public_Static_Boolean_X509CertificateImpl_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060030C4 RID: 12484 RVA: 0x0011263C File Offset: 0x0011083C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1316127, RefRangeEnd = 1316128, XrefRangeStart = 1316127, XrefRangeEnd = 1316127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowIfContextInvalid(X509CertificateImpl impl)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(impl);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Helper.NativeMethodInfoPtr_ThrowIfContextInvalid_Internal_Static_Void_X509CertificateImpl_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060030C5 RID: 12485 RVA: 0x00112688 File Offset: 0x00110888
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1316135, RefRangeEnd = 1316144, XrefRangeStart = 1316128, XrefRangeEnd = 1316135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception GetInvalidContextException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Helper.NativeMethodInfoPtr_GetInvalidContextException_Internal_Static_Exception_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060030C6 RID: 12486 RVA: 0x001126D0 File Offset: 0x001108D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316144, XrefRangeEnd = 1316150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static X509CertificateImpl Import(Il2CppStructArray<byte> rawData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rawData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Helper.NativeMethodInfoPtr_Import_Public_Static_X509CertificateImpl_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509CertificateImpl>(intPtr3) : null;
			}
		}

		// Token: 0x060030C7 RID: 12487 RVA: 0x00112730 File Offset: 0x00110930
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1316154, RefRangeEnd = 1316155, XrefRangeStart = 1316150, XrefRangeEnd = 1316154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static X509CertificateImpl Import(Il2CppStructArray<byte> rawData, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rawData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(password);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyStorageFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Helper.NativeMethodInfoPtr_Import_Public_Static_X509CertificateImpl_Il2CppStructArray_1_Byte_SafePasswordHandle_X509KeyStorageFlags_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509CertificateImpl>(intPtr3) : null;
		}

		// Token: 0x060030C8 RID: 12488 RVA: 0x001127BC File Offset: 0x001109BC
		// Note: this type is marked as 'beforefieldinit'.
		static X509Helper()
		{
			Il2CppClassPointerStore<X509Helper>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography.X509Certificates", "X509Helper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X509Helper>.NativeClassPtr);
			X509Helper.NativeMethodInfoPtr_get_CertificateProvider_Private_Static_get_ISystemCertificateProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Helper>.NativeClassPtr, 100670168);
			X509Helper.NativeMethodInfoPtr_InitFromCertificate_Public_Static_X509CertificateImpl_X509Certificate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Helper>.NativeClassPtr, 100670169);
			X509Helper.NativeMethodInfoPtr_InitFromCertificate_Public_Static_X509CertificateImpl_X509CertificateImpl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Helper>.NativeClassPtr, 100670170);
			X509Helper.NativeMethodInfoPtr_IsValid_Public_Static_Boolean_X509CertificateImpl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Helper>.NativeClassPtr, 100670171);
			X509Helper.NativeMethodInfoPtr_ThrowIfContextInvalid_Internal_Static_Void_X509CertificateImpl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Helper>.NativeClassPtr, 100670172);
			X509Helper.NativeMethodInfoPtr_GetInvalidContextException_Internal_Static_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Helper>.NativeClassPtr, 100670173);
			X509Helper.NativeMethodInfoPtr_Import_Public_Static_X509CertificateImpl_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Helper>.NativeClassPtr, 100670174);
			X509Helper.NativeMethodInfoPtr_Import_Public_Static_X509CertificateImpl_Il2CppStructArray_1_Byte_SafePasswordHandle_X509KeyStorageFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Helper>.NativeClassPtr, 100670175);
		}

		// Token: 0x060030C9 RID: 12489 RVA: 0x0000215C File Offset: 0x0000035C
		public X509Helper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002A6F RID: 10863
		private static readonly IntPtr NativeMethodInfoPtr_get_CertificateProvider_Private_Static_get_ISystemCertificateProvider_0;

		// Token: 0x04002A70 RID: 10864
		private static readonly IntPtr NativeMethodInfoPtr_InitFromCertificate_Public_Static_X509CertificateImpl_X509Certificate_0;

		// Token: 0x04002A71 RID: 10865
		private static readonly IntPtr NativeMethodInfoPtr_InitFromCertificate_Public_Static_X509CertificateImpl_X509CertificateImpl_0;

		// Token: 0x04002A72 RID: 10866
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Static_Boolean_X509CertificateImpl_0;

		// Token: 0x04002A73 RID: 10867
		private static readonly IntPtr NativeMethodInfoPtr_ThrowIfContextInvalid_Internal_Static_Void_X509CertificateImpl_0;

		// Token: 0x04002A74 RID: 10868
		private static readonly IntPtr NativeMethodInfoPtr_GetInvalidContextException_Internal_Static_Exception_0;

		// Token: 0x04002A75 RID: 10869
		private static readonly IntPtr NativeMethodInfoPtr_Import_Public_Static_X509CertificateImpl_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002A76 RID: 10870
		private static readonly IntPtr NativeMethodInfoPtr_Import_Public_Static_X509CertificateImpl_Il2CppStructArray_1_Byte_SafePasswordHandle_X509KeyStorageFlags_0;
	}
}
