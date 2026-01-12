using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x0200057C RID: 1404
	public static class RuntimeFeature : Object
	{
		// Token: 0x17000FFC RID: 4092
		// (get) Token: 0x0600435C RID: 17244 RVA: 0x0016BFE8 File Offset: 0x0016A1E8
		public unsafe static bool IsDynamicCodeSupported
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeFeature.NativeMethodInfoPtr_get_IsDynamicCodeSupported_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600435D RID: 17245 RVA: 0x0016C029 File Offset: 0x0016A229
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeFeature()
		{
			Il2CppClassPointerStore<RuntimeFeature>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "RuntimeFeature");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeFeature>.NativeClassPtr);
			RuntimeFeature.NativeMethodInfoPtr_get_IsDynamicCodeSupported_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeFeature>.NativeClassPtr, 100672241);
		}

		// Token: 0x0600435E RID: 17246 RVA: 0x0000215C File Offset: 0x0000035C
		public RuntimeFeature(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003856 RID: 14422
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDynamicCodeSupported_Public_Static_get_Boolean_0;
	}
}
