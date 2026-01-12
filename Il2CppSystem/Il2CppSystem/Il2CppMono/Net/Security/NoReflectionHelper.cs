using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Net.Security
{
	// Token: 0x02000060 RID: 96
	public static class NoReflectionHelper : Object
	{
		// Token: 0x060003A5 RID: 933 RVA: 0x00013898 File Offset: 0x00011A98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562615, RefRangeEnd = 562616, XrefRangeStart = 562608, XrefRangeEnd = 562615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object GetProvider()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoReflectionHelper.NativeMethodInfoPtr_GetProvider_Internal_Static_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x000138DF File Offset: 0x00011ADF
		// Note: this type is marked as 'beforefieldinit'.
		static NoReflectionHelper()
		{
			Il2CppClassPointerStore<NoReflectionHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Net.Security", "NoReflectionHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NoReflectionHelper>.NativeClassPtr);
			NoReflectionHelper.NativeMethodInfoPtr_GetProvider_Internal_Static_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoReflectionHelper>.NativeClassPtr, 100663660);
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0000257C File Offset: 0x0000077C
		public NoReflectionHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000275 RID: 629
		private static readonly IntPtr NativeMethodInfoPtr_GetProvider_Internal_Static_Object_0;
	}
}
