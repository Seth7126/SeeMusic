using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Unity.Mathematics
{
	// Token: 0x0200000D RID: 13
	[DefaultMember("Item")]
	[Serializable]
	[StructLayout(2)]
	public struct float4
	{
		// Token: 0x060000AF RID: 175 RVA: 0x00006424 File Offset: 0x00004624
		[CallerCount(461)]
		[CachedScanResults(RefRangeStart = 625163, RefRangeEnd = 625624, XrefRangeStart = 625163, XrefRangeEnd = 625624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float4(float x, float y, float z, float w)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref w;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000064A4 File Offset: 0x000046A4
		[CallerCount(0)]
		public unsafe float4(float3 xyz, float w)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref xyz;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref w;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr__ctor_Public_Void_float3_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000064FC File Offset: 0x000046FC
		[CallerCount(0)]
		public unsafe static float4 operator *(float4 lhs, float4 rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_op_Multiply_Public_Static_float4_float4_float4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00006564 File Offset: 0x00004764
		[CallerCount(0)]
		public unsafe static float4 operator *(float4 lhs, float rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_op_Multiply_Public_Static_float4_float4_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000065CC File Offset: 0x000047CC
		[CallerCount(0)]
		public unsafe static float4 operator +(float4 lhs, float4 rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_op_Addition_Public_Static_float4_float4_float4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00006634 File Offset: 0x00004834
		[CallerCount(0)]
		public unsafe static float4 operator -(float4 lhs, float4 rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_op_Subtraction_Public_Static_float4_float4_float4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000669C File Offset: 0x0000489C
		[CallerCount(0)]
		public unsafe static float4 operator /(float4 lhs, float rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_op_Division_Public_Static_float4_float4_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00006704 File Offset: 0x00004904
		public unsafe float4 xyzx
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_get_xyzx_Public_get_float4_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00006748 File Offset: 0x00004948
		public unsafe float4 yzxy
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_get_yzxy_Public_get_float4_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x0000678C File Offset: 0x0000498C
		public unsafe float4 yzxz
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_get_yzxz_Public_get_float4_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x000067D0 File Offset: 0x000049D0
		public unsafe float4 zxyy
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_get_zxyy_Public_get_float4_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00006814 File Offset: 0x00004A14
		public unsafe float4 zxyz
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_get_zxyz_Public_get_float4_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00006858 File Offset: 0x00004A58
		public unsafe float4 wwwx
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_get_wwwx_Public_get_float4_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000BC RID: 188 RVA: 0x0000689C File Offset: 0x00004A9C
		public unsafe float4 wwww
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_get_wwww_Public_get_float4_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000BD RID: 189 RVA: 0x000068E0 File Offset: 0x00004AE0
		public unsafe float3 xyz
		{
			[CallerCount(24)]
			[CachedScanResults(RefRangeStart = 1032791, RefRangeEnd = 1032815, XrefRangeStart = 1032791, XrefRangeEnd = 1032815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_get_xyz_Public_get_float3_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00006924 File Offset: 0x00004B24
		public unsafe float3 yxw
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_get_yxw_Public_get_float3_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00006968 File Offset: 0x00004B68
		public unsafe float3 zwx
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_get_zwx_Public_get_float3_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x000069AC File Offset: 0x00004BAC
		public unsafe float3 wzy
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_get_wzy_Public_get_float3_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000069F0 File Offset: 0x00004BF0
		[CallerCount(0)]
		public unsafe bool Equals(float4 rhs)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rhs;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_float4_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00006A44 File Offset: 0x00004C44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169660, XrefRangeEnd = 1169663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(global::Il2CppSystem.Object o)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00006A9C File Offset: 0x00004C9C
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00006AE0 File Offset: 0x00004CE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169663, XrefRangeEnd = 1169686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00006B1C File Offset: 0x00004D1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169686, XrefRangeEnd = 1169714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(string format, IFormatProvider formatProvider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formatProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00006B88 File Offset: 0x00004D88
		[CallerCount(86)]
		[CachedScanResults(RefRangeStart = 482797, RefRangeEnd = 482883, XrefRangeStart = 482797, XrefRangeEnd = 482883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator float4(Vector4 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_op_Implicit_Public_Static_float4_Vector4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00006BDC File Offset: 0x00004DDC
		[CallerCount(86)]
		[CachedScanResults(RefRangeStart = 482797, RefRangeEnd = 482883, XrefRangeStart = 482797, XrefRangeEnd = 482883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Vector4(float4 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(float4.NativeMethodInfoPtr_op_Implicit_Public_Static_Vector4_float4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00006C30 File Offset: 0x00004E30
		// Note: this type is marked as 'beforefieldinit'.
		static float4()
		{
			Il2CppClassPointerStore<float4>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Mathematics.dll", "Unity.Mathematics", "float4");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<float4>.NativeClassPtr);
			float4.NativeFieldInfoPtr_x = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<float4>.NativeClassPtr, "x");
			float4.NativeFieldInfoPtr_y = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<float4>.NativeClassPtr, "y");
			float4.NativeFieldInfoPtr_z = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<float4>.NativeClassPtr, "z");
			float4.NativeFieldInfoPtr_w = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<float4>.NativeClassPtr, "w");
			float4.NativeFieldInfoPtr_zero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<float4>.NativeClassPtr, "zero");
			float4.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663442);
			float4.NativeMethodInfoPtr__ctor_Public_Void_float3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663443);
			float4.NativeMethodInfoPtr_op_Multiply_Public_Static_float4_float4_float4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663444);
			float4.NativeMethodInfoPtr_op_Multiply_Public_Static_float4_float4_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663445);
			float4.NativeMethodInfoPtr_op_Addition_Public_Static_float4_float4_float4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663446);
			float4.NativeMethodInfoPtr_op_Subtraction_Public_Static_float4_float4_float4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663447);
			float4.NativeMethodInfoPtr_op_Division_Public_Static_float4_float4_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663448);
			float4.NativeMethodInfoPtr_get_xyzx_Public_get_float4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663449);
			float4.NativeMethodInfoPtr_get_yzxy_Public_get_float4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663450);
			float4.NativeMethodInfoPtr_get_yzxz_Public_get_float4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663451);
			float4.NativeMethodInfoPtr_get_zxyy_Public_get_float4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663452);
			float4.NativeMethodInfoPtr_get_zxyz_Public_get_float4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663453);
			float4.NativeMethodInfoPtr_get_wwwx_Public_get_float4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663454);
			float4.NativeMethodInfoPtr_get_wwww_Public_get_float4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663455);
			float4.NativeMethodInfoPtr_get_xyz_Public_get_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663456);
			float4.NativeMethodInfoPtr_get_yxw_Public_get_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663457);
			float4.NativeMethodInfoPtr_get_zwx_Public_get_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663458);
			float4.NativeMethodInfoPtr_get_wzy_Public_get_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663459);
			float4.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_float4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663460);
			float4.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663461);
			float4.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663462);
			float4.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663463);
			float4.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663464);
			float4.NativeMethodInfoPtr_op_Implicit_Public_Static_float4_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663465);
			float4.NativeMethodInfoPtr_op_Implicit_Public_Static_Vector4_float4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<float4>.NativeClassPtr, 100663466);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00006EB8 File Offset: 0x000050B8
		public global::Il2CppSystem.Object BoxIl2CppObject()
		{
			return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<float4>.NativeClassPtr, ref this));
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00006ECC File Offset: 0x000050CC
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00006EEA File Offset: 0x000050EA
		public unsafe static float4 zero
		{
			get
			{
				float4 @float;
				IL2CPP.il2cpp_field_static_get_value(float4.NativeFieldInfoPtr_zero, (void*)(&@float));
				return @float;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(float4.NativeFieldInfoPtr_zero, (void*)(&value));
			}
		}

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeFieldInfoPtr_x;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeFieldInfoPtr_y;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeFieldInfoPtr_z;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeFieldInfoPtr_w;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeFieldInfoPtr_zero;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_float3_Single_0;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeMethodInfoPtr_op_Multiply_Public_Static_float4_float4_float4_0;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeMethodInfoPtr_op_Multiply_Public_Static_float4_float4_Single_0;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeMethodInfoPtr_op_Addition_Public_Static_float4_float4_float4_0;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeMethodInfoPtr_op_Subtraction_Public_Static_float4_float4_float4_0;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeMethodInfoPtr_op_Division_Public_Static_float4_float4_Single_0;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeMethodInfoPtr_get_xyzx_Public_get_float4_0;

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeMethodInfoPtr_get_yzxy_Public_get_float4_0;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeMethodInfoPtr_get_yzxz_Public_get_float4_0;

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeMethodInfoPtr_get_zxyy_Public_get_float4_0;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeMethodInfoPtr_get_zxyz_Public_get_float4_0;

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeMethodInfoPtr_get_wwwx_Public_get_float4_0;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeMethodInfoPtr_get_wwww_Public_get_float4_0;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeMethodInfoPtr_get_xyz_Public_get_float3_0;

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeMethodInfoPtr_get_yxw_Public_get_float3_0;

		// Token: 0x040000C6 RID: 198
		private static readonly IntPtr NativeMethodInfoPtr_get_zwx_Public_get_float3_0;

		// Token: 0x040000C7 RID: 199
		private static readonly IntPtr NativeMethodInfoPtr_get_wzy_Public_get_float3_0;

		// Token: 0x040000C8 RID: 200
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_float4_0;

		// Token: 0x040000C9 RID: 201
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040000CA RID: 202
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040000CB RID: 203
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040000CC RID: 204
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0;

		// Token: 0x040000CD RID: 205
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_float4_Vector4_0;

		// Token: 0x040000CE RID: 206
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Vector4_float4_0;

		// Token: 0x040000CF RID: 207
		[FieldOffset(0)]
		public float x;

		// Token: 0x040000D0 RID: 208
		[FieldOffset(4)]
		public float y;

		// Token: 0x040000D1 RID: 209
		[FieldOffset(8)]
		public float z;

		// Token: 0x040000D2 RID: 210
		[FieldOffset(12)]
		public float w;

		// Token: 0x0200000E RID: 14
		public sealed class DebuggerProxy : global::Il2CppSystem.Object
		{
			// Token: 0x060000CC RID: 204 RVA: 0x00006EFA File Offset: 0x000050FA
			// Note: this type is marked as 'beforefieldinit'.
			static DebuggerProxy()
			{
				Il2CppClassPointerStore<float4.DebuggerProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<float4>.NativeClassPtr, "DebuggerProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<float4.DebuggerProxy>.NativeClassPtr);
			}

			// Token: 0x060000CD RID: 205 RVA: 0x00004C5C File Offset: 0x00002E5C
			public DebuggerProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}
	}
}
