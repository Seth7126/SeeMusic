using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing.Models
{
	// Token: 0x020000F9 RID: 249
	public static class GoogleSkuTypeEnum : Object
	{
		// Token: 0x060008FD RID: 2301 RVA: 0x0002A214 File Offset: 0x00028414
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1070634, RefRangeEnd = 1070636, XrefRangeStart = 1070632, XrefRangeEnd = 1070634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string InApp()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleSkuTypeEnum.NativeMethodInfoPtr_InApp_Internal_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x0002A250 File Offset: 0x00028450
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1070638, RefRangeEnd = 1070640, XrefRangeStart = 1070636, XrefRangeEnd = 1070638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Sub()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleSkuTypeEnum.NativeMethodInfoPtr_Sub_Internal_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x0002A28C File Offset: 0x0002848C
		// Note: this type is marked as 'beforefieldinit'.
		static GoogleSkuTypeEnum()
		{
			Il2CppClassPointerStore<GoogleSkuTypeEnum>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Models", "GoogleSkuTypeEnum");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleSkuTypeEnum>.NativeClassPtr);
			GoogleSkuTypeEnum.NativeMethodInfoPtr_InApp_Internal_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleSkuTypeEnum>.NativeClassPtr, 100664180);
			GoogleSkuTypeEnum.NativeMethodInfoPtr_Sub_Internal_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleSkuTypeEnum>.NativeClassPtr, 100664181);
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x00002510 File Offset: 0x00000710
		public GoogleSkuTypeEnum(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040005CB RID: 1483
		private static readonly IntPtr NativeMethodInfoPtr_InApp_Internal_Static_String_0;

		// Token: 0x040005CC RID: 1484
		private static readonly IntPtr NativeMethodInfoPtr_Sub_Internal_Static_String_0;
	}
}
