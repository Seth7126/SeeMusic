using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200055A RID: 1370
	public static class ClassLibraryInitializer : Object
	{
		// Token: 0x06001C91 RID: 7313 RVA: 0x0005A390 File Offset: 0x00058590
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Init()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassLibraryInitializer.NativeMethodInfoPtr_Init_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C92 RID: 7314 RVA: 0x0005A3C3 File Offset: 0x000585C3
		// Note: this type is marked as 'beforefieldinit'.
		static ClassLibraryInitializer()
		{
			Il2CppClassPointerStore<ClassLibraryInitializer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "ClassLibraryInitializer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ClassLibraryInitializer>.NativeClassPtr);
			ClassLibraryInitializer.NativeMethodInfoPtr_Init_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassLibraryInitializer>.NativeClassPtr, 100665343);
		}

		// Token: 0x06001C93 RID: 7315 RVA: 0x000039F2 File Offset: 0x00001BF2
		public ClassLibraryInitializer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040011DF RID: 4575
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Static_Void_0;
	}
}
