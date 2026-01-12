using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Net.Security;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Net.Http
{
	// Token: 0x02000004 RID: 4
	public class IMonoHttpClientHandler : Il2CppObjectBase
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000028AC File Offset: 0x00000AAC
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002910 File Offset: 0x00000B10
		public unsafe virtual SslClientAuthenticationOptions SslOptions
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMonoHttpClientHandler.NativeMethodInfoPtr_get_SslOptions_Public_Abstract_Virtual_New_get_SslClientAuthenticationOptions_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SslClientAuthenticationOptions>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMonoHttpClientHandler.NativeMethodInfoPtr_set_SslOptions_Public_Abstract_Virtual_New_set_Void_SslClientAuthenticationOptions_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002974 File Offset: 0x00000B74
		[CallerCount(0)]
		public unsafe virtual Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMonoHttpClientHandler.NativeMethodInfoPtr_SendAsync_Public_Abstract_Virtual_New_Task_1_HttpResponseMessage_HttpRequestMessage_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<HttpResponseMessage>>(intPtr3) : null;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002A0C File Offset: 0x00000C0C
		[CallerCount(0)]
		public unsafe virtual void SetWebRequestTimeout(TimeSpan timeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMonoHttpClientHandler.NativeMethodInfoPtr_SetWebRequestTimeout_Public_Abstract_Virtual_New_Void_TimeSpan_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002A6C File Offset: 0x00000C6C
		// Note: this type is marked as 'beforefieldinit'.
		static IMonoHttpClientHandler()
		{
			Il2CppClassPointerStore<IMonoHttpClientHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http", "IMonoHttpClientHandler");
			IMonoHttpClientHandler.NativeMethodInfoPtr_get_SslOptions_Public_Abstract_Virtual_New_get_SslClientAuthenticationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMonoHttpClientHandler>.NativeClassPtr, 100663311);
			IMonoHttpClientHandler.NativeMethodInfoPtr_set_SslOptions_Public_Abstract_Virtual_New_set_Void_SslClientAuthenticationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMonoHttpClientHandler>.NativeClassPtr, 100663312);
			IMonoHttpClientHandler.NativeMethodInfoPtr_SendAsync_Public_Abstract_Virtual_New_Task_1_HttpResponseMessage_HttpRequestMessage_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMonoHttpClientHandler>.NativeClassPtr, 100663313);
			IMonoHttpClientHandler.NativeMethodInfoPtr_SetWebRequestTimeout_Public_Abstract_Virtual_New_Void_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMonoHttpClientHandler>.NativeClassPtr, 100663314);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002AE2 File Offset: 0x00000CE2
		public IMonoHttpClientHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_get_SslOptions_Public_Abstract_Virtual_New_get_SslClientAuthenticationOptions_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_set_SslOptions_Public_Abstract_Virtual_New_set_Void_SslClientAuthenticationOptions_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_SendAsync_Public_Abstract_Virtual_New_Task_1_HttpResponseMessage_HttpRequestMessage_CancellationToken_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_SetWebRequestTimeout_Public_Abstract_Virtual_New_Void_TimeSpan_0;
	}
}
