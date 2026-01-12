using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000008 RID: 8
	public class IAnalyticsAdapter : Il2CppObjectBase
	{
		// Token: 0x06000023 RID: 35 RVA: 0x000029FC File Offset: 0x00000BFC
		[CallerCount(0)]
		public unsafe virtual void SendTransactionEvent(Product product)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAnalyticsAdapter.NativeMethodInfoPtr_SendTransactionEvent_Public_Abstract_Virtual_New_Void_Product_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002A60 File Offset: 0x00000C60
		[CallerCount(0)]
		public unsafe virtual void SendTransactionFailedEvent(Product product, PurchaseFailureDescription description)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(description);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAnalyticsAdapter.NativeMethodInfoPtr_SendTransactionFailedEvent_Public_Abstract_Virtual_New_Void_Product_PurchaseFailureDescription_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002ADC File Offset: 0x00000CDC
		// Note: this type is marked as 'beforefieldinit'.
		static IAnalyticsAdapter()
		{
			Il2CppClassPointerStore<IAnalyticsAdapter>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "IAnalyticsAdapter");
			IAnalyticsAdapter.NativeMethodInfoPtr_SendTransactionEvent_Public_Abstract_Virtual_New_Void_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAnalyticsAdapter>.NativeClassPtr, 100663311);
			IAnalyticsAdapter.NativeMethodInfoPtr_SendTransactionFailedEvent_Public_Abstract_Virtual_New_Void_Product_PurchaseFailureDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAnalyticsAdapter>.NativeClassPtr, 100663312);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000025C6 File Offset: 0x000007C6
		public IAnalyticsAdapter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_SendTransactionEvent_Public_Abstract_Virtual_New_Void_Product_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_SendTransactionFailedEvent_Public_Abstract_Virtual_New_Void_Product_PurchaseFailureDescription_0;
	}
}
