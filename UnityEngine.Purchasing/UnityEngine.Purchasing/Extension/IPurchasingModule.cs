using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.Purchasing.Extension
{
	// Token: 0x02000051 RID: 81
	public class IPurchasingModule : Il2CppObjectBase
	{
		// Token: 0x06000276 RID: 630 RVA: 0x0000D744 File Offset: 0x0000B944
		[CallerCount(0)]
		public unsafe virtual void Configure(IPurchasingBinder binder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPurchasingModule.NativeMethodInfoPtr_Configure_Public_Abstract_Virtual_New_Void_IPurchasingBinder_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000D7A8 File Offset: 0x0000B9A8
		// Note: this type is marked as 'beforefieldinit'.
		static IPurchasingModule()
		{
			Il2CppClassPointerStore<IPurchasingModule>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing.Extension", "IPurchasingModule");
			IPurchasingModule.NativeMethodInfoPtr_Configure_Public_Abstract_Virtual_New_Void_IPurchasingBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPurchasingModule>.NativeClassPtr, 100663547);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x000025C6 File Offset: 0x000007C6
		public IPurchasingModule(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000197 RID: 407
		private static readonly IntPtr NativeMethodInfoPtr_Configure_Public_Abstract_Virtual_New_Void_IPurchasingBinder_0;
	}
}
