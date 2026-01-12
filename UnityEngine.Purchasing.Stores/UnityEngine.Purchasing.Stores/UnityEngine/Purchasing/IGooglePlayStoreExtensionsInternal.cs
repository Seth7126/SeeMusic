using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000046 RID: 70
	public class IGooglePlayStoreExtensionsInternal : Il2CppObjectBase
	{
		// Token: 0x060002CE RID: 718 RVA: 0x0000E7BC File Offset: 0x0000C9BC
		[CallerCount(0)]
		public unsafe virtual void SetStoreCallback(IStoreCallback storeCallback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(storeCallback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePlayStoreExtensionsInternal.NativeMethodInfoPtr_SetStoreCallback_Public_Abstract_Virtual_New_Void_IStoreCallback_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000E820 File Offset: 0x0000CA20
		// Note: this type is marked as 'beforefieldinit'.
		static IGooglePlayStoreExtensionsInternal()
		{
			Il2CppClassPointerStore<IGooglePlayStoreExtensionsInternal>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "IGooglePlayStoreExtensionsInternal");
			IGooglePlayStoreExtensionsInternal.NativeMethodInfoPtr_SetStoreCallback_Public_Abstract_Virtual_New_Void_IStoreCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePlayStoreExtensionsInternal>.NativeClassPtr, 100663540);
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x000026D3 File Offset: 0x000008D3
		public IGooglePlayStoreExtensionsInternal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001A6 RID: 422
		private static readonly IntPtr NativeMethodInfoPtr_SetStoreCallback_Public_Abstract_Virtual_New_Void_IStoreCallback_0;
	}
}
