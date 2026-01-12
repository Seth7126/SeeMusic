using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Security.Cryptography.X509Certificates;

namespace Il2CppMono.Security.Interface
{
	// Token: 0x02000040 RID: 64
	public sealed class MonoRemoteCertificateValidationCallback : MulticastDelegate
	{
		// Token: 0x060002F9 RID: 761 RVA: 0x0000FE68 File Offset: 0x0000E068
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1106330, RefRangeEnd = 1106331, XrefRangeStart = 1106323, XrefRangeEnd = 1106330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoRemoteCertificateValidationCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoRemoteCertificateValidationCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoRemoteCertificateValidationCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0000FEE0 File Offset: 0x0000E0E0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 560413, RefRangeEnd = 560416, XrefRangeStart = 560413, XrefRangeEnd = 560416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Invoke(string targetHost, X509Certificate certificate, X509Chain chain, MonoSslPolicyErrors sslPolicyErrors)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(targetHost);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(certificate);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chain);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sslPolicyErrors;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoRemoteCertificateValidationCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_String_X509Certificate_X509Chain_MonoSslPolicyErrors_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0000FF8C File Offset: 0x0000E18C
		// Note: this type is marked as 'beforefieldinit'.
		static MonoRemoteCertificateValidationCallback()
		{
			Il2CppClassPointerStore<MonoRemoteCertificateValidationCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("Mono.Security.dll", "Mono.Security.Interface", "MonoRemoteCertificateValidationCallback");
			MonoRemoteCertificateValidationCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoRemoteCertificateValidationCallback>.NativeClassPtr, 100663630);
			MonoRemoteCertificateValidationCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_String_X509Certificate_X509Chain_MonoSslPolicyErrors_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoRemoteCertificateValidationCallback>.NativeClassPtr, 100663631);
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000FFDA File Offset: 0x0000E1DA
		public MonoRemoteCertificateValidationCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0000FFE3 File Offset: 0x0000E1E3
		public static implicit operator MonoRemoteCertificateValidationCallback(Func<string, X509Certificate, X509Chain, MonoSslPolicyErrors, bool> A_0)
		{
			return DelegateSupport.ConvertDelegate<MonoRemoteCertificateValidationCallback>(A_0);
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0000FFEB File Offset: 0x0000E1EB
		public static MonoRemoteCertificateValidationCallback operator +(MonoRemoteCertificateValidationCallback A_0, MonoRemoteCertificateValidationCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<MonoRemoteCertificateValidationCallback>();
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000FFF9 File Offset: 0x0000E1F9
		public static MonoRemoteCertificateValidationCallback operator -(MonoRemoteCertificateValidationCallback A_0, MonoRemoteCertificateValidationCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<MonoRemoteCertificateValidationCallback>();
			}
			return delegate2;
		}

		// Token: 0x0400032D RID: 813
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x0400032E RID: 814
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_String_X509Certificate_X509Chain_MonoSslPolicyErrors_0;
	}
}
