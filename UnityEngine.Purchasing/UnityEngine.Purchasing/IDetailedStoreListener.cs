using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000013 RID: 19
	public class IDetailedStoreListener : Il2CppObjectBase
	{
		// Token: 0x06000071 RID: 113 RVA: 0x00003FB8 File Offset: 0x000021B8
		[CallerCount(0)]
		public unsafe virtual void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(failureDescription);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDetailedStoreListener.NativeMethodInfoPtr_OnPurchaseFailed_Public_Abstract_Virtual_New_Void_Product_PurchaseFailureDescription_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00004034 File Offset: 0x00002234
		// Note: this type is marked as 'beforefieldinit'.
		static IDetailedStoreListener()
		{
			Il2CppClassPointerStore<IDetailedStoreListener>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "IDetailedStoreListener");
			IDetailedStoreListener.NativeMethodInfoPtr_OnPurchaseFailed_Public_Abstract_Virtual_New_Void_Product_PurchaseFailureDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDetailedStoreListener>.NativeClassPtr, 100663344);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000025C6 File Offset: 0x000007C6
		public IDetailedStoreListener(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseFailed_Public_Abstract_Virtual_New_Void_Product_PurchaseFailureDescription_0;
	}
}
