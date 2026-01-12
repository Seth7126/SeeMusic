using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Security.Interface
{
	// Token: 0x02000043 RID: 67
	public static class MonoTlsProviderFactory : Object
	{
		// Token: 0x06000311 RID: 785 RVA: 0x00010550 File Offset: 0x0000E750
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1106334, RefRangeEnd = 1106337, XrefRangeStart = 1106331, XrefRangeEnd = 1106334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MonoTlsProvider GetProvider()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsProviderFactory.NativeMethodInfoPtr_GetProvider_Public_Static_MonoTlsProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoTlsProvider>(intPtr3) : null;
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00010597 File Offset: 0x0000E797
		// Note: this type is marked as 'beforefieldinit'.
		static MonoTlsProviderFactory()
		{
			Il2CppClassPointerStore<MonoTlsProviderFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Mono.Security.dll", "Mono.Security.Interface", "MonoTlsProviderFactory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoTlsProviderFactory>.NativeClassPtr);
			MonoTlsProviderFactory.NativeMethodInfoPtr_GetProvider_Public_Static_MonoTlsProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsProviderFactory>.NativeClassPtr, 100663642);
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00002190 File Offset: 0x00000390
		public MonoTlsProviderFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000339 RID: 825
		private static readonly IntPtr NativeMethodInfoPtr_GetProvider_Public_Static_MonoTlsProvider_0;
	}
}
