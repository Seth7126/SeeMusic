using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using MakeIt.Random.Detail;

namespace MakeIt.Random
{
	// Token: 0x0200014D RID: 333
	public static class RandomRangeGenerator : Object
	{
		// Token: 0x060006FB RID: 1787 RVA: 0x00032C94 File Offset: 0x00030E94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982534, XrefRangeEnd = 982535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<sbyte> MakeSByteGenerator(this IRandom random, bool excludeNegative = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref excludeNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeSByteGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<sbyte>>(intPtr3) : null;
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x00032D08 File Offset: 0x00030F08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982535, XrefRangeEnd = 982540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<byte> MakeByteGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeByteGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00032D68 File Offset: 0x00030F68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982540, XrefRangeEnd = 982541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<short> MakeShortGenerator(this IRandom random, bool excludeNegative = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref excludeNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeShortGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<short>>(intPtr3) : null;
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00032DDC File Offset: 0x00030FDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982541, XrefRangeEnd = 982546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<ushort> MakeUShortGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeUShortGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ushort>>(intPtr3) : null;
			}
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00032E3C File Offset: 0x0003103C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 982547, RefRangeEnd = 982557, XrefRangeStart = 982546, XrefRangeEnd = 982547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeIntGenerator(this IRandom random, bool excludeNegative = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref excludeNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeIntGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00032EB0 File Offset: 0x000310B0
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 982562, RefRangeEnd = 982572, XrefRangeStart = 982557, XrefRangeEnd = 982562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<uint> MakeUIntGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeUIntGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<uint>>(intPtr3) : null;
			}
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00032F10 File Offset: 0x00031110
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 982573, RefRangeEnd = 982583, XrefRangeStart = 982572, XrefRangeEnd = 982573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<long> MakeLongGenerator(this IRandom random, bool excludeNegative = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref excludeNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeLongGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<long>>(intPtr3) : null;
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00032F84 File Offset: 0x00031184
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 982589, RefRangeEnd = 982599, XrefRangeStart = 982583, XrefRangeEnd = 982589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<ulong> MakeULongGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeULongGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ulong>>(intPtr3) : null;
			}
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x00032FE4 File Offset: 0x000311E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982599, XrefRangeEnd = 982600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<sbyte> MakeRangeOOGenerator(this IRandom random, sbyte lowerExclusive, sbyte upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<sbyte>>(intPtr3) : null;
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x00033068 File Offset: 0x00031268
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982600, XrefRangeEnd = 982601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<sbyte> MakeRangeOOGenerator(this IRandom random, sbyte upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<sbyte>>(intPtr3) : null;
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x000330DC File Offset: 0x000312DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982601, XrefRangeEnd = 982602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<byte> MakeRangeOOGenerator(this IRandom random, byte lowerExclusive, byte upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<byte>>(intPtr3) : null;
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00033160 File Offset: 0x00031360
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982602, XrefRangeEnd = 982603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<byte> MakeRangeOOGenerator(this IRandom random, byte upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<byte>>(intPtr3) : null;
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x000331D4 File Offset: 0x000313D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982603, XrefRangeEnd = 982604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<short> MakeRangeOOGenerator(this IRandom random, short lowerExclusive, short upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<short>>(intPtr3) : null;
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x00033258 File Offset: 0x00031458
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982604, XrefRangeEnd = 982605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<short> MakeRangeOOGenerator(this IRandom random, short upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<short>>(intPtr3) : null;
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x000332CC File Offset: 0x000314CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982605, XrefRangeEnd = 982606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<ushort> MakeRangeOOGenerator(this IRandom random, ushort lowerExclusive, ushort upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ushort>>(intPtr3) : null;
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x00033350 File Offset: 0x00031550
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982606, XrefRangeEnd = 982607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<ushort> MakeRangeOOGenerator(this IRandom random, ushort upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ushort>>(intPtr3) : null;
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x000333C4 File Offset: 0x000315C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982607, XrefRangeEnd = 982608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeRangeOOGenerator(this IRandom random, int lowerExclusive, int upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x00033448 File Offset: 0x00031648
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982608, XrefRangeEnd = 982609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeRangeOOGenerator(this IRandom random, int upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x000334BC File Offset: 0x000316BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982609, XrefRangeEnd = 982610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<uint> MakeRangeOOGenerator(this IRandom random, uint lowerExclusive, uint upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<uint>>(intPtr3) : null;
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00033540 File Offset: 0x00031740
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982610, XrefRangeEnd = 982611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<uint> MakeRangeOOGenerator(this IRandom random, uint upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<uint>>(intPtr3) : null;
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x000335B4 File Offset: 0x000317B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982611, XrefRangeEnd = 982612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<long> MakeRangeOOGenerator(this IRandom random, long lowerExclusive, long upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<long>>(intPtr3) : null;
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x00033638 File Offset: 0x00031838
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982612, XrefRangeEnd = 982613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<long> MakeRangeOOGenerator(this IRandom random, long upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<long>>(intPtr3) : null;
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x000336AC File Offset: 0x000318AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982613, XrefRangeEnd = 982614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<ulong> MakeRangeOOGenerator(this IRandom random, ulong lowerExclusive, ulong upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ulong>>(intPtr3) : null;
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00033730 File Offset: 0x00031930
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982614, XrefRangeEnd = 982615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<ulong> MakeRangeOOGenerator(this IRandom random, ulong upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ulong>>(intPtr3) : null;
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x000337A4 File Offset: 0x000319A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeRangeOOGenerator(this IRandom random, float lowerExclusive, float upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x00033828 File Offset: 0x00031A28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeRangeOOGenerator(this IRandom random, float upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x0003389C File Offset: 0x00031A9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakePreciseRangeOOGenerator(this IRandom random, float lowerExclusive, float upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00033920 File Offset: 0x00031B20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakePreciseRangeOOGenerator(this IRandom random, float upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00033994 File Offset: 0x00031B94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakePreciseRangeOOGenerator(this IRandom random, double lowerExclusive, double upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeOOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00033A18 File Offset: 0x00031C18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakePreciseRangeOOGenerator(this IRandom random, double upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeOOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00033A8C File Offset: 0x00031C8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982615, XrefRangeEnd = 982616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<sbyte> MakeRangeCOGenerator(this IRandom random, sbyte lowerInclusive, sbyte upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<sbyte>>(intPtr3) : null;
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00033B10 File Offset: 0x00031D10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982616, XrefRangeEnd = 982617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<sbyte> MakeRangeCOGenerator(this IRandom random, sbyte upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<sbyte>>(intPtr3) : null;
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00033B84 File Offset: 0x00031D84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982617, XrefRangeEnd = 982618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<byte> MakeRangeCOGenerator(this IRandom random, byte lowerInclusive, byte upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<byte>>(intPtr3) : null;
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00033C08 File Offset: 0x00031E08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982618, XrefRangeEnd = 982619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<byte> MakeRangeCOGenerator(this IRandom random, byte upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<byte>>(intPtr3) : null;
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00033C7C File Offset: 0x00031E7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982619, XrefRangeEnd = 982620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<short> MakeRangeCOGenerator(this IRandom random, short lowerInclusive, short upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<short>>(intPtr3) : null;
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00033D00 File Offset: 0x00031F00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982620, XrefRangeEnd = 982621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<short> MakeRangeCOGenerator(this IRandom random, short upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<short>>(intPtr3) : null;
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x00033D74 File Offset: 0x00031F74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982621, XrefRangeEnd = 982622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<ushort> MakeRangeCOGenerator(this IRandom random, ushort lowerInclusive, ushort upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ushort>>(intPtr3) : null;
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x00033DF8 File Offset: 0x00031FF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982622, XrefRangeEnd = 982623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<ushort> MakeRangeCOGenerator(this IRandom random, ushort upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ushort>>(intPtr3) : null;
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x00033E6C File Offset: 0x0003206C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982623, XrefRangeEnd = 982624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeRangeCOGenerator(this IRandom random, int lowerInclusive, int upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00033EF0 File Offset: 0x000320F0
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 980732, RefRangeEnd = 980759, XrefRangeStart = 980732, XrefRangeEnd = 980759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeRangeCOGenerator(this IRandom random, int upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x00033F64 File Offset: 0x00032164
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982624, XrefRangeEnd = 982625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<uint> MakeRangeCOGenerator(this IRandom random, uint lowerInclusive, uint upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<uint>>(intPtr3) : null;
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x00033FE8 File Offset: 0x000321E8
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 980760, RefRangeEnd = 980773, XrefRangeStart = 980760, XrefRangeEnd = 980773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<uint> MakeRangeCOGenerator(this IRandom random, uint upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<uint>>(intPtr3) : null;
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x0003405C File Offset: 0x0003225C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982625, XrefRangeEnd = 982626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<long> MakeRangeCOGenerator(this IRandom random, long lowerInclusive, long upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<long>>(intPtr3) : null;
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x000340E0 File Offset: 0x000322E0
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 980774, RefRangeEnd = 980787, XrefRangeStart = 980774, XrefRangeEnd = 980787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<long> MakeRangeCOGenerator(this IRandom random, long upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<long>>(intPtr3) : null;
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00034154 File Offset: 0x00032354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982626, XrefRangeEnd = 982627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<ulong> MakeRangeCOGenerator(this IRandom random, ulong lowerInclusive, ulong upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ulong>>(intPtr3) : null;
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x000341D8 File Offset: 0x000323D8
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 980788, RefRangeEnd = 980801, XrefRangeStart = 980788, XrefRangeEnd = 980801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<ulong> MakeRangeCOGenerator(this IRandom random, ulong upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ulong>>(intPtr3) : null;
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x0003424C File Offset: 0x0003244C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeRangeCOGenerator(this IRandom random, float lowerInclusive, float upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x000342D0 File Offset: 0x000324D0
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 982079, RefRangeEnd = 982092, XrefRangeStart = 982079, XrefRangeEnd = 982092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeRangeCOGenerator(this IRandom random, float upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x00034344 File Offset: 0x00032544
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakeRangeCOGenerator(this IRandom random, double lowerInclusive, double upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x000343C8 File Offset: 0x000325C8
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 982372, RefRangeEnd = 982385, XrefRangeStart = 982372, XrefRangeEnd = 982385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakeRangeCOGenerator(this IRandom random, double upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x0003443C File Offset: 0x0003263C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakePreciseRangeCOGenerator(this IRandom random, float lowerInclusive, float upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x000344C0 File Offset: 0x000326C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakePreciseRangeCOGenerator(this IRandom random, float upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00034534 File Offset: 0x00032734
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakePreciseRangeCOGenerator(this IRandom random, double lowerInclusive, double upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x000345B8 File Offset: 0x000327B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakePreciseRangeCOGenerator(this IRandom random, double upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x0003462C File Offset: 0x0003282C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982627, XrefRangeEnd = 982628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<sbyte> MakeRangeOCGenerator(this IRandom random, sbyte lowerExclusive, sbyte upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<sbyte>>(intPtr3) : null;
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x000346B0 File Offset: 0x000328B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982628, XrefRangeEnd = 982629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<sbyte> MakeRangeOCGenerator(this IRandom random, sbyte upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<sbyte>>(intPtr3) : null;
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00034724 File Offset: 0x00032924
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982629, XrefRangeEnd = 982630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<byte> MakeRangeOCGenerator(this IRandom random, byte lowerExclusive, byte upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<byte>>(intPtr3) : null;
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x000347A8 File Offset: 0x000329A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982630, XrefRangeEnd = 982631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<byte> MakeRangeOCGenerator(this IRandom random, byte upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<byte>>(intPtr3) : null;
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x0003481C File Offset: 0x00032A1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982631, XrefRangeEnd = 982632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<short> MakeRangeOCGenerator(this IRandom random, short lowerExclusive, short upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<short>>(intPtr3) : null;
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x000348A0 File Offset: 0x00032AA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982632, XrefRangeEnd = 982633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<short> MakeRangeOCGenerator(this IRandom random, short upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<short>>(intPtr3) : null;
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00034914 File Offset: 0x00032B14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982633, XrefRangeEnd = 982634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<ushort> MakeRangeOCGenerator(this IRandom random, ushort lowerExclusive, ushort upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ushort>>(intPtr3) : null;
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00034998 File Offset: 0x00032B98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982634, XrefRangeEnd = 982635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<ushort> MakeRangeOCGenerator(this IRandom random, ushort upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ushort>>(intPtr3) : null;
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x00034A0C File Offset: 0x00032C0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982635, XrefRangeEnd = 982636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeRangeOCGenerator(this IRandom random, int lowerExclusive, int upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00034A90 File Offset: 0x00032C90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeRangeOCGenerator(this IRandom random, int upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x00034B04 File Offset: 0x00032D04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982636, XrefRangeEnd = 982637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<uint> MakeRangeOCGenerator(this IRandom random, uint lowerExclusive, uint upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<uint>>(intPtr3) : null;
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x00034B88 File Offset: 0x00032D88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982637, XrefRangeEnd = 982638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<uint> MakeRangeOCGenerator(this IRandom random, uint upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<uint>>(intPtr3) : null;
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x00034BFC File Offset: 0x00032DFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982638, XrefRangeEnd = 982639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<long> MakeRangeOCGenerator(this IRandom random, long lowerExclusive, long upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<long>>(intPtr3) : null;
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x00034C80 File Offset: 0x00032E80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982639, XrefRangeEnd = 982640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<long> MakeRangeOCGenerator(this IRandom random, long upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<long>>(intPtr3) : null;
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00034CF4 File Offset: 0x00032EF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982640, XrefRangeEnd = 982641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<ulong> MakeRangeOCGenerator(this IRandom random, ulong lowerExclusive, ulong upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ulong>>(intPtr3) : null;
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x00034D78 File Offset: 0x00032F78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982641, XrefRangeEnd = 982642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<ulong> MakeRangeOCGenerator(this IRandom random, ulong upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ulong>>(intPtr3) : null;
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x00034DEC File Offset: 0x00032FEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeRangeOCGenerator(this IRandom random, float lowerExclusive, float upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x00034E70 File Offset: 0x00033070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeRangeOCGenerator(this IRandom random, float upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00034EE4 File Offset: 0x000330E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakeRangeOCGenerator(this IRandom random, double lowerExclusive, double upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00034F68 File Offset: 0x00033168
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakeRangeOCGenerator(this IRandom random, double upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x00034FDC File Offset: 0x000331DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakePreciseRangeOCGenerator(this IRandom random, float lowerExclusive, float upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x00035060 File Offset: 0x00033260
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakePreciseRangeOCGenerator(this IRandom random, float upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x000350D4 File Offset: 0x000332D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakePreciseRangeOCGenerator(this IRandom random, double lowerExclusive, double upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x00035158 File Offset: 0x00033358
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakePreciseRangeOCGenerator(this IRandom random, double upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x000351CC File Offset: 0x000333CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982642, XrefRangeEnd = 982643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<sbyte> MakeRangeCCGenerator(this IRandom random, sbyte lowerInclusive, sbyte upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<sbyte>>(intPtr3) : null;
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x00035250 File Offset: 0x00033450
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982643, XrefRangeEnd = 982644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<sbyte> MakeRangeCCGenerator(this IRandom random, sbyte upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<sbyte>>(intPtr3) : null;
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x000352C4 File Offset: 0x000334C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982644, XrefRangeEnd = 982645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<byte> MakeRangeCCGenerator(this IRandom random, byte lowerInclusive, byte upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<byte>>(intPtr3) : null;
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x00035348 File Offset: 0x00033548
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982645, XrefRangeEnd = 982646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<byte> MakeRangeCCGenerator(this IRandom random, byte upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<byte>>(intPtr3) : null;
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x000353BC File Offset: 0x000335BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982646, XrefRangeEnd = 982647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<short> MakeRangeCCGenerator(this IRandom random, short lowerInclusive, short upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<short>>(intPtr3) : null;
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00035440 File Offset: 0x00033640
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982647, XrefRangeEnd = 982648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<short> MakeRangeCCGenerator(this IRandom random, short upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<short>>(intPtr3) : null;
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x000354B4 File Offset: 0x000336B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982648, XrefRangeEnd = 982649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<ushort> MakeRangeCCGenerator(this IRandom random, ushort lowerInclusive, ushort upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ushort>>(intPtr3) : null;
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x00035538 File Offset: 0x00033738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982649, XrefRangeEnd = 982650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<ushort> MakeRangeCCGenerator(this IRandom random, ushort upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ushort>>(intPtr3) : null;
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x000355AC File Offset: 0x000337AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982650, XrefRangeEnd = 982651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeRangeCCGenerator(this IRandom random, int lowerInclusive, int upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x00035630 File Offset: 0x00033830
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982651, XrefRangeEnd = 982652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeRangeCCGenerator(this IRandom random, int upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x000356A4 File Offset: 0x000338A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982652, XrefRangeEnd = 982653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<uint> MakeRangeCCGenerator(this IRandom random, uint lowerInclusive, uint upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<uint>>(intPtr3) : null;
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x00035728 File Offset: 0x00033928
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982653, XrefRangeEnd = 982654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<uint> MakeRangeCCGenerator(this IRandom random, uint upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<uint>>(intPtr3) : null;
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x0003579C File Offset: 0x0003399C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982654, XrefRangeEnd = 982655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<long> MakeRangeCCGenerator(this IRandom random, long lowerInclusive, long upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<long>>(intPtr3) : null;
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x00035820 File Offset: 0x00033A20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982655, XrefRangeEnd = 982656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<long> MakeRangeCCGenerator(this IRandom random, long upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<long>>(intPtr3) : null;
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00035894 File Offset: 0x00033A94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982656, XrefRangeEnd = 982657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<ulong> MakeRangeCCGenerator(this IRandom random, ulong lowerInclusive, ulong upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ulong>>(intPtr3) : null;
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00035918 File Offset: 0x00033B18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982657, XrefRangeEnd = 982658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<ulong> MakeRangeCCGenerator(this IRandom random, ulong upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ulong>>(intPtr3) : null;
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x0003598C File Offset: 0x00033B8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeRangeCCGenerator(this IRandom random, float lowerInclusive, float upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00035A10 File Offset: 0x00033C10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeRangeCCGenerator(this IRandom random, float upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00035A84 File Offset: 0x00033C84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakeRangeCCGenerator(this IRandom random, double lowerInclusive, double upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00035B08 File Offset: 0x00033D08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakeRangeCCGenerator(this IRandom random, double upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00035B7C File Offset: 0x00033D7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakePreciseRangeCCGenerator(this IRandom random, float lowerInclusive, float upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00035C00 File Offset: 0x00033E00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakePreciseRangeCCGenerator(this IRandom random, float upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00035C74 File Offset: 0x00033E74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakePreciseRangeCCGenerator(this IRandom random, double lowerInclusive, double upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00035CF8 File Offset: 0x00033EF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakePreciseRangeCCGenerator(this IRandom random, double upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00035D6C File Offset: 0x00033F6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeFloatOOGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeFloatOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00035DCC File Offset: 0x00033FCC
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 982097, RefRangeEnd = 982107, XrefRangeStart = 982097, XrefRangeEnd = 982107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeFloatCOGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeFloatCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00035E2C File Offset: 0x0003402C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeFloatOCGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeFloatOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00035E8C File Offset: 0x0003408C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeFloatCCGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeFloatCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x00035EEC File Offset: 0x000340EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeSignedFloatOOGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeSignedFloatOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x00035F4C File Offset: 0x0003414C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeSignedFloatCOGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeSignedFloatCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x00035FAC File Offset: 0x000341AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeSignedFloatOCGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeSignedFloatOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x0003600C File Offset: 0x0003420C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeSignedFloatCCGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeSignedFloatCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x0003606C File Offset: 0x0003426C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeFloatC1O2Generator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeFloatC1O2Generator_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x000360CC File Offset: 0x000342CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeFloatC2O4Generator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeFloatC2O4Generator_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0003612C File Offset: 0x0003432C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakePreciseFloatOOGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseFloatOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x0003618C File Offset: 0x0003438C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 982097, RefRangeEnd = 982107, XrefRangeStart = 982097, XrefRangeEnd = 982107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakePreciseFloatCOGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseFloatCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x000361EC File Offset: 0x000343EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakePreciseFloatOCGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseFloatOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x0003624C File Offset: 0x0003444C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakePreciseFloatCCGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseFloatCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x000362AC File Offset: 0x000344AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakePreciseSignedFloatOOGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseSignedFloatOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x0003630C File Offset: 0x0003450C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakePreciseSignedFloatCOGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseSignedFloatCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x0003636C File Offset: 0x0003456C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakePreciseSignedFloatOCGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseSignedFloatOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x000363CC File Offset: 0x000345CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakePreciseSignedFloatCCGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseSignedFloatCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x0003642C File Offset: 0x0003462C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakeDoubleOOGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeDoubleOOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x0003648C File Offset: 0x0003468C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 982390, RefRangeEnd = 982400, XrefRangeStart = 982390, XrefRangeEnd = 982400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakeDoubleCOGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeDoubleCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x000364EC File Offset: 0x000346EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakeDoubleOCGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeDoubleOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x0003654C File Offset: 0x0003474C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakeDoubleCCGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeDoubleCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x000365AC File Offset: 0x000347AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakeSignedDoubleOOGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeSignedDoubleOOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x0003660C File Offset: 0x0003480C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakeSignedDoubleCOGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeSignedDoubleCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x0003666C File Offset: 0x0003486C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakeSignedDoubleOCGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeSignedDoubleOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x000366CC File Offset: 0x000348CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakeSignedDoubleCCGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeSignedDoubleCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x0003672C File Offset: 0x0003492C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakeDoubleC1O2Generator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeDoubleC1O2Generator_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x0003678C File Offset: 0x0003498C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakeDoubleC2O4Generator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakeDoubleC2O4Generator_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x000367EC File Offset: 0x000349EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakePreciseDoubleOOGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseDoubleOOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x0003684C File Offset: 0x00034A4C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 982390, RefRangeEnd = 982400, XrefRangeStart = 982390, XrefRangeEnd = 982400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakePreciseDoubleCOGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseDoubleCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x000368AC File Offset: 0x00034AAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakePreciseDoubleOCGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseDoubleOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x0003690C File Offset: 0x00034B0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakePreciseDoubleCCGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseDoubleCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x0003696C File Offset: 0x00034B6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakePreciseSignedDoubleOOGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseSignedDoubleOOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x000369CC File Offset: 0x00034BCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakePreciseSignedDoubleCOGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseSignedDoubleCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x00036A2C File Offset: 0x00034C2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakePreciseSignedDoubleOCGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseSignedDoubleOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x00036A8C File Offset: 0x00034C8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<double> MakePreciseSignedDoubleCCGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseSignedDoubleCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00036AEC File Offset: 0x00034CEC
		// Note: this type is marked as 'beforefieldinit'.
		static RandomRangeGenerator()
		{
			Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "RandomRangeGenerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeSByteGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664419);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeByteGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664420);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeShortGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664421);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeUShortGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664422);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeIntGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664423);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeUIntGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664424);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeLongGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664425);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeULongGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664426);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664427);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664428);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664429);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664430);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664431);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664432);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664433);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664434);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664435);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664436);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664437);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664438);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664439);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664440);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664441);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664442);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664443);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664444);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664445);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664446);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeOOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664447);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeOOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664448);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664449);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664450);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664451);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664452);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664453);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664454);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664455);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664456);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664457);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664458);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664459);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664460);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664461);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664462);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664463);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664464);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664465);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664466);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664467);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664468);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664469);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664470);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664471);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664472);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664473);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664474);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664475);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664476);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664477);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664478);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664479);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664480);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664481);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664482);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664483);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664484);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664485);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664486);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664487);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664488);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664489);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664490);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664491);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664492);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664493);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664494);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664495);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664496);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664497);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664498);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664499);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664500);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664501);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664502);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664503);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664504);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664505);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664506);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664507);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664508);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664509);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664510);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664511);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664512);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664513);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664514);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664515);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664516);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664517);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664518);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664519);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseRangeCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664520);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeFloatOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664521);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeFloatCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664522);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeFloatOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664523);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeFloatCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664524);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeSignedFloatOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664525);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeSignedFloatCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664526);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeSignedFloatOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664527);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeSignedFloatCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664528);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeFloatC1O2Generator_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664529);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeFloatC2O4Generator_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664530);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseFloatOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664531);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseFloatCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664532);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseFloatOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664533);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseFloatCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664534);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseSignedFloatOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664535);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseSignedFloatCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664536);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseSignedFloatOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664537);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseSignedFloatCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664538);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeDoubleOOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664539);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeDoubleCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664540);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeDoubleOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664541);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeDoubleCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664542);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeSignedDoubleOOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664543);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeSignedDoubleCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664544);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeSignedDoubleOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664545);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeSignedDoubleCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664546);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeDoubleC1O2Generator_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664547);
			RandomRangeGenerator.NativeMethodInfoPtr_MakeDoubleC2O4Generator_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664548);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseDoubleOOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664549);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseDoubleCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664550);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseDoubleOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664551);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseDoubleCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664552);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseSignedDoubleOOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664553);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseSignedDoubleCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664554);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseSignedDoubleOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664555);
			RandomRangeGenerator.NativeMethodInfoPtr_MakePreciseSignedDoubleCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, 100664556);
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x00002F24 File Offset: 0x00001124
		public RandomRangeGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040005A6 RID: 1446
		private static readonly IntPtr NativeMethodInfoPtr_MakeSByteGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_Boolean_0;

		// Token: 0x040005A7 RID: 1447
		private static readonly IntPtr NativeMethodInfoPtr_MakeByteGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_0;

		// Token: 0x040005A8 RID: 1448
		private static readonly IntPtr NativeMethodInfoPtr_MakeShortGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Boolean_0;

		// Token: 0x040005A9 RID: 1449
		private static readonly IntPtr NativeMethodInfoPtr_MakeUShortGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_0;

		// Token: 0x040005AA RID: 1450
		private static readonly IntPtr NativeMethodInfoPtr_MakeIntGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Boolean_0;

		// Token: 0x040005AB RID: 1451
		private static readonly IntPtr NativeMethodInfoPtr_MakeUIntGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_0;

		// Token: 0x040005AC RID: 1452
		private static readonly IntPtr NativeMethodInfoPtr_MakeLongGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Boolean_0;

		// Token: 0x040005AD RID: 1453
		private static readonly IntPtr NativeMethodInfoPtr_MakeULongGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_0;

		// Token: 0x040005AE RID: 1454
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_SByte_0;

		// Token: 0x040005AF RID: 1455
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_0;

		// Token: 0x040005B0 RID: 1456
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_Byte_0;

		// Token: 0x040005B1 RID: 1457
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_0;

		// Token: 0x040005B2 RID: 1458
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_Int16_0;

		// Token: 0x040005B3 RID: 1459
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_0;

		// Token: 0x040005B4 RID: 1460
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_UInt16_0;

		// Token: 0x040005B5 RID: 1461
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_0;

		// Token: 0x040005B6 RID: 1462
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0;

		// Token: 0x040005B7 RID: 1463
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0;

		// Token: 0x040005B8 RID: 1464
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_UInt32_0;

		// Token: 0x040005B9 RID: 1465
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_0;

		// Token: 0x040005BA RID: 1466
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_Int64_0;

		// Token: 0x040005BB RID: 1467
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_0;

		// Token: 0x040005BC RID: 1468
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_UInt64_0;

		// Token: 0x040005BD RID: 1469
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_0;

		// Token: 0x040005BE RID: 1470
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0;

		// Token: 0x040005BF RID: 1471
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0;

		// Token: 0x040005C0 RID: 1472
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseRangeOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0;

		// Token: 0x040005C1 RID: 1473
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseRangeOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0;

		// Token: 0x040005C2 RID: 1474
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseRangeOOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0;

		// Token: 0x040005C3 RID: 1475
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseRangeOOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0;

		// Token: 0x040005C4 RID: 1476
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_SByte_0;

		// Token: 0x040005C5 RID: 1477
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_0;

		// Token: 0x040005C6 RID: 1478
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_Byte_0;

		// Token: 0x040005C7 RID: 1479
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_0;

		// Token: 0x040005C8 RID: 1480
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_Int16_0;

		// Token: 0x040005C9 RID: 1481
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_0;

		// Token: 0x040005CA RID: 1482
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_UInt16_0;

		// Token: 0x040005CB RID: 1483
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_0;

		// Token: 0x040005CC RID: 1484
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0;

		// Token: 0x040005CD RID: 1485
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0;

		// Token: 0x040005CE RID: 1486
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_UInt32_0;

		// Token: 0x040005CF RID: 1487
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_0;

		// Token: 0x040005D0 RID: 1488
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_Int64_0;

		// Token: 0x040005D1 RID: 1489
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_0;

		// Token: 0x040005D2 RID: 1490
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_UInt64_0;

		// Token: 0x040005D3 RID: 1491
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_0;

		// Token: 0x040005D4 RID: 1492
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0;

		// Token: 0x040005D5 RID: 1493
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0;

		// Token: 0x040005D6 RID: 1494
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0;

		// Token: 0x040005D7 RID: 1495
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0;

		// Token: 0x040005D8 RID: 1496
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseRangeCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0;

		// Token: 0x040005D9 RID: 1497
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseRangeCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0;

		// Token: 0x040005DA RID: 1498
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseRangeCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0;

		// Token: 0x040005DB RID: 1499
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseRangeCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0;

		// Token: 0x040005DC RID: 1500
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_SByte_0;

		// Token: 0x040005DD RID: 1501
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_0;

		// Token: 0x040005DE RID: 1502
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_Byte_0;

		// Token: 0x040005DF RID: 1503
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_0;

		// Token: 0x040005E0 RID: 1504
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_Int16_0;

		// Token: 0x040005E1 RID: 1505
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_0;

		// Token: 0x040005E2 RID: 1506
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_UInt16_0;

		// Token: 0x040005E3 RID: 1507
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_0;

		// Token: 0x040005E4 RID: 1508
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0;

		// Token: 0x040005E5 RID: 1509
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0;

		// Token: 0x040005E6 RID: 1510
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_UInt32_0;

		// Token: 0x040005E7 RID: 1511
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_0;

		// Token: 0x040005E8 RID: 1512
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_Int64_0;

		// Token: 0x040005E9 RID: 1513
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_0;

		// Token: 0x040005EA RID: 1514
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_UInt64_0;

		// Token: 0x040005EB RID: 1515
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_0;

		// Token: 0x040005EC RID: 1516
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0;

		// Token: 0x040005ED RID: 1517
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0;

		// Token: 0x040005EE RID: 1518
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0;

		// Token: 0x040005EF RID: 1519
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0;

		// Token: 0x040005F0 RID: 1520
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseRangeOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0;

		// Token: 0x040005F1 RID: 1521
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseRangeOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0;

		// Token: 0x040005F2 RID: 1522
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseRangeOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0;

		// Token: 0x040005F3 RID: 1523
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseRangeOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0;

		// Token: 0x040005F4 RID: 1524
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_SByte_0;

		// Token: 0x040005F5 RID: 1525
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_0;

		// Token: 0x040005F6 RID: 1526
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_Byte_0;

		// Token: 0x040005F7 RID: 1527
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_0;

		// Token: 0x040005F8 RID: 1528
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_Int16_0;

		// Token: 0x040005F9 RID: 1529
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_0;

		// Token: 0x040005FA RID: 1530
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_UInt16_0;

		// Token: 0x040005FB RID: 1531
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_0;

		// Token: 0x040005FC RID: 1532
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0;

		// Token: 0x040005FD RID: 1533
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0;

		// Token: 0x040005FE RID: 1534
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_UInt32_0;

		// Token: 0x040005FF RID: 1535
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_0;

		// Token: 0x04000600 RID: 1536
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_Int64_0;

		// Token: 0x04000601 RID: 1537
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_0;

		// Token: 0x04000602 RID: 1538
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_UInt64_0;

		// Token: 0x04000603 RID: 1539
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_0;

		// Token: 0x04000604 RID: 1540
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0;

		// Token: 0x04000605 RID: 1541
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0;

		// Token: 0x04000606 RID: 1542
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0;

		// Token: 0x04000607 RID: 1543
		private static readonly IntPtr NativeMethodInfoPtr_MakeRangeCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0;

		// Token: 0x04000608 RID: 1544
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseRangeCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0;

		// Token: 0x04000609 RID: 1545
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseRangeCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0;

		// Token: 0x0400060A RID: 1546
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseRangeCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0;

		// Token: 0x0400060B RID: 1547
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseRangeCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0;

		// Token: 0x0400060C RID: 1548
		private static readonly IntPtr NativeMethodInfoPtr_MakeFloatOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0;

		// Token: 0x0400060D RID: 1549
		private static readonly IntPtr NativeMethodInfoPtr_MakeFloatCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0;

		// Token: 0x0400060E RID: 1550
		private static readonly IntPtr NativeMethodInfoPtr_MakeFloatOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0;

		// Token: 0x0400060F RID: 1551
		private static readonly IntPtr NativeMethodInfoPtr_MakeFloatCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0;

		// Token: 0x04000610 RID: 1552
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignedFloatOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0;

		// Token: 0x04000611 RID: 1553
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignedFloatCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0;

		// Token: 0x04000612 RID: 1554
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignedFloatOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0;

		// Token: 0x04000613 RID: 1555
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignedFloatCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0;

		// Token: 0x04000614 RID: 1556
		private static readonly IntPtr NativeMethodInfoPtr_MakeFloatC1O2Generator_Public_Static_IRangeGenerator_1_Single_IRandom_0;

		// Token: 0x04000615 RID: 1557
		private static readonly IntPtr NativeMethodInfoPtr_MakeFloatC2O4Generator_Public_Static_IRangeGenerator_1_Single_IRandom_0;

		// Token: 0x04000616 RID: 1558
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseFloatOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0;

		// Token: 0x04000617 RID: 1559
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseFloatCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0;

		// Token: 0x04000618 RID: 1560
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseFloatOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0;

		// Token: 0x04000619 RID: 1561
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseFloatCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0;

		// Token: 0x0400061A RID: 1562
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseSignedFloatOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0;

		// Token: 0x0400061B RID: 1563
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseSignedFloatCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0;

		// Token: 0x0400061C RID: 1564
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseSignedFloatOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0;

		// Token: 0x0400061D RID: 1565
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseSignedFloatCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_0;

		// Token: 0x0400061E RID: 1566
		private static readonly IntPtr NativeMethodInfoPtr_MakeDoubleOOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0;

		// Token: 0x0400061F RID: 1567
		private static readonly IntPtr NativeMethodInfoPtr_MakeDoubleCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0;

		// Token: 0x04000620 RID: 1568
		private static readonly IntPtr NativeMethodInfoPtr_MakeDoubleOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0;

		// Token: 0x04000621 RID: 1569
		private static readonly IntPtr NativeMethodInfoPtr_MakeDoubleCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0;

		// Token: 0x04000622 RID: 1570
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignedDoubleOOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0;

		// Token: 0x04000623 RID: 1571
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignedDoubleCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0;

		// Token: 0x04000624 RID: 1572
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignedDoubleOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0;

		// Token: 0x04000625 RID: 1573
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignedDoubleCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0;

		// Token: 0x04000626 RID: 1574
		private static readonly IntPtr NativeMethodInfoPtr_MakeDoubleC1O2Generator_Public_Static_IRangeGenerator_1_Double_IRandom_0;

		// Token: 0x04000627 RID: 1575
		private static readonly IntPtr NativeMethodInfoPtr_MakeDoubleC2O4Generator_Public_Static_IRangeGenerator_1_Double_IRandom_0;

		// Token: 0x04000628 RID: 1576
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseDoubleOOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0;

		// Token: 0x04000629 RID: 1577
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseDoubleCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0;

		// Token: 0x0400062A RID: 1578
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseDoubleOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0;

		// Token: 0x0400062B RID: 1579
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseDoubleCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0;

		// Token: 0x0400062C RID: 1580
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseSignedDoubleOOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0;

		// Token: 0x0400062D RID: 1581
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseSignedDoubleCOGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0;

		// Token: 0x0400062E RID: 1582
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseSignedDoubleOCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0;

		// Token: 0x0400062F RID: 1583
		private static readonly IntPtr NativeMethodInfoPtr_MakePreciseSignedDoubleCCGenerator_Public_Static_IRangeGenerator_1_Double_IRandom_0;

		// Token: 0x0200014E RID: 334
		public static class BufferedSByteRangeGenerator : Object
		{
			// Token: 0x06000787 RID: 1927 RVA: 0x000375E4 File Offset: 0x000357E4
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 981599, RefRangeEnd = 981606, XrefRangeStart = 981585, XrefRangeEnd = 981599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<sbyte> Create(IRandom random, sbyte rangeMin, sbyte rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedSByteRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_SByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<sbyte>>(intPtr3) : null;
			}

			// Token: 0x06000788 RID: 1928 RVA: 0x00037668 File Offset: 0x00035868
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 981620, RefRangeEnd = 981622, XrefRangeStart = 981606, XrefRangeEnd = 981620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<sbyte> Create(IRandom random, sbyte rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedSByteRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<sbyte>>(intPtr3) : null;
			}

			// Token: 0x06000789 RID: 1929 RVA: 0x000376DC File Offset: 0x000358DC
			// Note: this type is marked as 'beforefieldinit'.
			static BufferedSByteRangeGenerator()
			{
				Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, "BufferedSByteRangeGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator>.NativeClassPtr);
				RandomRangeGenerator.BufferedSByteRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator>.NativeClassPtr, 100664557);
				RandomRangeGenerator.BufferedSByteRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator>.NativeClassPtr, 100664558);
			}

			// Token: 0x0600078A RID: 1930 RVA: 0x00002F24 File Offset: 0x00001124
			public BufferedSByteRangeGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000630 RID: 1584
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_SByte_0;

			// Token: 0x04000631 RID: 1585
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_SByte_IRandom_SByte_0;

			// Token: 0x0200014F RID: 335
			public class AnyRangeGenerator : BufferedAnyRangeGeneratorBase
			{
				// Token: 0x0600078B RID: 1931 RVA: 0x00037730 File Offset: 0x00035930
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981575, XrefRangeEnd = 981576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe AnyRangeGenerator(IRandom random, uint rangeSizeMinusOne, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.AnyRangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeSizeMinusOne;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedSByteRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600078C RID: 1932 RVA: 0x000377B8 File Offset: 0x000359B8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981576, XrefRangeEnd = 981577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual sbyte Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedSByteRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_SByte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600078D RID: 1933 RVA: 0x00037808 File Offset: 0x00035A08
				// Note: this type is marked as 'beforefieldinit'.
				static AnyRangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.AnyRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator>.NativeClassPtr, "AnyRangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.AnyRangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedSByteRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.AnyRangeGenerator>.NativeClassPtr, 100664559);
					RandomRangeGenerator.BufferedSByteRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.AnyRangeGenerator>.NativeClassPtr, 100664560);
				}

				// Token: 0x0600078E RID: 1934 RVA: 0x0003785B File Offset: 0x00035A5B
				public AnyRangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000632 RID: 1586
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0;

				// Token: 0x04000633 RID: 1587
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_SByte_0;
			}

			// Token: 0x02000150 RID: 336
			public class Pow2RangeGenerator : BufferedPow2RangeGeneratorBase
			{
				// Token: 0x0600078F RID: 1935 RVA: 0x00037864 File Offset: 0x00035A64
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981577, XrefRangeEnd = 981578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Pow2RangeGenerator(IRandom random, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.Pow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedSByteRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000790 RID: 1936 RVA: 0x000378EC File Offset: 0x00035AEC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual sbyte Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedSByteRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_SByte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000791 RID: 1937 RVA: 0x0003793C File Offset: 0x00035B3C
				// Note: this type is marked as 'beforefieldinit'.
				static Pow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.Pow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator>.NativeClassPtr, "Pow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.Pow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedSByteRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.Pow2RangeGenerator>.NativeClassPtr, 100664561);
					RandomRangeGenerator.BufferedSByteRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.Pow2RangeGenerator>.NativeClassPtr, 100664562);
				}

				// Token: 0x06000792 RID: 1938 RVA: 0x00005FEF File Offset: 0x000041EF
				public Pow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000634 RID: 1588
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0;

				// Token: 0x04000635 RID: 1589
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_SByte_0;
			}

			// Token: 0x02000151 RID: 337
			public class PowPow2RangeGenerator : BufferedPowPow2RangeGeneratorBase
			{
				// Token: 0x06000793 RID: 1939 RVA: 0x00037990 File Offset: 0x00035B90
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981578, XrefRangeEnd = 981579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PowPow2RangeGenerator(IRandom random, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedSByteRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000794 RID: 1940 RVA: 0x00037A18 File Offset: 0x00035C18
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual sbyte Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedSByteRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_SByte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000795 RID: 1941 RVA: 0x00037A68 File Offset: 0x00035C68
				// Note: this type is marked as 'beforefieldinit'.
				static PowPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator>.NativeClassPtr, "PowPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedSByteRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr, 100664563);
					RandomRangeGenerator.BufferedSByteRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr, 100664564);
				}

				// Token: 0x06000796 RID: 1942 RVA: 0x00006123 File Offset: 0x00004323
				public PowPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000636 RID: 1590
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0;

				// Token: 0x04000637 RID: 1591
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_SByte_0;
			}

			// Token: 0x02000152 RID: 338
			public class OffsetAnyRangeGenerator : BufferedAnyRangeGeneratorBase
			{
				// Token: 0x06000797 RID: 1943 RVA: 0x00037ABC File Offset: 0x00035CBC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981579, XrefRangeEnd = 981580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetAnyRangeGenerator(IRandom random, sbyte rangeMin, uint rangeSizeMinusOne, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeSizeMinusOne;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_SByte_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000798 RID: 1944 RVA: 0x00037B58 File Offset: 0x00035D58
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981580, XrefRangeEnd = 981581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual sbyte Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_SByte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000799 RID: 1945 RVA: 0x00037BA8 File Offset: 0x00035DA8
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetAnyRangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator>.NativeClassPtr, "OffsetAnyRangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_SByte_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, 100664565);
					RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, 100664566);
				}

				// Token: 0x0600079A RID: 1946 RVA: 0x0003785B File Offset: 0x00035A5B
				public OffsetAnyRangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700007B RID: 123
				// (get) Token: 0x0600079B RID: 1947 RVA: 0x00037C10 File Offset: 0x00035E10
				// (set) Token: 0x0600079C RID: 1948 RVA: 0x00037C38 File Offset: 0x00035E38
				public unsafe uint _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x04000638 RID: 1592
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x04000639 RID: 1593
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_SByte_UInt32_UInt32_0;

				// Token: 0x0400063A RID: 1594
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_SByte_0;
			}

			// Token: 0x02000153 RID: 339
			public class OffsetPow2RangeGenerator : BufferedPow2RangeGeneratorBase
			{
				// Token: 0x0600079D RID: 1949 RVA: 0x00037C5C File Offset: 0x00035E5C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981581, XrefRangeEnd = 981582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetPow2RangeGenerator(IRandom random, sbyte rangeMin, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_SByte_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600079E RID: 1950 RVA: 0x00037CF8 File Offset: 0x00035EF8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981582, XrefRangeEnd = 981583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual sbyte Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_SByte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600079F RID: 1951 RVA: 0x00037D48 File Offset: 0x00035F48
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator>.NativeClassPtr, "OffsetPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_SByte_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, 100664567);
					RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, 100664568);
				}

				// Token: 0x060007A0 RID: 1952 RVA: 0x00005FEF File Offset: 0x000041EF
				public OffsetPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700007C RID: 124
				// (get) Token: 0x060007A1 RID: 1953 RVA: 0x00037DB0 File Offset: 0x00035FB0
				// (set) Token: 0x060007A2 RID: 1954 RVA: 0x00037DD8 File Offset: 0x00035FD8
				public unsafe uint _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x0400063B RID: 1595
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x0400063C RID: 1596
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_SByte_Int32_UInt32_0;

				// Token: 0x0400063D RID: 1597
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_SByte_0;
			}

			// Token: 0x02000154 RID: 340
			public class OffsetPowPow2RangeGenerator : BufferedPowPow2RangeGeneratorBase
			{
				// Token: 0x060007A3 RID: 1955 RVA: 0x00037DFC File Offset: 0x00035FFC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981583, XrefRangeEnd = 981584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetPowPow2RangeGenerator(IRandom random, sbyte rangeMin, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_SByte_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007A4 RID: 1956 RVA: 0x00037E98 File Offset: 0x00036098
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981584, XrefRangeEnd = 981585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual sbyte Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_SByte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060007A5 RID: 1957 RVA: 0x00037EE8 File Offset: 0x000360E8
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetPowPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator>.NativeClassPtr, "OffsetPowPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_SByte_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, 100664569);
					RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, 100664570);
				}

				// Token: 0x060007A6 RID: 1958 RVA: 0x00006123 File Offset: 0x00004323
				public OffsetPowPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700007D RID: 125
				// (get) Token: 0x060007A7 RID: 1959 RVA: 0x00037F50 File Offset: 0x00036150
				// (set) Token: 0x060007A8 RID: 1960 RVA: 0x00037F78 File Offset: 0x00036178
				public unsafe uint _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedSByteRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x0400063E RID: 1598
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x0400063F RID: 1599
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_SByte_Int32_UInt32_0;

				// Token: 0x04000640 RID: 1600
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_SByte_0;
			}
		}

		// Token: 0x02000155 RID: 341
		public static class BufferedByteRangeGenerator : Object
		{
			// Token: 0x060007A9 RID: 1961 RVA: 0x00037F9C File Offset: 0x0003619C
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 981639, RefRangeEnd = 981645, XrefRangeStart = 981625, XrefRangeEnd = 981639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<byte> Create(IRandom random, byte rangeMin, byte rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedByteRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<byte>>(intPtr3) : null;
			}

			// Token: 0x060007AA RID: 1962 RVA: 0x00038020 File Offset: 0x00036220
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 981659, RefRangeEnd = 981662, XrefRangeStart = 981645, XrefRangeEnd = 981659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<byte> Create(IRandom random, byte rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedByteRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<byte>>(intPtr3) : null;
			}

			// Token: 0x060007AB RID: 1963 RVA: 0x00038094 File Offset: 0x00036294
			// Note: this type is marked as 'beforefieldinit'.
			static BufferedByteRangeGenerator()
			{
				Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, "BufferedByteRangeGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator>.NativeClassPtr);
				RandomRangeGenerator.BufferedByteRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator>.NativeClassPtr, 100664571);
				RandomRangeGenerator.BufferedByteRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator>.NativeClassPtr, 100664572);
			}

			// Token: 0x060007AC RID: 1964 RVA: 0x00002F24 File Offset: 0x00001124
			public BufferedByteRangeGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000641 RID: 1601
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_Byte_0;

			// Token: 0x04000642 RID: 1602
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Byte_IRandom_Byte_0;

			// Token: 0x02000156 RID: 342
			public class AnyRangeGenerator : BufferedAnyRangeGeneratorBase
			{
				// Token: 0x060007AD RID: 1965 RVA: 0x000380E8 File Offset: 0x000362E8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe AnyRangeGenerator(IRandom random, uint rangeSizeMinusOne, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.AnyRangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeSizeMinusOne;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedByteRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007AE RID: 1966 RVA: 0x00038170 File Offset: 0x00036370
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual byte Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedByteRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060007AF RID: 1967 RVA: 0x000381C0 File Offset: 0x000363C0
				// Note: this type is marked as 'beforefieldinit'.
				static AnyRangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.AnyRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator>.NativeClassPtr, "AnyRangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.AnyRangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedByteRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.AnyRangeGenerator>.NativeClassPtr, 100664573);
					RandomRangeGenerator.BufferedByteRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.AnyRangeGenerator>.NativeClassPtr, 100664574);
				}

				// Token: 0x060007B0 RID: 1968 RVA: 0x0003785B File Offset: 0x00035A5B
				public AnyRangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000643 RID: 1603
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0;

				// Token: 0x04000644 RID: 1604
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Byte_0;
			}

			// Token: 0x02000157 RID: 343
			public class Pow2RangeGenerator : BufferedPow2RangeGeneratorBase
			{
				// Token: 0x060007B1 RID: 1969 RVA: 0x00038214 File Offset: 0x00036414
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Pow2RangeGenerator(IRandom random, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.Pow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedByteRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007B2 RID: 1970 RVA: 0x0003829C File Offset: 0x0003649C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual byte Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedByteRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060007B3 RID: 1971 RVA: 0x000382EC File Offset: 0x000364EC
				// Note: this type is marked as 'beforefieldinit'.
				static Pow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.Pow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator>.NativeClassPtr, "Pow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.Pow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedByteRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.Pow2RangeGenerator>.NativeClassPtr, 100664575);
					RandomRangeGenerator.BufferedByteRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.Pow2RangeGenerator>.NativeClassPtr, 100664576);
				}

				// Token: 0x060007B4 RID: 1972 RVA: 0x00005FEF File Offset: 0x000041EF
				public Pow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000645 RID: 1605
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0;

				// Token: 0x04000646 RID: 1606
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Byte_0;
			}

			// Token: 0x02000158 RID: 344
			public class PowPow2RangeGenerator : BufferedPowPow2RangeGeneratorBase
			{
				// Token: 0x060007B5 RID: 1973 RVA: 0x00038340 File Offset: 0x00036540
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PowPow2RangeGenerator(IRandom random, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedByteRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007B6 RID: 1974 RVA: 0x000383C8 File Offset: 0x000365C8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual byte Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedByteRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060007B7 RID: 1975 RVA: 0x00038418 File Offset: 0x00036618
				// Note: this type is marked as 'beforefieldinit'.
				static PowPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator>.NativeClassPtr, "PowPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedByteRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr, 100664577);
					RandomRangeGenerator.BufferedByteRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr, 100664578);
				}

				// Token: 0x060007B8 RID: 1976 RVA: 0x00006123 File Offset: 0x00004323
				public PowPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000647 RID: 1607
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0;

				// Token: 0x04000648 RID: 1608
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Byte_0;
			}

			// Token: 0x02000159 RID: 345
			public class OffsetAnyRangeGenerator : BufferedAnyRangeGeneratorBase
			{
				// Token: 0x060007B9 RID: 1977 RVA: 0x0003846C File Offset: 0x0003666C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981622, XrefRangeEnd = 981623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetAnyRangeGenerator(IRandom random, byte rangeMin, uint rangeSizeMinusOne, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeSizeMinusOne;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedByteRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Byte_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007BA RID: 1978 RVA: 0x00038508 File Offset: 0x00036708
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual byte Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedByteRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060007BB RID: 1979 RVA: 0x00038558 File Offset: 0x00036758
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetAnyRangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator>.NativeClassPtr, "OffsetAnyRangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedByteRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedByteRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Byte_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, 100664579);
					RandomRangeGenerator.BufferedByteRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, 100664580);
				}

				// Token: 0x060007BC RID: 1980 RVA: 0x0003785B File Offset: 0x00035A5B
				public OffsetAnyRangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700007E RID: 126
				// (get) Token: 0x060007BD RID: 1981 RVA: 0x000385C0 File Offset: 0x000367C0
				// (set) Token: 0x060007BE RID: 1982 RVA: 0x000385E8 File Offset: 0x000367E8
				public unsafe uint _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedByteRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedByteRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x04000649 RID: 1609
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x0400064A RID: 1610
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Byte_UInt32_UInt32_0;

				// Token: 0x0400064B RID: 1611
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Byte_0;
			}

			// Token: 0x0200015A RID: 346
			public class OffsetPow2RangeGenerator : BufferedPow2RangeGeneratorBase
			{
				// Token: 0x060007BF RID: 1983 RVA: 0x0003860C File Offset: 0x0003680C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981623, XrefRangeEnd = 981624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetPow2RangeGenerator(IRandom random, byte rangeMin, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Byte_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007C0 RID: 1984 RVA: 0x000386A8 File Offset: 0x000368A8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual byte Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060007C1 RID: 1985 RVA: 0x000386F8 File Offset: 0x000368F8
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator>.NativeClassPtr, "OffsetPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Byte_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, 100664581);
					RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, 100664582);
				}

				// Token: 0x060007C2 RID: 1986 RVA: 0x00005FEF File Offset: 0x000041EF
				public OffsetPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700007F RID: 127
				// (get) Token: 0x060007C3 RID: 1987 RVA: 0x00038760 File Offset: 0x00036960
				// (set) Token: 0x060007C4 RID: 1988 RVA: 0x00038788 File Offset: 0x00036988
				public unsafe uint _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x0400064C RID: 1612
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x0400064D RID: 1613
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Byte_Int32_UInt32_0;

				// Token: 0x0400064E RID: 1614
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Byte_0;
			}

			// Token: 0x0200015B RID: 347
			public class OffsetPowPow2RangeGenerator : BufferedPowPow2RangeGeneratorBase
			{
				// Token: 0x060007C5 RID: 1989 RVA: 0x000387AC File Offset: 0x000369AC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981624, XrefRangeEnd = 981625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetPowPow2RangeGenerator(IRandom random, byte rangeMin, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Byte_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007C6 RID: 1990 RVA: 0x00038848 File Offset: 0x00036A48
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual byte Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060007C7 RID: 1991 RVA: 0x00038898 File Offset: 0x00036A98
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetPowPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator>.NativeClassPtr, "OffsetPowPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Byte_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, 100664583);
					RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, 100664584);
				}

				// Token: 0x060007C8 RID: 1992 RVA: 0x00006123 File Offset: 0x00004323
				public OffsetPowPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000080 RID: 128
				// (get) Token: 0x060007C9 RID: 1993 RVA: 0x00038900 File Offset: 0x00036B00
				// (set) Token: 0x060007CA RID: 1994 RVA: 0x00038928 File Offset: 0x00036B28
				public unsafe uint _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedByteRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x0400064F RID: 1615
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x04000650 RID: 1616
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Byte_Int32_UInt32_0;

				// Token: 0x04000651 RID: 1617
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Byte_0;
			}
		}

		// Token: 0x0200015C RID: 348
		public static class BufferedShortRangeGenerator : Object
		{
			// Token: 0x060007CB RID: 1995 RVA: 0x0003894C File Offset: 0x00036B4C
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 981682, RefRangeEnd = 981689, XrefRangeStart = 981668, XrefRangeEnd = 981682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<short> Create(IRandom random, short rangeMin, short rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedShortRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_Int16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<short>>(intPtr3) : null;
			}

			// Token: 0x060007CC RID: 1996 RVA: 0x000389D0 File Offset: 0x00036BD0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 981703, RefRangeEnd = 981705, XrefRangeStart = 981689, XrefRangeEnd = 981703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<short> Create(IRandom random, short rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedShortRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<short>>(intPtr3) : null;
			}

			// Token: 0x060007CD RID: 1997 RVA: 0x00038A44 File Offset: 0x00036C44
			// Note: this type is marked as 'beforefieldinit'.
			static BufferedShortRangeGenerator()
			{
				Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, "BufferedShortRangeGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator>.NativeClassPtr);
				RandomRangeGenerator.BufferedShortRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator>.NativeClassPtr, 100664585);
				RandomRangeGenerator.BufferedShortRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator>.NativeClassPtr, 100664586);
			}

			// Token: 0x060007CE RID: 1998 RVA: 0x00002F24 File Offset: 0x00001124
			public BufferedShortRangeGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000652 RID: 1618
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_Int16_0;

			// Token: 0x04000653 RID: 1619
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Int16_IRandom_Int16_0;

			// Token: 0x0200015D RID: 349
			public class AnyRangeGenerator : BufferedAnyRangeGeneratorBase
			{
				// Token: 0x060007CF RID: 1999 RVA: 0x00038A98 File Offset: 0x00036C98
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe AnyRangeGenerator(IRandom random, uint rangeSizeMinusOne, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.AnyRangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeSizeMinusOne;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedShortRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007D0 RID: 2000 RVA: 0x00038B20 File Offset: 0x00036D20
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual short Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedShortRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060007D1 RID: 2001 RVA: 0x00038B70 File Offset: 0x00036D70
				// Note: this type is marked as 'beforefieldinit'.
				static AnyRangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.AnyRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator>.NativeClassPtr, "AnyRangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.AnyRangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedShortRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.AnyRangeGenerator>.NativeClassPtr, 100664587);
					RandomRangeGenerator.BufferedShortRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.AnyRangeGenerator>.NativeClassPtr, 100664588);
				}

				// Token: 0x060007D2 RID: 2002 RVA: 0x0003785B File Offset: 0x00035A5B
				public AnyRangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000654 RID: 1620
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0;

				// Token: 0x04000655 RID: 1621
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int16_0;
			}

			// Token: 0x0200015E RID: 350
			public class Pow2RangeGenerator : BufferedPow2RangeGeneratorBase
			{
				// Token: 0x060007D3 RID: 2003 RVA: 0x00038BC4 File Offset: 0x00036DC4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Pow2RangeGenerator(IRandom random, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.Pow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedShortRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007D4 RID: 2004 RVA: 0x00038C4C File Offset: 0x00036E4C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual short Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedShortRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060007D5 RID: 2005 RVA: 0x00038C9C File Offset: 0x00036E9C
				// Note: this type is marked as 'beforefieldinit'.
				static Pow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.Pow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator>.NativeClassPtr, "Pow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.Pow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedShortRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.Pow2RangeGenerator>.NativeClassPtr, 100664589);
					RandomRangeGenerator.BufferedShortRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.Pow2RangeGenerator>.NativeClassPtr, 100664590);
				}

				// Token: 0x060007D6 RID: 2006 RVA: 0x00005FEF File Offset: 0x000041EF
				public Pow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000656 RID: 1622
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0;

				// Token: 0x04000657 RID: 1623
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int16_0;
			}

			// Token: 0x0200015F RID: 351
			public class PowPow2RangeGenerator : BufferedPowPow2RangeGeneratorBase
			{
				// Token: 0x060007D7 RID: 2007 RVA: 0x00038CF0 File Offset: 0x00036EF0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PowPow2RangeGenerator(IRandom random, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedShortRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007D8 RID: 2008 RVA: 0x00038D78 File Offset: 0x00036F78
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual short Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedShortRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060007D9 RID: 2009 RVA: 0x00038DC8 File Offset: 0x00036FC8
				// Note: this type is marked as 'beforefieldinit'.
				static PowPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator>.NativeClassPtr, "PowPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedShortRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr, 100664591);
					RandomRangeGenerator.BufferedShortRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr, 100664592);
				}

				// Token: 0x060007DA RID: 2010 RVA: 0x00006123 File Offset: 0x00004323
				public PowPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000658 RID: 1624
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0;

				// Token: 0x04000659 RID: 1625
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int16_0;
			}

			// Token: 0x02000160 RID: 352
			public class OffsetAnyRangeGenerator : BufferedAnyRangeGeneratorBase
			{
				// Token: 0x060007DB RID: 2011 RVA: 0x00038E1C File Offset: 0x0003701C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981662, XrefRangeEnd = 981663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetAnyRangeGenerator(IRandom random, short rangeMin, uint rangeSizeMinusOne, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeSizeMinusOne;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedShortRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int16_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007DC RID: 2012 RVA: 0x00038EB8 File Offset: 0x000370B8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981663, XrefRangeEnd = 981664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual short Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedShortRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060007DD RID: 2013 RVA: 0x00038F08 File Offset: 0x00037108
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetAnyRangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator>.NativeClassPtr, "OffsetAnyRangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedShortRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedShortRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int16_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, 100664593);
					RandomRangeGenerator.BufferedShortRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, 100664594);
				}

				// Token: 0x060007DE RID: 2014 RVA: 0x0003785B File Offset: 0x00035A5B
				public OffsetAnyRangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000081 RID: 129
				// (get) Token: 0x060007DF RID: 2015 RVA: 0x00038F70 File Offset: 0x00037170
				// (set) Token: 0x060007E0 RID: 2016 RVA: 0x00038F98 File Offset: 0x00037198
				public unsafe uint _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedShortRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedShortRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x0400065A RID: 1626
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x0400065B RID: 1627
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int16_UInt32_UInt32_0;

				// Token: 0x0400065C RID: 1628
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int16_0;
			}

			// Token: 0x02000161 RID: 353
			public class OffsetPow2RangeGenerator : BufferedPow2RangeGeneratorBase
			{
				// Token: 0x060007E1 RID: 2017 RVA: 0x00038FBC File Offset: 0x000371BC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981664, XrefRangeEnd = 981665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetPow2RangeGenerator(IRandom random, short rangeMin, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int16_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007E2 RID: 2018 RVA: 0x00039058 File Offset: 0x00037258
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981665, XrefRangeEnd = 981666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual short Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060007E3 RID: 2019 RVA: 0x000390A8 File Offset: 0x000372A8
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator>.NativeClassPtr, "OffsetPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int16_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, 100664595);
					RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, 100664596);
				}

				// Token: 0x060007E4 RID: 2020 RVA: 0x00005FEF File Offset: 0x000041EF
				public OffsetPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000082 RID: 130
				// (get) Token: 0x060007E5 RID: 2021 RVA: 0x00039110 File Offset: 0x00037310
				// (set) Token: 0x060007E6 RID: 2022 RVA: 0x00039138 File Offset: 0x00037338
				public unsafe uint _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x0400065D RID: 1629
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x0400065E RID: 1630
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int16_Int32_UInt32_0;

				// Token: 0x0400065F RID: 1631
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int16_0;
			}

			// Token: 0x02000162 RID: 354
			public class OffsetPowPow2RangeGenerator : BufferedPowPow2RangeGeneratorBase
			{
				// Token: 0x060007E7 RID: 2023 RVA: 0x0003915C File Offset: 0x0003735C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981666, XrefRangeEnd = 981667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetPowPow2RangeGenerator(IRandom random, short rangeMin, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int16_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007E8 RID: 2024 RVA: 0x000391F8 File Offset: 0x000373F8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981667, XrefRangeEnd = 981668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual short Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060007E9 RID: 2025 RVA: 0x00039248 File Offset: 0x00037448
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetPowPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator>.NativeClassPtr, "OffsetPowPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int16_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, 100664597);
					RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, 100664598);
				}

				// Token: 0x060007EA RID: 2026 RVA: 0x00006123 File Offset: 0x00004323
				public OffsetPowPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000083 RID: 131
				// (get) Token: 0x060007EB RID: 2027 RVA: 0x000392B0 File Offset: 0x000374B0
				// (set) Token: 0x060007EC RID: 2028 RVA: 0x000392D8 File Offset: 0x000374D8
				public unsafe uint _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedShortRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x04000660 RID: 1632
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x04000661 RID: 1633
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int16_Int32_UInt32_0;

				// Token: 0x04000662 RID: 1634
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int16_0;
			}
		}

		// Token: 0x02000163 RID: 355
		public static class BufferedUShortRangeGenerator : Object
		{
			// Token: 0x060007ED RID: 2029 RVA: 0x000392FC File Offset: 0x000374FC
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 981722, RefRangeEnd = 981728, XrefRangeStart = 981708, XrefRangeEnd = 981722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<ushort> Create(IRandom random, ushort rangeMin, ushort rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUShortRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ushort>>(intPtr3) : null;
			}

			// Token: 0x060007EE RID: 2030 RVA: 0x00039380 File Offset: 0x00037580
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 981742, RefRangeEnd = 981745, XrefRangeStart = 981728, XrefRangeEnd = 981742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<ushort> Create(IRandom random, ushort rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUShortRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ushort>>(intPtr3) : null;
			}

			// Token: 0x060007EF RID: 2031 RVA: 0x000393F4 File Offset: 0x000375F4
			// Note: this type is marked as 'beforefieldinit'.
			static BufferedUShortRangeGenerator()
			{
				Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, "BufferedUShortRangeGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator>.NativeClassPtr);
				RandomRangeGenerator.BufferedUShortRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator>.NativeClassPtr, 100664599);
				RandomRangeGenerator.BufferedUShortRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator>.NativeClassPtr, 100664600);
			}

			// Token: 0x060007F0 RID: 2032 RVA: 0x00002F24 File Offset: 0x00001124
			public BufferedUShortRangeGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000663 RID: 1635
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_UInt16_0;

			// Token: 0x04000664 RID: 1636
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_UInt16_IRandom_UInt16_0;

			// Token: 0x02000164 RID: 356
			public class AnyRangeGenerator : BufferedAnyRangeGeneratorBase
			{
				// Token: 0x060007F1 RID: 2033 RVA: 0x00039448 File Offset: 0x00037648
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe AnyRangeGenerator(IRandom random, uint rangeSizeMinusOne, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.AnyRangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeSizeMinusOne;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUShortRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007F2 RID: 2034 RVA: 0x000394D0 File Offset: 0x000376D0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual ushort Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUShortRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060007F3 RID: 2035 RVA: 0x00039520 File Offset: 0x00037720
				// Note: this type is marked as 'beforefieldinit'.
				static AnyRangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.AnyRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator>.NativeClassPtr, "AnyRangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.AnyRangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedUShortRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.AnyRangeGenerator>.NativeClassPtr, 100664601);
					RandomRangeGenerator.BufferedUShortRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.AnyRangeGenerator>.NativeClassPtr, 100664602);
				}

				// Token: 0x060007F4 RID: 2036 RVA: 0x0003785B File Offset: 0x00035A5B
				public AnyRangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000665 RID: 1637
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0;

				// Token: 0x04000666 RID: 1638
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt16_0;
			}

			// Token: 0x02000165 RID: 357
			public class Pow2RangeGenerator : BufferedPow2RangeGeneratorBase
			{
				// Token: 0x060007F5 RID: 2037 RVA: 0x00039574 File Offset: 0x00037774
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Pow2RangeGenerator(IRandom random, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.Pow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUShortRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007F6 RID: 2038 RVA: 0x000395FC File Offset: 0x000377FC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual ushort Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUShortRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060007F7 RID: 2039 RVA: 0x0003964C File Offset: 0x0003784C
				// Note: this type is marked as 'beforefieldinit'.
				static Pow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.Pow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator>.NativeClassPtr, "Pow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.Pow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedUShortRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.Pow2RangeGenerator>.NativeClassPtr, 100664603);
					RandomRangeGenerator.BufferedUShortRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.Pow2RangeGenerator>.NativeClassPtr, 100664604);
				}

				// Token: 0x060007F8 RID: 2040 RVA: 0x00005FEF File Offset: 0x000041EF
				public Pow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000667 RID: 1639
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0;

				// Token: 0x04000668 RID: 1640
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt16_0;
			}

			// Token: 0x02000166 RID: 358
			public class PowPow2RangeGenerator : BufferedPowPow2RangeGeneratorBase
			{
				// Token: 0x060007F9 RID: 2041 RVA: 0x000396A0 File Offset: 0x000378A0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PowPow2RangeGenerator(IRandom random, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUShortRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007FA RID: 2042 RVA: 0x00039728 File Offset: 0x00037928
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual ushort Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUShortRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060007FB RID: 2043 RVA: 0x00039778 File Offset: 0x00037978
				// Note: this type is marked as 'beforefieldinit'.
				static PowPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator>.NativeClassPtr, "PowPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedUShortRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr, 100664605);
					RandomRangeGenerator.BufferedUShortRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr, 100664606);
				}

				// Token: 0x060007FC RID: 2044 RVA: 0x00006123 File Offset: 0x00004323
				public PowPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000669 RID: 1641
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0;

				// Token: 0x0400066A RID: 1642
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt16_0;
			}

			// Token: 0x02000167 RID: 359
			public class OffsetAnyRangeGenerator : BufferedAnyRangeGeneratorBase
			{
				// Token: 0x060007FD RID: 2045 RVA: 0x000397CC File Offset: 0x000379CC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981705, XrefRangeEnd = 981706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetAnyRangeGenerator(IRandom random, ushort rangeMin, uint rangeSizeMinusOne, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeSizeMinusOne;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt16_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007FE RID: 2046 RVA: 0x00039868 File Offset: 0x00037A68
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual ushort Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060007FF RID: 2047 RVA: 0x000398B8 File Offset: 0x00037AB8
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetAnyRangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator>.NativeClassPtr, "OffsetAnyRangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt16_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, 100664607);
					RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, 100664608);
				}

				// Token: 0x06000800 RID: 2048 RVA: 0x0003785B File Offset: 0x00035A5B
				public OffsetAnyRangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000084 RID: 132
				// (get) Token: 0x06000801 RID: 2049 RVA: 0x00039920 File Offset: 0x00037B20
				// (set) Token: 0x06000802 RID: 2050 RVA: 0x00039948 File Offset: 0x00037B48
				public unsafe uint _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x0400066B RID: 1643
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x0400066C RID: 1644
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt16_UInt32_UInt32_0;

				// Token: 0x0400066D RID: 1645
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt16_0;
			}

			// Token: 0x02000168 RID: 360
			public class OffsetPow2RangeGenerator : BufferedPow2RangeGeneratorBase
			{
				// Token: 0x06000803 RID: 2051 RVA: 0x0003996C File Offset: 0x00037B6C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981706, XrefRangeEnd = 981707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetPow2RangeGenerator(IRandom random, ushort rangeMin, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt16_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000804 RID: 2052 RVA: 0x00039A08 File Offset: 0x00037C08
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual ushort Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000805 RID: 2053 RVA: 0x00039A58 File Offset: 0x00037C58
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator>.NativeClassPtr, "OffsetPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt16_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, 100664609);
					RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, 100664610);
				}

				// Token: 0x06000806 RID: 2054 RVA: 0x00005FEF File Offset: 0x000041EF
				public OffsetPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000085 RID: 133
				// (get) Token: 0x06000807 RID: 2055 RVA: 0x00039AC0 File Offset: 0x00037CC0
				// (set) Token: 0x06000808 RID: 2056 RVA: 0x00039AE8 File Offset: 0x00037CE8
				public unsafe uint _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x0400066E RID: 1646
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x0400066F RID: 1647
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt16_Int32_UInt32_0;

				// Token: 0x04000670 RID: 1648
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt16_0;
			}

			// Token: 0x02000169 RID: 361
			public class OffsetPowPow2RangeGenerator : BufferedPowPow2RangeGeneratorBase
			{
				// Token: 0x06000809 RID: 2057 RVA: 0x00039B0C File Offset: 0x00037D0C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981707, XrefRangeEnd = 981708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetPowPow2RangeGenerator(IRandom random, ushort rangeMin, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt16_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600080A RID: 2058 RVA: 0x00039BA8 File Offset: 0x00037DA8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual ushort Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600080B RID: 2059 RVA: 0x00039BF8 File Offset: 0x00037DF8
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetPowPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator>.NativeClassPtr, "OffsetPowPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt16_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, 100664611);
					RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, 100664612);
				}

				// Token: 0x0600080C RID: 2060 RVA: 0x00006123 File Offset: 0x00004323
				public OffsetPowPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000086 RID: 134
				// (get) Token: 0x0600080D RID: 2061 RVA: 0x00039C60 File Offset: 0x00037E60
				// (set) Token: 0x0600080E RID: 2062 RVA: 0x00039C88 File Offset: 0x00037E88
				public unsafe uint _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedUShortRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x04000671 RID: 1649
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x04000672 RID: 1650
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt16_Int32_UInt32_0;

				// Token: 0x04000673 RID: 1651
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt16_0;
			}
		}

		// Token: 0x0200016A RID: 362
		public static class BufferedIntRangeGenerator : Object
		{
			// Token: 0x0600080F RID: 2063 RVA: 0x00039CAC File Offset: 0x00037EAC
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 981765, RefRangeEnd = 981776, XrefRangeStart = 981751, XrefRangeEnd = 981765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<int> Create(IRandom random, int rangeMin, int rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedIntRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
			}

			// Token: 0x06000810 RID: 2064 RVA: 0x00039D30 File Offset: 0x00037F30
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 981790, RefRangeEnd = 981796, XrefRangeStart = 981776, XrefRangeEnd = 981790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<int> Create(IRandom random, int rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedIntRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
			}

			// Token: 0x06000811 RID: 2065 RVA: 0x00039DA4 File Offset: 0x00037FA4
			// Note: this type is marked as 'beforefieldinit'.
			static BufferedIntRangeGenerator()
			{
				Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, "BufferedIntRangeGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator>.NativeClassPtr);
				RandomRangeGenerator.BufferedIntRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator>.NativeClassPtr, 100664613);
				RandomRangeGenerator.BufferedIntRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator>.NativeClassPtr, 100664614);
			}

			// Token: 0x06000812 RID: 2066 RVA: 0x00002F24 File Offset: 0x00001124
			public BufferedIntRangeGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000674 RID: 1652
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0;

			// Token: 0x04000675 RID: 1653
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0;

			// Token: 0x0200016B RID: 363
			public class AnyRangeGenerator : BufferedAnyRangeGeneratorBase
			{
				// Token: 0x06000813 RID: 2067 RVA: 0x00039DF8 File Offset: 0x00037FF8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe AnyRangeGenerator(IRandom random, uint rangeSizeMinusOne, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.AnyRangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeSizeMinusOne;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedIntRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000814 RID: 2068 RVA: 0x00039E80 File Offset: 0x00038080
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual int Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedIntRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000815 RID: 2069 RVA: 0x00039ED0 File Offset: 0x000380D0
				// Note: this type is marked as 'beforefieldinit'.
				static AnyRangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.AnyRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator>.NativeClassPtr, "AnyRangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.AnyRangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedIntRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.AnyRangeGenerator>.NativeClassPtr, 100664615);
					RandomRangeGenerator.BufferedIntRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.AnyRangeGenerator>.NativeClassPtr, 100664616);
				}

				// Token: 0x06000816 RID: 2070 RVA: 0x0003785B File Offset: 0x00035A5B
				public AnyRangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000676 RID: 1654
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0;

				// Token: 0x04000677 RID: 1655
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
			}

			// Token: 0x0200016C RID: 364
			public class Pow2RangeGenerator : BufferedPow2RangeGeneratorBase
			{
				// Token: 0x06000817 RID: 2071 RVA: 0x00039F24 File Offset: 0x00038124
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Pow2RangeGenerator(IRandom random, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.Pow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedIntRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000818 RID: 2072 RVA: 0x00039FAC File Offset: 0x000381AC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual int Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedIntRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000819 RID: 2073 RVA: 0x00039FFC File Offset: 0x000381FC
				// Note: this type is marked as 'beforefieldinit'.
				static Pow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.Pow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator>.NativeClassPtr, "Pow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.Pow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedIntRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.Pow2RangeGenerator>.NativeClassPtr, 100664617);
					RandomRangeGenerator.BufferedIntRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.Pow2RangeGenerator>.NativeClassPtr, 100664618);
				}

				// Token: 0x0600081A RID: 2074 RVA: 0x00005FEF File Offset: 0x000041EF
				public Pow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000678 RID: 1656
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0;

				// Token: 0x04000679 RID: 1657
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
			}

			// Token: 0x0200016D RID: 365
			public class PowPow2RangeGenerator : BufferedPowPow2RangeGeneratorBase
			{
				// Token: 0x0600081B RID: 2075 RVA: 0x0003A050 File Offset: 0x00038250
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PowPow2RangeGenerator(IRandom random, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedIntRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600081C RID: 2076 RVA: 0x0003A0D8 File Offset: 0x000382D8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual int Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedIntRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600081D RID: 2077 RVA: 0x0003A128 File Offset: 0x00038328
				// Note: this type is marked as 'beforefieldinit'.
				static PowPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator>.NativeClassPtr, "PowPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedIntRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr, 100664619);
					RandomRangeGenerator.BufferedIntRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr, 100664620);
				}

				// Token: 0x0600081E RID: 2078 RVA: 0x00006123 File Offset: 0x00004323
				public PowPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0400067A RID: 1658
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0;

				// Token: 0x0400067B RID: 1659
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
			}

			// Token: 0x0200016E RID: 366
			public class OffsetAnyRangeGenerator : BufferedAnyRangeGeneratorBase
			{
				// Token: 0x0600081F RID: 2079 RVA: 0x0003A17C File Offset: 0x0003837C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981745, XrefRangeEnd = 981746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetAnyRangeGenerator(IRandom random, int rangeMin, uint rangeSizeMinusOne, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeSizeMinusOne;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedIntRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000820 RID: 2080 RVA: 0x0003A218 File Offset: 0x00038418
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981746, XrefRangeEnd = 981747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual int Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedIntRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000821 RID: 2081 RVA: 0x0003A268 File Offset: 0x00038468
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetAnyRangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator>.NativeClassPtr, "OffsetAnyRangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedIntRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedIntRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, 100664621);
					RandomRangeGenerator.BufferedIntRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, 100664622);
				}

				// Token: 0x06000822 RID: 2082 RVA: 0x0003785B File Offset: 0x00035A5B
				public OffsetAnyRangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000087 RID: 135
				// (get) Token: 0x06000823 RID: 2083 RVA: 0x0003A2D0 File Offset: 0x000384D0
				// (set) Token: 0x06000824 RID: 2084 RVA: 0x0003A2F8 File Offset: 0x000384F8
				public unsafe uint _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedIntRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedIntRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x0400067C RID: 1660
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x0400067D RID: 1661
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_UInt32_0;

				// Token: 0x0400067E RID: 1662
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
			}

			// Token: 0x0200016F RID: 367
			public class OffsetPow2RangeGenerator : BufferedPow2RangeGeneratorBase
			{
				// Token: 0x06000825 RID: 2085 RVA: 0x0003A31C File Offset: 0x0003851C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981747, XrefRangeEnd = 981748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetPow2RangeGenerator(IRandom random, int rangeMin, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000826 RID: 2086 RVA: 0x0003A3B8 File Offset: 0x000385B8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981748, XrefRangeEnd = 981749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual int Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000827 RID: 2087 RVA: 0x0003A408 File Offset: 0x00038608
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator>.NativeClassPtr, "OffsetPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, 100664623);
					RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, 100664624);
				}

				// Token: 0x06000828 RID: 2088 RVA: 0x00005FEF File Offset: 0x000041EF
				public OffsetPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000088 RID: 136
				// (get) Token: 0x06000829 RID: 2089 RVA: 0x0003A470 File Offset: 0x00038670
				// (set) Token: 0x0600082A RID: 2090 RVA: 0x0003A498 File Offset: 0x00038698
				public unsafe uint _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x0400067F RID: 1663
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x04000680 RID: 1664
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_UInt32_0;

				// Token: 0x04000681 RID: 1665
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
			}

			// Token: 0x02000170 RID: 368
			public class OffsetPowPow2RangeGenerator : BufferedPowPow2RangeGeneratorBase
			{
				// Token: 0x0600082B RID: 2091 RVA: 0x0003A4BC File Offset: 0x000386BC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981749, XrefRangeEnd = 981750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetPowPow2RangeGenerator(IRandom random, int rangeMin, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600082C RID: 2092 RVA: 0x0003A558 File Offset: 0x00038758
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981750, XrefRangeEnd = 981751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual int Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600082D RID: 2093 RVA: 0x0003A5A8 File Offset: 0x000387A8
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetPowPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator>.NativeClassPtr, "OffsetPowPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, 100664625);
					RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, 100664626);
				}

				// Token: 0x0600082E RID: 2094 RVA: 0x00006123 File Offset: 0x00004323
				public OffsetPowPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000089 RID: 137
				// (get) Token: 0x0600082F RID: 2095 RVA: 0x0003A610 File Offset: 0x00038810
				// (set) Token: 0x06000830 RID: 2096 RVA: 0x0003A638 File Offset: 0x00038838
				public unsafe uint _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedIntRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x04000682 RID: 1666
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x04000683 RID: 1667
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_UInt32_0;

				// Token: 0x04000684 RID: 1668
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
			}
		}

		// Token: 0x02000171 RID: 369
		public static class BufferedUIntRangeGenerator : Object
		{
			// Token: 0x06000831 RID: 2097 RVA: 0x0003A65C File Offset: 0x0003885C
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 981810, RefRangeEnd = 981816, XrefRangeStart = 981796, XrefRangeEnd = 981810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<uint> Create(IRandom random, uint rangeMin, uint rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUIntRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<uint>>(intPtr3) : null;
			}

			// Token: 0x06000832 RID: 2098 RVA: 0x0003A6E0 File Offset: 0x000388E0
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 981830, RefRangeEnd = 981839, XrefRangeStart = 981816, XrefRangeEnd = 981830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<uint> Create(IRandom random, uint rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUIntRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<uint>>(intPtr3) : null;
			}

			// Token: 0x06000833 RID: 2099 RVA: 0x0003A754 File Offset: 0x00038954
			// Note: this type is marked as 'beforefieldinit'.
			static BufferedUIntRangeGenerator()
			{
				Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, "BufferedUIntRangeGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator>.NativeClassPtr);
				RandomRangeGenerator.BufferedUIntRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator>.NativeClassPtr, 100664627);
				RandomRangeGenerator.BufferedUIntRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator>.NativeClassPtr, 100664628);
			}

			// Token: 0x06000834 RID: 2100 RVA: 0x00002F24 File Offset: 0x00001124
			public BufferedUIntRangeGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000685 RID: 1669
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_UInt32_0;

			// Token: 0x04000686 RID: 1670
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_UInt32_IRandom_UInt32_0;

			// Token: 0x02000172 RID: 370
			public class AnyRangeGenerator : BufferedAnyRangeGeneratorBase
			{
				// Token: 0x06000835 RID: 2101 RVA: 0x0003A7A8 File Offset: 0x000389A8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe AnyRangeGenerator(IRandom random, uint rangeSizeMinusOne, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.AnyRangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeSizeMinusOne;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUIntRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000836 RID: 2102 RVA: 0x0003A830 File Offset: 0x00038A30
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual uint Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUIntRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000837 RID: 2103 RVA: 0x0003A880 File Offset: 0x00038A80
				// Note: this type is marked as 'beforefieldinit'.
				static AnyRangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.AnyRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator>.NativeClassPtr, "AnyRangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.AnyRangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedUIntRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.AnyRangeGenerator>.NativeClassPtr, 100664629);
					RandomRangeGenerator.BufferedUIntRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.AnyRangeGenerator>.NativeClassPtr, 100664630);
				}

				// Token: 0x06000838 RID: 2104 RVA: 0x0003785B File Offset: 0x00035A5B
				public AnyRangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000687 RID: 1671
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0;

				// Token: 0x04000688 RID: 1672
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0;
			}

			// Token: 0x02000173 RID: 371
			public class Pow2RangeGenerator : BufferedPow2RangeGeneratorBase
			{
				// Token: 0x06000839 RID: 2105 RVA: 0x0003A8D4 File Offset: 0x00038AD4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Pow2RangeGenerator(IRandom random, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.Pow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUIntRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600083A RID: 2106 RVA: 0x0003A95C File Offset: 0x00038B5C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual uint Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUIntRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600083B RID: 2107 RVA: 0x0003A9AC File Offset: 0x00038BAC
				// Note: this type is marked as 'beforefieldinit'.
				static Pow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.Pow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator>.NativeClassPtr, "Pow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.Pow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedUIntRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.Pow2RangeGenerator>.NativeClassPtr, 100664631);
					RandomRangeGenerator.BufferedUIntRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.Pow2RangeGenerator>.NativeClassPtr, 100664632);
				}

				// Token: 0x0600083C RID: 2108 RVA: 0x00005FEF File Offset: 0x000041EF
				public Pow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000689 RID: 1673
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0;

				// Token: 0x0400068A RID: 1674
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0;
			}

			// Token: 0x02000174 RID: 372
			public class PowPow2RangeGenerator : BufferedPowPow2RangeGeneratorBase
			{
				// Token: 0x0600083D RID: 2109 RVA: 0x0003AA00 File Offset: 0x00038C00
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PowPow2RangeGenerator(IRandom random, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUIntRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600083E RID: 2110 RVA: 0x0003AA88 File Offset: 0x00038C88
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual uint Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUIntRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600083F RID: 2111 RVA: 0x0003AAD8 File Offset: 0x00038CD8
				// Note: this type is marked as 'beforefieldinit'.
				static PowPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator>.NativeClassPtr, "PowPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedUIntRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr, 100664633);
					RandomRangeGenerator.BufferedUIntRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr, 100664634);
				}

				// Token: 0x06000840 RID: 2112 RVA: 0x00006123 File Offset: 0x00004323
				public PowPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0400068B RID: 1675
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt32_0;

				// Token: 0x0400068C RID: 1676
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0;
			}

			// Token: 0x02000175 RID: 373
			public class OffsetAnyRangeGenerator : BufferedAnyRangeGeneratorBase
			{
				// Token: 0x06000841 RID: 2113 RVA: 0x0003AB2C File Offset: 0x00038D2C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetAnyRangeGenerator(IRandom random, uint rangeMin, uint rangeSizeMinusOne, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeSizeMinusOne;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000842 RID: 2114 RVA: 0x0003ABC8 File Offset: 0x00038DC8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual uint Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000843 RID: 2115 RVA: 0x0003AC18 File Offset: 0x00038E18
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetAnyRangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator>.NativeClassPtr, "OffsetAnyRangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, 100664635);
					RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, 100664636);
				}

				// Token: 0x06000844 RID: 2116 RVA: 0x0003785B File Offset: 0x00035A5B
				public OffsetAnyRangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700008A RID: 138
				// (get) Token: 0x06000845 RID: 2117 RVA: 0x0003AC80 File Offset: 0x00038E80
				// (set) Token: 0x06000846 RID: 2118 RVA: 0x0003ACA8 File Offset: 0x00038EA8
				public unsafe uint _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x0400068D RID: 1677
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x0400068E RID: 1678
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_UInt32_0;

				// Token: 0x0400068F RID: 1679
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0;
			}

			// Token: 0x02000176 RID: 374
			public class OffsetPow2RangeGenerator : BufferedPow2RangeGeneratorBase
			{
				// Token: 0x06000847 RID: 2119 RVA: 0x0003ACCC File Offset: 0x00038ECC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetPow2RangeGenerator(IRandom random, uint rangeMin, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000848 RID: 2120 RVA: 0x0003AD68 File Offset: 0x00038F68
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual uint Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000849 RID: 2121 RVA: 0x0003ADB8 File Offset: 0x00038FB8
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator>.NativeClassPtr, "OffsetPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, 100664637);
					RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, 100664638);
				}

				// Token: 0x0600084A RID: 2122 RVA: 0x00005FEF File Offset: 0x000041EF
				public OffsetPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700008B RID: 139
				// (get) Token: 0x0600084B RID: 2123 RVA: 0x0003AE20 File Offset: 0x00039020
				// (set) Token: 0x0600084C RID: 2124 RVA: 0x0003AE48 File Offset: 0x00039048
				public unsafe uint _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x04000690 RID: 1680
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x04000691 RID: 1681
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_Int32_UInt32_0;

				// Token: 0x04000692 RID: 1682
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0;
			}

			// Token: 0x02000177 RID: 375
			public class OffsetPowPow2RangeGenerator : BufferedPowPow2RangeGeneratorBase
			{
				// Token: 0x0600084D RID: 2125 RVA: 0x0003AE6C File Offset: 0x0003906C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetPowPow2RangeGenerator(IRandom random, uint rangeMin, int bitCount, uint bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600084E RID: 2126 RVA: 0x0003AF08 File Offset: 0x00039108
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual uint Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600084F RID: 2127 RVA: 0x0003AF58 File Offset: 0x00039158
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetPowPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator>.NativeClassPtr, "OffsetPowPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, 100664639);
					RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, 100664640);
				}

				// Token: 0x06000850 RID: 2128 RVA: 0x00006123 File Offset: 0x00004323
				public OffsetPowPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700008C RID: 140
				// (get) Token: 0x06000851 RID: 2129 RVA: 0x0003AFC0 File Offset: 0x000391C0
				// (set) Token: 0x06000852 RID: 2130 RVA: 0x0003AFE8 File Offset: 0x000391E8
				public unsafe uint _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedUIntRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x04000693 RID: 1683
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x04000694 RID: 1684
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_Int32_UInt32_0;

				// Token: 0x04000695 RID: 1685
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0;
			}
		}

		// Token: 0x02000178 RID: 376
		public static class BufferedLongRangeGenerator : Object
		{
			// Token: 0x06000853 RID: 2131 RVA: 0x0003B00C File Offset: 0x0003920C
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 981871, RefRangeEnd = 981880, XrefRangeStart = 981851, XrefRangeEnd = 981871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<long> Create(IRandom random, long rangeMin, long rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedLongRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<long>>(intPtr3) : null;
			}

			// Token: 0x06000854 RID: 2132 RVA: 0x0003B090 File Offset: 0x00039290
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 981894, RefRangeEnd = 981900, XrefRangeStart = 981880, XrefRangeEnd = 981894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<long> Create(IRandom random, long rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedLongRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<long>>(intPtr3) : null;
			}

			// Token: 0x06000855 RID: 2133 RVA: 0x0003B104 File Offset: 0x00039304
			// Note: this type is marked as 'beforefieldinit'.
			static BufferedLongRangeGenerator()
			{
				Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, "BufferedLongRangeGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator>.NativeClassPtr);
				RandomRangeGenerator.BufferedLongRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator>.NativeClassPtr, 100664641);
				RandomRangeGenerator.BufferedLongRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator>.NativeClassPtr, 100664642);
			}

			// Token: 0x06000856 RID: 2134 RVA: 0x00002F24 File Offset: 0x00001124
			public BufferedLongRangeGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000696 RID: 1686
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_Int64_0;

			// Token: 0x04000697 RID: 1687
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_Int64_IRandom_Int64_0;

			// Token: 0x02000179 RID: 377
			public class AnyRangeGenerator : BufferedAnyRangeGeneratorBase
			{
				// Token: 0x06000857 RID: 2135 RVA: 0x0003B158 File Offset: 0x00039358
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981839, XrefRangeEnd = 981840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe AnyRangeGenerator(IRandom random, ulong rangeSizeMinusOne, ulong bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.AnyRangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeSizeMinusOne;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedLongRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000858 RID: 2136 RVA: 0x0003B1E0 File Offset: 0x000393E0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981840, XrefRangeEnd = 981841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual long Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedLongRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000859 RID: 2137 RVA: 0x0003B230 File Offset: 0x00039430
				// Note: this type is marked as 'beforefieldinit'.
				static AnyRangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.AnyRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator>.NativeClassPtr, "AnyRangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.AnyRangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedLongRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.AnyRangeGenerator>.NativeClassPtr, 100664643);
					RandomRangeGenerator.BufferedLongRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.AnyRangeGenerator>.NativeClassPtr, 100664644);
				}

				// Token: 0x0600085A RID: 2138 RVA: 0x0003785B File Offset: 0x00035A5B
				public AnyRangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000698 RID: 1688
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0;

				// Token: 0x04000699 RID: 1689
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int64_0;
			}

			// Token: 0x0200017A RID: 378
			public class Pow2RangeGenerator : BufferedPow2RangeGeneratorBase
			{
				// Token: 0x0600085B RID: 2139 RVA: 0x0003B284 File Offset: 0x00039484
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Pow2RangeGenerator(IRandom random, int bitCount, ulong bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.Pow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedLongRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600085C RID: 2140 RVA: 0x0003B30C File Offset: 0x0003950C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual long Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedLongRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600085D RID: 2141 RVA: 0x0003B35C File Offset: 0x0003955C
				// Note: this type is marked as 'beforefieldinit'.
				static Pow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.Pow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator>.NativeClassPtr, "Pow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.Pow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedLongRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.Pow2RangeGenerator>.NativeClassPtr, 100664645);
					RandomRangeGenerator.BufferedLongRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.Pow2RangeGenerator>.NativeClassPtr, 100664646);
				}

				// Token: 0x0600085E RID: 2142 RVA: 0x00005FEF File Offset: 0x000041EF
				public Pow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0400069A RID: 1690
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0;

				// Token: 0x0400069B RID: 1691
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int64_0;
			}

			// Token: 0x0200017B RID: 379
			public class PowPow2RangeGenerator : BufferedPowPow2RangeGeneratorBase
			{
				// Token: 0x0600085F RID: 2143 RVA: 0x0003B3B0 File Offset: 0x000395B0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PowPow2RangeGenerator(IRandom random, int bitCount, ulong bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedLongRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000860 RID: 2144 RVA: 0x0003B438 File Offset: 0x00039638
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual long Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedLongRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000861 RID: 2145 RVA: 0x0003B488 File Offset: 0x00039688
				// Note: this type is marked as 'beforefieldinit'.
				static PowPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator>.NativeClassPtr, "PowPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedLongRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr, 100664647);
					RandomRangeGenerator.BufferedLongRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr, 100664648);
				}

				// Token: 0x06000862 RID: 2146 RVA: 0x00006123 File Offset: 0x00004323
				public PowPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0400069C RID: 1692
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0;

				// Token: 0x0400069D RID: 1693
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int64_0;
			}

			// Token: 0x0200017C RID: 380
			public class OffsetAnyRangeGenerator : BufferedAnyRangeGeneratorBase
			{
				// Token: 0x06000863 RID: 2147 RVA: 0x0003B4DC File Offset: 0x000396DC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981841, XrefRangeEnd = 981842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetAnyRangeGenerator(IRandom random, long rangeMin, ulong rangeSizeMinusOne, ulong bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeSizeMinusOne;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedLongRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_UInt64_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000864 RID: 2148 RVA: 0x0003B578 File Offset: 0x00039778
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981842, XrefRangeEnd = 981843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual long Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedLongRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000865 RID: 2149 RVA: 0x0003B5C8 File Offset: 0x000397C8
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetAnyRangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator>.NativeClassPtr, "OffsetAnyRangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedLongRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedLongRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, 100664649);
					RandomRangeGenerator.BufferedLongRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, 100664650);
				}

				// Token: 0x06000866 RID: 2150 RVA: 0x0003785B File Offset: 0x00035A5B
				public OffsetAnyRangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700008D RID: 141
				// (get) Token: 0x06000867 RID: 2151 RVA: 0x0003B630 File Offset: 0x00039830
				// (set) Token: 0x06000868 RID: 2152 RVA: 0x0003B658 File Offset: 0x00039858
				public unsafe ulong _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedLongRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedLongRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x0400069E RID: 1694
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x0400069F RID: 1695
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_UInt64_UInt64_0;

				// Token: 0x040006A0 RID: 1696
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int64_0;
			}

			// Token: 0x0200017D RID: 381
			public class OffsetPow2RangeGenerator : BufferedPow2RangeGeneratorBase
			{
				// Token: 0x06000869 RID: 2153 RVA: 0x0003B67C File Offset: 0x0003987C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981843, XrefRangeEnd = 981844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetPow2RangeGenerator(IRandom random, long rangeMin, int bitCount, ulong bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int32_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600086A RID: 2154 RVA: 0x0003B718 File Offset: 0x00039918
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981844, XrefRangeEnd = 981845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual long Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600086B RID: 2155 RVA: 0x0003B768 File Offset: 0x00039968
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator>.NativeClassPtr, "OffsetPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, 100664651);
					RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, 100664652);
				}

				// Token: 0x0600086C RID: 2156 RVA: 0x00005FEF File Offset: 0x000041EF
				public OffsetPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700008E RID: 142
				// (get) Token: 0x0600086D RID: 2157 RVA: 0x0003B7D0 File Offset: 0x000399D0
				// (set) Token: 0x0600086E RID: 2158 RVA: 0x0003B7F8 File Offset: 0x000399F8
				public unsafe ulong _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x040006A1 RID: 1697
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x040006A2 RID: 1698
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int32_UInt64_0;

				// Token: 0x040006A3 RID: 1699
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int64_0;
			}

			// Token: 0x0200017E RID: 382
			public class OffsetPowPow2RangeGenerator : BufferedPowPow2RangeGeneratorBase
			{
				// Token: 0x0600086F RID: 2159 RVA: 0x0003B81C File Offset: 0x00039A1C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981845, XrefRangeEnd = 981846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetPowPow2RangeGenerator(IRandom random, long rangeMin, int bitCount, ulong bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int32_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000870 RID: 2160 RVA: 0x0003B8B8 File Offset: 0x00039AB8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981846, XrefRangeEnd = 981847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual long Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000871 RID: 2161 RVA: 0x0003B908 File Offset: 0x00039B08
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetPowPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator>.NativeClassPtr, "OffsetPowPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, 100664653);
					RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, 100664654);
				}

				// Token: 0x06000872 RID: 2162 RVA: 0x00006123 File Offset: 0x00004323
				public OffsetPowPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700008F RID: 143
				// (get) Token: 0x06000873 RID: 2163 RVA: 0x0003B970 File Offset: 0x00039B70
				// (set) Token: 0x06000874 RID: 2164 RVA: 0x0003B998 File Offset: 0x00039B98
				public unsafe ulong _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedLongRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x040006A4 RID: 1700
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x040006A5 RID: 1701
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int32_UInt64_0;

				// Token: 0x040006A6 RID: 1702
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int64_0;
			}

			// Token: 0x0200017F RID: 383
			public class Int64RangeGenerator : Object
			{
				// Token: 0x06000875 RID: 2165 RVA: 0x0003B9BC File Offset: 0x00039BBC
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Int64RangeGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.Int64RangeGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedLongRangeGenerator.Int64RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000876 RID: 2166 RVA: 0x0003BA20 File Offset: 0x00039C20
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981847, XrefRangeEnd = 981851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual long Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedLongRangeGenerator.Int64RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000877 RID: 2167 RVA: 0x0003BA70 File Offset: 0x00039C70
				// Note: this type is marked as 'beforefieldinit'.
				static Int64RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.Int64RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator>.NativeClassPtr, "Int64RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.Int64RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedLongRangeGenerator.Int64RangeGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.Int64RangeGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.BufferedLongRangeGenerator.Int64RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.Int64RangeGenerator>.NativeClassPtr, 100664655);
					RandomRangeGenerator.BufferedLongRangeGenerator.Int64RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedLongRangeGenerator.Int64RangeGenerator>.NativeClassPtr, 100664656);
				}

				// Token: 0x06000878 RID: 2168 RVA: 0x00002F24 File Offset: 0x00001124
				public Int64RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000090 RID: 144
				// (get) Token: 0x06000879 RID: 2169 RVA: 0x0003BAD8 File Offset: 0x00039CD8
				// (set) Token: 0x0600087A RID: 2170 RVA: 0x0003BB0C File Offset: 0x00039D0C
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedLongRangeGenerator.Int64RangeGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedLongRangeGenerator.Int64RangeGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040006A7 RID: 1703
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x040006A8 RID: 1704
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x040006A9 RID: 1705
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int64_0;
			}
		}

		// Token: 0x02000180 RID: 384
		public static class BufferedULongRangeGenerator : Object
		{
			// Token: 0x0600087B RID: 2171 RVA: 0x0003BB34 File Offset: 0x00039D34
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 981924, RefRangeEnd = 981930, XrefRangeStart = 981904, XrefRangeEnd = 981924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<ulong> Create(IRandom random, ulong rangeMin, ulong rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedULongRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ulong>>(intPtr3) : null;
			}

			// Token: 0x0600087C RID: 2172 RVA: 0x0003BBB8 File Offset: 0x00039DB8
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 981950, RefRangeEnd = 981959, XrefRangeStart = 981930, XrefRangeEnd = 981950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<ulong> Create(IRandom random, ulong rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedULongRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ulong>>(intPtr3) : null;
			}

			// Token: 0x0600087D RID: 2173 RVA: 0x0003BC2C File Offset: 0x00039E2C
			// Note: this type is marked as 'beforefieldinit'.
			static BufferedULongRangeGenerator()
			{
				Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, "BufferedULongRangeGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator>.NativeClassPtr);
				RandomRangeGenerator.BufferedULongRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator>.NativeClassPtr, 100664657);
				RandomRangeGenerator.BufferedULongRangeGenerator.NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator>.NativeClassPtr, 100664658);
			}

			// Token: 0x0600087E RID: 2174 RVA: 0x00002F24 File Offset: 0x00001124
			public BufferedULongRangeGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040006AA RID: 1706
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_UInt64_0;

			// Token: 0x040006AB RID: 1707
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_IRangeGenerator_1_UInt64_IRandom_UInt64_0;

			// Token: 0x02000181 RID: 385
			public class AnyRangeGenerator : BufferedAnyRangeGeneratorBase
			{
				// Token: 0x0600087F RID: 2175 RVA: 0x0003BC80 File Offset: 0x00039E80
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe AnyRangeGenerator(IRandom random, ulong rangeSizeMinusOne, ulong bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.AnyRangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeSizeMinusOne;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedULongRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000880 RID: 2176 RVA: 0x0003BD08 File Offset: 0x00039F08
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual ulong Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedULongRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000881 RID: 2177 RVA: 0x0003BD58 File Offset: 0x00039F58
				// Note: this type is marked as 'beforefieldinit'.
				static AnyRangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.AnyRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator>.NativeClassPtr, "AnyRangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.AnyRangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedULongRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.AnyRangeGenerator>.NativeClassPtr, 100664659);
					RandomRangeGenerator.BufferedULongRangeGenerator.AnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.AnyRangeGenerator>.NativeClassPtr, 100664660);
				}

				// Token: 0x06000882 RID: 2178 RVA: 0x0003785B File Offset: 0x00035A5B
				public AnyRangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040006AC RID: 1708
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0;

				// Token: 0x040006AD RID: 1709
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0;
			}

			// Token: 0x02000182 RID: 386
			public class Pow2RangeGenerator : BufferedPow2RangeGeneratorBase
			{
				// Token: 0x06000883 RID: 2179 RVA: 0x0003BDAC File Offset: 0x00039FAC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Pow2RangeGenerator(IRandom random, int bitCount, ulong bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.Pow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedULongRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000884 RID: 2180 RVA: 0x0003BE34 File Offset: 0x0003A034
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual ulong Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedULongRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000885 RID: 2181 RVA: 0x0003BE84 File Offset: 0x0003A084
				// Note: this type is marked as 'beforefieldinit'.
				static Pow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.Pow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator>.NativeClassPtr, "Pow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.Pow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedULongRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.Pow2RangeGenerator>.NativeClassPtr, 100664661);
					RandomRangeGenerator.BufferedULongRangeGenerator.Pow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.Pow2RangeGenerator>.NativeClassPtr, 100664662);
				}

				// Token: 0x06000886 RID: 2182 RVA: 0x00005FEF File Offset: 0x000041EF
				public Pow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040006AE RID: 1710
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0;

				// Token: 0x040006AF RID: 1711
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0;
			}

			// Token: 0x02000183 RID: 387
			public class PowPow2RangeGenerator : BufferedPowPow2RangeGeneratorBase
			{
				// Token: 0x06000887 RID: 2183 RVA: 0x0003BED8 File Offset: 0x0003A0D8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PowPow2RangeGenerator(IRandom random, int bitCount, ulong bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedULongRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000888 RID: 2184 RVA: 0x0003BF60 File Offset: 0x0003A160
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual ulong Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedULongRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000889 RID: 2185 RVA: 0x0003BFB0 File Offset: 0x0003A1B0
				// Note: this type is marked as 'beforefieldinit'.
				static PowPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator>.NativeClassPtr, "PowPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedULongRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr, 100664663);
					RandomRangeGenerator.BufferedULongRangeGenerator.PowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.PowPow2RangeGenerator>.NativeClassPtr, 100664664);
				}

				// Token: 0x0600088A RID: 2186 RVA: 0x00006123 File Offset: 0x00004323
				public PowPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040006B0 RID: 1712
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0;

				// Token: 0x040006B1 RID: 1713
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0;
			}

			// Token: 0x02000184 RID: 388
			public class OffsetAnyRangeGenerator : BufferedAnyRangeGeneratorBase
			{
				// Token: 0x0600088B RID: 2187 RVA: 0x0003C004 File Offset: 0x0003A204
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetAnyRangeGenerator(IRandom random, ulong rangeMin, ulong rangeSizeMinusOne, ulong bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeSizeMinusOne;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedULongRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600088C RID: 2188 RVA: 0x0003C0A0 File Offset: 0x0003A2A0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual ulong Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedULongRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600088D RID: 2189 RVA: 0x0003C0F0 File Offset: 0x0003A2F0
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetAnyRangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator>.NativeClassPtr, "OffsetAnyRangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedULongRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedULongRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, 100664665);
					RandomRangeGenerator.BufferedULongRangeGenerator.OffsetAnyRangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.OffsetAnyRangeGenerator>.NativeClassPtr, 100664666);
				}

				// Token: 0x0600088E RID: 2190 RVA: 0x0003785B File Offset: 0x00035A5B
				public OffsetAnyRangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000091 RID: 145
				// (get) Token: 0x0600088F RID: 2191 RVA: 0x0003C158 File Offset: 0x0003A358
				// (set) Token: 0x06000890 RID: 2192 RVA: 0x0003C180 File Offset: 0x0003A380
				public unsafe ulong _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedULongRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedULongRangeGenerator.OffsetAnyRangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x040006B2 RID: 1714
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x040006B3 RID: 1715
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_UInt64_0;

				// Token: 0x040006B4 RID: 1716
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0;
			}

			// Token: 0x02000185 RID: 389
			public class OffsetPow2RangeGenerator : BufferedPow2RangeGeneratorBase
			{
				// Token: 0x06000891 RID: 2193 RVA: 0x0003C1A4 File Offset: 0x0003A3A4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetPow2RangeGenerator(IRandom random, ulong rangeMin, int bitCount, ulong bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_Int32_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000892 RID: 2194 RVA: 0x0003C240 File Offset: 0x0003A440
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual ulong Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000893 RID: 2195 RVA: 0x0003C290 File Offset: 0x0003A490
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator>.NativeClassPtr, "OffsetPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, 100664667);
					RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPow2RangeGenerator>.NativeClassPtr, 100664668);
				}

				// Token: 0x06000894 RID: 2196 RVA: 0x00005FEF File Offset: 0x000041EF
				public OffsetPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000092 RID: 146
				// (get) Token: 0x06000895 RID: 2197 RVA: 0x0003C2F8 File Offset: 0x0003A4F8
				// (set) Token: 0x06000896 RID: 2198 RVA: 0x0003C320 File Offset: 0x0003A520
				public unsafe ulong _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPow2RangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x040006B5 RID: 1717
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x040006B6 RID: 1718
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_Int32_UInt64_0;

				// Token: 0x040006B7 RID: 1719
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0;
			}

			// Token: 0x02000186 RID: 390
			public class OffsetPowPow2RangeGenerator : BufferedPowPow2RangeGeneratorBase
			{
				// Token: 0x06000897 RID: 2199 RVA: 0x0003C344 File Offset: 0x0003A544
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OffsetPowPow2RangeGenerator(IRandom random, ulong rangeMin, int bitCount, ulong bitMask)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_Int32_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000898 RID: 2200 RVA: 0x0003C3E0 File Offset: 0x0003A5E0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual ulong Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000899 RID: 2201 RVA: 0x0003C430 File Offset: 0x0003A630
				// Note: this type is marked as 'beforefieldinit'.
				static OffsetPowPow2RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator>.NativeClassPtr, "OffsetPowPow2RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, 100664669);
					RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPowPow2RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPowPow2RangeGenerator>.NativeClassPtr, 100664670);
				}

				// Token: 0x0600089A RID: 2202 RVA: 0x00006123 File Offset: 0x00004323
				public OffsetPowPow2RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000093 RID: 147
				// (get) Token: 0x0600089B RID: 2203 RVA: 0x0003C498 File Offset: 0x0003A698
				// (set) Token: 0x0600089C RID: 2204 RVA: 0x0003C4C0 File Offset: 0x0003A6C0
				public unsafe ulong _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedULongRangeGenerator.OffsetPowPow2RangeGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x040006B8 RID: 1720
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x040006B9 RID: 1721
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_Int32_UInt64_0;

				// Token: 0x040006BA RID: 1722
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0;
			}

			// Token: 0x02000187 RID: 391
			public class UInt64RangeGenerator : Object
			{
				// Token: 0x0600089D RID: 2205 RVA: 0x0003C4E4 File Offset: 0x0003A6E4
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe UInt64RangeGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.UInt64RangeGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedULongRangeGenerator.UInt64RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x0600089E RID: 2206 RVA: 0x0003C548 File Offset: 0x0003A748
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981900, XrefRangeEnd = 981904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual ulong Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.BufferedULongRangeGenerator.UInt64RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600089F RID: 2207 RVA: 0x0003C598 File Offset: 0x0003A798
				// Note: this type is marked as 'beforefieldinit'.
				static UInt64RangeGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.UInt64RangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator>.NativeClassPtr, "UInt64RangeGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.UInt64RangeGenerator>.NativeClassPtr);
					RandomRangeGenerator.BufferedULongRangeGenerator.UInt64RangeGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.UInt64RangeGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.BufferedULongRangeGenerator.UInt64RangeGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.UInt64RangeGenerator>.NativeClassPtr, 100664671);
					RandomRangeGenerator.BufferedULongRangeGenerator.UInt64RangeGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.BufferedULongRangeGenerator.UInt64RangeGenerator>.NativeClassPtr, 100664672);
				}

				// Token: 0x060008A0 RID: 2208 RVA: 0x00002F24 File Offset: 0x00001124
				public UInt64RangeGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000094 RID: 148
				// (get) Token: 0x060008A1 RID: 2209 RVA: 0x0003C600 File Offset: 0x0003A800
				// (set) Token: 0x060008A2 RID: 2210 RVA: 0x0003C634 File Offset: 0x0003A834
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedULongRangeGenerator.UInt64RangeGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.BufferedULongRangeGenerator.UInt64RangeGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040006BB RID: 1723
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x040006BC RID: 1724
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x040006BD RID: 1725
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0;
			}
		}

		// Token: 0x02000188 RID: 392
		public static class FloatRangeGenerator : Object
		{
			// Token: 0x060008A3 RID: 2211 RVA: 0x0003C65C File Offset: 0x0003A85C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982054, XrefRangeEnd = 982059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreateOO(IRandom random, float rangeMin, float rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateOO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}

			// Token: 0x060008A4 RID: 2212 RVA: 0x0003C6E0 File Offset: 0x0003A8E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982059, XrefRangeEnd = 982064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreateOO(IRandom random, float rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateOO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}

			// Token: 0x060008A5 RID: 2213 RVA: 0x0003C754 File Offset: 0x0003A954
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982064, XrefRangeEnd = 982069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreateOO(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateOO_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
				}
			}

			// Token: 0x060008A6 RID: 2214 RVA: 0x0003C7B4 File Offset: 0x0003A9B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982069, XrefRangeEnd = 982074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreateCO(IRandom random, float rangeMin, float rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateCO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}

			// Token: 0x060008A7 RID: 2215 RVA: 0x0003C838 File Offset: 0x0003AA38
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 982079, RefRangeEnd = 982092, XrefRangeStart = 982074, XrefRangeEnd = 982079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreateCO(IRandom random, float rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateCO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}

			// Token: 0x060008A8 RID: 2216 RVA: 0x0003C8AC File Offset: 0x0003AAAC
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 982097, RefRangeEnd = 982107, XrefRangeStart = 982092, XrefRangeEnd = 982097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreateCO(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateCO_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
				}
			}

			// Token: 0x060008A9 RID: 2217 RVA: 0x0003C90C File Offset: 0x0003AB0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982107, XrefRangeEnd = 982112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreateOC(IRandom random, float rangeMin, float rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateOC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}

			// Token: 0x060008AA RID: 2218 RVA: 0x0003C990 File Offset: 0x0003AB90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982112, XrefRangeEnd = 982117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreateOC(IRandom random, float rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateOC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}

			// Token: 0x060008AB RID: 2219 RVA: 0x0003CA04 File Offset: 0x0003AC04
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982117, XrefRangeEnd = 982122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreateOC(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateOC_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
				}
			}

			// Token: 0x060008AC RID: 2220 RVA: 0x0003CA64 File Offset: 0x0003AC64
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982122, XrefRangeEnd = 982127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreateCC(IRandom random, float rangeMin, float rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateCC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}

			// Token: 0x060008AD RID: 2221 RVA: 0x0003CAE8 File Offset: 0x0003ACE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982127, XrefRangeEnd = 982132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreateCC(IRandom random, float rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateCC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}

			// Token: 0x060008AE RID: 2222 RVA: 0x0003CB5C File Offset: 0x0003AD5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982132, XrefRangeEnd = 982137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreateCC(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateCC_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
				}
			}

			// Token: 0x060008AF RID: 2223 RVA: 0x0003CBBC File Offset: 0x0003ADBC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982137, XrefRangeEnd = 982142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreateSignedOO(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateSignedOO_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
				}
			}

			// Token: 0x060008B0 RID: 2224 RVA: 0x0003CC1C File Offset: 0x0003AE1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982142, XrefRangeEnd = 982147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreateSignedCO(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateSignedCO_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
				}
			}

			// Token: 0x060008B1 RID: 2225 RVA: 0x0003CC7C File Offset: 0x0003AE7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982147, XrefRangeEnd = 982152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreateSignedOC(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateSignedOC_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
				}
			}

			// Token: 0x060008B2 RID: 2226 RVA: 0x0003CCDC File Offset: 0x0003AEDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982152, XrefRangeEnd = 982157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreateSignedCC(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateSignedCC_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
				}
			}

			// Token: 0x060008B3 RID: 2227 RVA: 0x0003CD3C File Offset: 0x0003AF3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982157, XrefRangeEnd = 982162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreateC1O2(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateC1O2_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
				}
			}

			// Token: 0x060008B4 RID: 2228 RVA: 0x0003CD9C File Offset: 0x0003AF9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982162, XrefRangeEnd = 982167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreateC2O4(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateC2O4_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
				}
			}

			// Token: 0x060008B5 RID: 2229 RVA: 0x0003CDFC File Offset: 0x0003AFFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982167, XrefRangeEnd = 982172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreatePreciseOO(IRandom random, float rangeMin, float rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseOO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}

			// Token: 0x060008B6 RID: 2230 RVA: 0x0003CE80 File Offset: 0x0003B080
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982172, XrefRangeEnd = 982177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreatePreciseOO(IRandom random, float rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseOO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}

			// Token: 0x060008B7 RID: 2231 RVA: 0x0003CEF4 File Offset: 0x0003B0F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982177, XrefRangeEnd = 982182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreatePreciseOO(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseOO_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
				}
			}

			// Token: 0x060008B8 RID: 2232 RVA: 0x0003CF54 File Offset: 0x0003B154
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982182, XrefRangeEnd = 982187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreatePreciseCO(IRandom random, float rangeMin, float rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseCO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}

			// Token: 0x060008B9 RID: 2233 RVA: 0x0003CFD8 File Offset: 0x0003B1D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982187, XrefRangeEnd = 982192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreatePreciseCO(IRandom random, float rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseCO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}

			// Token: 0x060008BA RID: 2234 RVA: 0x0003D04C File Offset: 0x0003B24C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982192, XrefRangeEnd = 982197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreatePreciseCO(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseCO_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
				}
			}

			// Token: 0x060008BB RID: 2235 RVA: 0x0003D0AC File Offset: 0x0003B2AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982197, XrefRangeEnd = 982202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreatePreciseOC(IRandom random, float rangeMin, float rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseOC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}

			// Token: 0x060008BC RID: 2236 RVA: 0x0003D130 File Offset: 0x0003B330
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982202, XrefRangeEnd = 982207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreatePreciseOC(IRandom random, float rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseOC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}

			// Token: 0x060008BD RID: 2237 RVA: 0x0003D1A4 File Offset: 0x0003B3A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982207, XrefRangeEnd = 982212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreatePreciseOC(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseOC_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
				}
			}

			// Token: 0x060008BE RID: 2238 RVA: 0x0003D204 File Offset: 0x0003B404
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982212, XrefRangeEnd = 982217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreatePreciseCC(IRandom random, float rangeMin, float rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseCC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}

			// Token: 0x060008BF RID: 2239 RVA: 0x0003D288 File Offset: 0x0003B488
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982217, XrefRangeEnd = 982222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreatePreciseCC(IRandom random, float rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseCC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
			}

			// Token: 0x060008C0 RID: 2240 RVA: 0x0003D2FC File Offset: 0x0003B4FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982222, XrefRangeEnd = 982227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreatePreciseCC(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseCC_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
				}
			}

			// Token: 0x060008C1 RID: 2241 RVA: 0x0003D35C File Offset: 0x0003B55C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982227, XrefRangeEnd = 982232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreatePreciseSignedOO(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseSignedOO_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
				}
			}

			// Token: 0x060008C2 RID: 2242 RVA: 0x0003D3BC File Offset: 0x0003B5BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982232, XrefRangeEnd = 982237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreatePreciseSignedCO(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseSignedCO_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
				}
			}

			// Token: 0x060008C3 RID: 2243 RVA: 0x0003D41C File Offset: 0x0003B61C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982237, XrefRangeEnd = 982242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreatePreciseSignedOC(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseSignedOC_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
				}
			}

			// Token: 0x060008C4 RID: 2244 RVA: 0x0003D47C File Offset: 0x0003B67C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982242, XrefRangeEnd = 982247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<float> CreatePreciseSignedCC(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseSignedCC_Public_Static_IRangeGenerator_1_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
				}
			}

			// Token: 0x060008C5 RID: 2245 RVA: 0x0003D4DC File Offset: 0x0003B6DC
			// Note: this type is marked as 'beforefieldinit'.
			static FloatRangeGenerator()
			{
				Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, "FloatRangeGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateOO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664673);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateOO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664674);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateOO_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664675);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateCO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664676);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateCO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664677);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateCO_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664678);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateOC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664679);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateOC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664680);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateOC_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664681);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateCC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664682);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateCC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664683);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateCC_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664684);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateSignedOO_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664685);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateSignedCO_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664686);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateSignedOC_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664687);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateSignedCC_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664688);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateC1O2_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664689);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreateC2O4_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664690);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseOO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664691);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseOO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664692);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseOO_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664693);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseCO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664694);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseCO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664695);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseCO_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664696);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseOC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664697);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseOC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664698);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseOC_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664699);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseCC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664700);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseCC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664701);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseCC_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664702);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseSignedOO_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664703);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseSignedCO_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664704);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseSignedOC_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664705);
				RandomRangeGenerator.FloatRangeGenerator.NativeMethodInfoPtr_CreatePreciseSignedCC_Public_Static_IRangeGenerator_1_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, 100664706);
			}

			// Token: 0x060008C6 RID: 2246 RVA: 0x00002F24 File Offset: 0x00001124
			public FloatRangeGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040006BE RID: 1726
			private static readonly IntPtr NativeMethodInfoPtr_CreateOO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0;

			// Token: 0x040006BF RID: 1727
			private static readonly IntPtr NativeMethodInfoPtr_CreateOO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0;

			// Token: 0x040006C0 RID: 1728
			private static readonly IntPtr NativeMethodInfoPtr_CreateOO_Public_Static_IRangeGenerator_1_Single_IRandom_0;

			// Token: 0x040006C1 RID: 1729
			private static readonly IntPtr NativeMethodInfoPtr_CreateCO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0;

			// Token: 0x040006C2 RID: 1730
			private static readonly IntPtr NativeMethodInfoPtr_CreateCO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0;

			// Token: 0x040006C3 RID: 1731
			private static readonly IntPtr NativeMethodInfoPtr_CreateCO_Public_Static_IRangeGenerator_1_Single_IRandom_0;

			// Token: 0x040006C4 RID: 1732
			private static readonly IntPtr NativeMethodInfoPtr_CreateOC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0;

			// Token: 0x040006C5 RID: 1733
			private static readonly IntPtr NativeMethodInfoPtr_CreateOC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0;

			// Token: 0x040006C6 RID: 1734
			private static readonly IntPtr NativeMethodInfoPtr_CreateOC_Public_Static_IRangeGenerator_1_Single_IRandom_0;

			// Token: 0x040006C7 RID: 1735
			private static readonly IntPtr NativeMethodInfoPtr_CreateCC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0;

			// Token: 0x040006C8 RID: 1736
			private static readonly IntPtr NativeMethodInfoPtr_CreateCC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0;

			// Token: 0x040006C9 RID: 1737
			private static readonly IntPtr NativeMethodInfoPtr_CreateCC_Public_Static_IRangeGenerator_1_Single_IRandom_0;

			// Token: 0x040006CA RID: 1738
			private static readonly IntPtr NativeMethodInfoPtr_CreateSignedOO_Public_Static_IRangeGenerator_1_Single_IRandom_0;

			// Token: 0x040006CB RID: 1739
			private static readonly IntPtr NativeMethodInfoPtr_CreateSignedCO_Public_Static_IRangeGenerator_1_Single_IRandom_0;

			// Token: 0x040006CC RID: 1740
			private static readonly IntPtr NativeMethodInfoPtr_CreateSignedOC_Public_Static_IRangeGenerator_1_Single_IRandom_0;

			// Token: 0x040006CD RID: 1741
			private static readonly IntPtr NativeMethodInfoPtr_CreateSignedCC_Public_Static_IRangeGenerator_1_Single_IRandom_0;

			// Token: 0x040006CE RID: 1742
			private static readonly IntPtr NativeMethodInfoPtr_CreateC1O2_Public_Static_IRangeGenerator_1_Single_IRandom_0;

			// Token: 0x040006CF RID: 1743
			private static readonly IntPtr NativeMethodInfoPtr_CreateC2O4_Public_Static_IRangeGenerator_1_Single_IRandom_0;

			// Token: 0x040006D0 RID: 1744
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseOO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0;

			// Token: 0x040006D1 RID: 1745
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseOO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0;

			// Token: 0x040006D2 RID: 1746
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseOO_Public_Static_IRangeGenerator_1_Single_IRandom_0;

			// Token: 0x040006D3 RID: 1747
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseCO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0;

			// Token: 0x040006D4 RID: 1748
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseCO_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0;

			// Token: 0x040006D5 RID: 1749
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseCO_Public_Static_IRangeGenerator_1_Single_IRandom_0;

			// Token: 0x040006D6 RID: 1750
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseOC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0;

			// Token: 0x040006D7 RID: 1751
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseOC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0;

			// Token: 0x040006D8 RID: 1752
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseOC_Public_Static_IRangeGenerator_1_Single_IRandom_0;

			// Token: 0x040006D9 RID: 1753
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseCC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_Single_0;

			// Token: 0x040006DA RID: 1754
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseCC_Public_Static_IRangeGenerator_1_Single_IRandom_Single_0;

			// Token: 0x040006DB RID: 1755
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseCC_Public_Static_IRangeGenerator_1_Single_IRandom_0;

			// Token: 0x040006DC RID: 1756
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseSignedOO_Public_Static_IRangeGenerator_1_Single_IRandom_0;

			// Token: 0x040006DD RID: 1757
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseSignedCO_Public_Static_IRangeGenerator_1_Single_IRandom_0;

			// Token: 0x040006DE RID: 1758
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseSignedOC_Public_Static_IRangeGenerator_1_Single_IRandom_0;

			// Token: 0x040006DF RID: 1759
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseSignedCC_Public_Static_IRangeGenerator_1_Single_IRandom_0;

			// Token: 0x02000189 RID: 393
			public class UnitOOGenerator : Object
			{
				// Token: 0x060008C7 RID: 2247 RVA: 0x0003D7B0 File Offset: 0x0003B9B0
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe UnitOOGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitOOGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.UnitOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060008C8 RID: 2248 RVA: 0x0003D814 File Offset: 0x0003BA14
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981959, XrefRangeEnd = 981962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.UnitOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060008C9 RID: 2249 RVA: 0x0003D864 File Offset: 0x0003BA64
				// Note: this type is marked as 'beforefieldinit'.
				static UnitOOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitOOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "UnitOOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitOOGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.UnitOOGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitOOGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.FloatRangeGenerator.UnitOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitOOGenerator>.NativeClassPtr, 100664707);
					RandomRangeGenerator.FloatRangeGenerator.UnitOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitOOGenerator>.NativeClassPtr, 100664708);
				}

				// Token: 0x060008CA RID: 2250 RVA: 0x00002F24 File Offset: 0x00001124
				public UnitOOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000095 RID: 149
				// (get) Token: 0x060008CB RID: 2251 RVA: 0x0003D8CC File Offset: 0x0003BACC
				// (set) Token: 0x060008CC RID: 2252 RVA: 0x0003D900 File Offset: 0x0003BB00
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.UnitOOGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.UnitOOGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040006E0 RID: 1760
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x040006E1 RID: 1761
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x040006E2 RID: 1762
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x0200018A RID: 394
			public class UnitCOGenerator : Object
			{
				// Token: 0x060008CD RID: 2253 RVA: 0x0003D928 File Offset: 0x0003BB28
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe UnitCOGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitCOGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.UnitCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060008CE RID: 2254 RVA: 0x0003D98C File Offset: 0x0003BB8C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981962, XrefRangeEnd = 981965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.UnitCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060008CF RID: 2255 RVA: 0x0003D9DC File Offset: 0x0003BBDC
				// Note: this type is marked as 'beforefieldinit'.
				static UnitCOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitCOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "UnitCOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitCOGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.UnitCOGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitCOGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.FloatRangeGenerator.UnitCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitCOGenerator>.NativeClassPtr, 100664709);
					RandomRangeGenerator.FloatRangeGenerator.UnitCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitCOGenerator>.NativeClassPtr, 100664710);
				}

				// Token: 0x060008D0 RID: 2256 RVA: 0x00002F24 File Offset: 0x00001124
				public UnitCOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000096 RID: 150
				// (get) Token: 0x060008D1 RID: 2257 RVA: 0x0003DA44 File Offset: 0x0003BC44
				// (set) Token: 0x060008D2 RID: 2258 RVA: 0x0003DA78 File Offset: 0x0003BC78
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.UnitCOGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.UnitCOGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040006E3 RID: 1763
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x040006E4 RID: 1764
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x040006E5 RID: 1765
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x0200018B RID: 395
			public class UnitOCGenerator : Object
			{
				// Token: 0x060008D3 RID: 2259 RVA: 0x0003DAA0 File Offset: 0x0003BCA0
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe UnitOCGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitOCGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.UnitOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060008D4 RID: 2260 RVA: 0x0003DB04 File Offset: 0x0003BD04
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981965, XrefRangeEnd = 981968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.UnitOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060008D5 RID: 2261 RVA: 0x0003DB54 File Offset: 0x0003BD54
				// Note: this type is marked as 'beforefieldinit'.
				static UnitOCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitOCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "UnitOCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitOCGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.UnitOCGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitOCGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.FloatRangeGenerator.UnitOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitOCGenerator>.NativeClassPtr, 100664711);
					RandomRangeGenerator.FloatRangeGenerator.UnitOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitOCGenerator>.NativeClassPtr, 100664712);
				}

				// Token: 0x060008D6 RID: 2262 RVA: 0x00002F24 File Offset: 0x00001124
				public UnitOCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000097 RID: 151
				// (get) Token: 0x060008D7 RID: 2263 RVA: 0x0003DBBC File Offset: 0x0003BDBC
				// (set) Token: 0x060008D8 RID: 2264 RVA: 0x0003DBF0 File Offset: 0x0003BDF0
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.UnitOCGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.UnitOCGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040006E6 RID: 1766
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x040006E7 RID: 1767
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x040006E8 RID: 1768
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x0200018C RID: 396
			public class UnitCCGenerator : Object
			{
				// Token: 0x060008D9 RID: 2265 RVA: 0x0003DC18 File Offset: 0x0003BE18
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe UnitCCGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitCCGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.UnitCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060008DA RID: 2266 RVA: 0x0003DC7C File Offset: 0x0003BE7C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981968, XrefRangeEnd = 981972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.UnitCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060008DB RID: 2267 RVA: 0x0003DCCC File Offset: 0x0003BECC
				// Note: this type is marked as 'beforefieldinit'.
				static UnitCCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitCCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "UnitCCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitCCGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.UnitCCGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitCCGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.FloatRangeGenerator.UnitCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitCCGenerator>.NativeClassPtr, 100664713);
					RandomRangeGenerator.FloatRangeGenerator.UnitCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitCCGenerator>.NativeClassPtr, 100664714);
				}

				// Token: 0x060008DC RID: 2268 RVA: 0x00002F24 File Offset: 0x00001124
				public UnitCCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000098 RID: 152
				// (get) Token: 0x060008DD RID: 2269 RVA: 0x0003DD34 File Offset: 0x0003BF34
				// (set) Token: 0x060008DE RID: 2270 RVA: 0x0003DD68 File Offset: 0x0003BF68
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.UnitCCGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.UnitCCGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040006E9 RID: 1769
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x040006EA RID: 1770
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x040006EB RID: 1771
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x0200018D RID: 397
			public class SignedOOGenerator : Object
			{
				// Token: 0x060008DF RID: 2271 RVA: 0x0003DD90 File Offset: 0x0003BF90
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe SignedOOGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedOOGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.SignedOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060008E0 RID: 2272 RVA: 0x0003DDF4 File Offset: 0x0003BFF4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981972, XrefRangeEnd = 981975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.SignedOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060008E1 RID: 2273 RVA: 0x0003DE44 File Offset: 0x0003C044
				// Note: this type is marked as 'beforefieldinit'.
				static SignedOOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedOOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "SignedOOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedOOGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.SignedOOGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedOOGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.FloatRangeGenerator.SignedOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedOOGenerator>.NativeClassPtr, 100664715);
					RandomRangeGenerator.FloatRangeGenerator.SignedOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedOOGenerator>.NativeClassPtr, 100664716);
				}

				// Token: 0x060008E2 RID: 2274 RVA: 0x00002F24 File Offset: 0x00001124
				public SignedOOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000099 RID: 153
				// (get) Token: 0x060008E3 RID: 2275 RVA: 0x0003DEAC File Offset: 0x0003C0AC
				// (set) Token: 0x060008E4 RID: 2276 RVA: 0x0003DEE0 File Offset: 0x0003C0E0
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.SignedOOGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.SignedOOGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040006EC RID: 1772
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x040006ED RID: 1773
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x040006EE RID: 1774
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x0200018E RID: 398
			public class SignedCOGenerator : Object
			{
				// Token: 0x060008E5 RID: 2277 RVA: 0x0003DF08 File Offset: 0x0003C108
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe SignedCOGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedCOGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.SignedCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060008E6 RID: 2278 RVA: 0x0003DF6C File Offset: 0x0003C16C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981975, XrefRangeEnd = 981978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.SignedCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060008E7 RID: 2279 RVA: 0x0003DFBC File Offset: 0x0003C1BC
				// Note: this type is marked as 'beforefieldinit'.
				static SignedCOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedCOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "SignedCOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedCOGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.SignedCOGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedCOGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.FloatRangeGenerator.SignedCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedCOGenerator>.NativeClassPtr, 100664717);
					RandomRangeGenerator.FloatRangeGenerator.SignedCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedCOGenerator>.NativeClassPtr, 100664718);
				}

				// Token: 0x060008E8 RID: 2280 RVA: 0x00002F24 File Offset: 0x00001124
				public SignedCOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700009A RID: 154
				// (get) Token: 0x060008E9 RID: 2281 RVA: 0x0003E024 File Offset: 0x0003C224
				// (set) Token: 0x060008EA RID: 2282 RVA: 0x0003E058 File Offset: 0x0003C258
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.SignedCOGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.SignedCOGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040006EF RID: 1775
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x040006F0 RID: 1776
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x040006F1 RID: 1777
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x0200018F RID: 399
			public class SignedOCGenerator : Object
			{
				// Token: 0x060008EB RID: 2283 RVA: 0x0003E080 File Offset: 0x0003C280
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe SignedOCGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedOCGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.SignedOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060008EC RID: 2284 RVA: 0x0003E0E4 File Offset: 0x0003C2E4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981978, XrefRangeEnd = 981981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.SignedOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060008ED RID: 2285 RVA: 0x0003E134 File Offset: 0x0003C334
				// Note: this type is marked as 'beforefieldinit'.
				static SignedOCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedOCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "SignedOCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedOCGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.SignedOCGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedOCGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.FloatRangeGenerator.SignedOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedOCGenerator>.NativeClassPtr, 100664719);
					RandomRangeGenerator.FloatRangeGenerator.SignedOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedOCGenerator>.NativeClassPtr, 100664720);
				}

				// Token: 0x060008EE RID: 2286 RVA: 0x00002F24 File Offset: 0x00001124
				public SignedOCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700009B RID: 155
				// (get) Token: 0x060008EF RID: 2287 RVA: 0x0003E19C File Offset: 0x0003C39C
				// (set) Token: 0x060008F0 RID: 2288 RVA: 0x0003E1D0 File Offset: 0x0003C3D0
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.SignedOCGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.SignedOCGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040006F2 RID: 1778
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x040006F3 RID: 1779
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x040006F4 RID: 1780
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x02000190 RID: 400
			public class SignedCCGenerator : Object
			{
				// Token: 0x060008F1 RID: 2289 RVA: 0x0003E1F8 File Offset: 0x0003C3F8
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe SignedCCGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedCCGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.SignedCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060008F2 RID: 2290 RVA: 0x0003E25C File Offset: 0x0003C45C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981981, XrefRangeEnd = 981985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.SignedCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060008F3 RID: 2291 RVA: 0x0003E2AC File Offset: 0x0003C4AC
				// Note: this type is marked as 'beforefieldinit'.
				static SignedCCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedCCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "SignedCCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedCCGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.SignedCCGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedCCGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.FloatRangeGenerator.SignedCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedCCGenerator>.NativeClassPtr, 100664721);
					RandomRangeGenerator.FloatRangeGenerator.SignedCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.SignedCCGenerator>.NativeClassPtr, 100664722);
				}

				// Token: 0x060008F4 RID: 2292 RVA: 0x00002F24 File Offset: 0x00001124
				public SignedCCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700009C RID: 156
				// (get) Token: 0x060008F5 RID: 2293 RVA: 0x0003E314 File Offset: 0x0003C514
				// (set) Token: 0x060008F6 RID: 2294 RVA: 0x0003E348 File Offset: 0x0003C548
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.SignedCCGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.SignedCCGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040006F5 RID: 1781
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x040006F6 RID: 1782
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x040006F7 RID: 1783
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x02000191 RID: 401
			public class UnitC1O2Generator : Object
			{
				// Token: 0x060008F7 RID: 2295 RVA: 0x0003E370 File Offset: 0x0003C570
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe UnitC1O2Generator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitC1O2Generator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.UnitC1O2Generator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060008F8 RID: 2296 RVA: 0x0003E3D4 File Offset: 0x0003C5D4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981985, XrefRangeEnd = 981988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.UnitC1O2Generator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060008F9 RID: 2297 RVA: 0x0003E424 File Offset: 0x0003C624
				// Note: this type is marked as 'beforefieldinit'.
				static UnitC1O2Generator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitC1O2Generator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "UnitC1O2Generator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitC1O2Generator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.UnitC1O2Generator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitC1O2Generator>.NativeClassPtr, "_random");
					RandomRangeGenerator.FloatRangeGenerator.UnitC1O2Generator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitC1O2Generator>.NativeClassPtr, 100664723);
					RandomRangeGenerator.FloatRangeGenerator.UnitC1O2Generator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitC1O2Generator>.NativeClassPtr, 100664724);
				}

				// Token: 0x060008FA RID: 2298 RVA: 0x00002F24 File Offset: 0x00001124
				public UnitC1O2Generator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700009D RID: 157
				// (get) Token: 0x060008FB RID: 2299 RVA: 0x0003E48C File Offset: 0x0003C68C
				// (set) Token: 0x060008FC RID: 2300 RVA: 0x0003E4C0 File Offset: 0x0003C6C0
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.UnitC1O2Generator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.UnitC1O2Generator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040006F8 RID: 1784
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x040006F9 RID: 1785
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x040006FA RID: 1786
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x02000192 RID: 402
			public class UnitC2O4Generator : Object
			{
				// Token: 0x060008FD RID: 2301 RVA: 0x0003E4E8 File Offset: 0x0003C6E8
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe UnitC2O4Generator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitC2O4Generator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.UnitC2O4Generator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060008FE RID: 2302 RVA: 0x0003E54C File Offset: 0x0003C74C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981988, XrefRangeEnd = 981991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.UnitC2O4Generator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060008FF RID: 2303 RVA: 0x0003E59C File Offset: 0x0003C79C
				// Note: this type is marked as 'beforefieldinit'.
				static UnitC2O4Generator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitC2O4Generator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "UnitC2O4Generator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitC2O4Generator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.UnitC2O4Generator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitC2O4Generator>.NativeClassPtr, "_random");
					RandomRangeGenerator.FloatRangeGenerator.UnitC2O4Generator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitC2O4Generator>.NativeClassPtr, 100664725);
					RandomRangeGenerator.FloatRangeGenerator.UnitC2O4Generator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.UnitC2O4Generator>.NativeClassPtr, 100664726);
				}

				// Token: 0x06000900 RID: 2304 RVA: 0x00002F24 File Offset: 0x00001124
				public UnitC2O4Generator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700009E RID: 158
				// (get) Token: 0x06000901 RID: 2305 RVA: 0x0003E604 File Offset: 0x0003C804
				// (set) Token: 0x06000902 RID: 2306 RVA: 0x0003E638 File Offset: 0x0003C838
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.UnitC2O4Generator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.UnitC2O4Generator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040006FB RID: 1787
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x040006FC RID: 1788
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x040006FD RID: 1789
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x02000193 RID: 403
			public class PreciseUnitOOGenerator : Object
			{
				// Token: 0x06000903 RID: 2307 RVA: 0x0003E660 File Offset: 0x0003C860
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseUnitOOGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOOGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000904 RID: 2308 RVA: 0x0003E6C4 File Offset: 0x0003C8C4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981991, XrefRangeEnd = 981992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000905 RID: 2309 RVA: 0x0003E714 File Offset: 0x0003C914
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseUnitOOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "PreciseUnitOOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOOGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOOGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOOGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOOGenerator>.NativeClassPtr, 100664727);
					RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOOGenerator>.NativeClassPtr, 100664728);
				}

				// Token: 0x06000906 RID: 2310 RVA: 0x00002F24 File Offset: 0x00001124
				public PreciseUnitOOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700009F RID: 159
				// (get) Token: 0x06000907 RID: 2311 RVA: 0x0003E77C File Offset: 0x0003C97C
				// (set) Token: 0x06000908 RID: 2312 RVA: 0x0003E7B0 File Offset: 0x0003C9B0
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOOGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOOGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040006FE RID: 1790
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x040006FF RID: 1791
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x04000700 RID: 1792
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x02000194 RID: 404
			public class PreciseUnitCOGenerator : Object
			{
				// Token: 0x06000909 RID: 2313 RVA: 0x0003E7D8 File Offset: 0x0003C9D8
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseUnitCOGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCOGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x0600090A RID: 2314 RVA: 0x0003E83C File Offset: 0x0003CA3C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981992, XrefRangeEnd = 981993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600090B RID: 2315 RVA: 0x0003E88C File Offset: 0x0003CA8C
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseUnitCOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "PreciseUnitCOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCOGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCOGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCOGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCOGenerator>.NativeClassPtr, 100664729);
					RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCOGenerator>.NativeClassPtr, 100664730);
				}

				// Token: 0x0600090C RID: 2316 RVA: 0x00002F24 File Offset: 0x00001124
				public PreciseUnitCOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000A0 RID: 160
				// (get) Token: 0x0600090D RID: 2317 RVA: 0x0003E8F4 File Offset: 0x0003CAF4
				// (set) Token: 0x0600090E RID: 2318 RVA: 0x0003E928 File Offset: 0x0003CB28
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCOGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCOGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000701 RID: 1793
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x04000702 RID: 1794
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x04000703 RID: 1795
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x02000195 RID: 405
			public class PreciseUnitOCGenerator : Object
			{
				// Token: 0x0600090F RID: 2319 RVA: 0x0003E950 File Offset: 0x0003CB50
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseUnitOCGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOCGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000910 RID: 2320 RVA: 0x0003E9B4 File Offset: 0x0003CBB4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981993, XrefRangeEnd = 981996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000911 RID: 2321 RVA: 0x0003EA04 File Offset: 0x0003CC04
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseUnitOCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "PreciseUnitOCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOCGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOCGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOCGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOCGenerator>.NativeClassPtr, 100664731);
					RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOCGenerator>.NativeClassPtr, 100664732);
				}

				// Token: 0x06000912 RID: 2322 RVA: 0x00002F24 File Offset: 0x00001124
				public PreciseUnitOCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000A1 RID: 161
				// (get) Token: 0x06000913 RID: 2323 RVA: 0x0003EA6C File Offset: 0x0003CC6C
				// (set) Token: 0x06000914 RID: 2324 RVA: 0x0003EAA0 File Offset: 0x0003CCA0
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOCGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseUnitOCGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000704 RID: 1796
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x04000705 RID: 1797
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x04000706 RID: 1798
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x02000196 RID: 406
			public class PreciseUnitCCGenerator : Object
			{
				// Token: 0x06000915 RID: 2325 RVA: 0x0003EAC8 File Offset: 0x0003CCC8
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseUnitCCGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCCGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000916 RID: 2326 RVA: 0x0003EB2C File Offset: 0x0003CD2C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981996, XrefRangeEnd = 981997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000917 RID: 2327 RVA: 0x0003EB7C File Offset: 0x0003CD7C
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseUnitCCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "PreciseUnitCCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCCGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCCGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCCGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCCGenerator>.NativeClassPtr, 100664733);
					RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCCGenerator>.NativeClassPtr, 100664734);
				}

				// Token: 0x06000918 RID: 2328 RVA: 0x00002F24 File Offset: 0x00001124
				public PreciseUnitCCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000A2 RID: 162
				// (get) Token: 0x06000919 RID: 2329 RVA: 0x0003EBE4 File Offset: 0x0003CDE4
				// (set) Token: 0x0600091A RID: 2330 RVA: 0x0003EC18 File Offset: 0x0003CE18
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCCGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseUnitCCGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000707 RID: 1799
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x04000708 RID: 1800
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x04000709 RID: 1801
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x02000197 RID: 407
			public class PreciseSignedOOGenerator : Object
			{
				// Token: 0x0600091B RID: 2331 RVA: 0x0003EC40 File Offset: 0x0003CE40
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseSignedOOGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOOGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x0600091C RID: 2332 RVA: 0x0003ECA4 File Offset: 0x0003CEA4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 981997, XrefRangeEnd = 982000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600091D RID: 2333 RVA: 0x0003ECF4 File Offset: 0x0003CEF4
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseSignedOOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "PreciseSignedOOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOOGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOOGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOOGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOOGenerator>.NativeClassPtr, 100664735);
					RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOOGenerator>.NativeClassPtr, 100664736);
				}

				// Token: 0x0600091E RID: 2334 RVA: 0x00002F24 File Offset: 0x00001124
				public PreciseSignedOOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000A3 RID: 163
				// (get) Token: 0x0600091F RID: 2335 RVA: 0x0003ED5C File Offset: 0x0003CF5C
				// (set) Token: 0x06000920 RID: 2336 RVA: 0x0003ED90 File Offset: 0x0003CF90
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOOGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOOGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400070A RID: 1802
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x0400070B RID: 1803
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x0400070C RID: 1804
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x02000198 RID: 408
			public class PreciseSignedCOGenerator : Object
			{
				// Token: 0x06000921 RID: 2337 RVA: 0x0003EDB8 File Offset: 0x0003CFB8
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseSignedCOGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCOGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000922 RID: 2338 RVA: 0x0003EE1C File Offset: 0x0003D01C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982000, XrefRangeEnd = 982003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000923 RID: 2339 RVA: 0x0003EE6C File Offset: 0x0003D06C
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseSignedCOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "PreciseSignedCOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCOGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCOGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCOGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCOGenerator>.NativeClassPtr, 100664737);
					RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCOGenerator>.NativeClassPtr, 100664738);
				}

				// Token: 0x06000924 RID: 2340 RVA: 0x00002F24 File Offset: 0x00001124
				public PreciseSignedCOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000A4 RID: 164
				// (get) Token: 0x06000925 RID: 2341 RVA: 0x0003EED4 File Offset: 0x0003D0D4
				// (set) Token: 0x06000926 RID: 2342 RVA: 0x0003EF08 File Offset: 0x0003D108
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCOGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCOGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400070D RID: 1805
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x0400070E RID: 1806
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x0400070F RID: 1807
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x02000199 RID: 409
			public class PreciseSignedOCGenerator : Object
			{
				// Token: 0x06000927 RID: 2343 RVA: 0x0003EF30 File Offset: 0x0003D130
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseSignedOCGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOCGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000928 RID: 2344 RVA: 0x0003EF94 File Offset: 0x0003D194
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982003, XrefRangeEnd = 982006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000929 RID: 2345 RVA: 0x0003EFE4 File Offset: 0x0003D1E4
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseSignedOCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "PreciseSignedOCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOCGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOCGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOCGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOCGenerator>.NativeClassPtr, 100664739);
					RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOCGenerator>.NativeClassPtr, 100664740);
				}

				// Token: 0x0600092A RID: 2346 RVA: 0x00002F24 File Offset: 0x00001124
				public PreciseSignedOCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000A5 RID: 165
				// (get) Token: 0x0600092B RID: 2347 RVA: 0x0003F04C File Offset: 0x0003D24C
				// (set) Token: 0x0600092C RID: 2348 RVA: 0x0003F080 File Offset: 0x0003D280
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOCGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseSignedOCGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000710 RID: 1808
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x04000711 RID: 1809
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x04000712 RID: 1810
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x0200019A RID: 410
			public class PreciseSignedCCGenerator : Object
			{
				// Token: 0x0600092D RID: 2349 RVA: 0x0003F0A8 File Offset: 0x0003D2A8
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseSignedCCGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCCGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x0600092E RID: 2350 RVA: 0x0003F10C File Offset: 0x0003D30C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982006, XrefRangeEnd = 982011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600092F RID: 2351 RVA: 0x0003F15C File Offset: 0x0003D35C
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseSignedCCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "PreciseSignedCCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCCGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCCGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCCGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCCGenerator>.NativeClassPtr, 100664741);
					RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCCGenerator>.NativeClassPtr, 100664742);
				}

				// Token: 0x06000930 RID: 2352 RVA: 0x00002F24 File Offset: 0x00001124
				public PreciseSignedCCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000A6 RID: 166
				// (get) Token: 0x06000931 RID: 2353 RVA: 0x0003F1C4 File Offset: 0x0003D3C4
				// (set) Token: 0x06000932 RID: 2354 RVA: 0x0003F1F8 File Offset: 0x0003D3F8
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCCGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseSignedCCGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000713 RID: 1811
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x04000714 RID: 1812
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x04000715 RID: 1813
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x0200019B RID: 411
			public class RangeGeneratorBase : Object
			{
				// Token: 0x06000933 RID: 2355 RVA: 0x0003F220 File Offset: 0x0003D420
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe RangeGeneratorBase(IRandom random, float rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase.NativeMethodInfoPtr__ctor_Protected_Void_IRandom_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000934 RID: 2356 RVA: 0x0003F298 File Offset: 0x0003D498
				// Note: this type is marked as 'beforefieldinit'.
				static RangeGeneratorBase()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "RangeGeneratorBase");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase>.NativeClassPtr, "_random");
					RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase.NativeFieldInfoPtr__rangeMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase>.NativeClassPtr, "_rangeMax");
					RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase.NativeMethodInfoPtr__ctor_Protected_Void_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase>.NativeClassPtr, 100664743);
				}

				// Token: 0x06000935 RID: 2357 RVA: 0x00002F24 File Offset: 0x00001124
				public RangeGeneratorBase(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000A7 RID: 167
				// (get) Token: 0x06000936 RID: 2358 RVA: 0x0003F300 File Offset: 0x0003D500
				// (set) Token: 0x06000937 RID: 2359 RVA: 0x0003F334 File Offset: 0x0003D534
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170000A8 RID: 168
				// (get) Token: 0x06000938 RID: 2360 RVA: 0x0003F35C File Offset: 0x0003D55C
				// (set) Token: 0x06000939 RID: 2361 RVA: 0x0003F384 File Offset: 0x0003D584
				public unsafe float _rangeMax
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase.NativeFieldInfoPtr__rangeMax);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase.NativeFieldInfoPtr__rangeMax)) = value;
					}
				}

				// Token: 0x04000716 RID: 1814
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x04000717 RID: 1815
				private static readonly IntPtr NativeFieldInfoPtr__rangeMax;

				// Token: 0x04000718 RID: 1816
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_IRandom_Single_0;
			}

			// Token: 0x0200019C RID: 412
			public class RangeOOGenerator : RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x0600093A RID: 2362 RVA: 0x0003F3A8 File Offset: 0x0003D5A8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982011, XrefRangeEnd = 982013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe RangeOOGenerator(IRandom random, float rangeMin, float rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeOOGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.RangeOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600093B RID: 2363 RVA: 0x0003F430 File Offset: 0x0003D630
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982013, XrefRangeEnd = 982016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.RangeOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600093C RID: 2364 RVA: 0x0003F480 File Offset: 0x0003D680
				// Note: this type is marked as 'beforefieldinit'.
				static RangeOOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeOOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "RangeOOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeOOGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.RangeOOGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeOOGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.FloatRangeGenerator.RangeOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeOOGenerator>.NativeClassPtr, 100664744);
					RandomRangeGenerator.FloatRangeGenerator.RangeOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeOOGenerator>.NativeClassPtr, 100664745);
				}

				// Token: 0x0600093D RID: 2365 RVA: 0x0003F4E7 File Offset: 0x0003D6E7
				public RangeOOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000A9 RID: 169
				// (get) Token: 0x0600093E RID: 2366 RVA: 0x0003F4F0 File Offset: 0x0003D6F0
				// (set) Token: 0x0600093F RID: 2367 RVA: 0x0003F518 File Offset: 0x0003D718
				public unsafe float _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.RangeOOGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.RangeOOGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x04000719 RID: 1817
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x0400071A RID: 1818
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0;

				// Token: 0x0400071B RID: 1819
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x0200019D RID: 413
			public class RangeZOOGenerator : RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000940 RID: 2368 RVA: 0x0003F53C File Offset: 0x0003D73C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe RangeZOOGenerator(IRandom random, float rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeZOOGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.RangeZOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000941 RID: 2369 RVA: 0x0003F5B4 File Offset: 0x0003D7B4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982016, XrefRangeEnd = 982019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.RangeZOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000942 RID: 2370 RVA: 0x0003F604 File Offset: 0x0003D804
				// Note: this type is marked as 'beforefieldinit'.
				static RangeZOOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeZOOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "RangeZOOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeZOOGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.RangeZOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeZOOGenerator>.NativeClassPtr, 100664746);
					RandomRangeGenerator.FloatRangeGenerator.RangeZOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeZOOGenerator>.NativeClassPtr, 100664747);
				}

				// Token: 0x06000943 RID: 2371 RVA: 0x0003F4E7 File Offset: 0x0003D6E7
				public RangeZOOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0400071C RID: 1820
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0;

				// Token: 0x0400071D RID: 1821
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x0200019E RID: 414
			public class RangeCOGenerator : RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000944 RID: 2372 RVA: 0x0003F658 File Offset: 0x0003D858
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe RangeCOGenerator(IRandom random, float rangeMin, float rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeCOGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.RangeCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000945 RID: 2373 RVA: 0x0003F6E0 File Offset: 0x0003D8E0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982019, XrefRangeEnd = 982022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.RangeCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000946 RID: 2374 RVA: 0x0003F730 File Offset: 0x0003D930
				// Note: this type is marked as 'beforefieldinit'.
				static RangeCOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeCOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "RangeCOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeCOGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.RangeCOGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeCOGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.FloatRangeGenerator.RangeCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeCOGenerator>.NativeClassPtr, 100664748);
					RandomRangeGenerator.FloatRangeGenerator.RangeCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeCOGenerator>.NativeClassPtr, 100664749);
				}

				// Token: 0x06000947 RID: 2375 RVA: 0x0003F4E7 File Offset: 0x0003D6E7
				public RangeCOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000AA RID: 170
				// (get) Token: 0x06000948 RID: 2376 RVA: 0x0003F798 File Offset: 0x0003D998
				// (set) Token: 0x06000949 RID: 2377 RVA: 0x0003F7C0 File Offset: 0x0003D9C0
				public unsafe float _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.RangeCOGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.RangeCOGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x0400071E RID: 1822
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x0400071F RID: 1823
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0;

				// Token: 0x04000720 RID: 1824
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x0200019F RID: 415
			public class RangeZCOGenerator : RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x0600094A RID: 2378 RVA: 0x0003F7E4 File Offset: 0x0003D9E4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe RangeZCOGenerator(IRandom random, float rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeZCOGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.RangeZCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600094B RID: 2379 RVA: 0x0003F85C File Offset: 0x0003DA5C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982022, XrefRangeEnd = 982025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.RangeZCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600094C RID: 2380 RVA: 0x0003F8AC File Offset: 0x0003DAAC
				// Note: this type is marked as 'beforefieldinit'.
				static RangeZCOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeZCOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "RangeZCOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeZCOGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.RangeZCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeZCOGenerator>.NativeClassPtr, 100664750);
					RandomRangeGenerator.FloatRangeGenerator.RangeZCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeZCOGenerator>.NativeClassPtr, 100664751);
				}

				// Token: 0x0600094D RID: 2381 RVA: 0x0003F4E7 File Offset: 0x0003D6E7
				public RangeZCOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000721 RID: 1825
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0;

				// Token: 0x04000722 RID: 1826
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x020001A0 RID: 416
			public class RangeOCGenerator : RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x0600094E RID: 2382 RVA: 0x0003F900 File Offset: 0x0003DB00
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe RangeOCGenerator(IRandom random, float rangeMin, float rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeOCGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.RangeOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600094F RID: 2383 RVA: 0x0003F988 File Offset: 0x0003DB88
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982025, XrefRangeEnd = 982028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.RangeOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000950 RID: 2384 RVA: 0x0003F9D8 File Offset: 0x0003DBD8
				// Note: this type is marked as 'beforefieldinit'.
				static RangeOCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeOCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "RangeOCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeOCGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.RangeOCGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeOCGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.FloatRangeGenerator.RangeOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeOCGenerator>.NativeClassPtr, 100664752);
					RandomRangeGenerator.FloatRangeGenerator.RangeOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeOCGenerator>.NativeClassPtr, 100664753);
				}

				// Token: 0x06000951 RID: 2385 RVA: 0x0003F4E7 File Offset: 0x0003D6E7
				public RangeOCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000AB RID: 171
				// (get) Token: 0x06000952 RID: 2386 RVA: 0x0003FA40 File Offset: 0x0003DC40
				// (set) Token: 0x06000953 RID: 2387 RVA: 0x0003FA68 File Offset: 0x0003DC68
				public unsafe float _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.RangeOCGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.RangeOCGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x04000723 RID: 1827
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x04000724 RID: 1828
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0;

				// Token: 0x04000725 RID: 1829
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x020001A1 RID: 417
			public class RangeZOCGenerator : RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000954 RID: 2388 RVA: 0x0003FA8C File Offset: 0x0003DC8C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe RangeZOCGenerator(IRandom random, float rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeZOCGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.RangeZOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000955 RID: 2389 RVA: 0x0003FB04 File Offset: 0x0003DD04
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982028, XrefRangeEnd = 982031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.RangeZOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000956 RID: 2390 RVA: 0x0003FB54 File Offset: 0x0003DD54
				// Note: this type is marked as 'beforefieldinit'.
				static RangeZOCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeZOCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "RangeZOCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeZOCGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.RangeZOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeZOCGenerator>.NativeClassPtr, 100664754);
					RandomRangeGenerator.FloatRangeGenerator.RangeZOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeZOCGenerator>.NativeClassPtr, 100664755);
				}

				// Token: 0x06000957 RID: 2391 RVA: 0x0003F4E7 File Offset: 0x0003D6E7
				public RangeZOCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000726 RID: 1830
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0;

				// Token: 0x04000727 RID: 1831
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x020001A2 RID: 418
			public class RangeCCGenerator : RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000958 RID: 2392 RVA: 0x0003FBA8 File Offset: 0x0003DDA8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe RangeCCGenerator(IRandom random, float rangeMin, float rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeCCGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.RangeCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000959 RID: 2393 RVA: 0x0003FC30 File Offset: 0x0003DE30
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982031, XrefRangeEnd = 982036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.RangeCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600095A RID: 2394 RVA: 0x0003FC80 File Offset: 0x0003DE80
				// Note: this type is marked as 'beforefieldinit'.
				static RangeCCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeCCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "RangeCCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeCCGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.RangeCCGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeCCGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.FloatRangeGenerator.RangeCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeCCGenerator>.NativeClassPtr, 100664756);
					RandomRangeGenerator.FloatRangeGenerator.RangeCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeCCGenerator>.NativeClassPtr, 100664757);
				}

				// Token: 0x0600095B RID: 2395 RVA: 0x0003F4E7 File Offset: 0x0003D6E7
				public RangeCCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000AC RID: 172
				// (get) Token: 0x0600095C RID: 2396 RVA: 0x0003FCE8 File Offset: 0x0003DEE8
				// (set) Token: 0x0600095D RID: 2397 RVA: 0x0003FD10 File Offset: 0x0003DF10
				public unsafe float _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.RangeCCGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.RangeCCGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x04000728 RID: 1832
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x04000729 RID: 1833
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0;

				// Token: 0x0400072A RID: 1834
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x020001A3 RID: 419
			public class RangeZCCGenerator : RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x0600095E RID: 2398 RVA: 0x0003FD34 File Offset: 0x0003DF34
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe RangeZCCGenerator(IRandom random, float rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeZCCGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.RangeZCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600095F RID: 2399 RVA: 0x0003FDAC File Offset: 0x0003DFAC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982036, XrefRangeEnd = 982041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.RangeZCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000960 RID: 2400 RVA: 0x0003FDFC File Offset: 0x0003DFFC
				// Note: this type is marked as 'beforefieldinit'.
				static RangeZCCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeZCCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "RangeZCCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeZCCGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.RangeZCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeZCCGenerator>.NativeClassPtr, 100664758);
					RandomRangeGenerator.FloatRangeGenerator.RangeZCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.RangeZCCGenerator>.NativeClassPtr, 100664759);
				}

				// Token: 0x06000961 RID: 2401 RVA: 0x0003F4E7 File Offset: 0x0003D6E7
				public RangeZCCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0400072B RID: 1835
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0;

				// Token: 0x0400072C RID: 1836
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x020001A4 RID: 420
			public class PreciseRangeOOGenerator : RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000962 RID: 2402 RVA: 0x0003FE50 File Offset: 0x0003E050
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseRangeOOGenerator(IRandom random, float rangeMin, float rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOOGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000963 RID: 2403 RVA: 0x0003FED8 File Offset: 0x0003E0D8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982041, XrefRangeEnd = 982042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000964 RID: 2404 RVA: 0x0003FF28 File Offset: 0x0003E128
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseRangeOOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "PreciseRangeOOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOOGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOOGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOOGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOOGenerator>.NativeClassPtr, 100664760);
					RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOOGenerator>.NativeClassPtr, 100664761);
				}

				// Token: 0x06000965 RID: 2405 RVA: 0x0003F4E7 File Offset: 0x0003D6E7
				public PreciseRangeOOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000AD RID: 173
				// (get) Token: 0x06000966 RID: 2406 RVA: 0x0003FF90 File Offset: 0x0003E190
				// (set) Token: 0x06000967 RID: 2407 RVA: 0x0003FFB8 File Offset: 0x0003E1B8
				public unsafe float _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOOGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOOGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x0400072D RID: 1837
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x0400072E RID: 1838
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0;

				// Token: 0x0400072F RID: 1839
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x020001A5 RID: 421
			public class PreciseRangeZOOGenerator : RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000968 RID: 2408 RVA: 0x0003FFDC File Offset: 0x0003E1DC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseRangeZOOGenerator(IRandom random, float rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZOOGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000969 RID: 2409 RVA: 0x00040054 File Offset: 0x0003E254
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982042, XrefRangeEnd = 982043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600096A RID: 2410 RVA: 0x000400A4 File Offset: 0x0003E2A4
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseRangeZOOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZOOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "PreciseRangeZOOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZOOGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZOOGenerator>.NativeClassPtr, 100664762);
					RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZOOGenerator>.NativeClassPtr, 100664763);
				}

				// Token: 0x0600096B RID: 2411 RVA: 0x0003F4E7 File Offset: 0x0003D6E7
				public PreciseRangeZOOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000730 RID: 1840
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0;

				// Token: 0x04000731 RID: 1841
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x020001A6 RID: 422
			public class PreciseRangeCOGenerator : RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x0600096C RID: 2412 RVA: 0x000400F8 File Offset: 0x0003E2F8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseRangeCOGenerator(IRandom random, float rangeMin, float rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCOGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600096D RID: 2413 RVA: 0x00040180 File Offset: 0x0003E380
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982043, XrefRangeEnd = 982044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600096E RID: 2414 RVA: 0x000401D0 File Offset: 0x0003E3D0
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseRangeCOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "PreciseRangeCOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCOGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCOGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCOGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCOGenerator>.NativeClassPtr, 100664764);
					RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCOGenerator>.NativeClassPtr, 100664765);
				}

				// Token: 0x0600096F RID: 2415 RVA: 0x0003F4E7 File Offset: 0x0003D6E7
				public PreciseRangeCOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000AE RID: 174
				// (get) Token: 0x06000970 RID: 2416 RVA: 0x00040238 File Offset: 0x0003E438
				// (set) Token: 0x06000971 RID: 2417 RVA: 0x00040260 File Offset: 0x0003E460
				public unsafe float _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCOGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCOGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x04000732 RID: 1842
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x04000733 RID: 1843
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0;

				// Token: 0x04000734 RID: 1844
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x020001A7 RID: 423
			public class PreciseRangeZCOGenerator : RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000972 RID: 2418 RVA: 0x00040284 File Offset: 0x0003E484
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseRangeZCOGenerator(IRandom random, float rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZCOGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000973 RID: 2419 RVA: 0x000402FC File Offset: 0x0003E4FC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982044, XrefRangeEnd = 982045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000974 RID: 2420 RVA: 0x0004034C File Offset: 0x0003E54C
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseRangeZCOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZCOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "PreciseRangeZCOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZCOGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZCOGenerator>.NativeClassPtr, 100664766);
					RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZCOGenerator>.NativeClassPtr, 100664767);
				}

				// Token: 0x06000975 RID: 2421 RVA: 0x0003F4E7 File Offset: 0x0003D6E7
				public PreciseRangeZCOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000735 RID: 1845
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0;

				// Token: 0x04000736 RID: 1846
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x020001A8 RID: 424
			public class PreciseRangeOCGenerator : RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000976 RID: 2422 RVA: 0x000403A0 File Offset: 0x0003E5A0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseRangeOCGenerator(IRandom random, float rangeMin, float rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOCGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000977 RID: 2423 RVA: 0x00040428 File Offset: 0x0003E628
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982045, XrefRangeEnd = 982049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000978 RID: 2424 RVA: 0x00040478 File Offset: 0x0003E678
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseRangeOCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "PreciseRangeOCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOCGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOCGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOCGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOCGenerator>.NativeClassPtr, 100664768);
					RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOCGenerator>.NativeClassPtr, 100664769);
				}

				// Token: 0x06000979 RID: 2425 RVA: 0x0003F4E7 File Offset: 0x0003D6E7
				public PreciseRangeOCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000AF RID: 175
				// (get) Token: 0x0600097A RID: 2426 RVA: 0x000404E0 File Offset: 0x0003E6E0
				// (set) Token: 0x0600097B RID: 2427 RVA: 0x00040508 File Offset: 0x0003E708
				public unsafe float _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOCGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeOCGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x04000737 RID: 1847
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x04000738 RID: 1848
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0;

				// Token: 0x04000739 RID: 1849
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x020001A9 RID: 425
			public class PreciseRangeZOCGenerator : RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x0600097C RID: 2428 RVA: 0x0004052C File Offset: 0x0003E72C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseRangeZOCGenerator(IRandom random, float rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZOCGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600097D RID: 2429 RVA: 0x000405A4 File Offset: 0x0003E7A4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982049, XrefRangeEnd = 982052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600097E RID: 2430 RVA: 0x000405F4 File Offset: 0x0003E7F4
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseRangeZOCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZOCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "PreciseRangeZOCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZOCGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZOCGenerator>.NativeClassPtr, 100664770);
					RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZOCGenerator>.NativeClassPtr, 100664771);
				}

				// Token: 0x0600097F RID: 2431 RVA: 0x0003F4E7 File Offset: 0x0003D6E7
				public PreciseRangeZOCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0400073A RID: 1850
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0;

				// Token: 0x0400073B RID: 1851
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x020001AA RID: 426
			public class PreciseRangeCCGenerator : RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000980 RID: 2432 RVA: 0x00040648 File Offset: 0x0003E848
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseRangeCCGenerator(IRandom random, float rangeMin, float rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCCGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000981 RID: 2433 RVA: 0x000406D0 File Offset: 0x0003E8D0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982052, XrefRangeEnd = 982053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000982 RID: 2434 RVA: 0x00040720 File Offset: 0x0003E920
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseRangeCCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "PreciseRangeCCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCCGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCCGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCCGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCCGenerator>.NativeClassPtr, 100664772);
					RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCCGenerator>.NativeClassPtr, 100664773);
				}

				// Token: 0x06000983 RID: 2435 RVA: 0x0003F4E7 File Offset: 0x0003D6E7
				public PreciseRangeCCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000B0 RID: 176
				// (get) Token: 0x06000984 RID: 2436 RVA: 0x00040788 File Offset: 0x0003E988
				// (set) Token: 0x06000985 RID: 2437 RVA: 0x000407B0 File Offset: 0x0003E9B0
				public unsafe float _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCCGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeCCGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x0400073C RID: 1852
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x0400073D RID: 1853
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0;

				// Token: 0x0400073E RID: 1854
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}

			// Token: 0x020001AB RID: 427
			public class PreciseRangeZCCGenerator : RandomRangeGenerator.FloatRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000986 RID: 2438 RVA: 0x000407D4 File Offset: 0x0003E9D4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseRangeZCCGenerator(IRandom random, float rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZCCGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000987 RID: 2439 RVA: 0x0004084C File Offset: 0x0003EA4C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982053, XrefRangeEnd = 982054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual float Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000988 RID: 2440 RVA: 0x0004089C File Offset: 0x0003EA9C
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseRangeZCCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZCCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator>.NativeClassPtr, "PreciseRangeZCCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZCCGenerator>.NativeClassPtr);
					RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZCCGenerator>.NativeClassPtr, 100664774);
					RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.FloatRangeGenerator.PreciseRangeZCCGenerator>.NativeClassPtr, 100664775);
				}

				// Token: 0x06000989 RID: 2441 RVA: 0x0003F4E7 File Offset: 0x0003D6E7
				public PreciseRangeZCCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0400073F RID: 1855
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0;

				// Token: 0x04000740 RID: 1856
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
			}
		}

		// Token: 0x020001AC RID: 428
		public static class DoubleRangeGenerator : Object
		{
			// Token: 0x0600098A RID: 2442 RVA: 0x000408F0 File Offset: 0x0003EAF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982347, XrefRangeEnd = 982352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreateOO(IRandom random, double rangeMin, double rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateOO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}

			// Token: 0x0600098B RID: 2443 RVA: 0x00040974 File Offset: 0x0003EB74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982352, XrefRangeEnd = 982357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreateOO(IRandom random, double rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateOO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}

			// Token: 0x0600098C RID: 2444 RVA: 0x000409E8 File Offset: 0x0003EBE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982357, XrefRangeEnd = 982362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreateOO(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateOO_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
				}
			}

			// Token: 0x0600098D RID: 2445 RVA: 0x00040A48 File Offset: 0x0003EC48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982362, XrefRangeEnd = 982367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreateCO(IRandom random, double rangeMin, double rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateCO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}

			// Token: 0x0600098E RID: 2446 RVA: 0x00040ACC File Offset: 0x0003ECCC
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 982372, RefRangeEnd = 982385, XrefRangeStart = 982367, XrefRangeEnd = 982372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreateCO(IRandom random, double rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateCO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}

			// Token: 0x0600098F RID: 2447 RVA: 0x00040B40 File Offset: 0x0003ED40
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 982390, RefRangeEnd = 982400, XrefRangeStart = 982385, XrefRangeEnd = 982390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreateCO(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateCO_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
				}
			}

			// Token: 0x06000990 RID: 2448 RVA: 0x00040BA0 File Offset: 0x0003EDA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982400, XrefRangeEnd = 982405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreateOC(IRandom random, double rangeMin, double rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateOC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}

			// Token: 0x06000991 RID: 2449 RVA: 0x00040C24 File Offset: 0x0003EE24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982405, XrefRangeEnd = 982410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreateOC(IRandom random, double rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateOC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}

			// Token: 0x06000992 RID: 2450 RVA: 0x00040C98 File Offset: 0x0003EE98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982410, XrefRangeEnd = 982415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreateOC(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateOC_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
				}
			}

			// Token: 0x06000993 RID: 2451 RVA: 0x00040CF8 File Offset: 0x0003EEF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982415, XrefRangeEnd = 982420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreateCC(IRandom random, double rangeMin, double rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateCC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}

			// Token: 0x06000994 RID: 2452 RVA: 0x00040D7C File Offset: 0x0003EF7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982420, XrefRangeEnd = 982425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreateCC(IRandom random, double rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateCC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}

			// Token: 0x06000995 RID: 2453 RVA: 0x00040DF0 File Offset: 0x0003EFF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982425, XrefRangeEnd = 982430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreateCC(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateCC_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
				}
			}

			// Token: 0x06000996 RID: 2454 RVA: 0x00040E50 File Offset: 0x0003F050
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982430, XrefRangeEnd = 982435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreateSignedOO(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateSignedOO_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
				}
			}

			// Token: 0x06000997 RID: 2455 RVA: 0x00040EB0 File Offset: 0x0003F0B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982435, XrefRangeEnd = 982440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreateSignedCO(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateSignedCO_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
				}
			}

			// Token: 0x06000998 RID: 2456 RVA: 0x00040F10 File Offset: 0x0003F110
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982440, XrefRangeEnd = 982445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreateSignedOC(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateSignedOC_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
				}
			}

			// Token: 0x06000999 RID: 2457 RVA: 0x00040F70 File Offset: 0x0003F170
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982445, XrefRangeEnd = 982450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreateSignedCC(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateSignedCC_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
				}
			}

			// Token: 0x0600099A RID: 2458 RVA: 0x00040FD0 File Offset: 0x0003F1D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982450, XrefRangeEnd = 982455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreateC1O2(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateC1O2_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
				}
			}

			// Token: 0x0600099B RID: 2459 RVA: 0x00041030 File Offset: 0x0003F230
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982455, XrefRangeEnd = 982460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreateC2O4(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateC2O4_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
				}
			}

			// Token: 0x0600099C RID: 2460 RVA: 0x00041090 File Offset: 0x0003F290
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982460, XrefRangeEnd = 982465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreatePreciseOO(IRandom random, double rangeMin, double rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseOO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}

			// Token: 0x0600099D RID: 2461 RVA: 0x00041114 File Offset: 0x0003F314
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982465, XrefRangeEnd = 982470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreatePreciseOO(IRandom random, double rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseOO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}

			// Token: 0x0600099E RID: 2462 RVA: 0x00041188 File Offset: 0x0003F388
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982470, XrefRangeEnd = 982475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreatePreciseOO(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseOO_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
				}
			}

			// Token: 0x0600099F RID: 2463 RVA: 0x000411E8 File Offset: 0x0003F3E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982475, XrefRangeEnd = 982479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreatePreciseCO(IRandom random, double rangeMin, double rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseCO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}

			// Token: 0x060009A0 RID: 2464 RVA: 0x0004126C File Offset: 0x0003F46C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982479, XrefRangeEnd = 982483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreatePreciseCO(IRandom random, double rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseCO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}

			// Token: 0x060009A1 RID: 2465 RVA: 0x000412E0 File Offset: 0x0003F4E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982483, XrefRangeEnd = 982488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreatePreciseCO(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseCO_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
				}
			}

			// Token: 0x060009A2 RID: 2466 RVA: 0x00041340 File Offset: 0x0003F540
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982488, XrefRangeEnd = 982492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreatePreciseOC(IRandom random, double rangeMin, double rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseOC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}

			// Token: 0x060009A3 RID: 2467 RVA: 0x000413C4 File Offset: 0x0003F5C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982492, XrefRangeEnd = 982496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreatePreciseOC(IRandom random, double rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseOC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}

			// Token: 0x060009A4 RID: 2468 RVA: 0x00041438 File Offset: 0x0003F638
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982496, XrefRangeEnd = 982501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreatePreciseOC(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseOC_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
				}
			}

			// Token: 0x060009A5 RID: 2469 RVA: 0x00041498 File Offset: 0x0003F698
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982501, XrefRangeEnd = 982505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreatePreciseCC(IRandom random, double rangeMin, double rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseCC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}

			// Token: 0x060009A6 RID: 2470 RVA: 0x0004151C File Offset: 0x0003F71C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982505, XrefRangeEnd = 982509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreatePreciseCC(IRandom random, double rangeMax)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseCC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
			}

			// Token: 0x060009A7 RID: 2471 RVA: 0x00041590 File Offset: 0x0003F790
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982509, XrefRangeEnd = 982514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreatePreciseCC(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseCC_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
				}
			}

			// Token: 0x060009A8 RID: 2472 RVA: 0x000415F0 File Offset: 0x0003F7F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982514, XrefRangeEnd = 982519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreatePreciseSignedOO(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseSignedOO_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
				}
			}

			// Token: 0x060009A9 RID: 2473 RVA: 0x00041650 File Offset: 0x0003F850
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982519, XrefRangeEnd = 982524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreatePreciseSignedCO(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseSignedCO_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
				}
			}

			// Token: 0x060009AA RID: 2474 RVA: 0x000416B0 File Offset: 0x0003F8B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982524, XrefRangeEnd = 982529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreatePreciseSignedOC(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseSignedOC_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
				}
			}

			// Token: 0x060009AB RID: 2475 RVA: 0x00041710 File Offset: 0x0003F910
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982529, XrefRangeEnd = 982534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IRangeGenerator<double> CreatePreciseSignedCC(IRandom random)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseSignedCC_Public_Static_IRangeGenerator_1_Double_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr3) : null;
				}
			}

			// Token: 0x060009AC RID: 2476 RVA: 0x00041770 File Offset: 0x0003F970
			// Note: this type is marked as 'beforefieldinit'.
			static DoubleRangeGenerator()
			{
				Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator>.NativeClassPtr, "DoubleRangeGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateOO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664776);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateOO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664777);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateOO_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664778);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateCO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664779);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateCO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664780);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateCO_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664781);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateOC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664782);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateOC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664783);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateOC_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664784);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateCC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664785);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateCC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664786);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateCC_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664787);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateSignedOO_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664788);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateSignedCO_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664789);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateSignedOC_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664790);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateSignedCC_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664791);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateC1O2_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664792);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreateC2O4_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664793);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseOO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664794);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseOO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664795);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseOO_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664796);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseCO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664797);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseCO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664798);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseCO_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664799);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseOC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664800);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseOC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664801);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseOC_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664802);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseCC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664803);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseCC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664804);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseCC_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664805);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseSignedOO_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664806);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseSignedCO_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664807);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseSignedOC_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664808);
				RandomRangeGenerator.DoubleRangeGenerator.NativeMethodInfoPtr_CreatePreciseSignedCC_Public_Static_IRangeGenerator_1_Double_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, 100664809);
			}

			// Token: 0x060009AD RID: 2477 RVA: 0x00002F24 File Offset: 0x00001124
			public DoubleRangeGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000741 RID: 1857
			private static readonly IntPtr NativeMethodInfoPtr_CreateOO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0;

			// Token: 0x04000742 RID: 1858
			private static readonly IntPtr NativeMethodInfoPtr_CreateOO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0;

			// Token: 0x04000743 RID: 1859
			private static readonly IntPtr NativeMethodInfoPtr_CreateOO_Public_Static_IRangeGenerator_1_Double_IRandom_0;

			// Token: 0x04000744 RID: 1860
			private static readonly IntPtr NativeMethodInfoPtr_CreateCO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0;

			// Token: 0x04000745 RID: 1861
			private static readonly IntPtr NativeMethodInfoPtr_CreateCO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0;

			// Token: 0x04000746 RID: 1862
			private static readonly IntPtr NativeMethodInfoPtr_CreateCO_Public_Static_IRangeGenerator_1_Double_IRandom_0;

			// Token: 0x04000747 RID: 1863
			private static readonly IntPtr NativeMethodInfoPtr_CreateOC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0;

			// Token: 0x04000748 RID: 1864
			private static readonly IntPtr NativeMethodInfoPtr_CreateOC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0;

			// Token: 0x04000749 RID: 1865
			private static readonly IntPtr NativeMethodInfoPtr_CreateOC_Public_Static_IRangeGenerator_1_Double_IRandom_0;

			// Token: 0x0400074A RID: 1866
			private static readonly IntPtr NativeMethodInfoPtr_CreateCC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0;

			// Token: 0x0400074B RID: 1867
			private static readonly IntPtr NativeMethodInfoPtr_CreateCC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0;

			// Token: 0x0400074C RID: 1868
			private static readonly IntPtr NativeMethodInfoPtr_CreateCC_Public_Static_IRangeGenerator_1_Double_IRandom_0;

			// Token: 0x0400074D RID: 1869
			private static readonly IntPtr NativeMethodInfoPtr_CreateSignedOO_Public_Static_IRangeGenerator_1_Double_IRandom_0;

			// Token: 0x0400074E RID: 1870
			private static readonly IntPtr NativeMethodInfoPtr_CreateSignedCO_Public_Static_IRangeGenerator_1_Double_IRandom_0;

			// Token: 0x0400074F RID: 1871
			private static readonly IntPtr NativeMethodInfoPtr_CreateSignedOC_Public_Static_IRangeGenerator_1_Double_IRandom_0;

			// Token: 0x04000750 RID: 1872
			private static readonly IntPtr NativeMethodInfoPtr_CreateSignedCC_Public_Static_IRangeGenerator_1_Double_IRandom_0;

			// Token: 0x04000751 RID: 1873
			private static readonly IntPtr NativeMethodInfoPtr_CreateC1O2_Public_Static_IRangeGenerator_1_Double_IRandom_0;

			// Token: 0x04000752 RID: 1874
			private static readonly IntPtr NativeMethodInfoPtr_CreateC2O4_Public_Static_IRangeGenerator_1_Double_IRandom_0;

			// Token: 0x04000753 RID: 1875
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseOO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0;

			// Token: 0x04000754 RID: 1876
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseOO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0;

			// Token: 0x04000755 RID: 1877
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseOO_Public_Static_IRangeGenerator_1_Double_IRandom_0;

			// Token: 0x04000756 RID: 1878
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseCO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0;

			// Token: 0x04000757 RID: 1879
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseCO_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0;

			// Token: 0x04000758 RID: 1880
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseCO_Public_Static_IRangeGenerator_1_Double_IRandom_0;

			// Token: 0x04000759 RID: 1881
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseOC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0;

			// Token: 0x0400075A RID: 1882
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseOC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0;

			// Token: 0x0400075B RID: 1883
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseOC_Public_Static_IRangeGenerator_1_Double_IRandom_0;

			// Token: 0x0400075C RID: 1884
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseCC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_Double_0;

			// Token: 0x0400075D RID: 1885
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseCC_Public_Static_IRangeGenerator_1_Double_IRandom_Double_0;

			// Token: 0x0400075E RID: 1886
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseCC_Public_Static_IRangeGenerator_1_Double_IRandom_0;

			// Token: 0x0400075F RID: 1887
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseSignedOO_Public_Static_IRangeGenerator_1_Double_IRandom_0;

			// Token: 0x04000760 RID: 1888
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseSignedCO_Public_Static_IRangeGenerator_1_Double_IRandom_0;

			// Token: 0x04000761 RID: 1889
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseSignedOC_Public_Static_IRangeGenerator_1_Double_IRandom_0;

			// Token: 0x04000762 RID: 1890
			private static readonly IntPtr NativeMethodInfoPtr_CreatePreciseSignedCC_Public_Static_IRangeGenerator_1_Double_IRandom_0;

			// Token: 0x020001AD RID: 429
			public class UnitOOGenerator : Object
			{
				// Token: 0x060009AE RID: 2478 RVA: 0x00041A44 File Offset: 0x0003FC44
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe UnitOOGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitOOGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.UnitOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060009AF RID: 2479 RVA: 0x00041AA8 File Offset: 0x0003FCA8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982247, XrefRangeEnd = 982251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.UnitOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060009B0 RID: 2480 RVA: 0x00041AF8 File Offset: 0x0003FCF8
				// Note: this type is marked as 'beforefieldinit'.
				static UnitOOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitOOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "UnitOOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitOOGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.UnitOOGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitOOGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.DoubleRangeGenerator.UnitOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitOOGenerator>.NativeClassPtr, 100664810);
					RandomRangeGenerator.DoubleRangeGenerator.UnitOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitOOGenerator>.NativeClassPtr, 100664811);
				}

				// Token: 0x060009B1 RID: 2481 RVA: 0x00002F24 File Offset: 0x00001124
				public UnitOOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000B1 RID: 177
				// (get) Token: 0x060009B2 RID: 2482 RVA: 0x00041B60 File Offset: 0x0003FD60
				// (set) Token: 0x060009B3 RID: 2483 RVA: 0x00041B94 File Offset: 0x0003FD94
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.UnitOOGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.UnitOOGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000763 RID: 1891
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x04000764 RID: 1892
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x04000765 RID: 1893
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001AE RID: 430
			public class UnitCOGenerator : Object
			{
				// Token: 0x060009B4 RID: 2484 RVA: 0x00041BBC File Offset: 0x0003FDBC
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe UnitCOGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitCOGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.UnitCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060009B5 RID: 2485 RVA: 0x00041C20 File Offset: 0x0003FE20
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982251, XrefRangeEnd = 982254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.UnitCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060009B6 RID: 2486 RVA: 0x00041C70 File Offset: 0x0003FE70
				// Note: this type is marked as 'beforefieldinit'.
				static UnitCOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitCOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "UnitCOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitCOGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.UnitCOGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitCOGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.DoubleRangeGenerator.UnitCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitCOGenerator>.NativeClassPtr, 100664812);
					RandomRangeGenerator.DoubleRangeGenerator.UnitCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitCOGenerator>.NativeClassPtr, 100664813);
				}

				// Token: 0x060009B7 RID: 2487 RVA: 0x00002F24 File Offset: 0x00001124
				public UnitCOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000B2 RID: 178
				// (get) Token: 0x060009B8 RID: 2488 RVA: 0x00041CD8 File Offset: 0x0003FED8
				// (set) Token: 0x060009B9 RID: 2489 RVA: 0x00041D0C File Offset: 0x0003FF0C
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.UnitCOGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.UnitCOGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000766 RID: 1894
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x04000767 RID: 1895
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x04000768 RID: 1896
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001AF RID: 431
			public class UnitOCGenerator : Object
			{
				// Token: 0x060009BA RID: 2490 RVA: 0x00041D34 File Offset: 0x0003FF34
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe UnitOCGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitOCGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.UnitOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060009BB RID: 2491 RVA: 0x00041D98 File Offset: 0x0003FF98
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982254, XrefRangeEnd = 982257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.UnitOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060009BC RID: 2492 RVA: 0x00041DE8 File Offset: 0x0003FFE8
				// Note: this type is marked as 'beforefieldinit'.
				static UnitOCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitOCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "UnitOCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitOCGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.UnitOCGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitOCGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.DoubleRangeGenerator.UnitOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitOCGenerator>.NativeClassPtr, 100664814);
					RandomRangeGenerator.DoubleRangeGenerator.UnitOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitOCGenerator>.NativeClassPtr, 100664815);
				}

				// Token: 0x060009BD RID: 2493 RVA: 0x00002F24 File Offset: 0x00001124
				public UnitOCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000B3 RID: 179
				// (get) Token: 0x060009BE RID: 2494 RVA: 0x00041E50 File Offset: 0x00040050
				// (set) Token: 0x060009BF RID: 2495 RVA: 0x00041E84 File Offset: 0x00040084
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.UnitOCGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.UnitOCGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000769 RID: 1897
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x0400076A RID: 1898
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x0400076B RID: 1899
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001B0 RID: 432
			public class UnitCCGenerator : Object
			{
				// Token: 0x060009C0 RID: 2496 RVA: 0x00041EAC File Offset: 0x000400AC
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe UnitCCGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitCCGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.UnitCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060009C1 RID: 2497 RVA: 0x00041F10 File Offset: 0x00040110
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982257, XrefRangeEnd = 982258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.UnitCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060009C2 RID: 2498 RVA: 0x00041F60 File Offset: 0x00040160
				// Note: this type is marked as 'beforefieldinit'.
				static UnitCCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitCCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "UnitCCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitCCGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.UnitCCGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitCCGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.DoubleRangeGenerator.UnitCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitCCGenerator>.NativeClassPtr, 100664816);
					RandomRangeGenerator.DoubleRangeGenerator.UnitCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitCCGenerator>.NativeClassPtr, 100664817);
				}

				// Token: 0x060009C3 RID: 2499 RVA: 0x00002F24 File Offset: 0x00001124
				public UnitCCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000B4 RID: 180
				// (get) Token: 0x060009C4 RID: 2500 RVA: 0x00041FC8 File Offset: 0x000401C8
				// (set) Token: 0x060009C5 RID: 2501 RVA: 0x00041FFC File Offset: 0x000401FC
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.UnitCCGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.UnitCCGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400076C RID: 1900
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x0400076D RID: 1901
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x0400076E RID: 1902
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001B1 RID: 433
			public class SignedOOGenerator : Object
			{
				// Token: 0x060009C6 RID: 2502 RVA: 0x00042024 File Offset: 0x00040224
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe SignedOOGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedOOGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.SignedOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060009C7 RID: 2503 RVA: 0x00042088 File Offset: 0x00040288
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982258, XrefRangeEnd = 982261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.SignedOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060009C8 RID: 2504 RVA: 0x000420D8 File Offset: 0x000402D8
				// Note: this type is marked as 'beforefieldinit'.
				static SignedOOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedOOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "SignedOOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedOOGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.SignedOOGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedOOGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.DoubleRangeGenerator.SignedOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedOOGenerator>.NativeClassPtr, 100664818);
					RandomRangeGenerator.DoubleRangeGenerator.SignedOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedOOGenerator>.NativeClassPtr, 100664819);
				}

				// Token: 0x060009C9 RID: 2505 RVA: 0x00002F24 File Offset: 0x00001124
				public SignedOOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000B5 RID: 181
				// (get) Token: 0x060009CA RID: 2506 RVA: 0x00042140 File Offset: 0x00040340
				// (set) Token: 0x060009CB RID: 2507 RVA: 0x00042174 File Offset: 0x00040374
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.SignedOOGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.SignedOOGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400076F RID: 1903
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x04000770 RID: 1904
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x04000771 RID: 1905
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001B2 RID: 434
			public class SignedCOGenerator : Object
			{
				// Token: 0x060009CC RID: 2508 RVA: 0x0004219C File Offset: 0x0004039C
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe SignedCOGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedCOGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.SignedCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060009CD RID: 2509 RVA: 0x00042200 File Offset: 0x00040400
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982261, XrefRangeEnd = 982264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.SignedCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060009CE RID: 2510 RVA: 0x00042250 File Offset: 0x00040450
				// Note: this type is marked as 'beforefieldinit'.
				static SignedCOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedCOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "SignedCOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedCOGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.SignedCOGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedCOGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.DoubleRangeGenerator.SignedCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedCOGenerator>.NativeClassPtr, 100664820);
					RandomRangeGenerator.DoubleRangeGenerator.SignedCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedCOGenerator>.NativeClassPtr, 100664821);
				}

				// Token: 0x060009CF RID: 2511 RVA: 0x00002F24 File Offset: 0x00001124
				public SignedCOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000B6 RID: 182
				// (get) Token: 0x060009D0 RID: 2512 RVA: 0x000422B8 File Offset: 0x000404B8
				// (set) Token: 0x060009D1 RID: 2513 RVA: 0x000422EC File Offset: 0x000404EC
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.SignedCOGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.SignedCOGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000772 RID: 1906
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x04000773 RID: 1907
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x04000774 RID: 1908
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001B3 RID: 435
			public class SignedOCGenerator : Object
			{
				// Token: 0x060009D2 RID: 2514 RVA: 0x00042314 File Offset: 0x00040514
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe SignedOCGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedOCGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.SignedOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060009D3 RID: 2515 RVA: 0x00042378 File Offset: 0x00040578
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982264, XrefRangeEnd = 982267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.SignedOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060009D4 RID: 2516 RVA: 0x000423C8 File Offset: 0x000405C8
				// Note: this type is marked as 'beforefieldinit'.
				static SignedOCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedOCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "SignedOCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedOCGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.SignedOCGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedOCGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.DoubleRangeGenerator.SignedOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedOCGenerator>.NativeClassPtr, 100664822);
					RandomRangeGenerator.DoubleRangeGenerator.SignedOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedOCGenerator>.NativeClassPtr, 100664823);
				}

				// Token: 0x060009D5 RID: 2517 RVA: 0x00002F24 File Offset: 0x00001124
				public SignedOCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000B7 RID: 183
				// (get) Token: 0x060009D6 RID: 2518 RVA: 0x00042430 File Offset: 0x00040630
				// (set) Token: 0x060009D7 RID: 2519 RVA: 0x00042464 File Offset: 0x00040664
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.SignedOCGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.SignedOCGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000775 RID: 1909
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x04000776 RID: 1910
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x04000777 RID: 1911
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001B4 RID: 436
			public class SignedCCGenerator : Object
			{
				// Token: 0x060009D8 RID: 2520 RVA: 0x0004248C File Offset: 0x0004068C
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe SignedCCGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedCCGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.SignedCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060009D9 RID: 2521 RVA: 0x000424F0 File Offset: 0x000406F0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982267, XrefRangeEnd = 982271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.SignedCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060009DA RID: 2522 RVA: 0x00042540 File Offset: 0x00040740
				// Note: this type is marked as 'beforefieldinit'.
				static SignedCCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedCCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "SignedCCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedCCGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.SignedCCGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedCCGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.DoubleRangeGenerator.SignedCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedCCGenerator>.NativeClassPtr, 100664824);
					RandomRangeGenerator.DoubleRangeGenerator.SignedCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.SignedCCGenerator>.NativeClassPtr, 100664825);
				}

				// Token: 0x060009DB RID: 2523 RVA: 0x00002F24 File Offset: 0x00001124
				public SignedCCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000B8 RID: 184
				// (get) Token: 0x060009DC RID: 2524 RVA: 0x000425A8 File Offset: 0x000407A8
				// (set) Token: 0x060009DD RID: 2525 RVA: 0x000425DC File Offset: 0x000407DC
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.SignedCCGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.SignedCCGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000778 RID: 1912
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x04000779 RID: 1913
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x0400077A RID: 1914
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001B5 RID: 437
			public class UnitC1O2Generator : Object
			{
				// Token: 0x060009DE RID: 2526 RVA: 0x00042604 File Offset: 0x00040804
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe UnitC1O2Generator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitC1O2Generator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.UnitC1O2Generator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060009DF RID: 2527 RVA: 0x00042668 File Offset: 0x00040868
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982271, XrefRangeEnd = 982274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.UnitC1O2Generator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060009E0 RID: 2528 RVA: 0x000426B8 File Offset: 0x000408B8
				// Note: this type is marked as 'beforefieldinit'.
				static UnitC1O2Generator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitC1O2Generator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "UnitC1O2Generator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitC1O2Generator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.UnitC1O2Generator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitC1O2Generator>.NativeClassPtr, "_random");
					RandomRangeGenerator.DoubleRangeGenerator.UnitC1O2Generator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitC1O2Generator>.NativeClassPtr, 100664826);
					RandomRangeGenerator.DoubleRangeGenerator.UnitC1O2Generator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitC1O2Generator>.NativeClassPtr, 100664827);
				}

				// Token: 0x060009E1 RID: 2529 RVA: 0x00002F24 File Offset: 0x00001124
				public UnitC1O2Generator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000B9 RID: 185
				// (get) Token: 0x060009E2 RID: 2530 RVA: 0x00042720 File Offset: 0x00040920
				// (set) Token: 0x060009E3 RID: 2531 RVA: 0x00042754 File Offset: 0x00040954
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.UnitC1O2Generator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.UnitC1O2Generator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400077B RID: 1915
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x0400077C RID: 1916
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x0400077D RID: 1917
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001B6 RID: 438
			public class UnitC2O4Generator : Object
			{
				// Token: 0x060009E4 RID: 2532 RVA: 0x0004277C File Offset: 0x0004097C
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe UnitC2O4Generator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitC2O4Generator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.UnitC2O4Generator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060009E5 RID: 2533 RVA: 0x000427E0 File Offset: 0x000409E0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982274, XrefRangeEnd = 982277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.UnitC2O4Generator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060009E6 RID: 2534 RVA: 0x00042830 File Offset: 0x00040A30
				// Note: this type is marked as 'beforefieldinit'.
				static UnitC2O4Generator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitC2O4Generator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "UnitC2O4Generator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitC2O4Generator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.UnitC2O4Generator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitC2O4Generator>.NativeClassPtr, "_random");
					RandomRangeGenerator.DoubleRangeGenerator.UnitC2O4Generator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitC2O4Generator>.NativeClassPtr, 100664828);
					RandomRangeGenerator.DoubleRangeGenerator.UnitC2O4Generator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.UnitC2O4Generator>.NativeClassPtr, 100664829);
				}

				// Token: 0x060009E7 RID: 2535 RVA: 0x00002F24 File Offset: 0x00001124
				public UnitC2O4Generator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000BA RID: 186
				// (get) Token: 0x060009E8 RID: 2536 RVA: 0x00042898 File Offset: 0x00040A98
				// (set) Token: 0x060009E9 RID: 2537 RVA: 0x000428CC File Offset: 0x00040ACC
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.UnitC2O4Generator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.UnitC2O4Generator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400077E RID: 1918
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x0400077F RID: 1919
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x04000780 RID: 1920
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001B7 RID: 439
			public class PreciseUnitOOGenerator : Object
			{
				// Token: 0x060009EA RID: 2538 RVA: 0x000428F4 File Offset: 0x00040AF4
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseUnitOOGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOOGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060009EB RID: 2539 RVA: 0x00042958 File Offset: 0x00040B58
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982277, XrefRangeEnd = 982278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060009EC RID: 2540 RVA: 0x000429A8 File Offset: 0x00040BA8
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseUnitOOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "PreciseUnitOOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOOGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOOGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOOGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOOGenerator>.NativeClassPtr, 100664830);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOOGenerator>.NativeClassPtr, 100664831);
				}

				// Token: 0x060009ED RID: 2541 RVA: 0x00002F24 File Offset: 0x00001124
				public PreciseUnitOOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000BB RID: 187
				// (get) Token: 0x060009EE RID: 2542 RVA: 0x00042A10 File Offset: 0x00040C10
				// (set) Token: 0x060009EF RID: 2543 RVA: 0x00042A44 File Offset: 0x00040C44
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOOGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOOGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000781 RID: 1921
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x04000782 RID: 1922
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x04000783 RID: 1923
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001B8 RID: 440
			public class PreciseUnitCOGenerator : Object
			{
				// Token: 0x060009F0 RID: 2544 RVA: 0x00042A6C File Offset: 0x00040C6C
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseUnitCOGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCOGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060009F1 RID: 2545 RVA: 0x00042AD0 File Offset: 0x00040CD0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982278, XrefRangeEnd = 982279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060009F2 RID: 2546 RVA: 0x00042B20 File Offset: 0x00040D20
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseUnitCOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "PreciseUnitCOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCOGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCOGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCOGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCOGenerator>.NativeClassPtr, 100664832);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCOGenerator>.NativeClassPtr, 100664833);
				}

				// Token: 0x060009F3 RID: 2547 RVA: 0x00002F24 File Offset: 0x00001124
				public PreciseUnitCOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000BC RID: 188
				// (get) Token: 0x060009F4 RID: 2548 RVA: 0x00042B88 File Offset: 0x00040D88
				// (set) Token: 0x060009F5 RID: 2549 RVA: 0x00042BBC File Offset: 0x00040DBC
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCOGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCOGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000784 RID: 1924
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x04000785 RID: 1925
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x04000786 RID: 1926
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001B9 RID: 441
			public class PreciseUnitOCGenerator : Object
			{
				// Token: 0x060009F6 RID: 2550 RVA: 0x00042BE4 File Offset: 0x00040DE4
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseUnitOCGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOCGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060009F7 RID: 2551 RVA: 0x00042C48 File Offset: 0x00040E48
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982279, XrefRangeEnd = 982283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060009F8 RID: 2552 RVA: 0x00042C98 File Offset: 0x00040E98
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseUnitOCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "PreciseUnitOCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOCGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOCGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOCGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOCGenerator>.NativeClassPtr, 100664834);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOCGenerator>.NativeClassPtr, 100664835);
				}

				// Token: 0x060009F9 RID: 2553 RVA: 0x00002F24 File Offset: 0x00001124
				public PreciseUnitOCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000BD RID: 189
				// (get) Token: 0x060009FA RID: 2554 RVA: 0x00042D00 File Offset: 0x00040F00
				// (set) Token: 0x060009FB RID: 2555 RVA: 0x00042D34 File Offset: 0x00040F34
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOCGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitOCGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000787 RID: 1927
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x04000788 RID: 1928
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x04000789 RID: 1929
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001BA RID: 442
			public class PreciseUnitCCGenerator : Object
			{
				// Token: 0x060009FC RID: 2556 RVA: 0x00042D5C File Offset: 0x00040F5C
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseUnitCCGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCCGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060009FD RID: 2557 RVA: 0x00042DC0 File Offset: 0x00040FC0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982283, XrefRangeEnd = 982284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060009FE RID: 2558 RVA: 0x00042E10 File Offset: 0x00041010
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseUnitCCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "PreciseUnitCCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCCGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCCGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCCGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCCGenerator>.NativeClassPtr, 100664836);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCCGenerator>.NativeClassPtr, 100664837);
				}

				// Token: 0x060009FF RID: 2559 RVA: 0x00002F24 File Offset: 0x00001124
				public PreciseUnitCCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000BE RID: 190
				// (get) Token: 0x06000A00 RID: 2560 RVA: 0x00042E78 File Offset: 0x00041078
				// (set) Token: 0x06000A01 RID: 2561 RVA: 0x00042EAC File Offset: 0x000410AC
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCCGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseUnitCCGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400078A RID: 1930
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x0400078B RID: 1931
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x0400078C RID: 1932
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001BB RID: 443
			public class PreciseSignedOOGenerator : Object
			{
				// Token: 0x06000A02 RID: 2562 RVA: 0x00042ED4 File Offset: 0x000410D4
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseSignedOOGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOOGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000A03 RID: 2563 RVA: 0x00042F38 File Offset: 0x00041138
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982284, XrefRangeEnd = 982287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000A04 RID: 2564 RVA: 0x00042F88 File Offset: 0x00041188
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseSignedOOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "PreciseSignedOOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOOGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOOGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOOGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOOGenerator>.NativeClassPtr, 100664838);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOOGenerator>.NativeClassPtr, 100664839);
				}

				// Token: 0x06000A05 RID: 2565 RVA: 0x00002F24 File Offset: 0x00001124
				public PreciseSignedOOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000BF RID: 191
				// (get) Token: 0x06000A06 RID: 2566 RVA: 0x00042FF0 File Offset: 0x000411F0
				// (set) Token: 0x06000A07 RID: 2567 RVA: 0x00043024 File Offset: 0x00041224
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOOGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOOGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400078D RID: 1933
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x0400078E RID: 1934
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x0400078F RID: 1935
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001BC RID: 444
			public class PreciseSignedCOGenerator : Object
			{
				// Token: 0x06000A08 RID: 2568 RVA: 0x0004304C File Offset: 0x0004124C
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseSignedCOGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCOGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000A09 RID: 2569 RVA: 0x000430B0 File Offset: 0x000412B0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982287, XrefRangeEnd = 982290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000A0A RID: 2570 RVA: 0x00043100 File Offset: 0x00041300
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseSignedCOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "PreciseSignedCOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCOGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCOGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCOGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCOGenerator>.NativeClassPtr, 100664840);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCOGenerator>.NativeClassPtr, 100664841);
				}

				// Token: 0x06000A0B RID: 2571 RVA: 0x00002F24 File Offset: 0x00001124
				public PreciseSignedCOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000C0 RID: 192
				// (get) Token: 0x06000A0C RID: 2572 RVA: 0x00043168 File Offset: 0x00041368
				// (set) Token: 0x06000A0D RID: 2573 RVA: 0x0004319C File Offset: 0x0004139C
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCOGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCOGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000790 RID: 1936
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x04000791 RID: 1937
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x04000792 RID: 1938
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001BD RID: 445
			public class PreciseSignedOCGenerator : Object
			{
				// Token: 0x06000A0E RID: 2574 RVA: 0x000431C4 File Offset: 0x000413C4
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseSignedOCGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOCGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000A0F RID: 2575 RVA: 0x00043228 File Offset: 0x00041428
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982290, XrefRangeEnd = 982293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000A10 RID: 2576 RVA: 0x00043278 File Offset: 0x00041478
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseSignedOCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "PreciseSignedOCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOCGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOCGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOCGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOCGenerator>.NativeClassPtr, 100664842);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOCGenerator>.NativeClassPtr, 100664843);
				}

				// Token: 0x06000A11 RID: 2577 RVA: 0x00002F24 File Offset: 0x00001124
				public PreciseSignedOCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000C1 RID: 193
				// (get) Token: 0x06000A12 RID: 2578 RVA: 0x000432E0 File Offset: 0x000414E0
				// (set) Token: 0x06000A13 RID: 2579 RVA: 0x00043314 File Offset: 0x00041514
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOCGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedOCGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000793 RID: 1939
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x04000794 RID: 1940
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x04000795 RID: 1941
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001BE RID: 446
			public class PreciseSignedCCGenerator : Object
			{
				// Token: 0x06000A14 RID: 2580 RVA: 0x0004333C File Offset: 0x0004153C
				[CallerCount(194)]
				[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseSignedCCGenerator(IRandom random)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCCGenerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000A15 RID: 2581 RVA: 0x000433A0 File Offset: 0x000415A0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982293, XrefRangeEnd = 982299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000A16 RID: 2582 RVA: 0x000433F0 File Offset: 0x000415F0
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseSignedCCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "PreciseSignedCCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCCGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCCGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCCGenerator>.NativeClassPtr, "_random");
					RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCCGenerator>.NativeClassPtr, 100664844);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCCGenerator>.NativeClassPtr, 100664845);
				}

				// Token: 0x06000A17 RID: 2583 RVA: 0x00002F24 File Offset: 0x00001124
				public PreciseSignedCCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000C2 RID: 194
				// (get) Token: 0x06000A18 RID: 2584 RVA: 0x00043458 File Offset: 0x00041658
				// (set) Token: 0x06000A19 RID: 2585 RVA: 0x0004348C File Offset: 0x0004168C
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCCGenerator.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseSignedCCGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000796 RID: 1942
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x04000797 RID: 1943
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

				// Token: 0x04000798 RID: 1944
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001BF RID: 447
			public class RangeGeneratorBase : Object
			{
				// Token: 0x06000A1A RID: 2586 RVA: 0x000434B4 File Offset: 0x000416B4
				[CallerCount(6)]
				[CachedScanResults(RefRangeStart = 982301, RefRangeEnd = 982307, XrefRangeStart = 982299, XrefRangeEnd = 982301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe RangeGeneratorBase(IRandom random, double rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase.NativeMethodInfoPtr__ctor_Protected_Void_IRandom_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000A1B RID: 2587 RVA: 0x0004352C File Offset: 0x0004172C
				// Note: this type is marked as 'beforefieldinit'.
				static RangeGeneratorBase()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "RangeGeneratorBase");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase>.NativeClassPtr, "_random");
					RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase.NativeFieldInfoPtr__rangeMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase>.NativeClassPtr, "_rangeMax");
					RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase.NativeMethodInfoPtr__ctor_Protected_Void_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase>.NativeClassPtr, 100664846);
				}

				// Token: 0x06000A1C RID: 2588 RVA: 0x00002F24 File Offset: 0x00001124
				public RangeGeneratorBase(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000C3 RID: 195
				// (get) Token: 0x06000A1D RID: 2589 RVA: 0x00043594 File Offset: 0x00041794
				// (set) Token: 0x06000A1E RID: 2590 RVA: 0x000435C8 File Offset: 0x000417C8
				public unsafe IRandom _random
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase.NativeFieldInfoPtr__random);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170000C4 RID: 196
				// (get) Token: 0x06000A1F RID: 2591 RVA: 0x000435F0 File Offset: 0x000417F0
				// (set) Token: 0x06000A20 RID: 2592 RVA: 0x00043618 File Offset: 0x00041818
				public unsafe double _rangeMax
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase.NativeFieldInfoPtr__rangeMax);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase.NativeFieldInfoPtr__rangeMax)) = value;
					}
				}

				// Token: 0x04000799 RID: 1945
				private static readonly IntPtr NativeFieldInfoPtr__random;

				// Token: 0x0400079A RID: 1946
				private static readonly IntPtr NativeFieldInfoPtr__rangeMax;

				// Token: 0x0400079B RID: 1947
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_IRandom_Double_0;
			}

			// Token: 0x020001C0 RID: 448
			public class RangeOOGenerator : RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000A21 RID: 2593 RVA: 0x0004363C File Offset: 0x0004183C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982307, XrefRangeEnd = 982309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe RangeOOGenerator(IRandom random, double rangeMin, double rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeOOGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.RangeOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000A22 RID: 2594 RVA: 0x000436C4 File Offset: 0x000418C4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982309, XrefRangeEnd = 982310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.RangeOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000A23 RID: 2595 RVA: 0x00043714 File Offset: 0x00041914
				// Note: this type is marked as 'beforefieldinit'.
				static RangeOOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeOOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "RangeOOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeOOGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.RangeOOGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeOOGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.DoubleRangeGenerator.RangeOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeOOGenerator>.NativeClassPtr, 100664847);
					RandomRangeGenerator.DoubleRangeGenerator.RangeOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeOOGenerator>.NativeClassPtr, 100664848);
				}

				// Token: 0x06000A24 RID: 2596 RVA: 0x0004377B File Offset: 0x0004197B
				public RangeOOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000C5 RID: 197
				// (get) Token: 0x06000A25 RID: 2597 RVA: 0x00043784 File Offset: 0x00041984
				// (set) Token: 0x06000A26 RID: 2598 RVA: 0x000437AC File Offset: 0x000419AC
				public unsafe double _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.RangeOOGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.RangeOOGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x0400079C RID: 1948
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x0400079D RID: 1949
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0;

				// Token: 0x0400079E RID: 1950
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001C1 RID: 449
			public class RangeZOOGenerator : RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000A27 RID: 2599 RVA: 0x000437D0 File Offset: 0x000419D0
				[CallerCount(6)]
				[CachedScanResults(RefRangeStart = 982301, RefRangeEnd = 982307, XrefRangeStart = 982301, XrefRangeEnd = 982307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe RangeZOOGenerator(IRandom random, double rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeZOOGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.RangeZOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000A28 RID: 2600 RVA: 0x00043848 File Offset: 0x00041A48
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982310, XrefRangeEnd = 982311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.RangeZOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000A29 RID: 2601 RVA: 0x00043898 File Offset: 0x00041A98
				// Note: this type is marked as 'beforefieldinit'.
				static RangeZOOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeZOOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "RangeZOOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeZOOGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.RangeZOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeZOOGenerator>.NativeClassPtr, 100664849);
					RandomRangeGenerator.DoubleRangeGenerator.RangeZOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeZOOGenerator>.NativeClassPtr, 100664850);
				}

				// Token: 0x06000A2A RID: 2602 RVA: 0x0004377B File Offset: 0x0004197B
				public RangeZOOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0400079F RID: 1951
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0;

				// Token: 0x040007A0 RID: 1952
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001C2 RID: 450
			public class RangeCOGenerator : RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000A2B RID: 2603 RVA: 0x000438EC File Offset: 0x00041AEC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe RangeCOGenerator(IRandom random, double rangeMin, double rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeCOGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.RangeCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000A2C RID: 2604 RVA: 0x00043974 File Offset: 0x00041B74
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982311, XrefRangeEnd = 982314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.RangeCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000A2D RID: 2605 RVA: 0x000439C4 File Offset: 0x00041BC4
				// Note: this type is marked as 'beforefieldinit'.
				static RangeCOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeCOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "RangeCOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeCOGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.RangeCOGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeCOGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.DoubleRangeGenerator.RangeCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeCOGenerator>.NativeClassPtr, 100664851);
					RandomRangeGenerator.DoubleRangeGenerator.RangeCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeCOGenerator>.NativeClassPtr, 100664852);
				}

				// Token: 0x06000A2E RID: 2606 RVA: 0x0004377B File Offset: 0x0004197B
				public RangeCOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000C6 RID: 198
				// (get) Token: 0x06000A2F RID: 2607 RVA: 0x00043A2C File Offset: 0x00041C2C
				// (set) Token: 0x06000A30 RID: 2608 RVA: 0x00043A54 File Offset: 0x00041C54
				public unsafe double _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.RangeCOGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.RangeCOGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x040007A1 RID: 1953
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x040007A2 RID: 1954
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0;

				// Token: 0x040007A3 RID: 1955
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001C3 RID: 451
			public class RangeZCOGenerator : RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000A31 RID: 2609 RVA: 0x00043A78 File Offset: 0x00041C78
				[CallerCount(6)]
				[CachedScanResults(RefRangeStart = 982301, RefRangeEnd = 982307, XrefRangeStart = 982301, XrefRangeEnd = 982307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe RangeZCOGenerator(IRandom random, double rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeZCOGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.RangeZCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000A32 RID: 2610 RVA: 0x00043AF0 File Offset: 0x00041CF0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982314, XrefRangeEnd = 982317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.RangeZCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000A33 RID: 2611 RVA: 0x00043B40 File Offset: 0x00041D40
				// Note: this type is marked as 'beforefieldinit'.
				static RangeZCOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeZCOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "RangeZCOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeZCOGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.RangeZCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeZCOGenerator>.NativeClassPtr, 100664853);
					RandomRangeGenerator.DoubleRangeGenerator.RangeZCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeZCOGenerator>.NativeClassPtr, 100664854);
				}

				// Token: 0x06000A34 RID: 2612 RVA: 0x0004377B File Offset: 0x0004197B
				public RangeZCOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040007A4 RID: 1956
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0;

				// Token: 0x040007A5 RID: 1957
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001C4 RID: 452
			public class RangeOCGenerator : RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000A35 RID: 2613 RVA: 0x00043B94 File Offset: 0x00041D94
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe RangeOCGenerator(IRandom random, double rangeMin, double rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeOCGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.RangeOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000A36 RID: 2614 RVA: 0x00043C1C File Offset: 0x00041E1C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982317, XrefRangeEnd = 982320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.RangeOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000A37 RID: 2615 RVA: 0x00043C6C File Offset: 0x00041E6C
				// Note: this type is marked as 'beforefieldinit'.
				static RangeOCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeOCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "RangeOCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeOCGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.RangeOCGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeOCGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.DoubleRangeGenerator.RangeOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeOCGenerator>.NativeClassPtr, 100664855);
					RandomRangeGenerator.DoubleRangeGenerator.RangeOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeOCGenerator>.NativeClassPtr, 100664856);
				}

				// Token: 0x06000A38 RID: 2616 RVA: 0x0004377B File Offset: 0x0004197B
				public RangeOCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000C7 RID: 199
				// (get) Token: 0x06000A39 RID: 2617 RVA: 0x00043CD4 File Offset: 0x00041ED4
				// (set) Token: 0x06000A3A RID: 2618 RVA: 0x00043CFC File Offset: 0x00041EFC
				public unsafe double _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.RangeOCGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.RangeOCGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x040007A6 RID: 1958
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x040007A7 RID: 1959
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0;

				// Token: 0x040007A8 RID: 1960
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001C5 RID: 453
			public class RangeZOCGenerator : RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000A3B RID: 2619 RVA: 0x00043D20 File Offset: 0x00041F20
				[CallerCount(6)]
				[CachedScanResults(RefRangeStart = 982301, RefRangeEnd = 982307, XrefRangeStart = 982301, XrefRangeEnd = 982307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe RangeZOCGenerator(IRandom random, double rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeZOCGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.RangeZOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000A3C RID: 2620 RVA: 0x00043D98 File Offset: 0x00041F98
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982320, XrefRangeEnd = 982323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.RangeZOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000A3D RID: 2621 RVA: 0x00043DE8 File Offset: 0x00041FE8
				// Note: this type is marked as 'beforefieldinit'.
				static RangeZOCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeZOCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "RangeZOCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeZOCGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.RangeZOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeZOCGenerator>.NativeClassPtr, 100664857);
					RandomRangeGenerator.DoubleRangeGenerator.RangeZOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeZOCGenerator>.NativeClassPtr, 100664858);
				}

				// Token: 0x06000A3E RID: 2622 RVA: 0x0004377B File Offset: 0x0004197B
				public RangeZOCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040007A9 RID: 1961
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0;

				// Token: 0x040007AA RID: 1962
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001C6 RID: 454
			public class RangeCCGenerator : RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000A3F RID: 2623 RVA: 0x00043E3C File Offset: 0x0004203C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe RangeCCGenerator(IRandom random, double rangeMin, double rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeCCGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.RangeCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000A40 RID: 2624 RVA: 0x00043EC4 File Offset: 0x000420C4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982323, XrefRangeEnd = 982324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.RangeCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000A41 RID: 2625 RVA: 0x00043F14 File Offset: 0x00042114
				// Note: this type is marked as 'beforefieldinit'.
				static RangeCCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeCCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "RangeCCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeCCGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.RangeCCGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeCCGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.DoubleRangeGenerator.RangeCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeCCGenerator>.NativeClassPtr, 100664859);
					RandomRangeGenerator.DoubleRangeGenerator.RangeCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeCCGenerator>.NativeClassPtr, 100664860);
				}

				// Token: 0x06000A42 RID: 2626 RVA: 0x0004377B File Offset: 0x0004197B
				public RangeCCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000C8 RID: 200
				// (get) Token: 0x06000A43 RID: 2627 RVA: 0x00043F7C File Offset: 0x0004217C
				// (set) Token: 0x06000A44 RID: 2628 RVA: 0x00043FA4 File Offset: 0x000421A4
				public unsafe double _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.RangeCCGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.RangeCCGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x040007AB RID: 1963
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x040007AC RID: 1964
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0;

				// Token: 0x040007AD RID: 1965
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001C7 RID: 455
			public class RangeZCCGenerator : RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000A45 RID: 2629 RVA: 0x00043FC8 File Offset: 0x000421C8
				[CallerCount(6)]
				[CachedScanResults(RefRangeStart = 982301, RefRangeEnd = 982307, XrefRangeStart = 982301, XrefRangeEnd = 982307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe RangeZCCGenerator(IRandom random, double rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeZCCGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.RangeZCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000A46 RID: 2630 RVA: 0x00044040 File Offset: 0x00042240
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982324, XrefRangeEnd = 982325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.RangeZCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000A47 RID: 2631 RVA: 0x00044090 File Offset: 0x00042290
				// Note: this type is marked as 'beforefieldinit'.
				static RangeZCCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeZCCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "RangeZCCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeZCCGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.RangeZCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeZCCGenerator>.NativeClassPtr, 100664861);
					RandomRangeGenerator.DoubleRangeGenerator.RangeZCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.RangeZCCGenerator>.NativeClassPtr, 100664862);
				}

				// Token: 0x06000A48 RID: 2632 RVA: 0x0004377B File Offset: 0x0004197B
				public RangeZCCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040007AE RID: 1966
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0;

				// Token: 0x040007AF RID: 1967
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001C8 RID: 456
			public class PreciseRangeOOGenerator : RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000A49 RID: 2633 RVA: 0x000440E4 File Offset: 0x000422E4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseRangeOOGenerator(IRandom random, double rangeMin, double rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOOGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000A4A RID: 2634 RVA: 0x0004416C File Offset: 0x0004236C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982325, XrefRangeEnd = 982326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000A4B RID: 2635 RVA: 0x000441BC File Offset: 0x000423BC
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseRangeOOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "PreciseRangeOOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOOGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOOGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOOGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOOGenerator>.NativeClassPtr, 100664863);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOOGenerator>.NativeClassPtr, 100664864);
				}

				// Token: 0x06000A4C RID: 2636 RVA: 0x0004377B File Offset: 0x0004197B
				public PreciseRangeOOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000C9 RID: 201
				// (get) Token: 0x06000A4D RID: 2637 RVA: 0x00044224 File Offset: 0x00042424
				// (set) Token: 0x06000A4E RID: 2638 RVA: 0x0004424C File Offset: 0x0004244C
				public unsafe double _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOOGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOOGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x040007B0 RID: 1968
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x040007B1 RID: 1969
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0;

				// Token: 0x040007B2 RID: 1970
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001C9 RID: 457
			public class PreciseRangeZOOGenerator : RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000A4F RID: 2639 RVA: 0x00044270 File Offset: 0x00042470
				[CallerCount(6)]
				[CachedScanResults(RefRangeStart = 982301, RefRangeEnd = 982307, XrefRangeStart = 982301, XrefRangeEnd = 982307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseRangeZOOGenerator(IRandom random, double rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZOOGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000A50 RID: 2640 RVA: 0x000442E8 File Offset: 0x000424E8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982326, XrefRangeEnd = 982327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000A51 RID: 2641 RVA: 0x00044338 File Offset: 0x00042538
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseRangeZOOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZOOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "PreciseRangeZOOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZOOGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZOOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZOOGenerator>.NativeClassPtr, 100664865);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZOOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZOOGenerator>.NativeClassPtr, 100664866);
				}

				// Token: 0x06000A52 RID: 2642 RVA: 0x0004377B File Offset: 0x0004197B
				public PreciseRangeZOOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040007B3 RID: 1971
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0;

				// Token: 0x040007B4 RID: 1972
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001CA RID: 458
			public class PreciseRangeCOGenerator : RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000A53 RID: 2643 RVA: 0x0004438C File Offset: 0x0004258C
				[CallerCount(6)]
				[CachedScanResults(RefRangeStart = 982328, RefRangeEnd = 982334, XrefRangeStart = 982327, XrefRangeEnd = 982328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseRangeCOGenerator(IRandom random, double rangeMin, double rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCOGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000A54 RID: 2644 RVA: 0x00044414 File Offset: 0x00042614
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982334, XrefRangeEnd = 982335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000A55 RID: 2645 RVA: 0x00044464 File Offset: 0x00042664
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseRangeCOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "PreciseRangeCOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCOGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCOGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCOGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCOGenerator>.NativeClassPtr, 100664867);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCOGenerator>.NativeClassPtr, 100664868);
				}

				// Token: 0x06000A56 RID: 2646 RVA: 0x0004377B File Offset: 0x0004197B
				public PreciseRangeCOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000CA RID: 202
				// (get) Token: 0x06000A57 RID: 2647 RVA: 0x000444CC File Offset: 0x000426CC
				// (set) Token: 0x06000A58 RID: 2648 RVA: 0x000444F4 File Offset: 0x000426F4
				public unsafe double _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCOGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCOGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x040007B5 RID: 1973
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x040007B6 RID: 1974
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0;

				// Token: 0x040007B7 RID: 1975
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001CB RID: 459
			public class PreciseRangeZCOGenerator : RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000A59 RID: 2649 RVA: 0x00044518 File Offset: 0x00042718
				[CallerCount(6)]
				[CachedScanResults(RefRangeStart = 982336, RefRangeEnd = 982342, XrefRangeStart = 982335, XrefRangeEnd = 982336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseRangeZCOGenerator(IRandom random, double rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZCOGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000A5A RID: 2650 RVA: 0x00044590 File Offset: 0x00042790
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982342, XrefRangeEnd = 982343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000A5B RID: 2651 RVA: 0x000445E0 File Offset: 0x000427E0
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseRangeZCOGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZCOGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "PreciseRangeZCOGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZCOGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZCOGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZCOGenerator>.NativeClassPtr, 100664869);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZCOGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZCOGenerator>.NativeClassPtr, 100664870);
				}

				// Token: 0x06000A5C RID: 2652 RVA: 0x0004377B File Offset: 0x0004197B
				public PreciseRangeZCOGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040007B8 RID: 1976
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0;

				// Token: 0x040007B9 RID: 1977
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001CC RID: 460
			public class PreciseRangeOCGenerator : RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000A5D RID: 2653 RVA: 0x00044634 File Offset: 0x00042834
				[CallerCount(6)]
				[CachedScanResults(RefRangeStart = 982328, RefRangeEnd = 982334, XrefRangeStart = 982328, XrefRangeEnd = 982334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseRangeOCGenerator(IRandom random, double rangeMin, double rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOCGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000A5E RID: 2654 RVA: 0x000446BC File Offset: 0x000428BC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982343, XrefRangeEnd = 982344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000A5F RID: 2655 RVA: 0x0004470C File Offset: 0x0004290C
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseRangeOCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "PreciseRangeOCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOCGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOCGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOCGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOCGenerator>.NativeClassPtr, 100664871);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOCGenerator>.NativeClassPtr, 100664872);
				}

				// Token: 0x06000A60 RID: 2656 RVA: 0x0004377B File Offset: 0x0004197B
				public PreciseRangeOCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000CB RID: 203
				// (get) Token: 0x06000A61 RID: 2657 RVA: 0x00044774 File Offset: 0x00042974
				// (set) Token: 0x06000A62 RID: 2658 RVA: 0x0004479C File Offset: 0x0004299C
				public unsafe double _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOCGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeOCGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x040007BA RID: 1978
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x040007BB RID: 1979
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0;

				// Token: 0x040007BC RID: 1980
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001CD RID: 461
			public class PreciseRangeZOCGenerator : RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000A63 RID: 2659 RVA: 0x000447C0 File Offset: 0x000429C0
				[CallerCount(6)]
				[CachedScanResults(RefRangeStart = 982336, RefRangeEnd = 982342, XrefRangeStart = 982336, XrefRangeEnd = 982342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseRangeZOCGenerator(IRandom random, double rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZOCGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000A64 RID: 2660 RVA: 0x00044838 File Offset: 0x00042A38
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982344, XrefRangeEnd = 982345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000A65 RID: 2661 RVA: 0x00044888 File Offset: 0x00042A88
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseRangeZOCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZOCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "PreciseRangeZOCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZOCGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZOCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZOCGenerator>.NativeClassPtr, 100664873);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZOCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZOCGenerator>.NativeClassPtr, 100664874);
				}

				// Token: 0x06000A66 RID: 2662 RVA: 0x0004377B File Offset: 0x0004197B
				public PreciseRangeZOCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040007BD RID: 1981
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0;

				// Token: 0x040007BE RID: 1982
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001CE RID: 462
			public class PreciseRangeCCGenerator : RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000A67 RID: 2663 RVA: 0x000448DC File Offset: 0x00042ADC
				[CallerCount(6)]
				[CachedScanResults(RefRangeStart = 982328, RefRangeEnd = 982334, XrefRangeStart = 982328, XrefRangeEnd = 982334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseRangeCCGenerator(IRandom random, double rangeMin, double rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCCGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000A68 RID: 2664 RVA: 0x00044964 File Offset: 0x00042B64
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982345, XrefRangeEnd = 982346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000A69 RID: 2665 RVA: 0x000449B4 File Offset: 0x00042BB4
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseRangeCCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "PreciseRangeCCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCCGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCCGenerator.NativeFieldInfoPtr__rangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCCGenerator>.NativeClassPtr, "_rangeMin");
					RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCCGenerator>.NativeClassPtr, 100664875);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCCGenerator>.NativeClassPtr, 100664876);
				}

				// Token: 0x06000A6A RID: 2666 RVA: 0x0004377B File Offset: 0x0004197B
				public PreciseRangeCCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170000CC RID: 204
				// (get) Token: 0x06000A6B RID: 2667 RVA: 0x00044A1C File Offset: 0x00042C1C
				// (set) Token: 0x06000A6C RID: 2668 RVA: 0x00044A44 File Offset: 0x00042C44
				public unsafe double _rangeMin
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCCGenerator.NativeFieldInfoPtr__rangeMin);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeCCGenerator.NativeFieldInfoPtr__rangeMin)) = value;
					}
				}

				// Token: 0x040007BF RID: 1983
				private static readonly IntPtr NativeFieldInfoPtr__rangeMin;

				// Token: 0x040007C0 RID: 1984
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0;

				// Token: 0x040007C1 RID: 1985
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}

			// Token: 0x020001CF RID: 463
			public class PreciseRangeZCCGenerator : RandomRangeGenerator.DoubleRangeGenerator.RangeGeneratorBase
			{
				// Token: 0x06000A6D RID: 2669 RVA: 0x00044A68 File Offset: 0x00042C68
				[CallerCount(6)]
				[CachedScanResults(RefRangeStart = 982336, RefRangeEnd = 982342, XrefRangeStart = 982336, XrefRangeEnd = 982342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PreciseRangeZCCGenerator(IRandom random, double rangeMax)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZCCGenerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000A6E RID: 2670 RVA: 0x00044AE0 File Offset: 0x00042CE0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982346, XrefRangeEnd = 982347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual double Next()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000A6F RID: 2671 RVA: 0x00044B30 File Offset: 0x00042D30
				// Note: this type is marked as 'beforefieldinit'.
				static PreciseRangeZCCGenerator()
				{
					Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZCCGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator>.NativeClassPtr, "PreciseRangeZCCGenerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZCCGenerator>.NativeClassPtr);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZCCGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZCCGenerator>.NativeClassPtr, 100664877);
					RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZCCGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRangeGenerator.DoubleRangeGenerator.PreciseRangeZCCGenerator>.NativeClassPtr, 100664878);
				}

				// Token: 0x06000A70 RID: 2672 RVA: 0x0004377B File Offset: 0x0004197B
				public PreciseRangeZCCGenerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040007C2 RID: 1986
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0;

				// Token: 0x040007C3 RID: 1987
				private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
			}
		}
	}
}
