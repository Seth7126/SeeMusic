using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000262 RID: 610
	[StructLayout(2)]
	public struct Angle
	{
		// Token: 0x06001F88 RID: 8072 RVA: 0x00093AD0 File Offset: 0x00091CD0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 654813, RefRangeEnd = 654815, XrefRangeStart = 654813, XrefRangeEnd = 654813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Angle None()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Angle.NativeMethodInfoPtr_None_Internal_Static_Angle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x06001F89 RID: 8073 RVA: 0x00093B14 File Offset: 0x00091D14
		// (set) Token: 0x06001F96 RID: 8086 RVA: 0x00093F95 File Offset: 0x00092195
		public unsafe float value
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Angle.NativeMethodInfoPtr_get_value_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Value = value;
			}
		}

		// Token: 0x06001F8A RID: 8074 RVA: 0x00093B58 File Offset: 0x00091D58
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 636189, RefRangeEnd = 636208, XrefRangeStart = 636189, XrefRangeEnd = 636208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Angle(float value, AngleUnit unit)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Angle.NativeMethodInfoPtr__ctor_Public_Void_Single_AngleUnit_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F8B RID: 8075 RVA: 0x00093BB0 File Offset: 0x00091DB0
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 636189, RefRangeEnd = 636208, XrefRangeStart = 636189, XrefRangeEnd = 636208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Angle(float value, Angle.Unit unit)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Angle.NativeMethodInfoPtr__ctor_Private_Void_Single_Unit_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F8C RID: 8076 RVA: 0x00093C08 File Offset: 0x00091E08
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 654815, RefRangeEnd = 654820, XrefRangeStart = 654815, XrefRangeEnd = 654815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float ToDegrees()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Angle.NativeMethodInfoPtr_ToDegrees_Public_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x00093C4C File Offset: 0x00091E4C
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 654820, RefRangeEnd = 654842, XrefRangeStart = 654820, XrefRangeEnd = 654820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Angle(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Angle.NativeMethodInfoPtr_op_Implicit_Public_Static_Angle_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x00093CA0 File Offset: 0x00091EA0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 654842, RefRangeEnd = 654847, XrefRangeStart = 654842, XrefRangeEnd = 654842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(Angle lhs, Angle rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Angle.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Angle_Angle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F8F RID: 8079 RVA: 0x00093D08 File Offset: 0x00091F08
		[CallerCount(0)]
		public unsafe bool Equals(Angle other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Angle.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Angle_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F90 RID: 8080 RVA: 0x00093D5C File Offset: 0x00091F5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654847, XrefRangeEnd = 654850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Angle.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F91 RID: 8081 RVA: 0x00093DB4 File Offset: 0x00091FB4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 654851, RefRangeEnd = 654857, XrefRangeStart = 654850, XrefRangeEnd = 654851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Angle.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F92 RID: 8082 RVA: 0x00093DF8 File Offset: 0x00091FF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 654880, RefRangeEnd = 654881, XrefRangeStart = 654857, XrefRangeEnd = 654880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Angle.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001F93 RID: 8083 RVA: 0x00093E34 File Offset: 0x00092034
		// Note: this type is marked as 'beforefieldinit'.
		static Angle()
		{
			Il2CppClassPointerStore<Angle>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "Angle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Angle>.NativeClassPtr);
			Angle.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Angle>.NativeClassPtr, "m_Value");
			Angle.NativeFieldInfoPtr_m_Unit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Angle>.NativeClassPtr, "m_Unit");
			Angle.NativeMethodInfoPtr_None_Internal_Static_Angle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Angle>.NativeClassPtr, 100666915);
			Angle.NativeMethodInfoPtr_get_value_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Angle>.NativeClassPtr, 100666916);
			Angle.NativeMethodInfoPtr__ctor_Public_Void_Single_AngleUnit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Angle>.NativeClassPtr, 100666917);
			Angle.NativeMethodInfoPtr__ctor_Private_Void_Single_Unit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Angle>.NativeClassPtr, 100666918);
			Angle.NativeMethodInfoPtr_ToDegrees_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Angle>.NativeClassPtr, 100666919);
			Angle.NativeMethodInfoPtr_op_Implicit_Public_Static_Angle_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Angle>.NativeClassPtr, 100666920);
			Angle.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Angle_Angle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Angle>.NativeClassPtr, 100666921);
			Angle.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Angle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Angle>.NativeClassPtr, 100666922);
			Angle.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Angle>.NativeClassPtr, 100666923);
			Angle.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Angle>.NativeClassPtr, 100666924);
			Angle.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Angle>.NativeClassPtr, 100666925);
		}

		// Token: 0x06001F94 RID: 8084 RVA: 0x00093F68 File Offset: 0x00092168
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Angle>.NativeClassPtr, ref this));
		}

		// Token: 0x06001F95 RID: 8085 RVA: 0x00093F7C File Offset: 0x0009217C
		public static Angle Degrees(float value)
		{
			return new Angle(value, AngleUnit.Degree);
		}

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x06001F97 RID: 8087 RVA: 0x00093F9E File Offset: 0x0009219E
		// (set) Token: 0x06001F98 RID: 8088 RVA: 0x00093FA6 File Offset: 0x000921A6
		public AngleUnit unit
		{
			get
			{
				return (AngleUnit)this.m_Unit;
			}
			set
			{
				this.m_Unit = (Angle.Unit)value;
			}
		}

		// Token: 0x06001F99 RID: 8089 RVA: 0x00093FAF File Offset: 0x000921AF
		public bool IsNone()
		{
			return this.m_Unit == Angle.Unit.None;
		}

		// Token: 0x06001F9A RID: 8090 RVA: 0x00093FBC File Offset: 0x000921BC
		public static bool operator !=(Angle lhs, Angle rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x0400159C RID: 5532
		private static readonly IntPtr NativeFieldInfoPtr_m_Value;

		// Token: 0x0400159D RID: 5533
		private static readonly IntPtr NativeFieldInfoPtr_m_Unit;

		// Token: 0x0400159E RID: 5534
		private static readonly IntPtr NativeMethodInfoPtr_None_Internal_Static_Angle_0;

		// Token: 0x0400159F RID: 5535
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_get_Single_0;

		// Token: 0x040015A0 RID: 5536
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_AngleUnit_0;

		// Token: 0x040015A1 RID: 5537
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Single_Unit_0;

		// Token: 0x040015A2 RID: 5538
		private static readonly IntPtr NativeMethodInfoPtr_ToDegrees_Public_Single_0;

		// Token: 0x040015A3 RID: 5539
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Angle_Single_0;

		// Token: 0x040015A4 RID: 5540
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Angle_Angle_0;

		// Token: 0x040015A5 RID: 5541
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Angle_0;

		// Token: 0x040015A6 RID: 5542
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040015A7 RID: 5543
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040015A8 RID: 5544
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040015A9 RID: 5545
		[FieldOffset(0)]
		public float m_Value;

		// Token: 0x040015AA RID: 5546
		[FieldOffset(4)]
		public Angle.Unit m_Unit;

		// Token: 0x02000263 RID: 611
		public enum Unit
		{
			// Token: 0x040015AC RID: 5548
			Degree,
			// Token: 0x040015AD RID: 5549
			Gradian,
			// Token: 0x040015AE RID: 5550
			Radian,
			// Token: 0x040015AF RID: 5551
			Turn,
			// Token: 0x040015B0 RID: 5552
			None
		}
	}
}
