using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net.NetworkInformation
{
	// Token: 0x0200023E RID: 574
	public static class UnixIPGlobalPropertiesFactoryPal : Object
	{
		// Token: 0x060022C0 RID: 8896 RVA: 0x000ACDCC File Offset: 0x000AAFCC
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IPGlobalProperties Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnixIPGlobalPropertiesFactoryPal.NativeMethodInfoPtr_Create_Public_Static_IPGlobalProperties_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPGlobalProperties>(intPtr3) : null;
		}

		// Token: 0x060022C1 RID: 8897 RVA: 0x000ACE13 File Offset: 0x000AB013
		// Note: this type is marked as 'beforefieldinit'.
		static UnixIPGlobalPropertiesFactoryPal()
		{
			Il2CppClassPointerStore<UnixIPGlobalPropertiesFactoryPal>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.NetworkInformation", "UnixIPGlobalPropertiesFactoryPal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnixIPGlobalPropertiesFactoryPal>.NativeClassPtr);
			UnixIPGlobalPropertiesFactoryPal.NativeMethodInfoPtr_Create_Public_Static_IPGlobalProperties_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnixIPGlobalPropertiesFactoryPal>.NativeClassPtr, 100667405);
		}

		// Token: 0x060022C2 RID: 8898 RVA: 0x0000257C File Offset: 0x0000077C
		public UnixIPGlobalPropertiesFactoryPal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001B19 RID: 6937
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_IPGlobalProperties_0;
	}
}
