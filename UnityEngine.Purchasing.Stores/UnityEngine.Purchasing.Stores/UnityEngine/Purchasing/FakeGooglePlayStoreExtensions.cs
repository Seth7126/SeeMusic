using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000038 RID: 56
	public class FakeGooglePlayStoreExtensions : Object
	{
		// Token: 0x0600023F RID: 575 RVA: 0x0000BE8C File Offset: 0x0000A08C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RestoreTransactions(Action<bool> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeGooglePlayStoreExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Final_New_Void_Action_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000BEE8 File Offset: 0x0000A0E8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RestoreTransactions(Action<bool, string> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeGooglePlayStoreExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Final_New_Void_Action_2_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000BF44 File Offset: 0x0000A144
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsPurchasedProductDeferred(Product product)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeGooglePlayStoreExtensions.NativeMethodInfoPtr_IsPurchasedProductDeferred_Public_Virtual_Final_New_Boolean_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000BFAC File Offset: 0x0000A1AC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FakeGooglePlayStoreExtensions()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FakeGooglePlayStoreExtensions>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeGooglePlayStoreExtensions.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000BFF8 File Offset: 0x0000A1F8
		// Note: this type is marked as 'beforefieldinit'.
		static FakeGooglePlayStoreExtensions()
		{
			Il2CppClassPointerStore<FakeGooglePlayStoreExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "FakeGooglePlayStoreExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FakeGooglePlayStoreExtensions>.NativeClassPtr);
			FakeGooglePlayStoreExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Final_New_Void_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeGooglePlayStoreExtensions>.NativeClassPtr, 100663487);
			FakeGooglePlayStoreExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Final_New_Void_Action_2_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeGooglePlayStoreExtensions>.NativeClassPtr, 100663488);
			FakeGooglePlayStoreExtensions.NativeMethodInfoPtr_IsPurchasedProductDeferred_Public_Virtual_Final_New_Boolean_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeGooglePlayStoreExtensions>.NativeClassPtr, 100663489);
			FakeGooglePlayStoreExtensions.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeGooglePlayStoreExtensions>.NativeClassPtr, 100663490);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00002510 File Offset: 0x00000710
		public FakeGooglePlayStoreExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Final_New_Void_Action_1_Boolean_0;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Final_New_Void_Action_2_Boolean_String_0;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeMethodInfoPtr_IsPurchasedProductDeferred_Public_Virtual_Final_New_Boolean_Product_0;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
