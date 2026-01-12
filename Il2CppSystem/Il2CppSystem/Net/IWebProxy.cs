using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x020001D8 RID: 472
	public class IWebProxy : Il2CppObjectBase
	{
		// Token: 0x06001B3D RID: 6973 RVA: 0x0008B5C4 File Offset: 0x000897C4
		[CallerCount(0)]
		public unsafe virtual Uri GetProxy(Uri destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IWebProxy.NativeMethodInfoPtr_GetProxy_Public_Abstract_Virtual_New_Uri_Uri_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr3) : null;
			}
		}

		// Token: 0x06001B3E RID: 6974 RVA: 0x0008B63C File Offset: 0x0008983C
		[CallerCount(0)]
		public unsafe virtual bool IsBypassed(Uri host)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(host);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IWebProxy.NativeMethodInfoPtr_IsBypassed_Public_Abstract_Virtual_New_Boolean_Uri_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06001B3F RID: 6975 RVA: 0x0008B6B0 File Offset: 0x000898B0
		public unsafe virtual ICredentials Credentials
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IWebProxy.NativeMethodInfoPtr_get_Credentials_Public_Abstract_Virtual_New_get_ICredentials_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICredentials>(intPtr3) : null;
			}
		}

		// Token: 0x06001B40 RID: 6976 RVA: 0x0008B714 File Offset: 0x00089914
		// Note: this type is marked as 'beforefieldinit'.
		static IWebProxy()
		{
			Il2CppClassPointerStore<IWebProxy>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "IWebProxy");
			IWebProxy.NativeMethodInfoPtr_GetProxy_Public_Abstract_Virtual_New_Uri_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IWebProxy>.NativeClassPtr, 100666776);
			IWebProxy.NativeMethodInfoPtr_IsBypassed_Public_Abstract_Virtual_New_Boolean_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IWebProxy>.NativeClassPtr, 100666777);
			IWebProxy.NativeMethodInfoPtr_get_Credentials_Public_Abstract_Virtual_New_get_ICredentials_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IWebProxy>.NativeClassPtr, 100666778);
		}

		// Token: 0x06001B41 RID: 6977 RVA: 0x00014B1A File Offset: 0x00012D1A
		public IWebProxy(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001665 RID: 5733
		private static readonly IntPtr NativeMethodInfoPtr_GetProxy_Public_Abstract_Virtual_New_Uri_Uri_0;

		// Token: 0x04001666 RID: 5734
		private static readonly IntPtr NativeMethodInfoPtr_IsBypassed_Public_Abstract_Virtual_New_Boolean_Uri_0;

		// Token: 0x04001667 RID: 5735
		private static readonly IntPtr NativeMethodInfoPtr_get_Credentials_Public_Abstract_Virtual_New_get_ICredentials_0;
	}
}
