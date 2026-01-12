using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Globalization;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x020000D4 RID: 212
	[Serializable]
	[StructLayout(2)]
	public struct DateTime
	{
		// Token: 0x06000A81 RID: 2689 RVA: 0x0003F87C File Offset: 0x0003DA7C
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1222491, RefRangeEnd = 1222504, XrefRangeStart = 1222491, XrefRangeEnd = 1222491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime(long ticks)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ticks;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr__ctor_Public_Void_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x0003F8C4 File Offset: 0x0003DAC4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 492490, RefRangeEnd = 492497, XrefRangeStart = 492490, XrefRangeEnd = 492497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime(ulong dateData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateData;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr__ctor_Private_Void_UInt64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x0003F90C File Offset: 0x0003DB0C
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 1222504, RefRangeEnd = 1222525, XrefRangeStart = 1222504, XrefRangeEnd = 1222504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime(long ticks, DateTimeKind kind)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ticks;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr__ctor_Public_Void_Int64_DateTimeKind_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x0003F964 File Offset: 0x0003DB64
		[CallerCount(0)]
		public unsafe DateTime(long ticks, DateTimeKind kind, bool isAmbiguousDst)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ticks;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kind;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isAmbiguousDst;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr__ctor_Internal_Void_Int64_DateTimeKind_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x0003F9D0 File Offset: 0x0003DBD0
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 1222529, RefRangeEnd = 1222567, XrefRangeStart = 1222525, XrefRangeEnd = 1222529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime(int year, int month, int day)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref day;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x0003FA3C File Offset: 0x0003DC3C
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1222572, RefRangeEnd = 1222583, XrefRangeStart = 1222567, XrefRangeEnd = 1222572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime(int year, int month, int day, int hour, int minute, int second)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref day;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hour;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minute;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref second;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x0003FAE0 File Offset: 0x0003DCE0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1222588, RefRangeEnd = 1222591, XrefRangeStart = 1222583, XrefRangeEnd = 1222588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime(int year, int month, int day, int hour, int minute, int second, DateTimeKind kind)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref day;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hour;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minute;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref second;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Int32_DateTimeKind_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x0003FB98 File Offset: 0x0003DD98
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1222596, RefRangeEnd = 1222611, XrefRangeStart = 1222591, XrefRangeEnd = 1222596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime(int year, int month, int day, int hour, int minute, int second, int millisecond)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref day;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hour;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minute;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref second;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref millisecond;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x0003FC50 File Offset: 0x0003DE50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1222616, RefRangeEnd = 1222617, XrefRangeStart = 1222611, XrefRangeEnd = 1222616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, DateTimeKind kind)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref day;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hour;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minute;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref second;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref millisecond;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_DateTimeKind_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x0003FD1C File Offset: 0x0003DF1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1222623, RefRangeEnd = 1222624, XrefRangeStart = 1222617, XrefRangeEnd = 1222623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, Calendar calendar)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref day;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hour;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minute;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref second;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref millisecond;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(calendar);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Calendar_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x0003FDEC File Offset: 0x0003DFEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1222624, XrefRangeEnd = 1222655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime(SerializationInfo info, StreamingContext context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000A8C RID: 2700 RVA: 0x0003FE54 File Offset: 0x0003E054
		public unsafe long InternalTicks
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_get_InternalTicks_Internal_get_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000A8D RID: 2701 RVA: 0x0003FE98 File Offset: 0x0003E098
		public unsafe ulong InternalKind
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_get_InternalKind_Private_get_UInt64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x0003FEDC File Offset: 0x0003E0DC
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1222659, RefRangeEnd = 1222668, XrefRangeStart = 1222655, XrefRangeEnd = 1222659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime Add(TimeSpan value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_Add_Public_DateTime_TimeSpan_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x0003FF30 File Offset: 0x0003E130
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1222681, RefRangeEnd = 1222684, XrefRangeStart = 1222668, XrefRangeEnd = 1222681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime Add(double value, int scale)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_Add_Private_DateTime_Double_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x0003FF98 File Offset: 0x0003E198
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1222688, RefRangeEnd = 1222700, XrefRangeStart = 1222684, XrefRangeEnd = 1222688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime AddDays(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_AddDays_Public_DateTime_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x0003FFEC File Offset: 0x0003E1EC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1222704, RefRangeEnd = 1222710, XrefRangeStart = 1222700, XrefRangeEnd = 1222704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime AddMilliseconds(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_AddMilliseconds_Public_DateTime_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x00040040 File Offset: 0x0003E240
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1222729, RefRangeEnd = 1222740, XrefRangeStart = 1222710, XrefRangeEnd = 1222729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime AddMonths(int months)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref months;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_AddMonths_Public_DateTime_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00040094 File Offset: 0x0003E294
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 1222744, RefRangeEnd = 1222765, XrefRangeStart = 1222740, XrefRangeEnd = 1222744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime AddSeconds(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_AddSeconds_Public_DateTime_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x000400E8 File Offset: 0x0003E2E8
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1222770, RefRangeEnd = 1222779, XrefRangeStart = 1222765, XrefRangeEnd = 1222770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime AddTicks(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_AddTicks_Public_DateTime_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x0004013C File Offset: 0x0003E33C
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1222791, RefRangeEnd = 1222810, XrefRangeStart = 1222779, XrefRangeEnd = 1222791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime AddYears(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_AddYears_Public_DateTime_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00040190 File Offset: 0x0003E390
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1222813, RefRangeEnd = 1222824, XrefRangeStart = 1222810, XrefRangeEnd = 1222813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Compare(DateTime t1, DateTime t2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_Compare_Public_Static_Int32_DateTime_DateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x000401F8 File Offset: 0x0003E3F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1222824, XrefRangeEnd = 1222830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00040250 File Offset: 0x0003E450
		[CallerCount(25)]
		[CachedScanResults(RefRangeStart = 1222834, RefRangeEnd = 1222859, XrefRangeStart = 1222830, XrefRangeEnd = 1222834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(DateTime value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_DateTime_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x000402A4 File Offset: 0x0003E4A4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1222870, RefRangeEnd = 1222878, XrefRangeStart = 1222859, XrefRangeEnd = 1222870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long DateToTicks(int year, int month, int day)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref day;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_DateToTicks_Private_Static_Int64_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x00040320 File Offset: 0x0003E520
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1222889, RefRangeEnd = 1222895, XrefRangeStart = 1222878, XrefRangeEnd = 1222889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_TimeToTicks_Private_Static_Int64_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x0004039C File Offset: 0x0003E59C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1222905, RefRangeEnd = 1222909, XrefRangeStart = 1222895, XrefRangeEnd = 1222905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int DaysInMonth(int year, int month)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_DaysInMonth_Public_Static_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00040404 File Offset: 0x0003E604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1222909, XrefRangeEnd = 1222914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x0004045C File Offset: 0x0003E65C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1222914, XrefRangeEnd = 1222917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(DateTime value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DateTime_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x000404B0 File Offset: 0x0003E6B0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1222922, RefRangeEnd = 1222926, XrefRangeStart = 1222917, XrefRangeEnd = 1222922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime FromBinary(long dateData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateData;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_FromBinary_Public_Static_DateTime_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x00040504 File Offset: 0x0003E704
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1222926, RefRangeEnd = 1222928, XrefRangeStart = 1222926, XrefRangeEnd = 1222926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime FromBinaryRaw(long dateData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateData;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_FromBinaryRaw_Internal_Static_DateTime_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x00040558 File Offset: 0x0003E758
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1222936, RefRangeEnd = 1222941, XrefRangeStart = 1222928, XrefRangeEnd = 1222936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime FromFileTime(long fileTime)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fileTime;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_FromFileTime_Public_Static_DateTime_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x000405AC File Offset: 0x0003E7AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1222941, XrefRangeEnd = 1222942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime FromFileTimeUtc(long fileTime)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fileTime;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_FromFileTimeUtc_Public_Static_DateTime_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00040600 File Offset: 0x0003E800
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1222942, XrefRangeEnd = 1222958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Runtime_Serialization_ISerializable_GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x00040668 File Offset: 0x0003E868
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1222962, RefRangeEnd = 1222971, XrefRangeStart = 1222958, XrefRangeEnd = 1222962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime SpecifyKind(DateTime value, DateTimeKind kind)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_SpecifyKind_Public_Static_DateTime_DateTime_DateTimeKind_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x000406D0 File Offset: 0x0003E8D0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1222989, RefRangeEnd = 1222993, XrefRangeStart = 1222971, XrefRangeEnd = 1222989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long ToBinary()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_ToBinary_Public_Int64_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000AA5 RID: 2725 RVA: 0x00040714 File Offset: 0x0003E914
		public unsafe DateTime Date
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 1222996, RefRangeEnd = 1223006, XrefRangeStart = 1222993, XrefRangeEnd = 1222996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_get_Date_Public_get_DateTime_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x00040758 File Offset: 0x0003E958
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1223016, RefRangeEnd = 1223025, XrefRangeStart = 1223006, XrefRangeEnd = 1223016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetDatePart(int part)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref part;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_GetDatePart_Private_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x000407AC File Offset: 0x0003E9AC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1223036, RefRangeEnd = 1223039, XrefRangeStart = 1223025, XrefRangeEnd = 1223036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetDatePart(out int year, out int month, out int day)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &month;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &day;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_GetDatePart_Internal_Void_byref_Int32_byref_Int32_byref_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x0004081C File Offset: 0x0003EA1C
		public unsafe int Day
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 1223043, RefRangeEnd = 1223059, XrefRangeStart = 1223039, XrefRangeEnd = 1223043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_get_Day_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x00040860 File Offset: 0x0003EA60
		public unsafe DayOfWeek DayOfWeek
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1223062, RefRangeEnd = 1223064, XrefRangeStart = 1223059, XrefRangeEnd = 1223062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_get_DayOfWeek_Public_get_DayOfWeek_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x000408A4 File Offset: 0x0003EAA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1223067, RefRangeEnd = 1223068, XrefRangeStart = 1223064, XrefRangeEnd = 1223067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000AAB RID: 2731 RVA: 0x000408E8 File Offset: 0x0003EAE8
		public unsafe int Hour
		{
			[CallerCount(19)]
			[CachedScanResults(RefRangeStart = 1223071, RefRangeEnd = 1223090, XrefRangeStart = 1223068, XrefRangeEnd = 1223071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_get_Hour_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x0004092C File Offset: 0x0003EB2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1223093, RefRangeEnd = 1223094, XrefRangeStart = 1223090, XrefRangeEnd = 1223093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsAmbiguousDaylightSavingTime()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_IsAmbiguousDaylightSavingTime_Internal_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000AAD RID: 2733 RVA: 0x00040970 File Offset: 0x0003EB70
		public unsafe DateTimeKind Kind
		{
			[CallerCount(35)]
			[CachedScanResults(RefRangeStart = 1223097, RefRangeEnd = 1223132, XrefRangeStart = 1223094, XrefRangeEnd = 1223097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_get_Kind_Public_get_DateTimeKind_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000AAE RID: 2734 RVA: 0x000409B4 File Offset: 0x0003EBB4
		public unsafe int Millisecond
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1223135, RefRangeEnd = 1223140, XrefRangeStart = 1223132, XrefRangeEnd = 1223135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_get_Millisecond_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000AAF RID: 2735 RVA: 0x000409F8 File Offset: 0x0003EBF8
		public unsafe int Minute
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 1223143, RefRangeEnd = 1223159, XrefRangeStart = 1223140, XrefRangeEnd = 1223143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_get_Minute_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000AB0 RID: 2736 RVA: 0x00040A3C File Offset: 0x0003EC3C
		public unsafe int Month
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 1223163, RefRangeEnd = 1223179, XrefRangeStart = 1223159, XrefRangeEnd = 1223163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_get_Month_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000AB1 RID: 2737 RVA: 0x00040A80 File Offset: 0x0003EC80
		public unsafe static DateTime Now
		{
			[CallerCount(93)]
			[CachedScanResults(RefRangeStart = 1223196, RefRangeEnd = 1223289, XrefRangeStart = 1223179, XrefRangeEnd = 1223196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_get_Now_Public_Static_get_DateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000AB2 RID: 2738 RVA: 0x00040AC4 File Offset: 0x0003ECC4
		public unsafe int Second
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 1223292, RefRangeEnd = 1223308, XrefRangeStart = 1223289, XrefRangeEnd = 1223292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_get_Second_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000AB3 RID: 2739 RVA: 0x00040B08 File Offset: 0x0003ED08
		public unsafe long Ticks
		{
			[CallerCount(94)]
			[CachedScanResults(RefRangeStart = 1223311, RefRangeEnd = 1223405, XrefRangeStart = 1223308, XrefRangeEnd = 1223311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_get_Ticks_Public_get_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000AB4 RID: 2740 RVA: 0x00040B4C File Offset: 0x0003ED4C
		public unsafe TimeSpan TimeOfDay
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1223408, RefRangeEnd = 1223412, XrefRangeStart = 1223405, XrefRangeEnd = 1223408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_get_TimeOfDay_Public_get_TimeSpan_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000AB5 RID: 2741 RVA: 0x00040B90 File Offset: 0x0003ED90
		public unsafe int Year
		{
			[CallerCount(48)]
			[CachedScanResults(RefRangeStart = 1223416, RefRangeEnd = 1223464, XrefRangeStart = 1223412, XrefRangeEnd = 1223416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_get_Year_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x00040BD4 File Offset: 0x0003EDD4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1223464, RefRangeEnd = 1223468, XrefRangeStart = 1223464, XrefRangeEnd = 1223464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsLeapYear(int year)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_IsLeapYear_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x00040C28 File Offset: 0x0003EE28
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1223480, RefRangeEnd = 1223485, XrefRangeStart = 1223468, XrefRangeEnd = 1223480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime Parse(string s, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_Parse_Public_Static_DateTime_String_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x00040C98 File Offset: 0x0003EE98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1223502, RefRangeEnd = 1223503, XrefRangeStart = 1223485, XrefRangeEnd = 1223502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime Parse(string s, IFormatProvider provider, DateTimeStyles styles)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref styles;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_Parse_Public_Static_DateTime_String_IFormatProvider_DateTimeStyles_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x00040D1C File Offset: 0x0003EF1C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1223533, RefRangeEnd = 1223536, XrefRangeStart = 1223503, XrefRangeEnd = 1223533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime ParseExact(string s, string format, IFormatProvider provider, DateTimeStyles style)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_ParseExact_Public_Static_DateTime_String_String_IFormatProvider_DateTimeStyles_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x00040DB8 File Offset: 0x0003EFB8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1223557, RefRangeEnd = 1223560, XrefRangeStart = 1223536, XrefRangeEnd = 1223557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime ParseExact(string s, Il2CppStringArray formats, IFormatProvider provider, DateTimeStyles style)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formats);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_ParseExact_Public_Static_DateTime_String_Il2CppStringArray_IFormatProvider_DateTimeStyles_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x00040E54 File Offset: 0x0003F054
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1223563, RefRangeEnd = 1223572, XrefRangeStart = 1223560, XrefRangeEnd = 1223563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSpan Subtract(DateTime value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_Subtract_Public_TimeSpan_DateTime_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00040EA8 File Offset: 0x0003F0A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1223580, RefRangeEnd = 1223581, XrefRangeStart = 1223572, XrefRangeEnd = 1223580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long ToFileTime()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_ToFileTime_Public_Int64_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x00040EEC File Offset: 0x0003F0EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1223592, RefRangeEnd = 1223593, XrefRangeStart = 1223581, XrefRangeEnd = 1223592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long ToFileTimeUtc()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_ToFileTimeUtc_Public_Int64_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x00040F30 File Offset: 0x0003F130
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1223597, RefRangeEnd = 1223609, XrefRangeStart = 1223593, XrefRangeEnd = 1223597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime ToLocalTime()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_ToLocalTime_Public_DateTime_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x00040F74 File Offset: 0x0003F174
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1223617, RefRangeEnd = 1223621, XrefRangeStart = 1223609, XrefRangeEnd = 1223617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime ToLocalTime(bool throwOnOverflow)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref throwOnOverflow;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_ToLocalTime_Internal_DateTime_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x00040FC8 File Offset: 0x0003F1C8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1223627, RefRangeEnd = 1223634, XrefRangeStart = 1223621, XrefRangeEnd = 1223627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToLongDateString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_ToLongDateString_Public_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x00041004 File Offset: 0x0003F204
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1223640, RefRangeEnd = 1223647, XrefRangeStart = 1223634, XrefRangeEnd = 1223640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToLongTimeString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_ToLongTimeString_Public_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x00041040 File Offset: 0x0003F240
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1223653, RefRangeEnd = 1223656, XrefRangeStart = 1223647, XrefRangeEnd = 1223653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToShortDateString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_ToShortDateString_Public_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x0004107C File Offset: 0x0003F27C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1223656, XrefRangeEnd = 1223664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x000410B8 File Offset: 0x0003F2B8
		[CallerCount(32)]
		[CachedScanResults(RefRangeStart = 1223668, RefRangeEnd = 1223700, XrefRangeStart = 1223664, XrefRangeEnd = 1223668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(string format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_ToString_Public_String_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x0004110C File Offset: 0x0003F30C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1223704, RefRangeEnd = 1223707, XrefRangeStart = 1223700, XrefRangeEnd = 1223704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x00041160 File Offset: 0x0003F360
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 1223711, RefRangeEnd = 1223729, XrefRangeStart = 1223707, XrefRangeEnd = 1223711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(string format, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x000411CC File Offset: 0x0003F3CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1223729, XrefRangeEnd = 1223737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = null, IFormatProvider provider = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(destination));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &charsWritten;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(format));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_TryFormat_Public_Virtual_Final_New_Boolean_Span_1_Char_byref_Int32_ReadOnlySpan_1_Char_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x00041274 File Offset: 0x0003F474
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1223741, RefRangeEnd = 1223758, XrefRangeStart = 1223737, XrefRangeEnd = 1223741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime ToUniversalTime()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_ToUniversalTime_Public_DateTime_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x000412B8 File Offset: 0x0003F4B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1223783, RefRangeEnd = 1223784, XrefRangeStart = 1223758, XrefRangeEnd = 1223783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParse(string s, IFormatProvider provider, DateTimeStyles styles, out DateTime result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref styles;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_IFormatProvider_DateTimeStyles_byref_DateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x00041350 File Offset: 0x0003F550
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1223820, RefRangeEnd = 1223824, XrefRangeStart = 1223784, XrefRangeEnd = 1223820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseExact(string s, string format, IFormatProvider provider, DateTimeStyles style, out DateTime result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_TryParseExact_Public_Static_Boolean_String_String_IFormatProvider_DateTimeStyles_byref_DateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x00041400 File Offset: 0x0003F600
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1223829, RefRangeEnd = 1223843, XrefRangeStart = 1223824, XrefRangeEnd = 1223829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime operator +(DateTime d, TimeSpan t)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_op_Addition_Public_Static_DateTime_DateTime_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x00041468 File Offset: 0x0003F668
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1223848, RefRangeEnd = 1223861, XrefRangeStart = 1223843, XrefRangeEnd = 1223848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime operator -(DateTime d, TimeSpan t)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_op_Subtraction_Public_Static_DateTime_DateTime_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x000414D0 File Offset: 0x0003F6D0
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1223864, RefRangeEnd = 1223883, XrefRangeStart = 1223861, XrefRangeEnd = 1223864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan operator -(DateTime d1, DateTime d2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_op_Subtraction_Public_Static_TimeSpan_DateTime_DateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x00041538 File Offset: 0x0003F738
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 1223886, RefRangeEnd = 1223906, XrefRangeStart = 1223883, XrefRangeEnd = 1223886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(DateTime d1, DateTime d2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_DateTime_DateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x000415A0 File Offset: 0x0003F7A0
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1223909, RefRangeEnd = 1223924, XrefRangeStart = 1223906, XrefRangeEnd = 1223909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(DateTime d1, DateTime d2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_DateTime_DateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x00041608 File Offset: 0x0003F808
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 1223927, RefRangeEnd = 1223945, XrefRangeStart = 1223924, XrefRangeEnd = 1223927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator <(DateTime t1, DateTime t2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_op_LessThan_Public_Static_Boolean_DateTime_DateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x00041670 File Offset: 0x0003F870
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1223948, RefRangeEnd = 1223954, XrefRangeStart = 1223945, XrefRangeEnd = 1223948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator <=(DateTime t1, DateTime t2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_op_LessThanOrEqual_Public_Static_Boolean_DateTime_DateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x000416D8 File Offset: 0x0003F8D8
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1223957, RefRangeEnd = 1223972, XrefRangeStart = 1223954, XrefRangeEnd = 1223957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator >(DateTime t1, DateTime t2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_op_GreaterThan_Public_Static_Boolean_DateTime_DateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x00041740 File Offset: 0x0003F940
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 1223975, RefRangeEnd = 1223991, XrefRangeStart = 1223972, XrefRangeEnd = 1223975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator >=(DateTime t1, DateTime t2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_op_GreaterThanOrEqual_Public_Static_Boolean_DateTime_DateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x000417A8 File Offset: 0x0003F9A8
		[CallerCount(0)]
		public unsafe TypeCode GetTypeCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_GetTypeCode_Public_Virtual_Final_New_TypeCode_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x000417EC File Offset: 0x0003F9EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1223991, XrefRangeEnd = 1224001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool System_IConvertible_ToBoolean(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_System_IConvertible_ToBoolean_Private_Virtual_Final_New_Boolean_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x00041844 File Offset: 0x0003FA44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1224001, XrefRangeEnd = 1224011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe char System_IConvertible_ToChar(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_System_IConvertible_ToChar_Private_Virtual_Final_New_Char_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x0004189C File Offset: 0x0003FA9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1224011, XrefRangeEnd = 1224021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe sbyte System_IConvertible_ToSByte(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_System_IConvertible_ToSByte_Private_Virtual_Final_New_SByte_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x000418F4 File Offset: 0x0003FAF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1224021, XrefRangeEnd = 1224031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe byte System_IConvertible_ToByte(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_System_IConvertible_ToByte_Private_Virtual_Final_New_Byte_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x0004194C File Offset: 0x0003FB4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1224031, XrefRangeEnd = 1224041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe short System_IConvertible_ToInt16(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_System_IConvertible_ToInt16_Private_Virtual_Final_New_Int16_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x000419A4 File Offset: 0x0003FBA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1224041, XrefRangeEnd = 1224051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ushort System_IConvertible_ToUInt16(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_System_IConvertible_ToUInt16_Private_Virtual_Final_New_UInt16_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x000419FC File Offset: 0x0003FBFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1224051, XrefRangeEnd = 1224061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int System_IConvertible_ToInt32(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_System_IConvertible_ToInt32_Private_Virtual_Final_New_Int32_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x00041A54 File Offset: 0x0003FC54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1224061, XrefRangeEnd = 1224071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint System_IConvertible_ToUInt32(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_System_IConvertible_ToUInt32_Private_Virtual_Final_New_UInt32_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x00041AAC File Offset: 0x0003FCAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1224071, XrefRangeEnd = 1224081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long System_IConvertible_ToInt64(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_System_IConvertible_ToInt64_Private_Virtual_Final_New_Int64_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x00041B04 File Offset: 0x0003FD04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1224081, XrefRangeEnd = 1224091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ulong System_IConvertible_ToUInt64(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_System_IConvertible_ToUInt64_Private_Virtual_Final_New_UInt64_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x00041B5C File Offset: 0x0003FD5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1224091, XrefRangeEnd = 1224101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float System_IConvertible_ToSingle(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_System_IConvertible_ToSingle_Private_Virtual_Final_New_Single_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x00041BB4 File Offset: 0x0003FDB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1224101, XrefRangeEnd = 1224111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double System_IConvertible_ToDouble(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_System_IConvertible_ToDouble_Private_Virtual_Final_New_Double_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x00041C0C File Offset: 0x0003FE0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1224111, XrefRangeEnd = 1224121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Decimal System_IConvertible_ToDecimal(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_System_IConvertible_ToDecimal_Private_Virtual_Final_New_Decimal_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x00041C64 File Offset: 0x0003FE64
		[CallerCount(88)]
		[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime System_IConvertible_ToDateTime(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_System_IConvertible_ToDateTime_Private_Virtual_Final_New_DateTime_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x00041CBC File Offset: 0x0003FEBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1224121, XrefRangeEnd = 1224128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object System_IConvertible_ToType(Type type, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_System_IConvertible_ToType_Private_Virtual_Final_New_Object_Type_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x00041D34 File Offset: 0x0003FF34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1224128, XrefRangeEnd = 1224146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryCreate(int year, int month, int day, int hour, int minute, int second, int millisecond, out DateTime result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref day;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hour;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minute;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref second;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref millisecond;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_TryCreate_Internal_Static_Boolean_Int32_Int32_Int32_Int32_Int32_Int32_Int32_byref_DateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x00041E10 File Offset: 0x00040010
		public unsafe static DateTime UtcNow
		{
			[CallerCount(62)]
			[CachedScanResults(RefRangeStart = 1224150, RefRangeEnd = 1224212, XrefRangeStart = 1224146, XrefRangeEnd = 1224150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_get_UtcNow_Public_Static_get_DateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x00041E54 File Offset: 0x00040054
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1224212, XrefRangeEnd = 1224213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetSystemTimeAsFileTime()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_GetSystemTimeAsFileTime_Internal_Static_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x00041E98 File Offset: 0x00040098
		[CallerCount(88)]
		[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long ToBinaryRaw()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTime.NativeMethodInfoPtr_ToBinaryRaw_Internal_Int64_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x00041EDC File Offset: 0x000400DC
		// Note: this type is marked as 'beforefieldinit'.
		static DateTime()
		{
			Il2CppClassPointerStore<DateTime>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "DateTime");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DateTime>.NativeClassPtr);
			DateTime.NativeFieldInfoPtr_TicksPerMillisecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "TicksPerMillisecond");
			DateTime.NativeFieldInfoPtr_TicksPerSecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "TicksPerSecond");
			DateTime.NativeFieldInfoPtr_TicksPerMinute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "TicksPerMinute");
			DateTime.NativeFieldInfoPtr_TicksPerHour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "TicksPerHour");
			DateTime.NativeFieldInfoPtr_TicksPerDay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "TicksPerDay");
			DateTime.NativeFieldInfoPtr_MillisPerSecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "MillisPerSecond");
			DateTime.NativeFieldInfoPtr_MillisPerMinute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "MillisPerMinute");
			DateTime.NativeFieldInfoPtr_MillisPerHour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "MillisPerHour");
			DateTime.NativeFieldInfoPtr_MillisPerDay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "MillisPerDay");
			DateTime.NativeFieldInfoPtr_DaysPerYear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "DaysPerYear");
			DateTime.NativeFieldInfoPtr_DaysPer4Years = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "DaysPer4Years");
			DateTime.NativeFieldInfoPtr_DaysPer100Years = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "DaysPer100Years");
			DateTime.NativeFieldInfoPtr_DaysPer400Years = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "DaysPer400Years");
			DateTime.NativeFieldInfoPtr_DaysTo1601 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "DaysTo1601");
			DateTime.NativeFieldInfoPtr_DaysTo1899 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "DaysTo1899");
			DateTime.NativeFieldInfoPtr_DaysTo1970 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "DaysTo1970");
			DateTime.NativeFieldInfoPtr_DaysTo10000 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "DaysTo10000");
			DateTime.NativeFieldInfoPtr_MinTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "MinTicks");
			DateTime.NativeFieldInfoPtr_MaxTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "MaxTicks");
			DateTime.NativeFieldInfoPtr_MaxMillis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "MaxMillis");
			DateTime.NativeFieldInfoPtr_UnixEpochTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "UnixEpochTicks");
			DateTime.NativeFieldInfoPtr_FileTimeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "FileTimeOffset");
			DateTime.NativeFieldInfoPtr_DoubleDateOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "DoubleDateOffset");
			DateTime.NativeFieldInfoPtr_OADateMinAsTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "OADateMinAsTicks");
			DateTime.NativeFieldInfoPtr_OADateMinAsDouble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "OADateMinAsDouble");
			DateTime.NativeFieldInfoPtr_OADateMaxAsDouble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "OADateMaxAsDouble");
			DateTime.NativeFieldInfoPtr_DatePartYear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "DatePartYear");
			DateTime.NativeFieldInfoPtr_DatePartDayOfYear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "DatePartDayOfYear");
			DateTime.NativeFieldInfoPtr_DatePartMonth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "DatePartMonth");
			DateTime.NativeFieldInfoPtr_DatePartDay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "DatePartDay");
			DateTime.NativeFieldInfoPtr_s_daysToMonth365 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "s_daysToMonth365");
			DateTime.NativeFieldInfoPtr_s_daysToMonth366 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "s_daysToMonth366");
			DateTime.NativeFieldInfoPtr_MinValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "MinValue");
			DateTime.NativeFieldInfoPtr_MaxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "MaxValue");
			DateTime.NativeFieldInfoPtr_UnixEpoch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "UnixEpoch");
			DateTime.NativeFieldInfoPtr_TicksMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "TicksMask");
			DateTime.NativeFieldInfoPtr_FlagsMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "FlagsMask");
			DateTime.NativeFieldInfoPtr_LocalMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "LocalMask");
			DateTime.NativeFieldInfoPtr_TicksCeiling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "TicksCeiling");
			DateTime.NativeFieldInfoPtr_KindUnspecified = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "KindUnspecified");
			DateTime.NativeFieldInfoPtr_KindUtc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "KindUtc");
			DateTime.NativeFieldInfoPtr_KindLocal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "KindLocal");
			DateTime.NativeFieldInfoPtr_KindLocalAmbiguousDst = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "KindLocalAmbiguousDst");
			DateTime.NativeFieldInfoPtr_KindShift = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "KindShift");
			DateTime.NativeFieldInfoPtr_TicksField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "TicksField");
			DateTime.NativeFieldInfoPtr_DateDataField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "DateDataField");
			DateTime.NativeFieldInfoPtr__dateData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTime>.NativeClassPtr, "_dateData");
			DateTime.NativeMethodInfoPtr__ctor_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664865);
			DateTime.NativeMethodInfoPtr__ctor_Private_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664866);
			DateTime.NativeMethodInfoPtr__ctor_Public_Void_Int64_DateTimeKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664867);
			DateTime.NativeMethodInfoPtr__ctor_Internal_Void_Int64_DateTimeKind_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664868);
			DateTime.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664869);
			DateTime.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664870);
			DateTime.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Int32_DateTimeKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664871);
			DateTime.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664872);
			DateTime.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_DateTimeKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664873);
			DateTime.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Calendar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664874);
			DateTime.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664875);
			DateTime.NativeMethodInfoPtr_get_InternalTicks_Internal_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664876);
			DateTime.NativeMethodInfoPtr_get_InternalKind_Private_get_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664877);
			DateTime.NativeMethodInfoPtr_Add_Public_DateTime_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664878);
			DateTime.NativeMethodInfoPtr_Add_Private_DateTime_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664879);
			DateTime.NativeMethodInfoPtr_AddDays_Public_DateTime_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664880);
			DateTime.NativeMethodInfoPtr_AddMilliseconds_Public_DateTime_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664881);
			DateTime.NativeMethodInfoPtr_AddMonths_Public_DateTime_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664882);
			DateTime.NativeMethodInfoPtr_AddSeconds_Public_DateTime_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664883);
			DateTime.NativeMethodInfoPtr_AddTicks_Public_DateTime_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664884);
			DateTime.NativeMethodInfoPtr_AddYears_Public_DateTime_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664885);
			DateTime.NativeMethodInfoPtr_Compare_Public_Static_Int32_DateTime_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664886);
			DateTime.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664887);
			DateTime.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664888);
			DateTime.NativeMethodInfoPtr_DateToTicks_Private_Static_Int64_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664889);
			DateTime.NativeMethodInfoPtr_TimeToTicks_Private_Static_Int64_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664890);
			DateTime.NativeMethodInfoPtr_DaysInMonth_Public_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664891);
			DateTime.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664892);
			DateTime.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664893);
			DateTime.NativeMethodInfoPtr_FromBinary_Public_Static_DateTime_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664894);
			DateTime.NativeMethodInfoPtr_FromBinaryRaw_Internal_Static_DateTime_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664895);
			DateTime.NativeMethodInfoPtr_FromFileTime_Public_Static_DateTime_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664896);
			DateTime.NativeMethodInfoPtr_FromFileTimeUtc_Public_Static_DateTime_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664897);
			DateTime.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664898);
			DateTime.NativeMethodInfoPtr_SpecifyKind_Public_Static_DateTime_DateTime_DateTimeKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664899);
			DateTime.NativeMethodInfoPtr_ToBinary_Public_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664900);
			DateTime.NativeMethodInfoPtr_get_Date_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664901);
			DateTime.NativeMethodInfoPtr_GetDatePart_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664902);
			DateTime.NativeMethodInfoPtr_GetDatePart_Internal_Void_byref_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664903);
			DateTime.NativeMethodInfoPtr_get_Day_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664904);
			DateTime.NativeMethodInfoPtr_get_DayOfWeek_Public_get_DayOfWeek_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664905);
			DateTime.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664906);
			DateTime.NativeMethodInfoPtr_get_Hour_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664907);
			DateTime.NativeMethodInfoPtr_IsAmbiguousDaylightSavingTime_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664908);
			DateTime.NativeMethodInfoPtr_get_Kind_Public_get_DateTimeKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664909);
			DateTime.NativeMethodInfoPtr_get_Millisecond_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664910);
			DateTime.NativeMethodInfoPtr_get_Minute_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664911);
			DateTime.NativeMethodInfoPtr_get_Month_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664912);
			DateTime.NativeMethodInfoPtr_get_Now_Public_Static_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664913);
			DateTime.NativeMethodInfoPtr_get_Second_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664914);
			DateTime.NativeMethodInfoPtr_get_Ticks_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664915);
			DateTime.NativeMethodInfoPtr_get_TimeOfDay_Public_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664916);
			DateTime.NativeMethodInfoPtr_get_Year_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664917);
			DateTime.NativeMethodInfoPtr_IsLeapYear_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664918);
			DateTime.NativeMethodInfoPtr_Parse_Public_Static_DateTime_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664919);
			DateTime.NativeMethodInfoPtr_Parse_Public_Static_DateTime_String_IFormatProvider_DateTimeStyles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664920);
			DateTime.NativeMethodInfoPtr_ParseExact_Public_Static_DateTime_String_String_IFormatProvider_DateTimeStyles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664921);
			DateTime.NativeMethodInfoPtr_ParseExact_Public_Static_DateTime_String_Il2CppStringArray_IFormatProvider_DateTimeStyles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664922);
			DateTime.NativeMethodInfoPtr_Subtract_Public_TimeSpan_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664923);
			DateTime.NativeMethodInfoPtr_ToFileTime_Public_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664924);
			DateTime.NativeMethodInfoPtr_ToFileTimeUtc_Public_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664925);
			DateTime.NativeMethodInfoPtr_ToLocalTime_Public_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664926);
			DateTime.NativeMethodInfoPtr_ToLocalTime_Internal_DateTime_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664927);
			DateTime.NativeMethodInfoPtr_ToLongDateString_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664928);
			DateTime.NativeMethodInfoPtr_ToLongTimeString_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664929);
			DateTime.NativeMethodInfoPtr_ToShortDateString_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664930);
			DateTime.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664931);
			DateTime.NativeMethodInfoPtr_ToString_Public_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664932);
			DateTime.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664933);
			DateTime.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664934);
			DateTime.NativeMethodInfoPtr_TryFormat_Public_Virtual_Final_New_Boolean_Span_1_Char_byref_Int32_ReadOnlySpan_1_Char_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664935);
			DateTime.NativeMethodInfoPtr_ToUniversalTime_Public_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664936);
			DateTime.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_IFormatProvider_DateTimeStyles_byref_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664937);
			DateTime.NativeMethodInfoPtr_TryParseExact_Public_Static_Boolean_String_String_IFormatProvider_DateTimeStyles_byref_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664938);
			DateTime.NativeMethodInfoPtr_op_Addition_Public_Static_DateTime_DateTime_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664939);
			DateTime.NativeMethodInfoPtr_op_Subtraction_Public_Static_DateTime_DateTime_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664940);
			DateTime.NativeMethodInfoPtr_op_Subtraction_Public_Static_TimeSpan_DateTime_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664941);
			DateTime.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_DateTime_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664942);
			DateTime.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_DateTime_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664943);
			DateTime.NativeMethodInfoPtr_op_LessThan_Public_Static_Boolean_DateTime_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664944);
			DateTime.NativeMethodInfoPtr_op_LessThanOrEqual_Public_Static_Boolean_DateTime_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664945);
			DateTime.NativeMethodInfoPtr_op_GreaterThan_Public_Static_Boolean_DateTime_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664946);
			DateTime.NativeMethodInfoPtr_op_GreaterThanOrEqual_Public_Static_Boolean_DateTime_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664947);
			DateTime.NativeMethodInfoPtr_GetTypeCode_Public_Virtual_Final_New_TypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664948);
			DateTime.NativeMethodInfoPtr_System_IConvertible_ToBoolean_Private_Virtual_Final_New_Boolean_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664949);
			DateTime.NativeMethodInfoPtr_System_IConvertible_ToChar_Private_Virtual_Final_New_Char_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664950);
			DateTime.NativeMethodInfoPtr_System_IConvertible_ToSByte_Private_Virtual_Final_New_SByte_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664951);
			DateTime.NativeMethodInfoPtr_System_IConvertible_ToByte_Private_Virtual_Final_New_Byte_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664952);
			DateTime.NativeMethodInfoPtr_System_IConvertible_ToInt16_Private_Virtual_Final_New_Int16_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664953);
			DateTime.NativeMethodInfoPtr_System_IConvertible_ToUInt16_Private_Virtual_Final_New_UInt16_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664954);
			DateTime.NativeMethodInfoPtr_System_IConvertible_ToInt32_Private_Virtual_Final_New_Int32_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664955);
			DateTime.NativeMethodInfoPtr_System_IConvertible_ToUInt32_Private_Virtual_Final_New_UInt32_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664956);
			DateTime.NativeMethodInfoPtr_System_IConvertible_ToInt64_Private_Virtual_Final_New_Int64_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664957);
			DateTime.NativeMethodInfoPtr_System_IConvertible_ToUInt64_Private_Virtual_Final_New_UInt64_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664958);
			DateTime.NativeMethodInfoPtr_System_IConvertible_ToSingle_Private_Virtual_Final_New_Single_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664959);
			DateTime.NativeMethodInfoPtr_System_IConvertible_ToDouble_Private_Virtual_Final_New_Double_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664960);
			DateTime.NativeMethodInfoPtr_System_IConvertible_ToDecimal_Private_Virtual_Final_New_Decimal_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664961);
			DateTime.NativeMethodInfoPtr_System_IConvertible_ToDateTime_Private_Virtual_Final_New_DateTime_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664962);
			DateTime.NativeMethodInfoPtr_System_IConvertible_ToType_Private_Virtual_Final_New_Object_Type_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664963);
			DateTime.NativeMethodInfoPtr_TryCreate_Internal_Static_Boolean_Int32_Int32_Int32_Int32_Int32_Int32_Int32_byref_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664964);
			DateTime.NativeMethodInfoPtr_get_UtcNow_Public_Static_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664965);
			DateTime.NativeMethodInfoPtr_GetSystemTimeAsFileTime_Internal_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664966);
			DateTime.NativeMethodInfoPtr_ToBinaryRaw_Internal_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTime>.NativeClassPtr, 100664967);
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x00042AC4 File Offset: 0x00040CC4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DateTime>.NativeClassPtr, ref this));
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000AEA RID: 2794 RVA: 0x00042AD8 File Offset: 0x00040CD8
		// (set) Token: 0x06000AEB RID: 2795 RVA: 0x00042AF6 File Offset: 0x00040CF6
		public unsafe static long TicksPerMillisecond
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_TicksPerMillisecond, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_TicksPerMillisecond, (void*)(&value));
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000AEC RID: 2796 RVA: 0x00042B08 File Offset: 0x00040D08
		// (set) Token: 0x06000AED RID: 2797 RVA: 0x00042B26 File Offset: 0x00040D26
		public unsafe static long TicksPerSecond
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_TicksPerSecond, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_TicksPerSecond, (void*)(&value));
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000AEE RID: 2798 RVA: 0x00042B38 File Offset: 0x00040D38
		// (set) Token: 0x06000AEF RID: 2799 RVA: 0x00042B56 File Offset: 0x00040D56
		public unsafe static long TicksPerMinute
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_TicksPerMinute, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_TicksPerMinute, (void*)(&value));
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000AF0 RID: 2800 RVA: 0x00042B68 File Offset: 0x00040D68
		// (set) Token: 0x06000AF1 RID: 2801 RVA: 0x00042B86 File Offset: 0x00040D86
		public unsafe static long TicksPerHour
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_TicksPerHour, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_TicksPerHour, (void*)(&value));
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000AF2 RID: 2802 RVA: 0x00042B98 File Offset: 0x00040D98
		// (set) Token: 0x06000AF3 RID: 2803 RVA: 0x00042BB6 File Offset: 0x00040DB6
		public unsafe static long TicksPerDay
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_TicksPerDay, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_TicksPerDay, (void*)(&value));
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000AF4 RID: 2804 RVA: 0x00042BC8 File Offset: 0x00040DC8
		// (set) Token: 0x06000AF5 RID: 2805 RVA: 0x00042BE6 File Offset: 0x00040DE6
		public unsafe static int MillisPerSecond
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_MillisPerSecond, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_MillisPerSecond, (void*)(&value));
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000AF6 RID: 2806 RVA: 0x00042BF8 File Offset: 0x00040DF8
		// (set) Token: 0x06000AF7 RID: 2807 RVA: 0x00042C16 File Offset: 0x00040E16
		public unsafe static int MillisPerMinute
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_MillisPerMinute, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_MillisPerMinute, (void*)(&value));
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000AF8 RID: 2808 RVA: 0x00042C28 File Offset: 0x00040E28
		// (set) Token: 0x06000AF9 RID: 2809 RVA: 0x00042C46 File Offset: 0x00040E46
		public unsafe static int MillisPerHour
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_MillisPerHour, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_MillisPerHour, (void*)(&value));
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000AFA RID: 2810 RVA: 0x00042C58 File Offset: 0x00040E58
		// (set) Token: 0x06000AFB RID: 2811 RVA: 0x00042C76 File Offset: 0x00040E76
		public unsafe static int MillisPerDay
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_MillisPerDay, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_MillisPerDay, (void*)(&value));
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000AFC RID: 2812 RVA: 0x00042C88 File Offset: 0x00040E88
		// (set) Token: 0x06000AFD RID: 2813 RVA: 0x00042CA6 File Offset: 0x00040EA6
		public unsafe static int DaysPerYear
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_DaysPerYear, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_DaysPerYear, (void*)(&value));
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000AFE RID: 2814 RVA: 0x00042CB8 File Offset: 0x00040EB8
		// (set) Token: 0x06000AFF RID: 2815 RVA: 0x00042CD6 File Offset: 0x00040ED6
		public unsafe static int DaysPer4Years
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_DaysPer4Years, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_DaysPer4Years, (void*)(&value));
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000B00 RID: 2816 RVA: 0x00042CE8 File Offset: 0x00040EE8
		// (set) Token: 0x06000B01 RID: 2817 RVA: 0x00042D06 File Offset: 0x00040F06
		public unsafe static int DaysPer100Years
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_DaysPer100Years, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_DaysPer100Years, (void*)(&value));
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000B02 RID: 2818 RVA: 0x00042D18 File Offset: 0x00040F18
		// (set) Token: 0x06000B03 RID: 2819 RVA: 0x00042D36 File Offset: 0x00040F36
		public unsafe static int DaysPer400Years
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_DaysPer400Years, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_DaysPer400Years, (void*)(&value));
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000B04 RID: 2820 RVA: 0x00042D48 File Offset: 0x00040F48
		// (set) Token: 0x06000B05 RID: 2821 RVA: 0x00042D66 File Offset: 0x00040F66
		public unsafe static int DaysTo1601
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_DaysTo1601, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_DaysTo1601, (void*)(&value));
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000B06 RID: 2822 RVA: 0x00042D78 File Offset: 0x00040F78
		// (set) Token: 0x06000B07 RID: 2823 RVA: 0x00042D96 File Offset: 0x00040F96
		public unsafe static int DaysTo1899
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_DaysTo1899, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_DaysTo1899, (void*)(&value));
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000B08 RID: 2824 RVA: 0x00042DA8 File Offset: 0x00040FA8
		// (set) Token: 0x06000B09 RID: 2825 RVA: 0x00042DC6 File Offset: 0x00040FC6
		public unsafe static int DaysTo1970
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_DaysTo1970, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_DaysTo1970, (void*)(&value));
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000B0A RID: 2826 RVA: 0x00042DD8 File Offset: 0x00040FD8
		// (set) Token: 0x06000B0B RID: 2827 RVA: 0x00042DF6 File Offset: 0x00040FF6
		public unsafe static int DaysTo10000
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_DaysTo10000, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_DaysTo10000, (void*)(&value));
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000B0C RID: 2828 RVA: 0x00042E08 File Offset: 0x00041008
		// (set) Token: 0x06000B0D RID: 2829 RVA: 0x00042E26 File Offset: 0x00041026
		public unsafe static long MinTicks
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_MinTicks, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_MinTicks, (void*)(&value));
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000B0E RID: 2830 RVA: 0x00042E38 File Offset: 0x00041038
		// (set) Token: 0x06000B0F RID: 2831 RVA: 0x00042E56 File Offset: 0x00041056
		public unsafe static long MaxTicks
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_MaxTicks, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_MaxTicks, (void*)(&value));
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000B10 RID: 2832 RVA: 0x00042E68 File Offset: 0x00041068
		// (set) Token: 0x06000B11 RID: 2833 RVA: 0x00042E86 File Offset: 0x00041086
		public unsafe static long MaxMillis
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_MaxMillis, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_MaxMillis, (void*)(&value));
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000B12 RID: 2834 RVA: 0x00042E98 File Offset: 0x00041098
		// (set) Token: 0x06000B13 RID: 2835 RVA: 0x00042EB6 File Offset: 0x000410B6
		public unsafe static long UnixEpochTicks
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_UnixEpochTicks, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_UnixEpochTicks, (void*)(&value));
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000B14 RID: 2836 RVA: 0x00042EC8 File Offset: 0x000410C8
		// (set) Token: 0x06000B15 RID: 2837 RVA: 0x00042EE6 File Offset: 0x000410E6
		public unsafe static long FileTimeOffset
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_FileTimeOffset, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_FileTimeOffset, (void*)(&value));
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000B16 RID: 2838 RVA: 0x00042EF8 File Offset: 0x000410F8
		// (set) Token: 0x06000B17 RID: 2839 RVA: 0x00042F16 File Offset: 0x00041116
		public unsafe static long DoubleDateOffset
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_DoubleDateOffset, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_DoubleDateOffset, (void*)(&value));
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000B18 RID: 2840 RVA: 0x00042F28 File Offset: 0x00041128
		// (set) Token: 0x06000B19 RID: 2841 RVA: 0x00042F46 File Offset: 0x00041146
		public unsafe static long OADateMinAsTicks
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_OADateMinAsTicks, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_OADateMinAsTicks, (void*)(&value));
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000B1A RID: 2842 RVA: 0x00042F58 File Offset: 0x00041158
		// (set) Token: 0x06000B1B RID: 2843 RVA: 0x00042F76 File Offset: 0x00041176
		public unsafe static double OADateMinAsDouble
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_OADateMinAsDouble, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_OADateMinAsDouble, (void*)(&value));
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000B1C RID: 2844 RVA: 0x00042F88 File Offset: 0x00041188
		// (set) Token: 0x06000B1D RID: 2845 RVA: 0x00042FA6 File Offset: 0x000411A6
		public unsafe static double OADateMaxAsDouble
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_OADateMaxAsDouble, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_OADateMaxAsDouble, (void*)(&value));
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000B1E RID: 2846 RVA: 0x00042FB8 File Offset: 0x000411B8
		// (set) Token: 0x06000B1F RID: 2847 RVA: 0x00042FD6 File Offset: 0x000411D6
		public unsafe static int DatePartYear
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_DatePartYear, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_DatePartYear, (void*)(&value));
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000B20 RID: 2848 RVA: 0x00042FE8 File Offset: 0x000411E8
		// (set) Token: 0x06000B21 RID: 2849 RVA: 0x00043006 File Offset: 0x00041206
		public unsafe static int DatePartDayOfYear
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_DatePartDayOfYear, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_DatePartDayOfYear, (void*)(&value));
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000B22 RID: 2850 RVA: 0x00043018 File Offset: 0x00041218
		// (set) Token: 0x06000B23 RID: 2851 RVA: 0x00043036 File Offset: 0x00041236
		public unsafe static int DatePartMonth
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_DatePartMonth, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_DatePartMonth, (void*)(&value));
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000B24 RID: 2852 RVA: 0x00043048 File Offset: 0x00041248
		// (set) Token: 0x06000B25 RID: 2853 RVA: 0x00043066 File Offset: 0x00041266
		public unsafe static int DatePartDay
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_DatePartDay, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_DatePartDay, (void*)(&value));
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000B26 RID: 2854 RVA: 0x00043078 File Offset: 0x00041278
		// (set) Token: 0x06000B27 RID: 2855 RVA: 0x000430A3 File Offset: 0x000412A3
		public unsafe static Il2CppStructArray<int> s_daysToMonth365
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_s_daysToMonth365, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_s_daysToMonth365, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000B28 RID: 2856 RVA: 0x000430B8 File Offset: 0x000412B8
		// (set) Token: 0x06000B29 RID: 2857 RVA: 0x000430E3 File Offset: 0x000412E3
		public unsafe static Il2CppStructArray<int> s_daysToMonth366
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_s_daysToMonth366, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_s_daysToMonth366, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000B2A RID: 2858 RVA: 0x000430F8 File Offset: 0x000412F8
		// (set) Token: 0x06000B2B RID: 2859 RVA: 0x00043116 File Offset: 0x00041316
		public unsafe static DateTime MinValue
		{
			get
			{
				DateTime dateTime;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_MinValue, (void*)(&dateTime));
				return dateTime;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_MinValue, (void*)(&value));
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000B2C RID: 2860 RVA: 0x00043128 File Offset: 0x00041328
		// (set) Token: 0x06000B2D RID: 2861 RVA: 0x00043146 File Offset: 0x00041346
		public unsafe static DateTime MaxValue
		{
			get
			{
				DateTime dateTime;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_MaxValue, (void*)(&dateTime));
				return dateTime;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_MaxValue, (void*)(&value));
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000B2E RID: 2862 RVA: 0x00043158 File Offset: 0x00041358
		// (set) Token: 0x06000B2F RID: 2863 RVA: 0x00043176 File Offset: 0x00041376
		public unsafe static DateTime UnixEpoch
		{
			get
			{
				DateTime dateTime;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_UnixEpoch, (void*)(&dateTime));
				return dateTime;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_UnixEpoch, (void*)(&value));
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000B30 RID: 2864 RVA: 0x00043188 File Offset: 0x00041388
		// (set) Token: 0x06000B31 RID: 2865 RVA: 0x000431A6 File Offset: 0x000413A6
		public unsafe static ulong TicksMask
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_TicksMask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_TicksMask, (void*)(&value));
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000B32 RID: 2866 RVA: 0x000431B8 File Offset: 0x000413B8
		// (set) Token: 0x06000B33 RID: 2867 RVA: 0x000431D6 File Offset: 0x000413D6
		public unsafe static ulong FlagsMask
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_FlagsMask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_FlagsMask, (void*)(&value));
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000B34 RID: 2868 RVA: 0x000431E8 File Offset: 0x000413E8
		// (set) Token: 0x06000B35 RID: 2869 RVA: 0x00043206 File Offset: 0x00041406
		public unsafe static ulong LocalMask
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_LocalMask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_LocalMask, (void*)(&value));
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000B36 RID: 2870 RVA: 0x00043218 File Offset: 0x00041418
		// (set) Token: 0x06000B37 RID: 2871 RVA: 0x00043236 File Offset: 0x00041436
		public unsafe static long TicksCeiling
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_TicksCeiling, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_TicksCeiling, (void*)(&value));
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000B38 RID: 2872 RVA: 0x00043248 File Offset: 0x00041448
		// (set) Token: 0x06000B39 RID: 2873 RVA: 0x00043266 File Offset: 0x00041466
		public unsafe static ulong KindUnspecified
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_KindUnspecified, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_KindUnspecified, (void*)(&value));
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000B3A RID: 2874 RVA: 0x00043278 File Offset: 0x00041478
		// (set) Token: 0x06000B3B RID: 2875 RVA: 0x00043296 File Offset: 0x00041496
		public unsafe static ulong KindUtc
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_KindUtc, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_KindUtc, (void*)(&value));
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000B3C RID: 2876 RVA: 0x000432A8 File Offset: 0x000414A8
		// (set) Token: 0x06000B3D RID: 2877 RVA: 0x000432C6 File Offset: 0x000414C6
		public unsafe static ulong KindLocal
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_KindLocal, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_KindLocal, (void*)(&value));
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000B3E RID: 2878 RVA: 0x000432D8 File Offset: 0x000414D8
		// (set) Token: 0x06000B3F RID: 2879 RVA: 0x000432F6 File Offset: 0x000414F6
		public unsafe static ulong KindLocalAmbiguousDst
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_KindLocalAmbiguousDst, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_KindLocalAmbiguousDst, (void*)(&value));
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000B40 RID: 2880 RVA: 0x00043308 File Offset: 0x00041508
		// (set) Token: 0x06000B41 RID: 2881 RVA: 0x00043326 File Offset: 0x00041526
		public unsafe static int KindShift
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_KindShift, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_KindShift, (void*)(&value));
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000B42 RID: 2882 RVA: 0x00043338 File Offset: 0x00041538
		// (set) Token: 0x06000B43 RID: 2883 RVA: 0x00043358 File Offset: 0x00041558
		public unsafe static string TicksField
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_TicksField, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_TicksField, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000B44 RID: 2884 RVA: 0x00043370 File Offset: 0x00041570
		// (set) Token: 0x06000B45 RID: 2885 RVA: 0x00043390 File Offset: 0x00041590
		public unsafe static string DateDataField
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTime.NativeFieldInfoPtr_DateDataField, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTime.NativeFieldInfoPtr_DateDataField, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000988 RID: 2440
		private static readonly IntPtr NativeFieldInfoPtr_TicksPerMillisecond;

		// Token: 0x04000989 RID: 2441
		private static readonly IntPtr NativeFieldInfoPtr_TicksPerSecond;

		// Token: 0x0400098A RID: 2442
		private static readonly IntPtr NativeFieldInfoPtr_TicksPerMinute;

		// Token: 0x0400098B RID: 2443
		private static readonly IntPtr NativeFieldInfoPtr_TicksPerHour;

		// Token: 0x0400098C RID: 2444
		private static readonly IntPtr NativeFieldInfoPtr_TicksPerDay;

		// Token: 0x0400098D RID: 2445
		private static readonly IntPtr NativeFieldInfoPtr_MillisPerSecond;

		// Token: 0x0400098E RID: 2446
		private static readonly IntPtr NativeFieldInfoPtr_MillisPerMinute;

		// Token: 0x0400098F RID: 2447
		private static readonly IntPtr NativeFieldInfoPtr_MillisPerHour;

		// Token: 0x04000990 RID: 2448
		private static readonly IntPtr NativeFieldInfoPtr_MillisPerDay;

		// Token: 0x04000991 RID: 2449
		private static readonly IntPtr NativeFieldInfoPtr_DaysPerYear;

		// Token: 0x04000992 RID: 2450
		private static readonly IntPtr NativeFieldInfoPtr_DaysPer4Years;

		// Token: 0x04000993 RID: 2451
		private static readonly IntPtr NativeFieldInfoPtr_DaysPer100Years;

		// Token: 0x04000994 RID: 2452
		private static readonly IntPtr NativeFieldInfoPtr_DaysPer400Years;

		// Token: 0x04000995 RID: 2453
		private static readonly IntPtr NativeFieldInfoPtr_DaysTo1601;

		// Token: 0x04000996 RID: 2454
		private static readonly IntPtr NativeFieldInfoPtr_DaysTo1899;

		// Token: 0x04000997 RID: 2455
		private static readonly IntPtr NativeFieldInfoPtr_DaysTo1970;

		// Token: 0x04000998 RID: 2456
		private static readonly IntPtr NativeFieldInfoPtr_DaysTo10000;

		// Token: 0x04000999 RID: 2457
		private static readonly IntPtr NativeFieldInfoPtr_MinTicks;

		// Token: 0x0400099A RID: 2458
		private static readonly IntPtr NativeFieldInfoPtr_MaxTicks;

		// Token: 0x0400099B RID: 2459
		private static readonly IntPtr NativeFieldInfoPtr_MaxMillis;

		// Token: 0x0400099C RID: 2460
		private static readonly IntPtr NativeFieldInfoPtr_UnixEpochTicks;

		// Token: 0x0400099D RID: 2461
		private static readonly IntPtr NativeFieldInfoPtr_FileTimeOffset;

		// Token: 0x0400099E RID: 2462
		private static readonly IntPtr NativeFieldInfoPtr_DoubleDateOffset;

		// Token: 0x0400099F RID: 2463
		private static readonly IntPtr NativeFieldInfoPtr_OADateMinAsTicks;

		// Token: 0x040009A0 RID: 2464
		private static readonly IntPtr NativeFieldInfoPtr_OADateMinAsDouble;

		// Token: 0x040009A1 RID: 2465
		private static readonly IntPtr NativeFieldInfoPtr_OADateMaxAsDouble;

		// Token: 0x040009A2 RID: 2466
		private static readonly IntPtr NativeFieldInfoPtr_DatePartYear;

		// Token: 0x040009A3 RID: 2467
		private static readonly IntPtr NativeFieldInfoPtr_DatePartDayOfYear;

		// Token: 0x040009A4 RID: 2468
		private static readonly IntPtr NativeFieldInfoPtr_DatePartMonth;

		// Token: 0x040009A5 RID: 2469
		private static readonly IntPtr NativeFieldInfoPtr_DatePartDay;

		// Token: 0x040009A6 RID: 2470
		private static readonly IntPtr NativeFieldInfoPtr_s_daysToMonth365;

		// Token: 0x040009A7 RID: 2471
		private static readonly IntPtr NativeFieldInfoPtr_s_daysToMonth366;

		// Token: 0x040009A8 RID: 2472
		private static readonly IntPtr NativeFieldInfoPtr_MinValue;

		// Token: 0x040009A9 RID: 2473
		private static readonly IntPtr NativeFieldInfoPtr_MaxValue;

		// Token: 0x040009AA RID: 2474
		private static readonly IntPtr NativeFieldInfoPtr_UnixEpoch;

		// Token: 0x040009AB RID: 2475
		private static readonly IntPtr NativeFieldInfoPtr_TicksMask;

		// Token: 0x040009AC RID: 2476
		private static readonly IntPtr NativeFieldInfoPtr_FlagsMask;

		// Token: 0x040009AD RID: 2477
		private static readonly IntPtr NativeFieldInfoPtr_LocalMask;

		// Token: 0x040009AE RID: 2478
		private static readonly IntPtr NativeFieldInfoPtr_TicksCeiling;

		// Token: 0x040009AF RID: 2479
		private static readonly IntPtr NativeFieldInfoPtr_KindUnspecified;

		// Token: 0x040009B0 RID: 2480
		private static readonly IntPtr NativeFieldInfoPtr_KindUtc;

		// Token: 0x040009B1 RID: 2481
		private static readonly IntPtr NativeFieldInfoPtr_KindLocal;

		// Token: 0x040009B2 RID: 2482
		private static readonly IntPtr NativeFieldInfoPtr_KindLocalAmbiguousDst;

		// Token: 0x040009B3 RID: 2483
		private static readonly IntPtr NativeFieldInfoPtr_KindShift;

		// Token: 0x040009B4 RID: 2484
		private static readonly IntPtr NativeFieldInfoPtr_TicksField;

		// Token: 0x040009B5 RID: 2485
		private static readonly IntPtr NativeFieldInfoPtr_DateDataField;

		// Token: 0x040009B6 RID: 2486
		private static readonly IntPtr NativeFieldInfoPtr__dateData;

		// Token: 0x040009B7 RID: 2487
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_0;

		// Token: 0x040009B8 RID: 2488
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_UInt64_0;

		// Token: 0x040009B9 RID: 2489
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_DateTimeKind_0;

		// Token: 0x040009BA RID: 2490
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int64_DateTimeKind_Boolean_0;

		// Token: 0x040009BB RID: 2491
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x040009BC RID: 2492
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Int32_0;

		// Token: 0x040009BD RID: 2493
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Int32_DateTimeKind_0;

		// Token: 0x040009BE RID: 2494
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0;

		// Token: 0x040009BF RID: 2495
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_DateTimeKind_0;

		// Token: 0x040009C0 RID: 2496
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Calendar_0;

		// Token: 0x040009C1 RID: 2497
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040009C2 RID: 2498
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalTicks_Internal_get_Int64_0;

		// Token: 0x040009C3 RID: 2499
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalKind_Private_get_UInt64_0;

		// Token: 0x040009C4 RID: 2500
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_DateTime_TimeSpan_0;

		// Token: 0x040009C5 RID: 2501
		private static readonly IntPtr NativeMethodInfoPtr_Add_Private_DateTime_Double_Int32_0;

		// Token: 0x040009C6 RID: 2502
		private static readonly IntPtr NativeMethodInfoPtr_AddDays_Public_DateTime_Double_0;

		// Token: 0x040009C7 RID: 2503
		private static readonly IntPtr NativeMethodInfoPtr_AddMilliseconds_Public_DateTime_Double_0;

		// Token: 0x040009C8 RID: 2504
		private static readonly IntPtr NativeMethodInfoPtr_AddMonths_Public_DateTime_Int32_0;

		// Token: 0x040009C9 RID: 2505
		private static readonly IntPtr NativeMethodInfoPtr_AddSeconds_Public_DateTime_Double_0;

		// Token: 0x040009CA RID: 2506
		private static readonly IntPtr NativeMethodInfoPtr_AddTicks_Public_DateTime_Int64_0;

		// Token: 0x040009CB RID: 2507
		private static readonly IntPtr NativeMethodInfoPtr_AddYears_Public_DateTime_Int32_0;

		// Token: 0x040009CC RID: 2508
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Static_Int32_DateTime_DateTime_0;

		// Token: 0x040009CD RID: 2509
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x040009CE RID: 2510
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_DateTime_0;

		// Token: 0x040009CF RID: 2511
		private static readonly IntPtr NativeMethodInfoPtr_DateToTicks_Private_Static_Int64_Int32_Int32_Int32_0;

		// Token: 0x040009D0 RID: 2512
		private static readonly IntPtr NativeMethodInfoPtr_TimeToTicks_Private_Static_Int64_Int32_Int32_Int32_0;

		// Token: 0x040009D1 RID: 2513
		private static readonly IntPtr NativeMethodInfoPtr_DaysInMonth_Public_Static_Int32_Int32_Int32_0;

		// Token: 0x040009D2 RID: 2514
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040009D3 RID: 2515
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DateTime_0;

		// Token: 0x040009D4 RID: 2516
		private static readonly IntPtr NativeMethodInfoPtr_FromBinary_Public_Static_DateTime_Int64_0;

		// Token: 0x040009D5 RID: 2517
		private static readonly IntPtr NativeMethodInfoPtr_FromBinaryRaw_Internal_Static_DateTime_Int64_0;

		// Token: 0x040009D6 RID: 2518
		private static readonly IntPtr NativeMethodInfoPtr_FromFileTime_Public_Static_DateTime_Int64_0;

		// Token: 0x040009D7 RID: 2519
		private static readonly IntPtr NativeMethodInfoPtr_FromFileTimeUtc_Public_Static_DateTime_Int64_0;

		// Token: 0x040009D8 RID: 2520
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040009D9 RID: 2521
		private static readonly IntPtr NativeMethodInfoPtr_SpecifyKind_Public_Static_DateTime_DateTime_DateTimeKind_0;

		// Token: 0x040009DA RID: 2522
		private static readonly IntPtr NativeMethodInfoPtr_ToBinary_Public_Int64_0;

		// Token: 0x040009DB RID: 2523
		private static readonly IntPtr NativeMethodInfoPtr_get_Date_Public_get_DateTime_0;

		// Token: 0x040009DC RID: 2524
		private static readonly IntPtr NativeMethodInfoPtr_GetDatePart_Private_Int32_Int32_0;

		// Token: 0x040009DD RID: 2525
		private static readonly IntPtr NativeMethodInfoPtr_GetDatePart_Internal_Void_byref_Int32_byref_Int32_byref_Int32_0;

		// Token: 0x040009DE RID: 2526
		private static readonly IntPtr NativeMethodInfoPtr_get_Day_Public_get_Int32_0;

		// Token: 0x040009DF RID: 2527
		private static readonly IntPtr NativeMethodInfoPtr_get_DayOfWeek_Public_get_DayOfWeek_0;

		// Token: 0x040009E0 RID: 2528
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040009E1 RID: 2529
		private static readonly IntPtr NativeMethodInfoPtr_get_Hour_Public_get_Int32_0;

		// Token: 0x040009E2 RID: 2530
		private static readonly IntPtr NativeMethodInfoPtr_IsAmbiguousDaylightSavingTime_Internal_Boolean_0;

		// Token: 0x040009E3 RID: 2531
		private static readonly IntPtr NativeMethodInfoPtr_get_Kind_Public_get_DateTimeKind_0;

		// Token: 0x040009E4 RID: 2532
		private static readonly IntPtr NativeMethodInfoPtr_get_Millisecond_Public_get_Int32_0;

		// Token: 0x040009E5 RID: 2533
		private static readonly IntPtr NativeMethodInfoPtr_get_Minute_Public_get_Int32_0;

		// Token: 0x040009E6 RID: 2534
		private static readonly IntPtr NativeMethodInfoPtr_get_Month_Public_get_Int32_0;

		// Token: 0x040009E7 RID: 2535
		private static readonly IntPtr NativeMethodInfoPtr_get_Now_Public_Static_get_DateTime_0;

		// Token: 0x040009E8 RID: 2536
		private static readonly IntPtr NativeMethodInfoPtr_get_Second_Public_get_Int32_0;

		// Token: 0x040009E9 RID: 2537
		private static readonly IntPtr NativeMethodInfoPtr_get_Ticks_Public_get_Int64_0;

		// Token: 0x040009EA RID: 2538
		private static readonly IntPtr NativeMethodInfoPtr_get_TimeOfDay_Public_get_TimeSpan_0;

		// Token: 0x040009EB RID: 2539
		private static readonly IntPtr NativeMethodInfoPtr_get_Year_Public_get_Int32_0;

		// Token: 0x040009EC RID: 2540
		private static readonly IntPtr NativeMethodInfoPtr_IsLeapYear_Public_Static_Boolean_Int32_0;

		// Token: 0x040009ED RID: 2541
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Static_DateTime_String_IFormatProvider_0;

		// Token: 0x040009EE RID: 2542
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Static_DateTime_String_IFormatProvider_DateTimeStyles_0;

		// Token: 0x040009EF RID: 2543
		private static readonly IntPtr NativeMethodInfoPtr_ParseExact_Public_Static_DateTime_String_String_IFormatProvider_DateTimeStyles_0;

		// Token: 0x040009F0 RID: 2544
		private static readonly IntPtr NativeMethodInfoPtr_ParseExact_Public_Static_DateTime_String_Il2CppStringArray_IFormatProvider_DateTimeStyles_0;

		// Token: 0x040009F1 RID: 2545
		private static readonly IntPtr NativeMethodInfoPtr_Subtract_Public_TimeSpan_DateTime_0;

		// Token: 0x040009F2 RID: 2546
		private static readonly IntPtr NativeMethodInfoPtr_ToFileTime_Public_Int64_0;

		// Token: 0x040009F3 RID: 2547
		private static readonly IntPtr NativeMethodInfoPtr_ToFileTimeUtc_Public_Int64_0;

		// Token: 0x040009F4 RID: 2548
		private static readonly IntPtr NativeMethodInfoPtr_ToLocalTime_Public_DateTime_0;

		// Token: 0x040009F5 RID: 2549
		private static readonly IntPtr NativeMethodInfoPtr_ToLocalTime_Internal_DateTime_Boolean_0;

		// Token: 0x040009F6 RID: 2550
		private static readonly IntPtr NativeMethodInfoPtr_ToLongDateString_Public_String_0;

		// Token: 0x040009F7 RID: 2551
		private static readonly IntPtr NativeMethodInfoPtr_ToLongTimeString_Public_String_0;

		// Token: 0x040009F8 RID: 2552
		private static readonly IntPtr NativeMethodInfoPtr_ToShortDateString_Public_String_0;

		// Token: 0x040009F9 RID: 2553
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040009FA RID: 2554
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_String_String_0;

		// Token: 0x040009FB RID: 2555
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_IFormatProvider_0;

		// Token: 0x040009FC RID: 2556
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0;

		// Token: 0x040009FD RID: 2557
		private static readonly IntPtr NativeMethodInfoPtr_TryFormat_Public_Virtual_Final_New_Boolean_Span_1_Char_byref_Int32_ReadOnlySpan_1_Char_IFormatProvider_0;

		// Token: 0x040009FE RID: 2558
		private static readonly IntPtr NativeMethodInfoPtr_ToUniversalTime_Public_DateTime_0;

		// Token: 0x040009FF RID: 2559
		private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_IFormatProvider_DateTimeStyles_byref_DateTime_0;

		// Token: 0x04000A00 RID: 2560
		private static readonly IntPtr NativeMethodInfoPtr_TryParseExact_Public_Static_Boolean_String_String_IFormatProvider_DateTimeStyles_byref_DateTime_0;

		// Token: 0x04000A01 RID: 2561
		private static readonly IntPtr NativeMethodInfoPtr_op_Addition_Public_Static_DateTime_DateTime_TimeSpan_0;

		// Token: 0x04000A02 RID: 2562
		private static readonly IntPtr NativeMethodInfoPtr_op_Subtraction_Public_Static_DateTime_DateTime_TimeSpan_0;

		// Token: 0x04000A03 RID: 2563
		private static readonly IntPtr NativeMethodInfoPtr_op_Subtraction_Public_Static_TimeSpan_DateTime_DateTime_0;

		// Token: 0x04000A04 RID: 2564
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_DateTime_DateTime_0;

		// Token: 0x04000A05 RID: 2565
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_DateTime_DateTime_0;

		// Token: 0x04000A06 RID: 2566
		private static readonly IntPtr NativeMethodInfoPtr_op_LessThan_Public_Static_Boolean_DateTime_DateTime_0;

		// Token: 0x04000A07 RID: 2567
		private static readonly IntPtr NativeMethodInfoPtr_op_LessThanOrEqual_Public_Static_Boolean_DateTime_DateTime_0;

		// Token: 0x04000A08 RID: 2568
		private static readonly IntPtr NativeMethodInfoPtr_op_GreaterThan_Public_Static_Boolean_DateTime_DateTime_0;

		// Token: 0x04000A09 RID: 2569
		private static readonly IntPtr NativeMethodInfoPtr_op_GreaterThanOrEqual_Public_Static_Boolean_DateTime_DateTime_0;

		// Token: 0x04000A0A RID: 2570
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeCode_Public_Virtual_Final_New_TypeCode_0;

		// Token: 0x04000A0B RID: 2571
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToBoolean_Private_Virtual_Final_New_Boolean_IFormatProvider_0;

		// Token: 0x04000A0C RID: 2572
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToChar_Private_Virtual_Final_New_Char_IFormatProvider_0;

		// Token: 0x04000A0D RID: 2573
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToSByte_Private_Virtual_Final_New_SByte_IFormatProvider_0;

		// Token: 0x04000A0E RID: 2574
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToByte_Private_Virtual_Final_New_Byte_IFormatProvider_0;

		// Token: 0x04000A0F RID: 2575
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToInt16_Private_Virtual_Final_New_Int16_IFormatProvider_0;

		// Token: 0x04000A10 RID: 2576
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToUInt16_Private_Virtual_Final_New_UInt16_IFormatProvider_0;

		// Token: 0x04000A11 RID: 2577
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToInt32_Private_Virtual_Final_New_Int32_IFormatProvider_0;

		// Token: 0x04000A12 RID: 2578
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToUInt32_Private_Virtual_Final_New_UInt32_IFormatProvider_0;

		// Token: 0x04000A13 RID: 2579
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToInt64_Private_Virtual_Final_New_Int64_IFormatProvider_0;

		// Token: 0x04000A14 RID: 2580
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToUInt64_Private_Virtual_Final_New_UInt64_IFormatProvider_0;

		// Token: 0x04000A15 RID: 2581
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToSingle_Private_Virtual_Final_New_Single_IFormatProvider_0;

		// Token: 0x04000A16 RID: 2582
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToDouble_Private_Virtual_Final_New_Double_IFormatProvider_0;

		// Token: 0x04000A17 RID: 2583
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToDecimal_Private_Virtual_Final_New_Decimal_IFormatProvider_0;

		// Token: 0x04000A18 RID: 2584
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToDateTime_Private_Virtual_Final_New_DateTime_IFormatProvider_0;

		// Token: 0x04000A19 RID: 2585
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToType_Private_Virtual_Final_New_Object_Type_IFormatProvider_0;

		// Token: 0x04000A1A RID: 2586
		private static readonly IntPtr NativeMethodInfoPtr_TryCreate_Internal_Static_Boolean_Int32_Int32_Int32_Int32_Int32_Int32_Int32_byref_DateTime_0;

		// Token: 0x04000A1B RID: 2587
		private static readonly IntPtr NativeMethodInfoPtr_get_UtcNow_Public_Static_get_DateTime_0;

		// Token: 0x04000A1C RID: 2588
		private static readonly IntPtr NativeMethodInfoPtr_GetSystemTimeAsFileTime_Internal_Static_Int64_0;

		// Token: 0x04000A1D RID: 2589
		private static readonly IntPtr NativeMethodInfoPtr_ToBinaryRaw_Internal_Int64_0;

		// Token: 0x04000A1E RID: 2590
		[FieldOffset(0)]
		public readonly ulong _dateData;
	}
}
