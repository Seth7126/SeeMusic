using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000061 RID: 97
	public class TimeRanges : Object
	{
		// Token: 0x06000626 RID: 1574 RVA: 0x000202A0 File Offset: 0x0001E4A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1058766, RefRangeEnd = 1058768, XrefRangeStart = 1058761, XrefRangeEnd = 1058766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeRanges()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeRanges>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeRanges.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x000202EC File Offset: 0x0001E4EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1053595, RefRangeEnd = 1053597, XrefRangeStart = 1053595, XrefRangeEnd = 1053597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeRanges.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x170001E2 RID: 482
		public unsafe TimeRange this[int index]
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeRanges.NativeMethodInfoPtr_get_Item_Public_get_TimeRange_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x000203A8 File Offset: 0x0001E5A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058768, XrefRangeEnd = 1058792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimeRanges.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x00020400 File Offset: 0x0001E600
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058792, XrefRangeEnd = 1058799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeRanges(Il2CppStructArray<TimeRange> ranges)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeRanges>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ranges);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeRanges.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_TimeRange_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00020464 File Offset: 0x0001E664
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1058805, RefRangeEnd = 1058814, XrefRangeStart = 1058799, XrefRangeEnd = 1058805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CalculateRange()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeRanges.NativeMethodInfoPtr_CalculateRange_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x000204A8 File Offset: 0x0001E6A8
		public unsafe int Count
		{
			[CallerCount(167)]
			[CachedScanResults(RefRangeStart = 726975, RefRangeEnd = 727142, XrefRangeStart = 726975, XrefRangeEnd = 727142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeRanges.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x000204F8 File Offset: 0x0001E6F8
		public unsafe double MinTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeRanges.NativeMethodInfoPtr_get_MinTime_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x00020548 File Offset: 0x0001E748
		public unsafe double MaxTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeRanges.NativeMethodInfoPtr_get_MaxTime_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x00020598 File Offset: 0x0001E798
		public unsafe double Duration
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeRanges.NativeMethodInfoPtr_get_Duration_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x000205E8 File Offset: 0x0001E7E8
		// Note: this type is marked as 'beforefieldinit'.
		static TimeRanges()
		{
			Il2CppClassPointerStore<TimeRanges>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "TimeRanges");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeRanges>.NativeClassPtr);
			TimeRanges.NativeFieldInfoPtr__ranges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeRanges>.NativeClassPtr, "_ranges");
			TimeRanges.NativeFieldInfoPtr__minTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeRanges>.NativeClassPtr, "_minTime");
			TimeRanges.NativeFieldInfoPtr__maxTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeRanges>.NativeClassPtr, "_maxTime");
			TimeRanges.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeRanges>.NativeClassPtr, 100664083);
			TimeRanges.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeRanges>.NativeClassPtr, 100664084);
			TimeRanges.NativeMethodInfoPtr_get_Item_Public_get_TimeRange_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeRanges>.NativeClassPtr, 100664085);
			TimeRanges.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeRanges>.NativeClassPtr, 100664086);
			TimeRanges.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_TimeRange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeRanges>.NativeClassPtr, 100664087);
			TimeRanges.NativeMethodInfoPtr_CalculateRange_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeRanges>.NativeClassPtr, 100664088);
			TimeRanges.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeRanges>.NativeClassPtr, 100664089);
			TimeRanges.NativeMethodInfoPtr_get_MinTime_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeRanges>.NativeClassPtr, 100664090);
			TimeRanges.NativeMethodInfoPtr_get_MaxTime_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeRanges>.NativeClassPtr, 100664091);
			TimeRanges.NativeMethodInfoPtr_get_Duration_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeRanges>.NativeClassPtr, 100664092);
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
		public TimeRanges(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x0002071C File Offset: 0x0001E91C
		// (set) Token: 0x06000633 RID: 1587 RVA: 0x00020750 File Offset: 0x0001E950
		public unsafe Il2CppStructArray<TimeRange> _ranges
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeRanges.NativeFieldInfoPtr__ranges);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<TimeRange>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeRanges.NativeFieldInfoPtr__ranges), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x00020778 File Offset: 0x0001E978
		// (set) Token: 0x06000635 RID: 1589 RVA: 0x000207A0 File Offset: 0x0001E9A0
		public unsafe double _minTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeRanges.NativeFieldInfoPtr__minTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeRanges.NativeFieldInfoPtr__minTime)) = value;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x000207C4 File Offset: 0x0001E9C4
		// (set) Token: 0x06000637 RID: 1591 RVA: 0x000207EC File Offset: 0x0001E9EC
		public unsafe double _maxTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeRanges.NativeFieldInfoPtr__maxTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeRanges.NativeFieldInfoPtr__maxTime)) = value;
			}
		}

		// Token: 0x040005D5 RID: 1493
		private static readonly IntPtr NativeFieldInfoPtr__ranges;

		// Token: 0x040005D6 RID: 1494
		private static readonly IntPtr NativeFieldInfoPtr__minTime;

		// Token: 0x040005D7 RID: 1495
		private static readonly IntPtr NativeFieldInfoPtr__maxTime;

		// Token: 0x040005D8 RID: 1496
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x040005D9 RID: 1497
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0;

		// Token: 0x040005DA RID: 1498
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_TimeRange_Int32_0;

		// Token: 0x040005DB RID: 1499
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040005DC RID: 1500
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_TimeRange_0;

		// Token: 0x040005DD RID: 1501
		private static readonly IntPtr NativeMethodInfoPtr_CalculateRange_Internal_Void_0;

		// Token: 0x040005DE RID: 1502
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x040005DF RID: 1503
		private static readonly IntPtr NativeMethodInfoPtr_get_MinTime_Public_get_Double_0;

		// Token: 0x040005E0 RID: 1504
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxTime_Public_get_Double_0;

		// Token: 0x040005E1 RID: 1505
		private static readonly IntPtr NativeMethodInfoPtr_get_Duration_Public_get_Double_0;
	}
}
