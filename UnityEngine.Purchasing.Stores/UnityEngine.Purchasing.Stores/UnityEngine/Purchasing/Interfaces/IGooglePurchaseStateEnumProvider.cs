using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.Purchasing.Interfaces
{
	// Token: 0x020000DC RID: 220
	public class IGooglePurchaseStateEnumProvider : Il2CppObjectBase
	{
		// Token: 0x06000844 RID: 2116 RVA: 0x00026DD8 File Offset: 0x00024FD8
		[CallerCount(0)]
		public unsafe virtual int Purchased()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePurchaseStateEnumProvider.NativeMethodInfoPtr_Purchased_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x00026E34 File Offset: 0x00025034
		[CallerCount(0)]
		public unsafe virtual int Pending()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePurchaseStateEnumProvider.NativeMethodInfoPtr_Pending_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x00026E90 File Offset: 0x00025090
		// Note: this type is marked as 'beforefieldinit'.
		static IGooglePurchaseStateEnumProvider()
		{
			Il2CppClassPointerStore<IGooglePurchaseStateEnumProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Interfaces", "IGooglePurchaseStateEnumProvider");
			IGooglePurchaseStateEnumProvider.NativeMethodInfoPtr_Purchased_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePurchaseStateEnumProvider>.NativeClassPtr, 100664098);
			IGooglePurchaseStateEnumProvider.NativeMethodInfoPtr_Pending_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePurchaseStateEnumProvider>.NativeClassPtr, 100664099);
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x000026D3 File Offset: 0x000008D3
		public IGooglePurchaseStateEnumProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400055C RID: 1372
		private static readonly IntPtr NativeMethodInfoPtr_Purchased_Public_Abstract_Virtual_New_Int32_0;

		// Token: 0x0400055D RID: 1373
		private static readonly IntPtr NativeMethodInfoPtr_Pending_Public_Abstract_Virtual_New_Int32_0;
	}
}
