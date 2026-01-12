using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net.Http.Headers
{
	// Token: 0x02000059 RID: 89
	public class RetryConditionHeaderValue : Object
	{
		// Token: 0x0600041A RID: 1050 RVA: 0x00016810 File Offset: 0x00014A10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1131559, XrefRangeEnd = 1131563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RetryConditionHeaderValue(DateTimeOffset date)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RetryConditionHeaderValue>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref date;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RetryConditionHeaderValue.NativeMethodInfoPtr__ctor_Public_Void_DateTimeOffset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00016870 File Offset: 0x00014A70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1131563, XrefRangeEnd = 1131571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RetryConditionHeaderValue(TimeSpan delta)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RetryConditionHeaderValue>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref delta;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RetryConditionHeaderValue.NativeMethodInfoPtr__ctor_Public_Void_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x000168D0 File Offset: 0x00014AD0
		// (set) Token: 0x0600041D RID: 1053 RVA: 0x0001691C File Offset: 0x00014B1C
		public unsafe Nullable<DateTimeOffset> Date
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RetryConditionHeaderValue.NativeMethodInfoPtr_get_Date_Public_get_Nullable_1_DateTimeOffset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<DateTimeOffset>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RetryConditionHeaderValue.NativeMethodInfoPtr_set_Date_Private_set_Void_Nullable_1_DateTimeOffset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x0001697C File Offset: 0x00014B7C
		// (set) Token: 0x0600041F RID: 1055 RVA: 0x000169C8 File Offset: 0x00014BC8
		public unsafe Nullable<TimeSpan> Delta
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RetryConditionHeaderValue.NativeMethodInfoPtr_get_Delta_Public_get_Nullable_1_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<TimeSpan>(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 722833, RefRangeEnd = 722838, XrefRangeStart = 722833, XrefRangeEnd = 722838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RetryConditionHeaderValue.NativeMethodInfoPtr_set_Delta_Private_set_Void_Nullable_1_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00016A28 File Offset: 0x00014C28
		[CallerCount(107)]
		[CachedScanResults(RefRangeStart = 276925, RefRangeEnd = 277032, XrefRangeStart = 276925, XrefRangeEnd = 277032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object System_ICloneable_Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RetryConditionHeaderValue.NativeMethodInfoPtr_System_ICloneable_Clone_Private_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00016A80 File Offset: 0x00014C80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1131571, XrefRangeEnd = 1131585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RetryConditionHeaderValue.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00016AF4 File Offset: 0x00014CF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1131585, XrefRangeEnd = 1131591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RetryConditionHeaderValue.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00016B50 File Offset: 0x00014D50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1131591, XrefRangeEnd = 1131631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParse(string input, out RetryConditionHeaderValue parsedValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RetryConditionHeaderValue.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_RetryConditionHeaderValue_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			parsedValue = ((intPtr4 == 0) ? null : new RetryConditionHeaderValue(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00016BD8 File Offset: 0x00014DD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1131631, XrefRangeEnd = 1131647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RetryConditionHeaderValue.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00016C30 File Offset: 0x00014E30
		// Note: this type is marked as 'beforefieldinit'.
		static RetryConditionHeaderValue()
		{
			Il2CppClassPointerStore<RetryConditionHeaderValue>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http.Headers", "RetryConditionHeaderValue");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RetryConditionHeaderValue>.NativeClassPtr);
			RetryConditionHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_DateTimeOffset_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RetryConditionHeaderValue>.NativeClassPtr, "<Date>k__BackingField");
			RetryConditionHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RetryConditionHeaderValue>.NativeClassPtr, "<Delta>k__BackingField");
			RetryConditionHeaderValue.NativeMethodInfoPtr__ctor_Public_Void_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RetryConditionHeaderValue>.NativeClassPtr, 100663783);
			RetryConditionHeaderValue.NativeMethodInfoPtr__ctor_Public_Void_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RetryConditionHeaderValue>.NativeClassPtr, 100663784);
			RetryConditionHeaderValue.NativeMethodInfoPtr_get_Date_Public_get_Nullable_1_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RetryConditionHeaderValue>.NativeClassPtr, 100663785);
			RetryConditionHeaderValue.NativeMethodInfoPtr_set_Date_Private_set_Void_Nullable_1_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RetryConditionHeaderValue>.NativeClassPtr, 100663786);
			RetryConditionHeaderValue.NativeMethodInfoPtr_get_Delta_Public_get_Nullable_1_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RetryConditionHeaderValue>.NativeClassPtr, 100663787);
			RetryConditionHeaderValue.NativeMethodInfoPtr_set_Delta_Private_set_Void_Nullable_1_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RetryConditionHeaderValue>.NativeClassPtr, 100663788);
			RetryConditionHeaderValue.NativeMethodInfoPtr_System_ICloneable_Clone_Private_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RetryConditionHeaderValue>.NativeClassPtr, 100663789);
			RetryConditionHeaderValue.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RetryConditionHeaderValue>.NativeClassPtr, 100663790);
			RetryConditionHeaderValue.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RetryConditionHeaderValue>.NativeClassPtr, 100663791);
			RetryConditionHeaderValue.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_RetryConditionHeaderValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RetryConditionHeaderValue>.NativeClassPtr, 100663792);
			RetryConditionHeaderValue.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RetryConditionHeaderValue>.NativeClassPtr, 100663793);
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00002823 File Offset: 0x00000A23
		public RetryConditionHeaderValue(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x00016D64 File Offset: 0x00014F64
		// (set) Token: 0x06000428 RID: 1064 RVA: 0x00016D96 File Offset: 0x00014F96
		public Nullable<DateTimeOffset> field_Private_Nullable_1_DateTimeOffset_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RetryConditionHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_DateTimeOffset_0);
				return new Nullable<DateTimeOffset>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<DateTimeOffset>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RetryConditionHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_DateTimeOffset_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<DateTimeOffset>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x00016DCC File Offset: 0x00014FCC
		// (set) Token: 0x0600042A RID: 1066 RVA: 0x00016DFE File Offset: 0x00014FFE
		public Nullable<TimeSpan> field_Private_Nullable_1_TimeSpan_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RetryConditionHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_0);
				return new Nullable<TimeSpan>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<TimeSpan>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RetryConditionHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<TimeSpan>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x040002D1 RID: 721
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_DateTimeOffset_0;

		// Token: 0x040002D2 RID: 722
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_0;

		// Token: 0x040002D3 RID: 723
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DateTimeOffset_0;

		// Token: 0x040002D4 RID: 724
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TimeSpan_0;

		// Token: 0x040002D5 RID: 725
		private static readonly IntPtr NativeMethodInfoPtr_get_Date_Public_get_Nullable_1_DateTimeOffset_0;

		// Token: 0x040002D6 RID: 726
		private static readonly IntPtr NativeMethodInfoPtr_set_Date_Private_set_Void_Nullable_1_DateTimeOffset_0;

		// Token: 0x040002D7 RID: 727
		private static readonly IntPtr NativeMethodInfoPtr_get_Delta_Public_get_Nullable_1_TimeSpan_0;

		// Token: 0x040002D8 RID: 728
		private static readonly IntPtr NativeMethodInfoPtr_set_Delta_Private_set_Void_Nullable_1_TimeSpan_0;

		// Token: 0x040002D9 RID: 729
		private static readonly IntPtr NativeMethodInfoPtr_System_ICloneable_Clone_Private_Virtual_Final_New_Object_0;

		// Token: 0x040002DA RID: 730
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040002DB RID: 731
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040002DC RID: 732
		private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_RetryConditionHeaderValue_0;

		// Token: 0x040002DD RID: 733
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
