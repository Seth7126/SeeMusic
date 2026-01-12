using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Security.Cryptography.X509Certificates;

namespace Il2CppSystem.Net.Security
{
	// Token: 0x02000279 RID: 633
	public sealed class RemoteCertificateValidationCallback : MulticastDelegate
	{
		// Token: 0x06002611 RID: 9745 RVA: 0x000BD760 File Offset: 0x000BB960
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 605806, RefRangeEnd = 605808, XrefRangeStart = 605794, XrefRangeEnd = 605806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RemoteCertificateValidationCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RemoteCertificateValidationCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemoteCertificateValidationCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002612 RID: 9746 RVA: 0x000BD7D8 File Offset: 0x000BB9D8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 560413, RefRangeEnd = 560416, XrefRangeStart = 560413, XrefRangeEnd = 560416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Invoke(Object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(certificate);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chain);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sslPolicyErrors;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemoteCertificateValidationCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_Object_X509Certificate_X509Chain_SslPolicyErrors_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002613 RID: 9747 RVA: 0x000BD884 File Offset: 0x000BBA84
		// Note: this type is marked as 'beforefieldinit'.
		static RemoteCertificateValidationCallback()
		{
			Il2CppClassPointerStore<RemoteCertificateValidationCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Security", "RemoteCertificateValidationCallback");
			RemoteCertificateValidationCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemoteCertificateValidationCallback>.NativeClassPtr, 100667798);
			RemoteCertificateValidationCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_Object_X509Certificate_X509Chain_SslPolicyErrors_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemoteCertificateValidationCallback>.NativeClassPtr, 100667799);
		}

		// Token: 0x06002614 RID: 9748 RVA: 0x00003A93 File Offset: 0x00001C93
		public RemoteCertificateValidationCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002615 RID: 9749 RVA: 0x000BD8D2 File Offset: 0x000BBAD2
		public static implicit operator RemoteCertificateValidationCallback(Func<Object, X509Certificate, X509Chain, SslPolicyErrors, bool> A_0)
		{
			return DelegateSupport.ConvertDelegate<RemoteCertificateValidationCallback>(A_0);
		}

		// Token: 0x06002616 RID: 9750 RVA: 0x000BD8DA File Offset: 0x000BBADA
		public static RemoteCertificateValidationCallback operator +(RemoteCertificateValidationCallback A_0, RemoteCertificateValidationCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<RemoteCertificateValidationCallback>();
		}

		// Token: 0x06002617 RID: 9751 RVA: 0x000BD8E8 File Offset: 0x000BBAE8
		public static RemoteCertificateValidationCallback operator -(RemoteCertificateValidationCallback A_0, RemoteCertificateValidationCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<RemoteCertificateValidationCallback>();
			}
			return delegate2;
		}

		// Token: 0x04001E61 RID: 7777
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04001E62 RID: 7778
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_Object_X509Certificate_X509Chain_SslPolicyErrors_0;
	}
}
