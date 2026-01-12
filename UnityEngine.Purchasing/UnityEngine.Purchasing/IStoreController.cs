using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000018 RID: 24
	public class IStoreController : Il2CppObjectBase
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600007F RID: 127 RVA: 0x000043FC File Offset: 0x000025FC
		public unsafe virtual ProductCollection products
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStoreController.NativeMethodInfoPtr_get_products_Public_Abstract_Virtual_New_get_ProductCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProductCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00004460 File Offset: 0x00002660
		[CallerCount(0)]
		public unsafe virtual void InitiatePurchase(string productId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(productId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStoreController.NativeMethodInfoPtr_InitiatePurchase_Public_Abstract_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000044C4 File Offset: 0x000026C4
		// Note: this type is marked as 'beforefieldinit'.
		static IStoreController()
		{
			Il2CppClassPointerStore<IStoreController>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "IStoreController");
			IStoreController.NativeMethodInfoPtr_get_products_Public_Abstract_Virtual_New_get_ProductCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStoreController>.NativeClassPtr, 100663351);
			IStoreController.NativeMethodInfoPtr_InitiatePurchase_Public_Abstract_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStoreController>.NativeClassPtr, 100663352);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000025C6 File Offset: 0x000007C6
		public IStoreController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeMethodInfoPtr_get_products_Public_Abstract_Virtual_New_get_ProductCollection_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr_InitiatePurchase_Public_Abstract_Virtual_New_Void_String_0;
	}
}
