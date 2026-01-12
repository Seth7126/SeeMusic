using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x020001DF RID: 479
	public static class Logging : Object
	{
		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06001B80 RID: 7040 RVA: 0x0008CAB4 File Offset: 0x0008ACB4
		public unsafe static bool On
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Logging.NativeMethodInfoPtr_get_On_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001B81 RID: 7041 RVA: 0x0008CAF5 File Offset: 0x0008ACF5
		// Note: this type is marked as 'beforefieldinit'.
		static Logging()
		{
			Il2CppClassPointerStore<Logging>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "Logging");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Logging>.NativeClassPtr);
			Logging.NativeMethodInfoPtr_get_On_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Logging>.NativeClassPtr, 100666809);
		}

		// Token: 0x06001B82 RID: 7042 RVA: 0x0000257C File Offset: 0x0000077C
		public Logging(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400168F RID: 5775
		private static readonly IntPtr NativeMethodInfoPtr_get_On_Internal_Static_get_Boolean_0;
	}
}
