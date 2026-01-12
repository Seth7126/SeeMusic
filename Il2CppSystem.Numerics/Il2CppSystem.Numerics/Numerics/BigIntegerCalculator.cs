using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Numerics
{
	// Token: 0x02000008 RID: 8
	public static class BigIntegerCalculator : Object
	{
		// Token: 0x06000084 RID: 132 RVA: 0x000057AC File Offset: 0x000039AC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1152449, RefRangeEnd = 1152454, XrefRangeStart = 1152445, XrefRangeEnd = 1152449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<uint> Add(Il2CppStructArray<uint> left, uint right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigIntegerCalculator.NativeMethodInfoPtr_Add_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr3) : null;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00005820 File Offset: 0x00003A20
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1152463, RefRangeEnd = 1152469, XrefRangeStart = 1152454, XrefRangeEnd = 1152463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<uint> Add(Il2CppStructArray<uint> left, Il2CppStructArray<uint> right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigIntegerCalculator.NativeMethodInfoPtr_Add_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr3) : null;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00005898 File Offset: 0x00003A98
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1152469, RefRangeEnd = 1152476, XrefRangeStart = 1152469, XrefRangeEnd = 1152469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Add(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightLength;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bits);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitsLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigIntegerCalculator.NativeMethodInfoPtr_Add_Private_Static_Void_ptr_UInt32_Int32_ptr_UInt32_Int32_ptr_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000594C File Offset: 0x00003B4C
		[CallerCount(0)]
		public unsafe static void AddSelf(uint* left, int leftLength, uint* right, int rightLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigIntegerCalculator.NativeMethodInfoPtr_AddSelf_Private_Static_Void_ptr_UInt32_Int32_ptr_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000059D4 File Offset: 0x00003BD4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1152480, RefRangeEnd = 1152486, XrefRangeStart = 1152476, XrefRangeEnd = 1152480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<uint> Subtract(Il2CppStructArray<uint> left, uint right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigIntegerCalculator.NativeMethodInfoPtr_Subtract_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr3) : null;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00005A48 File Offset: 0x00003C48
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1152492, RefRangeEnd = 1152498, XrefRangeStart = 1152486, XrefRangeEnd = 1152492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<uint> Subtract(Il2CppStructArray<uint> left, Il2CppStructArray<uint> right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigIntegerCalculator.NativeMethodInfoPtr_Subtract_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr3) : null;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00005AC0 File Offset: 0x00003CC0
		[CallerCount(0)]
		public unsafe static void Subtract(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightLength;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bits);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitsLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigIntegerCalculator.NativeMethodInfoPtr_Subtract_Private_Static_Void_ptr_UInt32_Int32_ptr_UInt32_Int32_ptr_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00005B74 File Offset: 0x00003D74
		[CallerCount(0)]
		public unsafe static int Compare(Il2CppStructArray<uint> left, Il2CppStructArray<uint> right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigIntegerCalculator.NativeMethodInfoPtr_Compare_Public_Static_Int32_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00005BE4 File Offset: 0x00003DE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1152498, XrefRangeEnd = 1152501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<uint> Divide(Il2CppStructArray<uint> left, uint right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigIntegerCalculator.NativeMethodInfoPtr_Divide_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr3) : null;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00005C58 File Offset: 0x00003E58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1152501, XrefRangeEnd = 1152512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<uint> Divide(Il2CppStructArray<uint> left, Il2CppStructArray<uint> right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigIntegerCalculator.NativeMethodInfoPtr_Divide_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr3) : null;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00005CD0 File Offset: 0x00003ED0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1152529, RefRangeEnd = 1152531, XrefRangeStart = 1152512, XrefRangeEnd = 1152529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Divide(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightLength;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bits);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitsLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigIntegerCalculator.NativeMethodInfoPtr_Divide_Private_Static_Void_ptr_UInt32_Int32_ptr_UInt32_Int32_ptr_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00005D84 File Offset: 0x00003F84
		[CallerCount(0)]
		public unsafe static uint AddDivisor(uint* left, int leftLength, uint* right, int rightLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigIntegerCalculator.NativeMethodInfoPtr_AddDivisor_Private_Static_UInt32_ptr_UInt32_Int32_ptr_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00005E1C File Offset: 0x0000401C
		[CallerCount(0)]
		public unsafe static uint SubtractDivisor(uint* left, int leftLength, uint* right, int rightLength, ulong q)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightLength;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref q;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigIntegerCalculator.NativeMethodInfoPtr_SubtractDivisor_Private_Static_UInt32_ptr_UInt32_Int32_ptr_UInt32_Int32_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00005EC8 File Offset: 0x000040C8
		[CallerCount(0)]
		public unsafe static bool DivideGuessTooBig(ulong q, ulong valHi, uint valLo, uint divHi, uint divLo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref q;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valHi;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valLo;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref divHi;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref divLo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigIntegerCalculator.NativeMethodInfoPtr_DivideGuessTooBig_Private_Static_Boolean_UInt64_UInt64_UInt32_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00005F68 File Offset: 0x00004168
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1152531, XrefRangeEnd = 1152535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<uint> CreateCopy(Il2CppStructArray<uint> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigIntegerCalculator.NativeMethodInfoPtr_CreateCopy_Private_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr3) : null;
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00005FC8 File Offset: 0x000041C8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1152535, RefRangeEnd = 1152538, XrefRangeStart = 1152535, XrefRangeEnd = 1152535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int LeadingZeros(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigIntegerCalculator.NativeMethodInfoPtr_LeadingZeros_Private_Static_Int32_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000601C File Offset: 0x0000421C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1152538, XrefRangeEnd = 1152547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<uint> Square(Il2CppStructArray<uint> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigIntegerCalculator.NativeMethodInfoPtr_Square_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr3) : null;
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000607C File Offset: 0x0000427C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1152580, RefRangeEnd = 1152586, XrefRangeStart = 1152547, XrefRangeEnd = 1152580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Square(uint* value, int valueLength, uint* bits, int bitsLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bits);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitsLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigIntegerCalculator.NativeMethodInfoPtr_Square_Private_Static_Void_ptr_UInt32_Int32_ptr_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00006104 File Offset: 0x00004304
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1152586, XrefRangeEnd = 1152590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<uint> Multiply(Il2CppStructArray<uint> left, uint right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigIntegerCalculator.NativeMethodInfoPtr_Multiply_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr3) : null;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00006178 File Offset: 0x00004378
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1152600, RefRangeEnd = 1152601, XrefRangeStart = 1152590, XrefRangeEnd = 1152600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<uint> Multiply(Il2CppStructArray<uint> left, Il2CppStructArray<uint> right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigIntegerCalculator.NativeMethodInfoPtr_Multiply_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr3) : null;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x000061F0 File Offset: 0x000043F0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1152642, RefRangeEnd = 1152647, XrefRangeStart = 1152601, XrefRangeEnd = 1152642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Multiply(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightLength;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bits);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitsLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigIntegerCalculator.NativeMethodInfoPtr_Multiply_Private_Static_Void_ptr_UInt32_Int32_ptr_UInt32_Int32_ptr_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000062A4 File Offset: 0x000044A4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1152647, RefRangeEnd = 1152651, XrefRangeStart = 1152647, XrefRangeEnd = 1152647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SubtractCore(uint* left, int leftLength, uint* right, int rightLength, uint* core, int coreLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightLength;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(core);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref coreLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigIntegerCalculator.NativeMethodInfoPtr_SubtractCore_Private_Static_Void_ptr_UInt32_Int32_ptr_UInt32_Int32_ptr_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00006358 File Offset: 0x00004558
		// Note: this type is marked as 'beforefieldinit'.
		static BigIntegerCalculator()
		{
			Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Numerics.dll", "System.Numerics", "BigIntegerCalculator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr);
			BigIntegerCalculator.NativeFieldInfoPtr_ReducerThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, "ReducerThreshold");
			BigIntegerCalculator.NativeFieldInfoPtr_SquareThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, "SquareThreshold");
			BigIntegerCalculator.NativeFieldInfoPtr_AllocationThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, "AllocationThreshold");
			BigIntegerCalculator.NativeFieldInfoPtr_MultiplyThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, "MultiplyThreshold");
			BigIntegerCalculator.NativeMethodInfoPtr_Add_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, 100663404);
			BigIntegerCalculator.NativeMethodInfoPtr_Add_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, 100663405);
			BigIntegerCalculator.NativeMethodInfoPtr_Add_Private_Static_Void_ptr_UInt32_Int32_ptr_UInt32_Int32_ptr_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, 100663406);
			BigIntegerCalculator.NativeMethodInfoPtr_AddSelf_Private_Static_Void_ptr_UInt32_Int32_ptr_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, 100663407);
			BigIntegerCalculator.NativeMethodInfoPtr_Subtract_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, 100663408);
			BigIntegerCalculator.NativeMethodInfoPtr_Subtract_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, 100663409);
			BigIntegerCalculator.NativeMethodInfoPtr_Subtract_Private_Static_Void_ptr_UInt32_Int32_ptr_UInt32_Int32_ptr_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, 100663410);
			BigIntegerCalculator.NativeMethodInfoPtr_Compare_Public_Static_Int32_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, 100663411);
			BigIntegerCalculator.NativeMethodInfoPtr_Divide_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, 100663412);
			BigIntegerCalculator.NativeMethodInfoPtr_Divide_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, 100663413);
			BigIntegerCalculator.NativeMethodInfoPtr_Divide_Private_Static_Void_ptr_UInt32_Int32_ptr_UInt32_Int32_ptr_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, 100663414);
			BigIntegerCalculator.NativeMethodInfoPtr_AddDivisor_Private_Static_UInt32_ptr_UInt32_Int32_ptr_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, 100663415);
			BigIntegerCalculator.NativeMethodInfoPtr_SubtractDivisor_Private_Static_UInt32_ptr_UInt32_Int32_ptr_UInt32_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, 100663416);
			BigIntegerCalculator.NativeMethodInfoPtr_DivideGuessTooBig_Private_Static_Boolean_UInt64_UInt64_UInt32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, 100663417);
			BigIntegerCalculator.NativeMethodInfoPtr_CreateCopy_Private_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, 100663418);
			BigIntegerCalculator.NativeMethodInfoPtr_LeadingZeros_Private_Static_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, 100663419);
			BigIntegerCalculator.NativeMethodInfoPtr_Square_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, 100663420);
			BigIntegerCalculator.NativeMethodInfoPtr_Square_Private_Static_Void_ptr_UInt32_Int32_ptr_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, 100663421);
			BigIntegerCalculator.NativeMethodInfoPtr_Multiply_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, 100663422);
			BigIntegerCalculator.NativeMethodInfoPtr_Multiply_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, 100663423);
			BigIntegerCalculator.NativeMethodInfoPtr_Multiply_Private_Static_Void_ptr_UInt32_Int32_ptr_UInt32_Int32_ptr_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, 100663424);
			BigIntegerCalculator.NativeMethodInfoPtr_SubtractCore_Private_Static_Void_ptr_UInt32_Int32_ptr_UInt32_Int32_ptr_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigIntegerCalculator>.NativeClassPtr, 100663425);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000020F4 File Offset: 0x000002F4
		public BigIntegerCalculator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00006590 File Offset: 0x00004790
		// (set) Token: 0x0600009D RID: 157 RVA: 0x000065AE File Offset: 0x000047AE
		public unsafe static int ReducerThreshold
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(BigIntegerCalculator.NativeFieldInfoPtr_ReducerThreshold, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BigIntegerCalculator.NativeFieldInfoPtr_ReducerThreshold, (void*)(&value));
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600009E RID: 158 RVA: 0x000065C0 File Offset: 0x000047C0
		// (set) Token: 0x0600009F RID: 159 RVA: 0x000065DE File Offset: 0x000047DE
		public unsafe static int SquareThreshold
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(BigIntegerCalculator.NativeFieldInfoPtr_SquareThreshold, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BigIntegerCalculator.NativeFieldInfoPtr_SquareThreshold, (void*)(&value));
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x000065F0 File Offset: 0x000047F0
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x0000660E File Offset: 0x0000480E
		public unsafe static int AllocationThreshold
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(BigIntegerCalculator.NativeFieldInfoPtr_AllocationThreshold, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BigIntegerCalculator.NativeFieldInfoPtr_AllocationThreshold, (void*)(&value));
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00006620 File Offset: 0x00004820
		// (set) Token: 0x060000A3 RID: 163 RVA: 0x0000663E File Offset: 0x0000483E
		public unsafe static int MultiplyThreshold
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(BigIntegerCalculator.NativeFieldInfoPtr_MultiplyThreshold, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BigIntegerCalculator.NativeFieldInfoPtr_MultiplyThreshold, (void*)(&value));
			}
		}

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeFieldInfoPtr_ReducerThreshold;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeFieldInfoPtr_SquareThreshold;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeFieldInfoPtr_AllocationThreshold;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeFieldInfoPtr_MultiplyThreshold;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_UInt32_0;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeMethodInfoPtr_Add_Private_Static_Void_ptr_UInt32_Int32_ptr_UInt32_Int32_ptr_UInt32_Int32_0;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeMethodInfoPtr_AddSelf_Private_Static_Void_ptr_UInt32_Int32_ptr_UInt32_Int32_0;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeMethodInfoPtr_Subtract_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_UInt32_0;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeMethodInfoPtr_Subtract_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeMethodInfoPtr_Subtract_Private_Static_Void_ptr_UInt32_Int32_ptr_UInt32_Int32_ptr_UInt32_Int32_0;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Static_Int32_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_Divide_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_UInt32_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_Divide_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_Divide_Private_Static_Void_ptr_UInt32_Int32_ptr_UInt32_Int32_ptr_UInt32_Int32_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_AddDivisor_Private_Static_UInt32_ptr_UInt32_Int32_ptr_UInt32_Int32_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_SubtractDivisor_Private_Static_UInt32_ptr_UInt32_Int32_ptr_UInt32_Int32_UInt64_0;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeMethodInfoPtr_DivideGuessTooBig_Private_Static_Boolean_UInt64_UInt64_UInt32_UInt32_UInt32_0;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeMethodInfoPtr_CreateCopy_Private_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeMethodInfoPtr_LeadingZeros_Private_Static_Int32_UInt32_0;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeMethodInfoPtr_Square_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeMethodInfoPtr_Square_Private_Static_Void_ptr_UInt32_Int32_ptr_UInt32_Int32_0;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeMethodInfoPtr_Multiply_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_UInt32_0;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeMethodInfoPtr_Multiply_Public_Static_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeMethodInfoPtr_Multiply_Private_Static_Void_ptr_UInt32_Int32_ptr_UInt32_Int32_ptr_UInt32_Int32_0;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeMethodInfoPtr_SubtractCore_Private_Static_Void_ptr_UInt32_Int32_ptr_UInt32_Int32_ptr_UInt32_Int32_0;
	}
}
