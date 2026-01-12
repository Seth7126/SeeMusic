using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal.LibTessDotNet
{
	// Token: 0x0200018D RID: 397
	[StructLayout(2)]
	public struct Vec3
	{
		// Token: 0x170008B0 RID: 2224
		public unsafe float this[int index]
		{
			[CallerCount(0)]
			get
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vec3.NativeMethodInfoPtr_get_Item_Public_get_Single_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 740538, RefRangeEnd = 740542, XrefRangeStart = 740538, XrefRangeEnd = 740538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vec3.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600184B RID: 6219 RVA: 0x0006A2E4 File Offset: 0x000684E4
		[CallerCount(0)]
		public unsafe static void Sub(ref Vec3 lhs, ref Vec3 rhs, out Vec3 result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rhs;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vec3.NativeMethodInfoPtr_Sub_Public_Static_Void_byref_Vec3_byref_Vec3_byref_Vec3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x0006A354 File Offset: 0x00068554
		[CallerCount(0)]
		public unsafe static void Neg(ref Vec3 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vec3.NativeMethodInfoPtr_Neg_Public_Static_Void_byref_Vec3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x0006A39C File Offset: 0x0006859C
		[CallerCount(0)]
		public unsafe static void Dot(ref Vec3 u, ref Vec3 v, out float dot)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &u;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &v;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dot;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vec3.NativeMethodInfoPtr_Dot_Public_Static_Void_byref_Vec3_byref_Vec3_byref_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600184E RID: 6222 RVA: 0x0006A40C File Offset: 0x0006860C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740542, XrefRangeEnd = 740547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Normalize(ref Vec3 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vec3.NativeMethodInfoPtr_Normalize_Public_Static_Void_byref_Vec3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x0006A454 File Offset: 0x00068654
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 740555, RefRangeEnd = 740557, XrefRangeStart = 740547, XrefRangeEnd = 740555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int LongAxis(ref Vec3 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vec3.NativeMethodInfoPtr_LongAxis_Public_Static_Int32_byref_Vec3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001850 RID: 6224 RVA: 0x0006A4A8 File Offset: 0x000686A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740557, XrefRangeEnd = 740567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Vec3.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001851 RID: 6225 RVA: 0x0006A4E4 File Offset: 0x000686E4
		// Note: this type is marked as 'beforefieldinit'.
		static Vec3()
		{
			Il2CppClassPointerStore<Vec3>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.LibTessDotNet", "Vec3");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Vec3>.NativeClassPtr);
			Vec3.NativeFieldInfoPtr_Zero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vec3>.NativeClassPtr, "Zero");
			Vec3.NativeFieldInfoPtr_X = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vec3>.NativeClassPtr, "X");
			Vec3.NativeFieldInfoPtr_Y = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vec3>.NativeClassPtr, "Y");
			Vec3.NativeFieldInfoPtr_Z = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Vec3>.NativeClassPtr, "Z");
			Vec3.NativeMethodInfoPtr_get_Item_Public_get_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vec3>.NativeClassPtr, 100665436);
			Vec3.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vec3>.NativeClassPtr, 100665437);
			Vec3.NativeMethodInfoPtr_Sub_Public_Static_Void_byref_Vec3_byref_Vec3_byref_Vec3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vec3>.NativeClassPtr, 100665438);
			Vec3.NativeMethodInfoPtr_Neg_Public_Static_Void_byref_Vec3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vec3>.NativeClassPtr, 100665439);
			Vec3.NativeMethodInfoPtr_Dot_Public_Static_Void_byref_Vec3_byref_Vec3_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vec3>.NativeClassPtr, 100665440);
			Vec3.NativeMethodInfoPtr_Normalize_Public_Static_Void_byref_Vec3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vec3>.NativeClassPtr, 100665441);
			Vec3.NativeMethodInfoPtr_LongAxis_Public_Static_Int32_byref_Vec3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vec3>.NativeClassPtr, 100665442);
			Vec3.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Vec3>.NativeClassPtr, 100665443);
		}

		// Token: 0x06001852 RID: 6226 RVA: 0x0006A604 File Offset: 0x00068804
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Vec3>.NativeClassPtr, ref this));
		}

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06001853 RID: 6227 RVA: 0x0006A618 File Offset: 0x00068818
		// (set) Token: 0x06001854 RID: 6228 RVA: 0x0006A636 File Offset: 0x00068836
		public unsafe static Vec3 Zero
		{
			get
			{
				Vec3 vec;
				IL2CPP.il2cpp_field_static_get_value(Vec3.NativeFieldInfoPtr_Zero, (void*)(&vec));
				return vec;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Vec3.NativeFieldInfoPtr_Zero, (void*)(&value));
			}
		}

		// Token: 0x0400114D RID: 4429
		private static readonly IntPtr NativeFieldInfoPtr_Zero;

		// Token: 0x0400114E RID: 4430
		private static readonly IntPtr NativeFieldInfoPtr_X;

		// Token: 0x0400114F RID: 4431
		private static readonly IntPtr NativeFieldInfoPtr_Y;

		// Token: 0x04001150 RID: 4432
		private static readonly IntPtr NativeFieldInfoPtr_Z;

		// Token: 0x04001151 RID: 4433
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Single_Int32_0;

		// Token: 0x04001152 RID: 4434
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_Single_0;

		// Token: 0x04001153 RID: 4435
		private static readonly IntPtr NativeMethodInfoPtr_Sub_Public_Static_Void_byref_Vec3_byref_Vec3_byref_Vec3_0;

		// Token: 0x04001154 RID: 4436
		private static readonly IntPtr NativeMethodInfoPtr_Neg_Public_Static_Void_byref_Vec3_0;

		// Token: 0x04001155 RID: 4437
		private static readonly IntPtr NativeMethodInfoPtr_Dot_Public_Static_Void_byref_Vec3_byref_Vec3_byref_Single_0;

		// Token: 0x04001156 RID: 4438
		private static readonly IntPtr NativeMethodInfoPtr_Normalize_Public_Static_Void_byref_Vec3_0;

		// Token: 0x04001157 RID: 4439
		private static readonly IntPtr NativeMethodInfoPtr_LongAxis_Public_Static_Int32_byref_Vec3_0;

		// Token: 0x04001158 RID: 4440
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04001159 RID: 4441
		[FieldOffset(0)]
		public float X;

		// Token: 0x0400115A RID: 4442
		[FieldOffset(4)]
		public float Y;

		// Token: 0x0400115B RID: 4443
		[FieldOffset(8)]
		public float Z;
	}
}
