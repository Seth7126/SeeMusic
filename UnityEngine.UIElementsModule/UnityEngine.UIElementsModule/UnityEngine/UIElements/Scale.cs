using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000278 RID: 632
	[StructLayout(2)]
	public struct Scale
	{
		// Token: 0x06002201 RID: 8705 RVA: 0x000A04B0 File Offset: 0x0009E6B0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 659974, RefRangeEnd = 659977, XrefRangeStart = 659974, XrefRangeEnd = 659974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Scale(Vector3 scale)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scale;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scale.NativeMethodInfoPtr__ctor_Public_Void_Vector3_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002202 RID: 8706 RVA: 0x000A04F8 File Offset: 0x0009E6F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659977, XrefRangeEnd = 659979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Scale Initial()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scale.NativeMethodInfoPtr_Initial_Internal_Static_Scale_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002203 RID: 8707 RVA: 0x000A053C File Offset: 0x0009E73C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 659981, RefRangeEnd = 659982, XrefRangeStart = 659979, XrefRangeEnd = 659981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Scale None()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scale.NativeMethodInfoPtr_None_Public_Static_Scale_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x06002204 RID: 8708 RVA: 0x000A0580 File Offset: 0x0009E780
		// (set) Token: 0x0600220D RID: 8717 RVA: 0x000A08F2 File Offset: 0x0009EAF2
		public unsafe Vector3 value
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scale.NativeMethodInfoPtr_get_value_Public_get_Vector3_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Scale = new Vector3(value.x, value.y, 1f);
			}
		}

		// Token: 0x06002205 RID: 8709 RVA: 0x000A05C4 File Offset: 0x0009E7C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 659982, RefRangeEnd = 659983, XrefRangeStart = 659982, XrefRangeEnd = 659982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(Scale lhs, Scale rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scale.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Scale_Scale_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002206 RID: 8710 RVA: 0x000A062C File Offset: 0x0009E82C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 659983, RefRangeEnd = 659985, XrefRangeStart = 659983, XrefRangeEnd = 659983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(Scale lhs, Scale rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scale.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Scale_Scale_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002207 RID: 8711 RVA: 0x000A0694 File Offset: 0x0009E894
		[CallerCount(0)]
		public unsafe bool Equals(Scale other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scale.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Scale_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002208 RID: 8712 RVA: 0x000A06E8 File Offset: 0x0009E8E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659985, XrefRangeEnd = 659988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scale.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002209 RID: 8713 RVA: 0x000A0740 File Offset: 0x0009E940
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659988, XrefRangeEnd = 659991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scale.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600220A RID: 8714 RVA: 0x000A0784 File Offset: 0x0009E984
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659991, XrefRangeEnd = 659992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scale.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600220B RID: 8715 RVA: 0x000A07C0 File Offset: 0x0009E9C0
		// Note: this type is marked as 'beforefieldinit'.
		static Scale()
		{
			Il2CppClassPointerStore<Scale>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "Scale");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Scale>.NativeClassPtr);
			Scale.NativeFieldInfoPtr_m_Scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Scale>.NativeClassPtr, "m_Scale");
			Scale.NativeFieldInfoPtr_m_IsNone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Scale>.NativeClassPtr, "m_IsNone");
			Scale.NativeMethodInfoPtr__ctor_Public_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scale>.NativeClassPtr, 100667249);
			Scale.NativeMethodInfoPtr_Initial_Internal_Static_Scale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scale>.NativeClassPtr, 100667250);
			Scale.NativeMethodInfoPtr_None_Public_Static_Scale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scale>.NativeClassPtr, 100667251);
			Scale.NativeMethodInfoPtr_get_value_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scale>.NativeClassPtr, 100667252);
			Scale.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Scale_Scale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scale>.NativeClassPtr, 100667253);
			Scale.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Scale_Scale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scale>.NativeClassPtr, 100667254);
			Scale.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Scale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scale>.NativeClassPtr, 100667255);
			Scale.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scale>.NativeClassPtr, 100667256);
			Scale.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scale>.NativeClassPtr, 100667257);
			Scale.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scale>.NativeClassPtr, 100667258);
		}

		// Token: 0x0600220C RID: 8716 RVA: 0x000A08E0 File Offset: 0x0009EAE0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Scale>.NativeClassPtr, ref this));
		}

		// Token: 0x0600220E RID: 8718 RVA: 0x000A0910 File Offset: 0x0009EB10
		public bool IsNone()
		{
			return this.m_IsNone;
		}

		// Token: 0x04001763 RID: 5987
		private static readonly IntPtr NativeFieldInfoPtr_m_Scale;

		// Token: 0x04001764 RID: 5988
		private static readonly IntPtr NativeFieldInfoPtr_m_IsNone;

		// Token: 0x04001765 RID: 5989
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Vector3_0;

		// Token: 0x04001766 RID: 5990
		private static readonly IntPtr NativeMethodInfoPtr_Initial_Internal_Static_Scale_0;

		// Token: 0x04001767 RID: 5991
		private static readonly IntPtr NativeMethodInfoPtr_None_Public_Static_Scale_0;

		// Token: 0x04001768 RID: 5992
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_get_Vector3_0;

		// Token: 0x04001769 RID: 5993
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Scale_Scale_0;

		// Token: 0x0400176A RID: 5994
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Scale_Scale_0;

		// Token: 0x0400176B RID: 5995
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Scale_0;

		// Token: 0x0400176C RID: 5996
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400176D RID: 5997
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400176E RID: 5998
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400176F RID: 5999
		[FieldOffset(0)]
		public Vector3 m_Scale;

		// Token: 0x04001770 RID: 6000
		[FieldOffset(12)]
		[MarshalAs(4)]
		public bool m_IsNone;
	}
}
