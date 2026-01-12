using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.Purchasing.Interfaces
{
	// Token: 0x020000D7 RID: 215
	public class IGoogleProductCallback : Il2CppObjectBase
	{
		// Token: 0x06000828 RID: 2088 RVA: 0x00026458 File Offset: 0x00024658
		[CallerCount(0)]
		public unsafe virtual void SetStoreConfiguration(IGooglePlayConfigurationInternal configuration)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(configuration);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleProductCallback.NativeMethodInfoPtr_SetStoreConfiguration_Public_Abstract_Virtual_New_Void_IGooglePlayConfigurationInternal_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x000264BC File Offset: 0x000246BC
		[CallerCount(0)]
		public unsafe virtual void NotifyQueryProductDetailsFailed(int retryCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref retryCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleProductCallback.NativeMethodInfoPtr_NotifyQueryProductDetailsFailed_Public_Abstract_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x0002651C File Offset: 0x0002471C
		// Note: this type is marked as 'beforefieldinit'.
		static IGoogleProductCallback()
		{
			Il2CppClassPointerStore<IGoogleProductCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Interfaces", "IGoogleProductCallback");
			IGoogleProductCallback.NativeMethodInfoPtr_SetStoreConfiguration_Public_Abstract_Virtual_New_Void_IGooglePlayConfigurationInternal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleProductCallback>.NativeClassPtr, 100664080);
			IGoogleProductCallback.NativeMethodInfoPtr_NotifyQueryProductDetailsFailed_Public_Abstract_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleProductCallback>.NativeClassPtr, 100664081);
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x000026D3 File Offset: 0x000008D3
		public IGoogleProductCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400054A RID: 1354
		private static readonly IntPtr NativeMethodInfoPtr_SetStoreConfiguration_Public_Abstract_Virtual_New_Void_IGooglePlayConfigurationInternal_0;

		// Token: 0x0400054B RID: 1355
		private static readonly IntPtr NativeMethodInfoPtr_NotifyQueryProductDetailsFailed_Public_Abstract_Virtual_New_Void_Int32_0;
	}
}
