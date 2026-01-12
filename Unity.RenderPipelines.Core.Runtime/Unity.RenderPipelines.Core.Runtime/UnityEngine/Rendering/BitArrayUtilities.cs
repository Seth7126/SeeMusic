using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x0200013E RID: 318
	public static class BitArrayUtilities : Object
	{
		// Token: 0x06000F6B RID: 3947 RVA: 0x0004AFF0 File Offset: 0x000491F0
		[CallerCount(0)]
		public unsafe static bool Get8(uint index, byte data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArrayUtilities.NativeMethodInfoPtr_Get8_Public_Static_Boolean_UInt32_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x0004B058 File Offset: 0x00049258
		[CallerCount(0)]
		public unsafe static bool Get16(uint index, ushort data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArrayUtilities.NativeMethodInfoPtr_Get16_Public_Static_Boolean_UInt32_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x0004B0C0 File Offset: 0x000492C0
		[CallerCount(0)]
		public unsafe static bool Get32(uint index, uint data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArrayUtilities.NativeMethodInfoPtr_Get32_Public_Static_Boolean_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x0004B128 File Offset: 0x00049328
		[CallerCount(0)]
		public unsafe static bool Get64(uint index, ulong data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArrayUtilities.NativeMethodInfoPtr_Get64_Public_Static_Boolean_UInt32_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x0004B190 File Offset: 0x00049390
		[CallerCount(0)]
		public unsafe static bool Get128(uint index, ulong data1, ulong data2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArrayUtilities.NativeMethodInfoPtr_Get128_Public_Static_Boolean_UInt32_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x0004B20C File Offset: 0x0004940C
		[CallerCount(0)]
		public unsafe static bool Get256(uint index, ulong data1, ulong data2, ulong data3, ulong data4)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data3;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArrayUtilities.NativeMethodInfoPtr_Get256_Public_Static_Boolean_UInt32_UInt64_UInt64_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F71 RID: 3953 RVA: 0x0004B2AC File Offset: 0x000494AC
		[CallerCount(0)]
		public unsafe static void Set8(uint index, ref byte data, bool value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &data;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArrayUtilities.NativeMethodInfoPtr_Set8_Public_Static_Void_UInt32_byref_Byte_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x0004B318 File Offset: 0x00049518
		[CallerCount(0)]
		public unsafe static void Set16(uint index, ref ushort data, bool value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &data;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArrayUtilities.NativeMethodInfoPtr_Set16_Public_Static_Void_UInt32_byref_UInt16_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x0004B384 File Offset: 0x00049584
		[CallerCount(0)]
		public unsafe static void Set32(uint index, ref uint data, bool value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &data;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArrayUtilities.NativeMethodInfoPtr_Set32_Public_Static_Void_UInt32_byref_UInt32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x0004B3F0 File Offset: 0x000495F0
		[CallerCount(0)]
		public unsafe static void Set64(uint index, ref ulong data, bool value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &data;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArrayUtilities.NativeMethodInfoPtr_Set64_Public_Static_Void_UInt32_byref_UInt64_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x0004B45C File Offset: 0x0004965C
		[CallerCount(0)]
		public unsafe static void Set128(uint index, ref ulong data1, ref ulong data2, bool value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &data1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &data2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArrayUtilities.NativeMethodInfoPtr_Set128_Public_Static_Void_UInt32_byref_UInt64_byref_UInt64_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x0004B4DC File Offset: 0x000496DC
		[CallerCount(0)]
		public unsafe static void Set256(uint index, ref ulong data1, ref ulong data2, ref ulong data3, ref ulong data4, bool value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &data1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &data2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &data3;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &data4;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArrayUtilities.NativeMethodInfoPtr_Set256_Public_Static_Void_UInt32_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x0004B584 File Offset: 0x00049784
		// Note: this type is marked as 'beforefieldinit'.
		static BitArrayUtilities()
		{
			Il2CppClassPointerStore<BitArrayUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "BitArrayUtilities");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BitArrayUtilities>.NativeClassPtr);
			BitArrayUtilities.NativeMethodInfoPtr_Get8_Public_Static_Boolean_UInt32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArrayUtilities>.NativeClassPtr, 100664931);
			BitArrayUtilities.NativeMethodInfoPtr_Get16_Public_Static_Boolean_UInt32_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArrayUtilities>.NativeClassPtr, 100664932);
			BitArrayUtilities.NativeMethodInfoPtr_Get32_Public_Static_Boolean_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArrayUtilities>.NativeClassPtr, 100664933);
			BitArrayUtilities.NativeMethodInfoPtr_Get64_Public_Static_Boolean_UInt32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArrayUtilities>.NativeClassPtr, 100664934);
			BitArrayUtilities.NativeMethodInfoPtr_Get128_Public_Static_Boolean_UInt32_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArrayUtilities>.NativeClassPtr, 100664935);
			BitArrayUtilities.NativeMethodInfoPtr_Get256_Public_Static_Boolean_UInt32_UInt64_UInt64_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArrayUtilities>.NativeClassPtr, 100664936);
			BitArrayUtilities.NativeMethodInfoPtr_Set8_Public_Static_Void_UInt32_byref_Byte_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArrayUtilities>.NativeClassPtr, 100664937);
			BitArrayUtilities.NativeMethodInfoPtr_Set16_Public_Static_Void_UInt32_byref_UInt16_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArrayUtilities>.NativeClassPtr, 100664938);
			BitArrayUtilities.NativeMethodInfoPtr_Set32_Public_Static_Void_UInt32_byref_UInt32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArrayUtilities>.NativeClassPtr, 100664939);
			BitArrayUtilities.NativeMethodInfoPtr_Set64_Public_Static_Void_UInt32_byref_UInt64_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArrayUtilities>.NativeClassPtr, 100664940);
			BitArrayUtilities.NativeMethodInfoPtr_Set128_Public_Static_Void_UInt32_byref_UInt64_byref_UInt64_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArrayUtilities>.NativeClassPtr, 100664941);
			BitArrayUtilities.NativeMethodInfoPtr_Set256_Public_Static_Void_UInt32_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArrayUtilities>.NativeClassPtr, 100664942);
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public BitArrayUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000B76 RID: 2934
		private static readonly IntPtr NativeMethodInfoPtr_Get8_Public_Static_Boolean_UInt32_Byte_0;

		// Token: 0x04000B77 RID: 2935
		private static readonly IntPtr NativeMethodInfoPtr_Get16_Public_Static_Boolean_UInt32_UInt16_0;

		// Token: 0x04000B78 RID: 2936
		private static readonly IntPtr NativeMethodInfoPtr_Get32_Public_Static_Boolean_UInt32_UInt32_0;

		// Token: 0x04000B79 RID: 2937
		private static readonly IntPtr NativeMethodInfoPtr_Get64_Public_Static_Boolean_UInt32_UInt64_0;

		// Token: 0x04000B7A RID: 2938
		private static readonly IntPtr NativeMethodInfoPtr_Get128_Public_Static_Boolean_UInt32_UInt64_UInt64_0;

		// Token: 0x04000B7B RID: 2939
		private static readonly IntPtr NativeMethodInfoPtr_Get256_Public_Static_Boolean_UInt32_UInt64_UInt64_UInt64_UInt64_0;

		// Token: 0x04000B7C RID: 2940
		private static readonly IntPtr NativeMethodInfoPtr_Set8_Public_Static_Void_UInt32_byref_Byte_Boolean_0;

		// Token: 0x04000B7D RID: 2941
		private static readonly IntPtr NativeMethodInfoPtr_Set16_Public_Static_Void_UInt32_byref_UInt16_Boolean_0;

		// Token: 0x04000B7E RID: 2942
		private static readonly IntPtr NativeMethodInfoPtr_Set32_Public_Static_Void_UInt32_byref_UInt32_Boolean_0;

		// Token: 0x04000B7F RID: 2943
		private static readonly IntPtr NativeMethodInfoPtr_Set64_Public_Static_Void_UInt32_byref_UInt64_Boolean_0;

		// Token: 0x04000B80 RID: 2944
		private static readonly IntPtr NativeMethodInfoPtr_Set128_Public_Static_Void_UInt32_byref_UInt64_byref_UInt64_Boolean_0;

		// Token: 0x04000B81 RID: 2945
		private static readonly IntPtr NativeMethodInfoPtr_Set256_Public_Static_Void_UInt32_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_Boolean_0;
	}
}
