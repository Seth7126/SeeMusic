using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020000F0 RID: 240
	[StructLayout(2)]
	public struct DateTimeRawInfo
	{
		// Token: 0x06000CC5 RID: 3269 RVA: 0x0004D0CC File Offset: 0x0004B2CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1229887, RefRangeEnd = 1229888, XrefRangeStart = 1229887, XrefRangeEnd = 1229887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(int* numberBuffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(numberBuffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeRawInfo.NativeMethodInfoPtr_Init_Internal_Void_ptr_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x0004D118 File Offset: 0x0004B318
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1229888, RefRangeEnd = 1229889, XrefRangeStart = 1229888, XrefRangeEnd = 1229888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddNumber(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeRawInfo.NativeMethodInfoPtr_AddNumber_Internal_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x0004D160 File Offset: 0x0004B360
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 1229889, RefRangeEnd = 1229934, XrefRangeStart = 1229889, XrefRangeEnd = 1229889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetNumber(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeRawInfo.NativeMethodInfoPtr_GetNumber_Internal_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x0004D1B4 File Offset: 0x0004B3B4
		// Note: this type is marked as 'beforefieldinit'.
		static DateTimeRawInfo()
		{
			Il2CppClassPointerStore<DateTimeRawInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "DateTimeRawInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DateTimeRawInfo>.NativeClassPtr);
			DateTimeRawInfo.NativeFieldInfoPtr_num = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeRawInfo>.NativeClassPtr, "num");
			DateTimeRawInfo.NativeFieldInfoPtr_numCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeRawInfo>.NativeClassPtr, "numCount");
			DateTimeRawInfo.NativeFieldInfoPtr_month = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeRawInfo>.NativeClassPtr, "month");
			DateTimeRawInfo.NativeFieldInfoPtr_year = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeRawInfo>.NativeClassPtr, "year");
			DateTimeRawInfo.NativeFieldInfoPtr_dayOfWeek = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeRawInfo>.NativeClassPtr, "dayOfWeek");
			DateTimeRawInfo.NativeFieldInfoPtr_era = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeRawInfo>.NativeClassPtr, "era");
			DateTimeRawInfo.NativeFieldInfoPtr_timeMark = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeRawInfo>.NativeClassPtr, "timeMark");
			DateTimeRawInfo.NativeFieldInfoPtr_fraction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeRawInfo>.NativeClassPtr, "fraction");
			DateTimeRawInfo.NativeFieldInfoPtr_hasSameDateAndTimeSeparators = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeRawInfo>.NativeClassPtr, "hasSameDateAndTimeSeparators");
			DateTimeRawInfo.NativeMethodInfoPtr_Init_Internal_Void_ptr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeRawInfo>.NativeClassPtr, 100665240);
			DateTimeRawInfo.NativeMethodInfoPtr_AddNumber_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeRawInfo>.NativeClassPtr, 100665241);
			DateTimeRawInfo.NativeMethodInfoPtr_GetNumber_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeRawInfo>.NativeClassPtr, 100665242);
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x0004D2D4 File Offset: 0x0004B4D4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DateTimeRawInfo>.NativeClassPtr, ref this));
		}

		// Token: 0x04000BAA RID: 2986
		private static readonly IntPtr NativeFieldInfoPtr_num;

		// Token: 0x04000BAB RID: 2987
		private static readonly IntPtr NativeFieldInfoPtr_numCount;

		// Token: 0x04000BAC RID: 2988
		private static readonly IntPtr NativeFieldInfoPtr_month;

		// Token: 0x04000BAD RID: 2989
		private static readonly IntPtr NativeFieldInfoPtr_year;

		// Token: 0x04000BAE RID: 2990
		private static readonly IntPtr NativeFieldInfoPtr_dayOfWeek;

		// Token: 0x04000BAF RID: 2991
		private static readonly IntPtr NativeFieldInfoPtr_era;

		// Token: 0x04000BB0 RID: 2992
		private static readonly IntPtr NativeFieldInfoPtr_timeMark;

		// Token: 0x04000BB1 RID: 2993
		private static readonly IntPtr NativeFieldInfoPtr_fraction;

		// Token: 0x04000BB2 RID: 2994
		private static readonly IntPtr NativeFieldInfoPtr_hasSameDateAndTimeSeparators;

		// Token: 0x04000BB3 RID: 2995
		private static readonly IntPtr NativeMethodInfoPtr_Init_Internal_Void_ptr_Int32_0;

		// Token: 0x04000BB4 RID: 2996
		private static readonly IntPtr NativeMethodInfoPtr_AddNumber_Internal_Void_Int32_0;

		// Token: 0x04000BB5 RID: 2997
		private static readonly IntPtr NativeMethodInfoPtr_GetNumber_Internal_Int32_Int32_0;

		// Token: 0x04000BB6 RID: 2998
		[FieldOffset(0)]
		public IntPtr num;

		// Token: 0x04000BB7 RID: 2999
		[FieldOffset(8)]
		public int numCount;

		// Token: 0x04000BB8 RID: 3000
		[FieldOffset(12)]
		public int month;

		// Token: 0x04000BB9 RID: 3001
		[FieldOffset(16)]
		public int year;

		// Token: 0x04000BBA RID: 3002
		[FieldOffset(20)]
		public int dayOfWeek;

		// Token: 0x04000BBB RID: 3003
		[FieldOffset(24)]
		public int era;

		// Token: 0x04000BBC RID: 3004
		[FieldOffset(28)]
		public DateTimeParse.TM timeMark;

		// Token: 0x04000BBD RID: 3005
		[FieldOffset(32)]
		public double fraction;

		// Token: 0x04000BBE RID: 3006
		[FieldOffset(40)]
		[MarshalAs(4)]
		public bool hasSameDateAndTimeSeparators;
	}
}
