using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000263 RID: 611
	public static class TimeoutHelper : Object
	{
		// Token: 0x06001DA4 RID: 7588 RVA: 0x000B0D38 File Offset: 0x000AEF38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289768, XrefRangeEnd = 1289769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetTime()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeoutHelper.NativeMethodInfoPtr_GetTime_Public_Static_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001DA5 RID: 7589 RVA: 0x000B0D7C File Offset: 0x000AEF7C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1289770, RefRangeEnd = 1289774, XrefRangeStart = 1289769, XrefRangeEnd = 1289770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int UpdateTimeOut(uint startTime, int originalWaitMillisecondsTimeout)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref originalWaitMillisecondsTimeout;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeoutHelper.NativeMethodInfoPtr_UpdateTimeOut_Public_Static_Int32_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001DA6 RID: 7590 RVA: 0x000B0DE4 File Offset: 0x000AEFE4
		// Note: this type is marked as 'beforefieldinit'.
		static TimeoutHelper()
		{
			Il2CppClassPointerStore<TimeoutHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "TimeoutHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeoutHelper>.NativeClassPtr);
			TimeoutHelper.NativeMethodInfoPtr_GetTime_Public_Static_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeoutHelper>.NativeClassPtr, 100667867);
			TimeoutHelper.NativeMethodInfoPtr_UpdateTimeOut_Public_Static_Int32_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeoutHelper>.NativeClassPtr, 100667868);
		}

		// Token: 0x06001DA7 RID: 7591 RVA: 0x0000215C File Offset: 0x0000035C
		public TimeoutHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001D0B RID: 7435
		private static readonly IntPtr NativeMethodInfoPtr_GetTime_Public_Static_UInt32_0;

		// Token: 0x04001D0C RID: 7436
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTimeOut_Public_Static_Int32_UInt32_Int32_0;
	}
}
