using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000262 RID: 610
	public static class PlatformHelper : Object
	{
		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06001D9B RID: 7579 RVA: 0x000B0BE4 File Offset: 0x000AEDE4
		public unsafe static int ProcessorCount
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 1289759, RefRangeEnd = 1289768, XrefRangeStart = 1289749, XrefRangeEnd = 1289759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformHelper.NativeMethodInfoPtr_get_ProcessorCount_Internal_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001D9C RID: 7580 RVA: 0x000B0C28 File Offset: 0x000AEE28
		// Note: this type is marked as 'beforefieldinit'.
		static PlatformHelper()
		{
			Il2CppClassPointerStore<PlatformHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "PlatformHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlatformHelper>.NativeClassPtr);
			PlatformHelper.NativeFieldInfoPtr_s_processorCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformHelper>.NativeClassPtr, "s_processorCount");
			PlatformHelper.NativeFieldInfoPtr_s_lastProcessorCountRefreshTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformHelper>.NativeClassPtr, "s_lastProcessorCountRefreshTicks");
			PlatformHelper.NativeFieldInfoPtr_IsSingleProcessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformHelper>.NativeClassPtr, "IsSingleProcessor");
			PlatformHelper.NativeMethodInfoPtr_get_ProcessorCount_Internal_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformHelper>.NativeClassPtr, 100667865);
		}

		// Token: 0x06001D9D RID: 7581 RVA: 0x0000215C File Offset: 0x0000035C
		public PlatformHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06001D9E RID: 7582 RVA: 0x000B0CA8 File Offset: 0x000AEEA8
		// (set) Token: 0x06001D9F RID: 7583 RVA: 0x000B0CC6 File Offset: 0x000AEEC6
		public unsafe static int s_processorCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PlatformHelper.NativeFieldInfoPtr_s_processorCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlatformHelper.NativeFieldInfoPtr_s_processorCount, (void*)(&value));
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06001DA0 RID: 7584 RVA: 0x000B0CD8 File Offset: 0x000AEED8
		// (set) Token: 0x06001DA1 RID: 7585 RVA: 0x000B0CF6 File Offset: 0x000AEEF6
		public unsafe static int s_lastProcessorCountRefreshTicks
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PlatformHelper.NativeFieldInfoPtr_s_lastProcessorCountRefreshTicks, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlatformHelper.NativeFieldInfoPtr_s_lastProcessorCountRefreshTicks, (void*)(&value));
			}
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06001DA2 RID: 7586 RVA: 0x000B0D08 File Offset: 0x000AEF08
		// (set) Token: 0x06001DA3 RID: 7587 RVA: 0x000B0D26 File Offset: 0x000AEF26
		public unsafe static bool IsSingleProcessor
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(PlatformHelper.NativeFieldInfoPtr_IsSingleProcessor, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlatformHelper.NativeFieldInfoPtr_IsSingleProcessor, (void*)(&value));
			}
		}

		// Token: 0x04001D07 RID: 7431
		private static readonly IntPtr NativeFieldInfoPtr_s_processorCount;

		// Token: 0x04001D08 RID: 7432
		private static readonly IntPtr NativeFieldInfoPtr_s_lastProcessorCountRefreshTicks;

		// Token: 0x04001D09 RID: 7433
		private static readonly IntPtr NativeFieldInfoPtr_IsSingleProcessor;

		// Token: 0x04001D0A RID: 7434
		private static readonly IntPtr NativeMethodInfoPtr_get_ProcessorCount_Internal_Static_get_Int32_0;
	}
}
