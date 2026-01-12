using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net.NetworkInformation
{
	// Token: 0x02000238 RID: 568
	public static class IPGlobalPropertiesFactoryPal : Object
	{
		// Token: 0x0600228E RID: 8846 RVA: 0x000AC478 File Offset: 0x000AA678
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 602161, RefRangeEnd = 602164, XrefRangeStart = 602161, XrefRangeEnd = 602164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IPGlobalProperties Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPGlobalPropertiesFactoryPal.NativeMethodInfoPtr_Create_Public_Static_IPGlobalProperties_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPGlobalProperties>(intPtr3) : null;
		}

		// Token: 0x0600228F RID: 8847 RVA: 0x000AC4BF File Offset: 0x000AA6BF
		// Note: this type is marked as 'beforefieldinit'.
		static IPGlobalPropertiesFactoryPal()
		{
			Il2CppClassPointerStore<IPGlobalPropertiesFactoryPal>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.NetworkInformation", "IPGlobalPropertiesFactoryPal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IPGlobalPropertiesFactoryPal>.NativeClassPtr);
			IPGlobalPropertiesFactoryPal.NativeMethodInfoPtr_Create_Public_Static_IPGlobalProperties_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPGlobalPropertiesFactoryPal>.NativeClassPtr, 100667399);
		}

		// Token: 0x06002290 RID: 8848 RVA: 0x0000257C File Offset: 0x0000077C
		public IPGlobalPropertiesFactoryPal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001B04 RID: 6916
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_IPGlobalProperties_0;
	}
}
