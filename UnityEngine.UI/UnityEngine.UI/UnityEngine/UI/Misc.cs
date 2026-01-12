using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UI
{
	// Token: 0x0200005A RID: 90
	public static class Misc : Object
	{
		// Token: 0x0600062D RID: 1581 RVA: 0x0002045C File Offset: 0x0001E65C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 999260, XrefRangeEnd = 999275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Destroy(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Misc.NativeMethodInfoPtr_Destroy_Public_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x000204A8 File Offset: 0x0001E6A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 999285, RefRangeEnd = 999286, XrefRangeStart = 999275, XrefRangeEnd = 999285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DestroyImmediate(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Misc.NativeMethodInfoPtr_DestroyImmediate_Public_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x000204F4 File Offset: 0x0001E6F4
		// Note: this type is marked as 'beforefieldinit'.
		static Misc()
		{
			Il2CppClassPointerStore<Misc>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "Misc");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Misc>.NativeClassPtr);
			Misc.NativeMethodInfoPtr_Destroy_Public_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Misc>.NativeClassPtr, 100664155);
			Misc.NativeMethodInfoPtr_DestroyImmediate_Public_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Misc>.NativeClassPtr, 100664156);
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x000025B8 File Offset: 0x000007B8
		public Misc(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004F4 RID: 1268
		private static readonly IntPtr NativeMethodInfoPtr_Destroy_Public_Static_Void_Object_0;

		// Token: 0x040004F5 RID: 1269
		private static readonly IntPtr NativeMethodInfoPtr_DestroyImmediate_Public_Static_Void_Object_0;
	}
}
