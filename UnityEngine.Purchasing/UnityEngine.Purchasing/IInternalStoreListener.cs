using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000016 RID: 22
	public class IInternalStoreListener : Il2CppObjectBase
	{
		// Token: 0x06000078 RID: 120 RVA: 0x00004140 File Offset: 0x00002340
		[CallerCount(0)]
		public unsafe virtual void OnInitializeFailed(InitializationFailureReason error, string message = null)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInternalStoreListener.NativeMethodInfoPtr_OnInitializeFailed_Public_Abstract_Virtual_New_Void_InitializationFailureReason_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x000041B8 File Offset: 0x000023B8
		[CallerCount(0)]
		public unsafe virtual PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInternalStoreListener.NativeMethodInfoPtr_ProcessPurchase_Public_Abstract_Virtual_New_PurchaseProcessingResult_PurchaseEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000422C File Offset: 0x0000242C
		[CallerCount(0)]
		public unsafe virtual void OnPurchaseFailed(Product i, PurchaseFailureDescription p)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(p);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInternalStoreListener.NativeMethodInfoPtr_OnPurchaseFailed_Public_Abstract_Virtual_New_Void_Product_PurchaseFailureDescription_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000042A8 File Offset: 0x000024A8
		[CallerCount(0)]
		public unsafe virtual void OnInitialized(IStoreController controller)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(controller);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInternalStoreListener.NativeMethodInfoPtr_OnInitialized_Public_Abstract_Virtual_New_Void_IStoreController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000430C File Offset: 0x0000250C
		[CallerCount(0)]
		public unsafe virtual void SendTransactionEvent(Product product)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInternalStoreListener.NativeMethodInfoPtr_SendTransactionEvent_Public_Abstract_Virtual_New_Void_Product_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004370 File Offset: 0x00002570
		// Note: this type is marked as 'beforefieldinit'.
		static IInternalStoreListener()
		{
			Il2CppClassPointerStore<IInternalStoreListener>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "IInternalStoreListener");
			IInternalStoreListener.NativeMethodInfoPtr_OnInitializeFailed_Public_Abstract_Virtual_New_Void_InitializationFailureReason_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInternalStoreListener>.NativeClassPtr, 100663346);
			IInternalStoreListener.NativeMethodInfoPtr_ProcessPurchase_Public_Abstract_Virtual_New_PurchaseProcessingResult_PurchaseEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInternalStoreListener>.NativeClassPtr, 100663347);
			IInternalStoreListener.NativeMethodInfoPtr_OnPurchaseFailed_Public_Abstract_Virtual_New_Void_Product_PurchaseFailureDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInternalStoreListener>.NativeClassPtr, 100663348);
			IInternalStoreListener.NativeMethodInfoPtr_OnInitialized_Public_Abstract_Virtual_New_Void_IStoreController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInternalStoreListener>.NativeClassPtr, 100663349);
			IInternalStoreListener.NativeMethodInfoPtr_SendTransactionEvent_Public_Abstract_Virtual_New_Void_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInternalStoreListener>.NativeClassPtr, 100663350);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000025C6 File Offset: 0x000007C6
		public IInternalStoreListener(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr_OnInitializeFailed_Public_Abstract_Virtual_New_Void_InitializationFailureReason_String_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_ProcessPurchase_Public_Abstract_Virtual_New_PurchaseProcessingResult_PurchaseEventArgs_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseFailed_Public_Abstract_Virtual_New_Void_Product_PurchaseFailureDescription_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_OnInitialized_Public_Abstract_Virtual_New_Void_IStoreController_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_SendTransactionEvent_Public_Abstract_Virtual_New_Void_Product_0;
	}
}
