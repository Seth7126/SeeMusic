using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200028C RID: 652
	[StructLayout(2)]
	public struct TimeValue
	{
		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x060022FF RID: 8959 RVA: 0x000A527C File Offset: 0x000A347C
		// (set) Token: 0x0600230C RID: 8972 RVA: 0x000A573A File Offset: 0x000A393A
		public unsafe float value
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeValue.NativeMethodInfoPtr_get_value_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Value = value;
			}
		}

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06002300 RID: 8960 RVA: 0x000A52C0 File Offset: 0x000A34C0
		// (set) Token: 0x0600230D RID: 8973 RVA: 0x000A5743 File Offset: 0x000A3943
		public unsafe TimeUnit unit
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeValue.NativeMethodInfoPtr_get_unit_Public_get_TimeUnit_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Unit = value;
			}
		}

		// Token: 0x06002301 RID: 8961 RVA: 0x000A5304 File Offset: 0x000A3504
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 368428, RefRangeEnd = 368430, XrefRangeStart = 368428, XrefRangeEnd = 368430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeValue(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeValue.NativeMethodInfoPtr__ctor_Public_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002302 RID: 8962 RVA: 0x000A534C File Offset: 0x000A354C
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 636189, RefRangeEnd = 636208, XrefRangeStart = 636189, XrefRangeEnd = 636208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeValue(float value, TimeUnit unit)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeValue.NativeMethodInfoPtr__ctor_Public_Void_Single_TimeUnit_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002303 RID: 8963 RVA: 0x000A53A4 File Offset: 0x000A35A4
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 654820, RefRangeEnd = 654842, XrefRangeStart = 654820, XrefRangeEnd = 654842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator TimeValue(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeValue.NativeMethodInfoPtr_op_Implicit_Public_Static_TimeValue_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002304 RID: 8964 RVA: 0x000A53F8 File Offset: 0x000A35F8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 654842, RefRangeEnd = 654847, XrefRangeStart = 654842, XrefRangeEnd = 654847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(TimeValue lhs, TimeValue rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeValue.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TimeValue_TimeValue_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002305 RID: 8965 RVA: 0x000A5460 File Offset: 0x000A3660
		[CallerCount(32)]
		[CachedScanResults(RefRangeStart = 659867, RefRangeEnd = 659899, XrefRangeStart = 659867, XrefRangeEnd = 659899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(TimeValue lhs, TimeValue rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeValue.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_TimeValue_TimeValue_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002306 RID: 8966 RVA: 0x000A54C8 File Offset: 0x000A36C8
		[CallerCount(0)]
		public unsafe bool Equals(TimeValue other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeValue.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TimeValue_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002307 RID: 8967 RVA: 0x000A551C File Offset: 0x000A371C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661362, XrefRangeEnd = 661365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeValue.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002308 RID: 8968 RVA: 0x000A5574 File Offset: 0x000A3774
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 654851, RefRangeEnd = 654857, XrefRangeStart = 654851, XrefRangeEnd = 654857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeValue.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002309 RID: 8969 RVA: 0x000A55B8 File Offset: 0x000A37B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661365, XrefRangeEnd = 661376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeValue.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600230A RID: 8970 RVA: 0x000A55F4 File Offset: 0x000A37F4
		// Note: this type is marked as 'beforefieldinit'.
		static TimeValue()
		{
			Il2CppClassPointerStore<TimeValue>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TimeValue");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeValue>.NativeClassPtr);
			TimeValue.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeValue>.NativeClassPtr, "m_Value");
			TimeValue.NativeFieldInfoPtr_m_Unit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeValue>.NativeClassPtr, "m_Unit");
			TimeValue.NativeMethodInfoPtr_get_value_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeValue>.NativeClassPtr, 100667404);
			TimeValue.NativeMethodInfoPtr_get_unit_Public_get_TimeUnit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeValue>.NativeClassPtr, 100667405);
			TimeValue.NativeMethodInfoPtr__ctor_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeValue>.NativeClassPtr, 100667406);
			TimeValue.NativeMethodInfoPtr__ctor_Public_Void_Single_TimeUnit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeValue>.NativeClassPtr, 100667407);
			TimeValue.NativeMethodInfoPtr_op_Implicit_Public_Static_TimeValue_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeValue>.NativeClassPtr, 100667408);
			TimeValue.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TimeValue_TimeValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeValue>.NativeClassPtr, 100667409);
			TimeValue.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_TimeValue_TimeValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeValue>.NativeClassPtr, 100667410);
			TimeValue.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TimeValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeValue>.NativeClassPtr, 100667411);
			TimeValue.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeValue>.NativeClassPtr, 100667412);
			TimeValue.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeValue>.NativeClassPtr, 100667413);
			TimeValue.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeValue>.NativeClassPtr, 100667414);
		}

		// Token: 0x0600230B RID: 8971 RVA: 0x000A5728 File Offset: 0x000A3928
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TimeValue>.NativeClassPtr, ref this));
		}

		// Token: 0x04001839 RID: 6201
		private static readonly IntPtr NativeFieldInfoPtr_m_Value;

		// Token: 0x0400183A RID: 6202
		private static readonly IntPtr NativeFieldInfoPtr_m_Unit;

		// Token: 0x0400183B RID: 6203
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_get_Single_0;

		// Token: 0x0400183C RID: 6204
		private static readonly IntPtr NativeMethodInfoPtr_get_unit_Public_get_TimeUnit_0;

		// Token: 0x0400183D RID: 6205
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_0;

		// Token: 0x0400183E RID: 6206
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_TimeUnit_0;

		// Token: 0x0400183F RID: 6207
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_TimeValue_Single_0;

		// Token: 0x04001840 RID: 6208
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TimeValue_TimeValue_0;

		// Token: 0x04001841 RID: 6209
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_TimeValue_TimeValue_0;

		// Token: 0x04001842 RID: 6210
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TimeValue_0;

		// Token: 0x04001843 RID: 6211
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001844 RID: 6212
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001845 RID: 6213
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04001846 RID: 6214
		[FieldOffset(0)]
		public float m_Value;

		// Token: 0x04001847 RID: 6215
		[FieldOffset(4)]
		public TimeUnit m_Unit;
	}
}
