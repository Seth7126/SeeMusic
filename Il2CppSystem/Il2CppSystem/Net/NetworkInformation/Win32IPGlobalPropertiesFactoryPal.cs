using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net.NetworkInformation
{
	// Token: 0x0200023A RID: 570
	public static class Win32IPGlobalPropertiesFactoryPal : Object
	{
		// Token: 0x06002295 RID: 8853 RVA: 0x000AC600 File Offset: 0x000AA800
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 602161, RefRangeEnd = 602164, XrefRangeStart = 602161, XrefRangeEnd = 602164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IPGlobalProperties Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32IPGlobalPropertiesFactoryPal.NativeMethodInfoPtr_Create_Public_Static_IPGlobalProperties_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPGlobalProperties>(intPtr3) : null;
		}

		// Token: 0x06002296 RID: 8854 RVA: 0x000AC647 File Offset: 0x000AA847
		// Note: this type is marked as 'beforefieldinit'.
		static Win32IPGlobalPropertiesFactoryPal()
		{
			Il2CppClassPointerStore<Win32IPGlobalPropertiesFactoryPal>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.NetworkInformation", "Win32IPGlobalPropertiesFactoryPal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Win32IPGlobalPropertiesFactoryPal>.NativeClassPtr);
			Win32IPGlobalPropertiesFactoryPal.NativeMethodInfoPtr_Create_Public_Static_IPGlobalProperties_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32IPGlobalPropertiesFactoryPal>.NativeClassPtr, 100667402);
		}

		// Token: 0x06002297 RID: 8855 RVA: 0x0000257C File Offset: 0x0000077C
		public Win32IPGlobalPropertiesFactoryPal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001B07 RID: 6919
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_IPGlobalProperties_0;
	}
}
