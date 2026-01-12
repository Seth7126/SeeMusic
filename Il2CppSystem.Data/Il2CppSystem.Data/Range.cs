using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x02000078 RID: 120
	[StructLayout(2)]
	public struct Range
	{
		// Token: 0x06000A0B RID: 2571 RVA: 0x0003B7D8 File Offset: 0x000399D8
		[CallerCount(0)]
		public unsafe Range(int min, int max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref min;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Range.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000A0C RID: 2572 RVA: 0x0003B830 File Offset: 0x00039A30
		public unsafe int Count
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 696164, RefRangeEnd = 696165, XrefRangeStart = 696164, XrefRangeEnd = 696164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Range.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000A0D RID: 2573 RVA: 0x0003B874 File Offset: 0x00039A74
		public unsafe bool IsNull
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 696165, RefRangeEnd = 696168, XrefRangeStart = 696165, XrefRangeEnd = 696165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Range.NativeMethodInfoPtr_get_IsNull_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000A0E RID: 2574 RVA: 0x0003B8B8 File Offset: 0x00039AB8
		public unsafe int Min
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 696168, RefRangeEnd = 696170, XrefRangeStart = 696168, XrefRangeEnd = 696168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Range.NativeMethodInfoPtr_get_Min_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x0003B8FC File Offset: 0x00039AFC
		[CallerCount(0)]
		public unsafe void CheckNull()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Range.NativeMethodInfoPtr_CheckNull_Internal_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x0003B930 File Offset: 0x00039B30
		// Note: this type is marked as 'beforefieldinit'.
		static Range()
		{
			Il2CppClassPointerStore<Range>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "Range");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Range>.NativeClassPtr);
			Range.NativeFieldInfoPtr__min = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Range>.NativeClassPtr, "_min");
			Range.NativeFieldInfoPtr__max = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Range>.NativeClassPtr, "_max");
			Range.NativeFieldInfoPtr__isNotNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Range>.NativeClassPtr, "_isNotNull");
			Range.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Range>.NativeClassPtr, 100664876);
			Range.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Range>.NativeClassPtr, 100664877);
			Range.NativeMethodInfoPtr_get_IsNull_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Range>.NativeClassPtr, 100664878);
			Range.NativeMethodInfoPtr_get_Min_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Range>.NativeClassPtr, 100664879);
			Range.NativeMethodInfoPtr_CheckNull_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Range>.NativeClassPtr, 100664880);
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x0003BA00 File Offset: 0x00039C00
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Range>.NativeClassPtr, ref this));
		}

		// Token: 0x0400086D RID: 2157
		private static readonly IntPtr NativeFieldInfoPtr__min;

		// Token: 0x0400086E RID: 2158
		private static readonly IntPtr NativeFieldInfoPtr__max;

		// Token: 0x0400086F RID: 2159
		private static readonly IntPtr NativeFieldInfoPtr__isNotNull;

		// Token: 0x04000870 RID: 2160
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;

		// Token: 0x04000871 RID: 2161
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x04000872 RID: 2162
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNull_Public_get_Boolean_0;

		// Token: 0x04000873 RID: 2163
		private static readonly IntPtr NativeMethodInfoPtr_get_Min_Public_get_Int32_0;

		// Token: 0x04000874 RID: 2164
		private static readonly IntPtr NativeMethodInfoPtr_CheckNull_Internal_Void_0;

		// Token: 0x04000875 RID: 2165
		[FieldOffset(0)]
		public int _min;

		// Token: 0x04000876 RID: 2166
		[FieldOffset(4)]
		public int _max;

		// Token: 0x04000877 RID: 2167
		[FieldOffset(8)]
		[MarshalAs(4)]
		public bool _isNotNull;
	}
}
