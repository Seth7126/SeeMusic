using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000045 RID: 69
	public class IGooglePlayStoreExtensions : Il2CppObjectBase
	{
		// Token: 0x060002C9 RID: 713 RVA: 0x0000E61C File Offset: 0x0000C81C
		[CallerCount(0)]
		public unsafe virtual void RestoreTransactions(Action<bool> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePlayStoreExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Abstract_Virtual_New_Void_Action_1_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000E680 File Offset: 0x0000C880
		[CallerCount(0)]
		public unsafe virtual void RestoreTransactions(Action<bool, string> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePlayStoreExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Abstract_Virtual_New_Void_Action_2_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0000E6E4 File Offset: 0x0000C8E4
		[CallerCount(0)]
		public unsafe virtual bool IsPurchasedProductDeferred(Product product)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePlayStoreExtensions.NativeMethodInfoPtr_IsPurchasedProductDeferred_Public_Abstract_Virtual_New_Boolean_Product_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0000E758 File Offset: 0x0000C958
		// Note: this type is marked as 'beforefieldinit'.
		static IGooglePlayStoreExtensions()
		{
			Il2CppClassPointerStore<IGooglePlayStoreExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "IGooglePlayStoreExtensions");
			IGooglePlayStoreExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Abstract_Virtual_New_Void_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePlayStoreExtensions>.NativeClassPtr, 100663537);
			IGooglePlayStoreExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Abstract_Virtual_New_Void_Action_2_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePlayStoreExtensions>.NativeClassPtr, 100663538);
			IGooglePlayStoreExtensions.NativeMethodInfoPtr_IsPurchasedProductDeferred_Public_Abstract_Virtual_New_Boolean_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePlayStoreExtensions>.NativeClassPtr, 100663539);
		}

		// Token: 0x060002CD RID: 717 RVA: 0x000026D3 File Offset: 0x000008D3
		public IGooglePlayStoreExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001A3 RID: 419
		private static readonly IntPtr NativeMethodInfoPtr_RestoreTransactions_Public_Abstract_Virtual_New_Void_Action_1_Boolean_0;

		// Token: 0x040001A4 RID: 420
		private static readonly IntPtr NativeMethodInfoPtr_RestoreTransactions_Public_Abstract_Virtual_New_Void_Action_2_Boolean_String_0;

		// Token: 0x040001A5 RID: 421
		private static readonly IntPtr NativeMethodInfoPtr_IsPurchasedProductDeferred_Public_Abstract_Virtual_New_Boolean_Product_0;
	}
}
