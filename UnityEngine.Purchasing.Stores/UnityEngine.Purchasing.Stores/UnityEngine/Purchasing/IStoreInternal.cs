using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000088 RID: 136
	public class IStoreInternal : Il2CppObjectBase
	{
		// Token: 0x06000521 RID: 1313 RVA: 0x00018C6C File Offset: 0x00016E6C
		[CallerCount(0)]
		public unsafe virtual void SetModule(StandardPurchasingModule module)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(module);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStoreInternal.NativeMethodInfoPtr_SetModule_Public_Abstract_Virtual_New_Void_StandardPurchasingModule_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00018CD0 File Offset: 0x00016ED0
		// Note: this type is marked as 'beforefieldinit'.
		static IStoreInternal()
		{
			Il2CppClassPointerStore<IStoreInternal>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "IStoreInternal");
			IStoreInternal.NativeMethodInfoPtr_SetModule_Public_Abstract_Virtual_New_Void_StandardPurchasingModule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStoreInternal>.NativeClassPtr, 100663774);
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x000026D3 File Offset: 0x000008D3
		public IStoreInternal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000310 RID: 784
		private static readonly IntPtr NativeMethodInfoPtr_SetModule_Public_Abstract_Virtual_New_Void_StandardPurchasingModule_0;
	}
}
