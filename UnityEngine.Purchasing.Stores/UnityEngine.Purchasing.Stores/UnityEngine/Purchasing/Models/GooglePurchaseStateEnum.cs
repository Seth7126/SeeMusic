using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing.Models
{
	// Token: 0x020000F6 RID: 246
	public static class GooglePurchaseStateEnum : Object
	{
		// Token: 0x060008F3 RID: 2291 RVA: 0x00029F80 File Offset: 0x00028180
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070598, XrefRangeEnd = 1070604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AndroidJavaObject GetPurchaseStateJavaObject()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseStateEnum.NativeMethodInfoPtr_GetPurchaseStateJavaObject_Private_Static_AndroidJavaObject_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AndroidJavaObject>(intPtr3) : null;
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x00029FC8 File Offset: 0x000281C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1070616, RefRangeEnd = 1070617, XrefRangeStart = 1070604, XrefRangeEnd = 1070616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Purchased()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseStateEnum.NativeMethodInfoPtr_Purchased_Internal_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x0002A00C File Offset: 0x0002820C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1070629, RefRangeEnd = 1070630, XrefRangeStart = 1070617, XrefRangeEnd = 1070629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Pending()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseStateEnum.NativeMethodInfoPtr_Pending_Internal_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x0002A050 File Offset: 0x00028250
		// Note: this type is marked as 'beforefieldinit'.
		static GooglePurchaseStateEnum()
		{
			Il2CppClassPointerStore<GooglePurchaseStateEnum>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Models", "GooglePurchaseStateEnum");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePurchaseStateEnum>.NativeClassPtr);
			GooglePurchaseStateEnum.NativeMethodInfoPtr_GetPurchaseStateJavaObject_Private_Static_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseStateEnum>.NativeClassPtr, 100664174);
			GooglePurchaseStateEnum.NativeMethodInfoPtr_Purchased_Internal_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseStateEnum>.NativeClassPtr, 100664175);
			GooglePurchaseStateEnum.NativeMethodInfoPtr_Pending_Internal_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseStateEnum>.NativeClassPtr, 100664176);
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x00002510 File Offset: 0x00000710
		public GooglePurchaseStateEnum(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040005C2 RID: 1474
		private static readonly IntPtr NativeMethodInfoPtr_GetPurchaseStateJavaObject_Private_Static_AndroidJavaObject_0;

		// Token: 0x040005C3 RID: 1475
		private static readonly IntPtr NativeMethodInfoPtr_Purchased_Internal_Static_Int32_0;

		// Token: 0x040005C4 RID: 1476
		private static readonly IntPtr NativeMethodInfoPtr_Pending_Internal_Static_Int32_0;
	}
}
