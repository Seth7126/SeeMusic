using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000275 RID: 629
	[StructLayout(2)]
	public struct Length
	{
		// Token: 0x060021D9 RID: 8665 RVA: 0x0009F7A0 File Offset: 0x0009D9A0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 659788, RefRangeEnd = 659794, XrefRangeStart = 659788, XrefRangeEnd = 659788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Length Percent(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Length.NativeMethodInfoPtr_Percent_Public_Static_Length_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060021DA RID: 8666 RVA: 0x0009F7F4 File Offset: 0x0009D9F4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 659794, RefRangeEnd = 659797, XrefRangeStart = 659794, XrefRangeEnd = 659794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Length Auto()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Length.NativeMethodInfoPtr_Auto_Internal_Static_Length_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060021DB RID: 8667 RVA: 0x0009F838 File Offset: 0x0009DA38
		[CallerCount(0)]
		public unsafe static Length None()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Length.NativeMethodInfoPtr_None_Internal_Static_Length_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x060021DC RID: 8668 RVA: 0x0009F87C File Offset: 0x0009DA7C
		// (set) Token: 0x060021DD RID: 8669 RVA: 0x0009F8C0 File Offset: 0x0009DAC0
		public unsafe float value
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Length.NativeMethodInfoPtr_get_value_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Length.NativeMethodInfoPtr_set_value_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x060021DE RID: 8670 RVA: 0x0009F908 File Offset: 0x0009DB08
		// (set) Token: 0x060021EF RID: 8687 RVA: 0x0009FF32 File Offset: 0x0009E132
		public unsafe LengthUnit unit
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Length.NativeMethodInfoPtr_get_unit_Public_get_LengthUnit_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Unit = (Length.Unit)value;
			}
		}

		// Token: 0x060021DF RID: 8671 RVA: 0x0009F94C File Offset: 0x0009DB4C
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 659797, RefRangeEnd = 659808, XrefRangeStart = 659797, XrefRangeEnd = 659797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsAuto()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Length.NativeMethodInfoPtr_IsAuto_Internal_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060021E0 RID: 8672 RVA: 0x0009F990 File Offset: 0x0009DB90
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 659808, RefRangeEnd = 659821, XrefRangeStart = 659808, XrefRangeEnd = 659808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsNone()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Length.NativeMethodInfoPtr_IsNone_Internal_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060021E1 RID: 8673 RVA: 0x0009F9D4 File Offset: 0x0009DBD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 659821, RefRangeEnd = 659822, XrefRangeStart = 659821, XrefRangeEnd = 659821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Length(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Length.NativeMethodInfoPtr__ctor_Public_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060021E2 RID: 8674 RVA: 0x0009FA1C File Offset: 0x0009DC1C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 659822, RefRangeEnd = 659831, XrefRangeStart = 659822, XrefRangeEnd = 659822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Length(float value, LengthUnit unit)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Length.NativeMethodInfoPtr__ctor_Public_Void_Single_LengthUnit_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060021E3 RID: 8675 RVA: 0x0009FA74 File Offset: 0x0009DC74
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 659822, RefRangeEnd = 659831, XrefRangeStart = 659822, XrefRangeEnd = 659831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Length(float value, Length.Unit unit)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Length.NativeMethodInfoPtr__ctor_Private_Void_Single_Unit_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060021E4 RID: 8676 RVA: 0x0009FACC File Offset: 0x0009DCCC
		[CallerCount(36)]
		[CachedScanResults(RefRangeStart = 659831, RefRangeEnd = 659867, XrefRangeStart = 659831, XrefRangeEnd = 659831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Length(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Length.NativeMethodInfoPtr_op_Implicit_Public_Static_Length_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060021E5 RID: 8677 RVA: 0x0009FB20 File Offset: 0x0009DD20
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 654842, RefRangeEnd = 654847, XrefRangeStart = 654842, XrefRangeEnd = 654847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(Length lhs, Length rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Length.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Length_Length_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060021E6 RID: 8678 RVA: 0x0009FB88 File Offset: 0x0009DD88
		[CallerCount(32)]
		[CachedScanResults(RefRangeStart = 659867, RefRangeEnd = 659899, XrefRangeStart = 659867, XrefRangeEnd = 659867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(Length lhs, Length rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Length.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Length_Length_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060021E7 RID: 8679 RVA: 0x0009FBF0 File Offset: 0x0009DDF0
		[CallerCount(0)]
		public unsafe bool Equals(Length other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Length.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Length_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060021E8 RID: 8680 RVA: 0x0009FC44 File Offset: 0x0009DE44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659899, XrefRangeEnd = 659902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Length.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060021E9 RID: 8681 RVA: 0x0009FC9C File Offset: 0x0009DE9C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 654851, RefRangeEnd = 654857, XrefRangeStart = 654851, XrefRangeEnd = 654857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Length.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060021EA RID: 8682 RVA: 0x0009FCE0 File Offset: 0x0009DEE0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 659923, RefRangeEnd = 659927, XrefRangeStart = 659902, XrefRangeEnd = 659923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Length.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060021EB RID: 8683 RVA: 0x0009FD1C File Offset: 0x0009DF1C
		// Note: this type is marked as 'beforefieldinit'.
		static Length()
		{
			Il2CppClassPointerStore<Length>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "Length");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Length>.NativeClassPtr);
			Length.NativeFieldInfoPtr_k_MaxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Length>.NativeClassPtr, "k_MaxValue");
			Length.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Length>.NativeClassPtr, "m_Value");
			Length.NativeFieldInfoPtr_m_Unit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Length>.NativeClassPtr, "m_Unit");
			Length.NativeMethodInfoPtr_Percent_Public_Static_Length_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Length>.NativeClassPtr, 100667218);
			Length.NativeMethodInfoPtr_Auto_Internal_Static_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Length>.NativeClassPtr, 100667219);
			Length.NativeMethodInfoPtr_None_Internal_Static_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Length>.NativeClassPtr, 100667220);
			Length.NativeMethodInfoPtr_get_value_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Length>.NativeClassPtr, 100667221);
			Length.NativeMethodInfoPtr_set_value_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Length>.NativeClassPtr, 100667222);
			Length.NativeMethodInfoPtr_get_unit_Public_get_LengthUnit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Length>.NativeClassPtr, 100667223);
			Length.NativeMethodInfoPtr_IsAuto_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Length>.NativeClassPtr, 100667224);
			Length.NativeMethodInfoPtr_IsNone_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Length>.NativeClassPtr, 100667225);
			Length.NativeMethodInfoPtr__ctor_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Length>.NativeClassPtr, 100667226);
			Length.NativeMethodInfoPtr__ctor_Public_Void_Single_LengthUnit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Length>.NativeClassPtr, 100667227);
			Length.NativeMethodInfoPtr__ctor_Private_Void_Single_Unit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Length>.NativeClassPtr, 100667228);
			Length.NativeMethodInfoPtr_op_Implicit_Public_Static_Length_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Length>.NativeClassPtr, 100667229);
			Length.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Length_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Length>.NativeClassPtr, 100667230);
			Length.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Length_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Length>.NativeClassPtr, 100667231);
			Length.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Length>.NativeClassPtr, 100667232);
			Length.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Length>.NativeClassPtr, 100667233);
			Length.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Length>.NativeClassPtr, 100667234);
			Length.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Length>.NativeClassPtr, 100667235);
		}

		// Token: 0x060021EC RID: 8684 RVA: 0x0009FEF0 File Offset: 0x0009E0F0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Length>.NativeClassPtr, ref this));
		}

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x060021ED RID: 8685 RVA: 0x0009FF04 File Offset: 0x0009E104
		// (set) Token: 0x060021EE RID: 8686 RVA: 0x0009FF22 File Offset: 0x0009E122
		public unsafe static float k_MaxValue
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Length.NativeFieldInfoPtr_k_MaxValue, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Length.NativeFieldInfoPtr_k_MaxValue, (void*)(&value));
			}
		}

		// Token: 0x04001734 RID: 5940
		private static readonly IntPtr NativeFieldInfoPtr_k_MaxValue;

		// Token: 0x04001735 RID: 5941
		private static readonly IntPtr NativeFieldInfoPtr_m_Value;

		// Token: 0x04001736 RID: 5942
		private static readonly IntPtr NativeFieldInfoPtr_m_Unit;

		// Token: 0x04001737 RID: 5943
		private static readonly IntPtr NativeMethodInfoPtr_Percent_Public_Static_Length_Single_0;

		// Token: 0x04001738 RID: 5944
		private static readonly IntPtr NativeMethodInfoPtr_Auto_Internal_Static_Length_0;

		// Token: 0x04001739 RID: 5945
		private static readonly IntPtr NativeMethodInfoPtr_None_Internal_Static_Length_0;

		// Token: 0x0400173A RID: 5946
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_get_Single_0;

		// Token: 0x0400173B RID: 5947
		private static readonly IntPtr NativeMethodInfoPtr_set_value_Public_set_Void_Single_0;

		// Token: 0x0400173C RID: 5948
		private static readonly IntPtr NativeMethodInfoPtr_get_unit_Public_get_LengthUnit_0;

		// Token: 0x0400173D RID: 5949
		private static readonly IntPtr NativeMethodInfoPtr_IsAuto_Internal_Boolean_0;

		// Token: 0x0400173E RID: 5950
		private static readonly IntPtr NativeMethodInfoPtr_IsNone_Internal_Boolean_0;

		// Token: 0x0400173F RID: 5951
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_0;

		// Token: 0x04001740 RID: 5952
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_LengthUnit_0;

		// Token: 0x04001741 RID: 5953
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Single_Unit_0;

		// Token: 0x04001742 RID: 5954
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Length_Single_0;

		// Token: 0x04001743 RID: 5955
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Length_Length_0;

		// Token: 0x04001744 RID: 5956
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Length_Length_0;

		// Token: 0x04001745 RID: 5957
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Length_0;

		// Token: 0x04001746 RID: 5958
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001747 RID: 5959
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001748 RID: 5960
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04001749 RID: 5961
		[FieldOffset(0)]
		public float m_Value;

		// Token: 0x0400174A RID: 5962
		[FieldOffset(4)]
		public Length.Unit m_Unit;

		// Token: 0x02000276 RID: 630
		public enum Unit
		{
			// Token: 0x0400174C RID: 5964
			Pixel,
			// Token: 0x0400174D RID: 5965
			Percent,
			// Token: 0x0400174E RID: 5966
			Auto,
			// Token: 0x0400174F RID: 5967
			None
		}
	}
}
