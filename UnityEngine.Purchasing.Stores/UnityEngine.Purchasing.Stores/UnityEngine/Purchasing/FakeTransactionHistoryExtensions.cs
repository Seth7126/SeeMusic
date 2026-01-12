using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000B9 RID: 185
	public class FakeTransactionHistoryExtensions : Object
	{
		// Token: 0x06000723 RID: 1827 RVA: 0x00021978 File Offset: 0x0001FB78
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual PurchaseFailureDescription GetLastPurchaseFailureDescription()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeTransactionHistoryExtensions.NativeMethodInfoPtr_GetLastPurchaseFailureDescription_Public_Virtual_Final_New_PurchaseFailureDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PurchaseFailureDescription>(intPtr3) : null;
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x000219D0 File Offset: 0x0001FBD0
		[CallerCount(0)]
		public unsafe virtual StoreSpecificPurchaseErrorCode GetLastStoreSpecificPurchaseErrorCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeTransactionHistoryExtensions.NativeMethodInfoPtr_GetLastStoreSpecificPurchaseErrorCode_Public_Virtual_Final_New_StoreSpecificPurchaseErrorCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00021A20 File Offset: 0x0001FC20
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FakeTransactionHistoryExtensions()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FakeTransactionHistoryExtensions>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeTransactionHistoryExtensions.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x00021A6C File Offset: 0x0001FC6C
		// Note: this type is marked as 'beforefieldinit'.
		static FakeTransactionHistoryExtensions()
		{
			Il2CppClassPointerStore<FakeTransactionHistoryExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "FakeTransactionHistoryExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FakeTransactionHistoryExtensions>.NativeClassPtr);
			FakeTransactionHistoryExtensions.NativeMethodInfoPtr_GetLastPurchaseFailureDescription_Public_Virtual_Final_New_PurchaseFailureDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeTransactionHistoryExtensions>.NativeClassPtr, 100663965);
			FakeTransactionHistoryExtensions.NativeMethodInfoPtr_GetLastStoreSpecificPurchaseErrorCode_Public_Virtual_Final_New_StoreSpecificPurchaseErrorCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeTransactionHistoryExtensions>.NativeClassPtr, 100663966);
			FakeTransactionHistoryExtensions.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeTransactionHistoryExtensions>.NativeClassPtr, 100663967);
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00002510 File Offset: 0x00000710
		public FakeTransactionHistoryExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004A7 RID: 1191
		private static readonly IntPtr NativeMethodInfoPtr_GetLastPurchaseFailureDescription_Public_Virtual_Final_New_PurchaseFailureDescription_0;

		// Token: 0x040004A8 RID: 1192
		private static readonly IntPtr NativeMethodInfoPtr_GetLastStoreSpecificPurchaseErrorCode_Public_Virtual_Final_New_StoreSpecificPurchaseErrorCode_0;

		// Token: 0x040004A9 RID: 1193
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
