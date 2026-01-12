using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using MakeIt.Random.Detail;

namespace MakeIt.Random
{
	// Token: 0x0200020C RID: 524
	public static class RandomSignOrZero : Object
	{
		// Token: 0x06000CAC RID: 3244 RVA: 0x000511A8 File Offset: 0x0004F3A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984555, XrefRangeEnd = 984558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OneOrZero(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_OneOrZero_Public_Static_Int32_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x00051200 File Offset: 0x0004F400
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984558, XrefRangeEnd = 984562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeOneOrZeroGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeOneOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
			}
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x00051260 File Offset: 0x0004F460
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984562, XrefRangeEnd = 984565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Sign(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_Sign_Public_Static_Int32_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x000512B8 File Offset: 0x0004F4B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984565, XrefRangeEnd = 984569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
			}
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x00051318 File Offset: 0x0004F518
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984569, XrefRangeEnd = 984572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SignOrZero(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_SignOrZero_Public_Static_Int32_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x00051370 File Offset: 0x0004F570
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984572, XrefRangeEnd = 984576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignOrZeroGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
			}
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x000513D0 File Offset: 0x0004F5D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984576, XrefRangeEnd = 984577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OneOrZero(this IRandom random, int ratioOne, int ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioOne;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_OneOrZero_Public_Static_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x00051450 File Offset: 0x0004F650
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984577, XrefRangeEnd = 984583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeOneOrZeroGenerator(this IRandom random, int ratioOne, int ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioOne;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeOneOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x000514D4 File Offset: 0x0004F6D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984583, XrefRangeEnd = 984584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OneOrZero(this IRandom random, uint ratioOne, uint ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioOne;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_OneOrZero_Public_Static_Int32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x00051554 File Offset: 0x0004F754
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984584, XrefRangeEnd = 984590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeOneOrZeroGenerator(this IRandom random, uint ratioOne, uint ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioOne;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeOneOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x000515D8 File Offset: 0x0004F7D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984590, XrefRangeEnd = 984591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OneOrZero(this IRandom random, long ratioOne, long ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioOne;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_OneOrZero_Public_Static_Int32_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x00051658 File Offset: 0x0004F858
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984591, XrefRangeEnd = 984597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeOneOrZeroGenerator(this IRandom random, long ratioOne, long ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioOne;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeOneOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x000516DC File Offset: 0x0004F8DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984597, XrefRangeEnd = 984598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OneOrZero(this IRandom random, ulong ratioOne, ulong ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioOne;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_OneOrZero_Public_Static_Int32_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x0005175C File Offset: 0x0004F95C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984598, XrefRangeEnd = 984604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeOneOrZeroGenerator(this IRandom random, ulong ratioOne, ulong ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioOne;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeOneOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x000517E0 File Offset: 0x0004F9E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984604, XrefRangeEnd = 984605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OneOrZero(this IRandom random, float ratioOne, float ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioOne;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_OneOrZero_Public_Static_Int32_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x00051860 File Offset: 0x0004FA60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984605, XrefRangeEnd = 984611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeOneOrZeroGenerator(this IRandom random, float ratioOne, float ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioOne;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeOneOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x000518E4 File Offset: 0x0004FAE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984611, XrefRangeEnd = 984612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OneOrZero(this IRandom random, double ratioOne, double ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioOne;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_OneOrZero_Public_Static_Int32_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x00051964 File Offset: 0x0004FB64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984612, XrefRangeEnd = 984618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeOneOrZeroGenerator(this IRandom random, double ratioOne, double ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioOne;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeOneOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x000519E8 File Offset: 0x0004FBE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984618, XrefRangeEnd = 984619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Sign(this IRandom random, int ratioPositive, int ratioNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_Sign_Public_Static_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x00051A68 File Offset: 0x0004FC68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984619, XrefRangeEnd = 984625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignGenerator(this IRandom random, int ratioPositive, int ratioNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x00051AEC File Offset: 0x0004FCEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984625, XrefRangeEnd = 984626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Sign(this IRandom random, uint ratioPositive, uint ratioNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_Sign_Public_Static_Int32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x00051B6C File Offset: 0x0004FD6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984626, XrefRangeEnd = 984632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignGenerator(this IRandom random, uint ratioPositive, uint ratioNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x00051BF0 File Offset: 0x0004FDF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984632, XrefRangeEnd = 984633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Sign(this IRandom random, long ratioPositive, long ratioNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_Sign_Public_Static_Int32_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x00051C70 File Offset: 0x0004FE70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984633, XrefRangeEnd = 984639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignGenerator(this IRandom random, long ratioPositive, long ratioNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x00051CF4 File Offset: 0x0004FEF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984639, XrefRangeEnd = 984640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Sign(this IRandom random, ulong ratioPositive, ulong ratioNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_Sign_Public_Static_Int32_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x00051D74 File Offset: 0x0004FF74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984640, XrefRangeEnd = 984646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignGenerator(this IRandom random, ulong ratioPositive, ulong ratioNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x00051DF8 File Offset: 0x0004FFF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984646, XrefRangeEnd = 984647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Sign(this IRandom random, float ratioPositive, float ratioNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_Sign_Public_Static_Int32_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x00051E78 File Offset: 0x00050078
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984647, XrefRangeEnd = 984653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignGenerator(this IRandom random, float ratioPositive, float ratioNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x00051EFC File Offset: 0x000500FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984653, XrefRangeEnd = 984654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Sign(this IRandom random, double ratioPositive, double ratioNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_Sign_Public_Static_Int32_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x00051F7C File Offset: 0x0005017C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984654, XrefRangeEnd = 984660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignGenerator(this IRandom random, double ratioPositive, double ratioNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x00052000 File Offset: 0x00050200
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984660, XrefRangeEnd = 984661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SignOrZero(this IRandom random, int ratioPositive, int ratioNegative, int ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_SignOrZero_Public_Static_Int32_IRandom_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x00052094 File Offset: 0x00050294
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984661, XrefRangeEnd = 984667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignOrZeroGenerator(this IRandom random, int ratioPositive, int ratioNegative, int ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x0005212C File Offset: 0x0005032C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984667, XrefRangeEnd = 984668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SignOrZero(this IRandom random, uint ratioPositive, uint ratioNegative, uint ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_SignOrZero_Public_Static_Int32_IRandom_UInt32_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x000521C0 File Offset: 0x000503C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984668, XrefRangeEnd = 984674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignOrZeroGenerator(this IRandom random, uint ratioPositive, uint ratioNegative, uint ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x00052258 File Offset: 0x00050458
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984674, XrefRangeEnd = 984675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SignOrZero(this IRandom random, long ratioPositive, long ratioNegative, long ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_SignOrZero_Public_Static_Int32_IRandom_Int64_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x000522EC File Offset: 0x000504EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984675, XrefRangeEnd = 984681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignOrZeroGenerator(this IRandom random, long ratioPositive, long ratioNegative, long ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x00052384 File Offset: 0x00050584
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984681, XrefRangeEnd = 984682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SignOrZero(this IRandom random, ulong ratioPositive, ulong ratioNegative, ulong ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_SignOrZero_Public_Static_Int32_IRandom_UInt64_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x00052418 File Offset: 0x00050618
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984682, XrefRangeEnd = 984688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignOrZeroGenerator(this IRandom random, ulong ratioPositive, ulong ratioNegative, ulong ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x000524B0 File Offset: 0x000506B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984688, XrefRangeEnd = 984689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SignOrZero(this IRandom random, float ratioPositive, float ratioNegative, float ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_SignOrZero_Public_Static_Int32_IRandom_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x00052544 File Offset: 0x00050744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984689, XrefRangeEnd = 984695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignOrZeroGenerator(this IRandom random, float ratioPositive, float ratioNegative, float ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x000525DC File Offset: 0x000507DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984695, XrefRangeEnd = 984696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SignOrZero(this IRandom random, double ratioPositive, double ratioNegative, double ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_SignOrZero_Public_Static_Int32_IRandom_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x00052670 File Offset: 0x00050870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984696, XrefRangeEnd = 984702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignOrZeroGenerator(this IRandom random, double ratioPositive, double ratioNegative, double ratioZero)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioZero;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x00052708 File Offset: 0x00050908
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984702, XrefRangeEnd = 984703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OneProbability(this IRandom random, int numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x00052774 File Offset: 0x00050974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984703, XrefRangeEnd = 984709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeOneProbabilityGenerator(this IRandom random, int numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x000527E8 File Offset: 0x000509E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984709, XrefRangeEnd = 984710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OneProbability(this IRandom random, uint numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x00052854 File Offset: 0x00050A54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984710, XrefRangeEnd = 984716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeOneProbabilityGenerator(this IRandom random, uint numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x000528C8 File Offset: 0x00050AC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984716, XrefRangeEnd = 984717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OneProbability(this IRandom random, long numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x00052934 File Offset: 0x00050B34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984717, XrefRangeEnd = 984723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeOneProbabilityGenerator(this IRandom random, long numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x000529A8 File Offset: 0x00050BA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984723, XrefRangeEnd = 984724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OneProbability(this IRandom random, ulong numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x00052A14 File Offset: 0x00050C14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984724, XrefRangeEnd = 984730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeOneProbabilityGenerator(this IRandom random, ulong numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x00052A88 File Offset: 0x00050C88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984730, XrefRangeEnd = 984731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OneProbability(this IRandom random, float probability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x00052AF4 File Offset: 0x00050CF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984731, XrefRangeEnd = 984737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeOneProbabilityGenerator(this IRandom random, float probability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x00052B68 File Offset: 0x00050D68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984737, XrefRangeEnd = 984738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OneProbability(this IRandom random, double probability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x00052BD4 File Offset: 0x00050DD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984738, XrefRangeEnd = 984744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeOneProbabilityGenerator(this IRandom random, double probability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x00052C48 File Offset: 0x00050E48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984744, XrefRangeEnd = 984745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OneProbability(this IRandom random, int numerator, int denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x00052CC8 File Offset: 0x00050EC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984745, XrefRangeEnd = 984751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeOneProbabilityGenerator(this IRandom random, int numerator, int denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x00052D4C File Offset: 0x00050F4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984751, XrefRangeEnd = 984752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OneProbability(this IRandom random, uint numerator, uint denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x00052DCC File Offset: 0x00050FCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984752, XrefRangeEnd = 984758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeOneProbabilityGenerator(this IRandom random, uint numerator, uint denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x00052E50 File Offset: 0x00051050
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984758, XrefRangeEnd = 984759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OneProbability(this IRandom random, long numerator, long denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x00052ED0 File Offset: 0x000510D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984759, XrefRangeEnd = 984765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeOneProbabilityGenerator(this IRandom random, long numerator, long denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x00052F54 File Offset: 0x00051154
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984765, XrefRangeEnd = 984766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OneProbability(this IRandom random, ulong numerator, ulong denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x00052FD4 File Offset: 0x000511D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984766, XrefRangeEnd = 984772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeOneProbabilityGenerator(this IRandom random, ulong numerator, ulong denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x00053058 File Offset: 0x00051258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984772, XrefRangeEnd = 984773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OneProbability(this IRandom random, float numerator, float denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x000530D8 File Offset: 0x000512D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984773, XrefRangeEnd = 984779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeOneProbabilityGenerator(this IRandom random, float numerator, float denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x0005315C File Offset: 0x0005135C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984779, XrefRangeEnd = 984780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OneProbability(this IRandom random, double numerator, double denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x000531DC File Offset: 0x000513DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984780, XrefRangeEnd = 984786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeOneProbabilityGenerator(this IRandom random, double numerator, double denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x00053260 File Offset: 0x00051460
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984786, XrefRangeEnd = 984787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ZeroProbability(this IRandom random, int numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x000532CC File Offset: 0x000514CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984787, XrefRangeEnd = 984793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeZeroProbabilityGenerator(this IRandom random, int numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x00053340 File Offset: 0x00051540
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984793, XrefRangeEnd = 984794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ZeroProbability(this IRandom random, uint numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x000533AC File Offset: 0x000515AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984794, XrefRangeEnd = 984800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeZeroProbabilityGenerator(this IRandom random, uint numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x00053420 File Offset: 0x00051620
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984800, XrefRangeEnd = 984801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ZeroProbability(this IRandom random, long numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x0005348C File Offset: 0x0005168C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984801, XrefRangeEnd = 984807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeZeroProbabilityGenerator(this IRandom random, long numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x00053500 File Offset: 0x00051700
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984807, XrefRangeEnd = 984808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ZeroProbability(this IRandom random, ulong numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x0005356C File Offset: 0x0005176C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984808, XrefRangeEnd = 984814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeZeroProbabilityGenerator(this IRandom random, ulong numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x000535E0 File Offset: 0x000517E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984814, XrefRangeEnd = 984815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ZeroProbability(this IRandom random, float probability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x0005364C File Offset: 0x0005184C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984815, XrefRangeEnd = 984821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeZeroProbabilityGenerator(this IRandom random, float probability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x000536C0 File Offset: 0x000518C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984821, XrefRangeEnd = 984822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ZeroProbability(this IRandom random, double probability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x0005372C File Offset: 0x0005192C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984822, XrefRangeEnd = 984828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeZeroProbabilityGenerator(this IRandom random, double probability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x000537A0 File Offset: 0x000519A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984828, XrefRangeEnd = 984829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ZeroProbability(this IRandom random, int numerator, int denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x00053820 File Offset: 0x00051A20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984829, XrefRangeEnd = 984835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeZeroProbabilityGenerator(this IRandom random, int numerator, int denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x000538A4 File Offset: 0x00051AA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984835, XrefRangeEnd = 984836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ZeroProbability(this IRandom random, uint numerator, uint denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x00053924 File Offset: 0x00051B24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984836, XrefRangeEnd = 984842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeZeroProbabilityGenerator(this IRandom random, uint numerator, uint denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x000539A8 File Offset: 0x00051BA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984842, XrefRangeEnd = 984843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ZeroProbability(this IRandom random, long numerator, long denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x00053A28 File Offset: 0x00051C28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984843, XrefRangeEnd = 984849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeZeroProbabilityGenerator(this IRandom random, long numerator, long denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x00053AAC File Offset: 0x00051CAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984849, XrefRangeEnd = 984850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ZeroProbability(this IRandom random, ulong numerator, ulong denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x00053B2C File Offset: 0x00051D2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984850, XrefRangeEnd = 984856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeZeroProbabilityGenerator(this IRandom random, ulong numerator, ulong denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x00053BB0 File Offset: 0x00051DB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984856, XrefRangeEnd = 984857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ZeroProbability(this IRandom random, float numerator, float denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x00053C30 File Offset: 0x00051E30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984857, XrefRangeEnd = 984863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeZeroProbabilityGenerator(this IRandom random, float numerator, float denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x00053CB4 File Offset: 0x00051EB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984863, XrefRangeEnd = 984864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ZeroProbability(this IRandom random, double numerator, double denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x00053D34 File Offset: 0x00051F34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984864, XrefRangeEnd = 984870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeZeroProbabilityGenerator(this IRandom random, double numerator, double denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x00053DB8 File Offset: 0x00051FB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984870, XrefRangeEnd = 984871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int PositiveProbability(this IRandom random, int numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x00053E24 File Offset: 0x00052024
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984871, XrefRangeEnd = 984877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakePositiveProbabilityGenerator(this IRandom random, int numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x00053E98 File Offset: 0x00052098
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984877, XrefRangeEnd = 984878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int PositiveProbability(this IRandom random, uint numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x00053F04 File Offset: 0x00052104
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984878, XrefRangeEnd = 984884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakePositiveProbabilityGenerator(this IRandom random, uint numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x00053F78 File Offset: 0x00052178
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984884, XrefRangeEnd = 984885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int PositiveProbability(this IRandom random, long numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x00053FE4 File Offset: 0x000521E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984885, XrefRangeEnd = 984891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakePositiveProbabilityGenerator(this IRandom random, long numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x00054058 File Offset: 0x00052258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984891, XrefRangeEnd = 984892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int PositiveProbability(this IRandom random, ulong numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x000540C4 File Offset: 0x000522C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984892, XrefRangeEnd = 984898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakePositiveProbabilityGenerator(this IRandom random, ulong numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x00054138 File Offset: 0x00052338
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984898, XrefRangeEnd = 984899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int PositiveProbability(this IRandom random, float probability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x000541A4 File Offset: 0x000523A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984899, XrefRangeEnd = 984905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakePositiveProbabilityGenerator(this IRandom random, float probability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x00054218 File Offset: 0x00052418
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984905, XrefRangeEnd = 984906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int PositiveProbability(this IRandom random, double probability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x00054284 File Offset: 0x00052484
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984906, XrefRangeEnd = 984912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakePositiveProbabilityGenerator(this IRandom random, double probability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x000542F8 File Offset: 0x000524F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984912, XrefRangeEnd = 984913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int PositiveProbability(this IRandom random, int numerator, int denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x00054378 File Offset: 0x00052578
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984913, XrefRangeEnd = 984919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakePositiveProbabilityGenerator(this IRandom random, int numerator, int denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x000543FC File Offset: 0x000525FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984919, XrefRangeEnd = 984920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int PositiveProbability(this IRandom random, uint numerator, uint denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x0005447C File Offset: 0x0005267C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984920, XrefRangeEnd = 984926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakePositiveProbabilityGenerator(this IRandom random, uint numerator, uint denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x00054500 File Offset: 0x00052700
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984926, XrefRangeEnd = 984927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int PositiveProbability(this IRandom random, long numerator, long denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x00054580 File Offset: 0x00052780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984927, XrefRangeEnd = 984933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakePositiveProbabilityGenerator(this IRandom random, long numerator, long denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x00054604 File Offset: 0x00052804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984933, XrefRangeEnd = 984934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int PositiveProbability(this IRandom random, ulong numerator, ulong denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x00054684 File Offset: 0x00052884
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984934, XrefRangeEnd = 984940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakePositiveProbabilityGenerator(this IRandom random, ulong numerator, ulong denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x00054708 File Offset: 0x00052908
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984940, XrefRangeEnd = 984941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int PositiveProbability(this IRandom random, float numerator, float denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x00054788 File Offset: 0x00052988
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984941, XrefRangeEnd = 984947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakePositiveProbabilityGenerator(this IRandom random, float numerator, float denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x0005480C File Offset: 0x00052A0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984947, XrefRangeEnd = 984948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int PositiveProbability(this IRandom random, double numerator, double denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x0005488C File Offset: 0x00052A8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984948, XrefRangeEnd = 984954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakePositiveProbabilityGenerator(this IRandom random, double numerator, double denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x00054910 File Offset: 0x00052B10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984954, XrefRangeEnd = 984955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NegativeProbability(this IRandom random, int numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x0005497C File Offset: 0x00052B7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984955, XrefRangeEnd = 984961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeNegativeProbabilityGenerator(this IRandom random, int numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x000549F0 File Offset: 0x00052BF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984961, XrefRangeEnd = 984962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NegativeProbability(this IRandom random, uint numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x00054A5C File Offset: 0x00052C5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984962, XrefRangeEnd = 984968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeNegativeProbabilityGenerator(this IRandom random, uint numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x00054AD0 File Offset: 0x00052CD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984968, XrefRangeEnd = 984969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NegativeProbability(this IRandom random, long numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x00054B3C File Offset: 0x00052D3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984969, XrefRangeEnd = 984975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeNegativeProbabilityGenerator(this IRandom random, long numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x00054BB0 File Offset: 0x00052DB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984975, XrefRangeEnd = 984976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NegativeProbability(this IRandom random, ulong numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x00054C1C File Offset: 0x00052E1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984976, XrefRangeEnd = 984982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeNegativeProbabilityGenerator(this IRandom random, ulong numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x00054C90 File Offset: 0x00052E90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984982, XrefRangeEnd = 984983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NegativeProbability(this IRandom random, float probability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x00054CFC File Offset: 0x00052EFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984983, XrefRangeEnd = 984989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeNegativeProbabilityGenerator(this IRandom random, float probability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D28 RID: 3368 RVA: 0x00054D70 File Offset: 0x00052F70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984989, XrefRangeEnd = 984990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NegativeProbability(this IRandom random, double probability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x00054DDC File Offset: 0x00052FDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984990, XrefRangeEnd = 984996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeNegativeProbabilityGenerator(this IRandom random, double probability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x00054E50 File Offset: 0x00053050
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984996, XrefRangeEnd = 984997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NegativeProbability(this IRandom random, int numerator, int denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D2B RID: 3371 RVA: 0x00054ED0 File Offset: 0x000530D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984997, XrefRangeEnd = 985003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeNegativeProbabilityGenerator(this IRandom random, int numerator, int denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x00054F54 File Offset: 0x00053154
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985003, XrefRangeEnd = 985004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NegativeProbability(this IRandom random, uint numerator, uint denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x00054FD4 File Offset: 0x000531D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985004, XrefRangeEnd = 985010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeNegativeProbabilityGenerator(this IRandom random, uint numerator, uint denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x00055058 File Offset: 0x00053258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985010, XrefRangeEnd = 985011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NegativeProbability(this IRandom random, long numerator, long denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x000550D8 File Offset: 0x000532D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985011, XrefRangeEnd = 985017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeNegativeProbabilityGenerator(this IRandom random, long numerator, long denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x0005515C File Offset: 0x0005335C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985017, XrefRangeEnd = 985018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NegativeProbability(this IRandom random, ulong numerator, ulong denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x000551DC File Offset: 0x000533DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985018, XrefRangeEnd = 985024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeNegativeProbabilityGenerator(this IRandom random, ulong numerator, ulong denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x00055260 File Offset: 0x00053460
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985024, XrefRangeEnd = 985025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NegativeProbability(this IRandom random, float numerator, float denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x000552E0 File Offset: 0x000534E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985025, XrefRangeEnd = 985031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeNegativeProbabilityGenerator(this IRandom random, float numerator, float denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x00055364 File Offset: 0x00053564
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985031, XrefRangeEnd = 985032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NegativeProbability(this IRandom random, double numerator, double denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x000553E4 File Offset: 0x000535E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985032, XrefRangeEnd = 985038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeNegativeProbabilityGenerator(this IRandom random, double numerator, double denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x00055468 File Offset: 0x00053668
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985038, XrefRangeEnd = 985039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SignProbability(this IRandom random, int numeratorPositive, int numeratorNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x000554E8 File Offset: 0x000536E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985039, XrefRangeEnd = 985045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignProbabilityGenerator(this IRandom random, int numeratorPositive, int numeratorNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x0005556C File Offset: 0x0005376C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985045, XrefRangeEnd = 985046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SignProbability(this IRandom random, uint numeratorPositive, uint numeratorNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x000555EC File Offset: 0x000537EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985046, XrefRangeEnd = 985052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignProbabilityGenerator(this IRandom random, uint numeratorPositive, uint numeratorNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x00055670 File Offset: 0x00053870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985052, XrefRangeEnd = 985053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SignProbability(this IRandom random, long numeratorPositive, long numeratorNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x000556F0 File Offset: 0x000538F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985053, XrefRangeEnd = 985059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignProbabilityGenerator(this IRandom random, long numeratorPositive, long numeratorNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x00055774 File Offset: 0x00053974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985059, XrefRangeEnd = 985060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SignProbability(this IRandom random, ulong numeratorPositive, ulong numeratorNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x000557F4 File Offset: 0x000539F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985060, XrefRangeEnd = 985066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignProbabilityGenerator(this IRandom random, ulong numeratorPositive, ulong numeratorNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x00055878 File Offset: 0x00053A78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985066, XrefRangeEnd = 985067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SignProbability(this IRandom random, float probabilityPositive, float probabilityNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probabilityPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probabilityNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x000558F8 File Offset: 0x00053AF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985067, XrefRangeEnd = 985073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignProbabilityGenerator(this IRandom random, float probabilityPositive, float probabilityNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probabilityPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probabilityNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x0005597C File Offset: 0x00053B7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985073, XrefRangeEnd = 985074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SignProbability(this IRandom random, double probabilityPositive, double probabilityNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probabilityPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probabilityNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x000559FC File Offset: 0x00053BFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985074, XrefRangeEnd = 985080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignProbabilityGenerator(this IRandom random, double probabilityPositive, double probabilityNegative)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probabilityPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probabilityNegative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x00055A80 File Offset: 0x00053C80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985080, XrefRangeEnd = 985081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SignProbability(this IRandom random, int numeratorPositive, int numeratorNegative, int denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x00055B14 File Offset: 0x00053D14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985081, XrefRangeEnd = 985087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignProbabilityGenerator(this IRandom random, int numeratorPositive, int numeratorNegative, int denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x00055BAC File Offset: 0x00053DAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985087, XrefRangeEnd = 985088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SignProbability(this IRandom random, uint numeratorPositive, uint numeratorNegative, uint denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_UInt32_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x00055C40 File Offset: 0x00053E40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985088, XrefRangeEnd = 985094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignProbabilityGenerator(this IRandom random, uint numeratorPositive, uint numeratorNegative, uint denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x00055CD8 File Offset: 0x00053ED8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985094, XrefRangeEnd = 985095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SignProbability(this IRandom random, long numeratorPositive, long numeratorNegative, long denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Int64_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x00055D6C File Offset: 0x00053F6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985095, XrefRangeEnd = 985101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignProbabilityGenerator(this IRandom random, long numeratorPositive, long numeratorNegative, long denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x00055E04 File Offset: 0x00054004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985101, XrefRangeEnd = 985102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SignProbability(this IRandom random, ulong numeratorPositive, ulong numeratorNegative, ulong denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_UInt64_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x00055E98 File Offset: 0x00054098
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985102, XrefRangeEnd = 985108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignProbabilityGenerator(this IRandom random, ulong numeratorPositive, ulong numeratorNegative, ulong denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x00055F30 File Offset: 0x00054130
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985108, XrefRangeEnd = 985109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SignProbability(this IRandom random, float numeratorPositive, float numeratorNegative, float denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x00055FC4 File Offset: 0x000541C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985109, XrefRangeEnd = 985115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignProbabilityGenerator(this IRandom random, float numeratorPositive, float numeratorNegative, float denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x0005605C File Offset: 0x0005425C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985115, XrefRangeEnd = 985116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SignProbability(this IRandom random, double numeratorPositive, double numeratorNegative, double denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x000560F0 File Offset: 0x000542F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985116, XrefRangeEnd = 985122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeSignProbabilityGenerator(this IRandom random, double numeratorPositive, double numeratorNegative, double denominator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x00056188 File Offset: 0x00054388
		// Note: this type is marked as 'beforefieldinit'.
		static RandomSignOrZero()
		{
			Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "RandomSignOrZero");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr);
			RandomSignOrZero.NativeMethodInfoPtr_OneOrZero_Public_Static_Int32_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665092);
			RandomSignOrZero.NativeMethodInfoPtr_MakeOneOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665093);
			RandomSignOrZero.NativeMethodInfoPtr_Sign_Public_Static_Int32_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665094);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665095);
			RandomSignOrZero.NativeMethodInfoPtr_SignOrZero_Public_Static_Int32_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665096);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665097);
			RandomSignOrZero.NativeMethodInfoPtr_OneOrZero_Public_Static_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665098);
			RandomSignOrZero.NativeMethodInfoPtr_MakeOneOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665099);
			RandomSignOrZero.NativeMethodInfoPtr_OneOrZero_Public_Static_Int32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665100);
			RandomSignOrZero.NativeMethodInfoPtr_MakeOneOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665101);
			RandomSignOrZero.NativeMethodInfoPtr_OneOrZero_Public_Static_Int32_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665102);
			RandomSignOrZero.NativeMethodInfoPtr_MakeOneOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665103);
			RandomSignOrZero.NativeMethodInfoPtr_OneOrZero_Public_Static_Int32_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665104);
			RandomSignOrZero.NativeMethodInfoPtr_MakeOneOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665105);
			RandomSignOrZero.NativeMethodInfoPtr_OneOrZero_Public_Static_Int32_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665106);
			RandomSignOrZero.NativeMethodInfoPtr_MakeOneOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665107);
			RandomSignOrZero.NativeMethodInfoPtr_OneOrZero_Public_Static_Int32_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665108);
			RandomSignOrZero.NativeMethodInfoPtr_MakeOneOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665109);
			RandomSignOrZero.NativeMethodInfoPtr_Sign_Public_Static_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665110);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665111);
			RandomSignOrZero.NativeMethodInfoPtr_Sign_Public_Static_Int32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665112);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665113);
			RandomSignOrZero.NativeMethodInfoPtr_Sign_Public_Static_Int32_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665114);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665115);
			RandomSignOrZero.NativeMethodInfoPtr_Sign_Public_Static_Int32_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665116);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665117);
			RandomSignOrZero.NativeMethodInfoPtr_Sign_Public_Static_Int32_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665118);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665119);
			RandomSignOrZero.NativeMethodInfoPtr_Sign_Public_Static_Int32_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665120);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665121);
			RandomSignOrZero.NativeMethodInfoPtr_SignOrZero_Public_Static_Int32_IRandom_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665122);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665123);
			RandomSignOrZero.NativeMethodInfoPtr_SignOrZero_Public_Static_Int32_IRandom_UInt32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665124);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665125);
			RandomSignOrZero.NativeMethodInfoPtr_SignOrZero_Public_Static_Int32_IRandom_Int64_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665126);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665127);
			RandomSignOrZero.NativeMethodInfoPtr_SignOrZero_Public_Static_Int32_IRandom_UInt64_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665128);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665129);
			RandomSignOrZero.NativeMethodInfoPtr_SignOrZero_Public_Static_Int32_IRandom_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665130);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665131);
			RandomSignOrZero.NativeMethodInfoPtr_SignOrZero_Public_Static_Int32_IRandom_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665132);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665133);
			RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665134);
			RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665135);
			RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665136);
			RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665137);
			RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665138);
			RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665139);
			RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665140);
			RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665141);
			RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665142);
			RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665143);
			RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665144);
			RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665145);
			RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665146);
			RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665147);
			RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665148);
			RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665149);
			RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665150);
			RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665151);
			RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665152);
			RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665153);
			RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665154);
			RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665155);
			RandomSignOrZero.NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665156);
			RandomSignOrZero.NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665157);
			RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665158);
			RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665159);
			RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665160);
			RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665161);
			RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665162);
			RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665163);
			RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665164);
			RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665165);
			RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665166);
			RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665167);
			RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665168);
			RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665169);
			RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665170);
			RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665171);
			RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665172);
			RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665173);
			RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665174);
			RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665175);
			RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665176);
			RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665177);
			RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665178);
			RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665179);
			RandomSignOrZero.NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665180);
			RandomSignOrZero.NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665181);
			RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665182);
			RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665183);
			RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665184);
			RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665185);
			RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665186);
			RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665187);
			RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665188);
			RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665189);
			RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665190);
			RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665191);
			RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665192);
			RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665193);
			RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665194);
			RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665195);
			RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665196);
			RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665197);
			RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665198);
			RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665199);
			RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665200);
			RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665201);
			RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665202);
			RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665203);
			RandomSignOrZero.NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665204);
			RandomSignOrZero.NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665205);
			RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665206);
			RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665207);
			RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665208);
			RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665209);
			RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665210);
			RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665211);
			RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665212);
			RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665213);
			RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665214);
			RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665215);
			RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665216);
			RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665217);
			RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665218);
			RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665219);
			RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665220);
			RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665221);
			RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665222);
			RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665223);
			RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665224);
			RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665225);
			RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665226);
			RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665227);
			RandomSignOrZero.NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665228);
			RandomSignOrZero.NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665229);
			RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665230);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665231);
			RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665232);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665233);
			RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665234);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665235);
			RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665236);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665237);
			RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665238);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665239);
			RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665240);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665241);
			RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665242);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665243);
			RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_UInt32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665244);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665245);
			RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Int64_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665246);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665247);
			RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_UInt64_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665248);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665249);
			RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665250);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665251);
			RandomSignOrZero.NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665252);
			RandomSignOrZero.NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, 100665253);
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x00002F24 File Offset: 0x00001124
		public RandomSignOrZero(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400095F RID: 2399
		private static readonly IntPtr NativeMethodInfoPtr_OneOrZero_Public_Static_Int32_IRandom_0;

		// Token: 0x04000960 RID: 2400
		private static readonly IntPtr NativeMethodInfoPtr_MakeOneOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_0;

		// Token: 0x04000961 RID: 2401
		private static readonly IntPtr NativeMethodInfoPtr_Sign_Public_Static_Int32_IRandom_0;

		// Token: 0x04000962 RID: 2402
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_0;

		// Token: 0x04000963 RID: 2403
		private static readonly IntPtr NativeMethodInfoPtr_SignOrZero_Public_Static_Int32_IRandom_0;

		// Token: 0x04000964 RID: 2404
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_0;

		// Token: 0x04000965 RID: 2405
		private static readonly IntPtr NativeMethodInfoPtr_OneOrZero_Public_Static_Int32_IRandom_Int32_Int32_0;

		// Token: 0x04000966 RID: 2406
		private static readonly IntPtr NativeMethodInfoPtr_MakeOneOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0;

		// Token: 0x04000967 RID: 2407
		private static readonly IntPtr NativeMethodInfoPtr_OneOrZero_Public_Static_Int32_IRandom_UInt32_UInt32_0;

		// Token: 0x04000968 RID: 2408
		private static readonly IntPtr NativeMethodInfoPtr_MakeOneOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_0;

		// Token: 0x04000969 RID: 2409
		private static readonly IntPtr NativeMethodInfoPtr_OneOrZero_Public_Static_Int32_IRandom_Int64_Int64_0;

		// Token: 0x0400096A RID: 2410
		private static readonly IntPtr NativeMethodInfoPtr_MakeOneOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_0;

		// Token: 0x0400096B RID: 2411
		private static readonly IntPtr NativeMethodInfoPtr_OneOrZero_Public_Static_Int32_IRandom_UInt64_UInt64_0;

		// Token: 0x0400096C RID: 2412
		private static readonly IntPtr NativeMethodInfoPtr_MakeOneOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_0;

		// Token: 0x0400096D RID: 2413
		private static readonly IntPtr NativeMethodInfoPtr_OneOrZero_Public_Static_Int32_IRandom_Single_Single_0;

		// Token: 0x0400096E RID: 2414
		private static readonly IntPtr NativeMethodInfoPtr_MakeOneOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_0;

		// Token: 0x0400096F RID: 2415
		private static readonly IntPtr NativeMethodInfoPtr_OneOrZero_Public_Static_Int32_IRandom_Double_Double_0;

		// Token: 0x04000970 RID: 2416
		private static readonly IntPtr NativeMethodInfoPtr_MakeOneOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_0;

		// Token: 0x04000971 RID: 2417
		private static readonly IntPtr NativeMethodInfoPtr_Sign_Public_Static_Int32_IRandom_Int32_Int32_0;

		// Token: 0x04000972 RID: 2418
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0;

		// Token: 0x04000973 RID: 2419
		private static readonly IntPtr NativeMethodInfoPtr_Sign_Public_Static_Int32_IRandom_UInt32_UInt32_0;

		// Token: 0x04000974 RID: 2420
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_0;

		// Token: 0x04000975 RID: 2421
		private static readonly IntPtr NativeMethodInfoPtr_Sign_Public_Static_Int32_IRandom_Int64_Int64_0;

		// Token: 0x04000976 RID: 2422
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_0;

		// Token: 0x04000977 RID: 2423
		private static readonly IntPtr NativeMethodInfoPtr_Sign_Public_Static_Int32_IRandom_UInt64_UInt64_0;

		// Token: 0x04000978 RID: 2424
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_0;

		// Token: 0x04000979 RID: 2425
		private static readonly IntPtr NativeMethodInfoPtr_Sign_Public_Static_Int32_IRandom_Single_Single_0;

		// Token: 0x0400097A RID: 2426
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_0;

		// Token: 0x0400097B RID: 2427
		private static readonly IntPtr NativeMethodInfoPtr_Sign_Public_Static_Int32_IRandom_Double_Double_0;

		// Token: 0x0400097C RID: 2428
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_0;

		// Token: 0x0400097D RID: 2429
		private static readonly IntPtr NativeMethodInfoPtr_SignOrZero_Public_Static_Int32_IRandom_Int32_Int32_Int32_0;

		// Token: 0x0400097E RID: 2430
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_Int32_0;

		// Token: 0x0400097F RID: 2431
		private static readonly IntPtr NativeMethodInfoPtr_SignOrZero_Public_Static_Int32_IRandom_UInt32_UInt32_UInt32_0;

		// Token: 0x04000980 RID: 2432
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_UInt32_0;

		// Token: 0x04000981 RID: 2433
		private static readonly IntPtr NativeMethodInfoPtr_SignOrZero_Public_Static_Int32_IRandom_Int64_Int64_Int64_0;

		// Token: 0x04000982 RID: 2434
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_Int64_0;

		// Token: 0x04000983 RID: 2435
		private static readonly IntPtr NativeMethodInfoPtr_SignOrZero_Public_Static_Int32_IRandom_UInt64_UInt64_UInt64_0;

		// Token: 0x04000984 RID: 2436
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_UInt64_0;

		// Token: 0x04000985 RID: 2437
		private static readonly IntPtr NativeMethodInfoPtr_SignOrZero_Public_Static_Int32_IRandom_Single_Single_Single_0;

		// Token: 0x04000986 RID: 2438
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_Single_0;

		// Token: 0x04000987 RID: 2439
		private static readonly IntPtr NativeMethodInfoPtr_SignOrZero_Public_Static_Int32_IRandom_Double_Double_Double_0;

		// Token: 0x04000988 RID: 2440
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignOrZeroGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_Double_0;

		// Token: 0x04000989 RID: 2441
		private static readonly IntPtr NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Int32_0;

		// Token: 0x0400098A RID: 2442
		private static readonly IntPtr NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0;

		// Token: 0x0400098B RID: 2443
		private static readonly IntPtr NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_UInt32_0;

		// Token: 0x0400098C RID: 2444
		private static readonly IntPtr NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_0;

		// Token: 0x0400098D RID: 2445
		private static readonly IntPtr NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Int64_0;

		// Token: 0x0400098E RID: 2446
		private static readonly IntPtr NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_0;

		// Token: 0x0400098F RID: 2447
		private static readonly IntPtr NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_UInt64_0;

		// Token: 0x04000990 RID: 2448
		private static readonly IntPtr NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_0;

		// Token: 0x04000991 RID: 2449
		private static readonly IntPtr NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Single_0;

		// Token: 0x04000992 RID: 2450
		private static readonly IntPtr NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_0;

		// Token: 0x04000993 RID: 2451
		private static readonly IntPtr NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Double_0;

		// Token: 0x04000994 RID: 2452
		private static readonly IntPtr NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_0;

		// Token: 0x04000995 RID: 2453
		private static readonly IntPtr NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Int32_Int32_0;

		// Token: 0x04000996 RID: 2454
		private static readonly IntPtr NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0;

		// Token: 0x04000997 RID: 2455
		private static readonly IntPtr NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_UInt32_UInt32_0;

		// Token: 0x04000998 RID: 2456
		private static readonly IntPtr NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_0;

		// Token: 0x04000999 RID: 2457
		private static readonly IntPtr NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Int64_Int64_0;

		// Token: 0x0400099A RID: 2458
		private static readonly IntPtr NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_0;

		// Token: 0x0400099B RID: 2459
		private static readonly IntPtr NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_UInt64_UInt64_0;

		// Token: 0x0400099C RID: 2460
		private static readonly IntPtr NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_0;

		// Token: 0x0400099D RID: 2461
		private static readonly IntPtr NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Single_Single_0;

		// Token: 0x0400099E RID: 2462
		private static readonly IntPtr NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_0;

		// Token: 0x0400099F RID: 2463
		private static readonly IntPtr NativeMethodInfoPtr_OneProbability_Public_Static_Int32_IRandom_Double_Double_0;

		// Token: 0x040009A0 RID: 2464
		private static readonly IntPtr NativeMethodInfoPtr_MakeOneProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_0;

		// Token: 0x040009A1 RID: 2465
		private static readonly IntPtr NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Int32_0;

		// Token: 0x040009A2 RID: 2466
		private static readonly IntPtr NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0;

		// Token: 0x040009A3 RID: 2467
		private static readonly IntPtr NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_UInt32_0;

		// Token: 0x040009A4 RID: 2468
		private static readonly IntPtr NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_0;

		// Token: 0x040009A5 RID: 2469
		private static readonly IntPtr NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Int64_0;

		// Token: 0x040009A6 RID: 2470
		private static readonly IntPtr NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_0;

		// Token: 0x040009A7 RID: 2471
		private static readonly IntPtr NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_UInt64_0;

		// Token: 0x040009A8 RID: 2472
		private static readonly IntPtr NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_0;

		// Token: 0x040009A9 RID: 2473
		private static readonly IntPtr NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Single_0;

		// Token: 0x040009AA RID: 2474
		private static readonly IntPtr NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_0;

		// Token: 0x040009AB RID: 2475
		private static readonly IntPtr NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Double_0;

		// Token: 0x040009AC RID: 2476
		private static readonly IntPtr NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_0;

		// Token: 0x040009AD RID: 2477
		private static readonly IntPtr NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Int32_Int32_0;

		// Token: 0x040009AE RID: 2478
		private static readonly IntPtr NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0;

		// Token: 0x040009AF RID: 2479
		private static readonly IntPtr NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_UInt32_UInt32_0;

		// Token: 0x040009B0 RID: 2480
		private static readonly IntPtr NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_0;

		// Token: 0x040009B1 RID: 2481
		private static readonly IntPtr NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Int64_Int64_0;

		// Token: 0x040009B2 RID: 2482
		private static readonly IntPtr NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_0;

		// Token: 0x040009B3 RID: 2483
		private static readonly IntPtr NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_UInt64_UInt64_0;

		// Token: 0x040009B4 RID: 2484
		private static readonly IntPtr NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_0;

		// Token: 0x040009B5 RID: 2485
		private static readonly IntPtr NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Single_Single_0;

		// Token: 0x040009B6 RID: 2486
		private static readonly IntPtr NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_0;

		// Token: 0x040009B7 RID: 2487
		private static readonly IntPtr NativeMethodInfoPtr_ZeroProbability_Public_Static_Int32_IRandom_Double_Double_0;

		// Token: 0x040009B8 RID: 2488
		private static readonly IntPtr NativeMethodInfoPtr_MakeZeroProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_0;

		// Token: 0x040009B9 RID: 2489
		private static readonly IntPtr NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Int32_0;

		// Token: 0x040009BA RID: 2490
		private static readonly IntPtr NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0;

		// Token: 0x040009BB RID: 2491
		private static readonly IntPtr NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_UInt32_0;

		// Token: 0x040009BC RID: 2492
		private static readonly IntPtr NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_0;

		// Token: 0x040009BD RID: 2493
		private static readonly IntPtr NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Int64_0;

		// Token: 0x040009BE RID: 2494
		private static readonly IntPtr NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_0;

		// Token: 0x040009BF RID: 2495
		private static readonly IntPtr NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_UInt64_0;

		// Token: 0x040009C0 RID: 2496
		private static readonly IntPtr NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_0;

		// Token: 0x040009C1 RID: 2497
		private static readonly IntPtr NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Single_0;

		// Token: 0x040009C2 RID: 2498
		private static readonly IntPtr NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_0;

		// Token: 0x040009C3 RID: 2499
		private static readonly IntPtr NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Double_0;

		// Token: 0x040009C4 RID: 2500
		private static readonly IntPtr NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_0;

		// Token: 0x040009C5 RID: 2501
		private static readonly IntPtr NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Int32_Int32_0;

		// Token: 0x040009C6 RID: 2502
		private static readonly IntPtr NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0;

		// Token: 0x040009C7 RID: 2503
		private static readonly IntPtr NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_UInt32_UInt32_0;

		// Token: 0x040009C8 RID: 2504
		private static readonly IntPtr NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_0;

		// Token: 0x040009C9 RID: 2505
		private static readonly IntPtr NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Int64_Int64_0;

		// Token: 0x040009CA RID: 2506
		private static readonly IntPtr NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_0;

		// Token: 0x040009CB RID: 2507
		private static readonly IntPtr NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_UInt64_UInt64_0;

		// Token: 0x040009CC RID: 2508
		private static readonly IntPtr NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_0;

		// Token: 0x040009CD RID: 2509
		private static readonly IntPtr NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Single_Single_0;

		// Token: 0x040009CE RID: 2510
		private static readonly IntPtr NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_0;

		// Token: 0x040009CF RID: 2511
		private static readonly IntPtr NativeMethodInfoPtr_PositiveProbability_Public_Static_Int32_IRandom_Double_Double_0;

		// Token: 0x040009D0 RID: 2512
		private static readonly IntPtr NativeMethodInfoPtr_MakePositiveProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_0;

		// Token: 0x040009D1 RID: 2513
		private static readonly IntPtr NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Int32_0;

		// Token: 0x040009D2 RID: 2514
		private static readonly IntPtr NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0;

		// Token: 0x040009D3 RID: 2515
		private static readonly IntPtr NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_UInt32_0;

		// Token: 0x040009D4 RID: 2516
		private static readonly IntPtr NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_0;

		// Token: 0x040009D5 RID: 2517
		private static readonly IntPtr NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Int64_0;

		// Token: 0x040009D6 RID: 2518
		private static readonly IntPtr NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_0;

		// Token: 0x040009D7 RID: 2519
		private static readonly IntPtr NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_UInt64_0;

		// Token: 0x040009D8 RID: 2520
		private static readonly IntPtr NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_0;

		// Token: 0x040009D9 RID: 2521
		private static readonly IntPtr NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Single_0;

		// Token: 0x040009DA RID: 2522
		private static readonly IntPtr NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_0;

		// Token: 0x040009DB RID: 2523
		private static readonly IntPtr NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Double_0;

		// Token: 0x040009DC RID: 2524
		private static readonly IntPtr NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_0;

		// Token: 0x040009DD RID: 2525
		private static readonly IntPtr NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Int32_Int32_0;

		// Token: 0x040009DE RID: 2526
		private static readonly IntPtr NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0;

		// Token: 0x040009DF RID: 2527
		private static readonly IntPtr NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_UInt32_UInt32_0;

		// Token: 0x040009E0 RID: 2528
		private static readonly IntPtr NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_0;

		// Token: 0x040009E1 RID: 2529
		private static readonly IntPtr NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Int64_Int64_0;

		// Token: 0x040009E2 RID: 2530
		private static readonly IntPtr NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_0;

		// Token: 0x040009E3 RID: 2531
		private static readonly IntPtr NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_UInt64_UInt64_0;

		// Token: 0x040009E4 RID: 2532
		private static readonly IntPtr NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_0;

		// Token: 0x040009E5 RID: 2533
		private static readonly IntPtr NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Single_Single_0;

		// Token: 0x040009E6 RID: 2534
		private static readonly IntPtr NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_0;

		// Token: 0x040009E7 RID: 2535
		private static readonly IntPtr NativeMethodInfoPtr_NegativeProbability_Public_Static_Int32_IRandom_Double_Double_0;

		// Token: 0x040009E8 RID: 2536
		private static readonly IntPtr NativeMethodInfoPtr_MakeNegativeProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_0;

		// Token: 0x040009E9 RID: 2537
		private static readonly IntPtr NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Int32_Int32_0;

		// Token: 0x040009EA RID: 2538
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_0;

		// Token: 0x040009EB RID: 2539
		private static readonly IntPtr NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_UInt32_UInt32_0;

		// Token: 0x040009EC RID: 2540
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_0;

		// Token: 0x040009ED RID: 2541
		private static readonly IntPtr NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Int64_Int64_0;

		// Token: 0x040009EE RID: 2542
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_0;

		// Token: 0x040009EF RID: 2543
		private static readonly IntPtr NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_UInt64_UInt64_0;

		// Token: 0x040009F0 RID: 2544
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_0;

		// Token: 0x040009F1 RID: 2545
		private static readonly IntPtr NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Single_Single_0;

		// Token: 0x040009F2 RID: 2546
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_0;

		// Token: 0x040009F3 RID: 2547
		private static readonly IntPtr NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Double_Double_0;

		// Token: 0x040009F4 RID: 2548
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_0;

		// Token: 0x040009F5 RID: 2549
		private static readonly IntPtr NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Int32_Int32_Int32_0;

		// Token: 0x040009F6 RID: 2550
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_Int32_Int32_0;

		// Token: 0x040009F7 RID: 2551
		private static readonly IntPtr NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_UInt32_UInt32_UInt32_0;

		// Token: 0x040009F8 RID: 2552
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt32_UInt32_UInt32_0;

		// Token: 0x040009F9 RID: 2553
		private static readonly IntPtr NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Int64_Int64_Int64_0;

		// Token: 0x040009FA RID: 2554
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int64_Int64_Int64_0;

		// Token: 0x040009FB RID: 2555
		private static readonly IntPtr NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_UInt64_UInt64_UInt64_0;

		// Token: 0x040009FC RID: 2556
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_UInt64_UInt64_UInt64_0;

		// Token: 0x040009FD RID: 2557
		private static readonly IntPtr NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Single_Single_Single_0;

		// Token: 0x040009FE RID: 2558
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Single_Single_Single_0;

		// Token: 0x040009FF RID: 2559
		private static readonly IntPtr NativeMethodInfoPtr_SignProbability_Public_Static_Int32_IRandom_Double_Double_Double_0;

		// Token: 0x04000A00 RID: 2560
		private static readonly IntPtr NativeMethodInfoPtr_MakeSignProbabilityGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Double_Double_Double_0;

		// Token: 0x0200020D RID: 525
		public class OneOrZeroGenerator : BufferedBitGenerator
		{
			// Token: 0x06000D50 RID: 3408 RVA: 0x00056E60 File Offset: 0x00055060
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 503658, RefRangeEnd = 503659, XrefRangeStart = 503658, XrefRangeEnd = 503659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OneOrZeroGenerator(IRandom random)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.OneOrZeroGenerator>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.OneOrZeroGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000D51 RID: 3409 RVA: 0x00056EC4 File Offset: 0x000550C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.OneOrZeroGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000D52 RID: 3410 RVA: 0x00056F14 File Offset: 0x00055114
			// Note: this type is marked as 'beforefieldinit'.
			static OneOrZeroGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.OneOrZeroGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "OneOrZeroGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.OneOrZeroGenerator>.NativeClassPtr);
				RandomSignOrZero.OneOrZeroGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.OneOrZeroGenerator>.NativeClassPtr, 100665254);
				RandomSignOrZero.OneOrZeroGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.OneOrZeroGenerator>.NativeClassPtr, 100665255);
			}

			// Token: 0x06000D53 RID: 3411 RVA: 0x00005DB3 File Offset: 0x00003FB3
			public OneOrZeroGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A01 RID: 2561
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

			// Token: 0x04000A02 RID: 2562
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x0200020E RID: 526
		public class SignGenerator : BufferedBitGenerator
		{
			// Token: 0x06000D54 RID: 3412 RVA: 0x00056F68 File Offset: 0x00055168
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 503658, RefRangeEnd = 503659, XrefRangeStart = 503658, XrefRangeEnd = 503659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SignGenerator(IRandom random)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.SignGenerator>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.SignGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000D55 RID: 3413 RVA: 0x00056FCC File Offset: 0x000551CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984390, XrefRangeEnd = 984391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.SignGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000D56 RID: 3414 RVA: 0x0005701C File Offset: 0x0005521C
			// Note: this type is marked as 'beforefieldinit'.
			static SignGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.SignGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "SignGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.SignGenerator>.NativeClassPtr);
				RandomSignOrZero.SignGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.SignGenerator>.NativeClassPtr, 100665256);
				RandomSignOrZero.SignGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.SignGenerator>.NativeClassPtr, 100665257);
			}

			// Token: 0x06000D57 RID: 3415 RVA: 0x00005DB3 File Offset: 0x00003FB3
			public SignGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A03 RID: 2563
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

			// Token: 0x04000A04 RID: 2564
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x0200020F RID: 527
		public class SignOrZeroGenerator : BufferedAnyRangeGeneratorBase
		{
			// Token: 0x06000D58 RID: 3416 RVA: 0x00057070 File Offset: 0x00055270
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984391, XrefRangeEnd = 984392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SignOrZeroGenerator(IRandom random)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.SignOrZeroGenerator>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.SignOrZeroGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000D59 RID: 3417 RVA: 0x000570D4 File Offset: 0x000552D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984392, XrefRangeEnd = 984393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.SignOrZeroGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000D5A RID: 3418 RVA: 0x00057124 File Offset: 0x00055324
			// Note: this type is marked as 'beforefieldinit'.
			static SignOrZeroGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.SignOrZeroGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "SignOrZeroGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.SignOrZeroGenerator>.NativeClassPtr);
				RandomSignOrZero.SignOrZeroGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.SignOrZeroGenerator>.NativeClassPtr, 100665258);
				RandomSignOrZero.SignOrZeroGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.SignOrZeroGenerator>.NativeClassPtr, 100665259);
			}

			// Token: 0x06000D5B RID: 3419 RVA: 0x0003785B File Offset: 0x00035A5B
			public SignOrZeroGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A05 RID: 2565
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

			// Token: 0x04000A06 RID: 2566
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x02000210 RID: 528
		public class IntWeightedOneProbabilityGenerator : Object
		{
			// Token: 0x06000D5C RID: 3420 RVA: 0x00057178 File Offset: 0x00055378
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984393, XrefRangeEnd = 984396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IntWeightedOneProbabilityGenerator(IRandom random, int numerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedOneProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.IntWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D5D RID: 3421 RVA: 0x000571F0 File Offset: 0x000553F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984396, XrefRangeEnd = 984399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IntWeightedOneProbabilityGenerator(IRandom random, int numerator, int denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedOneProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.IntWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D5E RID: 3422 RVA: 0x00057278 File Offset: 0x00055478
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984399, XrefRangeEnd = 984402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.IntWeightedOneProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000D5F RID: 3423 RVA: 0x000572C8 File Offset: 0x000554C8
			// Note: this type is marked as 'beforefieldinit'.
			static IntWeightedOneProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.IntWeightedOneProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "IntWeightedOneProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedOneProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.IntWeightedOneProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedOneProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.IntWeightedOneProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedOneProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.IntWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedOneProbabilityGenerator>.NativeClassPtr, 100665260);
				RandomSignOrZero.IntWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedOneProbabilityGenerator>.NativeClassPtr, 100665261);
				RandomSignOrZero.IntWeightedOneProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedOneProbabilityGenerator>.NativeClassPtr, 100665262);
			}

			// Token: 0x06000D60 RID: 3424 RVA: 0x00002F24 File Offset: 0x00001124
			public IntWeightedOneProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700014D RID: 333
			// (get) Token: 0x06000D61 RID: 3425 RVA: 0x00057358 File Offset: 0x00055558
			// (set) Token: 0x06000D62 RID: 3426 RVA: 0x0005738C File Offset: 0x0005558C
			public unsafe IRangeGenerator<int> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.IntWeightedOneProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.IntWeightedOneProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700014E RID: 334
			// (get) Token: 0x06000D63 RID: 3427 RVA: 0x000573B4 File Offset: 0x000555B4
			// (set) Token: 0x06000D64 RID: 3428 RVA: 0x000573DC File Offset: 0x000555DC
			public unsafe int _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.IntWeightedOneProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.IntWeightedOneProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A07 RID: 2567
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A08 RID: 2568
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A09 RID: 2569
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_0;

			// Token: 0x04000A0A RID: 2570
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_0;

			// Token: 0x04000A0B RID: 2571
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x02000211 RID: 529
		public class UIntWeightedOneProbabilityGenerator : Object
		{
			// Token: 0x06000D65 RID: 3429 RVA: 0x00057400 File Offset: 0x00055600
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984402, XrefRangeEnd = 984405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UIntWeightedOneProbabilityGenerator(IRandom random, uint numerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedOneProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.UIntWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D66 RID: 3430 RVA: 0x00057478 File Offset: 0x00055678
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984405, XrefRangeEnd = 984408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UIntWeightedOneProbabilityGenerator(IRandom random, uint numerator, uint denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedOneProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.UIntWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D67 RID: 3431 RVA: 0x00057500 File Offset: 0x00055700
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984408, XrefRangeEnd = 984411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.UIntWeightedOneProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000D68 RID: 3432 RVA: 0x00057550 File Offset: 0x00055750
			// Note: this type is marked as 'beforefieldinit'.
			static UIntWeightedOneProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedOneProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "UIntWeightedOneProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedOneProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.UIntWeightedOneProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedOneProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.UIntWeightedOneProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedOneProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.UIntWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedOneProbabilityGenerator>.NativeClassPtr, 100665263);
				RandomSignOrZero.UIntWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedOneProbabilityGenerator>.NativeClassPtr, 100665264);
				RandomSignOrZero.UIntWeightedOneProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedOneProbabilityGenerator>.NativeClassPtr, 100665265);
			}

			// Token: 0x06000D69 RID: 3433 RVA: 0x00002F24 File Offset: 0x00001124
			public UIntWeightedOneProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700014F RID: 335
			// (get) Token: 0x06000D6A RID: 3434 RVA: 0x000575E0 File Offset: 0x000557E0
			// (set) Token: 0x06000D6B RID: 3435 RVA: 0x00057614 File Offset: 0x00055814
			public unsafe IRangeGenerator<uint> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.UIntWeightedOneProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<uint>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.UIntWeightedOneProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000150 RID: 336
			// (get) Token: 0x06000D6C RID: 3436 RVA: 0x0005763C File Offset: 0x0005583C
			// (set) Token: 0x06000D6D RID: 3437 RVA: 0x00057664 File Offset: 0x00055864
			public unsafe uint _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.UIntWeightedOneProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.UIntWeightedOneProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A0C RID: 2572
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A0D RID: 2573
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A0E RID: 2574
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_0;

			// Token: 0x04000A0F RID: 2575
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0;

			// Token: 0x04000A10 RID: 2576
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x02000212 RID: 530
		public class LongWeightedOneProbabilityGenerator : Object
		{
			// Token: 0x06000D6E RID: 3438 RVA: 0x00057688 File Offset: 0x00055888
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984411, XrefRangeEnd = 984414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LongWeightedOneProbabilityGenerator(IRandom random, long numerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedOneProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.LongWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D6F RID: 3439 RVA: 0x00057700 File Offset: 0x00055900
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984414, XrefRangeEnd = 984417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LongWeightedOneProbabilityGenerator(IRandom random, long numerator, long denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedOneProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.LongWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D70 RID: 3440 RVA: 0x00057788 File Offset: 0x00055988
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984417, XrefRangeEnd = 984420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.LongWeightedOneProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000D71 RID: 3441 RVA: 0x000577D8 File Offset: 0x000559D8
			// Note: this type is marked as 'beforefieldinit'.
			static LongWeightedOneProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.LongWeightedOneProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "LongWeightedOneProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedOneProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.LongWeightedOneProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedOneProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.LongWeightedOneProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedOneProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.LongWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedOneProbabilityGenerator>.NativeClassPtr, 100665266);
				RandomSignOrZero.LongWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedOneProbabilityGenerator>.NativeClassPtr, 100665267);
				RandomSignOrZero.LongWeightedOneProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedOneProbabilityGenerator>.NativeClassPtr, 100665268);
			}

			// Token: 0x06000D72 RID: 3442 RVA: 0x00002F24 File Offset: 0x00001124
			public LongWeightedOneProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000151 RID: 337
			// (get) Token: 0x06000D73 RID: 3443 RVA: 0x00057868 File Offset: 0x00055A68
			// (set) Token: 0x06000D74 RID: 3444 RVA: 0x0005789C File Offset: 0x00055A9C
			public unsafe IRangeGenerator<long> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.LongWeightedOneProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<long>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.LongWeightedOneProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000152 RID: 338
			// (get) Token: 0x06000D75 RID: 3445 RVA: 0x000578C4 File Offset: 0x00055AC4
			// (set) Token: 0x06000D76 RID: 3446 RVA: 0x000578EC File Offset: 0x00055AEC
			public unsafe long _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.LongWeightedOneProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.LongWeightedOneProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A11 RID: 2577
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A12 RID: 2578
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A13 RID: 2579
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_0;

			// Token: 0x04000A14 RID: 2580
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int64_0;

			// Token: 0x04000A15 RID: 2581
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x02000213 RID: 531
		public class ULongWeightedOneProbabilityGenerator : Object
		{
			// Token: 0x06000D77 RID: 3447 RVA: 0x00057910 File Offset: 0x00055B10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984420, XrefRangeEnd = 984423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ULongWeightedOneProbabilityGenerator(IRandom random, ulong numerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedOneProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.ULongWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D78 RID: 3448 RVA: 0x00057988 File Offset: 0x00055B88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984423, XrefRangeEnd = 984426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ULongWeightedOneProbabilityGenerator(IRandom random, ulong numerator, ulong denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedOneProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.ULongWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D79 RID: 3449 RVA: 0x00057A10 File Offset: 0x00055C10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984426, XrefRangeEnd = 984429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.ULongWeightedOneProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000D7A RID: 3450 RVA: 0x00057A60 File Offset: 0x00055C60
			// Note: this type is marked as 'beforefieldinit'.
			static ULongWeightedOneProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedOneProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "ULongWeightedOneProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedOneProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.ULongWeightedOneProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedOneProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.ULongWeightedOneProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedOneProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.ULongWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedOneProbabilityGenerator>.NativeClassPtr, 100665269);
				RandomSignOrZero.ULongWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedOneProbabilityGenerator>.NativeClassPtr, 100665270);
				RandomSignOrZero.ULongWeightedOneProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedOneProbabilityGenerator>.NativeClassPtr, 100665271);
			}

			// Token: 0x06000D7B RID: 3451 RVA: 0x00002F24 File Offset: 0x00001124
			public ULongWeightedOneProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000153 RID: 339
			// (get) Token: 0x06000D7C RID: 3452 RVA: 0x00057AF0 File Offset: 0x00055CF0
			// (set) Token: 0x06000D7D RID: 3453 RVA: 0x00057B24 File Offset: 0x00055D24
			public unsafe IRangeGenerator<ulong> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.ULongWeightedOneProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ulong>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.ULongWeightedOneProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000154 RID: 340
			// (get) Token: 0x06000D7E RID: 3454 RVA: 0x00057B4C File Offset: 0x00055D4C
			// (set) Token: 0x06000D7F RID: 3455 RVA: 0x00057B74 File Offset: 0x00055D74
			public unsafe ulong _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.ULongWeightedOneProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.ULongWeightedOneProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A16 RID: 2582
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A17 RID: 2583
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A18 RID: 2584
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_0;

			// Token: 0x04000A19 RID: 2585
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0;

			// Token: 0x04000A1A RID: 2586
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x02000214 RID: 532
		public class FloatWeightedOneProbabilityGenerator : Object
		{
			// Token: 0x06000D80 RID: 3456 RVA: 0x00057B98 File Offset: 0x00055D98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984429, XrefRangeEnd = 984432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatWeightedOneProbabilityGenerator(IRandom random, float probability)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedOneProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.FloatWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D81 RID: 3457 RVA: 0x00057C10 File Offset: 0x00055E10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984432, XrefRangeEnd = 984435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatWeightedOneProbabilityGenerator(IRandom random, float numerator, float denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedOneProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.FloatWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D82 RID: 3458 RVA: 0x00057C98 File Offset: 0x00055E98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984435, XrefRangeEnd = 984438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.FloatWeightedOneProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000D83 RID: 3459 RVA: 0x00057CE8 File Offset: 0x00055EE8
			// Note: this type is marked as 'beforefieldinit'.
			static FloatWeightedOneProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedOneProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "FloatWeightedOneProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedOneProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.FloatWeightedOneProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedOneProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.FloatWeightedOneProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedOneProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.FloatWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedOneProbabilityGenerator>.NativeClassPtr, 100665272);
				RandomSignOrZero.FloatWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedOneProbabilityGenerator>.NativeClassPtr, 100665273);
				RandomSignOrZero.FloatWeightedOneProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedOneProbabilityGenerator>.NativeClassPtr, 100665274);
			}

			// Token: 0x06000D84 RID: 3460 RVA: 0x00002F24 File Offset: 0x00001124
			public FloatWeightedOneProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000155 RID: 341
			// (get) Token: 0x06000D85 RID: 3461 RVA: 0x00057D78 File Offset: 0x00055F78
			// (set) Token: 0x06000D86 RID: 3462 RVA: 0x00057DAC File Offset: 0x00055FAC
			public unsafe IRangeGenerator<float> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.FloatWeightedOneProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.FloatWeightedOneProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000156 RID: 342
			// (get) Token: 0x06000D87 RID: 3463 RVA: 0x00057DD4 File Offset: 0x00055FD4
			// (set) Token: 0x06000D88 RID: 3464 RVA: 0x00057DFC File Offset: 0x00055FFC
			public unsafe float _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.FloatWeightedOneProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.FloatWeightedOneProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A1B RID: 2587
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A1C RID: 2588
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A1D RID: 2589
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0;

			// Token: 0x04000A1E RID: 2590
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0;

			// Token: 0x04000A1F RID: 2591
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x02000215 RID: 533
		public class DoubleWeightedOneProbabilityGenerator : Object
		{
			// Token: 0x06000D89 RID: 3465 RVA: 0x00057E20 File Offset: 0x00056020
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984438, XrefRangeEnd = 984441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoubleWeightedOneProbabilityGenerator(IRandom random, double probability)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedOneProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.DoubleWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D8A RID: 3466 RVA: 0x00057E98 File Offset: 0x00056098
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984441, XrefRangeEnd = 984444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoubleWeightedOneProbabilityGenerator(IRandom random, double numerator, double denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedOneProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.DoubleWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D8B RID: 3467 RVA: 0x00057F20 File Offset: 0x00056120
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984444, XrefRangeEnd = 984447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.DoubleWeightedOneProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000D8C RID: 3468 RVA: 0x00057F70 File Offset: 0x00056170
			// Note: this type is marked as 'beforefieldinit'.
			static DoubleWeightedOneProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedOneProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "DoubleWeightedOneProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedOneProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.DoubleWeightedOneProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedOneProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.DoubleWeightedOneProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedOneProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.DoubleWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedOneProbabilityGenerator>.NativeClassPtr, 100665275);
				RandomSignOrZero.DoubleWeightedOneProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedOneProbabilityGenerator>.NativeClassPtr, 100665276);
				RandomSignOrZero.DoubleWeightedOneProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedOneProbabilityGenerator>.NativeClassPtr, 100665277);
			}

			// Token: 0x06000D8D RID: 3469 RVA: 0x00002F24 File Offset: 0x00001124
			public DoubleWeightedOneProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000157 RID: 343
			// (get) Token: 0x06000D8E RID: 3470 RVA: 0x00058000 File Offset: 0x00056200
			// (set) Token: 0x06000D8F RID: 3471 RVA: 0x00058034 File Offset: 0x00056234
			public unsafe IRangeGenerator<double> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.DoubleWeightedOneProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.DoubleWeightedOneProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000158 RID: 344
			// (get) Token: 0x06000D90 RID: 3472 RVA: 0x0005805C File Offset: 0x0005625C
			// (set) Token: 0x06000D91 RID: 3473 RVA: 0x00058084 File Offset: 0x00056284
			public unsafe double _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.DoubleWeightedOneProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.DoubleWeightedOneProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A20 RID: 2592
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A21 RID: 2593
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A22 RID: 2594
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0;

			// Token: 0x04000A23 RID: 2595
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0;

			// Token: 0x04000A24 RID: 2596
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x02000216 RID: 534
		public class IntWeightedZeroProbabilityGenerator : Object
		{
			// Token: 0x06000D92 RID: 3474 RVA: 0x000580A8 File Offset: 0x000562A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IntWeightedZeroProbabilityGenerator(IRandom random, int numerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedZeroProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.IntWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D93 RID: 3475 RVA: 0x00058120 File Offset: 0x00056320
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IntWeightedZeroProbabilityGenerator(IRandom random, int numerator, int denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedZeroProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.IntWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D94 RID: 3476 RVA: 0x000581A8 File Offset: 0x000563A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984447, XrefRangeEnd = 984450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.IntWeightedZeroProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000D95 RID: 3477 RVA: 0x000581F8 File Offset: 0x000563F8
			// Note: this type is marked as 'beforefieldinit'.
			static IntWeightedZeroProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.IntWeightedZeroProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "IntWeightedZeroProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedZeroProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.IntWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedZeroProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.IntWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedZeroProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.IntWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedZeroProbabilityGenerator>.NativeClassPtr, 100665278);
				RandomSignOrZero.IntWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedZeroProbabilityGenerator>.NativeClassPtr, 100665279);
				RandomSignOrZero.IntWeightedZeroProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedZeroProbabilityGenerator>.NativeClassPtr, 100665280);
			}

			// Token: 0x06000D96 RID: 3478 RVA: 0x00002F24 File Offset: 0x00001124
			public IntWeightedZeroProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000159 RID: 345
			// (get) Token: 0x06000D97 RID: 3479 RVA: 0x00058288 File Offset: 0x00056488
			// (set) Token: 0x06000D98 RID: 3480 RVA: 0x000582BC File Offset: 0x000564BC
			public unsafe IRangeGenerator<int> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.IntWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.IntWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700015A RID: 346
			// (get) Token: 0x06000D99 RID: 3481 RVA: 0x000582E4 File Offset: 0x000564E4
			// (set) Token: 0x06000D9A RID: 3482 RVA: 0x0005830C File Offset: 0x0005650C
			public unsafe int _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.IntWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.IntWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A25 RID: 2597
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A26 RID: 2598
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A27 RID: 2599
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_0;

			// Token: 0x04000A28 RID: 2600
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_0;

			// Token: 0x04000A29 RID: 2601
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x02000217 RID: 535
		public class UIntWeightedZeroProbabilityGenerator : Object
		{
			// Token: 0x06000D9B RID: 3483 RVA: 0x00058330 File Offset: 0x00056530
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UIntWeightedZeroProbabilityGenerator(IRandom random, uint numerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedZeroProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.UIntWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D9C RID: 3484 RVA: 0x000583A8 File Offset: 0x000565A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UIntWeightedZeroProbabilityGenerator(IRandom random, uint numerator, uint denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedZeroProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.UIntWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D9D RID: 3485 RVA: 0x00058430 File Offset: 0x00056630
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984450, XrefRangeEnd = 984453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.UIntWeightedZeroProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000D9E RID: 3486 RVA: 0x00058480 File Offset: 0x00056680
			// Note: this type is marked as 'beforefieldinit'.
			static UIntWeightedZeroProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedZeroProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "UIntWeightedZeroProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedZeroProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.UIntWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedZeroProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.UIntWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedZeroProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.UIntWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedZeroProbabilityGenerator>.NativeClassPtr, 100665281);
				RandomSignOrZero.UIntWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedZeroProbabilityGenerator>.NativeClassPtr, 100665282);
				RandomSignOrZero.UIntWeightedZeroProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedZeroProbabilityGenerator>.NativeClassPtr, 100665283);
			}

			// Token: 0x06000D9F RID: 3487 RVA: 0x00002F24 File Offset: 0x00001124
			public UIntWeightedZeroProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700015B RID: 347
			// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x00058510 File Offset: 0x00056710
			// (set) Token: 0x06000DA1 RID: 3489 RVA: 0x00058544 File Offset: 0x00056744
			public unsafe IRangeGenerator<uint> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.UIntWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<uint>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.UIntWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700015C RID: 348
			// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x0005856C File Offset: 0x0005676C
			// (set) Token: 0x06000DA3 RID: 3491 RVA: 0x00058594 File Offset: 0x00056794
			public unsafe uint _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.UIntWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.UIntWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A2A RID: 2602
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A2B RID: 2603
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A2C RID: 2604
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_0;

			// Token: 0x04000A2D RID: 2605
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0;

			// Token: 0x04000A2E RID: 2606
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x02000218 RID: 536
		public class LongWeightedZeroProbabilityGenerator : Object
		{
			// Token: 0x06000DA4 RID: 3492 RVA: 0x000585B8 File Offset: 0x000567B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LongWeightedZeroProbabilityGenerator(IRandom random, long numerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedZeroProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.LongWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DA5 RID: 3493 RVA: 0x00058630 File Offset: 0x00056830
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LongWeightedZeroProbabilityGenerator(IRandom random, long numerator, long denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedZeroProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.LongWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DA6 RID: 3494 RVA: 0x000586B8 File Offset: 0x000568B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984453, XrefRangeEnd = 984456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.LongWeightedZeroProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000DA7 RID: 3495 RVA: 0x00058708 File Offset: 0x00056908
			// Note: this type is marked as 'beforefieldinit'.
			static LongWeightedZeroProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.LongWeightedZeroProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "LongWeightedZeroProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedZeroProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.LongWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedZeroProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.LongWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedZeroProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.LongWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedZeroProbabilityGenerator>.NativeClassPtr, 100665284);
				RandomSignOrZero.LongWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedZeroProbabilityGenerator>.NativeClassPtr, 100665285);
				RandomSignOrZero.LongWeightedZeroProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedZeroProbabilityGenerator>.NativeClassPtr, 100665286);
			}

			// Token: 0x06000DA8 RID: 3496 RVA: 0x00002F24 File Offset: 0x00001124
			public LongWeightedZeroProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700015D RID: 349
			// (get) Token: 0x06000DA9 RID: 3497 RVA: 0x00058798 File Offset: 0x00056998
			// (set) Token: 0x06000DAA RID: 3498 RVA: 0x000587CC File Offset: 0x000569CC
			public unsafe IRangeGenerator<long> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.LongWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<long>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.LongWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700015E RID: 350
			// (get) Token: 0x06000DAB RID: 3499 RVA: 0x000587F4 File Offset: 0x000569F4
			// (set) Token: 0x06000DAC RID: 3500 RVA: 0x0005881C File Offset: 0x00056A1C
			public unsafe long _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.LongWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.LongWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A2F RID: 2607
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A30 RID: 2608
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A31 RID: 2609
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_0;

			// Token: 0x04000A32 RID: 2610
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int64_0;

			// Token: 0x04000A33 RID: 2611
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x02000219 RID: 537
		public class ULongWeightedZeroProbabilityGenerator : Object
		{
			// Token: 0x06000DAD RID: 3501 RVA: 0x00058840 File Offset: 0x00056A40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ULongWeightedZeroProbabilityGenerator(IRandom random, ulong numerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedZeroProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.ULongWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DAE RID: 3502 RVA: 0x000588B8 File Offset: 0x00056AB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ULongWeightedZeroProbabilityGenerator(IRandom random, ulong numerator, ulong denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedZeroProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.ULongWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DAF RID: 3503 RVA: 0x00058940 File Offset: 0x00056B40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984456, XrefRangeEnd = 984459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.ULongWeightedZeroProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000DB0 RID: 3504 RVA: 0x00058990 File Offset: 0x00056B90
			// Note: this type is marked as 'beforefieldinit'.
			static ULongWeightedZeroProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedZeroProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "ULongWeightedZeroProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedZeroProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.ULongWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedZeroProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.ULongWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedZeroProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.ULongWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedZeroProbabilityGenerator>.NativeClassPtr, 100665287);
				RandomSignOrZero.ULongWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedZeroProbabilityGenerator>.NativeClassPtr, 100665288);
				RandomSignOrZero.ULongWeightedZeroProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedZeroProbabilityGenerator>.NativeClassPtr, 100665289);
			}

			// Token: 0x06000DB1 RID: 3505 RVA: 0x00002F24 File Offset: 0x00001124
			public ULongWeightedZeroProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700015F RID: 351
			// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x00058A20 File Offset: 0x00056C20
			// (set) Token: 0x06000DB3 RID: 3507 RVA: 0x00058A54 File Offset: 0x00056C54
			public unsafe IRangeGenerator<ulong> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.ULongWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ulong>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.ULongWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000160 RID: 352
			// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x00058A7C File Offset: 0x00056C7C
			// (set) Token: 0x06000DB5 RID: 3509 RVA: 0x00058AA4 File Offset: 0x00056CA4
			public unsafe ulong _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.ULongWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.ULongWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A34 RID: 2612
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A35 RID: 2613
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A36 RID: 2614
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_0;

			// Token: 0x04000A37 RID: 2615
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0;

			// Token: 0x04000A38 RID: 2616
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x0200021A RID: 538
		public class FloatWeightedZeroProbabilityGenerator : Object
		{
			// Token: 0x06000DB6 RID: 3510 RVA: 0x00058AC8 File Offset: 0x00056CC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatWeightedZeroProbabilityGenerator(IRandom random, float probability)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedZeroProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.FloatWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DB7 RID: 3511 RVA: 0x00058B40 File Offset: 0x00056D40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatWeightedZeroProbabilityGenerator(IRandom random, float numerator, float denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedZeroProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.FloatWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DB8 RID: 3512 RVA: 0x00058BC8 File Offset: 0x00056DC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984459, XrefRangeEnd = 984462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.FloatWeightedZeroProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000DB9 RID: 3513 RVA: 0x00058C18 File Offset: 0x00056E18
			// Note: this type is marked as 'beforefieldinit'.
			static FloatWeightedZeroProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedZeroProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "FloatWeightedZeroProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedZeroProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.FloatWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedZeroProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.FloatWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedZeroProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.FloatWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedZeroProbabilityGenerator>.NativeClassPtr, 100665290);
				RandomSignOrZero.FloatWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedZeroProbabilityGenerator>.NativeClassPtr, 100665291);
				RandomSignOrZero.FloatWeightedZeroProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedZeroProbabilityGenerator>.NativeClassPtr, 100665292);
			}

			// Token: 0x06000DBA RID: 3514 RVA: 0x00002F24 File Offset: 0x00001124
			public FloatWeightedZeroProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000161 RID: 353
			// (get) Token: 0x06000DBB RID: 3515 RVA: 0x00058CA8 File Offset: 0x00056EA8
			// (set) Token: 0x06000DBC RID: 3516 RVA: 0x00058CDC File Offset: 0x00056EDC
			public unsafe IRangeGenerator<float> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.FloatWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.FloatWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000162 RID: 354
			// (get) Token: 0x06000DBD RID: 3517 RVA: 0x00058D04 File Offset: 0x00056F04
			// (set) Token: 0x06000DBE RID: 3518 RVA: 0x00058D2C File Offset: 0x00056F2C
			public unsafe float _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.FloatWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.FloatWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A39 RID: 2617
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A3A RID: 2618
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A3B RID: 2619
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0;

			// Token: 0x04000A3C RID: 2620
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0;

			// Token: 0x04000A3D RID: 2621
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x0200021B RID: 539
		public class DoubleWeightedZeroProbabilityGenerator : Object
		{
			// Token: 0x06000DBF RID: 3519 RVA: 0x00058D50 File Offset: 0x00056F50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoubleWeightedZeroProbabilityGenerator(IRandom random, double probability)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedZeroProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.DoubleWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DC0 RID: 3520 RVA: 0x00058DC8 File Offset: 0x00056FC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoubleWeightedZeroProbabilityGenerator(IRandom random, double numerator, double denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedZeroProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.DoubleWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DC1 RID: 3521 RVA: 0x00058E50 File Offset: 0x00057050
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984462, XrefRangeEnd = 984465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.DoubleWeightedZeroProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000DC2 RID: 3522 RVA: 0x00058EA0 File Offset: 0x000570A0
			// Note: this type is marked as 'beforefieldinit'.
			static DoubleWeightedZeroProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedZeroProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "DoubleWeightedZeroProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedZeroProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.DoubleWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedZeroProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.DoubleWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedZeroProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.DoubleWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedZeroProbabilityGenerator>.NativeClassPtr, 100665293);
				RandomSignOrZero.DoubleWeightedZeroProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedZeroProbabilityGenerator>.NativeClassPtr, 100665294);
				RandomSignOrZero.DoubleWeightedZeroProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedZeroProbabilityGenerator>.NativeClassPtr, 100665295);
			}

			// Token: 0x06000DC3 RID: 3523 RVA: 0x00002F24 File Offset: 0x00001124
			public DoubleWeightedZeroProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000163 RID: 355
			// (get) Token: 0x06000DC4 RID: 3524 RVA: 0x00058F30 File Offset: 0x00057130
			// (set) Token: 0x06000DC5 RID: 3525 RVA: 0x00058F64 File Offset: 0x00057164
			public unsafe IRangeGenerator<double> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.DoubleWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.DoubleWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000164 RID: 356
			// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x00058F8C File Offset: 0x0005718C
			// (set) Token: 0x06000DC7 RID: 3527 RVA: 0x00058FB4 File Offset: 0x000571B4
			public unsafe double _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.DoubleWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.DoubleWeightedZeroProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A3E RID: 2622
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A3F RID: 2623
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A40 RID: 2624
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0;

			// Token: 0x04000A41 RID: 2625
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0;

			// Token: 0x04000A42 RID: 2626
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x0200021C RID: 540
		public class IntWeightedPositiveProbabilityGenerator : Object
		{
			// Token: 0x06000DC8 RID: 3528 RVA: 0x00058FD8 File Offset: 0x000571D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IntWeightedPositiveProbabilityGenerator(IRandom random, int numerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedPositiveProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.IntWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DC9 RID: 3529 RVA: 0x00059050 File Offset: 0x00057250
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IntWeightedPositiveProbabilityGenerator(IRandom random, int numerator, int denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedPositiveProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.IntWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DCA RID: 3530 RVA: 0x000590D8 File Offset: 0x000572D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984465, XrefRangeEnd = 984468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.IntWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000DCB RID: 3531 RVA: 0x00059128 File Offset: 0x00057328
			// Note: this type is marked as 'beforefieldinit'.
			static IntWeightedPositiveProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.IntWeightedPositiveProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "IntWeightedPositiveProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedPositiveProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.IntWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedPositiveProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.IntWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedPositiveProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.IntWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedPositiveProbabilityGenerator>.NativeClassPtr, 100665296);
				RandomSignOrZero.IntWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedPositiveProbabilityGenerator>.NativeClassPtr, 100665297);
				RandomSignOrZero.IntWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedPositiveProbabilityGenerator>.NativeClassPtr, 100665298);
			}

			// Token: 0x06000DCC RID: 3532 RVA: 0x00002F24 File Offset: 0x00001124
			public IntWeightedPositiveProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000165 RID: 357
			// (get) Token: 0x06000DCD RID: 3533 RVA: 0x000591B8 File Offset: 0x000573B8
			// (set) Token: 0x06000DCE RID: 3534 RVA: 0x000591EC File Offset: 0x000573EC
			public unsafe IRangeGenerator<int> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.IntWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.IntWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000166 RID: 358
			// (get) Token: 0x06000DCF RID: 3535 RVA: 0x00059214 File Offset: 0x00057414
			// (set) Token: 0x06000DD0 RID: 3536 RVA: 0x0005923C File Offset: 0x0005743C
			public unsafe int _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.IntWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.IntWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A43 RID: 2627
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A44 RID: 2628
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A45 RID: 2629
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_0;

			// Token: 0x04000A46 RID: 2630
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_0;

			// Token: 0x04000A47 RID: 2631
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x0200021D RID: 541
		public class UIntWeightedPositiveProbabilityGenerator : Object
		{
			// Token: 0x06000DD1 RID: 3537 RVA: 0x00059260 File Offset: 0x00057460
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UIntWeightedPositiveProbabilityGenerator(IRandom random, uint numerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedPositiveProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.UIntWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DD2 RID: 3538 RVA: 0x000592D8 File Offset: 0x000574D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UIntWeightedPositiveProbabilityGenerator(IRandom random, uint numerator, uint denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedPositiveProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.UIntWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DD3 RID: 3539 RVA: 0x00059360 File Offset: 0x00057560
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984468, XrefRangeEnd = 984471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.UIntWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000DD4 RID: 3540 RVA: 0x000593B0 File Offset: 0x000575B0
			// Note: this type is marked as 'beforefieldinit'.
			static UIntWeightedPositiveProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedPositiveProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "UIntWeightedPositiveProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedPositiveProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.UIntWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedPositiveProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.UIntWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedPositiveProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.UIntWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedPositiveProbabilityGenerator>.NativeClassPtr, 100665299);
				RandomSignOrZero.UIntWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedPositiveProbabilityGenerator>.NativeClassPtr, 100665300);
				RandomSignOrZero.UIntWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedPositiveProbabilityGenerator>.NativeClassPtr, 100665301);
			}

			// Token: 0x06000DD5 RID: 3541 RVA: 0x00002F24 File Offset: 0x00001124
			public UIntWeightedPositiveProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000167 RID: 359
			// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x00059440 File Offset: 0x00057640
			// (set) Token: 0x06000DD7 RID: 3543 RVA: 0x00059474 File Offset: 0x00057674
			public unsafe IRangeGenerator<uint> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.UIntWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<uint>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.UIntWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000168 RID: 360
			// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x0005949C File Offset: 0x0005769C
			// (set) Token: 0x06000DD9 RID: 3545 RVA: 0x000594C4 File Offset: 0x000576C4
			public unsafe uint _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.UIntWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.UIntWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A48 RID: 2632
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A49 RID: 2633
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A4A RID: 2634
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_0;

			// Token: 0x04000A4B RID: 2635
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0;

			// Token: 0x04000A4C RID: 2636
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x0200021E RID: 542
		public class LongWeightedPositiveProbabilityGenerator : Object
		{
			// Token: 0x06000DDA RID: 3546 RVA: 0x000594E8 File Offset: 0x000576E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LongWeightedPositiveProbabilityGenerator(IRandom random, long numerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedPositiveProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.LongWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DDB RID: 3547 RVA: 0x00059560 File Offset: 0x00057760
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LongWeightedPositiveProbabilityGenerator(IRandom random, long numerator, long denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedPositiveProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.LongWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DDC RID: 3548 RVA: 0x000595E8 File Offset: 0x000577E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984471, XrefRangeEnd = 984474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.LongWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000DDD RID: 3549 RVA: 0x00059638 File Offset: 0x00057838
			// Note: this type is marked as 'beforefieldinit'.
			static LongWeightedPositiveProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.LongWeightedPositiveProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "LongWeightedPositiveProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedPositiveProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.LongWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedPositiveProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.LongWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedPositiveProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.LongWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedPositiveProbabilityGenerator>.NativeClassPtr, 100665302);
				RandomSignOrZero.LongWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedPositiveProbabilityGenerator>.NativeClassPtr, 100665303);
				RandomSignOrZero.LongWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedPositiveProbabilityGenerator>.NativeClassPtr, 100665304);
			}

			// Token: 0x06000DDE RID: 3550 RVA: 0x00002F24 File Offset: 0x00001124
			public LongWeightedPositiveProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000169 RID: 361
			// (get) Token: 0x06000DDF RID: 3551 RVA: 0x000596C8 File Offset: 0x000578C8
			// (set) Token: 0x06000DE0 RID: 3552 RVA: 0x000596FC File Offset: 0x000578FC
			public unsafe IRangeGenerator<long> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.LongWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<long>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.LongWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700016A RID: 362
			// (get) Token: 0x06000DE1 RID: 3553 RVA: 0x00059724 File Offset: 0x00057924
			// (set) Token: 0x06000DE2 RID: 3554 RVA: 0x0005974C File Offset: 0x0005794C
			public unsafe long _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.LongWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.LongWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A4D RID: 2637
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A4E RID: 2638
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A4F RID: 2639
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_0;

			// Token: 0x04000A50 RID: 2640
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int64_0;

			// Token: 0x04000A51 RID: 2641
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x0200021F RID: 543
		public class ULongWeightedPositiveProbabilityGenerator : Object
		{
			// Token: 0x06000DE3 RID: 3555 RVA: 0x00059770 File Offset: 0x00057970
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ULongWeightedPositiveProbabilityGenerator(IRandom random, ulong numerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedPositiveProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.ULongWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DE4 RID: 3556 RVA: 0x000597E8 File Offset: 0x000579E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ULongWeightedPositiveProbabilityGenerator(IRandom random, ulong numerator, ulong denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedPositiveProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.ULongWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DE5 RID: 3557 RVA: 0x00059870 File Offset: 0x00057A70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984474, XrefRangeEnd = 984477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.ULongWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000DE6 RID: 3558 RVA: 0x000598C0 File Offset: 0x00057AC0
			// Note: this type is marked as 'beforefieldinit'.
			static ULongWeightedPositiveProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedPositiveProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "ULongWeightedPositiveProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedPositiveProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.ULongWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedPositiveProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.ULongWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedPositiveProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.ULongWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedPositiveProbabilityGenerator>.NativeClassPtr, 100665305);
				RandomSignOrZero.ULongWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedPositiveProbabilityGenerator>.NativeClassPtr, 100665306);
				RandomSignOrZero.ULongWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedPositiveProbabilityGenerator>.NativeClassPtr, 100665307);
			}

			// Token: 0x06000DE7 RID: 3559 RVA: 0x00002F24 File Offset: 0x00001124
			public ULongWeightedPositiveProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700016B RID: 363
			// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x00059950 File Offset: 0x00057B50
			// (set) Token: 0x06000DE9 RID: 3561 RVA: 0x00059984 File Offset: 0x00057B84
			public unsafe IRangeGenerator<ulong> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.ULongWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ulong>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.ULongWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700016C RID: 364
			// (get) Token: 0x06000DEA RID: 3562 RVA: 0x000599AC File Offset: 0x00057BAC
			// (set) Token: 0x06000DEB RID: 3563 RVA: 0x000599D4 File Offset: 0x00057BD4
			public unsafe ulong _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.ULongWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.ULongWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A52 RID: 2642
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A53 RID: 2643
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A54 RID: 2644
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_0;

			// Token: 0x04000A55 RID: 2645
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0;

			// Token: 0x04000A56 RID: 2646
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x02000220 RID: 544
		public class FloatWeightedPositiveProbabilityGenerator : Object
		{
			// Token: 0x06000DEC RID: 3564 RVA: 0x000599F8 File Offset: 0x00057BF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatWeightedPositiveProbabilityGenerator(IRandom random, float probability)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedPositiveProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.FloatWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DED RID: 3565 RVA: 0x00059A70 File Offset: 0x00057C70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatWeightedPositiveProbabilityGenerator(IRandom random, float numerator, float denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedPositiveProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.FloatWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DEE RID: 3566 RVA: 0x00059AF8 File Offset: 0x00057CF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984477, XrefRangeEnd = 984480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.FloatWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000DEF RID: 3567 RVA: 0x00059B48 File Offset: 0x00057D48
			// Note: this type is marked as 'beforefieldinit'.
			static FloatWeightedPositiveProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedPositiveProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "FloatWeightedPositiveProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedPositiveProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.FloatWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedPositiveProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.FloatWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedPositiveProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.FloatWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedPositiveProbabilityGenerator>.NativeClassPtr, 100665308);
				RandomSignOrZero.FloatWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedPositiveProbabilityGenerator>.NativeClassPtr, 100665309);
				RandomSignOrZero.FloatWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedPositiveProbabilityGenerator>.NativeClassPtr, 100665310);
			}

			// Token: 0x06000DF0 RID: 3568 RVA: 0x00002F24 File Offset: 0x00001124
			public FloatWeightedPositiveProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700016D RID: 365
			// (get) Token: 0x06000DF1 RID: 3569 RVA: 0x00059BD8 File Offset: 0x00057DD8
			// (set) Token: 0x06000DF2 RID: 3570 RVA: 0x00059C0C File Offset: 0x00057E0C
			public unsafe IRangeGenerator<float> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.FloatWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.FloatWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700016E RID: 366
			// (get) Token: 0x06000DF3 RID: 3571 RVA: 0x00059C34 File Offset: 0x00057E34
			// (set) Token: 0x06000DF4 RID: 3572 RVA: 0x00059C5C File Offset: 0x00057E5C
			public unsafe float _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.FloatWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.FloatWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A57 RID: 2647
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A58 RID: 2648
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A59 RID: 2649
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0;

			// Token: 0x04000A5A RID: 2650
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0;

			// Token: 0x04000A5B RID: 2651
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x02000221 RID: 545
		public class DoubleWeightedPositiveProbabilityGenerator : Object
		{
			// Token: 0x06000DF5 RID: 3573 RVA: 0x00059C80 File Offset: 0x00057E80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoubleWeightedPositiveProbabilityGenerator(IRandom random, double probability)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedPositiveProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.DoubleWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DF6 RID: 3574 RVA: 0x00059CF8 File Offset: 0x00057EF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoubleWeightedPositiveProbabilityGenerator(IRandom random, double numerator, double denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedPositiveProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.DoubleWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DF7 RID: 3575 RVA: 0x00059D80 File Offset: 0x00057F80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984480, XrefRangeEnd = 984483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.DoubleWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000DF8 RID: 3576 RVA: 0x00059DD0 File Offset: 0x00057FD0
			// Note: this type is marked as 'beforefieldinit'.
			static DoubleWeightedPositiveProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedPositiveProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "DoubleWeightedPositiveProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedPositiveProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.DoubleWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedPositiveProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.DoubleWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedPositiveProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.DoubleWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedPositiveProbabilityGenerator>.NativeClassPtr, 100665311);
				RandomSignOrZero.DoubleWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedPositiveProbabilityGenerator>.NativeClassPtr, 100665312);
				RandomSignOrZero.DoubleWeightedPositiveProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedPositiveProbabilityGenerator>.NativeClassPtr, 100665313);
			}

			// Token: 0x06000DF9 RID: 3577 RVA: 0x00002F24 File Offset: 0x00001124
			public DoubleWeightedPositiveProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700016F RID: 367
			// (get) Token: 0x06000DFA RID: 3578 RVA: 0x00059E60 File Offset: 0x00058060
			// (set) Token: 0x06000DFB RID: 3579 RVA: 0x00059E94 File Offset: 0x00058094
			public unsafe IRangeGenerator<double> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.DoubleWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.DoubleWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000170 RID: 368
			// (get) Token: 0x06000DFC RID: 3580 RVA: 0x00059EBC File Offset: 0x000580BC
			// (set) Token: 0x06000DFD RID: 3581 RVA: 0x00059EE4 File Offset: 0x000580E4
			public unsafe double _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.DoubleWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.DoubleWeightedPositiveProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A5C RID: 2652
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A5D RID: 2653
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A5E RID: 2654
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0;

			// Token: 0x04000A5F RID: 2655
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0;

			// Token: 0x04000A60 RID: 2656
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x02000222 RID: 546
		public class IntWeightedNegativeProbabilityGenerator : Object
		{
			// Token: 0x06000DFE RID: 3582 RVA: 0x00059F08 File Offset: 0x00058108
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IntWeightedNegativeProbabilityGenerator(IRandom random, int numerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedNegativeProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.IntWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DFF RID: 3583 RVA: 0x00059F80 File Offset: 0x00058180
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IntWeightedNegativeProbabilityGenerator(IRandom random, int numerator, int denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedNegativeProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.IntWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E00 RID: 3584 RVA: 0x0005A008 File Offset: 0x00058208
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984483, XrefRangeEnd = 984486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.IntWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000E01 RID: 3585 RVA: 0x0005A058 File Offset: 0x00058258
			// Note: this type is marked as 'beforefieldinit'.
			static IntWeightedNegativeProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.IntWeightedNegativeProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "IntWeightedNegativeProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedNegativeProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.IntWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedNegativeProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.IntWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedNegativeProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.IntWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedNegativeProbabilityGenerator>.NativeClassPtr, 100665314);
				RandomSignOrZero.IntWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedNegativeProbabilityGenerator>.NativeClassPtr, 100665315);
				RandomSignOrZero.IntWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedNegativeProbabilityGenerator>.NativeClassPtr, 100665316);
			}

			// Token: 0x06000E02 RID: 3586 RVA: 0x00002F24 File Offset: 0x00001124
			public IntWeightedNegativeProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000171 RID: 369
			// (get) Token: 0x06000E03 RID: 3587 RVA: 0x0005A0E8 File Offset: 0x000582E8
			// (set) Token: 0x06000E04 RID: 3588 RVA: 0x0005A11C File Offset: 0x0005831C
			public unsafe IRangeGenerator<int> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.IntWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.IntWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000172 RID: 370
			// (get) Token: 0x06000E05 RID: 3589 RVA: 0x0005A144 File Offset: 0x00058344
			// (set) Token: 0x06000E06 RID: 3590 RVA: 0x0005A16C File Offset: 0x0005836C
			public unsafe int _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.IntWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.IntWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A61 RID: 2657
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A62 RID: 2658
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A63 RID: 2659
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_0;

			// Token: 0x04000A64 RID: 2660
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_0;

			// Token: 0x04000A65 RID: 2661
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x02000223 RID: 547
		public class UIntWeightedNegativeProbabilityGenerator : Object
		{
			// Token: 0x06000E07 RID: 3591 RVA: 0x0005A190 File Offset: 0x00058390
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UIntWeightedNegativeProbabilityGenerator(IRandom random, uint numerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedNegativeProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.UIntWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E08 RID: 3592 RVA: 0x0005A208 File Offset: 0x00058408
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UIntWeightedNegativeProbabilityGenerator(IRandom random, uint numerator, uint denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedNegativeProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.UIntWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E09 RID: 3593 RVA: 0x0005A290 File Offset: 0x00058490
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984486, XrefRangeEnd = 984489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.UIntWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000E0A RID: 3594 RVA: 0x0005A2E0 File Offset: 0x000584E0
			// Note: this type is marked as 'beforefieldinit'.
			static UIntWeightedNegativeProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedNegativeProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "UIntWeightedNegativeProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedNegativeProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.UIntWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedNegativeProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.UIntWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedNegativeProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.UIntWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedNegativeProbabilityGenerator>.NativeClassPtr, 100665317);
				RandomSignOrZero.UIntWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedNegativeProbabilityGenerator>.NativeClassPtr, 100665318);
				RandomSignOrZero.UIntWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedNegativeProbabilityGenerator>.NativeClassPtr, 100665319);
			}

			// Token: 0x06000E0B RID: 3595 RVA: 0x00002F24 File Offset: 0x00001124
			public UIntWeightedNegativeProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000173 RID: 371
			// (get) Token: 0x06000E0C RID: 3596 RVA: 0x0005A370 File Offset: 0x00058570
			// (set) Token: 0x06000E0D RID: 3597 RVA: 0x0005A3A4 File Offset: 0x000585A4
			public unsafe IRangeGenerator<uint> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.UIntWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<uint>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.UIntWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000174 RID: 372
			// (get) Token: 0x06000E0E RID: 3598 RVA: 0x0005A3CC File Offset: 0x000585CC
			// (set) Token: 0x06000E0F RID: 3599 RVA: 0x0005A3F4 File Offset: 0x000585F4
			public unsafe uint _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.UIntWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.UIntWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A66 RID: 2662
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A67 RID: 2663
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A68 RID: 2664
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_0;

			// Token: 0x04000A69 RID: 2665
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0;

			// Token: 0x04000A6A RID: 2666
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x02000224 RID: 548
		public class LongWeightedNegativeProbabilityGenerator : Object
		{
			// Token: 0x06000E10 RID: 3600 RVA: 0x0005A418 File Offset: 0x00058618
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LongWeightedNegativeProbabilityGenerator(IRandom random, long numerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedNegativeProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.LongWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E11 RID: 3601 RVA: 0x0005A490 File Offset: 0x00058690
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LongWeightedNegativeProbabilityGenerator(IRandom random, long numerator, long denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedNegativeProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.LongWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E12 RID: 3602 RVA: 0x0005A518 File Offset: 0x00058718
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984489, XrefRangeEnd = 984492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.LongWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000E13 RID: 3603 RVA: 0x0005A568 File Offset: 0x00058768
			// Note: this type is marked as 'beforefieldinit'.
			static LongWeightedNegativeProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.LongWeightedNegativeProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "LongWeightedNegativeProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedNegativeProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.LongWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedNegativeProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.LongWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedNegativeProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.LongWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedNegativeProbabilityGenerator>.NativeClassPtr, 100665320);
				RandomSignOrZero.LongWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedNegativeProbabilityGenerator>.NativeClassPtr, 100665321);
				RandomSignOrZero.LongWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedNegativeProbabilityGenerator>.NativeClassPtr, 100665322);
			}

			// Token: 0x06000E14 RID: 3604 RVA: 0x00002F24 File Offset: 0x00001124
			public LongWeightedNegativeProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000175 RID: 373
			// (get) Token: 0x06000E15 RID: 3605 RVA: 0x0005A5F8 File Offset: 0x000587F8
			// (set) Token: 0x06000E16 RID: 3606 RVA: 0x0005A62C File Offset: 0x0005882C
			public unsafe IRangeGenerator<long> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.LongWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<long>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.LongWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000176 RID: 374
			// (get) Token: 0x06000E17 RID: 3607 RVA: 0x0005A654 File Offset: 0x00058854
			// (set) Token: 0x06000E18 RID: 3608 RVA: 0x0005A67C File Offset: 0x0005887C
			public unsafe long _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.LongWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.LongWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A6B RID: 2667
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A6C RID: 2668
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A6D RID: 2669
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_0;

			// Token: 0x04000A6E RID: 2670
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int64_0;

			// Token: 0x04000A6F RID: 2671
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x02000225 RID: 549
		public class ULongWeightedNegativeProbabilityGenerator : Object
		{
			// Token: 0x06000E19 RID: 3609 RVA: 0x0005A6A0 File Offset: 0x000588A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ULongWeightedNegativeProbabilityGenerator(IRandom random, ulong numerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedNegativeProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.ULongWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E1A RID: 3610 RVA: 0x0005A718 File Offset: 0x00058918
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ULongWeightedNegativeProbabilityGenerator(IRandom random, ulong numerator, ulong denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedNegativeProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.ULongWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E1B RID: 3611 RVA: 0x0005A7A0 File Offset: 0x000589A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984492, XrefRangeEnd = 984495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.ULongWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000E1C RID: 3612 RVA: 0x0005A7F0 File Offset: 0x000589F0
			// Note: this type is marked as 'beforefieldinit'.
			static ULongWeightedNegativeProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedNegativeProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "ULongWeightedNegativeProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedNegativeProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.ULongWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedNegativeProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.ULongWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedNegativeProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.ULongWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedNegativeProbabilityGenerator>.NativeClassPtr, 100665323);
				RandomSignOrZero.ULongWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedNegativeProbabilityGenerator>.NativeClassPtr, 100665324);
				RandomSignOrZero.ULongWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedNegativeProbabilityGenerator>.NativeClassPtr, 100665325);
			}

			// Token: 0x06000E1D RID: 3613 RVA: 0x00002F24 File Offset: 0x00001124
			public ULongWeightedNegativeProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000177 RID: 375
			// (get) Token: 0x06000E1E RID: 3614 RVA: 0x0005A880 File Offset: 0x00058A80
			// (set) Token: 0x06000E1F RID: 3615 RVA: 0x0005A8B4 File Offset: 0x00058AB4
			public unsafe IRangeGenerator<ulong> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.ULongWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ulong>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.ULongWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000178 RID: 376
			// (get) Token: 0x06000E20 RID: 3616 RVA: 0x0005A8DC File Offset: 0x00058ADC
			// (set) Token: 0x06000E21 RID: 3617 RVA: 0x0005A904 File Offset: 0x00058B04
			public unsafe ulong _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.ULongWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.ULongWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A70 RID: 2672
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A71 RID: 2673
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A72 RID: 2674
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_0;

			// Token: 0x04000A73 RID: 2675
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0;

			// Token: 0x04000A74 RID: 2676
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x02000226 RID: 550
		public class FloatWeightedNegativeProbabilityGenerator : Object
		{
			// Token: 0x06000E22 RID: 3618 RVA: 0x0005A928 File Offset: 0x00058B28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatWeightedNegativeProbabilityGenerator(IRandom random, float probability)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedNegativeProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.FloatWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E23 RID: 3619 RVA: 0x0005A9A0 File Offset: 0x00058BA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatWeightedNegativeProbabilityGenerator(IRandom random, float numerator, float denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedNegativeProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.FloatWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E24 RID: 3620 RVA: 0x0005AA28 File Offset: 0x00058C28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984495, XrefRangeEnd = 984498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.FloatWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000E25 RID: 3621 RVA: 0x0005AA78 File Offset: 0x00058C78
			// Note: this type is marked as 'beforefieldinit'.
			static FloatWeightedNegativeProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedNegativeProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "FloatWeightedNegativeProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedNegativeProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.FloatWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedNegativeProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.FloatWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedNegativeProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.FloatWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedNegativeProbabilityGenerator>.NativeClassPtr, 100665326);
				RandomSignOrZero.FloatWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedNegativeProbabilityGenerator>.NativeClassPtr, 100665327);
				RandomSignOrZero.FloatWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedNegativeProbabilityGenerator>.NativeClassPtr, 100665328);
			}

			// Token: 0x06000E26 RID: 3622 RVA: 0x00002F24 File Offset: 0x00001124
			public FloatWeightedNegativeProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000179 RID: 377
			// (get) Token: 0x06000E27 RID: 3623 RVA: 0x0005AB08 File Offset: 0x00058D08
			// (set) Token: 0x06000E28 RID: 3624 RVA: 0x0005AB3C File Offset: 0x00058D3C
			public unsafe IRangeGenerator<float> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.FloatWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.FloatWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700017A RID: 378
			// (get) Token: 0x06000E29 RID: 3625 RVA: 0x0005AB64 File Offset: 0x00058D64
			// (set) Token: 0x06000E2A RID: 3626 RVA: 0x0005AB8C File Offset: 0x00058D8C
			public unsafe float _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.FloatWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.FloatWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A75 RID: 2677
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A76 RID: 2678
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A77 RID: 2679
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0;

			// Token: 0x04000A78 RID: 2680
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0;

			// Token: 0x04000A79 RID: 2681
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x02000227 RID: 551
		public class DoubleWeightedNegativeProbabilityGenerator : Object
		{
			// Token: 0x06000E2B RID: 3627 RVA: 0x0005ABB0 File Offset: 0x00058DB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoubleWeightedNegativeProbabilityGenerator(IRandom random, double probability)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedNegativeProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.DoubleWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E2C RID: 3628 RVA: 0x0005AC28 File Offset: 0x00058E28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoubleWeightedNegativeProbabilityGenerator(IRandom random, double numerator, double denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedNegativeProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.DoubleWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E2D RID: 3629 RVA: 0x0005ACB0 File Offset: 0x00058EB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984498, XrefRangeEnd = 984501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.DoubleWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000E2E RID: 3630 RVA: 0x0005AD00 File Offset: 0x00058F00
			// Note: this type is marked as 'beforefieldinit'.
			static DoubleWeightedNegativeProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedNegativeProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "DoubleWeightedNegativeProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedNegativeProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.DoubleWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedNegativeProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.DoubleWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedNegativeProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomSignOrZero.DoubleWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedNegativeProbabilityGenerator>.NativeClassPtr, 100665329);
				RandomSignOrZero.DoubleWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedNegativeProbabilityGenerator>.NativeClassPtr, 100665330);
				RandomSignOrZero.DoubleWeightedNegativeProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedNegativeProbabilityGenerator>.NativeClassPtr, 100665331);
			}

			// Token: 0x06000E2F RID: 3631 RVA: 0x00002F24 File Offset: 0x00001124
			public DoubleWeightedNegativeProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700017B RID: 379
			// (get) Token: 0x06000E30 RID: 3632 RVA: 0x0005AD90 File Offset: 0x00058F90
			// (set) Token: 0x06000E31 RID: 3633 RVA: 0x0005ADC4 File Offset: 0x00058FC4
			public unsafe IRangeGenerator<double> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.DoubleWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.DoubleWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700017C RID: 380
			// (get) Token: 0x06000E32 RID: 3634 RVA: 0x0005ADEC File Offset: 0x00058FEC
			// (set) Token: 0x06000E33 RID: 3635 RVA: 0x0005AE14 File Offset: 0x00059014
			public unsafe double _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.DoubleWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.DoubleWeightedNegativeProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x04000A7A RID: 2682
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A7B RID: 2683
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x04000A7C RID: 2684
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0;

			// Token: 0x04000A7D RID: 2685
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0;

			// Token: 0x04000A7E RID: 2686
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x02000228 RID: 552
		public class IntWeightedSignProbabilityGenerator : Object
		{
			// Token: 0x06000E34 RID: 3636 RVA: 0x0005AE38 File Offset: 0x00059038
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984501, XrefRangeEnd = 984504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IntWeightedSignProbabilityGenerator(IRandom random, int numeratorPositive, int numeratorNegative)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedSignProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.IntWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E35 RID: 3637 RVA: 0x0005AEC0 File Offset: 0x000590C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984504, XrefRangeEnd = 984507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IntWeightedSignProbabilityGenerator(IRandom random, int numeratorPositive, int numeratorNegative, int denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedSignProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.IntWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E36 RID: 3638 RVA: 0x0005AF5C File Offset: 0x0005915C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984507, XrefRangeEnd = 984510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.IntWeightedSignProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000E37 RID: 3639 RVA: 0x0005AFAC File Offset: 0x000591AC
			// Note: this type is marked as 'beforefieldinit'.
			static IntWeightedSignProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.IntWeightedSignProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "IntWeightedSignProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedSignProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.IntWeightedSignProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedSignProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.IntWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorNonZero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedSignProbabilityGenerator>.NativeClassPtr, "_numeratorNonZero");
				RandomSignOrZero.IntWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorPositive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedSignProbabilityGenerator>.NativeClassPtr, "_numeratorPositive");
				RandomSignOrZero.IntWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedSignProbabilityGenerator>.NativeClassPtr, 100665332);
				RandomSignOrZero.IntWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedSignProbabilityGenerator>.NativeClassPtr, 100665333);
				RandomSignOrZero.IntWeightedSignProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.IntWeightedSignProbabilityGenerator>.NativeClassPtr, 100665334);
			}

			// Token: 0x06000E38 RID: 3640 RVA: 0x00002F24 File Offset: 0x00001124
			public IntWeightedSignProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700017D RID: 381
			// (get) Token: 0x06000E39 RID: 3641 RVA: 0x0005B050 File Offset: 0x00059250
			// (set) Token: 0x06000E3A RID: 3642 RVA: 0x0005B084 File Offset: 0x00059284
			public unsafe IRangeGenerator<int> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.IntWeightedSignProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.IntWeightedSignProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700017E RID: 382
			// (get) Token: 0x06000E3B RID: 3643 RVA: 0x0005B0AC File Offset: 0x000592AC
			// (set) Token: 0x06000E3C RID: 3644 RVA: 0x0005B0D4 File Offset: 0x000592D4
			public unsafe int _numeratorNonZero
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.IntWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorNonZero);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.IntWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorNonZero)) = value;
				}
			}

			// Token: 0x1700017F RID: 383
			// (get) Token: 0x06000E3D RID: 3645 RVA: 0x0005B0F8 File Offset: 0x000592F8
			// (set) Token: 0x06000E3E RID: 3646 RVA: 0x0005B120 File Offset: 0x00059320
			public unsafe int _numeratorPositive
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.IntWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorPositive);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.IntWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorPositive)) = value;
				}
			}

			// Token: 0x04000A7F RID: 2687
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A80 RID: 2688
			private static readonly IntPtr NativeFieldInfoPtr__numeratorNonZero;

			// Token: 0x04000A81 RID: 2689
			private static readonly IntPtr NativeFieldInfoPtr__numeratorPositive;

			// Token: 0x04000A82 RID: 2690
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_0;

			// Token: 0x04000A83 RID: 2691
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_Int32_0;

			// Token: 0x04000A84 RID: 2692
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x02000229 RID: 553
		public class UIntWeightedSignProbabilityGenerator : Object
		{
			// Token: 0x06000E3F RID: 3647 RVA: 0x0005B144 File Offset: 0x00059344
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984510, XrefRangeEnd = 984513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UIntWeightedSignProbabilityGenerator(IRandom random, uint numeratorPositive, uint numeratorNegative)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedSignProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.UIntWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E40 RID: 3648 RVA: 0x0005B1CC File Offset: 0x000593CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984513, XrefRangeEnd = 984516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UIntWeightedSignProbabilityGenerator(IRandom random, uint numeratorPositive, uint numeratorNegative, uint denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedSignProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.UIntWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E41 RID: 3649 RVA: 0x0005B268 File Offset: 0x00059468
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984516, XrefRangeEnd = 984519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.UIntWeightedSignProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000E42 RID: 3650 RVA: 0x0005B2B8 File Offset: 0x000594B8
			// Note: this type is marked as 'beforefieldinit'.
			static UIntWeightedSignProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedSignProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "UIntWeightedSignProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedSignProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.UIntWeightedSignProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedSignProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.UIntWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorNonZero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedSignProbabilityGenerator>.NativeClassPtr, "_numeratorNonZero");
				RandomSignOrZero.UIntWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorPositive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedSignProbabilityGenerator>.NativeClassPtr, "_numeratorPositive");
				RandomSignOrZero.UIntWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedSignProbabilityGenerator>.NativeClassPtr, 100665335);
				RandomSignOrZero.UIntWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedSignProbabilityGenerator>.NativeClassPtr, 100665336);
				RandomSignOrZero.UIntWeightedSignProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.UIntWeightedSignProbabilityGenerator>.NativeClassPtr, 100665337);
			}

			// Token: 0x06000E43 RID: 3651 RVA: 0x00002F24 File Offset: 0x00001124
			public UIntWeightedSignProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000180 RID: 384
			// (get) Token: 0x06000E44 RID: 3652 RVA: 0x0005B35C File Offset: 0x0005955C
			// (set) Token: 0x06000E45 RID: 3653 RVA: 0x0005B390 File Offset: 0x00059590
			public unsafe IRangeGenerator<uint> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.UIntWeightedSignProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<uint>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.UIntWeightedSignProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000181 RID: 385
			// (get) Token: 0x06000E46 RID: 3654 RVA: 0x0005B3B8 File Offset: 0x000595B8
			// (set) Token: 0x06000E47 RID: 3655 RVA: 0x0005B3E0 File Offset: 0x000595E0
			public unsafe uint _numeratorNonZero
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.UIntWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorNonZero);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.UIntWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorNonZero)) = value;
				}
			}

			// Token: 0x17000182 RID: 386
			// (get) Token: 0x06000E48 RID: 3656 RVA: 0x0005B404 File Offset: 0x00059604
			// (set) Token: 0x06000E49 RID: 3657 RVA: 0x0005B42C File Offset: 0x0005962C
			public unsafe uint _numeratorPositive
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.UIntWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorPositive);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.UIntWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorPositive)) = value;
				}
			}

			// Token: 0x04000A85 RID: 2693
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A86 RID: 2694
			private static readonly IntPtr NativeFieldInfoPtr__numeratorNonZero;

			// Token: 0x04000A87 RID: 2695
			private static readonly IntPtr NativeFieldInfoPtr__numeratorPositive;

			// Token: 0x04000A88 RID: 2696
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0;

			// Token: 0x04000A89 RID: 2697
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_UInt32_0;

			// Token: 0x04000A8A RID: 2698
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x0200022A RID: 554
		public class LongWeightedSignProbabilityGenerator : Object
		{
			// Token: 0x06000E4A RID: 3658 RVA: 0x0005B450 File Offset: 0x00059650
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984519, XrefRangeEnd = 984522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LongWeightedSignProbabilityGenerator(IRandom random, long numeratorPositive, long numeratorNegative)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedSignProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.LongWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E4B RID: 3659 RVA: 0x0005B4D8 File Offset: 0x000596D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984522, XrefRangeEnd = 984525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LongWeightedSignProbabilityGenerator(IRandom random, long numeratorPositive, long numeratorNegative, long denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedSignProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.LongWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E4C RID: 3660 RVA: 0x0005B574 File Offset: 0x00059774
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984525, XrefRangeEnd = 984528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.LongWeightedSignProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000E4D RID: 3661 RVA: 0x0005B5C4 File Offset: 0x000597C4
			// Note: this type is marked as 'beforefieldinit'.
			static LongWeightedSignProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.LongWeightedSignProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "LongWeightedSignProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedSignProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.LongWeightedSignProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedSignProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.LongWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorNonZero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedSignProbabilityGenerator>.NativeClassPtr, "_numeratorNonZero");
				RandomSignOrZero.LongWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorPositive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedSignProbabilityGenerator>.NativeClassPtr, "_numeratorPositive");
				RandomSignOrZero.LongWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedSignProbabilityGenerator>.NativeClassPtr, 100665338);
				RandomSignOrZero.LongWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedSignProbabilityGenerator>.NativeClassPtr, 100665339);
				RandomSignOrZero.LongWeightedSignProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.LongWeightedSignProbabilityGenerator>.NativeClassPtr, 100665340);
			}

			// Token: 0x06000E4E RID: 3662 RVA: 0x00002F24 File Offset: 0x00001124
			public LongWeightedSignProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000183 RID: 387
			// (get) Token: 0x06000E4F RID: 3663 RVA: 0x0005B668 File Offset: 0x00059868
			// (set) Token: 0x06000E50 RID: 3664 RVA: 0x0005B69C File Offset: 0x0005989C
			public unsafe IRangeGenerator<long> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.LongWeightedSignProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<long>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.LongWeightedSignProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000184 RID: 388
			// (get) Token: 0x06000E51 RID: 3665 RVA: 0x0005B6C4 File Offset: 0x000598C4
			// (set) Token: 0x06000E52 RID: 3666 RVA: 0x0005B6EC File Offset: 0x000598EC
			public unsafe long _numeratorNonZero
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.LongWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorNonZero);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.LongWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorNonZero)) = value;
				}
			}

			// Token: 0x17000185 RID: 389
			// (get) Token: 0x06000E53 RID: 3667 RVA: 0x0005B710 File Offset: 0x00059910
			// (set) Token: 0x06000E54 RID: 3668 RVA: 0x0005B738 File Offset: 0x00059938
			public unsafe long _numeratorPositive
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.LongWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorPositive);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.LongWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorPositive)) = value;
				}
			}

			// Token: 0x04000A8B RID: 2699
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A8C RID: 2700
			private static readonly IntPtr NativeFieldInfoPtr__numeratorNonZero;

			// Token: 0x04000A8D RID: 2701
			private static readonly IntPtr NativeFieldInfoPtr__numeratorPositive;

			// Token: 0x04000A8E RID: 2702
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int64_0;

			// Token: 0x04000A8F RID: 2703
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int64_Int64_0;

			// Token: 0x04000A90 RID: 2704
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x0200022B RID: 555
		public class ULongWeightedSignProbabilityGenerator : Object
		{
			// Token: 0x06000E55 RID: 3669 RVA: 0x0005B75C File Offset: 0x0005995C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984528, XrefRangeEnd = 984531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ULongWeightedSignProbabilityGenerator(IRandom random, ulong numeratorPositive, ulong numeratorNegative)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedSignProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.ULongWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E56 RID: 3670 RVA: 0x0005B7E4 File Offset: 0x000599E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984531, XrefRangeEnd = 984534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ULongWeightedSignProbabilityGenerator(IRandom random, ulong numeratorPositive, ulong numeratorNegative, ulong denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedSignProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.ULongWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E57 RID: 3671 RVA: 0x0005B880 File Offset: 0x00059A80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984534, XrefRangeEnd = 984537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.ULongWeightedSignProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000E58 RID: 3672 RVA: 0x0005B8D0 File Offset: 0x00059AD0
			// Note: this type is marked as 'beforefieldinit'.
			static ULongWeightedSignProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedSignProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "ULongWeightedSignProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedSignProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.ULongWeightedSignProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedSignProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.ULongWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorNonZero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedSignProbabilityGenerator>.NativeClassPtr, "_numeratorNonZero");
				RandomSignOrZero.ULongWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorPositive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedSignProbabilityGenerator>.NativeClassPtr, "_numeratorPositive");
				RandomSignOrZero.ULongWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedSignProbabilityGenerator>.NativeClassPtr, 100665341);
				RandomSignOrZero.ULongWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedSignProbabilityGenerator>.NativeClassPtr, 100665342);
				RandomSignOrZero.ULongWeightedSignProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.ULongWeightedSignProbabilityGenerator>.NativeClassPtr, 100665343);
			}

			// Token: 0x06000E59 RID: 3673 RVA: 0x00002F24 File Offset: 0x00001124
			public ULongWeightedSignProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000186 RID: 390
			// (get) Token: 0x06000E5A RID: 3674 RVA: 0x0005B974 File Offset: 0x00059B74
			// (set) Token: 0x06000E5B RID: 3675 RVA: 0x0005B9A8 File Offset: 0x00059BA8
			public unsafe IRangeGenerator<ulong> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.ULongWeightedSignProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ulong>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.ULongWeightedSignProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000187 RID: 391
			// (get) Token: 0x06000E5C RID: 3676 RVA: 0x0005B9D0 File Offset: 0x00059BD0
			// (set) Token: 0x06000E5D RID: 3677 RVA: 0x0005B9F8 File Offset: 0x00059BF8
			public unsafe ulong _numeratorNonZero
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.ULongWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorNonZero);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.ULongWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorNonZero)) = value;
				}
			}

			// Token: 0x17000188 RID: 392
			// (get) Token: 0x06000E5E RID: 3678 RVA: 0x0005BA1C File Offset: 0x00059C1C
			// (set) Token: 0x06000E5F RID: 3679 RVA: 0x0005BA44 File Offset: 0x00059C44
			public unsafe ulong _numeratorPositive
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.ULongWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorPositive);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.ULongWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorPositive)) = value;
				}
			}

			// Token: 0x04000A91 RID: 2705
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A92 RID: 2706
			private static readonly IntPtr NativeFieldInfoPtr__numeratorNonZero;

			// Token: 0x04000A93 RID: 2707
			private static readonly IntPtr NativeFieldInfoPtr__numeratorPositive;

			// Token: 0x04000A94 RID: 2708
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0;

			// Token: 0x04000A95 RID: 2709
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_UInt64_0;

			// Token: 0x04000A96 RID: 2710
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x0200022C RID: 556
		public class FloatWeightedSignProbabilityGenerator : Object
		{
			// Token: 0x06000E60 RID: 3680 RVA: 0x0005BA68 File Offset: 0x00059C68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984537, XrefRangeEnd = 984540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatWeightedSignProbabilityGenerator(IRandom random, float probabilityPositive, float probabilityNegative)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedSignProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probabilityPositive;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probabilityNegative;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.FloatWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E61 RID: 3681 RVA: 0x0005BAF0 File Offset: 0x00059CF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984540, XrefRangeEnd = 984543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatWeightedSignProbabilityGenerator(IRandom random, float numeratorPositive, float numeratorNegative, float denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedSignProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.FloatWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E62 RID: 3682 RVA: 0x0005BB8C File Offset: 0x00059D8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984543, XrefRangeEnd = 984546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.FloatWeightedSignProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000E63 RID: 3683 RVA: 0x0005BBDC File Offset: 0x00059DDC
			// Note: this type is marked as 'beforefieldinit'.
			static FloatWeightedSignProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedSignProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "FloatWeightedSignProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedSignProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.FloatWeightedSignProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedSignProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.FloatWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorNonZero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedSignProbabilityGenerator>.NativeClassPtr, "_numeratorNonZero");
				RandomSignOrZero.FloatWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorPositive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedSignProbabilityGenerator>.NativeClassPtr, "_numeratorPositive");
				RandomSignOrZero.FloatWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedSignProbabilityGenerator>.NativeClassPtr, 100665344);
				RandomSignOrZero.FloatWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedSignProbabilityGenerator>.NativeClassPtr, 100665345);
				RandomSignOrZero.FloatWeightedSignProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.FloatWeightedSignProbabilityGenerator>.NativeClassPtr, 100665346);
			}

			// Token: 0x06000E64 RID: 3684 RVA: 0x00002F24 File Offset: 0x00001124
			public FloatWeightedSignProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000189 RID: 393
			// (get) Token: 0x06000E65 RID: 3685 RVA: 0x0005BC80 File Offset: 0x00059E80
			// (set) Token: 0x06000E66 RID: 3686 RVA: 0x0005BCB4 File Offset: 0x00059EB4
			public unsafe IRangeGenerator<float> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.FloatWeightedSignProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.FloatWeightedSignProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700018A RID: 394
			// (get) Token: 0x06000E67 RID: 3687 RVA: 0x0005BCDC File Offset: 0x00059EDC
			// (set) Token: 0x06000E68 RID: 3688 RVA: 0x0005BD04 File Offset: 0x00059F04
			public unsafe float _numeratorNonZero
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.FloatWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorNonZero);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.FloatWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorNonZero)) = value;
				}
			}

			// Token: 0x1700018B RID: 395
			// (get) Token: 0x06000E69 RID: 3689 RVA: 0x0005BD28 File Offset: 0x00059F28
			// (set) Token: 0x06000E6A RID: 3690 RVA: 0x0005BD50 File Offset: 0x00059F50
			public unsafe float _numeratorPositive
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.FloatWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorPositive);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.FloatWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorPositive)) = value;
				}
			}

			// Token: 0x04000A97 RID: 2711
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A98 RID: 2712
			private static readonly IntPtr NativeFieldInfoPtr__numeratorNonZero;

			// Token: 0x04000A99 RID: 2713
			private static readonly IntPtr NativeFieldInfoPtr__numeratorPositive;

			// Token: 0x04000A9A RID: 2714
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0;

			// Token: 0x04000A9B RID: 2715
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_Single_0;

			// Token: 0x04000A9C RID: 2716
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x0200022D RID: 557
		public class DoubleWeightedSignProbabilityGenerator : Object
		{
			// Token: 0x06000E6B RID: 3691 RVA: 0x0005BD74 File Offset: 0x00059F74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984546, XrefRangeEnd = 984549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoubleWeightedSignProbabilityGenerator(IRandom random, double probabilityPositive, double probabilityNegative)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedSignProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probabilityPositive;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probabilityNegative;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.DoubleWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E6C RID: 3692 RVA: 0x0005BDFC File Offset: 0x00059FFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984549, XrefRangeEnd = 984552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoubleWeightedSignProbabilityGenerator(IRandom random, double numeratorPositive, double numeratorNegative, double denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedSignProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorPositive;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numeratorNegative;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.DoubleWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E6D RID: 3693 RVA: 0x0005BE98 File Offset: 0x0005A098
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984552, XrefRangeEnd = 984555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSignOrZero.DoubleWeightedSignProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000E6E RID: 3694 RVA: 0x0005BEE8 File Offset: 0x0005A0E8
			// Note: this type is marked as 'beforefieldinit'.
			static DoubleWeightedSignProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedSignProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSignOrZero>.NativeClassPtr, "DoubleWeightedSignProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedSignProbabilityGenerator>.NativeClassPtr);
				RandomSignOrZero.DoubleWeightedSignProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedSignProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomSignOrZero.DoubleWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorNonZero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedSignProbabilityGenerator>.NativeClassPtr, "_numeratorNonZero");
				RandomSignOrZero.DoubleWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorPositive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedSignProbabilityGenerator>.NativeClassPtr, "_numeratorPositive");
				RandomSignOrZero.DoubleWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedSignProbabilityGenerator>.NativeClassPtr, 100665347);
				RandomSignOrZero.DoubleWeightedSignProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedSignProbabilityGenerator>.NativeClassPtr, 100665348);
				RandomSignOrZero.DoubleWeightedSignProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSignOrZero.DoubleWeightedSignProbabilityGenerator>.NativeClassPtr, 100665349);
			}

			// Token: 0x06000E6F RID: 3695 RVA: 0x00002F24 File Offset: 0x00001124
			public DoubleWeightedSignProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700018C RID: 396
			// (get) Token: 0x06000E70 RID: 3696 RVA: 0x0005BF8C File Offset: 0x0005A18C
			// (set) Token: 0x06000E71 RID: 3697 RVA: 0x0005BFC0 File Offset: 0x0005A1C0
			public unsafe IRangeGenerator<double> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.DoubleWeightedSignProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.DoubleWeightedSignProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700018D RID: 397
			// (get) Token: 0x06000E72 RID: 3698 RVA: 0x0005BFE8 File Offset: 0x0005A1E8
			// (set) Token: 0x06000E73 RID: 3699 RVA: 0x0005C010 File Offset: 0x0005A210
			public unsafe double _numeratorNonZero
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.DoubleWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorNonZero);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.DoubleWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorNonZero)) = value;
				}
			}

			// Token: 0x1700018E RID: 398
			// (get) Token: 0x06000E74 RID: 3700 RVA: 0x0005C034 File Offset: 0x0005A234
			// (set) Token: 0x06000E75 RID: 3701 RVA: 0x0005C05C File Offset: 0x0005A25C
			public unsafe double _numeratorPositive
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.DoubleWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorPositive);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSignOrZero.DoubleWeightedSignProbabilityGenerator.NativeFieldInfoPtr__numeratorPositive)) = value;
				}
			}

			// Token: 0x04000A9D RID: 2717
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000A9E RID: 2718
			private static readonly IntPtr NativeFieldInfoPtr__numeratorNonZero;

			// Token: 0x04000A9F RID: 2719
			private static readonly IntPtr NativeFieldInfoPtr__numeratorPositive;

			// Token: 0x04000AA0 RID: 2720
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0;

			// Token: 0x04000AA1 RID: 2721
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_Double_0;

			// Token: 0x04000AA2 RID: 2722
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Int32_0;
		}
	}
}
