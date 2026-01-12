using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Security
{
	// Token: 0x0200037F RID: 895
	public static class SecurityManager : Object
	{
		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06002B69 RID: 11113 RVA: 0x000F91D4 File Offset: 0x000F73D4
		public unsafe static bool SecurityEnabled
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityManager.NativeMethodInfoPtr_get_SecurityEnabled_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B6A RID: 11114 RVA: 0x000F9218 File Offset: 0x000F7418
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EnsureElevatedPermissions()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityManager.NativeMethodInfoPtr_EnsureElevatedPermissions_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B6B RID: 11115 RVA: 0x000F924C File Offset: 0x000F744C
		// Note: this type is marked as 'beforefieldinit'.
		static SecurityManager()
		{
			Il2CppClassPointerStore<SecurityManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security", "SecurityManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SecurityManager>.NativeClassPtr);
			SecurityManager.NativeMethodInfoPtr_get_SecurityEnabled_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityManager>.NativeClassPtr, 100669580);
			SecurityManager.NativeMethodInfoPtr_EnsureElevatedPermissions_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityManager>.NativeClassPtr, 100669581);
		}

		// Token: 0x06002B6C RID: 11116 RVA: 0x0000215C File Offset: 0x0000035C
		public SecurityManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040026C2 RID: 9922
		private static readonly IntPtr NativeMethodInfoPtr_get_SecurityEnabled_Public_Static_get_Boolean_0;

		// Token: 0x040026C3 RID: 9923
		private static readonly IntPtr NativeMethodInfoPtr_EnsureElevatedPermissions_Internal_Static_Void_0;
	}
}
