using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000100 RID: 256
	[Serializable]
	[StructLayout(2)]
	public struct SphericalHarmonicsL1
	{
		// Token: 0x06000BEB RID: 3051 RVA: 0x00038AA0 File Offset: 0x00036CA0
		[CallerCount(0)]
		public unsafe static SphericalHarmonicsL1 operator +(SphericalHarmonicsL1 lhs, SphericalHarmonicsL1 rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL1.NativeMethodInfoPtr_op_Addition_Public_Static_SphericalHarmonicsL1_SphericalHarmonicsL1_SphericalHarmonicsL1_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x00038B08 File Offset: 0x00036D08
		[CallerCount(0)]
		public unsafe static SphericalHarmonicsL1 operator -(SphericalHarmonicsL1 lhs, SphericalHarmonicsL1 rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL1.NativeMethodInfoPtr_op_Subtraction_Public_Static_SphericalHarmonicsL1_SphericalHarmonicsL1_SphericalHarmonicsL1_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x00038B70 File Offset: 0x00036D70
		[CallerCount(0)]
		public unsafe static SphericalHarmonicsL1 operator *(SphericalHarmonicsL1 lhs, float rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL1.NativeMethodInfoPtr_op_Multiply_Public_Static_SphericalHarmonicsL1_SphericalHarmonicsL1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x00038BD8 File Offset: 0x00036DD8
		[CallerCount(0)]
		public unsafe static SphericalHarmonicsL1 operator /(SphericalHarmonicsL1 lhs, float rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL1.NativeMethodInfoPtr_op_Division_Public_Static_SphericalHarmonicsL1_SphericalHarmonicsL1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x00038C40 File Offset: 0x00036E40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 931271, RefRangeEnd = 931273, XrefRangeStart = 931271, XrefRangeEnd = 931271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(SphericalHarmonicsL1 lhs, SphericalHarmonicsL1 rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL1.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SphericalHarmonicsL1_SphericalHarmonicsL1_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x00038CA8 File Offset: 0x00036EA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931273, XrefRangeEnd = 931277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(SphericalHarmonicsL1 lhs, SphericalHarmonicsL1 rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL1.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_SphericalHarmonicsL1_SphericalHarmonicsL1_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x00038D10 File Offset: 0x00036F10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931277, XrefRangeEnd = 931283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL1.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x00038D68 File Offset: 0x00036F68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931283, XrefRangeEnd = 931295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL1.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x00038DAC File Offset: 0x00036FAC
		// Note: this type is marked as 'beforefieldinit'.
		static SphericalHarmonicsL1()
		{
			Il2CppClassPointerStore<SphericalHarmonicsL1>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "SphericalHarmonicsL1");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SphericalHarmonicsL1>.NativeClassPtr);
			SphericalHarmonicsL1.NativeFieldInfoPtr_shAr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL1>.NativeClassPtr, "shAr");
			SphericalHarmonicsL1.NativeFieldInfoPtr_shAg = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL1>.NativeClassPtr, "shAg");
			SphericalHarmonicsL1.NativeFieldInfoPtr_shAb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL1>.NativeClassPtr, "shAb");
			SphericalHarmonicsL1.NativeFieldInfoPtr_zero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SphericalHarmonicsL1>.NativeClassPtr, "zero");
			SphericalHarmonicsL1.NativeMethodInfoPtr_op_Addition_Public_Static_SphericalHarmonicsL1_SphericalHarmonicsL1_SphericalHarmonicsL1_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL1>.NativeClassPtr, 100664516);
			SphericalHarmonicsL1.NativeMethodInfoPtr_op_Subtraction_Public_Static_SphericalHarmonicsL1_SphericalHarmonicsL1_SphericalHarmonicsL1_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL1>.NativeClassPtr, 100664517);
			SphericalHarmonicsL1.NativeMethodInfoPtr_op_Multiply_Public_Static_SphericalHarmonicsL1_SphericalHarmonicsL1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL1>.NativeClassPtr, 100664518);
			SphericalHarmonicsL1.NativeMethodInfoPtr_op_Division_Public_Static_SphericalHarmonicsL1_SphericalHarmonicsL1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL1>.NativeClassPtr, 100664519);
			SphericalHarmonicsL1.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SphericalHarmonicsL1_SphericalHarmonicsL1_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL1>.NativeClassPtr, 100664520);
			SphericalHarmonicsL1.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_SphericalHarmonicsL1_SphericalHarmonicsL1_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL1>.NativeClassPtr, 100664521);
			SphericalHarmonicsL1.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL1>.NativeClassPtr, 100664522);
			SphericalHarmonicsL1.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL1>.NativeClassPtr, 100664523);
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x00038ECC File Offset: 0x000370CC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SphericalHarmonicsL1>.NativeClassPtr, ref this));
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x00038EE0 File Offset: 0x000370E0
		// (set) Token: 0x06000BF6 RID: 3062 RVA: 0x00038EFE File Offset: 0x000370FE
		public unsafe static SphericalHarmonicsL1 zero
		{
			get
			{
				SphericalHarmonicsL1 sphericalHarmonicsL;
				IL2CPP.il2cpp_field_static_get_value(SphericalHarmonicsL1.NativeFieldInfoPtr_zero, (void*)(&sphericalHarmonicsL));
				return sphericalHarmonicsL;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SphericalHarmonicsL1.NativeFieldInfoPtr_zero, (void*)(&value));
			}
		}

		// Token: 0x0400089B RID: 2203
		private static readonly IntPtr NativeFieldInfoPtr_shAr;

		// Token: 0x0400089C RID: 2204
		private static readonly IntPtr NativeFieldInfoPtr_shAg;

		// Token: 0x0400089D RID: 2205
		private static readonly IntPtr NativeFieldInfoPtr_shAb;

		// Token: 0x0400089E RID: 2206
		private static readonly IntPtr NativeFieldInfoPtr_zero;

		// Token: 0x0400089F RID: 2207
		private static readonly IntPtr NativeMethodInfoPtr_op_Addition_Public_Static_SphericalHarmonicsL1_SphericalHarmonicsL1_SphericalHarmonicsL1_0;

		// Token: 0x040008A0 RID: 2208
		private static readonly IntPtr NativeMethodInfoPtr_op_Subtraction_Public_Static_SphericalHarmonicsL1_SphericalHarmonicsL1_SphericalHarmonicsL1_0;

		// Token: 0x040008A1 RID: 2209
		private static readonly IntPtr NativeMethodInfoPtr_op_Multiply_Public_Static_SphericalHarmonicsL1_SphericalHarmonicsL1_Single_0;

		// Token: 0x040008A2 RID: 2210
		private static readonly IntPtr NativeMethodInfoPtr_op_Division_Public_Static_SphericalHarmonicsL1_SphericalHarmonicsL1_Single_0;

		// Token: 0x040008A3 RID: 2211
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SphericalHarmonicsL1_SphericalHarmonicsL1_0;

		// Token: 0x040008A4 RID: 2212
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_SphericalHarmonicsL1_SphericalHarmonicsL1_0;

		// Token: 0x040008A5 RID: 2213
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040008A6 RID: 2214
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040008A7 RID: 2215
		[FieldOffset(0)]
		public Vector4 shAr;

		// Token: 0x040008A8 RID: 2216
		[FieldOffset(16)]
		public Vector4 shAg;

		// Token: 0x040008A9 RID: 2217
		[FieldOffset(32)]
		public Vector4 shAb;
	}
}
