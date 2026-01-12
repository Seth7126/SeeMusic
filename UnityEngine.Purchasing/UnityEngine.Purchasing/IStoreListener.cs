using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000019 RID: 25
	public class IStoreListener : Il2CppObjectBase
	{
		// Token: 0x06000083 RID: 131 RVA: 0x00004514 File Offset: 0x00002714
		[CallerCount(0)]
		public unsafe virtual void OnInitializeFailed(InitializationFailureReason error, string message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref error;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStoreListener.NativeMethodInfoPtr_OnInitializeFailed_Public_Abstract_Virtual_New_Void_InitializationFailureReason_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000458C File Offset: 0x0000278C
		[CallerCount(0)]
		public unsafe virtual PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs purchaseEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchaseEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStoreListener.NativeMethodInfoPtr_ProcessPurchase_Public_Abstract_Virtual_New_PurchaseProcessingResult_PurchaseEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00004600 File Offset: 0x00002800
		[CallerCount(0)]
		public unsafe virtual void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref failureReason;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStoreListener.NativeMethodInfoPtr_OnPurchaseFailed_Public_Abstract_Virtual_New_Void_Product_PurchaseFailureReason_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00004678 File Offset: 0x00002878
		[CallerCount(0)]
		public unsafe virtual void OnInitialized(IStoreController controller, IExtensionProvider extensions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(controller);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extensions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStoreListener.NativeMethodInfoPtr_OnInitialized_Public_Abstract_Virtual_New_Void_IStoreController_IExtensionProvider_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000046F4 File Offset: 0x000028F4
		// Note: this type is marked as 'beforefieldinit'.
		static IStoreListener()
		{
			Il2CppClassPointerStore<IStoreListener>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "IStoreListener");
			IStoreListener.NativeMethodInfoPtr_OnInitializeFailed_Public_Abstract_Virtual_New_Void_InitializationFailureReason_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStoreListener>.NativeClassPtr, 100663353);
			IStoreListener.NativeMethodInfoPtr_ProcessPurchase_Public_Abstract_Virtual_New_PurchaseProcessingResult_PurchaseEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStoreListener>.NativeClassPtr, 100663354);
			IStoreListener.NativeMethodInfoPtr_OnPurchaseFailed_Public_Abstract_Virtual_New_Void_Product_PurchaseFailureReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStoreListener>.NativeClassPtr, 100663355);
			IStoreListener.NativeMethodInfoPtr_OnInitialized_Public_Abstract_Virtual_New_Void_IStoreController_IExtensionProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStoreListener>.NativeClassPtr, 100663356);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000025C6 File Offset: 0x000007C6
		public IStoreListener(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr_OnInitializeFailed_Public_Abstract_Virtual_New_Void_InitializationFailureReason_String_0;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeMethodInfoPtr_ProcessPurchase_Public_Abstract_Virtual_New_PurchaseProcessingResult_PurchaseEventArgs_0;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseFailed_Public_Abstract_Virtual_New_Void_Product_PurchaseFailureReason_0;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeMethodInfoPtr_OnInitialized_Public_Abstract_Virtual_New_Void_IStoreController_IExtensionProvider_0;
	}
}
