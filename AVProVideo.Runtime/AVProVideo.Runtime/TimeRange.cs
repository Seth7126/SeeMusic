using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000060 RID: 96
	[StructLayout(2)]
	public struct TimeRange
	{
		// Token: 0x06000620 RID: 1568 RVA: 0x000200C0 File Offset: 0x0001E2C0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 720300, RefRangeEnd = 720306, XrefRangeStart = 720300, XrefRangeEnd = 720306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeRange(double startTime, double duration)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeRange.NativeMethodInfoPtr__ctor_Public_Void_Double_Double_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x00020118 File Offset: 0x0001E318
		public unsafe double StartTime
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeRange.NativeMethodInfoPtr_get_StartTime_Public_get_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x0002015C File Offset: 0x0001E35C
		public unsafe double EndTime
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeRange.NativeMethodInfoPtr_get_EndTime_Public_get_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x000201A0 File Offset: 0x0001E3A0
		public unsafe double Duration
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeRange.NativeMethodInfoPtr_get_Duration_Public_get_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x000201E4 File Offset: 0x0001E3E4
		// Note: this type is marked as 'beforefieldinit'.
		static TimeRange()
		{
			Il2CppClassPointerStore<TimeRange>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "TimeRange");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeRange>.NativeClassPtr);
			TimeRange.NativeFieldInfoPtr_startTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeRange>.NativeClassPtr, "startTime");
			TimeRange.NativeFieldInfoPtr_duration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeRange>.NativeClassPtr, "duration");
			TimeRange.NativeMethodInfoPtr__ctor_Public_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeRange>.NativeClassPtr, 100664079);
			TimeRange.NativeMethodInfoPtr_get_StartTime_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeRange>.NativeClassPtr, 100664080);
			TimeRange.NativeMethodInfoPtr_get_EndTime_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeRange>.NativeClassPtr, 100664081);
			TimeRange.NativeMethodInfoPtr_get_Duration_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeRange>.NativeClassPtr, 100664082);
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x0002028C File Offset: 0x0001E48C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TimeRange>.NativeClassPtr, ref this));
		}

		// Token: 0x040005CD RID: 1485
		private static readonly IntPtr NativeFieldInfoPtr_startTime;

		// Token: 0x040005CE RID: 1486
		private static readonly IntPtr NativeFieldInfoPtr_duration;

		// Token: 0x040005CF RID: 1487
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Double_Double_0;

		// Token: 0x040005D0 RID: 1488
		private static readonly IntPtr NativeMethodInfoPtr_get_StartTime_Public_get_Double_0;

		// Token: 0x040005D1 RID: 1489
		private static readonly IntPtr NativeMethodInfoPtr_get_EndTime_Public_get_Double_0;

		// Token: 0x040005D2 RID: 1490
		private static readonly IntPtr NativeMethodInfoPtr_get_Duration_Public_get_Double_0;

		// Token: 0x040005D3 RID: 1491
		[FieldOffset(0)]
		public double startTime;

		// Token: 0x040005D4 RID: 1492
		[FieldOffset(8)]
		public double duration;
	}
}
