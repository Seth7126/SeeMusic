using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000277 RID: 631
	[StructLayout(2)]
	public struct Rotate
	{
		// Token: 0x060021F0 RID: 8688 RVA: 0x0009FF3C File Offset: 0x0009E13C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 659929, RefRangeEnd = 659931, XrefRangeStart = 659927, XrefRangeEnd = 659929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rotate(Angle angle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref angle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rotate.NativeMethodInfoPtr__ctor_Public_Void_Angle_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060021F1 RID: 8689 RVA: 0x0009FF84 File Offset: 0x0009E184
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 659934, RefRangeEnd = 659938, XrefRangeStart = 659931, XrefRangeEnd = 659934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rotate Initial()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rotate.NativeMethodInfoPtr_Initial_Internal_Static_Rotate_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060021F2 RID: 8690 RVA: 0x0009FFC8 File Offset: 0x0009E1C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 659941, RefRangeEnd = 659943, XrefRangeStart = 659938, XrefRangeEnd = 659941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rotate None()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rotate.NativeMethodInfoPtr_None_Public_Static_Rotate_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x060021F3 RID: 8691 RVA: 0x000A000C File Offset: 0x0009E20C
		// (set) Token: 0x060021F4 RID: 8692 RVA: 0x000A0050 File Offset: 0x0009E250
		public unsafe Angle angle
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rotate.NativeMethodInfoPtr_get_angle_Public_get_Angle_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 492490, RefRangeEnd = 492497, XrefRangeStart = 492490, XrefRangeEnd = 492497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rotate.NativeMethodInfoPtr_set_angle_Public_set_Void_Angle_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x060021F5 RID: 8693 RVA: 0x000A0098 File Offset: 0x0009E298
		// (set) Token: 0x060021FF RID: 8703 RVA: 0x000A049E File Offset: 0x0009E69E
		public unsafe Vector3 axis
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rotate.NativeMethodInfoPtr_get_axis_Internal_get_Vector3_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Axis = value;
			}
		}

		// Token: 0x060021F6 RID: 8694 RVA: 0x000A00DC File Offset: 0x0009E2DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 659944, RefRangeEnd = 659946, XrefRangeStart = 659943, XrefRangeEnd = 659944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(Rotate lhs, Rotate rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rotate.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Rotate_Rotate_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060021F7 RID: 8695 RVA: 0x000A0144 File Offset: 0x0009E344
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 659947, RefRangeEnd = 659949, XrefRangeStart = 659946, XrefRangeEnd = 659947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(Rotate lhs, Rotate rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rotate.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Rotate_Rotate_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060021F8 RID: 8696 RVA: 0x000A01AC File Offset: 0x0009E3AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 659950, RefRangeEnd = 659951, XrefRangeStart = 659949, XrefRangeEnd = 659950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(Rotate other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rotate.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Rotate_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060021F9 RID: 8697 RVA: 0x000A0200 File Offset: 0x0009E400
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659951, XrefRangeEnd = 659955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rotate.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060021FA RID: 8698 RVA: 0x000A0258 File Offset: 0x0009E458
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 659963, RefRangeEnd = 659965, XrefRangeStart = 659955, XrefRangeEnd = 659963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rotate.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060021FB RID: 8699 RVA: 0x000A029C File Offset: 0x0009E49C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659965, XrefRangeEnd = 659970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rotate.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060021FC RID: 8700 RVA: 0x000A02D8 File Offset: 0x0009E4D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 659972, RefRangeEnd = 659974, XrefRangeStart = 659970, XrefRangeEnd = 659972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Quaternion ToQuaternion()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rotate.NativeMethodInfoPtr_ToQuaternion_Internal_Quaternion_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060021FD RID: 8701 RVA: 0x000A031C File Offset: 0x0009E51C
		// Note: this type is marked as 'beforefieldinit'.
		static Rotate()
		{
			Il2CppClassPointerStore<Rotate>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "Rotate");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Rotate>.NativeClassPtr);
			Rotate.NativeFieldInfoPtr_m_Angle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Rotate>.NativeClassPtr, "m_Angle");
			Rotate.NativeFieldInfoPtr_m_Axis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Rotate>.NativeClassPtr, "m_Axis");
			Rotate.NativeFieldInfoPtr_m_IsNone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Rotate>.NativeClassPtr, "m_IsNone");
			Rotate.NativeMethodInfoPtr__ctor_Public_Void_Angle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rotate>.NativeClassPtr, 100667236);
			Rotate.NativeMethodInfoPtr_Initial_Internal_Static_Rotate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rotate>.NativeClassPtr, 100667237);
			Rotate.NativeMethodInfoPtr_None_Public_Static_Rotate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rotate>.NativeClassPtr, 100667238);
			Rotate.NativeMethodInfoPtr_get_angle_Public_get_Angle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rotate>.NativeClassPtr, 100667239);
			Rotate.NativeMethodInfoPtr_set_angle_Public_set_Void_Angle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rotate>.NativeClassPtr, 100667240);
			Rotate.NativeMethodInfoPtr_get_axis_Internal_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rotate>.NativeClassPtr, 100667241);
			Rotate.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Rotate_Rotate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rotate>.NativeClassPtr, 100667242);
			Rotate.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Rotate_Rotate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rotate>.NativeClassPtr, 100667243);
			Rotate.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Rotate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rotate>.NativeClassPtr, 100667244);
			Rotate.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rotate>.NativeClassPtr, 100667245);
			Rotate.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rotate>.NativeClassPtr, 100667246);
			Rotate.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rotate>.NativeClassPtr, 100667247);
			Rotate.NativeMethodInfoPtr_ToQuaternion_Internal_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rotate>.NativeClassPtr, 100667248);
		}

		// Token: 0x060021FE RID: 8702 RVA: 0x000A048C File Offset: 0x0009E68C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Rotate>.NativeClassPtr, ref this));
		}

		// Token: 0x06002200 RID: 8704 RVA: 0x000A04A7 File Offset: 0x0009E6A7
		public bool IsNone()
		{
			return this.m_IsNone;
		}

		// Token: 0x04001750 RID: 5968
		private static readonly IntPtr NativeFieldInfoPtr_m_Angle;

		// Token: 0x04001751 RID: 5969
		private static readonly IntPtr NativeFieldInfoPtr_m_Axis;

		// Token: 0x04001752 RID: 5970
		private static readonly IntPtr NativeFieldInfoPtr_m_IsNone;

		// Token: 0x04001753 RID: 5971
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Angle_0;

		// Token: 0x04001754 RID: 5972
		private static readonly IntPtr NativeMethodInfoPtr_Initial_Internal_Static_Rotate_0;

		// Token: 0x04001755 RID: 5973
		private static readonly IntPtr NativeMethodInfoPtr_None_Public_Static_Rotate_0;

		// Token: 0x04001756 RID: 5974
		private static readonly IntPtr NativeMethodInfoPtr_get_angle_Public_get_Angle_0;

		// Token: 0x04001757 RID: 5975
		private static readonly IntPtr NativeMethodInfoPtr_set_angle_Public_set_Void_Angle_0;

		// Token: 0x04001758 RID: 5976
		private static readonly IntPtr NativeMethodInfoPtr_get_axis_Internal_get_Vector3_0;

		// Token: 0x04001759 RID: 5977
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Rotate_Rotate_0;

		// Token: 0x0400175A RID: 5978
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Rotate_Rotate_0;

		// Token: 0x0400175B RID: 5979
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Rotate_0;

		// Token: 0x0400175C RID: 5980
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400175D RID: 5981
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400175E RID: 5982
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400175F RID: 5983
		private static readonly IntPtr NativeMethodInfoPtr_ToQuaternion_Internal_Quaternion_0;

		// Token: 0x04001760 RID: 5984
		[FieldOffset(0)]
		public Angle m_Angle;

		// Token: 0x04001761 RID: 5985
		[FieldOffset(8)]
		public Vector3 m_Axis;

		// Token: 0x04001762 RID: 5986
		[FieldOffset(20)]
		[MarshalAs(4)]
		public bool m_IsNone;
	}
}
