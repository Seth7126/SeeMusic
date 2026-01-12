using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Security.Cryptography.X509Certificates;

namespace Il2CppSystem.Net.Security
{
	// Token: 0x0200027B RID: 635
	public sealed class LocalCertSelectionCallback : MulticastDelegate
	{
		// Token: 0x06002618 RID: 9752 RVA: 0x000BD8FC File Offset: 0x000BBAFC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 605815, RefRangeEnd = 605819, XrefRangeStart = 605808, XrefRangeEnd = 605815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalCertSelectionCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LocalCertSelectionCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalCertSelectionCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002619 RID: 9753 RVA: 0x000BD974 File Offset: 0x000BBB74
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 560413, RefRangeEnd = 560416, XrefRangeStart = 560413, XrefRangeEnd = 560416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509Certificate Invoke(string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, Il2CppStringArray acceptableIssuers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(targetHost);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(localCertificates);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(remoteCertificate);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(acceptableIssuers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalCertSelectionCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_X509Certificate_String_X509CertificateCollection_X509Certificate_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate>(intPtr3) : null;
		}

		// Token: 0x0600261A RID: 9754 RVA: 0x000BDA2C File Offset: 0x000BBC2C
		// Note: this type is marked as 'beforefieldinit'.
		static LocalCertSelectionCallback()
		{
			Il2CppClassPointerStore<LocalCertSelectionCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Security", "LocalCertSelectionCallback");
			LocalCertSelectionCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalCertSelectionCallback>.NativeClassPtr, 100667800);
			LocalCertSelectionCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_X509Certificate_String_X509CertificateCollection_X509Certificate_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalCertSelectionCallback>.NativeClassPtr, 100667801);
		}

		// Token: 0x0600261B RID: 9755 RVA: 0x00003A93 File Offset: 0x00001C93
		public LocalCertSelectionCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600261C RID: 9756 RVA: 0x000BDA7A File Offset: 0x000BBC7A
		public static implicit operator LocalCertSelectionCallback(Func<string, X509CertificateCollection, X509Certificate, Il2CppStringArray, X509Certificate> A_0)
		{
			return DelegateSupport.ConvertDelegate<LocalCertSelectionCallback>(A_0);
		}

		// Token: 0x0600261D RID: 9757 RVA: 0x000BDA82 File Offset: 0x000BBC82
		public static LocalCertSelectionCallback operator +(LocalCertSelectionCallback A_0, LocalCertSelectionCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<LocalCertSelectionCallback>();
		}

		// Token: 0x0600261E RID: 9758 RVA: 0x000BDA90 File Offset: 0x000BBC90
		public static LocalCertSelectionCallback operator -(LocalCertSelectionCallback A_0, LocalCertSelectionCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<LocalCertSelectionCallback>();
			}
			return delegate2;
		}

		// Token: 0x04001E68 RID: 7784
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04001E69 RID: 7785
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_X509Certificate_String_X509CertificateCollection_X509Certificate_Il2CppStringArray_0;
	}
}
