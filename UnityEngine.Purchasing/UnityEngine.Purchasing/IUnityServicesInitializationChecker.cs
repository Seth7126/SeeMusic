using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000010 RID: 16
	public class IUnityServicesInitializationChecker : Il2CppObjectBase
	{
		// Token: 0x06000064 RID: 100 RVA: 0x00003CF8 File Offset: 0x00001EF8
		[CallerCount(0)]
		public unsafe virtual void CheckAndLogWarning()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IUnityServicesInitializationChecker.NativeMethodInfoPtr_CheckAndLogWarning_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003D45 File Offset: 0x00001F45
		// Note: this type is marked as 'beforefieldinit'.
		static IUnityServicesInitializationChecker()
		{
			Il2CppClassPointerStore<IUnityServicesInitializationChecker>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "IUnityServicesInitializationChecker");
			IUnityServicesInitializationChecker.NativeMethodInfoPtr_CheckAndLogWarning_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IUnityServicesInitializationChecker>.NativeClassPtr, 100663339);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000025C6 File Offset: 0x000007C6
		public IUnityServicesInitializationChecker(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeMethodInfoPtr_CheckAndLogWarning_Public_Abstract_Virtual_New_Void_0;
	}
}
