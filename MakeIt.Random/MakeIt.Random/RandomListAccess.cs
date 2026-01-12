using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace MakeIt.Random
{
	// Token: 0x0200006A RID: 106
	public static class RandomListAccess : Object
	{
		// Token: 0x060003FD RID: 1021 RVA: 0x0001BFD4 File Offset: 0x0001A1D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980642, RefRangeEnd = 980643, XrefRangeStart = 980642, XrefRangeEnd = 980642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumWeights(int elementCount, Il2CppStructArray<sbyte> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Il2CppStructArray_1_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0001C040 File Offset: 0x0001A240
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980643, RefRangeEnd = 980644, XrefRangeStart = 980643, XrefRangeEnd = 980643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumWeights(int elementCount, Il2CppStructArray<sbyte> weights, Il2CppStructArray<int> cumulativeWeightSums)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Il2CppStructArray_1_SByte_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0001C0C4 File Offset: 0x0001A2C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980644, RefRangeEnd = 980645, XrefRangeStart = 980644, XrefRangeEnd = 980644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumWeights(int elementCount, Func<int, sbyte> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Func_2_Int32_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0001C130 File Offset: 0x0001A330
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980645, RefRangeEnd = 980646, XrefRangeStart = 980645, XrefRangeEnd = 980645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint SumWeights(int elementCount, Il2CppStructArray<byte> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0001C19C File Offset: 0x0001A39C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980646, RefRangeEnd = 980647, XrefRangeStart = 980646, XrefRangeEnd = 980646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint SumWeights(int elementCount, Il2CppStructArray<byte> weights, Il2CppStructArray<uint> cumulativeWeightSums)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Il2CppStructArray_1_Byte_Il2CppStructArray_1_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0001C220 File Offset: 0x0001A420
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980647, RefRangeEnd = 980648, XrefRangeStart = 980647, XrefRangeEnd = 980647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint SumWeights(int elementCount, Func<int, byte> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Func_2_Int32_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0001C28C File Offset: 0x0001A48C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980648, RefRangeEnd = 980649, XrefRangeStart = 980648, XrefRangeEnd = 980648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumWeights(int elementCount, Il2CppStructArray<short> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Il2CppStructArray_1_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0001C2F8 File Offset: 0x0001A4F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980649, RefRangeEnd = 980650, XrefRangeStart = 980649, XrefRangeEnd = 980649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumWeights(int elementCount, Il2CppStructArray<short> weights, Il2CppStructArray<int> cumulativeWeightSums)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Il2CppStructArray_1_Int16_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0001C37C File Offset: 0x0001A57C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980650, RefRangeEnd = 980651, XrefRangeStart = 980650, XrefRangeEnd = 980650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumWeights(int elementCount, Func<int, short> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Func_2_Int32_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0001C3E8 File Offset: 0x0001A5E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980651, RefRangeEnd = 980652, XrefRangeStart = 980651, XrefRangeEnd = 980651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint SumWeights(int elementCount, Il2CppStructArray<ushort> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Il2CppStructArray_1_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0001C454 File Offset: 0x0001A654
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980652, RefRangeEnd = 980653, XrefRangeStart = 980652, XrefRangeEnd = 980652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint SumWeights(int elementCount, Il2CppStructArray<ushort> weights, Il2CppStructArray<uint> cumulativeWeightSums)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Il2CppStructArray_1_UInt16_Il2CppStructArray_1_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x0001C4D8 File Offset: 0x0001A6D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980653, RefRangeEnd = 980654, XrefRangeStart = 980653, XrefRangeEnd = 980653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint SumWeights(int elementCount, Func<int, ushort> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Func_2_Int32_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x0001C544 File Offset: 0x0001A744
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980654, RefRangeEnd = 980656, XrefRangeStart = 980654, XrefRangeEnd = 980654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumWeights(int elementCount, Il2CppStructArray<int> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x0001C5B0 File Offset: 0x0001A7B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980656, RefRangeEnd = 980658, XrefRangeStart = 980656, XrefRangeEnd = 980656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumWeights(int elementCount, Il2CppStructArray<int> weights, Il2CppStructArray<int> cumulativeWeightSums)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x0001C634 File Offset: 0x0001A834
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980658, RefRangeEnd = 980660, XrefRangeStart = 980658, XrefRangeEnd = 980658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumWeights(int elementCount, Func<int, int> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Func_2_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0001C6A0 File Offset: 0x0001A8A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980654, RefRangeEnd = 980656, XrefRangeStart = 980654, XrefRangeEnd = 980656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint SumWeights(int elementCount, Il2CppStructArray<uint> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Il2CppStructArray_1_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0001C70C File Offset: 0x0001A90C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980656, RefRangeEnd = 980658, XrefRangeStart = 980656, XrefRangeEnd = 980658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint SumWeights(int elementCount, Il2CppStructArray<uint> weights, Il2CppStructArray<uint> cumulativeWeightSums)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0001C790 File Offset: 0x0001A990
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980658, RefRangeEnd = 980660, XrefRangeStart = 980658, XrefRangeEnd = 980660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint SumWeights(int elementCount, Func<int, uint> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Func_2_Int32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0001C7FC File Offset: 0x0001A9FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980660, RefRangeEnd = 980662, XrefRangeStart = 980660, XrefRangeEnd = 980660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long SumWeights(int elementCount, Il2CppStructArray<long> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int64_Int32_Il2CppStructArray_1_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0001C868 File Offset: 0x0001AA68
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980662, RefRangeEnd = 980664, XrefRangeStart = 980662, XrefRangeEnd = 980662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long SumWeights(int elementCount, Il2CppStructArray<long> weights, Il2CppStructArray<long> cumulativeWeightSums)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int64_Int32_Il2CppStructArray_1_Int64_Il2CppStructArray_1_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0001C8EC File Offset: 0x0001AAEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980664, RefRangeEnd = 980666, XrefRangeStart = 980664, XrefRangeEnd = 980664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long SumWeights(int elementCount, Func<int, long> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int64_Int32_Func_2_Int32_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0001C958 File Offset: 0x0001AB58
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980660, RefRangeEnd = 980662, XrefRangeStart = 980660, XrefRangeEnd = 980662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong SumWeights(int elementCount, Il2CppStructArray<ulong> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt64_Int32_Il2CppStructArray_1_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0001C9C4 File Offset: 0x0001ABC4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980662, RefRangeEnd = 980664, XrefRangeStart = 980662, XrefRangeEnd = 980664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong SumWeights(int elementCount, Il2CppStructArray<ulong> weights, Il2CppStructArray<ulong> cumulativeWeightSums)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt64_Int32_Il2CppStructArray_1_UInt64_Il2CppStructArray_1_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0001CA48 File Offset: 0x0001AC48
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980664, RefRangeEnd = 980666, XrefRangeStart = 980664, XrefRangeEnd = 980666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong SumWeights(int elementCount, Func<int, ulong> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt64_Int32_Func_2_Int32_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0001CAB4 File Offset: 0x0001ACB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980666, RefRangeEnd = 980667, XrefRangeStart = 980666, XrefRangeEnd = 980666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float SumWeights(int elementCount, Il2CppStructArray<float> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Single_Int32_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0001CB20 File Offset: 0x0001AD20
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980677, RefRangeEnd = 980679, XrefRangeStart = 980667, XrefRangeEnd = 980677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float SumWeights(int elementCount, Il2CppStructArray<float> weights, Il2CppStructArray<uint> cumulativeWeightSums)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Single_Int32_Il2CppStructArray_1_Single_Il2CppStructArray_1_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0001CBA4 File Offset: 0x0001ADA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980679, RefRangeEnd = 980680, XrefRangeStart = 980679, XrefRangeEnd = 980679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float SumWeights(int elementCount, Func<int, float> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Single_Int32_Func_2_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0001CC10 File Offset: 0x0001AE10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980680, RefRangeEnd = 980681, XrefRangeStart = 980680, XrefRangeEnd = 980680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double SumWeights(int elementCount, Il2CppStructArray<double> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Double_Int32_Il2CppStructArray_1_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0001CC7C File Offset: 0x0001AE7C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980697, RefRangeEnd = 980699, XrefRangeStart = 980681, XrefRangeEnd = 980697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double SumWeights(int elementCount, Il2CppStructArray<double> weights, Il2CppStructArray<ulong> cumulativeWeightSums)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Double_Int32_Il2CppStructArray_1_Double_Il2CppStructArray_1_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0001CD00 File Offset: 0x0001AF00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980699, RefRangeEnd = 980700, XrefRangeStart = 980699, XrefRangeEnd = 980699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double SumWeights(int elementCount, Func<int, double> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Double_Int32_Func_2_Int32_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0001CD6C File Offset: 0x0001AF6C
		[CallerCount(26)]
		[CachedScanResults(RefRangeStart = 979808, RefRangeEnd = 979834, XrefRangeStart = 979808, XrefRangeEnd = 979834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Index(this IRandom random, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_Index_Public_Static_Int32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0001CDD8 File Offset: 0x0001AFD8
		[CallerCount(26)]
		[CachedScanResults(RefRangeStart = 979808, RefRangeEnd = 979834, XrefRangeStart = 979808, XrefRangeEnd = 979834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint Index(this IRandom random, uint length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_Index_Public_Static_UInt32_IRandom_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0001CE44 File Offset: 0x0001B044
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 979966, RefRangeEnd = 979972, XrefRangeStart = 979966, XrefRangeEnd = 979972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long Index(this IRandom random, long length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_Index_Public_Static_Int64_IRandom_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0001CEB0 File Offset: 0x0001B0B0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 979966, RefRangeEnd = 979972, XrefRangeStart = 979966, XrefRangeEnd = 979972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong Index(this IRandom random, ulong length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_Index_Public_Static_UInt64_IRandom_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0001CF1C File Offset: 0x0001B11C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980700, XrefRangeEnd = 980704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Index<TElement>(this IRandom random, IList<TElement> list)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_Index_Public_Static_Int32_IRandom_IList_1_TElement_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0001CF8C File Offset: 0x0001B18C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980704, XrefRangeEnd = 980708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RandomIndex<TElement>(this IList<TElement> list, IRandom random)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_RandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0001CFFC File Offset: 0x0001B1FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980708, XrefRangeEnd = 980714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement Element<TElement>(this IRandom random, IList<TElement> list)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_Element_Public_Static_TElement_IRandom_IList_1_TElement_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0001D06C File Offset: 0x0001B26C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 980727, RefRangeEnd = 980731, XrefRangeStart = 980714, XrefRangeEnd = 980727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement RandomElement<TElement>(this IList<TElement> list, IRandom random)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_RandomElement_Public_Static_TElement_IList_1_TElement_IRandom_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0001D0DC File Offset: 0x0001B2DC
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 980732, RefRangeEnd = 980759, XrefRangeStart = 980731, XrefRangeEnd = 980732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeIndexGenerator(this IRandom random, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeIndexGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0001D150 File Offset: 0x0001B350
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 980760, RefRangeEnd = 980773, XrefRangeStart = 980759, XrefRangeEnd = 980760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<uint> MakeIndexGenerator(this IRandom random, uint length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeIndexGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<uint>>(intPtr3) : null;
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0001D1C4 File Offset: 0x0001B3C4
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 980774, RefRangeEnd = 980787, XrefRangeStart = 980773, XrefRangeEnd = 980774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<long> MakeIndexGenerator(this IRandom random, long length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeIndexGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<long>>(intPtr3) : null;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0001D238 File Offset: 0x0001B438
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 980788, RefRangeEnd = 980801, XrefRangeStart = 980787, XrefRangeEnd = 980788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<ulong> MakeIndexGenerator(this IRandom random, ulong length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeIndexGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ulong>>(intPtr3) : null;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0001D2AC File Offset: 0x0001B4AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980801, XrefRangeEnd = 980809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeIndexGenerator<TElement>(this IRandom random, IList<TElement> list)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeIndexGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_IList_1_TElement_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0001D324 File Offset: 0x0001B524
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980809, XrefRangeEnd = 980818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IElementGenerator<TElement> MakeElementGenerator<TElement>(this IRandom random, IList<TElement> list)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeElementGenerator_Public_Static_IElementGenerator_1_TElement_IRandom_IList_1_TElement_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IElementGenerator<TElement>>(intPtr3) : null;
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0001D39C File Offset: 0x0001B59C
		[CallerCount(0)]
		public unsafe static IRangeGenerator<int> MakeRandomIndexGenerator<TElement>(this IList<TElement> list, IRandom random)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeRandomIndexGenerator_Public_Static_IRangeGenerator_1_Int32_IList_1_TElement_IRandom_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0001D414 File Offset: 0x0001B614
		[CallerCount(0)]
		public unsafe static IElementGenerator<TElement> MakeRandomElementGenerator<TElement>(this IList<TElement> list, IRandom random)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeRandomElementGenerator_Public_Static_IElementGenerator_1_TElement_IList_1_TElement_IRandom_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IElementGenerator<TElement>>(intPtr3) : null;
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0001D48C File Offset: 0x0001B68C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980818, XrefRangeEnd = 980819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, Il2CppStructArray<sbyte> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0001D4FC File Offset: 0x0001B6FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980820, RefRangeEnd = 980821, XrefRangeStart = 980819, XrefRangeEnd = 980820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Il2CppStructArray<sbyte> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0001D580 File Offset: 0x0001B780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980821, XrefRangeEnd = 980822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, Il2CppStructArray<sbyte> weights, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_SByte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0001D604 File Offset: 0x0001B804
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980823, RefRangeEnd = 980825, XrefRangeStart = 980822, XrefRangeEnd = 980823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Il2CppStructArray<sbyte> weights, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_SByte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0001D69C File Offset: 0x0001B89C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980826, RefRangeEnd = 980827, XrefRangeStart = 980825, XrefRangeEnd = 980826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Func<int, sbyte> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0001D720 File Offset: 0x0001B920
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980828, RefRangeEnd = 980830, XrefRangeStart = 980827, XrefRangeEnd = 980828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Func<int, sbyte> weightsAccessor, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_SByte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0001D7B8 File Offset: 0x0001B9B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980830, XrefRangeEnd = 980834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<sbyte> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0001D840 File Offset: 0x0001BA40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980834, XrefRangeEnd = 980838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<sbyte> weights, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0001D8DC File Offset: 0x0001BADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980838, XrefRangeEnd = 980842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Func<int, sbyte> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_SByte_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0001D964 File Offset: 0x0001BB64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980842, XrefRangeEnd = 980846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Func<int, sbyte> weightsAccessor, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_SByte_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0001DA00 File Offset: 0x0001BC00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980846, XrefRangeEnd = 980847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, Il2CppStructArray<byte> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0001DA70 File Offset: 0x0001BC70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980848, RefRangeEnd = 980849, XrefRangeStart = 980847, XrefRangeEnd = 980848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Il2CppStructArray<byte> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0001DAF4 File Offset: 0x0001BCF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980849, XrefRangeEnd = 980850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, Il2CppStructArray<byte> weights, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Byte_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0001DB78 File Offset: 0x0001BD78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980851, RefRangeEnd = 980853, XrefRangeStart = 980850, XrefRangeEnd = 980851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Il2CppStructArray<byte> weights, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Byte_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0001DC10 File Offset: 0x0001BE10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980854, RefRangeEnd = 980855, XrefRangeStart = 980853, XrefRangeEnd = 980854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Func<int, byte> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0001DC94 File Offset: 0x0001BE94
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980856, RefRangeEnd = 980858, XrefRangeStart = 980855, XrefRangeEnd = 980856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Func<int, byte> weightsAccessor, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Byte_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0001DD2C File Offset: 0x0001BF2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980858, XrefRangeEnd = 980862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<byte> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0001DDB4 File Offset: 0x0001BFB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980862, XrefRangeEnd = 980866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<byte> weights, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0001DE50 File Offset: 0x0001C050
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980866, XrefRangeEnd = 980870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Func<int, byte> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Byte_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0001DED8 File Offset: 0x0001C0D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980870, XrefRangeEnd = 980874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Func<int, byte> weightsAccessor, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Byte_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x0001DF74 File Offset: 0x0001C174
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980874, XrefRangeEnd = 980875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, Il2CppStructArray<short> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0001DFE4 File Offset: 0x0001C1E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980876, RefRangeEnd = 980877, XrefRangeStart = 980875, XrefRangeEnd = 980876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Il2CppStructArray<short> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0001E068 File Offset: 0x0001C268
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980877, XrefRangeEnd = 980878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, Il2CppStructArray<short> weights, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int16_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0001E0EC File Offset: 0x0001C2EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980879, RefRangeEnd = 980881, XrefRangeStart = 980878, XrefRangeEnd = 980879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Il2CppStructArray<short> weights, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int16_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0001E184 File Offset: 0x0001C384
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980882, RefRangeEnd = 980883, XrefRangeStart = 980881, XrefRangeEnd = 980882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Func<int, short> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0001E208 File Offset: 0x0001C408
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980884, RefRangeEnd = 980886, XrefRangeStart = 980883, XrefRangeEnd = 980884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Func<int, short> weightsAccessor, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Int16_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0001E2A0 File Offset: 0x0001C4A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980886, XrefRangeEnd = 980890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<short> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0001E328 File Offset: 0x0001C528
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980890, XrefRangeEnd = 980894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<short> weights, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0001E3C4 File Offset: 0x0001C5C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980894, XrefRangeEnd = 980898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Func<int, short> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int16_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0001E44C File Offset: 0x0001C64C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980898, XrefRangeEnd = 980902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Func<int, short> weightsAccessor, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int16_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0001E4E8 File Offset: 0x0001C6E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980902, XrefRangeEnd = 980903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, Il2CppStructArray<ushort> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0001E558 File Offset: 0x0001C758
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980904, RefRangeEnd = 980905, XrefRangeStart = 980903, XrefRangeEnd = 980904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Il2CppStructArray<ushort> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0001E5DC File Offset: 0x0001C7DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980905, XrefRangeEnd = 980906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, Il2CppStructArray<ushort> weights, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt16_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0001E660 File Offset: 0x0001C860
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980907, RefRangeEnd = 980909, XrefRangeStart = 980906, XrefRangeEnd = 980907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Il2CppStructArray<ushort> weights, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt16_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0001E6F8 File Offset: 0x0001C8F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980910, RefRangeEnd = 980911, XrefRangeStart = 980909, XrefRangeEnd = 980910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Func<int, ushort> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0001E77C File Offset: 0x0001C97C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980912, RefRangeEnd = 980914, XrefRangeStart = 980911, XrefRangeEnd = 980912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Func<int, ushort> weightsAccessor, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_UInt16_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0001E814 File Offset: 0x0001CA14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980914, XrefRangeEnd = 980918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<ushort> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0001E89C File Offset: 0x0001CA9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980918, XrefRangeEnd = 980922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<ushort> weights, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0001E938 File Offset: 0x0001CB38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980922, XrefRangeEnd = 980926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Func<int, ushort> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt16_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0001E9C0 File Offset: 0x0001CBC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980926, XrefRangeEnd = 980930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Func<int, ushort> weightsAccessor, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt16_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0001EA5C File Offset: 0x0001CC5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980930, XrefRangeEnd = 980931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, Il2CppStructArray<int> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0001EACC File Offset: 0x0001CCCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980932, RefRangeEnd = 980933, XrefRangeStart = 980931, XrefRangeEnd = 980932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Il2CppStructArray<int> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0001EB50 File Offset: 0x0001CD50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980933, XrefRangeEnd = 980934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, Il2CppStructArray<int> weights, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0001EBD4 File Offset: 0x0001CDD4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980935, RefRangeEnd = 980937, XrefRangeStart = 980934, XrefRangeEnd = 980935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Il2CppStructArray<int> weights, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0001EC6C File Offset: 0x0001CE6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980938, RefRangeEnd = 980939, XrefRangeStart = 980937, XrefRangeEnd = 980938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Func<int, int> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0001ECF0 File Offset: 0x0001CEF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980940, RefRangeEnd = 980942, XrefRangeStart = 980939, XrefRangeEnd = 980940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Func<int, int> weightsAccessor, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0001ED88 File Offset: 0x0001CF88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980942, XrefRangeEnd = 980944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndexBinarySearch(this IRandom random, Il2CppStructArray<int> cumulativeWeightSums, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0001EE0C File Offset: 0x0001D00C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 980946, RefRangeEnd = 980951, XrefRangeStart = 980944, XrefRangeEnd = 980946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndexBinarySearch(this IRandom random, int elementCount, Il2CppStructArray<int> cumulativeWeightSums, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0001EEA4 File Offset: 0x0001D0A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980951, XrefRangeEnd = 980955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<int> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0001EF2C File Offset: 0x0001D12C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980955, XrefRangeEnd = 980959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<int> weights, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0001EFC8 File Offset: 0x0001D1C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980959, XrefRangeEnd = 980963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Func<int, int> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0001F050 File Offset: 0x0001D250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980963, XrefRangeEnd = 980967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Func<int, int> weightsAccessor, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int32_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x0001F0EC File Offset: 0x0001D2EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980967, XrefRangeEnd = 980971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndexBinarySearch<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<int> cumulativeWeightSums, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0001F188 File Offset: 0x0001D388
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980971, XrefRangeEnd = 980972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, Il2CppStructArray<uint> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x0001F1F8 File Offset: 0x0001D3F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980973, RefRangeEnd = 980974, XrefRangeStart = 980972, XrefRangeEnd = 980973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Il2CppStructArray<uint> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x0001F27C File Offset: 0x0001D47C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980974, XrefRangeEnd = 980975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, Il2CppStructArray<uint> weights, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0001F300 File Offset: 0x0001D500
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980976, RefRangeEnd = 980978, XrefRangeStart = 980975, XrefRangeEnd = 980976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Il2CppStructArray<uint> weights, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0001F398 File Offset: 0x0001D598
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 980979, RefRangeEnd = 980980, XrefRangeStart = 980978, XrefRangeEnd = 980979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Func<int, uint> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0001F41C File Offset: 0x0001D61C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980981, RefRangeEnd = 980983, XrefRangeStart = 980980, XrefRangeEnd = 980981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Func<int, uint> weightsAccessor, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0001F4B4 File Offset: 0x0001D6B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980983, XrefRangeEnd = 980985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndexBinarySearch(this IRandom random, Il2CppStructArray<uint> cumulativeWeightSums, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0001F538 File Offset: 0x0001D738
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 980987, RefRangeEnd = 980993, XrefRangeStart = 980985, XrefRangeEnd = 980987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndexBinarySearch(this IRandom random, int elementCount, Il2CppStructArray<uint> cumulativeWeightSums, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0001F5D0 File Offset: 0x0001D7D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980993, XrefRangeEnd = 980997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<uint> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x0001F658 File Offset: 0x0001D858
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980997, XrefRangeEnd = 981001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<uint> weights, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0001F6F4 File Offset: 0x0001D8F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981001, XrefRangeEnd = 981005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Func<int, uint> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0001F77C File Offset: 0x0001D97C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981005, XrefRangeEnd = 981009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Func<int, uint> weightsAccessor, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt32_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0001F818 File Offset: 0x0001DA18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981009, XrefRangeEnd = 981013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndexBinarySearch<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<uint> cumulativeWeightSums, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0001F8B4 File Offset: 0x0001DAB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981013, XrefRangeEnd = 981014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, Il2CppStructArray<long> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0001F924 File Offset: 0x0001DB24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981015, RefRangeEnd = 981016, XrefRangeStart = 981014, XrefRangeEnd = 981015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Il2CppStructArray<long> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x0001F9A8 File Offset: 0x0001DBA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981016, XrefRangeEnd = 981017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, Il2CppStructArray<long> weights, long weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0001FA2C File Offset: 0x0001DC2C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 981018, RefRangeEnd = 981020, XrefRangeStart = 981017, XrefRangeEnd = 981018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Il2CppStructArray<long> weights, long weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x0001FAC4 File Offset: 0x0001DCC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981021, RefRangeEnd = 981022, XrefRangeStart = 981020, XrefRangeEnd = 981021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Func<int, long> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0001FB48 File Offset: 0x0001DD48
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 981023, RefRangeEnd = 981025, XrefRangeStart = 981022, XrefRangeEnd = 981023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Func<int, long> weightsAccessor, long weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0001FBE0 File Offset: 0x0001DDE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981025, XrefRangeEnd = 981027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndexBinarySearch(this IRandom random, Il2CppStructArray<long> cumulativeWeightSums, long weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0001FC64 File Offset: 0x0001DE64
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 981029, RefRangeEnd = 981032, XrefRangeStart = 981027, XrefRangeEnd = 981029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndexBinarySearch(this IRandom random, int elementCount, Il2CppStructArray<long> cumulativeWeightSums, long weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0001FCFC File Offset: 0x0001DEFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981032, XrefRangeEnd = 981036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<long> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0001FD84 File Offset: 0x0001DF84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981036, XrefRangeEnd = 981040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<long> weights, long weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_Int64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0001FE20 File Offset: 0x0001E020
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981040, XrefRangeEnd = 981044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Func<int, long> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0001FEA8 File Offset: 0x0001E0A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981044, XrefRangeEnd = 981048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Func<int, long> weightsAccessor, long weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int64_Int64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x0001FF44 File Offset: 0x0001E144
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981048, XrefRangeEnd = 981052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndexBinarySearch<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<long> cumulativeWeightSums, long weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_Int64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0001FFE0 File Offset: 0x0001E1E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981052, XrefRangeEnd = 981053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, Il2CppStructArray<ulong> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00020050 File Offset: 0x0001E250
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981054, RefRangeEnd = 981055, XrefRangeStart = 981053, XrefRangeEnd = 981054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Il2CppStructArray<ulong> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x000200D4 File Offset: 0x0001E2D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981055, XrefRangeEnd = 981056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, Il2CppStructArray<ulong> weights, ulong weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00020158 File Offset: 0x0001E358
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 981057, RefRangeEnd = 981059, XrefRangeStart = 981056, XrefRangeEnd = 981057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Il2CppStructArray<ulong> weights, ulong weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x000201F0 File Offset: 0x0001E3F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981060, RefRangeEnd = 981061, XrefRangeStart = 981059, XrefRangeEnd = 981060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Func<int, ulong> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00020274 File Offset: 0x0001E474
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 981062, RefRangeEnd = 981064, XrefRangeStart = 981061, XrefRangeEnd = 981062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Func<int, ulong> weightsAccessor, ulong weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0002030C File Offset: 0x0001E50C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981064, XrefRangeEnd = 981066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndexBinarySearch(this IRandom random, Il2CppStructArray<ulong> cumulativeWeightSums, ulong weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00020390 File Offset: 0x0001E590
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 981068, RefRangeEnd = 981072, XrefRangeStart = 981066, XrefRangeEnd = 981068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndexBinarySearch(this IRandom random, int elementCount, Il2CppStructArray<ulong> cumulativeWeightSums, ulong weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00020428 File Offset: 0x0001E628
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981072, XrefRangeEnd = 981076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<ulong> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x000204B0 File Offset: 0x0001E6B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981076, XrefRangeEnd = 981080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<ulong> weights, ulong weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_UInt64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x0002054C File Offset: 0x0001E74C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981080, XrefRangeEnd = 981084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Func<int, ulong> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x000205D4 File Offset: 0x0001E7D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981084, XrefRangeEnd = 981088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Func<int, ulong> weightsAccessor, ulong weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt64_UInt64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00020670 File Offset: 0x0001E870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981088, XrefRangeEnd = 981092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndexBinarySearch<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<ulong> cumulativeWeightSums, ulong weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_UInt64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0002070C File Offset: 0x0001E90C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981092, XrefRangeEnd = 981095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, Il2CppStructArray<float> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0002077C File Offset: 0x0001E97C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981098, RefRangeEnd = 981099, XrefRangeStart = 981095, XrefRangeEnd = 981098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Il2CppStructArray<float> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00020800 File Offset: 0x0001EA00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981099, XrefRangeEnd = 981102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, Il2CppStructArray<float> weights, float weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00020884 File Offset: 0x0001EA84
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 981105, RefRangeEnd = 981107, XrefRangeStart = 981102, XrefRangeEnd = 981105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Il2CppStructArray<float> weights, float weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0002091C File Offset: 0x0001EB1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981110, RefRangeEnd = 981111, XrefRangeStart = 981107, XrefRangeEnd = 981110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Func<int, float> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x000209A0 File Offset: 0x0001EBA0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 981114, RefRangeEnd = 981116, XrefRangeStart = 981111, XrefRangeEnd = 981114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Func<int, float> weightsAccessor, float weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00020A38 File Offset: 0x0001EC38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981116, XrefRangeEnd = 981120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndexBinarySearch(this IRandom random, Il2CppStructArray<float> cumulativeWeightSums, float weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Il2CppStructArray_1_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00020ABC File Offset: 0x0001ECBC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 981124, RefRangeEnd = 981126, XrefRangeStart = 981120, XrefRangeEnd = 981124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndexBinarySearch(this IRandom random, int elementCount, Il2CppStructArray<float> cumulativeWeightSums, float weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00020B54 File Offset: 0x0001ED54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981126, XrefRangeEnd = 981130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<float> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00020BDC File Offset: 0x0001EDDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981130, XrefRangeEnd = 981134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<float> weights, float weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_Single_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00020C78 File Offset: 0x0001EE78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981134, XrefRangeEnd = 981138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Func<int, float> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Single_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00020D00 File Offset: 0x0001EF00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981138, XrefRangeEnd = 981142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Func<int, float> weightsAccessor, float weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Single_Single_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00020D9C File Offset: 0x0001EF9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981142, XrefRangeEnd = 981146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndexBinarySearch<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<float> cumulativeWeightSums, float weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_Single_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00020E38 File Offset: 0x0001F038
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981146, XrefRangeEnd = 981149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, Il2CppStructArray<double> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00020EA8 File Offset: 0x0001F0A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981152, RefRangeEnd = 981153, XrefRangeStart = 981149, XrefRangeEnd = 981152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Il2CppStructArray<double> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00020F2C File Offset: 0x0001F12C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981153, XrefRangeEnd = 981156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, Il2CppStructArray<double> weights, double weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00020FB0 File Offset: 0x0001F1B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 981159, RefRangeEnd = 981161, XrefRangeStart = 981156, XrefRangeEnd = 981159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Il2CppStructArray<double> weights, double weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00021048 File Offset: 0x0001F248
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981164, RefRangeEnd = 981165, XrefRangeStart = 981161, XrefRangeEnd = 981164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Func<int, double> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x000210CC File Offset: 0x0001F2CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 981168, RefRangeEnd = 981170, XrefRangeStart = 981165, XrefRangeEnd = 981168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndex(this IRandom random, int elementCount, Func<int, double> weightsAccessor, double weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00021164 File Offset: 0x0001F364
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981170, XrefRangeEnd = 981174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndexBinarySearch(this IRandom random, Il2CppStructArray<double> cumulativeWeightSums, double weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Il2CppStructArray_1_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x000211E8 File Offset: 0x0001F3E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 981178, RefRangeEnd = 981180, XrefRangeStart = 981174, XrefRangeEnd = 981178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedIndexBinarySearch(this IRandom random, int elementCount, Il2CppStructArray<double> cumulativeWeightSums, double weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00021280 File Offset: 0x0001F480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981180, XrefRangeEnd = 981184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<double> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00021308 File Offset: 0x0001F508
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981184, XrefRangeEnd = 981188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<double> weights, double weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_Double_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x000213A4 File Offset: 0x0001F5A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981188, XrefRangeEnd = 981192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Func<int, double> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Double_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0002142C File Offset: 0x0001F62C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981192, XrefRangeEnd = 981196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndex<TElement>(this IList<TElement> list, IRandom random, Func<int, double> weightsAccessor, double weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Double_Double_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x000214C8 File Offset: 0x0001F6C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981196, XrefRangeEnd = 981200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WeightedRandomIndexBinarySearch<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<double> cumulativeWeightSums, double weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_Double_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00021564 File Offset: 0x0001F764
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981200, XrefRangeEnd = 981201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<sbyte> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_SByte_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x000215EC File Offset: 0x0001F7EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981201, XrefRangeEnd = 981207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<sbyte> weights, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_SByte_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00021684 File Offset: 0x0001F884
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981207, XrefRangeEnd = 981210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Func<int, sbyte> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_SByte_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0002170C File Offset: 0x0001F90C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981210, XrefRangeEnd = 981216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Func<int, sbyte> weightsAccessor, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_SByte_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x000217A4 File Offset: 0x0001F9A4
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<sbyte> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0002182C File Offset: 0x0001FA2C
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<sbyte> weights, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x000218C4 File Offset: 0x0001FAC4
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Func<int, sbyte> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_SByte_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0002194C File Offset: 0x0001FB4C
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Func<int, sbyte> weightsAccessor, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_SByte_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x000219E4 File Offset: 0x0001FBE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981216, XrefRangeEnd = 981217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<byte> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Byte_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00021A6C File Offset: 0x0001FC6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981217, XrefRangeEnd = 981223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<byte> weights, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Byte_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00021B04 File Offset: 0x0001FD04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981223, XrefRangeEnd = 981226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Func<int, byte> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Byte_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00021B8C File Offset: 0x0001FD8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981226, XrefRangeEnd = 981232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Func<int, byte> weightsAccessor, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Byte_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00021C24 File Offset: 0x0001FE24
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<byte> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00021CAC File Offset: 0x0001FEAC
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<byte> weights, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00021D44 File Offset: 0x0001FF44
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Func<int, byte> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Byte_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00021DCC File Offset: 0x0001FFCC
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Func<int, byte> weightsAccessor, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Byte_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00021E64 File Offset: 0x00020064
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981232, XrefRangeEnd = 981233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<short> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int16_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00021EEC File Offset: 0x000200EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981233, XrefRangeEnd = 981239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<short> weights, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int16_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00021F84 File Offset: 0x00020184
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981239, XrefRangeEnd = 981242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Func<int, short> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int16_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0002200C File Offset: 0x0002020C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981242, XrefRangeEnd = 981248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Func<int, short> weightsAccessor, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int16_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x000220A4 File Offset: 0x000202A4
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<short> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0002212C File Offset: 0x0002032C
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<short> weights, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x000221C4 File Offset: 0x000203C4
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Func<int, short> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int16_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0002224C File Offset: 0x0002044C
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Func<int, short> weightsAccessor, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int16_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x000222E4 File Offset: 0x000204E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981248, XrefRangeEnd = 981249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<ushort> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt16_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0002236C File Offset: 0x0002056C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981249, XrefRangeEnd = 981255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<ushort> weights, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt16_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00022404 File Offset: 0x00020604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981255, XrefRangeEnd = 981258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Func<int, ushort> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt16_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x0002248C File Offset: 0x0002068C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981258, XrefRangeEnd = 981264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Func<int, ushort> weightsAccessor, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt16_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00022524 File Offset: 0x00020724
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<ushort> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x000225AC File Offset: 0x000207AC
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<ushort> weights, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00022644 File Offset: 0x00020844
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Func<int, ushort> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt16_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x000226CC File Offset: 0x000208CC
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Func<int, ushort> weightsAccessor, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt16_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00022764 File Offset: 0x00020964
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981264, XrefRangeEnd = 981265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<int> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x000227EC File Offset: 0x000209EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981265, XrefRangeEnd = 981271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<int> weights, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00022884 File Offset: 0x00020A84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981271, XrefRangeEnd = 981274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Func<int, int> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0002290C File Offset: 0x00020B0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981274, XrefRangeEnd = 981280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Func<int, int> weightsAccessor, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int32_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x000229A4 File Offset: 0x00020BA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981280, XrefRangeEnd = 981286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElementBinarySearch<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<int> cumulativeWeightSums, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00022A3C File Offset: 0x00020C3C
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<int> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00022AC4 File Offset: 0x00020CC4
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<int> weights, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00022B5C File Offset: 0x00020D5C
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Func<int, int> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00022BE4 File Offset: 0x00020DE4
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Func<int, int> weightsAccessor, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int32_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00022C7C File Offset: 0x00020E7C
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElementBinarySearch<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<int> cumulativeWeightSums, int weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00022D14 File Offset: 0x00020F14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<uint> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00022D9C File Offset: 0x00020F9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981286, XrefRangeEnd = 981292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<uint> weights, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x00022E34 File Offset: 0x00021034
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Func<int, uint> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00022EBC File Offset: 0x000210BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981292, XrefRangeEnd = 981298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Func<int, uint> weightsAccessor, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt32_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00022F54 File Offset: 0x00021154
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981298, XrefRangeEnd = 981304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElementBinarySearch<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<uint> cumulativeWeightSums, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00022FEC File Offset: 0x000211EC
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<uint> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00023074 File Offset: 0x00021274
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<uint> weights, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x0002310C File Offset: 0x0002130C
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Func<int, uint> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00023194 File Offset: 0x00021394
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Func<int, uint> weightsAccessor, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt32_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0002322C File Offset: 0x0002142C
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElementBinarySearch<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<uint> cumulativeWeightSums, uint weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x000232C4 File Offset: 0x000214C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981304, XrefRangeEnd = 981305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<long> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x0002334C File Offset: 0x0002154C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981305, XrefRangeEnd = 981311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<long> weights, long weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_Int64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x000233E4 File Offset: 0x000215E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981311, XrefRangeEnd = 981314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Func<int, long> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0002346C File Offset: 0x0002166C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981314, XrefRangeEnd = 981320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Func<int, long> weightsAccessor, long weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int64_Int64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00023504 File Offset: 0x00021704
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981320, XrefRangeEnd = 981326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElementBinarySearch<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<long> cumulativeWeightSums, long weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_Int64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x0002359C File Offset: 0x0002179C
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<long> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00023624 File Offset: 0x00021824
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<long> weights, long weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_Int64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x000236BC File Offset: 0x000218BC
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Func<int, long> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00023744 File Offset: 0x00021944
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Func<int, long> weightsAccessor, long weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int64_Int64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x000237DC File Offset: 0x000219DC
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElementBinarySearch<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<long> cumulativeWeightSums, long weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_Int64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00023874 File Offset: 0x00021A74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<ulong> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x000238FC File Offset: 0x00021AFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981326, XrefRangeEnd = 981332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<ulong> weights, ulong weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_UInt64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00023994 File Offset: 0x00021B94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Func<int, ulong> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00023A1C File Offset: 0x00021C1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981332, XrefRangeEnd = 981338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Func<int, ulong> weightsAccessor, ulong weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt64_UInt64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00023AB4 File Offset: 0x00021CB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981338, XrefRangeEnd = 981344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElementBinarySearch<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<ulong> cumulativeWeightSums, ulong weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_UInt64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00023B4C File Offset: 0x00021D4C
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<ulong> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00023BD4 File Offset: 0x00021DD4
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<ulong> weights, ulong weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_UInt64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00023C6C File Offset: 0x00021E6C
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Func<int, ulong> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00023CF4 File Offset: 0x00021EF4
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Func<int, ulong> weightsAccessor, ulong weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt64_UInt64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00023D8C File Offset: 0x00021F8C
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElementBinarySearch<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<ulong> cumulativeWeightSums, ulong weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_UInt64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00023E24 File Offset: 0x00022024
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981344, XrefRangeEnd = 981345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<float> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00023EAC File Offset: 0x000220AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981345, XrefRangeEnd = 981351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<float> weights, float weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_Single_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00023F44 File Offset: 0x00022144
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981351, XrefRangeEnd = 981354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Func<int, float> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Single_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00023FCC File Offset: 0x000221CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981354, XrefRangeEnd = 981360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Func<int, float> weightsAccessor, float weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Single_Single_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00024064 File Offset: 0x00022264
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981360, XrefRangeEnd = 981366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElementBinarySearch<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<float> cumulativeWeightSums, float weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_Single_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x000240FC File Offset: 0x000222FC
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<float> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00024184 File Offset: 0x00022384
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<float> weights, float weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_Single_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0002421C File Offset: 0x0002241C
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Func<int, float> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Single_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x000242A4 File Offset: 0x000224A4
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Func<int, float> weightsAccessor, float weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Single_Single_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0002433C File Offset: 0x0002253C
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElementBinarySearch<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<float> cumulativeWeightSums, float weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_Single_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x000243D4 File Offset: 0x000225D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981366, XrefRangeEnd = 981367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<double> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0002445C File Offset: 0x0002265C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981367, XrefRangeEnd = 981373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<double> weights, double weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_Double_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x000244F4 File Offset: 0x000226F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981373, XrefRangeEnd = 981376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Func<int, double> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Double_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0002457C File Offset: 0x0002277C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981376, XrefRangeEnd = 981382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElement<TElement>(this IRandom random, IList<TElement> list, Func<int, double> weightsAccessor, double weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Double_Double_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00024614 File Offset: 0x00022814
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981382, XrefRangeEnd = 981388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TElement WeightedElementBinarySearch<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<double> cumulativeWeightSums, double weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_Double_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x000246AC File Offset: 0x000228AC
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<double> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00024734 File Offset: 0x00022934
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<double> weights, double weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_Double_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x000247CC File Offset: 0x000229CC
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Func<int, double> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Double_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00024854 File Offset: 0x00022A54
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElement<TElement>(this IList<TElement> list, IRandom random, Func<int, double> weightsAccessor, double weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Double_Double_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x000248EC File Offset: 0x00022AEC
		[CallerCount(0)]
		public unsafe static TElement WeightedRandomElementBinarySearch<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<double> cumulativeWeightSums, double weightSum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cumulativeWeightSums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weightSum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_Double_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00024984 File Offset: 0x00022B84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981388, XrefRangeEnd = 981394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<sbyte, int> MakeWeightedIndexGenerator(this IRandom random, Il2CppStructArray<sbyte> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_SByte_Int32_IRandom_Il2CppStructArray_1_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<sbyte, int>>(intPtr3) : null;
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x000249FC File Offset: 0x00022BFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981394, XrefRangeEnd = 981400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<sbyte, int> MakeWeightedIndexGenerator(this IRandom random, int elementCount, Il2CppStructArray<sbyte> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_SByte_Int32_IRandom_Int32_Il2CppStructArray_1_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<sbyte, int>>(intPtr3) : null;
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00024A88 File Offset: 0x00022C88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981400, XrefRangeEnd = 981406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<sbyte, int> MakeWeightedIndexGenerator(this IRandom random, int elementCount, Func<int, sbyte> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_SByte_Int32_IRandom_Int32_Func_2_Int32_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<sbyte, int>>(intPtr3) : null;
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00024B14 File Offset: 0x00022D14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981408, RefRangeEnd = 981409, XrefRangeStart = 981406, XrefRangeEnd = 981408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, sbyte, int> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<sbyte> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IRandom_IList_1_TElement_Il2CppStructArray_1_SByte_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, sbyte, int>>(intPtr3) : null;
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00024BA4 File Offset: 0x00022DA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981409, XrefRangeEnd = 981411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, sbyte, int> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, int elementCount, Il2CppStructArray<sbyte> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_SByte_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, sbyte, int>>(intPtr3) : null;
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00024C48 File Offset: 0x00022E48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981408, RefRangeEnd = 981409, XrefRangeStart = 981408, XrefRangeEnd = 981409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, sbyte, int> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, Func<int, sbyte> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IRandom_IList_1_TElement_Func_2_Int32_SByte_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, sbyte, int>>(intPtr3) : null;
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00024CD8 File Offset: 0x00022ED8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981411, XrefRangeEnd = 981413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, sbyte, int> MakeWeightedRandomElementGenerator<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<sbyte> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, sbyte, int>>(intPtr3) : null;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00024D68 File Offset: 0x00022F68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, sbyte, int> MakeWeightedRandomElementGenerator<TElement>(this IList<TElement> list, IRandom random, Func<int, sbyte> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IList_1_TElement_IRandom_Func_2_Int32_SByte_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, sbyte, int>>(intPtr3) : null;
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00024DF8 File Offset: 0x00022FF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981413, XrefRangeEnd = 981419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<byte, uint> MakeWeightedIndexGenerator(this IRandom random, Il2CppStructArray<byte> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Byte_UInt32_IRandom_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<byte, uint>>(intPtr3) : null;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00024E70 File Offset: 0x00023070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981419, XrefRangeEnd = 981425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<byte, uint> MakeWeightedIndexGenerator(this IRandom random, int elementCount, Il2CppStructArray<byte> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Byte_UInt32_IRandom_Int32_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<byte, uint>>(intPtr3) : null;
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00024EFC File Offset: 0x000230FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981425, XrefRangeEnd = 981431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<byte, uint> MakeWeightedIndexGenerator(this IRandom random, int elementCount, Func<int, byte> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Byte_UInt32_IRandom_Int32_Func_2_Int32_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<byte, uint>>(intPtr3) : null;
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00024F88 File Offset: 0x00023188
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981408, RefRangeEnd = 981409, XrefRangeStart = 981408, XrefRangeEnd = 981409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, byte, uint> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<byte> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IRandom_IList_1_TElement_Il2CppStructArray_1_Byte_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, byte, uint>>(intPtr3) : null;
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00025018 File Offset: 0x00023218
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, byte, uint> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, int elementCount, Il2CppStructArray<byte> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Byte_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, byte, uint>>(intPtr3) : null;
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x000250BC File Offset: 0x000232BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981408, RefRangeEnd = 981409, XrefRangeStart = 981408, XrefRangeEnd = 981409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, byte, uint> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, Func<int, byte> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IRandom_IList_1_TElement_Func_2_Int32_Byte_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, byte, uint>>(intPtr3) : null;
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0002514C File Offset: 0x0002334C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, byte, uint> MakeWeightedRandomElementGenerator<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<byte> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, byte, uint>>(intPtr3) : null;
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x000251DC File Offset: 0x000233DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, byte, uint> MakeWeightedRandomElementGenerator<TElement>(this IList<TElement> list, IRandom random, Func<int, byte> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IList_1_TElement_IRandom_Func_2_Int32_Byte_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, byte, uint>>(intPtr3) : null;
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0002526C File Offset: 0x0002346C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981431, XrefRangeEnd = 981437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<short, int> MakeWeightedIndexGenerator(this IRandom random, Il2CppStructArray<short> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int16_Int32_IRandom_Il2CppStructArray_1_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<short, int>>(intPtr3) : null;
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x000252E4 File Offset: 0x000234E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981437, XrefRangeEnd = 981443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<short, int> MakeWeightedIndexGenerator(this IRandom random, int elementCount, Il2CppStructArray<short> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int16_Int32_IRandom_Int32_Il2CppStructArray_1_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<short, int>>(intPtr3) : null;
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00025370 File Offset: 0x00023570
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981443, XrefRangeEnd = 981449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<short, int> MakeWeightedIndexGenerator(this IRandom random, int elementCount, Func<int, short> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int16_Int32_IRandom_Int32_Func_2_Int32_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<short, int>>(intPtr3) : null;
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x000253FC File Offset: 0x000235FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981408, RefRangeEnd = 981409, XrefRangeStart = 981408, XrefRangeEnd = 981409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, short, int> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<short> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IRandom_IList_1_TElement_Il2CppStructArray_1_Int16_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, short, int>>(intPtr3) : null;
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0002548C File Offset: 0x0002368C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, short, int> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, int elementCount, Il2CppStructArray<short> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int16_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, short, int>>(intPtr3) : null;
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00025530 File Offset: 0x00023730
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981408, RefRangeEnd = 981409, XrefRangeStart = 981408, XrefRangeEnd = 981409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, short, int> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, Func<int, short> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IRandom_IList_1_TElement_Func_2_Int32_Int16_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, short, int>>(intPtr3) : null;
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x000255C0 File Offset: 0x000237C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, short, int> MakeWeightedRandomElementGenerator<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<short> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, short, int>>(intPtr3) : null;
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00025650 File Offset: 0x00023850
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, short, int> MakeWeightedRandomElementGenerator<TElement>(this IList<TElement> list, IRandom random, Func<int, short> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int16_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, short, int>>(intPtr3) : null;
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x000256E0 File Offset: 0x000238E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981449, XrefRangeEnd = 981455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<ushort, uint> MakeWeightedIndexGenerator(this IRandom random, Il2CppStructArray<ushort> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt16_UInt32_IRandom_Il2CppStructArray_1_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<ushort, uint>>(intPtr3) : null;
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00025758 File Offset: 0x00023958
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981455, XrefRangeEnd = 981461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<ushort, uint> MakeWeightedIndexGenerator(this IRandom random, int elementCount, Il2CppStructArray<ushort> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt16_UInt32_IRandom_Int32_Il2CppStructArray_1_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<ushort, uint>>(intPtr3) : null;
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x000257E4 File Offset: 0x000239E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981461, XrefRangeEnd = 981467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<ushort, uint> MakeWeightedIndexGenerator(this IRandom random, int elementCount, Func<int, ushort> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt16_UInt32_IRandom_Int32_Func_2_Int32_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<ushort, uint>>(intPtr3) : null;
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00025870 File Offset: 0x00023A70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981408, RefRangeEnd = 981409, XrefRangeStart = 981408, XrefRangeEnd = 981409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, ushort, uint> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<ushort> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt16_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, ushort, uint>>(intPtr3) : null;
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x00025900 File Offset: 0x00023B00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, ushort, uint> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, int elementCount, Il2CppStructArray<ushort> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt16_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, ushort, uint>>(intPtr3) : null;
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x000259A4 File Offset: 0x00023BA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981408, RefRangeEnd = 981409, XrefRangeStart = 981408, XrefRangeEnd = 981409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, ushort, uint> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, Func<int, ushort> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IRandom_IList_1_TElement_Func_2_Int32_UInt16_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, ushort, uint>>(intPtr3) : null;
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00025A34 File Offset: 0x00023C34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, ushort, uint> MakeWeightedRandomElementGenerator<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<ushort> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, ushort, uint>>(intPtr3) : null;
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00025AC4 File Offset: 0x00023CC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, ushort, uint> MakeWeightedRandomElementGenerator<TElement>(this IList<TElement> list, IRandom random, Func<int, ushort> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IList_1_TElement_IRandom_Func_2_Int32_UInt16_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, ushort, uint>>(intPtr3) : null;
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00025B54 File Offset: 0x00023D54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981467, XrefRangeEnd = 981473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<int, int> MakeWeightedIndexGenerator(this IRandom random, Il2CppStructArray<int> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int32_Int32_IRandom_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<int, int>>(intPtr3) : null;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00025BCC File Offset: 0x00023DCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981473, XrefRangeEnd = 981479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<int, int> MakeWeightedIndexGenerator(this IRandom random, int elementCount, Il2CppStructArray<int> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int32_Int32_IRandom_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<int, int>>(intPtr3) : null;
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00025C58 File Offset: 0x00023E58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981479, XrefRangeEnd = 981485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<int, int> MakeWeightedIndexGenerator(this IRandom random, int elementCount, Func<int, int> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int32_Int32_IRandom_Int32_Func_2_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<int, int>>(intPtr3) : null;
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x00025CE4 File Offset: 0x00023EE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981408, RefRangeEnd = 981409, XrefRangeStart = 981408, XrefRangeEnd = 981409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, int, int> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<int> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, int, int>>(intPtr3) : null;
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00025D74 File Offset: 0x00023F74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, int, int> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, int elementCount, Il2CppStructArray<int> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, int, int>>(intPtr3) : null;
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00025E18 File Offset: 0x00024018
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981408, RefRangeEnd = 981409, XrefRangeStart = 981408, XrefRangeEnd = 981409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, int, int> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, Func<int, int> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IRandom_IList_1_TElement_Func_2_Int32_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, int, int>>(intPtr3) : null;
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00025EA8 File Offset: 0x000240A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, int, int> MakeWeightedRandomElementGenerator<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<int> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, int, int>>(intPtr3) : null;
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00025F38 File Offset: 0x00024138
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, int, int> MakeWeightedRandomElementGenerator<TElement>(this IList<TElement> list, IRandom random, Func<int, int> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, int, int>>(intPtr3) : null;
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00025FC8 File Offset: 0x000241C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981485, XrefRangeEnd = 981491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<uint, uint> MakeWeightedIndexGenerator(this IRandom random, Il2CppStructArray<uint> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt32_UInt32_IRandom_Il2CppStructArray_1_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<uint, uint>>(intPtr3) : null;
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00026040 File Offset: 0x00024240
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981491, XrefRangeEnd = 981497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<uint, uint> MakeWeightedIndexGenerator(this IRandom random, int elementCount, Il2CppStructArray<uint> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt32_UInt32_IRandom_Int32_Il2CppStructArray_1_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<uint, uint>>(intPtr3) : null;
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x000260CC File Offset: 0x000242CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981497, XrefRangeEnd = 981503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<uint, uint> MakeWeightedIndexGenerator(this IRandom random, int elementCount, Func<int, uint> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt32_UInt32_IRandom_Int32_Func_2_Int32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<uint, uint>>(intPtr3) : null;
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00026158 File Offset: 0x00024358
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981408, RefRangeEnd = 981409, XrefRangeStart = 981408, XrefRangeEnd = 981409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, uint, uint> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<uint> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, uint, uint>>(intPtr3) : null;
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x000261E8 File Offset: 0x000243E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, uint, uint> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, int elementCount, Il2CppStructArray<uint> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, uint, uint>>(intPtr3) : null;
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0002628C File Offset: 0x0002448C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981408, RefRangeEnd = 981409, XrefRangeStart = 981408, XrefRangeEnd = 981409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, uint, uint> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, Func<int, uint> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IRandom_IList_1_TElement_Func_2_Int32_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, uint, uint>>(intPtr3) : null;
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0002631C File Offset: 0x0002451C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, uint, uint> MakeWeightedRandomElementGenerator<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<uint> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, uint, uint>>(intPtr3) : null;
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x000263AC File Offset: 0x000245AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, uint, uint> MakeWeightedRandomElementGenerator<TElement>(this IList<TElement> list, IRandom random, Func<int, uint> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IList_1_TElement_IRandom_Func_2_Int32_UInt32_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, uint, uint>>(intPtr3) : null;
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0002643C File Offset: 0x0002463C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981503, XrefRangeEnd = 981509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<long, long> MakeWeightedIndexGenerator(this IRandom random, Il2CppStructArray<long> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int64_Int64_IRandom_Il2CppStructArray_1_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<long, long>>(intPtr3) : null;
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x000264B4 File Offset: 0x000246B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981509, XrefRangeEnd = 981515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<long, long> MakeWeightedIndexGenerator(this IRandom random, int elementCount, Il2CppStructArray<long> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int64_Int64_IRandom_Int32_Il2CppStructArray_1_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<long, long>>(intPtr3) : null;
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x00026540 File Offset: 0x00024740
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981515, XrefRangeEnd = 981521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<long, long> MakeWeightedIndexGenerator(this IRandom random, int elementCount, Func<int, long> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int64_Int64_IRandom_Int32_Func_2_Int32_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<long, long>>(intPtr3) : null;
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x000265CC File Offset: 0x000247CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981408, RefRangeEnd = 981409, XrefRangeStart = 981408, XrefRangeEnd = 981409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, long, long> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<long> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, long, long>>(intPtr3) : null;
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0002665C File Offset: 0x0002485C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, long, long> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, int elementCount, Il2CppStructArray<long> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, long, long>>(intPtr3) : null;
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00026700 File Offset: 0x00024900
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981408, RefRangeEnd = 981409, XrefRangeStart = 981408, XrefRangeEnd = 981409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, long, long> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, Func<int, long> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IRandom_IList_1_TElement_Func_2_Int32_Int64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, long, long>>(intPtr3) : null;
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x00026790 File Offset: 0x00024990
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, long, long> MakeWeightedRandomElementGenerator<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<long> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, long, long>>(intPtr3) : null;
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x00026820 File Offset: 0x00024A20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, long, long> MakeWeightedRandomElementGenerator<TElement>(this IList<TElement> list, IRandom random, Func<int, long> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IList_1_TElement_IRandom_Func_2_Int32_Int64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, long, long>>(intPtr3) : null;
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x000268B0 File Offset: 0x00024AB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981521, XrefRangeEnd = 981527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<ulong, ulong> MakeWeightedIndexGenerator(this IRandom random, Il2CppStructArray<ulong> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt64_UInt64_IRandom_Il2CppStructArray_1_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<ulong, ulong>>(intPtr3) : null;
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00026928 File Offset: 0x00024B28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981527, XrefRangeEnd = 981533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<ulong, ulong> MakeWeightedIndexGenerator(this IRandom random, int elementCount, Il2CppStructArray<ulong> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt64_UInt64_IRandom_Int32_Il2CppStructArray_1_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<ulong, ulong>>(intPtr3) : null;
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x000269B4 File Offset: 0x00024BB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981533, XrefRangeEnd = 981539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<ulong, ulong> MakeWeightedIndexGenerator(this IRandom random, int elementCount, Func<int, ulong> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt64_UInt64_IRandom_Int32_Func_2_Int32_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<ulong, ulong>>(intPtr3) : null;
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00026A40 File Offset: 0x00024C40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981408, RefRangeEnd = 981409, XrefRangeStart = 981408, XrefRangeEnd = 981409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, ulong, ulong> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<ulong> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, ulong, ulong>>(intPtr3) : null;
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00026AD0 File Offset: 0x00024CD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, ulong, ulong> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, int elementCount, Il2CppStructArray<ulong> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, ulong, ulong>>(intPtr3) : null;
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00026B74 File Offset: 0x00024D74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981408, RefRangeEnd = 981409, XrefRangeStart = 981408, XrefRangeEnd = 981409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, ulong, ulong> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, Func<int, ulong> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IRandom_IList_1_TElement_Func_2_Int32_UInt64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, ulong, ulong>>(intPtr3) : null;
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00026C04 File Offset: 0x00024E04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, ulong, ulong> MakeWeightedRandomElementGenerator<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<ulong> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, ulong, ulong>>(intPtr3) : null;
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00026C94 File Offset: 0x00024E94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, ulong, ulong> MakeWeightedRandomElementGenerator<TElement>(this IList<TElement> list, IRandom random, Func<int, ulong> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IList_1_TElement_IRandom_Func_2_Int32_UInt64_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, ulong, ulong>>(intPtr3) : null;
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00026D24 File Offset: 0x00024F24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981539, XrefRangeEnd = 981545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<float, float> MakeWeightedIndexGenerator(this IRandom random, Il2CppStructArray<float> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Single_Single_IRandom_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<float, float>>(intPtr3) : null;
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x00026D9C File Offset: 0x00024F9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981545, XrefRangeEnd = 981551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<float, float> MakeWeightedIndexGenerator(this IRandom random, int elementCount, Il2CppStructArray<float> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Single_Single_IRandom_Int32_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<float, float>>(intPtr3) : null;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00026E28 File Offset: 0x00025028
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981551, XrefRangeEnd = 981557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<float, float> MakeWeightedIndexGenerator(this IRandom random, int elementCount, Func<int, float> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Single_Single_IRandom_Int32_Func_2_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<float, float>>(intPtr3) : null;
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x00026EB4 File Offset: 0x000250B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981408, RefRangeEnd = 981409, XrefRangeStart = 981408, XrefRangeEnd = 981409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, float, float> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<float> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, float, float>>(intPtr3) : null;
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00026F44 File Offset: 0x00025144
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, float, float> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, int elementCount, Il2CppStructArray<float> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Single_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, float, float>>(intPtr3) : null;
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00026FE8 File Offset: 0x000251E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981408, RefRangeEnd = 981409, XrefRangeStart = 981408, XrefRangeEnd = 981409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, float, float> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, Func<int, float> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IRandom_IList_1_TElement_Func_2_Int32_Single_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, float, float>>(intPtr3) : null;
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00027078 File Offset: 0x00025278
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, float, float> MakeWeightedRandomElementGenerator<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<float> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, float, float>>(intPtr3) : null;
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x00027108 File Offset: 0x00025308
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, float, float> MakeWeightedRandomElementGenerator<TElement>(this IList<TElement> list, IRandom random, Func<int, float> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IList_1_TElement_IRandom_Func_2_Int32_Single_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, float, float>>(intPtr3) : null;
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00027198 File Offset: 0x00025398
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981557, XrefRangeEnd = 981563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<double, double> MakeWeightedIndexGenerator(this IRandom random, Il2CppStructArray<double> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Double_Double_IRandom_Il2CppStructArray_1_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<double, double>>(intPtr3) : null;
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x00027210 File Offset: 0x00025410
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981563, XrefRangeEnd = 981569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<double, double> MakeWeightedIndexGenerator(this IRandom random, int elementCount, Il2CppStructArray<double> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Double_Double_IRandom_Int32_Il2CppStructArray_1_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<double, double>>(intPtr3) : null;
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x0002729C File Offset: 0x0002549C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981569, XrefRangeEnd = 981575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedIndexGenerator<double, double> MakeWeightedIndexGenerator(this IRandom random, int elementCount, Func<int, double> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Double_Double_IRandom_Int32_Func_2_Int32_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<double, double>>(intPtr3) : null;
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00027328 File Offset: 0x00025528
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981408, RefRangeEnd = 981409, XrefRangeStart = 981408, XrefRangeEnd = 981409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, double, double> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, Il2CppStructArray<double> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, double, double>>(intPtr3) : null;
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x000273B8 File Offset: 0x000255B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, double, double> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, int elementCount, Il2CppStructArray<double> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Double_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, double, double>>(intPtr3) : null;
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0002745C File Offset: 0x0002565C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 981408, RefRangeEnd = 981409, XrefRangeStart = 981408, XrefRangeEnd = 981409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, double, double> MakeWeightedElementGenerator<TElement>(this IRandom random, IList<TElement> list, Func<int, double> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IRandom_IList_1_TElement_Func_2_Int32_Double_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, double, double>>(intPtr3) : null;
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x000274EC File Offset: 0x000256EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, double, double> MakeWeightedRandomElementGenerator<TElement>(this IList<TElement> list, IRandom random, Il2CppStructArray<double> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, double, double>>(intPtr3) : null;
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0002757C File Offset: 0x0002577C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWeightedElementGenerator<TElement, double, double> MakeWeightedRandomElementGenerator<TElement>(this IList<TElement> list, IRandom random, Func<int, double> weightsAccessor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IList_1_TElement_IRandom_Func_2_Int32_Double_0<TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWeightedElementGenerator<TElement, double, double>>(intPtr3) : null;
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0002760C File Offset: 0x0002580C
		// Note: this type is marked as 'beforefieldinit'.
		static RandomListAccess()
		{
			Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "RandomListAccess");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Il2CppStructArray_1_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663949);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Il2CppStructArray_1_SByte_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663950);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Func_2_Int32_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663951);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663952);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Il2CppStructArray_1_Byte_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663953);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Func_2_Int32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663954);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Il2CppStructArray_1_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663955);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Il2CppStructArray_1_Int16_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663956);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Func_2_Int32_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663957);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Il2CppStructArray_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663958);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Il2CppStructArray_1_UInt16_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663959);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Func_2_Int32_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663960);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663961);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663962);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Func_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663963);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663964);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663965);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Func_2_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663966);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int64_Int32_Il2CppStructArray_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663967);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int64_Int32_Il2CppStructArray_1_Int64_Il2CppStructArray_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663968);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Int64_Int32_Func_2_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663969);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt64_Int32_Il2CppStructArray_1_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663970);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt64_Int32_Il2CppStructArray_1_UInt64_Il2CppStructArray_1_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663971);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_UInt64_Int32_Func_2_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663972);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Single_Int32_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663973);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Single_Int32_Il2CppStructArray_1_Single_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663974);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Single_Int32_Func_2_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663975);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Double_Int32_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663976);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Double_Int32_Il2CppStructArray_1_Double_Il2CppStructArray_1_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663977);
			RandomListAccess.NativeMethodInfoPtr_SumWeights_Private_Static_Double_Int32_Func_2_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663978);
			RandomListAccess.NativeMethodInfoPtr_Index_Public_Static_Int32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663979);
			RandomListAccess.NativeMethodInfoPtr_Index_Public_Static_UInt32_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663980);
			RandomListAccess.NativeMethodInfoPtr_Index_Public_Static_Int64_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663981);
			RandomListAccess.NativeMethodInfoPtr_Index_Public_Static_UInt64_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663982);
			RandomListAccess.NativeMethodInfoPtr_Index_Public_Static_Int32_IRandom_IList_1_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663983);
			RandomListAccess.NativeMethodInfoPtr_RandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663984);
			RandomListAccess.NativeMethodInfoPtr_Element_Public_Static_TElement_IRandom_IList_1_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663985);
			RandomListAccess.NativeMethodInfoPtr_RandomElement_Public_Static_TElement_IList_1_TElement_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663986);
			RandomListAccess.NativeMethodInfoPtr_MakeIndexGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663987);
			RandomListAccess.NativeMethodInfoPtr_MakeIndexGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663988);
			RandomListAccess.NativeMethodInfoPtr_MakeIndexGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663989);
			RandomListAccess.NativeMethodInfoPtr_MakeIndexGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663990);
			RandomListAccess.NativeMethodInfoPtr_MakeIndexGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_IList_1_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663991);
			RandomListAccess.NativeMethodInfoPtr_MakeElementGenerator_Public_Static_IElementGenerator_1_TElement_IRandom_IList_1_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663992);
			RandomListAccess.NativeMethodInfoPtr_MakeRandomIndexGenerator_Public_Static_IRangeGenerator_1_Int32_IList_1_TElement_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663993);
			RandomListAccess.NativeMethodInfoPtr_MakeRandomElementGenerator_Public_Static_IElementGenerator_1_TElement_IList_1_TElement_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663994);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663995);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663996);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_SByte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663997);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_SByte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663998);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100663999);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_SByte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664000);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664001);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664002);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664003);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_SByte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664004);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664005);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664006);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Byte_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664007);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Byte_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664008);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664009);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Byte_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664010);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664011);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664012);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664013);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Byte_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664014);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664015);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664016);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664017);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664018);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664019);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Int16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664020);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664021);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664022);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664023);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664024);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664025);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664026);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt16_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664027);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt16_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664028);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664029);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_UInt16_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664030);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664031);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664032);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664033);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt16_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664034);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664035);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664036);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664037);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664038);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664039);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664040);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664041);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664042);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664043);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664044);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664045);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664046);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664047);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664048);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664049);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664050);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664051);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664052);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664053);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664054);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664055);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664056);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664057);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664058);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664059);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664060);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664061);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664062);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664063);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664064);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664065);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664066);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664067);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664068);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664069);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664070);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664071);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664072);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664073);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664074);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664075);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664076);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664077);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664078);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664079);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664080);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664081);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664082);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664083);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664084);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664085);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664086);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664087);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664088);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664089);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664090);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664091);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664092);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Il2CppStructArray_1_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664093);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664094);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664095);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664096);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664097);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664098);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664099);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664100);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664101);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664102);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664103);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664104);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664105);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Il2CppStructArray_1_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664106);
			RandomListAccess.NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664107);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664108);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664109);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664110);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664111);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664112);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664113);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_SByte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664114);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664115);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_SByte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664116);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664117);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664118);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664119);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_SByte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664120);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664121);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Byte_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664122);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664123);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Byte_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664124);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664125);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664126);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664127);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Byte_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664128);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664129);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664130);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664131);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664132);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664133);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664134);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664135);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664136);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664137);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt16_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664138);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664139);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt16_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664140);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664141);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664142);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664143);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt16_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664144);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664145);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664146);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664147);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664148);
			RandomListAccess.NativeMethodInfoPtr_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664149);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664150);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664151);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664152);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664153);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664154);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664155);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664156);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664157);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664158);
			RandomListAccess.NativeMethodInfoPtr_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664159);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664160);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664161);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664162);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664163);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664164);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664165);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664166);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664167);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664168);
			RandomListAccess.NativeMethodInfoPtr_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664169);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664170);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664171);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664172);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664173);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664174);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664175);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664176);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664177);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664178);
			RandomListAccess.NativeMethodInfoPtr_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664179);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664180);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664181);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664182);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664183);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664184);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664185);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664186);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664187);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664188);
			RandomListAccess.NativeMethodInfoPtr_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664189);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664190);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664191);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664192);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664193);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664194);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664195);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664196);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664197);
			RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664198);
			RandomListAccess.NativeMethodInfoPtr_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664199);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664200);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664201);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664202);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664203);
			RandomListAccess.NativeMethodInfoPtr_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664204);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_SByte_Int32_IRandom_Il2CppStructArray_1_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664205);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_SByte_Int32_IRandom_Int32_Il2CppStructArray_1_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664206);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_SByte_Int32_IRandom_Int32_Func_2_Int32_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664207);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IRandom_IList_1_TElement_Il2CppStructArray_1_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664208);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664209);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IRandom_IList_1_TElement_Func_2_Int32_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664210);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664211);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IList_1_TElement_IRandom_Func_2_Int32_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664212);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Byte_UInt32_IRandom_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664213);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Byte_UInt32_IRandom_Int32_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664214);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Byte_UInt32_IRandom_Int32_Func_2_Int32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664215);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IRandom_IList_1_TElement_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664216);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664217);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IRandom_IList_1_TElement_Func_2_Int32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664218);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664219);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IList_1_TElement_IRandom_Func_2_Int32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664220);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int16_Int32_IRandom_Il2CppStructArray_1_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664221);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int16_Int32_IRandom_Int32_Il2CppStructArray_1_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664222);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int16_Int32_IRandom_Int32_Func_2_Int32_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664223);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IRandom_IList_1_TElement_Il2CppStructArray_1_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664224);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664225);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IRandom_IList_1_TElement_Func_2_Int32_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664226);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664227);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664228);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt16_UInt32_IRandom_Il2CppStructArray_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664229);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt16_UInt32_IRandom_Int32_Il2CppStructArray_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664230);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt16_UInt32_IRandom_Int32_Func_2_Int32_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664231);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664232);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664233);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IRandom_IList_1_TElement_Func_2_Int32_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664234);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664235);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IList_1_TElement_IRandom_Func_2_Int32_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664236);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int32_Int32_IRandom_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664237);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int32_Int32_IRandom_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664238);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int32_Int32_IRandom_Int32_Func_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664239);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664240);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664241);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IRandom_IList_1_TElement_Func_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664242);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664243);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664244);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt32_UInt32_IRandom_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664245);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt32_UInt32_IRandom_Int32_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664246);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt32_UInt32_IRandom_Int32_Func_2_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664247);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664248);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664249);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IRandom_IList_1_TElement_Func_2_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664250);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664251);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IList_1_TElement_IRandom_Func_2_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664252);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int64_Int64_IRandom_Il2CppStructArray_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664253);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int64_Int64_IRandom_Int32_Il2CppStructArray_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664254);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int64_Int64_IRandom_Int32_Func_2_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664255);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664256);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664257);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IRandom_IList_1_TElement_Func_2_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664258);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664259);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IList_1_TElement_IRandom_Func_2_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664260);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt64_UInt64_IRandom_Il2CppStructArray_1_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664261);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt64_UInt64_IRandom_Int32_Il2CppStructArray_1_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664262);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt64_UInt64_IRandom_Int32_Func_2_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664263);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664264);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664265);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IRandom_IList_1_TElement_Func_2_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664266);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664267);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IList_1_TElement_IRandom_Func_2_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664268);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Single_Single_IRandom_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664269);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Single_Single_IRandom_Int32_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664270);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Single_Single_IRandom_Int32_Func_2_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664271);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664272);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664273);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IRandom_IList_1_TElement_Func_2_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664274);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664275);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IList_1_TElement_IRandom_Func_2_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664276);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Double_Double_IRandom_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664277);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Double_Double_IRandom_Int32_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664278);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Double_Double_IRandom_Int32_Func_2_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664279);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664280);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664281);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IRandom_IList_1_TElement_Func_2_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664282);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664283);
			RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IList_1_TElement_IRandom_Func_2_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, 100664284);
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00002F24 File Offset: 0x00001124
		public RandomListAccess(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002F9 RID: 761
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Il2CppStructArray_1_SByte_0;

		// Token: 0x040002FA RID: 762
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Il2CppStructArray_1_SByte_Il2CppStructArray_1_Int32_0;

		// Token: 0x040002FB RID: 763
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Func_2_Int32_SByte_0;

		// Token: 0x040002FC RID: 764
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Il2CppStructArray_1_Byte_0;

		// Token: 0x040002FD RID: 765
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Il2CppStructArray_1_Byte_Il2CppStructArray_1_UInt32_0;

		// Token: 0x040002FE RID: 766
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Func_2_Int32_Byte_0;

		// Token: 0x040002FF RID: 767
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Il2CppStructArray_1_Int16_0;

		// Token: 0x04000300 RID: 768
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Il2CppStructArray_1_Int16_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000301 RID: 769
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Func_2_Int32_Int16_0;

		// Token: 0x04000302 RID: 770
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Il2CppStructArray_1_UInt16_0;

		// Token: 0x04000303 RID: 771
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Il2CppStructArray_1_UInt16_Il2CppStructArray_1_UInt32_0;

		// Token: 0x04000304 RID: 772
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Func_2_Int32_UInt16_0;

		// Token: 0x04000305 RID: 773
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000306 RID: 774
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000307 RID: 775
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_Int32_Int32_Func_2_Int32_Int32_0;

		// Token: 0x04000308 RID: 776
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Il2CppStructArray_1_UInt32_0;

		// Token: 0x04000309 RID: 777
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Il2CppStructArray_1_UInt32_Il2CppStructArray_1_UInt32_0;

		// Token: 0x0400030A RID: 778
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_UInt32_Int32_Func_2_Int32_UInt32_0;

		// Token: 0x0400030B RID: 779
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_Int64_Int32_Il2CppStructArray_1_Int64_0;

		// Token: 0x0400030C RID: 780
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_Int64_Int32_Il2CppStructArray_1_Int64_Il2CppStructArray_1_Int64_0;

		// Token: 0x0400030D RID: 781
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_Int64_Int32_Func_2_Int32_Int64_0;

		// Token: 0x0400030E RID: 782
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_UInt64_Int32_Il2CppStructArray_1_UInt64_0;

		// Token: 0x0400030F RID: 783
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_UInt64_Int32_Il2CppStructArray_1_UInt64_Il2CppStructArray_1_UInt64_0;

		// Token: 0x04000310 RID: 784
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_UInt64_Int32_Func_2_Int32_UInt64_0;

		// Token: 0x04000311 RID: 785
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_Single_Int32_Il2CppStructArray_1_Single_0;

		// Token: 0x04000312 RID: 786
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_Single_Int32_Il2CppStructArray_1_Single_Il2CppStructArray_1_UInt32_0;

		// Token: 0x04000313 RID: 787
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_Single_Int32_Func_2_Int32_Single_0;

		// Token: 0x04000314 RID: 788
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_Double_Int32_Il2CppStructArray_1_Double_0;

		// Token: 0x04000315 RID: 789
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_Double_Int32_Il2CppStructArray_1_Double_Il2CppStructArray_1_UInt64_0;

		// Token: 0x04000316 RID: 790
		private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Private_Static_Double_Int32_Func_2_Int32_Double_0;

		// Token: 0x04000317 RID: 791
		private static readonly IntPtr NativeMethodInfoPtr_Index_Public_Static_Int32_IRandom_Int32_0;

		// Token: 0x04000318 RID: 792
		private static readonly IntPtr NativeMethodInfoPtr_Index_Public_Static_UInt32_IRandom_UInt32_0;

		// Token: 0x04000319 RID: 793
		private static readonly IntPtr NativeMethodInfoPtr_Index_Public_Static_Int64_IRandom_Int64_0;

		// Token: 0x0400031A RID: 794
		private static readonly IntPtr NativeMethodInfoPtr_Index_Public_Static_UInt64_IRandom_UInt64_0;

		// Token: 0x0400031B RID: 795
		private static readonly IntPtr NativeMethodInfoPtr_Index_Public_Static_Int32_IRandom_IList_1_TElement_0;

		// Token: 0x0400031C RID: 796
		private static readonly IntPtr NativeMethodInfoPtr_RandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_0;

		// Token: 0x0400031D RID: 797
		private static readonly IntPtr NativeMethodInfoPtr_Element_Public_Static_TElement_IRandom_IList_1_TElement_0;

		// Token: 0x0400031E RID: 798
		private static readonly IntPtr NativeMethodInfoPtr_RandomElement_Public_Static_TElement_IList_1_TElement_IRandom_0;

		// Token: 0x0400031F RID: 799
		private static readonly IntPtr NativeMethodInfoPtr_MakeIndexGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0;

		// Token: 0x04000320 RID: 800
		private static readonly IntPtr NativeMethodInfoPtr_MakeIndexGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_0;

		// Token: 0x04000321 RID: 801
		private static readonly IntPtr NativeMethodInfoPtr_MakeIndexGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_0;

		// Token: 0x04000322 RID: 802
		private static readonly IntPtr NativeMethodInfoPtr_MakeIndexGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_0;

		// Token: 0x04000323 RID: 803
		private static readonly IntPtr NativeMethodInfoPtr_MakeIndexGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_IList_1_TElement_0;

		// Token: 0x04000324 RID: 804
		private static readonly IntPtr NativeMethodInfoPtr_MakeElementGenerator_Public_Static_IElementGenerator_1_TElement_IRandom_IList_1_TElement_0;

		// Token: 0x04000325 RID: 805
		private static readonly IntPtr NativeMethodInfoPtr_MakeRandomIndexGenerator_Public_Static_IRangeGenerator_1_Int32_IList_1_TElement_IRandom_0;

		// Token: 0x04000326 RID: 806
		private static readonly IntPtr NativeMethodInfoPtr_MakeRandomElementGenerator_Public_Static_IElementGenerator_1_TElement_IList_1_TElement_IRandom_0;

		// Token: 0x04000327 RID: 807
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_SByte_0;

		// Token: 0x04000328 RID: 808
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_SByte_0;

		// Token: 0x04000329 RID: 809
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_SByte_Int32_0;

		// Token: 0x0400032A RID: 810
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_SByte_Int32_0;

		// Token: 0x0400032B RID: 811
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_SByte_0;

		// Token: 0x0400032C RID: 812
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_SByte_Int32_0;

		// Token: 0x0400032D RID: 813
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_0;

		// Token: 0x0400032E RID: 814
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_Int32_0;

		// Token: 0x0400032F RID: 815
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_SByte_0;

		// Token: 0x04000330 RID: 816
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_SByte_Int32_0;

		// Token: 0x04000331 RID: 817
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000332 RID: 818
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000333 RID: 819
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Byte_UInt32_0;

		// Token: 0x04000334 RID: 820
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Byte_UInt32_0;

		// Token: 0x04000335 RID: 821
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Byte_0;

		// Token: 0x04000336 RID: 822
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Byte_UInt32_0;

		// Token: 0x04000337 RID: 823
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000338 RID: 824
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_UInt32_0;

		// Token: 0x04000339 RID: 825
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Byte_0;

		// Token: 0x0400033A RID: 826
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Byte_UInt32_0;

		// Token: 0x0400033B RID: 827
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int16_0;

		// Token: 0x0400033C RID: 828
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int16_0;

		// Token: 0x0400033D RID: 829
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int16_Int32_0;

		// Token: 0x0400033E RID: 830
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int16_Int32_0;

		// Token: 0x0400033F RID: 831
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Int16_0;

		// Token: 0x04000340 RID: 832
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Int16_Int32_0;

		// Token: 0x04000341 RID: 833
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_0;

		// Token: 0x04000342 RID: 834
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_Int32_0;

		// Token: 0x04000343 RID: 835
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int16_0;

		// Token: 0x04000344 RID: 836
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int16_Int32_0;

		// Token: 0x04000345 RID: 837
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt16_0;

		// Token: 0x04000346 RID: 838
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt16_0;

		// Token: 0x04000347 RID: 839
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt16_UInt32_0;

		// Token: 0x04000348 RID: 840
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt16_UInt32_0;

		// Token: 0x04000349 RID: 841
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_UInt16_0;

		// Token: 0x0400034A RID: 842
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_UInt16_UInt32_0;

		// Token: 0x0400034B RID: 843
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_0;

		// Token: 0x0400034C RID: 844
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_UInt32_0;

		// Token: 0x0400034D RID: 845
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt16_0;

		// Token: 0x0400034E RID: 846
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt16_UInt32_0;

		// Token: 0x0400034F RID: 847
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000350 RID: 848
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000351 RID: 849
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int32_Int32_0;

		// Token: 0x04000352 RID: 850
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int32_Int32_0;

		// Token: 0x04000353 RID: 851
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Int32_0;

		// Token: 0x04000354 RID: 852
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Int32_Int32_0;

		// Token: 0x04000355 RID: 853
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int32_Int32_0;

		// Token: 0x04000356 RID: 854
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int32_Int32_0;

		// Token: 0x04000357 RID: 855
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000358 RID: 856
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_Int32_0;

		// Token: 0x04000359 RID: 857
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int32_0;

		// Token: 0x0400035A RID: 858
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int32_Int32_0;

		// Token: 0x0400035B RID: 859
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_Int32_0;

		// Token: 0x0400035C RID: 860
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt32_0;

		// Token: 0x0400035D RID: 861
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt32_0;

		// Token: 0x0400035E RID: 862
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt32_UInt32_0;

		// Token: 0x0400035F RID: 863
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt32_UInt32_0;

		// Token: 0x04000360 RID: 864
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_UInt32_0;

		// Token: 0x04000361 RID: 865
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_UInt32_UInt32_0;

		// Token: 0x04000362 RID: 866
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt32_UInt32_0;

		// Token: 0x04000363 RID: 867
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt32_UInt32_0;

		// Token: 0x04000364 RID: 868
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_0;

		// Token: 0x04000365 RID: 869
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_UInt32_0;

		// Token: 0x04000366 RID: 870
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt32_0;

		// Token: 0x04000367 RID: 871
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt32_UInt32_0;

		// Token: 0x04000368 RID: 872
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_UInt32_0;

		// Token: 0x04000369 RID: 873
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int64_0;

		// Token: 0x0400036A RID: 874
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int64_0;

		// Token: 0x0400036B RID: 875
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int64_Int64_0;

		// Token: 0x0400036C RID: 876
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int64_Int64_0;

		// Token: 0x0400036D RID: 877
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Int64_0;

		// Token: 0x0400036E RID: 878
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Int64_Int64_0;

		// Token: 0x0400036F RID: 879
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Il2CppStructArray_1_Int64_Int64_0;

		// Token: 0x04000370 RID: 880
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Int64_Int64_0;

		// Token: 0x04000371 RID: 881
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_0;

		// Token: 0x04000372 RID: 882
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_Int64_0;

		// Token: 0x04000373 RID: 883
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int64_0;

		// Token: 0x04000374 RID: 884
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int64_Int64_0;

		// Token: 0x04000375 RID: 885
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_Int64_0;

		// Token: 0x04000376 RID: 886
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt64_0;

		// Token: 0x04000377 RID: 887
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt64_0;

		// Token: 0x04000378 RID: 888
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt64_UInt64_0;

		// Token: 0x04000379 RID: 889
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt64_UInt64_0;

		// Token: 0x0400037A RID: 890
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_UInt64_0;

		// Token: 0x0400037B RID: 891
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_UInt64_UInt64_0;

		// Token: 0x0400037C RID: 892
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Il2CppStructArray_1_UInt64_UInt64_0;

		// Token: 0x0400037D RID: 893
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_UInt64_UInt64_0;

		// Token: 0x0400037E RID: 894
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_0;

		// Token: 0x0400037F RID: 895
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_UInt64_0;

		// Token: 0x04000380 RID: 896
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt64_0;

		// Token: 0x04000381 RID: 897
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt64_UInt64_0;

		// Token: 0x04000382 RID: 898
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_UInt64_0;

		// Token: 0x04000383 RID: 899
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Single_0;

		// Token: 0x04000384 RID: 900
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Single_0;

		// Token: 0x04000385 RID: 901
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Single_Single_0;

		// Token: 0x04000386 RID: 902
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Single_Single_0;

		// Token: 0x04000387 RID: 903
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Single_0;

		// Token: 0x04000388 RID: 904
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Single_Single_0;

		// Token: 0x04000389 RID: 905
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Il2CppStructArray_1_Single_Single_0;

		// Token: 0x0400038A RID: 906
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Single_Single_0;

		// Token: 0x0400038B RID: 907
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_0;

		// Token: 0x0400038C RID: 908
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_Single_0;

		// Token: 0x0400038D RID: 909
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Single_0;

		// Token: 0x0400038E RID: 910
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Single_Single_0;

		// Token: 0x0400038F RID: 911
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_Single_0;

		// Token: 0x04000390 RID: 912
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Double_0;

		// Token: 0x04000391 RID: 913
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Double_0;

		// Token: 0x04000392 RID: 914
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Il2CppStructArray_1_Double_Double_0;

		// Token: 0x04000393 RID: 915
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Double_Double_0;

		// Token: 0x04000394 RID: 916
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Double_0;

		// Token: 0x04000395 RID: 917
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndex_Public_Static_Int32_IRandom_Int32_Func_2_Int32_Double_Double_0;

		// Token: 0x04000396 RID: 918
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Il2CppStructArray_1_Double_Double_0;

		// Token: 0x04000397 RID: 919
		private static readonly IntPtr NativeMethodInfoPtr_WeightedIndexBinarySearch_Public_Static_Int32_IRandom_Int32_Il2CppStructArray_1_Double_Double_0;

		// Token: 0x04000398 RID: 920
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_0;

		// Token: 0x04000399 RID: 921
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_Double_0;

		// Token: 0x0400039A RID: 922
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Double_0;

		// Token: 0x0400039B RID: 923
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Double_Double_0;

		// Token: 0x0400039C RID: 924
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_Double_0;

		// Token: 0x0400039D RID: 925
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_SByte_0;

		// Token: 0x0400039E RID: 926
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_SByte_Int32_0;

		// Token: 0x0400039F RID: 927
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_SByte_0;

		// Token: 0x040003A0 RID: 928
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_SByte_Int32_0;

		// Token: 0x040003A1 RID: 929
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_0;

		// Token: 0x040003A2 RID: 930
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_Int32_0;

		// Token: 0x040003A3 RID: 931
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_SByte_0;

		// Token: 0x040003A4 RID: 932
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_SByte_Int32_0;

		// Token: 0x040003A5 RID: 933
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Byte_0;

		// Token: 0x040003A6 RID: 934
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Byte_UInt32_0;

		// Token: 0x040003A7 RID: 935
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Byte_0;

		// Token: 0x040003A8 RID: 936
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Byte_UInt32_0;

		// Token: 0x040003A9 RID: 937
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_0;

		// Token: 0x040003AA RID: 938
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_UInt32_0;

		// Token: 0x040003AB RID: 939
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Byte_0;

		// Token: 0x040003AC RID: 940
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Byte_UInt32_0;

		// Token: 0x040003AD RID: 941
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int16_0;

		// Token: 0x040003AE RID: 942
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int16_Int32_0;

		// Token: 0x040003AF RID: 943
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int16_0;

		// Token: 0x040003B0 RID: 944
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int16_Int32_0;

		// Token: 0x040003B1 RID: 945
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_0;

		// Token: 0x040003B2 RID: 946
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_Int32_0;

		// Token: 0x040003B3 RID: 947
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int16_0;

		// Token: 0x040003B4 RID: 948
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int16_Int32_0;

		// Token: 0x040003B5 RID: 949
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt16_0;

		// Token: 0x040003B6 RID: 950
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt16_UInt32_0;

		// Token: 0x040003B7 RID: 951
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt16_0;

		// Token: 0x040003B8 RID: 952
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt16_UInt32_0;

		// Token: 0x040003B9 RID: 953
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_0;

		// Token: 0x040003BA RID: 954
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_UInt32_0;

		// Token: 0x040003BB RID: 955
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt16_0;

		// Token: 0x040003BC RID: 956
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt16_UInt32_0;

		// Token: 0x040003BD RID: 957
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_0;

		// Token: 0x040003BE RID: 958
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_Int32_0;

		// Token: 0x040003BF RID: 959
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int32_0;

		// Token: 0x040003C0 RID: 960
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int32_Int32_0;

		// Token: 0x040003C1 RID: 961
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_Int32_0;

		// Token: 0x040003C2 RID: 962
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_0;

		// Token: 0x040003C3 RID: 963
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_Int32_0;

		// Token: 0x040003C4 RID: 964
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int32_0;

		// Token: 0x040003C5 RID: 965
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int32_Int32_0;

		// Token: 0x040003C6 RID: 966
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_Int32_0;

		// Token: 0x040003C7 RID: 967
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_0;

		// Token: 0x040003C8 RID: 968
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_UInt32_0;

		// Token: 0x040003C9 RID: 969
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt32_0;

		// Token: 0x040003CA RID: 970
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt32_UInt32_0;

		// Token: 0x040003CB RID: 971
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_UInt32_0;

		// Token: 0x040003CC RID: 972
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_0;

		// Token: 0x040003CD RID: 973
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_UInt32_0;

		// Token: 0x040003CE RID: 974
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt32_0;

		// Token: 0x040003CF RID: 975
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt32_UInt32_0;

		// Token: 0x040003D0 RID: 976
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_UInt32_0;

		// Token: 0x040003D1 RID: 977
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_0;

		// Token: 0x040003D2 RID: 978
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_Int64_0;

		// Token: 0x040003D3 RID: 979
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int64_0;

		// Token: 0x040003D4 RID: 980
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int64_Int64_0;

		// Token: 0x040003D5 RID: 981
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_Int64_0;

		// Token: 0x040003D6 RID: 982
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_0;

		// Token: 0x040003D7 RID: 983
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_Int64_0;

		// Token: 0x040003D8 RID: 984
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int64_0;

		// Token: 0x040003D9 RID: 985
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int64_Int64_0;

		// Token: 0x040003DA RID: 986
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_Int64_0;

		// Token: 0x040003DB RID: 987
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_0;

		// Token: 0x040003DC RID: 988
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_UInt64_0;

		// Token: 0x040003DD RID: 989
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt64_0;

		// Token: 0x040003DE RID: 990
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt64_UInt64_0;

		// Token: 0x040003DF RID: 991
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_UInt64_0;

		// Token: 0x040003E0 RID: 992
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_0;

		// Token: 0x040003E1 RID: 993
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_UInt64_0;

		// Token: 0x040003E2 RID: 994
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt64_0;

		// Token: 0x040003E3 RID: 995
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt64_UInt64_0;

		// Token: 0x040003E4 RID: 996
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_UInt64_0;

		// Token: 0x040003E5 RID: 997
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_0;

		// Token: 0x040003E6 RID: 998
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_Single_0;

		// Token: 0x040003E7 RID: 999
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Single_0;

		// Token: 0x040003E8 RID: 1000
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Single_Single_0;

		// Token: 0x040003E9 RID: 1001
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_Single_0;

		// Token: 0x040003EA RID: 1002
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_0;

		// Token: 0x040003EB RID: 1003
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_Single_0;

		// Token: 0x040003EC RID: 1004
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Single_0;

		// Token: 0x040003ED RID: 1005
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Single_Single_0;

		// Token: 0x040003EE RID: 1006
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_Single_0;

		// Token: 0x040003EF RID: 1007
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_0;

		// Token: 0x040003F0 RID: 1008
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_Double_0;

		// Token: 0x040003F1 RID: 1009
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Double_0;

		// Token: 0x040003F2 RID: 1010
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Double_Double_0;

		// Token: 0x040003F3 RID: 1011
		private static readonly IntPtr NativeMethodInfoPtr_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_Double_0;

		// Token: 0x040003F4 RID: 1012
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_0;

		// Token: 0x040003F5 RID: 1013
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_Double_0;

		// Token: 0x040003F6 RID: 1014
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Double_0;

		// Token: 0x040003F7 RID: 1015
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Double_Double_0;

		// Token: 0x040003F8 RID: 1016
		private static readonly IntPtr NativeMethodInfoPtr_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_Double_0;

		// Token: 0x040003F9 RID: 1017
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_SByte_Int32_IRandom_Il2CppStructArray_1_SByte_0;

		// Token: 0x040003FA RID: 1018
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_SByte_Int32_IRandom_Int32_Il2CppStructArray_1_SByte_0;

		// Token: 0x040003FB RID: 1019
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_SByte_Int32_IRandom_Int32_Func_2_Int32_SByte_0;

		// Token: 0x040003FC RID: 1020
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IRandom_IList_1_TElement_Il2CppStructArray_1_SByte_0;

		// Token: 0x040003FD RID: 1021
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_SByte_0;

		// Token: 0x040003FE RID: 1022
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IRandom_IList_1_TElement_Func_2_Int32_SByte_0;

		// Token: 0x040003FF RID: 1023
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_0;

		// Token: 0x04000400 RID: 1024
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IList_1_TElement_IRandom_Func_2_Int32_SByte_0;

		// Token: 0x04000401 RID: 1025
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Byte_UInt32_IRandom_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000402 RID: 1026
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Byte_UInt32_IRandom_Int32_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000403 RID: 1027
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Byte_UInt32_IRandom_Int32_Func_2_Int32_Byte_0;

		// Token: 0x04000404 RID: 1028
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IRandom_IList_1_TElement_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000405 RID: 1029
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000406 RID: 1030
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IRandom_IList_1_TElement_Func_2_Int32_Byte_0;

		// Token: 0x04000407 RID: 1031
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000408 RID: 1032
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IList_1_TElement_IRandom_Func_2_Int32_Byte_0;

		// Token: 0x04000409 RID: 1033
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int16_Int32_IRandom_Il2CppStructArray_1_Int16_0;

		// Token: 0x0400040A RID: 1034
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int16_Int32_IRandom_Int32_Il2CppStructArray_1_Int16_0;

		// Token: 0x0400040B RID: 1035
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int16_Int32_IRandom_Int32_Func_2_Int32_Int16_0;

		// Token: 0x0400040C RID: 1036
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IRandom_IList_1_TElement_Il2CppStructArray_1_Int16_0;

		// Token: 0x0400040D RID: 1037
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int16_0;

		// Token: 0x0400040E RID: 1038
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IRandom_IList_1_TElement_Func_2_Int32_Int16_0;

		// Token: 0x0400040F RID: 1039
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_0;

		// Token: 0x04000410 RID: 1040
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int16_0;

		// Token: 0x04000411 RID: 1041
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt16_UInt32_IRandom_Il2CppStructArray_1_UInt16_0;

		// Token: 0x04000412 RID: 1042
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt16_UInt32_IRandom_Int32_Il2CppStructArray_1_UInt16_0;

		// Token: 0x04000413 RID: 1043
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt16_UInt32_IRandom_Int32_Func_2_Int32_UInt16_0;

		// Token: 0x04000414 RID: 1044
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt16_0;

		// Token: 0x04000415 RID: 1045
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt16_0;

		// Token: 0x04000416 RID: 1046
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IRandom_IList_1_TElement_Func_2_Int32_UInt16_0;

		// Token: 0x04000417 RID: 1047
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_0;

		// Token: 0x04000418 RID: 1048
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IList_1_TElement_IRandom_Func_2_Int32_UInt16_0;

		// Token: 0x04000419 RID: 1049
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int32_Int32_IRandom_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400041A RID: 1050
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int32_Int32_IRandom_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400041B RID: 1051
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int32_Int32_IRandom_Int32_Func_2_Int32_Int32_0;

		// Token: 0x0400041C RID: 1052
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400041D RID: 1053
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400041E RID: 1054
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IRandom_IList_1_TElement_Func_2_Int32_Int32_0;

		// Token: 0x0400041F RID: 1055
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000420 RID: 1056
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int32_0;

		// Token: 0x04000421 RID: 1057
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt32_UInt32_IRandom_Il2CppStructArray_1_UInt32_0;

		// Token: 0x04000422 RID: 1058
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt32_UInt32_IRandom_Int32_Il2CppStructArray_1_UInt32_0;

		// Token: 0x04000423 RID: 1059
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt32_UInt32_IRandom_Int32_Func_2_Int32_UInt32_0;

		// Token: 0x04000424 RID: 1060
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_0;

		// Token: 0x04000425 RID: 1061
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt32_0;

		// Token: 0x04000426 RID: 1062
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IRandom_IList_1_TElement_Func_2_Int32_UInt32_0;

		// Token: 0x04000427 RID: 1063
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_0;

		// Token: 0x04000428 RID: 1064
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IList_1_TElement_IRandom_Func_2_Int32_UInt32_0;

		// Token: 0x04000429 RID: 1065
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int64_Int64_IRandom_Il2CppStructArray_1_Int64_0;

		// Token: 0x0400042A RID: 1066
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int64_Int64_IRandom_Int32_Il2CppStructArray_1_Int64_0;

		// Token: 0x0400042B RID: 1067
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Int64_Int64_IRandom_Int32_Func_2_Int32_Int64_0;

		// Token: 0x0400042C RID: 1068
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_0;

		// Token: 0x0400042D RID: 1069
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int64_0;

		// Token: 0x0400042E RID: 1070
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IRandom_IList_1_TElement_Func_2_Int32_Int64_0;

		// Token: 0x0400042F RID: 1071
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_0;

		// Token: 0x04000430 RID: 1072
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IList_1_TElement_IRandom_Func_2_Int32_Int64_0;

		// Token: 0x04000431 RID: 1073
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt64_UInt64_IRandom_Il2CppStructArray_1_UInt64_0;

		// Token: 0x04000432 RID: 1074
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt64_UInt64_IRandom_Int32_Il2CppStructArray_1_UInt64_0;

		// Token: 0x04000433 RID: 1075
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_UInt64_UInt64_IRandom_Int32_Func_2_Int32_UInt64_0;

		// Token: 0x04000434 RID: 1076
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_0;

		// Token: 0x04000435 RID: 1077
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt64_0;

		// Token: 0x04000436 RID: 1078
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IRandom_IList_1_TElement_Func_2_Int32_UInt64_0;

		// Token: 0x04000437 RID: 1079
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_0;

		// Token: 0x04000438 RID: 1080
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IList_1_TElement_IRandom_Func_2_Int32_UInt64_0;

		// Token: 0x04000439 RID: 1081
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Single_Single_IRandom_Il2CppStructArray_1_Single_0;

		// Token: 0x0400043A RID: 1082
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Single_Single_IRandom_Int32_Il2CppStructArray_1_Single_0;

		// Token: 0x0400043B RID: 1083
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Single_Single_IRandom_Int32_Func_2_Int32_Single_0;

		// Token: 0x0400043C RID: 1084
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_0;

		// Token: 0x0400043D RID: 1085
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Single_0;

		// Token: 0x0400043E RID: 1086
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IRandom_IList_1_TElement_Func_2_Int32_Single_0;

		// Token: 0x0400043F RID: 1087
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_0;

		// Token: 0x04000440 RID: 1088
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IList_1_TElement_IRandom_Func_2_Int32_Single_0;

		// Token: 0x04000441 RID: 1089
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Double_Double_IRandom_Il2CppStructArray_1_Double_0;

		// Token: 0x04000442 RID: 1090
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Double_Double_IRandom_Int32_Il2CppStructArray_1_Double_0;

		// Token: 0x04000443 RID: 1091
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedIndexGenerator_Public_Static_IWeightedIndexGenerator_2_Double_Double_IRandom_Int32_Func_2_Int32_Double_0;

		// Token: 0x04000444 RID: 1092
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_0;

		// Token: 0x04000445 RID: 1093
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Double_0;

		// Token: 0x04000446 RID: 1094
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IRandom_IList_1_TElement_Func_2_Int32_Double_0;

		// Token: 0x04000447 RID: 1095
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_0;

		// Token: 0x04000448 RID: 1096
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IList_1_TElement_IRandom_Func_2_Int32_Double_0;

		// Token: 0x0200006B RID: 107
		public class VariableLengthArrayIndexGenerator<TElement> : Object
		{
			// Token: 0x0600054F RID: 1359 RVA: 0x0002907C File Offset: 0x0002727C
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VariableLengthArrayIndexGenerator(IRandom random, Il2CppArrayBase<TElement> array)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.VariableLengthArrayIndexGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.VariableLengthArrayIndexGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppArrayBase_1_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000550 RID: 1360 RVA: 0x000290F8 File Offset: 0x000272F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980087, XrefRangeEnd = 980089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.VariableLengthArrayIndexGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000551 RID: 1361 RVA: 0x00029148 File Offset: 0x00027348
			// Note: this type is marked as 'beforefieldinit'.
			static VariableLengthArrayIndexGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.VariableLengthArrayIndexGenerator<TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "VariableLengthArrayIndexGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.VariableLengthArrayIndexGenerator<TElement>>.NativeClassPtr);
				RandomListAccess.VariableLengthArrayIndexGenerator<TElement>.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomListAccess.VariableLengthArrayIndexGenerator<TElement>>.NativeClassPtr, "_random");
				RandomListAccess.VariableLengthArrayIndexGenerator<TElement>.NativeFieldInfoPtr__array = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomListAccess.VariableLengthArrayIndexGenerator<TElement>>.NativeClassPtr, "_array");
				RandomListAccess.VariableLengthArrayIndexGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppArrayBase_1_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.VariableLengthArrayIndexGenerator<TElement>>.NativeClassPtr, 100664285);
				RandomListAccess.VariableLengthArrayIndexGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.VariableLengthArrayIndexGenerator<TElement>>.NativeClassPtr, 100664286);
			}

			// Token: 0x06000552 RID: 1362 RVA: 0x00002F24 File Offset: 0x00001124
			public VariableLengthArrayIndexGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000067 RID: 103
			// (get) Token: 0x06000553 RID: 1363 RVA: 0x00029200 File Offset: 0x00027400
			// (set) Token: 0x06000554 RID: 1364 RVA: 0x00029234 File Offset: 0x00027434
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.VariableLengthArrayIndexGenerator<TElement>.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.VariableLengthArrayIndexGenerator<TElement>.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000068 RID: 104
			// (get) Token: 0x06000555 RID: 1365 RVA: 0x0002925C File Offset: 0x0002745C
			// (set) Token: 0x06000556 RID: 1366 RVA: 0x00029285 File Offset: 0x00027485
			public unsafe Il2CppArrayBase<TElement> _array
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.VariableLengthArrayIndexGenerator<TElement>.NativeFieldInfoPtr__array);
					return Il2CppArrayBase<TElement>.WrapNativeGenericArrayPointer(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.VariableLengthArrayIndexGenerator<TElement>.NativeFieldInfoPtr__array), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000449 RID: 1097
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x0400044A RID: 1098
			private static readonly IntPtr NativeFieldInfoPtr__array;

			// Token: 0x0400044B RID: 1099
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppArrayBase_1_TElement_0;

			// Token: 0x0400044C RID: 1100
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x0200006C RID: 108
		public class VariableLengthListIndexGenerator<TElement> : Object
		{
			// Token: 0x06000557 RID: 1367 RVA: 0x000292AC File Offset: 0x000274AC
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VariableLengthListIndexGenerator(IRandom random, IList<TElement> list)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.VariableLengthListIndexGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.VariableLengthListIndexGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000558 RID: 1368 RVA: 0x00029328 File Offset: 0x00027528
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980089, XrefRangeEnd = 980093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.VariableLengthListIndexGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000559 RID: 1369 RVA: 0x00029378 File Offset: 0x00027578
			// Note: this type is marked as 'beforefieldinit'.
			static VariableLengthListIndexGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.VariableLengthListIndexGenerator<TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "VariableLengthListIndexGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.VariableLengthListIndexGenerator<TElement>>.NativeClassPtr);
				RandomListAccess.VariableLengthListIndexGenerator<TElement>.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomListAccess.VariableLengthListIndexGenerator<TElement>>.NativeClassPtr, "_random");
				RandomListAccess.VariableLengthListIndexGenerator<TElement>.NativeFieldInfoPtr__list = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomListAccess.VariableLengthListIndexGenerator<TElement>>.NativeClassPtr, "_list");
				RandomListAccess.VariableLengthListIndexGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.VariableLengthListIndexGenerator<TElement>>.NativeClassPtr, 100664287);
				RandomListAccess.VariableLengthListIndexGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.VariableLengthListIndexGenerator<TElement>>.NativeClassPtr, 100664288);
			}

			// Token: 0x0600055A RID: 1370 RVA: 0x00002F24 File Offset: 0x00001124
			public VariableLengthListIndexGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000069 RID: 105
			// (get) Token: 0x0600055B RID: 1371 RVA: 0x00029430 File Offset: 0x00027630
			// (set) Token: 0x0600055C RID: 1372 RVA: 0x00029464 File Offset: 0x00027664
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.VariableLengthListIndexGenerator<TElement>.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.VariableLengthListIndexGenerator<TElement>.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700006A RID: 106
			// (get) Token: 0x0600055D RID: 1373 RVA: 0x0002948C File Offset: 0x0002768C
			// (set) Token: 0x0600055E RID: 1374 RVA: 0x000294C0 File Offset: 0x000276C0
			public unsafe IList<TElement> _list
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.VariableLengthListIndexGenerator<TElement>.NativeFieldInfoPtr__list);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList<TElement>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.VariableLengthListIndexGenerator<TElement>.NativeFieldInfoPtr__list), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400044D RID: 1101
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x0400044E RID: 1102
			private static readonly IntPtr NativeFieldInfoPtr__list;

			// Token: 0x0400044F RID: 1103
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_0;

			// Token: 0x04000450 RID: 1104
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x0200006D RID: 109
		public class FixedLengthArrayElementGenerator<TElement> : Object
		{
			// Token: 0x0600055F RID: 1375 RVA: 0x000294E8 File Offset: 0x000276E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980093, XrefRangeEnd = 980098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FixedLengthArrayElementGenerator(IRandom random, Il2CppArrayBase<TElement> array)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.FixedLengthArrayElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.FixedLengthArrayElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppArrayBase_1_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000560 RID: 1376 RVA: 0x00029564 File Offset: 0x00027764
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980098, XrefRangeEnd = 980101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual TElement Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.FixedLengthArrayElementGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
			}

			// Token: 0x06000561 RID: 1377 RVA: 0x000295B4 File Offset: 0x000277B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980101, XrefRangeEnd = 980105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.FixedLengthArrayElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000562 RID: 1378 RVA: 0x00029604 File Offset: 0x00027804
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980105, XrefRangeEnd = 980108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual TElement Next(out int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.FixedLengthArrayElementGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
				}
			}

			// Token: 0x06000563 RID: 1379 RVA: 0x00029664 File Offset: 0x00027864
			// Note: this type is marked as 'beforefieldinit'.
			static FixedLengthArrayElementGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.FixedLengthArrayElementGenerator<TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "FixedLengthArrayElementGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.FixedLengthArrayElementGenerator<TElement>>.NativeClassPtr);
				RandomListAccess.FixedLengthArrayElementGenerator<TElement>.NativeFieldInfoPtr__indexGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomListAccess.FixedLengthArrayElementGenerator<TElement>>.NativeClassPtr, "_indexGenerator");
				RandomListAccess.FixedLengthArrayElementGenerator<TElement>.NativeFieldInfoPtr__array = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomListAccess.FixedLengthArrayElementGenerator<TElement>>.NativeClassPtr, "_array");
				RandomListAccess.FixedLengthArrayElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppArrayBase_1_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.FixedLengthArrayElementGenerator<TElement>>.NativeClassPtr, 100664289);
				RandomListAccess.FixedLengthArrayElementGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.FixedLengthArrayElementGenerator<TElement>>.NativeClassPtr, 100664290);
				RandomListAccess.FixedLengthArrayElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.FixedLengthArrayElementGenerator<TElement>>.NativeClassPtr, 100664291);
				RandomListAccess.FixedLengthArrayElementGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.FixedLengthArrayElementGenerator<TElement>>.NativeClassPtr, 100664292);
			}

			// Token: 0x06000564 RID: 1380 RVA: 0x00002F24 File Offset: 0x00001124
			public FixedLengthArrayElementGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700006B RID: 107
			// (get) Token: 0x06000565 RID: 1381 RVA: 0x00029744 File Offset: 0x00027944
			// (set) Token: 0x06000566 RID: 1382 RVA: 0x00029778 File Offset: 0x00027978
			public unsafe IRangeGenerator<int> _indexGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.FixedLengthArrayElementGenerator<TElement>.NativeFieldInfoPtr__indexGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.FixedLengthArrayElementGenerator<TElement>.NativeFieldInfoPtr__indexGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700006C RID: 108
			// (get) Token: 0x06000567 RID: 1383 RVA: 0x000297A0 File Offset: 0x000279A0
			// (set) Token: 0x06000568 RID: 1384 RVA: 0x000297C9 File Offset: 0x000279C9
			public unsafe Il2CppArrayBase<TElement> _array
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.FixedLengthArrayElementGenerator<TElement>.NativeFieldInfoPtr__array);
					return Il2CppArrayBase<TElement>.WrapNativeGenericArrayPointer(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.FixedLengthArrayElementGenerator<TElement>.NativeFieldInfoPtr__array), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000451 RID: 1105
			private static readonly IntPtr NativeFieldInfoPtr__indexGenerator;

			// Token: 0x04000452 RID: 1106
			private static readonly IntPtr NativeFieldInfoPtr__array;

			// Token: 0x04000453 RID: 1107
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppArrayBase_1_TElement_0;

			// Token: 0x04000454 RID: 1108
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_0;

			// Token: 0x04000455 RID: 1109
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Final_New_Int32_0;

			// Token: 0x04000456 RID: 1110
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_byref_Int32_0;
		}

		// Token: 0x0200006E RID: 110
		public class FixedLengthListElementGenerator<TElement> : Object
		{
			// Token: 0x06000569 RID: 1385 RVA: 0x000297F0 File Offset: 0x000279F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980108, XrefRangeEnd = 980115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FixedLengthListElementGenerator(IRandom random, IList<TElement> list)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.FixedLengthListElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.FixedLengthListElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600056A RID: 1386 RVA: 0x0002986C File Offset: 0x00027A6C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980115, XrefRangeEnd = 980121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual TElement Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.FixedLengthListElementGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
			}

			// Token: 0x0600056B RID: 1387 RVA: 0x000298BC File Offset: 0x00027ABC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980121, XrefRangeEnd = 980125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.FixedLengthListElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600056C RID: 1388 RVA: 0x0002990C File Offset: 0x00027B0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980125, XrefRangeEnd = 980131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual TElement Next(out int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.FixedLengthListElementGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
				}
			}

			// Token: 0x0600056D RID: 1389 RVA: 0x0002996C File Offset: 0x00027B6C
			// Note: this type is marked as 'beforefieldinit'.
			static FixedLengthListElementGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.FixedLengthListElementGenerator<TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "FixedLengthListElementGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.FixedLengthListElementGenerator<TElement>>.NativeClassPtr);
				RandomListAccess.FixedLengthListElementGenerator<TElement>.NativeFieldInfoPtr__indexGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomListAccess.FixedLengthListElementGenerator<TElement>>.NativeClassPtr, "_indexGenerator");
				RandomListAccess.FixedLengthListElementGenerator<TElement>.NativeFieldInfoPtr__list = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomListAccess.FixedLengthListElementGenerator<TElement>>.NativeClassPtr, "_list");
				RandomListAccess.FixedLengthListElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.FixedLengthListElementGenerator<TElement>>.NativeClassPtr, 100664293);
				RandomListAccess.FixedLengthListElementGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.FixedLengthListElementGenerator<TElement>>.NativeClassPtr, 100664294);
				RandomListAccess.FixedLengthListElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.FixedLengthListElementGenerator<TElement>>.NativeClassPtr, 100664295);
				RandomListAccess.FixedLengthListElementGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.FixedLengthListElementGenerator<TElement>>.NativeClassPtr, 100664296);
			}

			// Token: 0x0600056E RID: 1390 RVA: 0x00002F24 File Offset: 0x00001124
			public FixedLengthListElementGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700006D RID: 109
			// (get) Token: 0x0600056F RID: 1391 RVA: 0x00029A4C File Offset: 0x00027C4C
			// (set) Token: 0x06000570 RID: 1392 RVA: 0x00029A80 File Offset: 0x00027C80
			public unsafe IRangeGenerator<int> _indexGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.FixedLengthListElementGenerator<TElement>.NativeFieldInfoPtr__indexGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.FixedLengthListElementGenerator<TElement>.NativeFieldInfoPtr__indexGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700006E RID: 110
			// (get) Token: 0x06000571 RID: 1393 RVA: 0x00029AA8 File Offset: 0x00027CA8
			// (set) Token: 0x06000572 RID: 1394 RVA: 0x00029ADC File Offset: 0x00027CDC
			public unsafe IList<TElement> _list
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.FixedLengthListElementGenerator<TElement>.NativeFieldInfoPtr__list);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList<TElement>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.FixedLengthListElementGenerator<TElement>.NativeFieldInfoPtr__list), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000457 RID: 1111
			private static readonly IntPtr NativeFieldInfoPtr__indexGenerator;

			// Token: 0x04000458 RID: 1112
			private static readonly IntPtr NativeFieldInfoPtr__list;

			// Token: 0x04000459 RID: 1113
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_0;

			// Token: 0x0400045A RID: 1114
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_0;

			// Token: 0x0400045B RID: 1115
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Final_New_Int32_0;

			// Token: 0x0400045C RID: 1116
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_byref_Int32_0;
		}

		// Token: 0x0200006F RID: 111
		public class VariableLengthArrayElementGenerator<TElement> : Object
		{
			// Token: 0x06000573 RID: 1395 RVA: 0x00029B04 File Offset: 0x00027D04
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VariableLengthArrayElementGenerator(IRandom random, Il2CppArrayBase<TElement> array)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.VariableLengthArrayElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.VariableLengthArrayElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppArrayBase_1_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000574 RID: 1396 RVA: 0x00029B80 File Offset: 0x00027D80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980131, XrefRangeEnd = 980132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual TElement Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.VariableLengthArrayElementGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
			}

			// Token: 0x06000575 RID: 1397 RVA: 0x00029BD0 File Offset: 0x00027DD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.VariableLengthArrayElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000576 RID: 1398 RVA: 0x00029C20 File Offset: 0x00027E20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980132, XrefRangeEnd = 980133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual TElement Next(out int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.VariableLengthArrayElementGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
				}
			}

			// Token: 0x06000577 RID: 1399 RVA: 0x00029C80 File Offset: 0x00027E80
			// Note: this type is marked as 'beforefieldinit'.
			static VariableLengthArrayElementGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.VariableLengthArrayElementGenerator<TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "VariableLengthArrayElementGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.VariableLengthArrayElementGenerator<TElement>>.NativeClassPtr);
				RandomListAccess.VariableLengthArrayElementGenerator<TElement>.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomListAccess.VariableLengthArrayElementGenerator<TElement>>.NativeClassPtr, "_random");
				RandomListAccess.VariableLengthArrayElementGenerator<TElement>.NativeFieldInfoPtr__array = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomListAccess.VariableLengthArrayElementGenerator<TElement>>.NativeClassPtr, "_array");
				RandomListAccess.VariableLengthArrayElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppArrayBase_1_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.VariableLengthArrayElementGenerator<TElement>>.NativeClassPtr, 100664297);
				RandomListAccess.VariableLengthArrayElementGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.VariableLengthArrayElementGenerator<TElement>>.NativeClassPtr, 100664298);
				RandomListAccess.VariableLengthArrayElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.VariableLengthArrayElementGenerator<TElement>>.NativeClassPtr, 100664299);
				RandomListAccess.VariableLengthArrayElementGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.VariableLengthArrayElementGenerator<TElement>>.NativeClassPtr, 100664300);
			}

			// Token: 0x06000578 RID: 1400 RVA: 0x00002F24 File Offset: 0x00001124
			public VariableLengthArrayElementGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700006F RID: 111
			// (get) Token: 0x06000579 RID: 1401 RVA: 0x00029D60 File Offset: 0x00027F60
			// (set) Token: 0x0600057A RID: 1402 RVA: 0x00029D94 File Offset: 0x00027F94
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.VariableLengthArrayElementGenerator<TElement>.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.VariableLengthArrayElementGenerator<TElement>.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000070 RID: 112
			// (get) Token: 0x0600057B RID: 1403 RVA: 0x00029DBC File Offset: 0x00027FBC
			// (set) Token: 0x0600057C RID: 1404 RVA: 0x00029DE5 File Offset: 0x00027FE5
			public unsafe Il2CppArrayBase<TElement> _array
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.VariableLengthArrayElementGenerator<TElement>.NativeFieldInfoPtr__array);
					return Il2CppArrayBase<TElement>.WrapNativeGenericArrayPointer(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.VariableLengthArrayElementGenerator<TElement>.NativeFieldInfoPtr__array), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400045D RID: 1117
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x0400045E RID: 1118
			private static readonly IntPtr NativeFieldInfoPtr__array;

			// Token: 0x0400045F RID: 1119
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppArrayBase_1_TElement_0;

			// Token: 0x04000460 RID: 1120
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_0;

			// Token: 0x04000461 RID: 1121
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Final_New_Int32_0;

			// Token: 0x04000462 RID: 1122
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_byref_Int32_0;
		}

		// Token: 0x02000070 RID: 112
		public class VariableLengthListElementGenerator<TElement> : Object
		{
			// Token: 0x0600057D RID: 1405 RVA: 0x00029E0C File Offset: 0x0002800C
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VariableLengthListElementGenerator(IRandom random, IList<TElement> list)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.VariableLengthListElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.VariableLengthListElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600057E RID: 1406 RVA: 0x00029E88 File Offset: 0x00028088
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980133, XrefRangeEnd = 980139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual TElement Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.VariableLengthListElementGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
			}

			// Token: 0x0600057F RID: 1407 RVA: 0x00029ED8 File Offset: 0x000280D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.VariableLengthListElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000580 RID: 1408 RVA: 0x00029F28 File Offset: 0x00028128
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980139, XrefRangeEnd = 980145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual TElement Next(out int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.VariableLengthListElementGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
				}
			}

			// Token: 0x06000581 RID: 1409 RVA: 0x00029F88 File Offset: 0x00028188
			// Note: this type is marked as 'beforefieldinit'.
			static VariableLengthListElementGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.VariableLengthListElementGenerator<TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "VariableLengthListElementGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.VariableLengthListElementGenerator<TElement>>.NativeClassPtr);
				RandomListAccess.VariableLengthListElementGenerator<TElement>.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomListAccess.VariableLengthListElementGenerator<TElement>>.NativeClassPtr, "_random");
				RandomListAccess.VariableLengthListElementGenerator<TElement>.NativeFieldInfoPtr__list = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomListAccess.VariableLengthListElementGenerator<TElement>>.NativeClassPtr, "_list");
				RandomListAccess.VariableLengthListElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.VariableLengthListElementGenerator<TElement>>.NativeClassPtr, 100664301);
				RandomListAccess.VariableLengthListElementGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.VariableLengthListElementGenerator<TElement>>.NativeClassPtr, 100664302);
				RandomListAccess.VariableLengthListElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.VariableLengthListElementGenerator<TElement>>.NativeClassPtr, 100664303);
				RandomListAccess.VariableLengthListElementGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.VariableLengthListElementGenerator<TElement>>.NativeClassPtr, 100664304);
			}

			// Token: 0x06000582 RID: 1410 RVA: 0x00002F24 File Offset: 0x00001124
			public VariableLengthListElementGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000071 RID: 113
			// (get) Token: 0x06000583 RID: 1411 RVA: 0x0002A068 File Offset: 0x00028268
			// (set) Token: 0x06000584 RID: 1412 RVA: 0x0002A09C File Offset: 0x0002829C
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.VariableLengthListElementGenerator<TElement>.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.VariableLengthListElementGenerator<TElement>.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000072 RID: 114
			// (get) Token: 0x06000585 RID: 1413 RVA: 0x0002A0C4 File Offset: 0x000282C4
			// (set) Token: 0x06000586 RID: 1414 RVA: 0x0002A0F8 File Offset: 0x000282F8
			public unsafe IList<TElement> _list
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.VariableLengthListElementGenerator<TElement>.NativeFieldInfoPtr__list);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList<TElement>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.VariableLengthListElementGenerator<TElement>.NativeFieldInfoPtr__list), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000463 RID: 1123
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x04000464 RID: 1124
			private static readonly IntPtr NativeFieldInfoPtr__list;

			// Token: 0x04000465 RID: 1125
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_0;

			// Token: 0x04000466 RID: 1126
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_0;

			// Token: 0x04000467 RID: 1127
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Final_New_Int32_0;

			// Token: 0x04000468 RID: 1128
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_byref_Int32_0;
		}

		// Token: 0x02000071 RID: 113
		public class WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum> : Object
		{
			// Token: 0x06000587 RID: 1415 RVA: 0x0002A120 File Offset: 0x00028320
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980145, XrefRangeEnd = 980197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WeightedIndexGeneratorBase(IRandom random, int elementCount, Il2CppArrayBase<TWeight> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr__ctor_Protected_Void_IRandom_Int32_Il2CppArrayBase_1_TWeight_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000588 RID: 1416 RVA: 0x0002A1B0 File Offset: 0x000283B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980197, XrefRangeEnd = 980230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WeightedIndexGeneratorBase(IRandom random, int elementCount, Func<int, TWeight> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_TWeight_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000589 RID: 1417 RVA: 0x0002A240 File Offset: 0x00028440
			[CallerCount(0)]
			public unsafe virtual void SumWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_SumWeights_Protected_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000079 RID: 121
			// (get) Token: 0x0600058A RID: 1418 RVA: 0x0002A290 File Offset: 0x00028490
			public unsafe virtual TWeightSum weightSum
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_get_weightSum_Public_Virtual_Final_New_get_TWeightSum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TWeightSum>(intPtr, false, true);
				}
			}

			// Token: 0x0600058B RID: 1419 RVA: 0x0002A2E0 File Offset: 0x000284E0
			[CallerCount(0)]
			public unsafe virtual int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_NextIndex_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600058C RID: 1420 RVA: 0x0002A33C File Offset: 0x0002853C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980230, XrefRangeEnd = 980273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void UpdateWeights(Il2CppArrayBase<TWeight> weights)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(weights);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Virtual_New_Void_Il2CppArrayBase_1_TWeight_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600058D RID: 1421 RVA: 0x0002A3A0 File Offset: 0x000285A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980273, XrefRangeEnd = 980304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void UpdateWeights(int elementCount, Func<int, TWeight> weightsAccessor)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref elementCount;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Virtual_New_Void_Int32_Func_2_Int32_TWeight_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600058E RID: 1422 RVA: 0x0002A418 File Offset: 0x00028618
			// Note: this type is marked as 'beforefieldinit'.
			static WeightedIndexGeneratorBase()
			{
				Il2CppClassPointerStore<RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "WeightedIndexGeneratorBase`3"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TWeight>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TWeightSum>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TCumulativeWeightSum>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr);
				RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, "_random");
				RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeFieldInfoPtr__weightSum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, "_weightSum");
				RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeFieldInfoPtr__elementCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, "_elementCount");
				RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeFieldInfoPtr__weights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, "_weights");
				RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeFieldInfoPtr__cumulativeWeightSums = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, "_cumulativeWeightSums");
				RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeFieldInfoPtr__weightsAccessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, "_weightsAccessor");
				RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr__ctor_Protected_Void_IRandom_Int32_Il2CppArrayBase_1_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664305);
				RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664306);
				RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_SumWeights_Protected_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664307);
				RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_get_weightSum_Public_Virtual_Final_New_get_TWeightSum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664308);
				RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_NextIndex_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664309);
				RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Virtual_New_Void_Il2CppArrayBase_1_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664310);
				RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Virtual_New_Void_Int32_Func_2_Int32_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664311);
			}

			// Token: 0x0600058F RID: 1423 RVA: 0x00002F24 File Offset: 0x00001124
			public WeightedIndexGeneratorBase(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000073 RID: 115
			// (get) Token: 0x06000590 RID: 1424 RVA: 0x0002A5A8 File Offset: 0x000287A8
			// (set) Token: 0x06000591 RID: 1425 RVA: 0x0002A5DC File Offset: 0x000287DC
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000074 RID: 116
			// (get) Token: 0x06000592 RID: 1426 RVA: 0x0002A604 File Offset: 0x00028804
			// (set) Token: 0x06000593 RID: 1427 RVA: 0x0002A630 File Offset: 0x00028830
			public unsafe TWeightSum _weightSum
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeFieldInfoPtr__weightSum);
					return IL2CPP.PointerToValueGeneric<TWeightSum>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeFieldInfoPtr__weightSum);
					Type typeFromHandle = typeof(TWeightSum);
					if (!typeFromHandle.IsValueType)
					{
						if (!string.Equals(typeFromHandle.FullName, "System.String"))
						{
							IntPtr intPtr4;
							IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
							if (intPtr3 != 0)
							{
								intPtr4 = intPtr3;
								if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
								{
									IntPtr intPtr5 = intPtr3;
									cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
									return;
								}
							}
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
						}
						else
						{
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
						}
					}
					else
					{
						*intPtr2 = value;
					}
				}
			}

			// Token: 0x17000075 RID: 117
			// (get) Token: 0x06000594 RID: 1428 RVA: 0x0002A6EC File Offset: 0x000288EC
			// (set) Token: 0x06000595 RID: 1429 RVA: 0x0002A714 File Offset: 0x00028914
			public unsafe int _elementCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeFieldInfoPtr__elementCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeFieldInfoPtr__elementCount)) = value;
				}
			}

			// Token: 0x17000076 RID: 118
			// (get) Token: 0x06000596 RID: 1430 RVA: 0x0002A738 File Offset: 0x00028938
			// (set) Token: 0x06000597 RID: 1431 RVA: 0x0002A761 File Offset: 0x00028961
			public unsafe Il2CppArrayBase<TWeight> _weights
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeFieldInfoPtr__weights);
					return Il2CppArrayBase<TWeight>.WrapNativeGenericArrayPointer(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeFieldInfoPtr__weights), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000077 RID: 119
			// (get) Token: 0x06000598 RID: 1432 RVA: 0x0002A788 File Offset: 0x00028988
			// (set) Token: 0x06000599 RID: 1433 RVA: 0x0002A7B1 File Offset: 0x000289B1
			public unsafe Il2CppArrayBase<TCumulativeWeightSum> _cumulativeWeightSums
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeFieldInfoPtr__cumulativeWeightSums);
					return Il2CppArrayBase<TCumulativeWeightSum>.WrapNativeGenericArrayPointer(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeFieldInfoPtr__cumulativeWeightSums), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000078 RID: 120
			// (get) Token: 0x0600059A RID: 1434 RVA: 0x0002A7D8 File Offset: 0x000289D8
			// (set) Token: 0x0600059B RID: 1435 RVA: 0x0002A80C File Offset: 0x00028A0C
			public unsafe Func<int, TWeight> _weightsAccessor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeFieldInfoPtr__weightsAccessor);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, TWeight>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>.NativeFieldInfoPtr__weightsAccessor), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000469 RID: 1129
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x0400046A RID: 1130
			private static readonly IntPtr NativeFieldInfoPtr__weightSum;

			// Token: 0x0400046B RID: 1131
			private static readonly IntPtr NativeFieldInfoPtr__elementCount;

			// Token: 0x0400046C RID: 1132
			private static readonly IntPtr NativeFieldInfoPtr__weights;

			// Token: 0x0400046D RID: 1133
			private static readonly IntPtr NativeFieldInfoPtr__cumulativeWeightSums;

			// Token: 0x0400046E RID: 1134
			private static readonly IntPtr NativeFieldInfoPtr__weightsAccessor;

			// Token: 0x0400046F RID: 1135
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_IRandom_Int32_Il2CppArrayBase_1_TWeight_0;

			// Token: 0x04000470 RID: 1136
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_TWeight_0;

			// Token: 0x04000471 RID: 1137
			private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Protected_Abstract_Virtual_New_Void_0;

			// Token: 0x04000472 RID: 1138
			private static readonly IntPtr NativeMethodInfoPtr_get_weightSum_Public_Virtual_Final_New_get_TWeightSum_0;

			// Token: 0x04000473 RID: 1139
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Abstract_Virtual_New_Int32_0;

			// Token: 0x04000474 RID: 1140
			private static readonly IntPtr NativeMethodInfoPtr_UpdateWeights_Public_Virtual_New_Void_Il2CppArrayBase_1_TWeight_0;

			// Token: 0x04000475 RID: 1141
			private static readonly IntPtr NativeMethodInfoPtr_UpdateWeights_Public_Virtual_New_Void_Int32_Func_2_Int32_TWeight_0;
		}

		// Token: 0x02000072 RID: 114
		public class WeightedIndexGenerator<TWeight, TWeightSum, TCumulativeWeightSum> : RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>
		{
			// Token: 0x0600059C RID: 1436 RVA: 0x0002A834 File Offset: 0x00028A34
			[CallerCount(30)]
			[CachedScanResults(RefRangeStart = 980304, RefRangeEnd = 980334, XrefRangeStart = 980304, XrefRangeEnd = 980304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WeightedIndexGenerator(IRandom random, int elementCount, Il2CppArrayBase<TWeight> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGenerator<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.WeightedIndexGenerator<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppArrayBase_1_TWeight_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600059D RID: 1437 RVA: 0x0002A8C4 File Offset: 0x00028AC4
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 980334, RefRangeEnd = 980354, XrefRangeStart = 980334, XrefRangeEnd = 980334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WeightedIndexGenerator(IRandom random, int elementCount, Func<int, TWeight> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGenerator<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.WeightedIndexGenerator<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_TWeight_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600059E RID: 1438 RVA: 0x0002A954 File Offset: 0x00028B54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980354, XrefRangeEnd = 980355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.WeightedIndexGenerator<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600059F RID: 1439 RVA: 0x0002A9A4 File Offset: 0x00028BA4
			[CallerCount(0)]
			public unsafe virtual int Next(out TWeight weight)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					IntPtr intPtr2;
					if (!typeof(TWeight).IsValueType)
					{
						intPtr = 0;
						intPtr2 = &intPtr;
					}
					else
					{
						intPtr2 = ref weight;
					}
					ptr2 = intPtr2;
					IntPtr intPtr4;
					IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.WeightedIndexGenerator<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_byref_TWeight_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
					Il2CppException.RaiseExceptionIfNecessary(intPtr4);
					if (!typeof(TWeight).IsValueType)
					{
						IntPtr intPtr5 = intPtr;
						weight = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<TWeight>(intPtr5, false, false));
					}
					return *IL2CPP.il2cpp_object_unbox(intPtr3);
				}
			}

			// Token: 0x060005A0 RID: 1440 RVA: 0x0002AA58 File Offset: 0x00028C58
			[CallerCount(0)]
			public unsafe virtual void UpdateWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.WeightedIndexGenerator<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005A1 RID: 1441 RVA: 0x0002AA9C File Offset: 0x00028C9C
			// Note: this type is marked as 'beforefieldinit'.
			static WeightedIndexGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.WeightedIndexGenerator<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "WeightedIndexGenerator`3"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TWeight>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TWeightSum>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TCumulativeWeightSum>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGenerator<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr);
				RandomListAccess.WeightedIndexGenerator<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppArrayBase_1_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGenerator<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664312);
				RandomListAccess.WeightedIndexGenerator<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGenerator<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664313);
				RandomListAccess.WeightedIndexGenerator<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGenerator<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664314);
				RandomListAccess.WeightedIndexGenerator<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_byref_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGenerator<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664315);
				RandomListAccess.WeightedIndexGenerator<TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedIndexGenerator<TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664316);
			}

			// Token: 0x060005A2 RID: 1442 RVA: 0x0002AB8A File Offset: 0x00028D8A
			public WeightedIndexGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000476 RID: 1142
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppArrayBase_1_TWeight_0;

			// Token: 0x04000477 RID: 1143
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_TWeight_0;

			// Token: 0x04000478 RID: 1144
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;

			// Token: 0x04000479 RID: 1145
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_byref_TWeight_0;

			// Token: 0x0400047A RID: 1146
			private static readonly IntPtr NativeMethodInfoPtr_UpdateWeights_Public_Virtual_Final_New_Void_0;
		}

		// Token: 0x02000073 RID: 115
		public class WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum> : RandomListAccess.WeightedIndexGeneratorBase<TWeight, TWeightSum, TCumulativeWeightSum>
		{
			// Token: 0x060005A3 RID: 1443 RVA: 0x0002AB94 File Offset: 0x00028D94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980355, XrefRangeEnd = 980359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WeightedElementGenerator(IRandom random, IList<TElement> list, Il2CppArrayBase<TWeight> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppArrayBase_1_TWeight_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005A4 RID: 1444 RVA: 0x0002AC28 File Offset: 0x00028E28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980359, XrefRangeEnd = 980389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WeightedElementGenerator(IRandom random, IList<TElement> list, int elementCount, Il2CppArrayBase<TWeight> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppArrayBase_1_TWeight_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005A5 RID: 1445 RVA: 0x0002ACD0 File Offset: 0x00028ED0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980389, XrefRangeEnd = 980393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WeightedElementGenerator(IRandom random, IList<TElement> list, Func<int, TWeight> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_TWeight_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005A6 RID: 1446 RVA: 0x0002AD64 File Offset: 0x00028F64
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980393, XrefRangeEnd = 980421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual TElement Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
			}

			// Token: 0x060005A7 RID: 1447 RVA: 0x0002ADB4 File Offset: 0x00028FB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980421, XrefRangeEnd = 980430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual TElement Next(out TWeight weight)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					IntPtr intPtr2;
					if (!typeof(TWeight).IsValueType)
					{
						intPtr = 0;
						intPtr2 = &intPtr;
					}
					else
					{
						intPtr2 = ref weight;
					}
					ptr2 = intPtr2;
					IntPtr intPtr4;
					IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_byref_TWeight_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
					Il2CppException.RaiseExceptionIfNecessary(intPtr4);
					if (!typeof(TWeight).IsValueType)
					{
						IntPtr intPtr5 = intPtr;
						weight = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<TWeight>(intPtr5, false, false));
					}
					return IL2CPP.PointerToValueGeneric<TElement>(intPtr3, false, true);
				}
			}

			// Token: 0x060005A8 RID: 1448 RVA: 0x0002AE64 File Offset: 0x00029064
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980430, XrefRangeEnd = 980436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual TElement MakeIt_Random_IElementGenerator_TElement__Next(out int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_MakeIt_Random_IElementGenerator_TElement__Next_Private_Virtual_Final_New_TElement_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
				}
			}

			// Token: 0x060005A9 RID: 1449 RVA: 0x0002AEC4 File Offset: 0x000290C4
			[CallerCount(0)]
			public unsafe virtual int NextIndex(out TWeight weight)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					IntPtr intPtr2;
					if (!typeof(TWeight).IsValueType)
					{
						intPtr = 0;
						intPtr2 = &intPtr;
					}
					else
					{
						intPtr2 = ref weight;
					}
					ptr2 = intPtr2;
					IntPtr intPtr4;
					IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Final_New_Int32_byref_TWeight_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
					Il2CppException.RaiseExceptionIfNecessary(intPtr4);
					if (!typeof(TWeight).IsValueType)
					{
						IntPtr intPtr5 = intPtr;
						weight = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<TWeight>(intPtr5, false, false));
					}
					return *IL2CPP.il2cpp_object_unbox(intPtr3);
				}
			}

			// Token: 0x060005AA RID: 1450 RVA: 0x0002AF78 File Offset: 0x00029178
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980436, XrefRangeEnd = 980451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual TElement Next(out int index, out TWeight weight)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &index;
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr;
				IntPtr intPtr2;
				if (!typeof(TWeight).IsValueType)
				{
					intPtr = 0;
					intPtr2 = &intPtr;
				}
				else
				{
					intPtr2 = ref weight;
				}
				ptr2 = intPtr2;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_byref_Int32_byref_TWeight_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				if (!typeof(TWeight).IsValueType)
				{
					IntPtr intPtr5 = intPtr;
					weight = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<TWeight>(intPtr5, false, false));
				}
				return IL2CPP.PointerToValueGeneric<TElement>(intPtr3, false, true);
			}

			// Token: 0x060005AB RID: 1451 RVA: 0x0002B03C File Offset: 0x0002923C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980451, XrefRangeEnd = 980476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void UpdateWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005AC RID: 1452 RVA: 0x0002B080 File Offset: 0x00029280
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980476, XrefRangeEnd = 980498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateWeights(Il2CppArrayBase<TWeight> weights)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(weights);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Virtual_Void_Il2CppArrayBase_1_TWeight_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060005AD RID: 1453 RVA: 0x0002B0E4 File Offset: 0x000292E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980498, XrefRangeEnd = 980556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void UpdateWeights(Func<int, TWeight> weightsAccessor)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Void_Func_2_Int32_TWeight_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060005AE RID: 1454 RVA: 0x0002B140 File Offset: 0x00029340
			// Note: this type is marked as 'beforefieldinit'.
			static WeightedElementGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "WeightedElementGenerator`4"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TWeight>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TWeightSum>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TCumulativeWeightSum>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr);
				RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeFieldInfoPtr__list = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, "_list");
				RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppArrayBase_1_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664317);
				RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppArrayBase_1_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664318);
				RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664319);
				RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664320);
				RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_byref_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664321);
				RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_MakeIt_Random_IElementGenerator_TElement__Next_Private_Virtual_Final_New_TElement_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664322);
				RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Final_New_Int32_byref_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664323);
				RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_byref_Int32_byref_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664324);
				RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664325);
				RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Virtual_Void_Il2CppArrayBase_1_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664326);
				RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Void_Func_2_Int32_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>>.NativeClassPtr, 100664327);
			}

			// Token: 0x060005AF RID: 1455 RVA: 0x0002B2CC File Offset: 0x000294CC
			public WeightedElementGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700007A RID: 122
			// (get) Token: 0x060005B0 RID: 1456 RVA: 0x0002B2D8 File Offset: 0x000294D8
			// (set) Token: 0x060005B1 RID: 1457 RVA: 0x0002B30C File Offset: 0x0002950C
			public unsafe IList<TElement> _list
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeFieldInfoPtr__list);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList<TElement>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomListAccess.WeightedElementGenerator<TElement, TWeight, TWeightSum, TCumulativeWeightSum>.NativeFieldInfoPtr__list), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400047B RID: 1147
			private static readonly IntPtr NativeFieldInfoPtr__list;

			// Token: 0x0400047C RID: 1148
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppArrayBase_1_TWeight_0;

			// Token: 0x0400047D RID: 1149
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppArrayBase_1_TWeight_0;

			// Token: 0x0400047E RID: 1150
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_TWeight_0;

			// Token: 0x0400047F RID: 1151
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_0;

			// Token: 0x04000480 RID: 1152
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_byref_TWeight_0;

			// Token: 0x04000481 RID: 1153
			private static readonly IntPtr NativeMethodInfoPtr_MakeIt_Random_IElementGenerator_TElement__Next_Private_Virtual_Final_New_TElement_byref_Int32_0;

			// Token: 0x04000482 RID: 1154
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Final_New_Int32_byref_TWeight_0;

			// Token: 0x04000483 RID: 1155
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_TElement_byref_Int32_byref_TWeight_0;

			// Token: 0x04000484 RID: 1156
			private static readonly IntPtr NativeMethodInfoPtr_UpdateWeights_Public_Virtual_Final_New_Void_0;

			// Token: 0x04000485 RID: 1157
			private static readonly IntPtr NativeMethodInfoPtr_UpdateWeights_Public_Virtual_Void_Il2CppArrayBase_1_TWeight_0;

			// Token: 0x04000486 RID: 1158
			private static readonly IntPtr NativeMethodInfoPtr_UpdateWeights_Public_Void_Func_2_Int32_TWeight_0;
		}

		// Token: 0x02000074 RID: 116
		public class SByteWeightedIndexGenerator : RandomListAccess.WeightedIndexGenerator<sbyte, int, int>
		{
			// Token: 0x060005B2 RID: 1458 RVA: 0x0002B334 File Offset: 0x00029534
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980556, XrefRangeEnd = 980559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SByteWeightedIndexGenerator(IRandom random, int elementCount, Il2CppStructArray<sbyte> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.SByteWeightedIndexGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.SByteWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_SByte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005B3 RID: 1459 RVA: 0x0002B3C4 File Offset: 0x000295C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980559, XrefRangeEnd = 980562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SByteWeightedIndexGenerator(IRandom random, int elementCount, Func<int, sbyte> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.SByteWeightedIndexGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.SByteWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_SByte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005B4 RID: 1460 RVA: 0x0002B454 File Offset: 0x00029654
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980562, XrefRangeEnd = 980564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.SByteWeightedIndexGenerator.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060005B5 RID: 1461 RVA: 0x0002B4B0 File Offset: 0x000296B0
			[CallerCount(0)]
			public unsafe override void SumWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.SByteWeightedIndexGenerator.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005B6 RID: 1462 RVA: 0x0002B500 File Offset: 0x00029700
			// Note: this type is marked as 'beforefieldinit'.
			static SByteWeightedIndexGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.SByteWeightedIndexGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "SByteWeightedIndexGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.SByteWeightedIndexGenerator>.NativeClassPtr);
				RandomListAccess.SByteWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.SByteWeightedIndexGenerator>.NativeClassPtr, 100664328);
				RandomListAccess.SByteWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.SByteWeightedIndexGenerator>.NativeClassPtr, 100664329);
				RandomListAccess.SByteWeightedIndexGenerator.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.SByteWeightedIndexGenerator>.NativeClassPtr, 100664330);
				RandomListAccess.SByteWeightedIndexGenerator.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.SByteWeightedIndexGenerator>.NativeClassPtr, 100664331);
			}

			// Token: 0x060005B7 RID: 1463 RVA: 0x0002B57B File Offset: 0x0002977B
			public SByteWeightedIndexGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000487 RID: 1159
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_SByte_0;

			// Token: 0x04000488 RID: 1160
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_SByte_0;

			// Token: 0x04000489 RID: 1161
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0;

			// Token: 0x0400048A RID: 1162
			private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0;
		}

		// Token: 0x02000075 RID: 117
		public class SByteWeightedElementGenerator<TElement> : RandomListAccess.WeightedElementGenerator<TElement, sbyte, int, int>
		{
			// Token: 0x060005B8 RID: 1464 RVA: 0x0002B584 File Offset: 0x00029784
			[CallerCount(30)]
			[CachedScanResults(RefRangeStart = 980304, RefRangeEnd = 980334, XrefRangeStart = 980304, XrefRangeEnd = 980334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SByteWeightedElementGenerator(IRandom random, IList<TElement> list, Il2CppStructArray<sbyte> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.SByteWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.SByteWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_SByte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005B9 RID: 1465 RVA: 0x0002B618 File Offset: 0x00029818
			[CallerCount(0)]
			public unsafe SByteWeightedElementGenerator(IRandom random, IList<TElement> list, int elementCount, Il2CppStructArray<sbyte> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.SByteWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.SByteWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_SByte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005BA RID: 1466 RVA: 0x0002B6C0 File Offset: 0x000298C0
			[CallerCount(0)]
			public unsafe SByteWeightedElementGenerator(IRandom random, IList<TElement> list, Func<int, sbyte> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.SByteWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.SByteWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_SByte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005BB RID: 1467 RVA: 0x0002B754 File Offset: 0x00029954
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980564, XrefRangeEnd = 980565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.SByteWeightedElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060005BC RID: 1468 RVA: 0x0002B7B0 File Offset: 0x000299B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980565, XrefRangeEnd = 980566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void SumWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.SByteWeightedElementGenerator<TElement>.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005BD RID: 1469 RVA: 0x0002B800 File Offset: 0x00029A00
			// Note: this type is marked as 'beforefieldinit'.
			static SByteWeightedElementGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.SByteWeightedElementGenerator<TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "SByteWeightedElementGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.SByteWeightedElementGenerator<TElement>>.NativeClassPtr);
				RandomListAccess.SByteWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.SByteWeightedElementGenerator<TElement>>.NativeClassPtr, 100664332);
				RandomListAccess.SByteWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.SByteWeightedElementGenerator<TElement>>.NativeClassPtr, 100664333);
				RandomListAccess.SByteWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.SByteWeightedElementGenerator<TElement>>.NativeClassPtr, 100664334);
				RandomListAccess.SByteWeightedElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.SByteWeightedElementGenerator<TElement>>.NativeClassPtr, 100664335);
				RandomListAccess.SByteWeightedElementGenerator<TElement>.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.SByteWeightedElementGenerator<TElement>>.NativeClassPtr, 100664336);
			}

			// Token: 0x060005BE RID: 1470 RVA: 0x0002B8CA File Offset: 0x00029ACA
			public SByteWeightedElementGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400048B RID: 1163
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_SByte_0;

			// Token: 0x0400048C RID: 1164
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_SByte_0;

			// Token: 0x0400048D RID: 1165
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_SByte_0;

			// Token: 0x0400048E RID: 1166
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0;

			// Token: 0x0400048F RID: 1167
			private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0;
		}

		// Token: 0x02000076 RID: 118
		public class ByteWeightedIndexGenerator : RandomListAccess.WeightedIndexGenerator<byte, uint, uint>
		{
			// Token: 0x060005BF RID: 1471 RVA: 0x0002B8D4 File Offset: 0x00029AD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980566, XrefRangeEnd = 980569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ByteWeightedIndexGenerator(IRandom random, int elementCount, Il2CppStructArray<byte> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.ByteWeightedIndexGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.ByteWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005C0 RID: 1472 RVA: 0x0002B964 File Offset: 0x00029B64
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980569, XrefRangeEnd = 980572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ByteWeightedIndexGenerator(IRandom random, int elementCount, Func<int, byte> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.ByteWeightedIndexGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.ByteWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005C1 RID: 1473 RVA: 0x0002B9F4 File Offset: 0x00029BF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980572, XrefRangeEnd = 980574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.ByteWeightedIndexGenerator.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060005C2 RID: 1474 RVA: 0x0002BA50 File Offset: 0x00029C50
			[CallerCount(0)]
			public unsafe override void SumWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.ByteWeightedIndexGenerator.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005C3 RID: 1475 RVA: 0x0002BAA0 File Offset: 0x00029CA0
			// Note: this type is marked as 'beforefieldinit'.
			static ByteWeightedIndexGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.ByteWeightedIndexGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "ByteWeightedIndexGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.ByteWeightedIndexGenerator>.NativeClassPtr);
				RandomListAccess.ByteWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ByteWeightedIndexGenerator>.NativeClassPtr, 100664337);
				RandomListAccess.ByteWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ByteWeightedIndexGenerator>.NativeClassPtr, 100664338);
				RandomListAccess.ByteWeightedIndexGenerator.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ByteWeightedIndexGenerator>.NativeClassPtr, 100664339);
				RandomListAccess.ByteWeightedIndexGenerator.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ByteWeightedIndexGenerator>.NativeClassPtr, 100664340);
			}

			// Token: 0x060005C4 RID: 1476 RVA: 0x0002BB1B File Offset: 0x00029D1B
			public ByteWeightedIndexGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000490 RID: 1168
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_Byte_0;

			// Token: 0x04000491 RID: 1169
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_Byte_0;

			// Token: 0x04000492 RID: 1170
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0;

			// Token: 0x04000493 RID: 1171
			private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0;
		}

		// Token: 0x02000077 RID: 119
		public class ByteWeightedElementGenerator<TElement> : RandomListAccess.WeightedElementGenerator<TElement, byte, uint, uint>
		{
			// Token: 0x060005C5 RID: 1477 RVA: 0x0002BB24 File Offset: 0x00029D24
			[CallerCount(30)]
			[CachedScanResults(RefRangeStart = 980304, RefRangeEnd = 980334, XrefRangeStart = 980304, XrefRangeEnd = 980334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ByteWeightedElementGenerator(IRandom random, IList<TElement> list, Il2CppStructArray<byte> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.ByteWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.ByteWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005C6 RID: 1478 RVA: 0x0002BBB8 File Offset: 0x00029DB8
			[CallerCount(0)]
			public unsafe ByteWeightedElementGenerator(IRandom random, IList<TElement> list, int elementCount, Il2CppStructArray<byte> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.ByteWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.ByteWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005C7 RID: 1479 RVA: 0x0002BC60 File Offset: 0x00029E60
			[CallerCount(0)]
			public unsafe ByteWeightedElementGenerator(IRandom random, IList<TElement> list, Func<int, byte> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.ByteWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.ByteWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005C8 RID: 1480 RVA: 0x0002BCF4 File Offset: 0x00029EF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980574, XrefRangeEnd = 980575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.ByteWeightedElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060005C9 RID: 1481 RVA: 0x0002BD50 File Offset: 0x00029F50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980575, XrefRangeEnd = 980576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void SumWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.ByteWeightedElementGenerator<TElement>.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005CA RID: 1482 RVA: 0x0002BDA0 File Offset: 0x00029FA0
			// Note: this type is marked as 'beforefieldinit'.
			static ByteWeightedElementGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.ByteWeightedElementGenerator<TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "ByteWeightedElementGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.ByteWeightedElementGenerator<TElement>>.NativeClassPtr);
				RandomListAccess.ByteWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ByteWeightedElementGenerator<TElement>>.NativeClassPtr, 100664341);
				RandomListAccess.ByteWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ByteWeightedElementGenerator<TElement>>.NativeClassPtr, 100664342);
				RandomListAccess.ByteWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ByteWeightedElementGenerator<TElement>>.NativeClassPtr, 100664343);
				RandomListAccess.ByteWeightedElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ByteWeightedElementGenerator<TElement>>.NativeClassPtr, 100664344);
				RandomListAccess.ByteWeightedElementGenerator<TElement>.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ByteWeightedElementGenerator<TElement>>.NativeClassPtr, 100664345);
			}

			// Token: 0x060005CB RID: 1483 RVA: 0x0002BE6A File Offset: 0x0002A06A
			public ByteWeightedElementGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000494 RID: 1172
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_Byte_0;

			// Token: 0x04000495 RID: 1173
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Byte_0;

			// Token: 0x04000496 RID: 1174
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_Byte_0;

			// Token: 0x04000497 RID: 1175
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0;

			// Token: 0x04000498 RID: 1176
			private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0;
		}

		// Token: 0x02000078 RID: 120
		public class ShortWeightedIndexGenerator : RandomListAccess.WeightedIndexGenerator<short, int, int>
		{
			// Token: 0x060005CC RID: 1484 RVA: 0x0002BE74 File Offset: 0x0002A074
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980576, XrefRangeEnd = 980579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ShortWeightedIndexGenerator(IRandom random, int elementCount, Il2CppStructArray<short> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.ShortWeightedIndexGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.ShortWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005CD RID: 1485 RVA: 0x0002BF04 File Offset: 0x0002A104
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980579, XrefRangeEnd = 980582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ShortWeightedIndexGenerator(IRandom random, int elementCount, Func<int, short> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.ShortWeightedIndexGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.ShortWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005CE RID: 1486 RVA: 0x0002BF94 File Offset: 0x0002A194
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.ShortWeightedIndexGenerator.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060005CF RID: 1487 RVA: 0x0002BFF0 File Offset: 0x0002A1F0
			[CallerCount(0)]
			public unsafe override void SumWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.ShortWeightedIndexGenerator.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005D0 RID: 1488 RVA: 0x0002C040 File Offset: 0x0002A240
			// Note: this type is marked as 'beforefieldinit'.
			static ShortWeightedIndexGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.ShortWeightedIndexGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "ShortWeightedIndexGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.ShortWeightedIndexGenerator>.NativeClassPtr);
				RandomListAccess.ShortWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ShortWeightedIndexGenerator>.NativeClassPtr, 100664346);
				RandomListAccess.ShortWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ShortWeightedIndexGenerator>.NativeClassPtr, 100664347);
				RandomListAccess.ShortWeightedIndexGenerator.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ShortWeightedIndexGenerator>.NativeClassPtr, 100664348);
				RandomListAccess.ShortWeightedIndexGenerator.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ShortWeightedIndexGenerator>.NativeClassPtr, 100664349);
			}

			// Token: 0x060005D1 RID: 1489 RVA: 0x0002C0BB File Offset: 0x0002A2BB
			public ShortWeightedIndexGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000499 RID: 1177
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_Int16_0;

			// Token: 0x0400049A RID: 1178
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_Int16_0;

			// Token: 0x0400049B RID: 1179
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0;

			// Token: 0x0400049C RID: 1180
			private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0;
		}

		// Token: 0x02000079 RID: 121
		public class ShortWeightedElementGenerator<TElement> : RandomListAccess.WeightedElementGenerator<TElement, short, int, int>
		{
			// Token: 0x060005D2 RID: 1490 RVA: 0x0002C0C4 File Offset: 0x0002A2C4
			[CallerCount(30)]
			[CachedScanResults(RefRangeStart = 980304, RefRangeEnd = 980334, XrefRangeStart = 980304, XrefRangeEnd = 980334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ShortWeightedElementGenerator(IRandom random, IList<TElement> list, Il2CppStructArray<short> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.ShortWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.ShortWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005D3 RID: 1491 RVA: 0x0002C158 File Offset: 0x0002A358
			[CallerCount(0)]
			public unsafe ShortWeightedElementGenerator(IRandom random, IList<TElement> list, int elementCount, Il2CppStructArray<short> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.ShortWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.ShortWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005D4 RID: 1492 RVA: 0x0002C200 File Offset: 0x0002A400
			[CallerCount(0)]
			public unsafe ShortWeightedElementGenerator(IRandom random, IList<TElement> list, Func<int, short> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.ShortWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.ShortWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005D5 RID: 1493 RVA: 0x0002C294 File Offset: 0x0002A494
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.ShortWeightedElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060005D6 RID: 1494 RVA: 0x0002C2F0 File Offset: 0x0002A4F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980582, XrefRangeEnd = 980583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void SumWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.ShortWeightedElementGenerator<TElement>.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005D7 RID: 1495 RVA: 0x0002C340 File Offset: 0x0002A540
			// Note: this type is marked as 'beforefieldinit'.
			static ShortWeightedElementGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.ShortWeightedElementGenerator<TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "ShortWeightedElementGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.ShortWeightedElementGenerator<TElement>>.NativeClassPtr);
				RandomListAccess.ShortWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ShortWeightedElementGenerator<TElement>>.NativeClassPtr, 100664350);
				RandomListAccess.ShortWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ShortWeightedElementGenerator<TElement>>.NativeClassPtr, 100664351);
				RandomListAccess.ShortWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ShortWeightedElementGenerator<TElement>>.NativeClassPtr, 100664352);
				RandomListAccess.ShortWeightedElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ShortWeightedElementGenerator<TElement>>.NativeClassPtr, 100664353);
				RandomListAccess.ShortWeightedElementGenerator<TElement>.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ShortWeightedElementGenerator<TElement>>.NativeClassPtr, 100664354);
			}

			// Token: 0x060005D8 RID: 1496 RVA: 0x0002C40A File Offset: 0x0002A60A
			public ShortWeightedElementGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400049D RID: 1181
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_Int16_0;

			// Token: 0x0400049E RID: 1182
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int16_0;

			// Token: 0x0400049F RID: 1183
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_Int16_0;

			// Token: 0x040004A0 RID: 1184
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0;

			// Token: 0x040004A1 RID: 1185
			private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0;
		}

		// Token: 0x0200007A RID: 122
		public class UShortWeightedIndexGenerator : RandomListAccess.WeightedIndexGenerator<ushort, uint, uint>
		{
			// Token: 0x060005D9 RID: 1497 RVA: 0x0002C414 File Offset: 0x0002A614
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980583, XrefRangeEnd = 980586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UShortWeightedIndexGenerator(IRandom random, int elementCount, Il2CppStructArray<ushort> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.UShortWeightedIndexGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.UShortWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005DA RID: 1498 RVA: 0x0002C4A4 File Offset: 0x0002A6A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980586, XrefRangeEnd = 980589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UShortWeightedIndexGenerator(IRandom random, int elementCount, Func<int, ushort> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.UShortWeightedIndexGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.UShortWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005DB RID: 1499 RVA: 0x0002C534 File Offset: 0x0002A734
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.UShortWeightedIndexGenerator.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060005DC RID: 1500 RVA: 0x0002C590 File Offset: 0x0002A790
			[CallerCount(0)]
			public unsafe override void SumWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.UShortWeightedIndexGenerator.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005DD RID: 1501 RVA: 0x0002C5E0 File Offset: 0x0002A7E0
			// Note: this type is marked as 'beforefieldinit'.
			static UShortWeightedIndexGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.UShortWeightedIndexGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "UShortWeightedIndexGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.UShortWeightedIndexGenerator>.NativeClassPtr);
				RandomListAccess.UShortWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.UShortWeightedIndexGenerator>.NativeClassPtr, 100664355);
				RandomListAccess.UShortWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.UShortWeightedIndexGenerator>.NativeClassPtr, 100664356);
				RandomListAccess.UShortWeightedIndexGenerator.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.UShortWeightedIndexGenerator>.NativeClassPtr, 100664357);
				RandomListAccess.UShortWeightedIndexGenerator.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.UShortWeightedIndexGenerator>.NativeClassPtr, 100664358);
			}

			// Token: 0x060005DE RID: 1502 RVA: 0x0002C65B File Offset: 0x0002A85B
			public UShortWeightedIndexGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040004A2 RID: 1186
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_UInt16_0;

			// Token: 0x040004A3 RID: 1187
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_UInt16_0;

			// Token: 0x040004A4 RID: 1188
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0;

			// Token: 0x040004A5 RID: 1189
			private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0;
		}

		// Token: 0x0200007B RID: 123
		public class UShortWeightedElementGenerator<TElement> : RandomListAccess.WeightedElementGenerator<TElement, ushort, uint, uint>
		{
			// Token: 0x060005DF RID: 1503 RVA: 0x0002C664 File Offset: 0x0002A864
			[CallerCount(30)]
			[CachedScanResults(RefRangeStart = 980304, RefRangeEnd = 980334, XrefRangeStart = 980304, XrefRangeEnd = 980334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UShortWeightedElementGenerator(IRandom random, IList<TElement> list, Il2CppStructArray<ushort> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.UShortWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.UShortWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005E0 RID: 1504 RVA: 0x0002C6F8 File Offset: 0x0002A8F8
			[CallerCount(0)]
			public unsafe UShortWeightedElementGenerator(IRandom random, IList<TElement> list, int elementCount, Il2CppStructArray<ushort> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.UShortWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.UShortWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005E1 RID: 1505 RVA: 0x0002C7A0 File Offset: 0x0002A9A0
			[CallerCount(0)]
			public unsafe UShortWeightedElementGenerator(IRandom random, IList<TElement> list, Func<int, ushort> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.UShortWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.UShortWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005E2 RID: 1506 RVA: 0x0002C834 File Offset: 0x0002AA34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.UShortWeightedElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060005E3 RID: 1507 RVA: 0x0002C890 File Offset: 0x0002AA90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980589, XrefRangeEnd = 980590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void SumWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.UShortWeightedElementGenerator<TElement>.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005E4 RID: 1508 RVA: 0x0002C8E0 File Offset: 0x0002AAE0
			// Note: this type is marked as 'beforefieldinit'.
			static UShortWeightedElementGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.UShortWeightedElementGenerator<TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "UShortWeightedElementGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.UShortWeightedElementGenerator<TElement>>.NativeClassPtr);
				RandomListAccess.UShortWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.UShortWeightedElementGenerator<TElement>>.NativeClassPtr, 100664359);
				RandomListAccess.UShortWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.UShortWeightedElementGenerator<TElement>>.NativeClassPtr, 100664360);
				RandomListAccess.UShortWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.UShortWeightedElementGenerator<TElement>>.NativeClassPtr, 100664361);
				RandomListAccess.UShortWeightedElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.UShortWeightedElementGenerator<TElement>>.NativeClassPtr, 100664362);
				RandomListAccess.UShortWeightedElementGenerator<TElement>.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.UShortWeightedElementGenerator<TElement>>.NativeClassPtr, 100664363);
			}

			// Token: 0x060005E5 RID: 1509 RVA: 0x0002C9AA File Offset: 0x0002ABAA
			public UShortWeightedElementGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040004A6 RID: 1190
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt16_0;

			// Token: 0x040004A7 RID: 1191
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt16_0;

			// Token: 0x040004A8 RID: 1192
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_UInt16_0;

			// Token: 0x040004A9 RID: 1193
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0;

			// Token: 0x040004AA RID: 1194
			private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0;
		}

		// Token: 0x0200007C RID: 124
		public class IntWeightedIndexGenerator : RandomListAccess.WeightedIndexGenerator<int, int, int>
		{
			// Token: 0x060005E6 RID: 1510 RVA: 0x0002C9B4 File Offset: 0x0002ABB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980590, XrefRangeEnd = 980593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IntWeightedIndexGenerator(IRandom random, int elementCount, Il2CppStructArray<int> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.IntWeightedIndexGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.IntWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005E7 RID: 1511 RVA: 0x0002CA44 File Offset: 0x0002AC44
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980593, XrefRangeEnd = 980596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IntWeightedIndexGenerator(IRandom random, int elementCount, Func<int, int> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.IntWeightedIndexGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.IntWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005E8 RID: 1512 RVA: 0x0002CAD4 File Offset: 0x0002ACD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.IntWeightedIndexGenerator.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060005E9 RID: 1513 RVA: 0x0002CB30 File Offset: 0x0002AD30
			[CallerCount(0)]
			public unsafe override void SumWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.IntWeightedIndexGenerator.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005EA RID: 1514 RVA: 0x0002CB80 File Offset: 0x0002AD80
			// Note: this type is marked as 'beforefieldinit'.
			static IntWeightedIndexGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.IntWeightedIndexGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "IntWeightedIndexGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.IntWeightedIndexGenerator>.NativeClassPtr);
				RandomListAccess.IntWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.IntWeightedIndexGenerator>.NativeClassPtr, 100664364);
				RandomListAccess.IntWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.IntWeightedIndexGenerator>.NativeClassPtr, 100664365);
				RandomListAccess.IntWeightedIndexGenerator.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.IntWeightedIndexGenerator>.NativeClassPtr, 100664366);
				RandomListAccess.IntWeightedIndexGenerator.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.IntWeightedIndexGenerator>.NativeClassPtr, 100664367);
			}

			// Token: 0x060005EB RID: 1515 RVA: 0x0002CBFB File Offset: 0x0002ADFB
			public IntWeightedIndexGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040004AB RID: 1195
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_Int32_0;

			// Token: 0x040004AC RID: 1196
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_Int32_0;

			// Token: 0x040004AD RID: 1197
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0;

			// Token: 0x040004AE RID: 1198
			private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0;
		}

		// Token: 0x0200007D RID: 125
		public class IntWeightedElementGenerator<TElement> : RandomListAccess.WeightedElementGenerator<TElement, int, int, int>
		{
			// Token: 0x060005EC RID: 1516 RVA: 0x0002CC04 File Offset: 0x0002AE04
			[CallerCount(30)]
			[CachedScanResults(RefRangeStart = 980304, RefRangeEnd = 980334, XrefRangeStart = 980304, XrefRangeEnd = 980334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IntWeightedElementGenerator(IRandom random, IList<TElement> list, Il2CppStructArray<int> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.IntWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.IntWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005ED RID: 1517 RVA: 0x0002CC98 File Offset: 0x0002AE98
			[CallerCount(0)]
			public unsafe IntWeightedElementGenerator(IRandom random, IList<TElement> list, int elementCount, Il2CppStructArray<int> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.IntWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.IntWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005EE RID: 1518 RVA: 0x0002CD40 File Offset: 0x0002AF40
			[CallerCount(0)]
			public unsafe IntWeightedElementGenerator(IRandom random, IList<TElement> list, Func<int, int> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.IntWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.IntWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005EF RID: 1519 RVA: 0x0002CDD4 File Offset: 0x0002AFD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.IntWeightedElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060005F0 RID: 1520 RVA: 0x0002CE30 File Offset: 0x0002B030
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980596, XrefRangeEnd = 980597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void SumWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.IntWeightedElementGenerator<TElement>.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005F1 RID: 1521 RVA: 0x0002CE80 File Offset: 0x0002B080
			// Note: this type is marked as 'beforefieldinit'.
			static IntWeightedElementGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.IntWeightedElementGenerator<TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "IntWeightedElementGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.IntWeightedElementGenerator<TElement>>.NativeClassPtr);
				RandomListAccess.IntWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.IntWeightedElementGenerator<TElement>>.NativeClassPtr, 100664368);
				RandomListAccess.IntWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.IntWeightedElementGenerator<TElement>>.NativeClassPtr, 100664369);
				RandomListAccess.IntWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.IntWeightedElementGenerator<TElement>>.NativeClassPtr, 100664370);
				RandomListAccess.IntWeightedElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.IntWeightedElementGenerator<TElement>>.NativeClassPtr, 100664371);
				RandomListAccess.IntWeightedElementGenerator<TElement>.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.IntWeightedElementGenerator<TElement>>.NativeClassPtr, 100664372);
			}

			// Token: 0x060005F2 RID: 1522 RVA: 0x0002CF4A File Offset: 0x0002B14A
			public IntWeightedElementGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040004AF RID: 1199
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_0;

			// Token: 0x040004B0 RID: 1200
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int32_0;

			// Token: 0x040004B1 RID: 1201
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_Int32_0;

			// Token: 0x040004B2 RID: 1202
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0;

			// Token: 0x040004B3 RID: 1203
			private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0;
		}

		// Token: 0x0200007E RID: 126
		public class UIntWeightedIndexGenerator : RandomListAccess.WeightedIndexGenerator<uint, uint, uint>
		{
			// Token: 0x060005F3 RID: 1523 RVA: 0x0002CF54 File Offset: 0x0002B154
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980597, XrefRangeEnd = 980600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UIntWeightedIndexGenerator(IRandom random, int elementCount, Il2CppStructArray<uint> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.UIntWeightedIndexGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.UIntWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005F4 RID: 1524 RVA: 0x0002CFE4 File Offset: 0x0002B1E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980600, XrefRangeEnd = 980603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UIntWeightedIndexGenerator(IRandom random, int elementCount, Func<int, uint> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.UIntWeightedIndexGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.UIntWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005F5 RID: 1525 RVA: 0x0002D074 File Offset: 0x0002B274
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.UIntWeightedIndexGenerator.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060005F6 RID: 1526 RVA: 0x0002D0D0 File Offset: 0x0002B2D0
			[CallerCount(0)]
			public unsafe override void SumWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.UIntWeightedIndexGenerator.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005F7 RID: 1527 RVA: 0x0002D120 File Offset: 0x0002B320
			// Note: this type is marked as 'beforefieldinit'.
			static UIntWeightedIndexGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.UIntWeightedIndexGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "UIntWeightedIndexGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.UIntWeightedIndexGenerator>.NativeClassPtr);
				RandomListAccess.UIntWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.UIntWeightedIndexGenerator>.NativeClassPtr, 100664373);
				RandomListAccess.UIntWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.UIntWeightedIndexGenerator>.NativeClassPtr, 100664374);
				RandomListAccess.UIntWeightedIndexGenerator.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.UIntWeightedIndexGenerator>.NativeClassPtr, 100664375);
				RandomListAccess.UIntWeightedIndexGenerator.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.UIntWeightedIndexGenerator>.NativeClassPtr, 100664376);
			}

			// Token: 0x060005F8 RID: 1528 RVA: 0x0002D19B File Offset: 0x0002B39B
			public UIntWeightedIndexGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040004B4 RID: 1204
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_UInt32_0;

			// Token: 0x040004B5 RID: 1205
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_UInt32_0;

			// Token: 0x040004B6 RID: 1206
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0;

			// Token: 0x040004B7 RID: 1207
			private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0;
		}

		// Token: 0x0200007F RID: 127
		public class UIntWeightedElementGenerator<TElement> : RandomListAccess.WeightedElementGenerator<TElement, uint, uint, uint>
		{
			// Token: 0x060005F9 RID: 1529 RVA: 0x0002D1A4 File Offset: 0x0002B3A4
			[CallerCount(30)]
			[CachedScanResults(RefRangeStart = 980304, RefRangeEnd = 980334, XrefRangeStart = 980304, XrefRangeEnd = 980334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UIntWeightedElementGenerator(IRandom random, IList<TElement> list, Il2CppStructArray<uint> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.UIntWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.UIntWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005FA RID: 1530 RVA: 0x0002D238 File Offset: 0x0002B438
			[CallerCount(0)]
			public unsafe UIntWeightedElementGenerator(IRandom random, IList<TElement> list, int elementCount, Il2CppStructArray<uint> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.UIntWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.UIntWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005FB RID: 1531 RVA: 0x0002D2E0 File Offset: 0x0002B4E0
			[CallerCount(0)]
			public unsafe UIntWeightedElementGenerator(IRandom random, IList<TElement> list, Func<int, uint> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.UIntWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.UIntWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005FC RID: 1532 RVA: 0x0002D374 File Offset: 0x0002B574
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.UIntWeightedElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060005FD RID: 1533 RVA: 0x0002D3D0 File Offset: 0x0002B5D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void SumWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.UIntWeightedElementGenerator<TElement>.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005FE RID: 1534 RVA: 0x0002D420 File Offset: 0x0002B620
			// Note: this type is marked as 'beforefieldinit'.
			static UIntWeightedElementGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.UIntWeightedElementGenerator<TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "UIntWeightedElementGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.UIntWeightedElementGenerator<TElement>>.NativeClassPtr);
				RandomListAccess.UIntWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.UIntWeightedElementGenerator<TElement>>.NativeClassPtr, 100664377);
				RandomListAccess.UIntWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.UIntWeightedElementGenerator<TElement>>.NativeClassPtr, 100664378);
				RandomListAccess.UIntWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.UIntWeightedElementGenerator<TElement>>.NativeClassPtr, 100664379);
				RandomListAccess.UIntWeightedElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.UIntWeightedElementGenerator<TElement>>.NativeClassPtr, 100664380);
				RandomListAccess.UIntWeightedElementGenerator<TElement>.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.UIntWeightedElementGenerator<TElement>>.NativeClassPtr, 100664381);
			}

			// Token: 0x060005FF RID: 1535 RVA: 0x0002D4EA File Offset: 0x0002B6EA
			public UIntWeightedElementGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040004B8 RID: 1208
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_0;

			// Token: 0x040004B9 RID: 1209
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt32_0;

			// Token: 0x040004BA RID: 1210
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_UInt32_0;

			// Token: 0x040004BB RID: 1211
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0;

			// Token: 0x040004BC RID: 1212
			private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0;
		}

		// Token: 0x02000080 RID: 128
		public class LongWeightedIndexGenerator : RandomListAccess.WeightedIndexGenerator<long, long, long>
		{
			// Token: 0x06000600 RID: 1536 RVA: 0x0002D4F4 File Offset: 0x0002B6F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980603, XrefRangeEnd = 980606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LongWeightedIndexGenerator(IRandom random, int elementCount, Il2CppStructArray<long> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.LongWeightedIndexGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.LongWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000601 RID: 1537 RVA: 0x0002D584 File Offset: 0x0002B784
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980606, XrefRangeEnd = 980609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LongWeightedIndexGenerator(IRandom random, int elementCount, Func<int, long> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.LongWeightedIndexGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.LongWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000602 RID: 1538 RVA: 0x0002D614 File Offset: 0x0002B814
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980609, XrefRangeEnd = 980611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.LongWeightedIndexGenerator.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000603 RID: 1539 RVA: 0x0002D670 File Offset: 0x0002B870
			[CallerCount(0)]
			public unsafe override void SumWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.LongWeightedIndexGenerator.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000604 RID: 1540 RVA: 0x0002D6C0 File Offset: 0x0002B8C0
			// Note: this type is marked as 'beforefieldinit'.
			static LongWeightedIndexGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.LongWeightedIndexGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "LongWeightedIndexGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.LongWeightedIndexGenerator>.NativeClassPtr);
				RandomListAccess.LongWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.LongWeightedIndexGenerator>.NativeClassPtr, 100664382);
				RandomListAccess.LongWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.LongWeightedIndexGenerator>.NativeClassPtr, 100664383);
				RandomListAccess.LongWeightedIndexGenerator.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.LongWeightedIndexGenerator>.NativeClassPtr, 100664384);
				RandomListAccess.LongWeightedIndexGenerator.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.LongWeightedIndexGenerator>.NativeClassPtr, 100664385);
			}

			// Token: 0x06000605 RID: 1541 RVA: 0x0002D73B File Offset: 0x0002B93B
			public LongWeightedIndexGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040004BD RID: 1213
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_Int64_0;

			// Token: 0x040004BE RID: 1214
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_Int64_0;

			// Token: 0x040004BF RID: 1215
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0;

			// Token: 0x040004C0 RID: 1216
			private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0;
		}

		// Token: 0x02000081 RID: 129
		public class LongWeightedElementGenerator<TElement> : RandomListAccess.WeightedElementGenerator<TElement, long, long, long>
		{
			// Token: 0x06000606 RID: 1542 RVA: 0x0002D744 File Offset: 0x0002B944
			[CallerCount(30)]
			[CachedScanResults(RefRangeStart = 980304, RefRangeEnd = 980334, XrefRangeStart = 980304, XrefRangeEnd = 980334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LongWeightedElementGenerator(IRandom random, IList<TElement> list, Il2CppStructArray<long> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.LongWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.LongWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000607 RID: 1543 RVA: 0x0002D7D8 File Offset: 0x0002B9D8
			[CallerCount(0)]
			public unsafe LongWeightedElementGenerator(IRandom random, IList<TElement> list, int elementCount, Il2CppStructArray<long> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.LongWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.LongWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000608 RID: 1544 RVA: 0x0002D880 File Offset: 0x0002BA80
			[CallerCount(0)]
			public unsafe LongWeightedElementGenerator(IRandom random, IList<TElement> list, Func<int, long> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.LongWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.LongWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000609 RID: 1545 RVA: 0x0002D914 File Offset: 0x0002BB14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980611, XrefRangeEnd = 980612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.LongWeightedElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600060A RID: 1546 RVA: 0x0002D970 File Offset: 0x0002BB70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980612, XrefRangeEnd = 980613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void SumWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.LongWeightedElementGenerator<TElement>.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600060B RID: 1547 RVA: 0x0002D9C0 File Offset: 0x0002BBC0
			// Note: this type is marked as 'beforefieldinit'.
			static LongWeightedElementGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.LongWeightedElementGenerator<TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "LongWeightedElementGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.LongWeightedElementGenerator<TElement>>.NativeClassPtr);
				RandomListAccess.LongWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.LongWeightedElementGenerator<TElement>>.NativeClassPtr, 100664386);
				RandomListAccess.LongWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.LongWeightedElementGenerator<TElement>>.NativeClassPtr, 100664387);
				RandomListAccess.LongWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.LongWeightedElementGenerator<TElement>>.NativeClassPtr, 100664388);
				RandomListAccess.LongWeightedElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.LongWeightedElementGenerator<TElement>>.NativeClassPtr, 100664389);
				RandomListAccess.LongWeightedElementGenerator<TElement>.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.LongWeightedElementGenerator<TElement>>.NativeClassPtr, 100664390);
			}

			// Token: 0x0600060C RID: 1548 RVA: 0x0002DA8A File Offset: 0x0002BC8A
			public LongWeightedElementGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040004C1 RID: 1217
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_0;

			// Token: 0x040004C2 RID: 1218
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int64_0;

			// Token: 0x040004C3 RID: 1219
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_Int64_0;

			// Token: 0x040004C4 RID: 1220
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0;

			// Token: 0x040004C5 RID: 1221
			private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0;
		}

		// Token: 0x02000082 RID: 130
		public class ULongWeightedIndexGenerator : RandomListAccess.WeightedIndexGenerator<ulong, ulong, ulong>
		{
			// Token: 0x0600060D RID: 1549 RVA: 0x0002DA94 File Offset: 0x0002BC94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980613, XrefRangeEnd = 980616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ULongWeightedIndexGenerator(IRandom random, int elementCount, Il2CppStructArray<ulong> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.ULongWeightedIndexGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.ULongWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600060E RID: 1550 RVA: 0x0002DB24 File Offset: 0x0002BD24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980616, XrefRangeEnd = 980619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ULongWeightedIndexGenerator(IRandom random, int elementCount, Func<int, ulong> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.ULongWeightedIndexGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.ULongWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600060F RID: 1551 RVA: 0x0002DBB4 File Offset: 0x0002BDB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980619, XrefRangeEnd = 980621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.ULongWeightedIndexGenerator.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000610 RID: 1552 RVA: 0x0002DC10 File Offset: 0x0002BE10
			[CallerCount(0)]
			public unsafe override void SumWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.ULongWeightedIndexGenerator.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000611 RID: 1553 RVA: 0x0002DC60 File Offset: 0x0002BE60
			// Note: this type is marked as 'beforefieldinit'.
			static ULongWeightedIndexGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.ULongWeightedIndexGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "ULongWeightedIndexGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.ULongWeightedIndexGenerator>.NativeClassPtr);
				RandomListAccess.ULongWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ULongWeightedIndexGenerator>.NativeClassPtr, 100664391);
				RandomListAccess.ULongWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ULongWeightedIndexGenerator>.NativeClassPtr, 100664392);
				RandomListAccess.ULongWeightedIndexGenerator.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ULongWeightedIndexGenerator>.NativeClassPtr, 100664393);
				RandomListAccess.ULongWeightedIndexGenerator.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ULongWeightedIndexGenerator>.NativeClassPtr, 100664394);
			}

			// Token: 0x06000612 RID: 1554 RVA: 0x0002DCDB File Offset: 0x0002BEDB
			public ULongWeightedIndexGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040004C6 RID: 1222
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_UInt64_0;

			// Token: 0x040004C7 RID: 1223
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_UInt64_0;

			// Token: 0x040004C8 RID: 1224
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0;

			// Token: 0x040004C9 RID: 1225
			private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0;
		}

		// Token: 0x02000083 RID: 131
		public class ULongWeightedElementGenerator<TElement> : RandomListAccess.WeightedElementGenerator<TElement, ulong, ulong, ulong>
		{
			// Token: 0x06000613 RID: 1555 RVA: 0x0002DCE4 File Offset: 0x0002BEE4
			[CallerCount(30)]
			[CachedScanResults(RefRangeStart = 980304, RefRangeEnd = 980334, XrefRangeStart = 980304, XrefRangeEnd = 980334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ULongWeightedElementGenerator(IRandom random, IList<TElement> list, Il2CppStructArray<ulong> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.ULongWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.ULongWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000614 RID: 1556 RVA: 0x0002DD78 File Offset: 0x0002BF78
			[CallerCount(0)]
			public unsafe ULongWeightedElementGenerator(IRandom random, IList<TElement> list, int elementCount, Il2CppStructArray<ulong> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.ULongWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.ULongWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000615 RID: 1557 RVA: 0x0002DE20 File Offset: 0x0002C020
			[CallerCount(0)]
			public unsafe ULongWeightedElementGenerator(IRandom random, IList<TElement> list, Func<int, ulong> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.ULongWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.ULongWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000616 RID: 1558 RVA: 0x0002DEB4 File Offset: 0x0002C0B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980621, XrefRangeEnd = 980622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.ULongWeightedElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000617 RID: 1559 RVA: 0x0002DF10 File Offset: 0x0002C110
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void SumWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.ULongWeightedElementGenerator<TElement>.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000618 RID: 1560 RVA: 0x0002DF60 File Offset: 0x0002C160
			// Note: this type is marked as 'beforefieldinit'.
			static ULongWeightedElementGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.ULongWeightedElementGenerator<TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "ULongWeightedElementGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.ULongWeightedElementGenerator<TElement>>.NativeClassPtr);
				RandomListAccess.ULongWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ULongWeightedElementGenerator<TElement>>.NativeClassPtr, 100664395);
				RandomListAccess.ULongWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ULongWeightedElementGenerator<TElement>>.NativeClassPtr, 100664396);
				RandomListAccess.ULongWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ULongWeightedElementGenerator<TElement>>.NativeClassPtr, 100664397);
				RandomListAccess.ULongWeightedElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ULongWeightedElementGenerator<TElement>>.NativeClassPtr, 100664398);
				RandomListAccess.ULongWeightedElementGenerator<TElement>.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.ULongWeightedElementGenerator<TElement>>.NativeClassPtr, 100664399);
			}

			// Token: 0x06000619 RID: 1561 RVA: 0x0002E02A File Offset: 0x0002C22A
			public ULongWeightedElementGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040004CA RID: 1226
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_0;

			// Token: 0x040004CB RID: 1227
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt64_0;

			// Token: 0x040004CC RID: 1228
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_UInt64_0;

			// Token: 0x040004CD RID: 1229
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0;

			// Token: 0x040004CE RID: 1230
			private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0;
		}

		// Token: 0x02000084 RID: 132
		public class FloatWeightedIndexGenerator : RandomListAccess.WeightedIndexGenerator<float, float, uint>
		{
			// Token: 0x0600061A RID: 1562 RVA: 0x0002E034 File Offset: 0x0002C234
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980622, XrefRangeEnd = 980625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatWeightedIndexGenerator(IRandom random, int elementCount, Il2CppStructArray<float> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.FloatWeightedIndexGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.FloatWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600061B RID: 1563 RVA: 0x0002E0C4 File Offset: 0x0002C2C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980625, XrefRangeEnd = 980628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatWeightedIndexGenerator(IRandom random, int elementCount, Func<int, float> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.FloatWeightedIndexGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.FloatWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600061C RID: 1564 RVA: 0x0002E154 File Offset: 0x0002C354
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980628, XrefRangeEnd = 980630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.FloatWeightedIndexGenerator.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600061D RID: 1565 RVA: 0x0002E1B0 File Offset: 0x0002C3B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980630, XrefRangeEnd = 980631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void SumWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.FloatWeightedIndexGenerator.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600061E RID: 1566 RVA: 0x0002E200 File Offset: 0x0002C400
			// Note: this type is marked as 'beforefieldinit'.
			static FloatWeightedIndexGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.FloatWeightedIndexGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "FloatWeightedIndexGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.FloatWeightedIndexGenerator>.NativeClassPtr);
				RandomListAccess.FloatWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.FloatWeightedIndexGenerator>.NativeClassPtr, 100664400);
				RandomListAccess.FloatWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.FloatWeightedIndexGenerator>.NativeClassPtr, 100664401);
				RandomListAccess.FloatWeightedIndexGenerator.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.FloatWeightedIndexGenerator>.NativeClassPtr, 100664402);
				RandomListAccess.FloatWeightedIndexGenerator.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.FloatWeightedIndexGenerator>.NativeClassPtr, 100664403);
			}

			// Token: 0x0600061F RID: 1567 RVA: 0x0002E27B File Offset: 0x0002C47B
			public FloatWeightedIndexGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040004CF RID: 1231
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_Single_0;

			// Token: 0x040004D0 RID: 1232
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_Single_0;

			// Token: 0x040004D1 RID: 1233
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0;

			// Token: 0x040004D2 RID: 1234
			private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0;
		}

		// Token: 0x02000085 RID: 133
		public class FloatWeightedElementGenerator<TElement> : RandomListAccess.WeightedElementGenerator<TElement, float, float, uint>
		{
			// Token: 0x06000620 RID: 1568 RVA: 0x0002E284 File Offset: 0x0002C484
			[CallerCount(30)]
			[CachedScanResults(RefRangeStart = 980304, RefRangeEnd = 980334, XrefRangeStart = 980304, XrefRangeEnd = 980334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatWeightedElementGenerator(IRandom random, IList<TElement> list, Il2CppStructArray<float> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.FloatWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.FloatWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000621 RID: 1569 RVA: 0x0002E318 File Offset: 0x0002C518
			[CallerCount(0)]
			public unsafe FloatWeightedElementGenerator(IRandom random, IList<TElement> list, int elementCount, Il2CppStructArray<float> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.FloatWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.FloatWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000622 RID: 1570 RVA: 0x0002E3C0 File Offset: 0x0002C5C0
			[CallerCount(0)]
			public unsafe FloatWeightedElementGenerator(IRandom random, IList<TElement> list, Func<int, float> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.FloatWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.FloatWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000623 RID: 1571 RVA: 0x0002E454 File Offset: 0x0002C654
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980631, XrefRangeEnd = 980632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.FloatWeightedElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000624 RID: 1572 RVA: 0x0002E4B0 File Offset: 0x0002C6B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void SumWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.FloatWeightedElementGenerator<TElement>.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000625 RID: 1573 RVA: 0x0002E500 File Offset: 0x0002C700
			// Note: this type is marked as 'beforefieldinit'.
			static FloatWeightedElementGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.FloatWeightedElementGenerator<TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "FloatWeightedElementGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.FloatWeightedElementGenerator<TElement>>.NativeClassPtr);
				RandomListAccess.FloatWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.FloatWeightedElementGenerator<TElement>>.NativeClassPtr, 100664404);
				RandomListAccess.FloatWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.FloatWeightedElementGenerator<TElement>>.NativeClassPtr, 100664405);
				RandomListAccess.FloatWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.FloatWeightedElementGenerator<TElement>>.NativeClassPtr, 100664406);
				RandomListAccess.FloatWeightedElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.FloatWeightedElementGenerator<TElement>>.NativeClassPtr, 100664407);
				RandomListAccess.FloatWeightedElementGenerator<TElement>.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.FloatWeightedElementGenerator<TElement>>.NativeClassPtr, 100664408);
			}

			// Token: 0x06000626 RID: 1574 RVA: 0x0002E5CA File Offset: 0x0002C7CA
			public FloatWeightedElementGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040004D3 RID: 1235
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_0;

			// Token: 0x040004D4 RID: 1236
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Single_0;

			// Token: 0x040004D5 RID: 1237
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_Single_0;

			// Token: 0x040004D6 RID: 1238
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0;

			// Token: 0x040004D7 RID: 1239
			private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0;
		}

		// Token: 0x02000086 RID: 134
		public class DoubleWeightedIndexGenerator : RandomListAccess.WeightedIndexGenerator<double, double, ulong>
		{
			// Token: 0x06000627 RID: 1575 RVA: 0x0002E5D4 File Offset: 0x0002C7D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980632, XrefRangeEnd = 980635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoubleWeightedIndexGenerator(IRandom random, int elementCount, Il2CppStructArray<double> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.DoubleWeightedIndexGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.DoubleWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000628 RID: 1576 RVA: 0x0002E664 File Offset: 0x0002C864
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980635, XrefRangeEnd = 980638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoubleWeightedIndexGenerator(IRandom random, int elementCount, Func<int, double> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.DoubleWeightedIndexGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.DoubleWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000629 RID: 1577 RVA: 0x0002E6F4 File Offset: 0x0002C8F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980638, XrefRangeEnd = 980640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.DoubleWeightedIndexGenerator.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600062A RID: 1578 RVA: 0x0002E750 File Offset: 0x0002C950
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980640, XrefRangeEnd = 980641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void SumWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.DoubleWeightedIndexGenerator.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600062B RID: 1579 RVA: 0x0002E7A0 File Offset: 0x0002C9A0
			// Note: this type is marked as 'beforefieldinit'.
			static DoubleWeightedIndexGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.DoubleWeightedIndexGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "DoubleWeightedIndexGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.DoubleWeightedIndexGenerator>.NativeClassPtr);
				RandomListAccess.DoubleWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.DoubleWeightedIndexGenerator>.NativeClassPtr, 100664409);
				RandomListAccess.DoubleWeightedIndexGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.DoubleWeightedIndexGenerator>.NativeClassPtr, 100664410);
				RandomListAccess.DoubleWeightedIndexGenerator.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.DoubleWeightedIndexGenerator>.NativeClassPtr, 100664411);
				RandomListAccess.DoubleWeightedIndexGenerator.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.DoubleWeightedIndexGenerator>.NativeClassPtr, 100664412);
			}

			// Token: 0x0600062C RID: 1580 RVA: 0x0002E81B File Offset: 0x0002CA1B
			public DoubleWeightedIndexGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040004D8 RID: 1240
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Il2CppStructArray_1_Double_0;

			// Token: 0x040004D9 RID: 1241
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Func_2_Int32_Double_0;

			// Token: 0x040004DA RID: 1242
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0;

			// Token: 0x040004DB RID: 1243
			private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0;
		}

		// Token: 0x02000087 RID: 135
		public class DoubleWeightedElementGenerator<TElement> : RandomListAccess.WeightedElementGenerator<TElement, double, double, ulong>
		{
			// Token: 0x0600062D RID: 1581 RVA: 0x0002E824 File Offset: 0x0002CA24
			[CallerCount(30)]
			[CachedScanResults(RefRangeStart = 980304, RefRangeEnd = 980334, XrefRangeStart = 980304, XrefRangeEnd = 980334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoubleWeightedElementGenerator(IRandom random, IList<TElement> list, Il2CppStructArray<double> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.DoubleWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.DoubleWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600062E RID: 1582 RVA: 0x0002E8B8 File Offset: 0x0002CAB8
			[CallerCount(0)]
			public unsafe DoubleWeightedElementGenerator(IRandom random, IList<TElement> list, int elementCount, Il2CppStructArray<double> weights)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.DoubleWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.DoubleWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600062F RID: 1583 RVA: 0x0002E960 File Offset: 0x0002CB60
			[CallerCount(0)]
			public unsafe DoubleWeightedElementGenerator(IRandom random, IList<TElement> list, Func<int, double> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomListAccess.DoubleWeightedElementGenerator<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomListAccess.DoubleWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000630 RID: 1584 RVA: 0x0002E9F4 File Offset: 0x0002CBF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980641, XrefRangeEnd = 980642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int NextIndex()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.DoubleWeightedElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000631 RID: 1585 RVA: 0x0002EA50 File Offset: 0x0002CC50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void SumWeights()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomListAccess.DoubleWeightedElementGenerator<TElement>.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000632 RID: 1586 RVA: 0x0002EAA0 File Offset: 0x0002CCA0
			// Note: this type is marked as 'beforefieldinit'.
			static DoubleWeightedElementGenerator()
			{
				Il2CppClassPointerStore<RandomListAccess.DoubleWeightedElementGenerator<TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr, "DoubleWeightedElementGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomListAccess.DoubleWeightedElementGenerator<TElement>>.NativeClassPtr);
				RandomListAccess.DoubleWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.DoubleWeightedElementGenerator<TElement>>.NativeClassPtr, 100664413);
				RandomListAccess.DoubleWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.DoubleWeightedElementGenerator<TElement>>.NativeClassPtr, 100664414);
				RandomListAccess.DoubleWeightedElementGenerator<TElement>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.DoubleWeightedElementGenerator<TElement>>.NativeClassPtr, 100664415);
				RandomListAccess.DoubleWeightedElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.DoubleWeightedElementGenerator<TElement>>.NativeClassPtr, 100664416);
				RandomListAccess.DoubleWeightedElementGenerator<TElement>.NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomListAccess.DoubleWeightedElementGenerator<TElement>>.NativeClassPtr, 100664417);
			}

			// Token: 0x06000633 RID: 1587 RVA: 0x0002EB6A File Offset: 0x0002CD6A
			public DoubleWeightedElementGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040004DC RID: 1244
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_0;

			// Token: 0x040004DD RID: 1245
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Double_0;

			// Token: 0x040004DE RID: 1246
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_IList_1_TElement_Func_2_Int32_Double_0;

			// Token: 0x040004DF RID: 1247
			private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Virtual_Int32_0;

			// Token: 0x040004E0 RID: 1248
			private static readonly IntPtr NativeMethodInfoPtr_SumWeights_Protected_Virtual_Void_0;
		}

		// Token: 0x02000088 RID: 136
		private sealed class MethodInfoStoreGeneric_Index_Public_Static_Int32_IRandom_IList_1_TElement_0<TElement>
		{
			// Token: 0x040004E1 RID: 1249
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_Index_Public_Static_Int32_IRandom_IList_1_TElement_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000089 RID: 137
		private sealed class MethodInfoStoreGeneric_RandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_0<TElement>
		{
			// Token: 0x040004E2 RID: 1250
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_RandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008A RID: 138
		private sealed class MethodInfoStoreGeneric_Element_Public_Static_TElement_IRandom_IList_1_TElement_0<TElement>
		{
			// Token: 0x040004E3 RID: 1251
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_Element_Public_Static_TElement_IRandom_IList_1_TElement_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008B RID: 139
		private sealed class MethodInfoStoreGeneric_RandomElement_Public_Static_TElement_IList_1_TElement_IRandom_0<TElement>
		{
			// Token: 0x040004E4 RID: 1252
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_RandomElement_Public_Static_TElement_IList_1_TElement_IRandom_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008C RID: 140
		private sealed class MethodInfoStoreGeneric_MakeIndexGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_IList_1_TElement_0<TElement>
		{
			// Token: 0x040004E5 RID: 1253
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeIndexGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_IList_1_TElement_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008D RID: 141
		private sealed class MethodInfoStoreGeneric_MakeElementGenerator_Public_Static_IElementGenerator_1_TElement_IRandom_IList_1_TElement_0<TElement>
		{
			// Token: 0x040004E6 RID: 1254
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeElementGenerator_Public_Static_IElementGenerator_1_TElement_IRandom_IList_1_TElement_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008E RID: 142
		private sealed class MethodInfoStoreGeneric_MakeRandomIndexGenerator_Public_Static_IRangeGenerator_1_Int32_IList_1_TElement_IRandom_0<TElement>
		{
			// Token: 0x040004E7 RID: 1255
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeRandomIndexGenerator_Public_Static_IRangeGenerator_1_Int32_IList_1_TElement_IRandom_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008F RID: 143
		private sealed class MethodInfoStoreGeneric_MakeRandomElementGenerator_Public_Static_IElementGenerator_1_TElement_IList_1_TElement_IRandom_0<TElement>
		{
			// Token: 0x040004E8 RID: 1256
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeRandomElementGenerator_Public_Static_IElementGenerator_1_TElement_IList_1_TElement_IRandom_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000090 RID: 144
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_0<TElement>
		{
			// Token: 0x040004E9 RID: 1257
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000091 RID: 145
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_Int32_0<TElement>
		{
			// Token: 0x040004EA RID: 1258
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000092 RID: 146
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_SByte_0<TElement>
		{
			// Token: 0x040004EB RID: 1259
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_SByte_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000093 RID: 147
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_SByte_Int32_0<TElement>
		{
			// Token: 0x040004EC RID: 1260
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_SByte_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000094 RID: 148
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_0<TElement>
		{
			// Token: 0x040004ED RID: 1261
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000095 RID: 149
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_UInt32_0<TElement>
		{
			// Token: 0x040004EE RID: 1262
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000096 RID: 150
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Byte_0<TElement>
		{
			// Token: 0x040004EF RID: 1263
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Byte_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000097 RID: 151
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Byte_UInt32_0<TElement>
		{
			// Token: 0x040004F0 RID: 1264
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Byte_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000098 RID: 152
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_0<TElement>
		{
			// Token: 0x040004F1 RID: 1265
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000099 RID: 153
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_Int32_0<TElement>
		{
			// Token: 0x040004F2 RID: 1266
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009A RID: 154
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int16_0<TElement>
		{
			// Token: 0x040004F3 RID: 1267
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int16_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009B RID: 155
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int16_Int32_0<TElement>
		{
			// Token: 0x040004F4 RID: 1268
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int16_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009C RID: 156
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_0<TElement>
		{
			// Token: 0x040004F5 RID: 1269
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009D RID: 157
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_UInt32_0<TElement>
		{
			// Token: 0x040004F6 RID: 1270
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009E RID: 158
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt16_0<TElement>
		{
			// Token: 0x040004F7 RID: 1271
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt16_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009F RID: 159
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt16_UInt32_0<TElement>
		{
			// Token: 0x040004F8 RID: 1272
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt16_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000A0 RID: 160
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_0<TElement>
		{
			// Token: 0x040004F9 RID: 1273
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000A1 RID: 161
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_Int32_0<TElement>
		{
			// Token: 0x040004FA RID: 1274
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000A2 RID: 162
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int32_0<TElement>
		{
			// Token: 0x040004FB RID: 1275
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000A3 RID: 163
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int32_Int32_0<TElement>
		{
			// Token: 0x040004FC RID: 1276
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int32_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000A4 RID: 164
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_Int32_0<TElement>
		{
			// Token: 0x040004FD RID: 1277
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000A5 RID: 165
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_0<TElement>
		{
			// Token: 0x040004FE RID: 1278
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000A6 RID: 166
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_UInt32_0<TElement>
		{
			// Token: 0x040004FF RID: 1279
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000A7 RID: 167
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt32_0<TElement>
		{
			// Token: 0x04000500 RID: 1280
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000A8 RID: 168
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt32_UInt32_0<TElement>
		{
			// Token: 0x04000501 RID: 1281
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt32_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000A9 RID: 169
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_UInt32_0<TElement>
		{
			// Token: 0x04000502 RID: 1282
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000AA RID: 170
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_0<TElement>
		{
			// Token: 0x04000503 RID: 1283
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000AB RID: 171
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_Int64_0<TElement>
		{
			// Token: 0x04000504 RID: 1284
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_Int64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000AC RID: 172
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int64_0<TElement>
		{
			// Token: 0x04000505 RID: 1285
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000AD RID: 173
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int64_Int64_0<TElement>
		{
			// Token: 0x04000506 RID: 1286
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int64_Int64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000AE RID: 174
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_Int64_0<TElement>
		{
			// Token: 0x04000507 RID: 1287
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_Int64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000AF RID: 175
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_0<TElement>
		{
			// Token: 0x04000508 RID: 1288
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000B0 RID: 176
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_UInt64_0<TElement>
		{
			// Token: 0x04000509 RID: 1289
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_UInt64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000B1 RID: 177
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt64_0<TElement>
		{
			// Token: 0x0400050A RID: 1290
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000B2 RID: 178
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt64_UInt64_0<TElement>
		{
			// Token: 0x0400050B RID: 1291
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_UInt64_UInt64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000B3 RID: 179
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_UInt64_0<TElement>
		{
			// Token: 0x0400050C RID: 1292
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_UInt64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000B4 RID: 180
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_0<TElement>
		{
			// Token: 0x0400050D RID: 1293
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000B5 RID: 181
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_Single_0<TElement>
		{
			// Token: 0x0400050E RID: 1294
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_Single_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000B6 RID: 182
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Single_0<TElement>
		{
			// Token: 0x0400050F RID: 1295
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Single_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000B7 RID: 183
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Single_Single_0<TElement>
		{
			// Token: 0x04000510 RID: 1296
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Single_Single_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000B8 RID: 184
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_Single_0<TElement>
		{
			// Token: 0x04000511 RID: 1297
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_Single_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000B9 RID: 185
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_0<TElement>
		{
			// Token: 0x04000512 RID: 1298
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000BA RID: 186
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_Double_0<TElement>
		{
			// Token: 0x04000513 RID: 1299
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_Double_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000BB RID: 187
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Double_0<TElement>
		{
			// Token: 0x04000514 RID: 1300
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Double_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000BC RID: 188
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Double_Double_0<TElement>
		{
			// Token: 0x04000515 RID: 1301
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndex_Public_Static_Int32_IList_1_TElement_IRandom_Func_2_Int32_Double_Double_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000BD RID: 189
		private sealed class MethodInfoStoreGeneric_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_Double_0<TElement>
		{
			// Token: 0x04000516 RID: 1302
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomIndexBinarySearch_Public_Static_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_Double_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000BE RID: 190
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_SByte_0<TElement>
		{
			// Token: 0x04000517 RID: 1303
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_SByte_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000BF RID: 191
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_SByte_Int32_0<TElement>
		{
			// Token: 0x04000518 RID: 1304
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_SByte_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000C0 RID: 192
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_SByte_0<TElement>
		{
			// Token: 0x04000519 RID: 1305
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_SByte_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000C1 RID: 193
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_SByte_Int32_0<TElement>
		{
			// Token: 0x0400051A RID: 1306
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_SByte_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000C2 RID: 194
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_0<TElement>
		{
			// Token: 0x0400051B RID: 1307
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000C3 RID: 195
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_Int32_0<TElement>
		{
			// Token: 0x0400051C RID: 1308
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000C4 RID: 196
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_SByte_0<TElement>
		{
			// Token: 0x0400051D RID: 1309
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_SByte_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000C5 RID: 197
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_SByte_Int32_0<TElement>
		{
			// Token: 0x0400051E RID: 1310
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_SByte_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000C6 RID: 198
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Byte_0<TElement>
		{
			// Token: 0x0400051F RID: 1311
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Byte_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000C7 RID: 199
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Byte_UInt32_0<TElement>
		{
			// Token: 0x04000520 RID: 1312
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Byte_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000C8 RID: 200
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Byte_0<TElement>
		{
			// Token: 0x04000521 RID: 1313
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Byte_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000C9 RID: 201
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Byte_UInt32_0<TElement>
		{
			// Token: 0x04000522 RID: 1314
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Byte_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000CA RID: 202
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_0<TElement>
		{
			// Token: 0x04000523 RID: 1315
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000CB RID: 203
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_UInt32_0<TElement>
		{
			// Token: 0x04000524 RID: 1316
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000CC RID: 204
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Byte_0<TElement>
		{
			// Token: 0x04000525 RID: 1317
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Byte_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000CD RID: 205
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Byte_UInt32_0<TElement>
		{
			// Token: 0x04000526 RID: 1318
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Byte_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000CE RID: 206
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int16_0<TElement>
		{
			// Token: 0x04000527 RID: 1319
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int16_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000CF RID: 207
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int16_Int32_0<TElement>
		{
			// Token: 0x04000528 RID: 1320
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int16_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000D0 RID: 208
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int16_0<TElement>
		{
			// Token: 0x04000529 RID: 1321
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int16_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000D1 RID: 209
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int16_Int32_0<TElement>
		{
			// Token: 0x0400052A RID: 1322
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int16_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000D2 RID: 210
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_0<TElement>
		{
			// Token: 0x0400052B RID: 1323
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000D3 RID: 211
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_Int32_0<TElement>
		{
			// Token: 0x0400052C RID: 1324
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000D4 RID: 212
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int16_0<TElement>
		{
			// Token: 0x0400052D RID: 1325
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int16_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000D5 RID: 213
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int16_Int32_0<TElement>
		{
			// Token: 0x0400052E RID: 1326
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int16_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000D6 RID: 214
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt16_0<TElement>
		{
			// Token: 0x0400052F RID: 1327
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt16_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000D7 RID: 215
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt16_UInt32_0<TElement>
		{
			// Token: 0x04000530 RID: 1328
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt16_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000D8 RID: 216
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt16_0<TElement>
		{
			// Token: 0x04000531 RID: 1329
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt16_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000D9 RID: 217
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt16_UInt32_0<TElement>
		{
			// Token: 0x04000532 RID: 1330
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt16_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000DA RID: 218
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_0<TElement>
		{
			// Token: 0x04000533 RID: 1331
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000DB RID: 219
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_UInt32_0<TElement>
		{
			// Token: 0x04000534 RID: 1332
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000DC RID: 220
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt16_0<TElement>
		{
			// Token: 0x04000535 RID: 1333
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt16_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000DD RID: 221
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt16_UInt32_0<TElement>
		{
			// Token: 0x04000536 RID: 1334
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt16_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000DE RID: 222
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_0<TElement>
		{
			// Token: 0x04000537 RID: 1335
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000DF RID: 223
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_Int32_0<TElement>
		{
			// Token: 0x04000538 RID: 1336
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000E0 RID: 224
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int32_0<TElement>
		{
			// Token: 0x04000539 RID: 1337
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000E1 RID: 225
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int32_Int32_0<TElement>
		{
			// Token: 0x0400053A RID: 1338
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int32_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000E2 RID: 226
		private sealed class MethodInfoStoreGeneric_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_Int32_0<TElement>
		{
			// Token: 0x0400053B RID: 1339
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000E3 RID: 227
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_0<TElement>
		{
			// Token: 0x0400053C RID: 1340
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000E4 RID: 228
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_Int32_0<TElement>
		{
			// Token: 0x0400053D RID: 1341
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000E5 RID: 229
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int32_0<TElement>
		{
			// Token: 0x0400053E RID: 1342
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000E6 RID: 230
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int32_Int32_0<TElement>
		{
			// Token: 0x0400053F RID: 1343
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int32_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000E7 RID: 231
		private sealed class MethodInfoStoreGeneric_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_Int32_0<TElement>
		{
			// Token: 0x04000540 RID: 1344
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000E8 RID: 232
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_0<TElement>
		{
			// Token: 0x04000541 RID: 1345
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000E9 RID: 233
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_UInt32_0<TElement>
		{
			// Token: 0x04000542 RID: 1346
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000EA RID: 234
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt32_0<TElement>
		{
			// Token: 0x04000543 RID: 1347
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000EB RID: 235
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt32_UInt32_0<TElement>
		{
			// Token: 0x04000544 RID: 1348
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt32_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000EC RID: 236
		private sealed class MethodInfoStoreGeneric_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_UInt32_0<TElement>
		{
			// Token: 0x04000545 RID: 1349
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000ED RID: 237
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_0<TElement>
		{
			// Token: 0x04000546 RID: 1350
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000EE RID: 238
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_UInt32_0<TElement>
		{
			// Token: 0x04000547 RID: 1351
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000EF RID: 239
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt32_0<TElement>
		{
			// Token: 0x04000548 RID: 1352
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000F0 RID: 240
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt32_UInt32_0<TElement>
		{
			// Token: 0x04000549 RID: 1353
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt32_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000F1 RID: 241
		private sealed class MethodInfoStoreGeneric_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_UInt32_0<TElement>
		{
			// Token: 0x0400054A RID: 1354
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000F2 RID: 242
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_0<TElement>
		{
			// Token: 0x0400054B RID: 1355
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000F3 RID: 243
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_Int64_0<TElement>
		{
			// Token: 0x0400054C RID: 1356
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_Int64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000F4 RID: 244
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int64_0<TElement>
		{
			// Token: 0x0400054D RID: 1357
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000F5 RID: 245
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int64_Int64_0<TElement>
		{
			// Token: 0x0400054E RID: 1358
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Int64_Int64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000F6 RID: 246
		private sealed class MethodInfoStoreGeneric_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_Int64_0<TElement>
		{
			// Token: 0x0400054F RID: 1359
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_Int64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000F7 RID: 247
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_0<TElement>
		{
			// Token: 0x04000550 RID: 1360
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000F8 RID: 248
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_Int64_0<TElement>
		{
			// Token: 0x04000551 RID: 1361
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_Int64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000F9 RID: 249
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int64_0<TElement>
		{
			// Token: 0x04000552 RID: 1362
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000FA RID: 250
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int64_Int64_0<TElement>
		{
			// Token: 0x04000553 RID: 1363
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Int64_Int64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000FB RID: 251
		private sealed class MethodInfoStoreGeneric_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_Int64_0<TElement>
		{
			// Token: 0x04000554 RID: 1364
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_Int64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000FC RID: 252
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_0<TElement>
		{
			// Token: 0x04000555 RID: 1365
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000FD RID: 253
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_UInt64_0<TElement>
		{
			// Token: 0x04000556 RID: 1366
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_UInt64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000FE RID: 254
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt64_0<TElement>
		{
			// Token: 0x04000557 RID: 1367
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x020000FF RID: 255
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt64_UInt64_0<TElement>
		{
			// Token: 0x04000558 RID: 1368
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_UInt64_UInt64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000100 RID: 256
		private sealed class MethodInfoStoreGeneric_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_UInt64_0<TElement>
		{
			// Token: 0x04000559 RID: 1369
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_UInt64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000101 RID: 257
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_0<TElement>
		{
			// Token: 0x0400055A RID: 1370
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000102 RID: 258
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_UInt64_0<TElement>
		{
			// Token: 0x0400055B RID: 1371
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_UInt64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000103 RID: 259
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt64_0<TElement>
		{
			// Token: 0x0400055C RID: 1372
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000104 RID: 260
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt64_UInt64_0<TElement>
		{
			// Token: 0x0400055D RID: 1373
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_UInt64_UInt64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000105 RID: 261
		private sealed class MethodInfoStoreGeneric_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_UInt64_0<TElement>
		{
			// Token: 0x0400055E RID: 1374
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_UInt64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000106 RID: 262
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_0<TElement>
		{
			// Token: 0x0400055F RID: 1375
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000107 RID: 263
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_Single_0<TElement>
		{
			// Token: 0x04000560 RID: 1376
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_Single_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000108 RID: 264
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Single_0<TElement>
		{
			// Token: 0x04000561 RID: 1377
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Single_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000109 RID: 265
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Single_Single_0<TElement>
		{
			// Token: 0x04000562 RID: 1378
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Single_Single_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200010A RID: 266
		private sealed class MethodInfoStoreGeneric_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_Single_0<TElement>
		{
			// Token: 0x04000563 RID: 1379
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_Single_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200010B RID: 267
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_0<TElement>
		{
			// Token: 0x04000564 RID: 1380
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200010C RID: 268
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_Single_0<TElement>
		{
			// Token: 0x04000565 RID: 1381
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_Single_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200010D RID: 269
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Single_0<TElement>
		{
			// Token: 0x04000566 RID: 1382
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Single_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200010E RID: 270
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Single_Single_0<TElement>
		{
			// Token: 0x04000567 RID: 1383
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Single_Single_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200010F RID: 271
		private sealed class MethodInfoStoreGeneric_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_Single_0<TElement>
		{
			// Token: 0x04000568 RID: 1384
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_Single_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000110 RID: 272
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_0<TElement>
		{
			// Token: 0x04000569 RID: 1385
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000111 RID: 273
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_Double_0<TElement>
		{
			// Token: 0x0400056A RID: 1386
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_Double_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000112 RID: 274
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Double_0<TElement>
		{
			// Token: 0x0400056B RID: 1387
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Double_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000113 RID: 275
		private sealed class MethodInfoStoreGeneric_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Double_Double_0<TElement>
		{
			// Token: 0x0400056C RID: 1388
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElement_Public_Static_TElement_IRandom_IList_1_TElement_Func_2_Int32_Double_Double_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000114 RID: 276
		private sealed class MethodInfoStoreGeneric_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_Double_0<TElement>
		{
			// Token: 0x0400056D RID: 1389
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedElementBinarySearch_Public_Static_TElement_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_Double_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000115 RID: 277
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_0<TElement>
		{
			// Token: 0x0400056E RID: 1390
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000116 RID: 278
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_Double_0<TElement>
		{
			// Token: 0x0400056F RID: 1391
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_Double_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000117 RID: 279
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Double_0<TElement>
		{
			// Token: 0x04000570 RID: 1392
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Double_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000118 RID: 280
		private sealed class MethodInfoStoreGeneric_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Double_Double_0<TElement>
		{
			// Token: 0x04000571 RID: 1393
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElement_Public_Static_TElement_IList_1_TElement_IRandom_Func_2_Int32_Double_Double_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000119 RID: 281
		private sealed class MethodInfoStoreGeneric_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_Double_0<TElement>
		{
			// Token: 0x04000572 RID: 1394
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_WeightedRandomElementBinarySearch_Public_Static_TElement_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_Double_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200011A RID: 282
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IRandom_IList_1_TElement_Il2CppStructArray_1_SByte_0<TElement>
		{
			// Token: 0x04000573 RID: 1395
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IRandom_IList_1_TElement_Il2CppStructArray_1_SByte_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200011B RID: 283
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_SByte_0<TElement>
		{
			// Token: 0x04000574 RID: 1396
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_SByte_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200011C RID: 284
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IRandom_IList_1_TElement_Func_2_Int32_SByte_0<TElement>
		{
			// Token: 0x04000575 RID: 1397
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IRandom_IList_1_TElement_Func_2_Int32_SByte_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200011D RID: 285
		private sealed class MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_0<TElement>
		{
			// Token: 0x04000576 RID: 1398
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_SByte_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200011E RID: 286
		private sealed class MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IList_1_TElement_IRandom_Func_2_Int32_SByte_0<TElement>
		{
			// Token: 0x04000577 RID: 1399
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_SByte_Int32_IList_1_TElement_IRandom_Func_2_Int32_SByte_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200011F RID: 287
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IRandom_IList_1_TElement_Il2CppStructArray_1_Byte_0<TElement>
		{
			// Token: 0x04000578 RID: 1400
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IRandom_IList_1_TElement_Il2CppStructArray_1_Byte_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000120 RID: 288
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Byte_0<TElement>
		{
			// Token: 0x04000579 RID: 1401
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Byte_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000121 RID: 289
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IRandom_IList_1_TElement_Func_2_Int32_Byte_0<TElement>
		{
			// Token: 0x0400057A RID: 1402
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IRandom_IList_1_TElement_Func_2_Int32_Byte_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000122 RID: 290
		private sealed class MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_0<TElement>
		{
			// Token: 0x0400057B RID: 1403
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IList_1_TElement_IRandom_Il2CppStructArray_1_Byte_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000123 RID: 291
		private sealed class MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IList_1_TElement_IRandom_Func_2_Int32_Byte_0<TElement>
		{
			// Token: 0x0400057C RID: 1404
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Byte_UInt32_IList_1_TElement_IRandom_Func_2_Int32_Byte_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000124 RID: 292
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IRandom_IList_1_TElement_Il2CppStructArray_1_Int16_0<TElement>
		{
			// Token: 0x0400057D RID: 1405
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IRandom_IList_1_TElement_Il2CppStructArray_1_Int16_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000125 RID: 293
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int16_0<TElement>
		{
			// Token: 0x0400057E RID: 1406
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int16_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000126 RID: 294
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IRandom_IList_1_TElement_Func_2_Int32_Int16_0<TElement>
		{
			// Token: 0x0400057F RID: 1407
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IRandom_IList_1_TElement_Func_2_Int32_Int16_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000127 RID: 295
		private sealed class MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_0<TElement>
		{
			// Token: 0x04000580 RID: 1408
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int16_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000128 RID: 296
		private sealed class MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int16_0<TElement>
		{
			// Token: 0x04000581 RID: 1409
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int16_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int16_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000129 RID: 297
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt16_0<TElement>
		{
			// Token: 0x04000582 RID: 1410
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt16_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200012A RID: 298
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt16_0<TElement>
		{
			// Token: 0x04000583 RID: 1411
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt16_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200012B RID: 299
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IRandom_IList_1_TElement_Func_2_Int32_UInt16_0<TElement>
		{
			// Token: 0x04000584 RID: 1412
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IRandom_IList_1_TElement_Func_2_Int32_UInt16_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200012C RID: 300
		private sealed class MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_0<TElement>
		{
			// Token: 0x04000585 RID: 1413
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt16_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200012D RID: 301
		private sealed class MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IList_1_TElement_IRandom_Func_2_Int32_UInt16_0<TElement>
		{
			// Token: 0x04000586 RID: 1414
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt16_UInt32_IList_1_TElement_IRandom_Func_2_Int32_UInt16_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200012E RID: 302
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_0<TElement>
		{
			// Token: 0x04000587 RID: 1415
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IRandom_IList_1_TElement_Il2CppStructArray_1_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200012F RID: 303
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int32_0<TElement>
		{
			// Token: 0x04000588 RID: 1416
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000130 RID: 304
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IRandom_IList_1_TElement_Func_2_Int32_Int32_0<TElement>
		{
			// Token: 0x04000589 RID: 1417
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IRandom_IList_1_TElement_Func_2_Int32_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000131 RID: 305
		private sealed class MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_0<TElement>
		{
			// Token: 0x0400058A RID: 1418
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IList_1_TElement_IRandom_Il2CppStructArray_1_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000132 RID: 306
		private sealed class MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int32_0<TElement>
		{
			// Token: 0x0400058B RID: 1419
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int32_Int32_IList_1_TElement_IRandom_Func_2_Int32_Int32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000133 RID: 307
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_0<TElement>
		{
			// Token: 0x0400058C RID: 1420
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000134 RID: 308
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt32_0<TElement>
		{
			// Token: 0x0400058D RID: 1421
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000135 RID: 309
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IRandom_IList_1_TElement_Func_2_Int32_UInt32_0<TElement>
		{
			// Token: 0x0400058E RID: 1422
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IRandom_IList_1_TElement_Func_2_Int32_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000136 RID: 310
		private sealed class MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_0<TElement>
		{
			// Token: 0x0400058F RID: 1423
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000137 RID: 311
		private sealed class MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IList_1_TElement_IRandom_Func_2_Int32_UInt32_0<TElement>
		{
			// Token: 0x04000590 RID: 1424
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt32_UInt32_IList_1_TElement_IRandom_Func_2_Int32_UInt32_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000138 RID: 312
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_0<TElement>
		{
			// Token: 0x04000591 RID: 1425
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IRandom_IList_1_TElement_Il2CppStructArray_1_Int64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000139 RID: 313
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int64_0<TElement>
		{
			// Token: 0x04000592 RID: 1426
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Int64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200013A RID: 314
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IRandom_IList_1_TElement_Func_2_Int32_Int64_0<TElement>
		{
			// Token: 0x04000593 RID: 1427
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IRandom_IList_1_TElement_Func_2_Int32_Int64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200013B RID: 315
		private sealed class MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_0<TElement>
		{
			// Token: 0x04000594 RID: 1428
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IList_1_TElement_IRandom_Il2CppStructArray_1_Int64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200013C RID: 316
		private sealed class MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IList_1_TElement_IRandom_Func_2_Int32_Int64_0<TElement>
		{
			// Token: 0x04000595 RID: 1429
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Int64_Int64_IList_1_TElement_IRandom_Func_2_Int32_Int64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200013D RID: 317
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_0<TElement>
		{
			// Token: 0x04000596 RID: 1430
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IRandom_IList_1_TElement_Il2CppStructArray_1_UInt64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200013E RID: 318
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt64_0<TElement>
		{
			// Token: 0x04000597 RID: 1431
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_UInt64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200013F RID: 319
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IRandom_IList_1_TElement_Func_2_Int32_UInt64_0<TElement>
		{
			// Token: 0x04000598 RID: 1432
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IRandom_IList_1_TElement_Func_2_Int32_UInt64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000140 RID: 320
		private sealed class MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_0<TElement>
		{
			// Token: 0x04000599 RID: 1433
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IList_1_TElement_IRandom_Il2CppStructArray_1_UInt64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000141 RID: 321
		private sealed class MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IList_1_TElement_IRandom_Func_2_Int32_UInt64_0<TElement>
		{
			// Token: 0x0400059A RID: 1434
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_UInt64_UInt64_IList_1_TElement_IRandom_Func_2_Int32_UInt64_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000142 RID: 322
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_0<TElement>
		{
			// Token: 0x0400059B RID: 1435
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IRandom_IList_1_TElement_Il2CppStructArray_1_Single_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000143 RID: 323
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Single_0<TElement>
		{
			// Token: 0x0400059C RID: 1436
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Single_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000144 RID: 324
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IRandom_IList_1_TElement_Func_2_Int32_Single_0<TElement>
		{
			// Token: 0x0400059D RID: 1437
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IRandom_IList_1_TElement_Func_2_Int32_Single_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000145 RID: 325
		private sealed class MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_0<TElement>
		{
			// Token: 0x0400059E RID: 1438
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IList_1_TElement_IRandom_Il2CppStructArray_1_Single_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000146 RID: 326
		private sealed class MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IList_1_TElement_IRandom_Func_2_Int32_Single_0<TElement>
		{
			// Token: 0x0400059F RID: 1439
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Single_Single_IList_1_TElement_IRandom_Func_2_Int32_Single_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000147 RID: 327
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_0<TElement>
		{
			// Token: 0x040005A0 RID: 1440
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IRandom_IList_1_TElement_Il2CppStructArray_1_Double_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000148 RID: 328
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Double_0<TElement>
		{
			// Token: 0x040005A1 RID: 1441
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IRandom_IList_1_TElement_Int32_Il2CppStructArray_1_Double_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x02000149 RID: 329
		private sealed class MethodInfoStoreGeneric_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IRandom_IList_1_TElement_Func_2_Int32_Double_0<TElement>
		{
			// Token: 0x040005A2 RID: 1442
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IRandom_IList_1_TElement_Func_2_Int32_Double_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200014A RID: 330
		private sealed class MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_0<TElement>
		{
			// Token: 0x040005A3 RID: 1443
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IList_1_TElement_IRandom_Il2CppStructArray_1_Double_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}

		// Token: 0x0200014B RID: 331
		private sealed class MethodInfoStoreGeneric_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IList_1_TElement_IRandom_Func_2_Int32_Double_0<TElement>
		{
			// Token: 0x040005A4 RID: 1444
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomListAccess.NativeMethodInfoPtr_MakeWeightedRandomElementGenerator_Public_Static_IWeightedElementGenerator_3_TElement_Double_Double_IList_1_TElement_IRandom_Func_2_Int32_Double_0, Il2CppClassPointerStore<RandomListAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) }))));
		}
	}
}
