using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing.Models
{
	// Token: 0x020000F7 RID: 247
	public class GooglePurchaseStateEnumProvider : Object
	{
		// Token: 0x060008F8 RID: 2296 RVA: 0x0002A0BC File Offset: 0x000282BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070630, XrefRangeEnd = 1070631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int Purchased()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseStateEnumProvider.NativeMethodInfoPtr_Purchased_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x0002A10C File Offset: 0x0002830C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070631, XrefRangeEnd = 1070632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int Pending()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseStateEnumProvider.NativeMethodInfoPtr_Pending_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x0002A15C File Offset: 0x0002835C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GooglePurchaseStateEnumProvider()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePurchaseStateEnumProvider>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseStateEnumProvider.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x0002A1A8 File Offset: 0x000283A8
		// Note: this type is marked as 'beforefieldinit'.
		static GooglePurchaseStateEnumProvider()
		{
			Il2CppClassPointerStore<GooglePurchaseStateEnumProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Models", "GooglePurchaseStateEnumProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePurchaseStateEnumProvider>.NativeClassPtr);
			GooglePurchaseStateEnumProvider.NativeMethodInfoPtr_Purchased_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseStateEnumProvider>.NativeClassPtr, 100664177);
			GooglePurchaseStateEnumProvider.NativeMethodInfoPtr_Pending_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseStateEnumProvider>.NativeClassPtr, 100664178);
			GooglePurchaseStateEnumProvider.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseStateEnumProvider>.NativeClassPtr, 100664179);
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x00002510 File Offset: 0x00000710
		public GooglePurchaseStateEnumProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040005C5 RID: 1477
		private static readonly IntPtr NativeMethodInfoPtr_Purchased_Public_Virtual_Final_New_Int32_0;

		// Token: 0x040005C6 RID: 1478
		private static readonly IntPtr NativeMethodInfoPtr_Pending_Public_Virtual_Final_New_Int32_0;

		// Token: 0x040005C7 RID: 1479
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
