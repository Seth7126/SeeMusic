using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020000D4 RID: 212
	public static class IOSelector : Object
	{
		// Token: 0x06000919 RID: 2329 RVA: 0x0002FE68 File Offset: 0x0002E068
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 570243, RefRangeEnd = 570244, XrefRangeStart = 570242, XrefRangeEnd = 570243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Add(IntPtr handle, IOSelectorJob job)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(job);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IOSelector.NativeMethodInfoPtr_Add_Public_Static_Void_IntPtr_IOSelectorJob_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x0002FEC5 File Offset: 0x0002E0C5
		// Note: this type is marked as 'beforefieldinit'.
		static IOSelector()
		{
			Il2CppClassPointerStore<IOSelector>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System", "IOSelector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IOSelector>.NativeClassPtr);
			IOSelector.NativeMethodInfoPtr_Add_Public_Static_Void_IntPtr_IOSelectorJob_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOSelector>.NativeClassPtr, 100664405);
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x0000257C File Offset: 0x0000077C
		public IOSelector(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400076B RID: 1899
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Static_Void_IntPtr_IOSelectorJob_0;
	}
}
