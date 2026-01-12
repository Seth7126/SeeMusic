using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Security.Cryptography.X509Certificates;

namespace Il2CppSystem.Net.Security
{
	// Token: 0x0200027C RID: 636
	public sealed class ServerCertSelectionCallback : MulticastDelegate
	{
		// Token: 0x0600261F RID: 9759 RVA: 0x000BDAA4 File Offset: 0x000BBCA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ServerCertSelectionCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ServerCertSelectionCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServerCertSelectionCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002620 RID: 9760 RVA: 0x000BDB1C File Offset: 0x000BBD1C
		[CallerCount(0)]
		public unsafe X509Certificate Invoke(string hostName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(hostName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServerCertSelectionCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_X509Certificate_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate>(intPtr3) : null;
			}
		}

		// Token: 0x06002621 RID: 9761 RVA: 0x000BDB8C File Offset: 0x000BBD8C
		// Note: this type is marked as 'beforefieldinit'.
		static ServerCertSelectionCallback()
		{
			Il2CppClassPointerStore<ServerCertSelectionCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Security", "ServerCertSelectionCallback");
			ServerCertSelectionCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServerCertSelectionCallback>.NativeClassPtr, 100667802);
			ServerCertSelectionCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_X509Certificate_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServerCertSelectionCallback>.NativeClassPtr, 100667803);
		}

		// Token: 0x06002622 RID: 9762 RVA: 0x00003A93 File Offset: 0x00001C93
		public ServerCertSelectionCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002623 RID: 9763 RVA: 0x000BDBDA File Offset: 0x000BBDDA
		public static implicit operator ServerCertSelectionCallback(Func<string, X509Certificate> A_0)
		{
			return DelegateSupport.ConvertDelegate<ServerCertSelectionCallback>(A_0);
		}

		// Token: 0x06002624 RID: 9764 RVA: 0x000BDBE2 File Offset: 0x000BBDE2
		public static ServerCertSelectionCallback operator +(ServerCertSelectionCallback A_0, ServerCertSelectionCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<ServerCertSelectionCallback>();
		}

		// Token: 0x06002625 RID: 9765 RVA: 0x000BDBF0 File Offset: 0x000BBDF0
		public static ServerCertSelectionCallback operator -(ServerCertSelectionCallback A_0, ServerCertSelectionCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<ServerCertSelectionCallback>();
			}
			return delegate2;
		}

		// Token: 0x04001E6A RID: 7786
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04001E6B RID: 7787
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_X509Certificate_String_0;
	}
}
