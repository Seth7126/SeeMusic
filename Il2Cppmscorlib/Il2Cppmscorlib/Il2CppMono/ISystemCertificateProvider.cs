using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.Win32.SafeHandles;
using Il2CppSystem.Security.Cryptography.X509Certificates;

namespace Il2CppMono
{
	// Token: 0x02000030 RID: 48
	public class ISystemCertificateProvider : Il2CppObjectBase
	{
		// Token: 0x060000AC RID: 172 RVA: 0x00006688 File Offset: 0x00004888
		[CallerCount(0)]
		public unsafe virtual X509CertificateImpl Import(Il2CppStructArray<byte> data, CertificateImportFlags importFlags = CertificateImportFlags.None)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref importFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISystemCertificateProvider.NativeMethodInfoPtr_Import_Public_Abstract_Virtual_New_X509CertificateImpl_Il2CppStructArray_1_Byte_CertificateImportFlags_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509CertificateImpl>(intPtr3) : null;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00006714 File Offset: 0x00004914
		[CallerCount(0)]
		public unsafe virtual X509CertificateImpl Import(Il2CppStructArray<byte> data, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags, CertificateImportFlags importFlags = CertificateImportFlags.None)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(password);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyStorageFlags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref importFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISystemCertificateProvider.NativeMethodInfoPtr_Import_Public_Abstract_Virtual_New_X509CertificateImpl_Il2CppStructArray_1_Byte_SafePasswordHandle_X509KeyStorageFlags_CertificateImportFlags_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509CertificateImpl>(intPtr3) : null;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000067CC File Offset: 0x000049CC
		[CallerCount(0)]
		public unsafe virtual X509CertificateImpl Import(X509Certificate cert, CertificateImportFlags importFlags = CertificateImportFlags.None)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cert);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref importFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISystemCertificateProvider.NativeMethodInfoPtr_Import_Public_Abstract_Virtual_New_X509CertificateImpl_X509Certificate_CertificateImportFlags_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509CertificateImpl>(intPtr3) : null;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00006858 File Offset: 0x00004A58
		// Note: this type is marked as 'beforefieldinit'.
		static ISystemCertificateProvider()
		{
			Il2CppClassPointerStore<ISystemCertificateProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono", "ISystemCertificateProvider");
			ISystemCertificateProvider.NativeMethodInfoPtr_Import_Public_Abstract_Virtual_New_X509CertificateImpl_Il2CppStructArray_1_Byte_CertificateImportFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISystemCertificateProvider>.NativeClassPtr, 100663391);
			ISystemCertificateProvider.NativeMethodInfoPtr_Import_Public_Abstract_Virtual_New_X509CertificateImpl_Il2CppStructArray_1_Byte_SafePasswordHandle_X509KeyStorageFlags_CertificateImportFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISystemCertificateProvider>.NativeClassPtr, 100663392);
			ISystemCertificateProvider.NativeMethodInfoPtr_Import_Public_Abstract_Virtual_New_X509CertificateImpl_X509Certificate_CertificateImportFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISystemCertificateProvider>.NativeClassPtr, 100663393);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000068BA File Offset: 0x00004ABA
		public ISystemCertificateProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001C1 RID: 449
		private static readonly IntPtr NativeMethodInfoPtr_Import_Public_Abstract_Virtual_New_X509CertificateImpl_Il2CppStructArray_1_Byte_CertificateImportFlags_0;

		// Token: 0x040001C2 RID: 450
		private static readonly IntPtr NativeMethodInfoPtr_Import_Public_Abstract_Virtual_New_X509CertificateImpl_Il2CppStructArray_1_Byte_SafePasswordHandle_X509KeyStorageFlags_CertificateImportFlags_0;

		// Token: 0x040001C3 RID: 451
		private static readonly IntPtr NativeMethodInfoPtr_Import_Public_Abstract_Virtual_New_X509CertificateImpl_X509Certificate_CertificateImportFlags_0;
	}
}
