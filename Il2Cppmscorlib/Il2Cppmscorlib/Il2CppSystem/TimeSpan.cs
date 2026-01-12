using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000156 RID: 342
	[Serializable]
	[StructLayout(2)]
	public struct TimeSpan
	{
		// Token: 0x0600112D RID: 4397 RVA: 0x00067B00 File Offset: 0x00065D00
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 492490, RefRangeEnd = 492497, XrefRangeStart = 492490, XrefRangeEnd = 492497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSpan(long ticks)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ticks;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr__ctor_Public_Void_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600112E RID: 4398 RVA: 0x00067B48 File Offset: 0x00065D48
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 1245011, RefRangeEnd = 1245049, XrefRangeStart = 1245008, XrefRangeEnd = 1245011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSpan(int hours, int minutes, int seconds)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hours;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minutes;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref seconds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600112F RID: 4399 RVA: 0x00067BB4 File Offset: 0x00065DB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1245053, RefRangeEnd = 1245054, XrefRangeStart = 1245049, XrefRangeEnd = 1245053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSpan(int days, int hours, int minutes, int seconds)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref days;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hours;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minutes;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref seconds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001130 RID: 4400 RVA: 0x00067C34 File Offset: 0x00065E34
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1245054, RefRangeEnd = 1245056, XrefRangeStart = 1245054, XrefRangeEnd = 1245054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSpan(int days, int hours, int minutes, int seconds, int milliseconds)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref days;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hours;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minutes;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref seconds;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref milliseconds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06001131 RID: 4401 RVA: 0x00067CC8 File Offset: 0x00065EC8
		public unsafe long Ticks
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_get_Ticks_Public_get_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06001132 RID: 4402 RVA: 0x00067D0C File Offset: 0x00065F0C
		public unsafe int Days
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1245056, RefRangeEnd = 1245057, XrefRangeStart = 1245056, XrefRangeEnd = 1245056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_get_Days_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06001133 RID: 4403 RVA: 0x00067D50 File Offset: 0x00065F50
		public unsafe int Hours
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 1245057, RefRangeEnd = 1245066, XrefRangeStart = 1245057, XrefRangeEnd = 1245057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_get_Hours_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06001134 RID: 4404 RVA: 0x00067D94 File Offset: 0x00065F94
		public unsafe int Milliseconds
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1245066, RefRangeEnd = 1245068, XrefRangeStart = 1245066, XrefRangeEnd = 1245066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_get_Milliseconds_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06001135 RID: 4405 RVA: 0x00067DD8 File Offset: 0x00065FD8
		public unsafe int Minutes
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 1245068, RefRangeEnd = 1245077, XrefRangeStart = 1245068, XrefRangeEnd = 1245068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_get_Minutes_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06001136 RID: 4406 RVA: 0x00067E1C File Offset: 0x0006601C
		public unsafe int Seconds
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1245077, RefRangeEnd = 1245080, XrefRangeStart = 1245077, XrefRangeEnd = 1245077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_get_Seconds_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06001137 RID: 4407 RVA: 0x00067E60 File Offset: 0x00066060
		public unsafe double TotalDays
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1245080, RefRangeEnd = 1245081, XrefRangeStart = 1245080, XrefRangeEnd = 1245080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_get_TotalDays_Public_get_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06001138 RID: 4408 RVA: 0x00067EA4 File Offset: 0x000660A4
		public unsafe double TotalHours
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1245081, RefRangeEnd = 1245083, XrefRangeStart = 1245081, XrefRangeEnd = 1245081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_get_TotalHours_Public_get_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06001139 RID: 4409 RVA: 0x00067EE8 File Offset: 0x000660E8
		public unsafe double TotalMilliseconds
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 1245083, RefRangeEnd = 1245104, XrefRangeStart = 1245083, XrefRangeEnd = 1245083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_get_TotalMilliseconds_Public_get_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x0600113A RID: 4410 RVA: 0x00067F2C File Offset: 0x0006612C
		public unsafe double TotalMinutes
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1245104, RefRangeEnd = 1245106, XrefRangeStart = 1245104, XrefRangeEnd = 1245104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_get_TotalMinutes_Public_get_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x0600113B RID: 4411 RVA: 0x00067F70 File Offset: 0x00066170
		public unsafe double TotalSeconds
		{
			[CallerCount(39)]
			[CachedScanResults(RefRangeStart = 1245106, RefRangeEnd = 1245145, XrefRangeStart = 1245106, XrefRangeEnd = 1245106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_get_TotalSeconds_Public_get_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x00067FB4 File Offset: 0x000661B4
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1245145, RefRangeEnd = 1245154, XrefRangeStart = 1245145, XrefRangeEnd = 1245145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSpan Add(TimeSpan ts)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ts;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_Add_Public_TimeSpan_TimeSpan_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x00068008 File Offset: 0x00066208
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1245154, RefRangeEnd = 1245159, XrefRangeStart = 1245154, XrefRangeEnd = 1245154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Compare(TimeSpan t1, TimeSpan t2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_Compare_Public_Static_Int32_TimeSpan_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x00068070 File Offset: 0x00066270
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1245162, RefRangeEnd = 1245163, XrefRangeStart = 1245159, XrefRangeEnd = 1245162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x000680C8 File Offset: 0x000662C8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1245163, RefRangeEnd = 1245166, XrefRangeStart = 1245163, XrefRangeEnd = 1245163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(TimeSpan value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_TimeSpan_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x0006811C File Offset: 0x0006631C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1245170, RefRangeEnd = 1245173, XrefRangeStart = 1245166, XrefRangeEnd = 1245170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan FromDays(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_FromDays_Public_Static_TimeSpan_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x00068170 File Offset: 0x00066370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1245173, XrefRangeEnd = 1245176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001142 RID: 4418 RVA: 0x000681C8 File Offset: 0x000663C8
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1135403, RefRangeEnd = 1135417, XrefRangeStart = 1135403, XrefRangeEnd = 1135417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(TimeSpan obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref obj;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TimeSpan_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x0006821C File Offset: 0x0006641C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1232508, RefRangeEnd = 1232514, XrefRangeStart = 1232508, XrefRangeEnd = 1232514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x00068260 File Offset: 0x00066460
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1245180, RefRangeEnd = 1245181, XrefRangeStart = 1245176, XrefRangeEnd = 1245180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan FromHours(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_FromHours_Public_Static_TimeSpan_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x000682B4 File Offset: 0x000664B4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1245185, RefRangeEnd = 1245190, XrefRangeStart = 1245181, XrefRangeEnd = 1245185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan Interval(double value, int scale)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_Interval_Private_Static_TimeSpan_Double_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x0006831C File Offset: 0x0006651C
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1245194, RefRangeEnd = 1245211, XrefRangeStart = 1245190, XrefRangeEnd = 1245194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan FromMilliseconds(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_FromMilliseconds_Public_Static_TimeSpan_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x00068370 File Offset: 0x00066570
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1245215, RefRangeEnd = 1245219, XrefRangeStart = 1245211, XrefRangeEnd = 1245215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan FromMinutes(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_FromMinutes_Public_Static_TimeSpan_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x000683C4 File Offset: 0x000665C4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1245223, RefRangeEnd = 1245229, XrefRangeStart = 1245219, XrefRangeEnd = 1245223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSpan Negate()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_Negate_Public_TimeSpan_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x00068408 File Offset: 0x00066608
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 1245233, RefRangeEnd = 1245251, XrefRangeStart = 1245229, XrefRangeEnd = 1245233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan FromSeconds(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_FromSeconds_Public_Static_TimeSpan_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600114A RID: 4426 RVA: 0x0006845C File Offset: 0x0006665C
		[CallerCount(0)]
		public unsafe TimeSpan Subtract(TimeSpan ts)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ts;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_Subtract_Public_TimeSpan_TimeSpan_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x000684B0 File Offset: 0x000666B0
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan FromTicks(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_FromTicks_Public_Static_TimeSpan_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x00068504 File Offset: 0x00066704
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1245251, RefRangeEnd = 1245254, XrefRangeStart = 1245251, XrefRangeEnd = 1245251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long TimeToTicks(int hour, int minute, int second)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hour;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minute;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref second;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_TimeToTicks_Internal_Static_Int64_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x00068580 File Offset: 0x00066780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1245254, XrefRangeEnd = 1245257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan Parse(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_Parse_Public_Static_TimeSpan_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x000685D8 File Offset: 0x000667D8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1245260, RefRangeEnd = 1245263, XrefRangeStart = 1245257, XrefRangeEnd = 1245260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan Parse(string input, IFormatProvider formatProvider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formatProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_Parse_Public_Static_TimeSpan_String_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x00068648 File Offset: 0x00066848
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1245266, RefRangeEnd = 1245278, XrefRangeStart = 1245263, XrefRangeEnd = 1245266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParse(string s, out TimeSpan result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x000686B4 File Offset: 0x000668B4
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1245282, RefRangeEnd = 1245293, XrefRangeStart = 1245278, XrefRangeEnd = 1245282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x000686F0 File Offset: 0x000668F0
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1245297, RefRangeEnd = 1245307, XrefRangeStart = 1245293, XrefRangeEnd = 1245297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(string format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_ToString_Public_String_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x00068744 File Offset: 0x00066944
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1245311, RefRangeEnd = 1245312, XrefRangeStart = 1245307, XrefRangeEnd = 1245311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(string format, IFormatProvider formatProvider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formatProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x000687B0 File Offset: 0x000669B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1245312, XrefRangeEnd = 1245316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = null, IFormatProvider formatProvider = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(destination));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &charsWritten;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(format));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formatProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_TryFormat_Public_Virtual_Final_New_Boolean_Span_1_Char_byref_Int32_ReadOnlySpan_1_Char_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x00068858 File Offset: 0x00066A58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1245320, RefRangeEnd = 1245321, XrefRangeStart = 1245316, XrefRangeEnd = 1245320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan operator -(TimeSpan t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_op_UnaryNegation_Public_Static_TimeSpan_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x000688AC File Offset: 0x00066AAC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1245324, RefRangeEnd = 1245328, XrefRangeStart = 1245321, XrefRangeEnd = 1245324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan operator -(TimeSpan t1, TimeSpan t2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_op_Subtraction_Public_Static_TimeSpan_TimeSpan_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x00068914 File Offset: 0x00066B14
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 1245331, RefRangeEnd = 1245355, XrefRangeStart = 1245328, XrefRangeEnd = 1245331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan operator +(TimeSpan t1, TimeSpan t2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_op_Addition_Public_Static_TimeSpan_TimeSpan_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x0006897C File Offset: 0x00066B7C
		[CallerCount(1835)]
		[CachedScanResults(RefRangeStart = 506673, RefRangeEnd = 508508, XrefRangeStart = 506673, XrefRangeEnd = 508508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(TimeSpan t1, TimeSpan t2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TimeSpan_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x000689E4 File Offset: 0x00066BE4
		[CallerCount(630)]
		[CachedScanResults(RefRangeStart = 934399, RefRangeEnd = 935029, XrefRangeStart = 934399, XrefRangeEnd = 935029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(TimeSpan t1, TimeSpan t2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_TimeSpan_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x00068A4C File Offset: 0x00066C4C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1245355, RefRangeEnd = 1245362, XrefRangeStart = 1245355, XrefRangeEnd = 1245355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator <(TimeSpan t1, TimeSpan t2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_op_LessThan_Public_Static_Boolean_TimeSpan_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x00068AB4 File Offset: 0x00066CB4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1135465, RefRangeEnd = 1135468, XrefRangeStart = 1135465, XrefRangeEnd = 1135468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator <=(TimeSpan t1, TimeSpan t2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_op_LessThanOrEqual_Public_Static_Boolean_TimeSpan_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x00068B1C File Offset: 0x00066D1C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1245362, RefRangeEnd = 1245368, XrefRangeStart = 1245362, XrefRangeEnd = 1245362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator >(TimeSpan t1, TimeSpan t2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_op_GreaterThan_Public_Static_Boolean_TimeSpan_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x00068B84 File Offset: 0x00066D84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1135468, RefRangeEnd = 1135469, XrefRangeStart = 1135468, XrefRangeEnd = 1135469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator >=(TimeSpan t1, TimeSpan t2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpan.NativeMethodInfoPtr_op_GreaterThanOrEqual_Public_Static_Boolean_TimeSpan_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x00068BEC File Offset: 0x00066DEC
		// Note: this type is marked as 'beforefieldinit'.
		static TimeSpan()
		{
			Il2CppClassPointerStore<TimeSpan>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "TimeSpan");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr);
			TimeSpan.NativeFieldInfoPtr_TicksPerMillisecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "TicksPerMillisecond");
			TimeSpan.NativeFieldInfoPtr_MillisecondsPerTick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "MillisecondsPerTick");
			TimeSpan.NativeFieldInfoPtr_TicksPerSecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "TicksPerSecond");
			TimeSpan.NativeFieldInfoPtr_SecondsPerTick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "SecondsPerTick");
			TimeSpan.NativeFieldInfoPtr_TicksPerMinute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "TicksPerMinute");
			TimeSpan.NativeFieldInfoPtr_MinutesPerTick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "MinutesPerTick");
			TimeSpan.NativeFieldInfoPtr_TicksPerHour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "TicksPerHour");
			TimeSpan.NativeFieldInfoPtr_HoursPerTick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "HoursPerTick");
			TimeSpan.NativeFieldInfoPtr_TicksPerDay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "TicksPerDay");
			TimeSpan.NativeFieldInfoPtr_DaysPerTick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "DaysPerTick");
			TimeSpan.NativeFieldInfoPtr_MillisPerSecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "MillisPerSecond");
			TimeSpan.NativeFieldInfoPtr_MillisPerMinute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "MillisPerMinute");
			TimeSpan.NativeFieldInfoPtr_MillisPerHour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "MillisPerHour");
			TimeSpan.NativeFieldInfoPtr_MillisPerDay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "MillisPerDay");
			TimeSpan.NativeFieldInfoPtr_MaxSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "MaxSeconds");
			TimeSpan.NativeFieldInfoPtr_MinSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "MinSeconds");
			TimeSpan.NativeFieldInfoPtr_MaxMilliSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "MaxMilliSeconds");
			TimeSpan.NativeFieldInfoPtr_MinMilliSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "MinMilliSeconds");
			TimeSpan.NativeFieldInfoPtr_TicksPerTenthSecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "TicksPerTenthSecond");
			TimeSpan.NativeFieldInfoPtr_Zero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "Zero");
			TimeSpan.NativeFieldInfoPtr_MaxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "MaxValue");
			TimeSpan.NativeFieldInfoPtr_MinValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "MinValue");
			TimeSpan.NativeFieldInfoPtr__ticks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, "_ticks");
			TimeSpan.NativeMethodInfoPtr__ctor_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665960);
			TimeSpan.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665961);
			TimeSpan.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665962);
			TimeSpan.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665963);
			TimeSpan.NativeMethodInfoPtr_get_Ticks_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665964);
			TimeSpan.NativeMethodInfoPtr_get_Days_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665965);
			TimeSpan.NativeMethodInfoPtr_get_Hours_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665966);
			TimeSpan.NativeMethodInfoPtr_get_Milliseconds_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665967);
			TimeSpan.NativeMethodInfoPtr_get_Minutes_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665968);
			TimeSpan.NativeMethodInfoPtr_get_Seconds_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665969);
			TimeSpan.NativeMethodInfoPtr_get_TotalDays_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665970);
			TimeSpan.NativeMethodInfoPtr_get_TotalHours_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665971);
			TimeSpan.NativeMethodInfoPtr_get_TotalMilliseconds_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665972);
			TimeSpan.NativeMethodInfoPtr_get_TotalMinutes_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665973);
			TimeSpan.NativeMethodInfoPtr_get_TotalSeconds_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665974);
			TimeSpan.NativeMethodInfoPtr_Add_Public_TimeSpan_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665975);
			TimeSpan.NativeMethodInfoPtr_Compare_Public_Static_Int32_TimeSpan_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665976);
			TimeSpan.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665977);
			TimeSpan.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665978);
			TimeSpan.NativeMethodInfoPtr_FromDays_Public_Static_TimeSpan_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665979);
			TimeSpan.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665980);
			TimeSpan.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665981);
			TimeSpan.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665982);
			TimeSpan.NativeMethodInfoPtr_FromHours_Public_Static_TimeSpan_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665983);
			TimeSpan.NativeMethodInfoPtr_Interval_Private_Static_TimeSpan_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665984);
			TimeSpan.NativeMethodInfoPtr_FromMilliseconds_Public_Static_TimeSpan_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665985);
			TimeSpan.NativeMethodInfoPtr_FromMinutes_Public_Static_TimeSpan_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665986);
			TimeSpan.NativeMethodInfoPtr_Negate_Public_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665987);
			TimeSpan.NativeMethodInfoPtr_FromSeconds_Public_Static_TimeSpan_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665988);
			TimeSpan.NativeMethodInfoPtr_Subtract_Public_TimeSpan_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665989);
			TimeSpan.NativeMethodInfoPtr_FromTicks_Public_Static_TimeSpan_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665990);
			TimeSpan.NativeMethodInfoPtr_TimeToTicks_Internal_Static_Int64_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665991);
			TimeSpan.NativeMethodInfoPtr_Parse_Public_Static_TimeSpan_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665992);
			TimeSpan.NativeMethodInfoPtr_Parse_Public_Static_TimeSpan_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665993);
			TimeSpan.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665994);
			TimeSpan.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665995);
			TimeSpan.NativeMethodInfoPtr_ToString_Public_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665996);
			TimeSpan.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665997);
			TimeSpan.NativeMethodInfoPtr_TryFormat_Public_Virtual_Final_New_Boolean_Span_1_Char_byref_Int32_ReadOnlySpan_1_Char_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665998);
			TimeSpan.NativeMethodInfoPtr_op_UnaryNegation_Public_Static_TimeSpan_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100665999);
			TimeSpan.NativeMethodInfoPtr_op_Subtraction_Public_Static_TimeSpan_TimeSpan_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100666000);
			TimeSpan.NativeMethodInfoPtr_op_Addition_Public_Static_TimeSpan_TimeSpan_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100666001);
			TimeSpan.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TimeSpan_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100666002);
			TimeSpan.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_TimeSpan_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100666003);
			TimeSpan.NativeMethodInfoPtr_op_LessThan_Public_Static_Boolean_TimeSpan_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100666004);
			TimeSpan.NativeMethodInfoPtr_op_LessThanOrEqual_Public_Static_Boolean_TimeSpan_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100666005);
			TimeSpan.NativeMethodInfoPtr_op_GreaterThan_Public_Static_Boolean_TimeSpan_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100666006);
			TimeSpan.NativeMethodInfoPtr_op_GreaterThanOrEqual_Public_Static_Boolean_TimeSpan_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, 100666007);
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x000691A8 File Offset: 0x000673A8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TimeSpan>.NativeClassPtr, ref this));
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x0600115F RID: 4447 RVA: 0x000691BC File Offset: 0x000673BC
		// (set) Token: 0x06001160 RID: 4448 RVA: 0x000691DA File Offset: 0x000673DA
		public unsafe static long TicksPerMillisecond
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(TimeSpan.NativeFieldInfoPtr_TicksPerMillisecond, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpan.NativeFieldInfoPtr_TicksPerMillisecond, (void*)(&value));
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06001161 RID: 4449 RVA: 0x000691EC File Offset: 0x000673EC
		// (set) Token: 0x06001162 RID: 4450 RVA: 0x0006920A File Offset: 0x0006740A
		public unsafe static double MillisecondsPerTick
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(TimeSpan.NativeFieldInfoPtr_MillisecondsPerTick, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpan.NativeFieldInfoPtr_MillisecondsPerTick, (void*)(&value));
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06001163 RID: 4451 RVA: 0x0006921C File Offset: 0x0006741C
		// (set) Token: 0x06001164 RID: 4452 RVA: 0x0006923A File Offset: 0x0006743A
		public unsafe static long TicksPerSecond
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(TimeSpan.NativeFieldInfoPtr_TicksPerSecond, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpan.NativeFieldInfoPtr_TicksPerSecond, (void*)(&value));
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06001165 RID: 4453 RVA: 0x0006924C File Offset: 0x0006744C
		// (set) Token: 0x06001166 RID: 4454 RVA: 0x0006926A File Offset: 0x0006746A
		public unsafe static double SecondsPerTick
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(TimeSpan.NativeFieldInfoPtr_SecondsPerTick, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpan.NativeFieldInfoPtr_SecondsPerTick, (void*)(&value));
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06001167 RID: 4455 RVA: 0x0006927C File Offset: 0x0006747C
		// (set) Token: 0x06001168 RID: 4456 RVA: 0x0006929A File Offset: 0x0006749A
		public unsafe static long TicksPerMinute
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(TimeSpan.NativeFieldInfoPtr_TicksPerMinute, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpan.NativeFieldInfoPtr_TicksPerMinute, (void*)(&value));
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06001169 RID: 4457 RVA: 0x000692AC File Offset: 0x000674AC
		// (set) Token: 0x0600116A RID: 4458 RVA: 0x000692CA File Offset: 0x000674CA
		public unsafe static double MinutesPerTick
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(TimeSpan.NativeFieldInfoPtr_MinutesPerTick, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpan.NativeFieldInfoPtr_MinutesPerTick, (void*)(&value));
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x0600116B RID: 4459 RVA: 0x000692DC File Offset: 0x000674DC
		// (set) Token: 0x0600116C RID: 4460 RVA: 0x000692FA File Offset: 0x000674FA
		public unsafe static long TicksPerHour
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(TimeSpan.NativeFieldInfoPtr_TicksPerHour, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpan.NativeFieldInfoPtr_TicksPerHour, (void*)(&value));
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x0600116D RID: 4461 RVA: 0x0006930C File Offset: 0x0006750C
		// (set) Token: 0x0600116E RID: 4462 RVA: 0x0006932A File Offset: 0x0006752A
		public unsafe static double HoursPerTick
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(TimeSpan.NativeFieldInfoPtr_HoursPerTick, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpan.NativeFieldInfoPtr_HoursPerTick, (void*)(&value));
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x0600116F RID: 4463 RVA: 0x0006933C File Offset: 0x0006753C
		// (set) Token: 0x06001170 RID: 4464 RVA: 0x0006935A File Offset: 0x0006755A
		public unsafe static long TicksPerDay
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(TimeSpan.NativeFieldInfoPtr_TicksPerDay, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpan.NativeFieldInfoPtr_TicksPerDay, (void*)(&value));
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06001171 RID: 4465 RVA: 0x0006936C File Offset: 0x0006756C
		// (set) Token: 0x06001172 RID: 4466 RVA: 0x0006938A File Offset: 0x0006758A
		public unsafe static double DaysPerTick
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(TimeSpan.NativeFieldInfoPtr_DaysPerTick, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpan.NativeFieldInfoPtr_DaysPerTick, (void*)(&value));
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06001173 RID: 4467 RVA: 0x0006939C File Offset: 0x0006759C
		// (set) Token: 0x06001174 RID: 4468 RVA: 0x000693BA File Offset: 0x000675BA
		public unsafe static int MillisPerSecond
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TimeSpan.NativeFieldInfoPtr_MillisPerSecond, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpan.NativeFieldInfoPtr_MillisPerSecond, (void*)(&value));
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06001175 RID: 4469 RVA: 0x000693CC File Offset: 0x000675CC
		// (set) Token: 0x06001176 RID: 4470 RVA: 0x000693EA File Offset: 0x000675EA
		public unsafe static int MillisPerMinute
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TimeSpan.NativeFieldInfoPtr_MillisPerMinute, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpan.NativeFieldInfoPtr_MillisPerMinute, (void*)(&value));
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06001177 RID: 4471 RVA: 0x000693FC File Offset: 0x000675FC
		// (set) Token: 0x06001178 RID: 4472 RVA: 0x0006941A File Offset: 0x0006761A
		public unsafe static int MillisPerHour
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TimeSpan.NativeFieldInfoPtr_MillisPerHour, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpan.NativeFieldInfoPtr_MillisPerHour, (void*)(&value));
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06001179 RID: 4473 RVA: 0x0006942C File Offset: 0x0006762C
		// (set) Token: 0x0600117A RID: 4474 RVA: 0x0006944A File Offset: 0x0006764A
		public unsafe static int MillisPerDay
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TimeSpan.NativeFieldInfoPtr_MillisPerDay, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpan.NativeFieldInfoPtr_MillisPerDay, (void*)(&value));
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x0600117B RID: 4475 RVA: 0x0006945C File Offset: 0x0006765C
		// (set) Token: 0x0600117C RID: 4476 RVA: 0x0006947A File Offset: 0x0006767A
		public unsafe static long MaxSeconds
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(TimeSpan.NativeFieldInfoPtr_MaxSeconds, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpan.NativeFieldInfoPtr_MaxSeconds, (void*)(&value));
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x0600117D RID: 4477 RVA: 0x0006948C File Offset: 0x0006768C
		// (set) Token: 0x0600117E RID: 4478 RVA: 0x000694AA File Offset: 0x000676AA
		public unsafe static long MinSeconds
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(TimeSpan.NativeFieldInfoPtr_MinSeconds, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpan.NativeFieldInfoPtr_MinSeconds, (void*)(&value));
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x0600117F RID: 4479 RVA: 0x000694BC File Offset: 0x000676BC
		// (set) Token: 0x06001180 RID: 4480 RVA: 0x000694DA File Offset: 0x000676DA
		public unsafe static long MaxMilliSeconds
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(TimeSpan.NativeFieldInfoPtr_MaxMilliSeconds, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpan.NativeFieldInfoPtr_MaxMilliSeconds, (void*)(&value));
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06001181 RID: 4481 RVA: 0x000694EC File Offset: 0x000676EC
		// (set) Token: 0x06001182 RID: 4482 RVA: 0x0006950A File Offset: 0x0006770A
		public unsafe static long MinMilliSeconds
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(TimeSpan.NativeFieldInfoPtr_MinMilliSeconds, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpan.NativeFieldInfoPtr_MinMilliSeconds, (void*)(&value));
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06001183 RID: 4483 RVA: 0x0006951C File Offset: 0x0006771C
		// (set) Token: 0x06001184 RID: 4484 RVA: 0x0006953A File Offset: 0x0006773A
		public unsafe static long TicksPerTenthSecond
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(TimeSpan.NativeFieldInfoPtr_TicksPerTenthSecond, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpan.NativeFieldInfoPtr_TicksPerTenthSecond, (void*)(&value));
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x0006954C File Offset: 0x0006774C
		// (set) Token: 0x06001186 RID: 4486 RVA: 0x0006956A File Offset: 0x0006776A
		public unsafe static TimeSpan Zero
		{
			get
			{
				TimeSpan timeSpan;
				IL2CPP.il2cpp_field_static_get_value(TimeSpan.NativeFieldInfoPtr_Zero, (void*)(&timeSpan));
				return timeSpan;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpan.NativeFieldInfoPtr_Zero, (void*)(&value));
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06001187 RID: 4487 RVA: 0x0006957C File Offset: 0x0006777C
		// (set) Token: 0x06001188 RID: 4488 RVA: 0x0006959A File Offset: 0x0006779A
		public unsafe static TimeSpan MaxValue
		{
			get
			{
				TimeSpan timeSpan;
				IL2CPP.il2cpp_field_static_get_value(TimeSpan.NativeFieldInfoPtr_MaxValue, (void*)(&timeSpan));
				return timeSpan;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpan.NativeFieldInfoPtr_MaxValue, (void*)(&value));
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06001189 RID: 4489 RVA: 0x000695AC File Offset: 0x000677AC
		// (set) Token: 0x0600118A RID: 4490 RVA: 0x000695CA File Offset: 0x000677CA
		public unsafe static TimeSpan MinValue
		{
			get
			{
				TimeSpan timeSpan;
				IL2CPP.il2cpp_field_static_get_value(TimeSpan.NativeFieldInfoPtr_MinValue, (void*)(&timeSpan));
				return timeSpan;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpan.NativeFieldInfoPtr_MinValue, (void*)(&value));
			}
		}

		// Token: 0x04000F9C RID: 3996
		private static readonly IntPtr NativeFieldInfoPtr_TicksPerMillisecond;

		// Token: 0x04000F9D RID: 3997
		private static readonly IntPtr NativeFieldInfoPtr_MillisecondsPerTick;

		// Token: 0x04000F9E RID: 3998
		private static readonly IntPtr NativeFieldInfoPtr_TicksPerSecond;

		// Token: 0x04000F9F RID: 3999
		private static readonly IntPtr NativeFieldInfoPtr_SecondsPerTick;

		// Token: 0x04000FA0 RID: 4000
		private static readonly IntPtr NativeFieldInfoPtr_TicksPerMinute;

		// Token: 0x04000FA1 RID: 4001
		private static readonly IntPtr NativeFieldInfoPtr_MinutesPerTick;

		// Token: 0x04000FA2 RID: 4002
		private static readonly IntPtr NativeFieldInfoPtr_TicksPerHour;

		// Token: 0x04000FA3 RID: 4003
		private static readonly IntPtr NativeFieldInfoPtr_HoursPerTick;

		// Token: 0x04000FA4 RID: 4004
		private static readonly IntPtr NativeFieldInfoPtr_TicksPerDay;

		// Token: 0x04000FA5 RID: 4005
		private static readonly IntPtr NativeFieldInfoPtr_DaysPerTick;

		// Token: 0x04000FA6 RID: 4006
		private static readonly IntPtr NativeFieldInfoPtr_MillisPerSecond;

		// Token: 0x04000FA7 RID: 4007
		private static readonly IntPtr NativeFieldInfoPtr_MillisPerMinute;

		// Token: 0x04000FA8 RID: 4008
		private static readonly IntPtr NativeFieldInfoPtr_MillisPerHour;

		// Token: 0x04000FA9 RID: 4009
		private static readonly IntPtr NativeFieldInfoPtr_MillisPerDay;

		// Token: 0x04000FAA RID: 4010
		private static readonly IntPtr NativeFieldInfoPtr_MaxSeconds;

		// Token: 0x04000FAB RID: 4011
		private static readonly IntPtr NativeFieldInfoPtr_MinSeconds;

		// Token: 0x04000FAC RID: 4012
		private static readonly IntPtr NativeFieldInfoPtr_MaxMilliSeconds;

		// Token: 0x04000FAD RID: 4013
		private static readonly IntPtr NativeFieldInfoPtr_MinMilliSeconds;

		// Token: 0x04000FAE RID: 4014
		private static readonly IntPtr NativeFieldInfoPtr_TicksPerTenthSecond;

		// Token: 0x04000FAF RID: 4015
		private static readonly IntPtr NativeFieldInfoPtr_Zero;

		// Token: 0x04000FB0 RID: 4016
		private static readonly IntPtr NativeFieldInfoPtr_MaxValue;

		// Token: 0x04000FB1 RID: 4017
		private static readonly IntPtr NativeFieldInfoPtr_MinValue;

		// Token: 0x04000FB2 RID: 4018
		private static readonly IntPtr NativeFieldInfoPtr__ticks;

		// Token: 0x04000FB3 RID: 4019
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_0;

		// Token: 0x04000FB4 RID: 4020
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x04000FB5 RID: 4021
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_0;

		// Token: 0x04000FB6 RID: 4022
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_0;

		// Token: 0x04000FB7 RID: 4023
		private static readonly IntPtr NativeMethodInfoPtr_get_Ticks_Public_get_Int64_0;

		// Token: 0x04000FB8 RID: 4024
		private static readonly IntPtr NativeMethodInfoPtr_get_Days_Public_get_Int32_0;

		// Token: 0x04000FB9 RID: 4025
		private static readonly IntPtr NativeMethodInfoPtr_get_Hours_Public_get_Int32_0;

		// Token: 0x04000FBA RID: 4026
		private static readonly IntPtr NativeMethodInfoPtr_get_Milliseconds_Public_get_Int32_0;

		// Token: 0x04000FBB RID: 4027
		private static readonly IntPtr NativeMethodInfoPtr_get_Minutes_Public_get_Int32_0;

		// Token: 0x04000FBC RID: 4028
		private static readonly IntPtr NativeMethodInfoPtr_get_Seconds_Public_get_Int32_0;

		// Token: 0x04000FBD RID: 4029
		private static readonly IntPtr NativeMethodInfoPtr_get_TotalDays_Public_get_Double_0;

		// Token: 0x04000FBE RID: 4030
		private static readonly IntPtr NativeMethodInfoPtr_get_TotalHours_Public_get_Double_0;

		// Token: 0x04000FBF RID: 4031
		private static readonly IntPtr NativeMethodInfoPtr_get_TotalMilliseconds_Public_get_Double_0;

		// Token: 0x04000FC0 RID: 4032
		private static readonly IntPtr NativeMethodInfoPtr_get_TotalMinutes_Public_get_Double_0;

		// Token: 0x04000FC1 RID: 4033
		private static readonly IntPtr NativeMethodInfoPtr_get_TotalSeconds_Public_get_Double_0;

		// Token: 0x04000FC2 RID: 4034
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_TimeSpan_TimeSpan_0;

		// Token: 0x04000FC3 RID: 4035
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Static_Int32_TimeSpan_TimeSpan_0;

		// Token: 0x04000FC4 RID: 4036
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x04000FC5 RID: 4037
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_TimeSpan_0;

		// Token: 0x04000FC6 RID: 4038
		private static readonly IntPtr NativeMethodInfoPtr_FromDays_Public_Static_TimeSpan_Double_0;

		// Token: 0x04000FC7 RID: 4039
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000FC8 RID: 4040
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TimeSpan_0;

		// Token: 0x04000FC9 RID: 4041
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000FCA RID: 4042
		private static readonly IntPtr NativeMethodInfoPtr_FromHours_Public_Static_TimeSpan_Double_0;

		// Token: 0x04000FCB RID: 4043
		private static readonly IntPtr NativeMethodInfoPtr_Interval_Private_Static_TimeSpan_Double_Int32_0;

		// Token: 0x04000FCC RID: 4044
		private static readonly IntPtr NativeMethodInfoPtr_FromMilliseconds_Public_Static_TimeSpan_Double_0;

		// Token: 0x04000FCD RID: 4045
		private static readonly IntPtr NativeMethodInfoPtr_FromMinutes_Public_Static_TimeSpan_Double_0;

		// Token: 0x04000FCE RID: 4046
		private static readonly IntPtr NativeMethodInfoPtr_Negate_Public_TimeSpan_0;

		// Token: 0x04000FCF RID: 4047
		private static readonly IntPtr NativeMethodInfoPtr_FromSeconds_Public_Static_TimeSpan_Double_0;

		// Token: 0x04000FD0 RID: 4048
		private static readonly IntPtr NativeMethodInfoPtr_Subtract_Public_TimeSpan_TimeSpan_0;

		// Token: 0x04000FD1 RID: 4049
		private static readonly IntPtr NativeMethodInfoPtr_FromTicks_Public_Static_TimeSpan_Int64_0;

		// Token: 0x04000FD2 RID: 4050
		private static readonly IntPtr NativeMethodInfoPtr_TimeToTicks_Internal_Static_Int64_Int32_Int32_Int32_0;

		// Token: 0x04000FD3 RID: 4051
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Static_TimeSpan_String_0;

		// Token: 0x04000FD4 RID: 4052
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Static_TimeSpan_String_IFormatProvider_0;

		// Token: 0x04000FD5 RID: 4053
		private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_TimeSpan_0;

		// Token: 0x04000FD6 RID: 4054
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000FD7 RID: 4055
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_String_String_0;

		// Token: 0x04000FD8 RID: 4056
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0;

		// Token: 0x04000FD9 RID: 4057
		private static readonly IntPtr NativeMethodInfoPtr_TryFormat_Public_Virtual_Final_New_Boolean_Span_1_Char_byref_Int32_ReadOnlySpan_1_Char_IFormatProvider_0;

		// Token: 0x04000FDA RID: 4058
		private static readonly IntPtr NativeMethodInfoPtr_op_UnaryNegation_Public_Static_TimeSpan_TimeSpan_0;

		// Token: 0x04000FDB RID: 4059
		private static readonly IntPtr NativeMethodInfoPtr_op_Subtraction_Public_Static_TimeSpan_TimeSpan_TimeSpan_0;

		// Token: 0x04000FDC RID: 4060
		private static readonly IntPtr NativeMethodInfoPtr_op_Addition_Public_Static_TimeSpan_TimeSpan_TimeSpan_0;

		// Token: 0x04000FDD RID: 4061
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TimeSpan_TimeSpan_0;

		// Token: 0x04000FDE RID: 4062
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_TimeSpan_TimeSpan_0;

		// Token: 0x04000FDF RID: 4063
		private static readonly IntPtr NativeMethodInfoPtr_op_LessThan_Public_Static_Boolean_TimeSpan_TimeSpan_0;

		// Token: 0x04000FE0 RID: 4064
		private static readonly IntPtr NativeMethodInfoPtr_op_LessThanOrEqual_Public_Static_Boolean_TimeSpan_TimeSpan_0;

		// Token: 0x04000FE1 RID: 4065
		private static readonly IntPtr NativeMethodInfoPtr_op_GreaterThan_Public_Static_Boolean_TimeSpan_TimeSpan_0;

		// Token: 0x04000FE2 RID: 4066
		private static readonly IntPtr NativeMethodInfoPtr_op_GreaterThanOrEqual_Public_Static_Boolean_TimeSpan_TimeSpan_0;

		// Token: 0x04000FE3 RID: 4067
		[FieldOffset(0)]
		public readonly long _ticks;
	}
}
