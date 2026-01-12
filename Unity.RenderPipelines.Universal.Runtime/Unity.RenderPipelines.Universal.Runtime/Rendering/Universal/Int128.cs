using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000011 RID: 17
	[StructLayout(2)]
	public struct Int128
	{
		// Token: 0x060000BF RID: 191 RVA: 0x00005518 File Offset: 0x00003718
		[CallerCount(0)]
		public unsafe Int128(long _lo)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref _lo;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Int128.NativeMethodInfoPtr__ctor_Public_Void_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00005560 File Offset: 0x00003760
		[CallerCount(0)]
		public unsafe Int128(long _hi, ulong _lo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref _hi;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _lo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Int128.NativeMethodInfoPtr__ctor_Public_Void_Int64_UInt64_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000055B8 File Offset: 0x000037B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 720306, RefRangeEnd = 720307, XrefRangeStart = 720306, XrefRangeEnd = 720307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Int128(Int128 val)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Int128.NativeMethodInfoPtr__ctor_Public_Void_Int128_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00005600 File Offset: 0x00003800
		[CallerCount(0)]
		public unsafe bool IsNegative()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Int128.NativeMethodInfoPtr_IsNegative_Public_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00005644 File Offset: 0x00003844
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720389, XrefRangeEnd = 720394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(Int128 val1, Int128 val2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Int128.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Int128_Int128_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x000056AC File Offset: 0x000038AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720394, XrefRangeEnd = 720399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(Int128 val1, Int128 val2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Int128.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Int128_Int128_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00005714 File Offset: 0x00003914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720399, XrefRangeEnd = 720402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Int128.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000576C File Offset: 0x0000396C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720402, XrefRangeEnd = 720404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Int128.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000057B0 File Offset: 0x000039B0
		[CallerCount(0)]
		public unsafe static bool operator >(Int128 val1, Int128 val2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Int128.NativeMethodInfoPtr_op_GreaterThan_Public_Static_Boolean_Int128_Int128_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00005818 File Offset: 0x00003A18
		[CallerCount(0)]
		public unsafe static bool operator <(Int128 val1, Int128 val2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Int128.NativeMethodInfoPtr_op_LessThan_Public_Static_Boolean_Int128_Int128_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00005880 File Offset: 0x00003A80
		[CallerCount(0)]
		public unsafe static Int128 operator +(Int128 lhs, Int128 rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Int128.NativeMethodInfoPtr_op_Addition_Public_Static_Int128_Int128_Int128_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000058E8 File Offset: 0x00003AE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720404, XrefRangeEnd = 720405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Int128 operator -(Int128 lhs, Int128 rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Int128.NativeMethodInfoPtr_op_Subtraction_Public_Static_Int128_Int128_Int128_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00005950 File Offset: 0x00003B50
		[CallerCount(0)]
		public unsafe static Int128 operator -(Int128 val)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Int128.NativeMethodInfoPtr_op_UnaryNegation_Public_Static_Int128_Int128_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000059A4 File Offset: 0x00003BA4
		[CallerCount(0)]
		public unsafe static explicit operator double(Int128 val)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Int128.NativeMethodInfoPtr_op_Explicit_Public_Static_Double_Int128_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000059F8 File Offset: 0x00003BF8
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 720406, RefRangeEnd = 720414, XrefRangeStart = 720405, XrefRangeEnd = 720406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Int128 Int128Mul(long lhs, long rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Int128.NativeMethodInfoPtr_Int128Mul_Public_Static_Int128_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00005A60 File Offset: 0x00003C60
		// Note: this type is marked as 'beforefieldinit'.
		static Int128()
		{
			Il2CppClassPointerStore<Int128>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "Int128");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Int128>.NativeClassPtr);
			Int128.NativeFieldInfoPtr_hi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Int128>.NativeClassPtr, "hi");
			Int128.NativeFieldInfoPtr_lo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Int128>.NativeClassPtr, "lo");
			Int128.NativeMethodInfoPtr__ctor_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Int128>.NativeClassPtr, 100663374);
			Int128.NativeMethodInfoPtr__ctor_Public_Void_Int64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Int128>.NativeClassPtr, 100663375);
			Int128.NativeMethodInfoPtr__ctor_Public_Void_Int128_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Int128>.NativeClassPtr, 100663376);
			Int128.NativeMethodInfoPtr_IsNegative_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Int128>.NativeClassPtr, 100663377);
			Int128.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Int128_Int128_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Int128>.NativeClassPtr, 100663378);
			Int128.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Int128_Int128_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Int128>.NativeClassPtr, 100663379);
			Int128.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Int128>.NativeClassPtr, 100663380);
			Int128.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Int128>.NativeClassPtr, 100663381);
			Int128.NativeMethodInfoPtr_op_GreaterThan_Public_Static_Boolean_Int128_Int128_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Int128>.NativeClassPtr, 100663382);
			Int128.NativeMethodInfoPtr_op_LessThan_Public_Static_Boolean_Int128_Int128_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Int128>.NativeClassPtr, 100663383);
			Int128.NativeMethodInfoPtr_op_Addition_Public_Static_Int128_Int128_Int128_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Int128>.NativeClassPtr, 100663384);
			Int128.NativeMethodInfoPtr_op_Subtraction_Public_Static_Int128_Int128_Int128_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Int128>.NativeClassPtr, 100663385);
			Int128.NativeMethodInfoPtr_op_UnaryNegation_Public_Static_Int128_Int128_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Int128>.NativeClassPtr, 100663386);
			Int128.NativeMethodInfoPtr_op_Explicit_Public_Static_Double_Int128_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Int128>.NativeClassPtr, 100663387);
			Int128.NativeMethodInfoPtr_Int128Mul_Public_Static_Int128_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Int128>.NativeClassPtr, 100663388);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00005BE4 File Offset: 0x00003DE4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Int128>.NativeClassPtr, ref this));
		}

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeFieldInfoPtr_hi;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeFieldInfoPtr_lo;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_0;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_UInt64_0;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int128_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_IsNegative_Public_Boolean_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Int128_Int128_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Int128_Int128_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeMethodInfoPtr_op_GreaterThan_Public_Static_Boolean_Int128_Int128_0;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeMethodInfoPtr_op_LessThan_Public_Static_Boolean_Int128_Int128_0;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeMethodInfoPtr_op_Addition_Public_Static_Int128_Int128_Int128_0;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeMethodInfoPtr_op_Subtraction_Public_Static_Int128_Int128_Int128_0;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeMethodInfoPtr_op_UnaryNegation_Public_Static_Int128_Int128_0;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Double_Int128_0;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeMethodInfoPtr_Int128Mul_Public_Static_Int128_Int64_Int64_0;

		// Token: 0x040000A0 RID: 160
		[FieldOffset(0)]
		public long hi;

		// Token: 0x040000A1 RID: 161
		[FieldOffset(8)]
		public ulong lo;
	}
}
