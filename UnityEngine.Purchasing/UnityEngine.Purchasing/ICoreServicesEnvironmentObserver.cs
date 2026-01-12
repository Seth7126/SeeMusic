using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200000F RID: 15
	public class ICoreServicesEnvironmentObserver : Il2CppObjectBase
	{
		// Token: 0x06000061 RID: 97 RVA: 0x00003C64 File Offset: 0x00001E64
		[CallerCount(0)]
		public unsafe virtual void OnUpdatedCoreServicesEnvironment(string currentEnvironment)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(currentEnvironment);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICoreServicesEnvironmentObserver.NativeMethodInfoPtr_OnUpdatedCoreServicesEnvironment_Public_Abstract_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003CC8 File Offset: 0x00001EC8
		// Note: this type is marked as 'beforefieldinit'.
		static ICoreServicesEnvironmentObserver()
		{
			Il2CppClassPointerStore<ICoreServicesEnvironmentObserver>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "ICoreServicesEnvironmentObserver");
			ICoreServicesEnvironmentObserver.NativeMethodInfoPtr_OnUpdatedCoreServicesEnvironment_Public_Abstract_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICoreServicesEnvironmentObserver>.NativeClassPtr, 100663338);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000025C6 File Offset: 0x000007C6
		public ICoreServicesEnvironmentObserver(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeMethodInfoPtr_OnUpdatedCoreServicesEnvironment_Public_Abstract_Virtual_New_Void_String_0;
	}
}
