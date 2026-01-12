using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using MakeIt.Random.Detail;

namespace MakeIt.Random
{
	// Token: 0x02000011 RID: 17
	public static class RandomChance : Object
	{
		// Token: 0x060000C6 RID: 198 RVA: 0x00006588 File Offset: 0x00004788
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977111, XrefRangeEnd = 977114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Chance(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_Chance_Public_Static_Boolean_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000065E0 File Offset: 0x000047E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977114, XrefRangeEnd = 977118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IBooleanGenerator MakeChanceGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_MakeChanceGenerator_Public_Static_IBooleanGenerator_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBooleanGenerator>(intPtr3) : null;
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00006640 File Offset: 0x00004840
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 977119, RefRangeEnd = 977121, XrefRangeStart = 977118, XrefRangeEnd = 977119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Chance(this IRandom random, int ratioTrue, int ratioFalse)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioTrue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioFalse;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_Chance_Public_Static_Boolean_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000066C0 File Offset: 0x000048C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977121, XrefRangeEnd = 977127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IBooleanGenerator MakeChanceGenerator(this IRandom random, int ratioTrue, int ratioFalse)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioTrue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioFalse;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_MakeChanceGenerator_Public_Static_IBooleanGenerator_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBooleanGenerator>(intPtr3) : null;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00006744 File Offset: 0x00004944
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 977128, RefRangeEnd = 977130, XrefRangeStart = 977127, XrefRangeEnd = 977128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Chance(this IRandom random, uint ratioTrue, uint ratioFalse)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioTrue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioFalse;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_Chance_Public_Static_Boolean_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x000067C4 File Offset: 0x000049C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977130, XrefRangeEnd = 977136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IBooleanGenerator MakeChanceGenerator(this IRandom random, uint ratioTrue, uint ratioFalse)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioTrue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioFalse;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_MakeChanceGenerator_Public_Static_IBooleanGenerator_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBooleanGenerator>(intPtr3) : null;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00006848 File Offset: 0x00004A48
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 977137, RefRangeEnd = 977139, XrefRangeStart = 977136, XrefRangeEnd = 977137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Chance(this IRandom random, long ratioTrue, long ratioFalse)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioTrue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioFalse;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_Chance_Public_Static_Boolean_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000068C8 File Offset: 0x00004AC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977139, XrefRangeEnd = 977145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IBooleanGenerator MakeChanceGenerator(this IRandom random, long ratioTrue, long ratioFalse)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioTrue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioFalse;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_MakeChanceGenerator_Public_Static_IBooleanGenerator_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBooleanGenerator>(intPtr3) : null;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000694C File Offset: 0x00004B4C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 977146, RefRangeEnd = 977148, XrefRangeStart = 977145, XrefRangeEnd = 977146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Chance(this IRandom random, ulong ratioTrue, ulong ratioFalse)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioTrue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioFalse;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_Chance_Public_Static_Boolean_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000069CC File Offset: 0x00004BCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977148, XrefRangeEnd = 977154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IBooleanGenerator MakeChanceGenerator(this IRandom random, ulong ratioTrue, ulong ratioFalse)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioTrue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioFalse;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_MakeChanceGenerator_Public_Static_IBooleanGenerator_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBooleanGenerator>(intPtr3) : null;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00006A50 File Offset: 0x00004C50
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 977157, RefRangeEnd = 977159, XrefRangeStart = 977154, XrefRangeEnd = 977157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Chance(this IRandom random, float ratioTrue, float ratioFalse)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioTrue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioFalse;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_Chance_Public_Static_Boolean_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00006AD0 File Offset: 0x00004CD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977159, XrefRangeEnd = 977163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IBooleanGenerator MakeChanceGenerator(this IRandom random, float ratioTrue, float ratioFalse)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioTrue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioFalse;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_MakeChanceGenerator_Public_Static_IBooleanGenerator_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBooleanGenerator>(intPtr3) : null;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00006B54 File Offset: 0x00004D54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 977166, RefRangeEnd = 977168, XrefRangeStart = 977163, XrefRangeEnd = 977166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Chance(this IRandom random, double ratioTrue, double ratioFalse)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioTrue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioFalse;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_Chance_Public_Static_Boolean_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00006BD4 File Offset: 0x00004DD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977168, XrefRangeEnd = 977172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IBooleanGenerator MakeChanceGenerator(this IRandom random, double ratioTrue, double ratioFalse)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioTrue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratioFalse;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_MakeChanceGenerator_Public_Static_IBooleanGenerator_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBooleanGenerator>(intPtr3) : null;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00006C58 File Offset: 0x00004E58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977172, XrefRangeEnd = 977175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Probability(this IRandom random, int numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00006CC4 File Offset: 0x00004EC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977175, XrefRangeEnd = 977181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IBooleanGenerator MakeProbabilityGenerator(this IRandom random, int numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBooleanGenerator>(intPtr3) : null;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00006D38 File Offset: 0x00004F38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977181, XrefRangeEnd = 977184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Probability(this IRandom random, uint numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00006DA4 File Offset: 0x00004FA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977184, XrefRangeEnd = 977194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IBooleanGenerator MakeProbabilityGenerator(this IRandom random, uint numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBooleanGenerator>(intPtr3) : null;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00006E18 File Offset: 0x00005018
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977194, XrefRangeEnd = 977197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Probability(this IRandom random, long numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00006E84 File Offset: 0x00005084
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977197, XrefRangeEnd = 977203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IBooleanGenerator MakeProbabilityGenerator(this IRandom random, long numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBooleanGenerator>(intPtr3) : null;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00006EF8 File Offset: 0x000050F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977203, XrefRangeEnd = 977206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Probability(this IRandom random, ulong numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00006F64 File Offset: 0x00005164
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977206, XrefRangeEnd = 977217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IBooleanGenerator MakeProbabilityGenerator(this IRandom random, ulong numerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBooleanGenerator>(intPtr3) : null;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00006FD8 File Offset: 0x000051D8
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 977220, RefRangeEnd = 977230, XrefRangeStart = 977217, XrefRangeEnd = 977220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Probability(this IRandom random, float probability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00007044 File Offset: 0x00005244
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977230, XrefRangeEnd = 977240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IBooleanGenerator MakeProbabilityGenerator(this IRandom random, float probability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBooleanGenerator>(intPtr3) : null;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000070B8 File Offset: 0x000052B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977240, XrefRangeEnd = 977243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Probability(this IRandom random, double probability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00007124 File Offset: 0x00005324
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977243, XrefRangeEnd = 977253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IBooleanGenerator MakeProbabilityGenerator(this IRandom random, double probability)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBooleanGenerator>(intPtr3) : null;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00007198 File Offset: 0x00005398
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977253, XrefRangeEnd = 977254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Probability(this IRandom random, int numerator, int denominator)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00007218 File Offset: 0x00005418
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977254, XrefRangeEnd = 977260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IBooleanGenerator MakeProbabilityGenerator(this IRandom random, int numerator, int denominator)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBooleanGenerator>(intPtr3) : null;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000729C File Offset: 0x0000549C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977260, XrefRangeEnd = 977261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Probability(this IRandom random, uint numerator, uint denominator)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000731C File Offset: 0x0000551C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977261, XrefRangeEnd = 977267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IBooleanGenerator MakeProbabilityGenerator(this IRandom random, uint numerator, uint denominator)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBooleanGenerator>(intPtr3) : null;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000073A0 File Offset: 0x000055A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977267, XrefRangeEnd = 977268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Probability(this IRandom random, long numerator, long denominator)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00007420 File Offset: 0x00005620
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977268, XrefRangeEnd = 977274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IBooleanGenerator MakeProbabilityGenerator(this IRandom random, long numerator, long denominator)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBooleanGenerator>(intPtr3) : null;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x000074A4 File Offset: 0x000056A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977274, XrefRangeEnd = 977275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Probability(this IRandom random, ulong numerator, ulong denominator)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00007524 File Offset: 0x00005724
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977275, XrefRangeEnd = 977281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IBooleanGenerator MakeProbabilityGenerator(this IRandom random, ulong numerator, ulong denominator)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBooleanGenerator>(intPtr3) : null;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000075A8 File Offset: 0x000057A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977281, XrefRangeEnd = 977284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Probability(this IRandom random, float numerator, float denominator)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00007628 File Offset: 0x00005828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977284, XrefRangeEnd = 977288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IBooleanGenerator MakeProbabilityGenerator(this IRandom random, float numerator, float denominator)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBooleanGenerator>(intPtr3) : null;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000076AC File Offset: 0x000058AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977288, XrefRangeEnd = 977291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Probability(this IRandom random, double numerator, double denominator)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000772C File Offset: 0x0000592C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977291, XrefRangeEnd = 977295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IBooleanGenerator MakeProbabilityGenerator(this IRandom random, double numerator, double denominator)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBooleanGenerator>(intPtr3) : null;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x000077B0 File Offset: 0x000059B0
		// Note: this type is marked as 'beforefieldinit'.
		static RandomChance()
		{
			Il2CppClassPointerStore<RandomChance>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "RandomChance");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomChance>.NativeClassPtr);
			RandomChance.NativeMethodInfoPtr_Chance_Public_Static_Boolean_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663433);
			RandomChance.NativeMethodInfoPtr_MakeChanceGenerator_Public_Static_IBooleanGenerator_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663434);
			RandomChance.NativeMethodInfoPtr_Chance_Public_Static_Boolean_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663435);
			RandomChance.NativeMethodInfoPtr_MakeChanceGenerator_Public_Static_IBooleanGenerator_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663436);
			RandomChance.NativeMethodInfoPtr_Chance_Public_Static_Boolean_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663437);
			RandomChance.NativeMethodInfoPtr_MakeChanceGenerator_Public_Static_IBooleanGenerator_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663438);
			RandomChance.NativeMethodInfoPtr_Chance_Public_Static_Boolean_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663439);
			RandomChance.NativeMethodInfoPtr_MakeChanceGenerator_Public_Static_IBooleanGenerator_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663440);
			RandomChance.NativeMethodInfoPtr_Chance_Public_Static_Boolean_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663441);
			RandomChance.NativeMethodInfoPtr_MakeChanceGenerator_Public_Static_IBooleanGenerator_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663442);
			RandomChance.NativeMethodInfoPtr_Chance_Public_Static_Boolean_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663443);
			RandomChance.NativeMethodInfoPtr_MakeChanceGenerator_Public_Static_IBooleanGenerator_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663444);
			RandomChance.NativeMethodInfoPtr_Chance_Public_Static_Boolean_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663445);
			RandomChance.NativeMethodInfoPtr_MakeChanceGenerator_Public_Static_IBooleanGenerator_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663446);
			RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663447);
			RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663448);
			RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663449);
			RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663450);
			RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663451);
			RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663452);
			RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663453);
			RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663454);
			RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663455);
			RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663456);
			RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663457);
			RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663458);
			RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663459);
			RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663460);
			RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663461);
			RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663462);
			RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663463);
			RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663464);
			RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663465);
			RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663466);
			RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663467);
			RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663468);
			RandomChance.NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663469);
			RandomChance.NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, 100663470);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00002F24 File Offset: 0x00001124
		public RandomChance(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_Chance_Public_Static_Boolean_IRandom_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_MakeChanceGenerator_Public_Static_IBooleanGenerator_IRandom_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_Chance_Public_Static_Boolean_IRandom_Int32_Int32_0;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeMethodInfoPtr_MakeChanceGenerator_Public_Static_IBooleanGenerator_IRandom_Int32_Int32_0;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeMethodInfoPtr_Chance_Public_Static_Boolean_IRandom_UInt32_UInt32_0;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeMethodInfoPtr_MakeChanceGenerator_Public_Static_IBooleanGenerator_IRandom_UInt32_UInt32_0;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeMethodInfoPtr_Chance_Public_Static_Boolean_IRandom_Int64_Int64_0;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeMethodInfoPtr_MakeChanceGenerator_Public_Static_IBooleanGenerator_IRandom_Int64_Int64_0;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeMethodInfoPtr_Chance_Public_Static_Boolean_IRandom_UInt64_UInt64_0;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeMethodInfoPtr_MakeChanceGenerator_Public_Static_IBooleanGenerator_IRandom_UInt64_UInt64_0;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeMethodInfoPtr_Chance_Public_Static_Boolean_IRandom_Single_Single_0;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeMethodInfoPtr_MakeChanceGenerator_Public_Static_IBooleanGenerator_IRandom_Single_Single_0;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeMethodInfoPtr_Chance_Public_Static_Boolean_IRandom_Double_Double_0;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeMethodInfoPtr_MakeChanceGenerator_Public_Static_IBooleanGenerator_IRandom_Double_Double_0;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Int32_0;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Int32_0;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_UInt32_0;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_UInt32_0;

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Int64_0;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Int64_0;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_UInt64_0;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_UInt64_0;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Single_0;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Single_0;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Double_0;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Double_0;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Int32_Int32_0;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Int32_Int32_0;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_UInt32_UInt32_0;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_UInt32_UInt32_0;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Int64_Int64_0;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Int64_Int64_0;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_UInt64_UInt64_0;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_UInt64_UInt64_0;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Single_Single_0;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Single_Single_0;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeMethodInfoPtr_Probability_Public_Static_Boolean_IRandom_Double_Double_0;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeMethodInfoPtr_MakeProbabilityGenerator_Public_Static_IBooleanGenerator_IRandom_Double_Double_0;

		// Token: 0x02000012 RID: 18
		public class UniformChanceGenerator : BufferedBitGenerator
		{
			// Token: 0x060000EE RID: 238 RVA: 0x00007AD8 File Offset: 0x00005CD8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 503658, RefRangeEnd = 503659, XrefRangeStart = 503658, XrefRangeEnd = 503659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UniformChanceGenerator(IRandom random)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomChance.UniformChanceGenerator>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.UniformChanceGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060000EF RID: 239 RVA: 0x00007B3C File Offset: 0x00005D3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977027, XrefRangeEnd = 977028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.UniformChanceGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060000F0 RID: 240 RVA: 0x00007B8C File Offset: 0x00005D8C
			// Note: this type is marked as 'beforefieldinit'.
			static UniformChanceGenerator()
			{
				Il2CppClassPointerStore<RandomChance.UniformChanceGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, "UniformChanceGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomChance.UniformChanceGenerator>.NativeClassPtr);
				RandomChance.UniformChanceGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance.UniformChanceGenerator>.NativeClassPtr, 100663471);
				RandomChance.UniformChanceGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance.UniformChanceGenerator>.NativeClassPtr, 100663472);
			}

			// Token: 0x060000F1 RID: 241 RVA: 0x00005DB3 File Offset: 0x00003FB3
			public UniformChanceGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040000BC RID: 188
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

			// Token: 0x040000BD RID: 189
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Boolean_0;
		}

		// Token: 0x02000013 RID: 19
		public class IntWeightedProbabilityGenerator : Object
		{
			// Token: 0x060000F2 RID: 242 RVA: 0x00007BE0 File Offset: 0x00005DE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977028, XrefRangeEnd = 977031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IntWeightedProbabilityGenerator(IRandom random, int numerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomChance.IntWeightedProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.IntWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000F3 RID: 243 RVA: 0x00007C58 File Offset: 0x00005E58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977031, XrefRangeEnd = 977034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IntWeightedProbabilityGenerator(IRandom random, int numerator, int denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomChance.IntWeightedProbabilityGenerator>.NativeClassPtr))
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.IntWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000F4 RID: 244 RVA: 0x00007CE0 File Offset: 0x00005EE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977034, XrefRangeEnd = 977037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.IntWeightedProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060000F5 RID: 245 RVA: 0x00007D30 File Offset: 0x00005F30
			// Note: this type is marked as 'beforefieldinit'.
			static IntWeightedProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomChance.IntWeightedProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, "IntWeightedProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomChance.IntWeightedProbabilityGenerator>.NativeClassPtr);
				RandomChance.IntWeightedProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomChance.IntWeightedProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomChance.IntWeightedProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomChance.IntWeightedProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomChance.IntWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance.IntWeightedProbabilityGenerator>.NativeClassPtr, 100663473);
				RandomChance.IntWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance.IntWeightedProbabilityGenerator>.NativeClassPtr, 100663474);
				RandomChance.IntWeightedProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance.IntWeightedProbabilityGenerator>.NativeClassPtr, 100663475);
			}

			// Token: 0x060000F6 RID: 246 RVA: 0x00002F24 File Offset: 0x00001124
			public IntWeightedProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x060000F7 RID: 247 RVA: 0x00007DC0 File Offset: 0x00005FC0
			// (set) Token: 0x060000F8 RID: 248 RVA: 0x00007DF4 File Offset: 0x00005FF4
			public unsafe IRangeGenerator<int> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.IntWeightedProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.IntWeightedProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x060000F9 RID: 249 RVA: 0x00007E1C File Offset: 0x0000601C
			// (set) Token: 0x060000FA RID: 250 RVA: 0x00007E44 File Offset: 0x00006044
			public unsafe int _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.IntWeightedProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.IntWeightedProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x040000BE RID: 190
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x040000BF RID: 191
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x040000C0 RID: 192
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_0;

			// Token: 0x040000C1 RID: 193
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_0;

			// Token: 0x040000C2 RID: 194
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Boolean_0;
		}

		// Token: 0x02000014 RID: 20
		public class UIntWeightedProbabilityGenerator : Object
		{
			// Token: 0x060000FB RID: 251 RVA: 0x00007E68 File Offset: 0x00006068
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977037, XrefRangeEnd = 977044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UIntWeightedProbabilityGenerator(IRandom random, uint numerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomChance.UIntWeightedProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.UIntWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000FC RID: 252 RVA: 0x00007EE0 File Offset: 0x000060E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977044, XrefRangeEnd = 977047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UIntWeightedProbabilityGenerator(IRandom random, uint numerator, uint denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomChance.UIntWeightedProbabilityGenerator>.NativeClassPtr))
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.UIntWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000FD RID: 253 RVA: 0x00007F68 File Offset: 0x00006168
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977047, XrefRangeEnd = 977050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.UIntWeightedProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060000FE RID: 254 RVA: 0x00007FB8 File Offset: 0x000061B8
			// Note: this type is marked as 'beforefieldinit'.
			static UIntWeightedProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomChance.UIntWeightedProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, "UIntWeightedProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomChance.UIntWeightedProbabilityGenerator>.NativeClassPtr);
				RandomChance.UIntWeightedProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomChance.UIntWeightedProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomChance.UIntWeightedProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomChance.UIntWeightedProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomChance.UIntWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance.UIntWeightedProbabilityGenerator>.NativeClassPtr, 100663476);
				RandomChance.UIntWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance.UIntWeightedProbabilityGenerator>.NativeClassPtr, 100663477);
				RandomChance.UIntWeightedProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance.UIntWeightedProbabilityGenerator>.NativeClassPtr, 100663478);
			}

			// Token: 0x060000FF RID: 255 RVA: 0x00002F24 File Offset: 0x00001124
			public UIntWeightedProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x06000100 RID: 256 RVA: 0x00008048 File Offset: 0x00006248
			// (set) Token: 0x06000101 RID: 257 RVA: 0x0000807C File Offset: 0x0000627C
			public unsafe IRangeGenerator<uint> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.UIntWeightedProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<uint>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.UIntWeightedProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x06000102 RID: 258 RVA: 0x000080A4 File Offset: 0x000062A4
			// (set) Token: 0x06000103 RID: 259 RVA: 0x000080CC File Offset: 0x000062CC
			public unsafe uint _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.UIntWeightedProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.UIntWeightedProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x040000C3 RID: 195
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x040000C4 RID: 196
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x040000C5 RID: 197
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_0;

			// Token: 0x040000C6 RID: 198
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt32_UInt32_0;

			// Token: 0x040000C7 RID: 199
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Boolean_0;
		}

		// Token: 0x02000015 RID: 21
		public class LongWeightedProbabilityGenerator : Object
		{
			// Token: 0x06000104 RID: 260 RVA: 0x000080F0 File Offset: 0x000062F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977050, XrefRangeEnd = 977053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LongWeightedProbabilityGenerator(IRandom random, long numerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomChance.LongWeightedProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.LongWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000105 RID: 261 RVA: 0x00008168 File Offset: 0x00006368
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977053, XrefRangeEnd = 977056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LongWeightedProbabilityGenerator(IRandom random, long numerator, long denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomChance.LongWeightedProbabilityGenerator>.NativeClassPtr))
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.LongWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000106 RID: 262 RVA: 0x000081F0 File Offset: 0x000063F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977056, XrefRangeEnd = 977059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.LongWeightedProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000107 RID: 263 RVA: 0x00008240 File Offset: 0x00006440
			// Note: this type is marked as 'beforefieldinit'.
			static LongWeightedProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomChance.LongWeightedProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, "LongWeightedProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomChance.LongWeightedProbabilityGenerator>.NativeClassPtr);
				RandomChance.LongWeightedProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomChance.LongWeightedProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomChance.LongWeightedProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomChance.LongWeightedProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomChance.LongWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance.LongWeightedProbabilityGenerator>.NativeClassPtr, 100663479);
				RandomChance.LongWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance.LongWeightedProbabilityGenerator>.NativeClassPtr, 100663480);
				RandomChance.LongWeightedProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance.LongWeightedProbabilityGenerator>.NativeClassPtr, 100663481);
			}

			// Token: 0x06000108 RID: 264 RVA: 0x00002F24 File Offset: 0x00001124
			public LongWeightedProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x06000109 RID: 265 RVA: 0x000082D0 File Offset: 0x000064D0
			// (set) Token: 0x0600010A RID: 266 RVA: 0x00008304 File Offset: 0x00006504
			public unsafe IRangeGenerator<long> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.LongWeightedProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<long>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.LongWeightedProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x0600010B RID: 267 RVA: 0x0000832C File Offset: 0x0000652C
			// (set) Token: 0x0600010C RID: 268 RVA: 0x00008354 File Offset: 0x00006554
			public unsafe long _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.LongWeightedProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.LongWeightedProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x040000C8 RID: 200
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x040000C9 RID: 201
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x040000CA RID: 202
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_0;

			// Token: 0x040000CB RID: 203
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int64_Int64_0;

			// Token: 0x040000CC RID: 204
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Boolean_0;
		}

		// Token: 0x02000016 RID: 22
		public class ULongWeightedProbabilityGenerator : Object
		{
			// Token: 0x0600010D RID: 269 RVA: 0x00008378 File Offset: 0x00006578
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977059, XrefRangeEnd = 977067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ULongWeightedProbabilityGenerator(IRandom random, ulong numerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomChance.ULongWeightedProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.ULongWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600010E RID: 270 RVA: 0x000083F0 File Offset: 0x000065F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977067, XrefRangeEnd = 977070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ULongWeightedProbabilityGenerator(IRandom random, ulong numerator, ulong denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomChance.ULongWeightedProbabilityGenerator>.NativeClassPtr))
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.ULongWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600010F RID: 271 RVA: 0x00008478 File Offset: 0x00006678
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977070, XrefRangeEnd = 977073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.ULongWeightedProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000110 RID: 272 RVA: 0x000084C8 File Offset: 0x000066C8
			// Note: this type is marked as 'beforefieldinit'.
			static ULongWeightedProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomChance.ULongWeightedProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, "ULongWeightedProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomChance.ULongWeightedProbabilityGenerator>.NativeClassPtr);
				RandomChance.ULongWeightedProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomChance.ULongWeightedProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomChance.ULongWeightedProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomChance.ULongWeightedProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomChance.ULongWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance.ULongWeightedProbabilityGenerator>.NativeClassPtr, 100663482);
				RandomChance.ULongWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance.ULongWeightedProbabilityGenerator>.NativeClassPtr, 100663483);
				RandomChance.ULongWeightedProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance.ULongWeightedProbabilityGenerator>.NativeClassPtr, 100663484);
			}

			// Token: 0x06000111 RID: 273 RVA: 0x00002F24 File Offset: 0x00001124
			public ULongWeightedProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x06000112 RID: 274 RVA: 0x00008558 File Offset: 0x00006758
			// (set) Token: 0x06000113 RID: 275 RVA: 0x0000858C File Offset: 0x0000678C
			public unsafe IRangeGenerator<ulong> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.ULongWeightedProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ulong>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.ULongWeightedProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x06000114 RID: 276 RVA: 0x000085B4 File Offset: 0x000067B4
			// (set) Token: 0x06000115 RID: 277 RVA: 0x000085DC File Offset: 0x000067DC
			public unsafe ulong _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.ULongWeightedProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.ULongWeightedProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x040000CD RID: 205
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x040000CE RID: 206
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x040000CF RID: 207
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_0;

			// Token: 0x040000D0 RID: 208
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0;

			// Token: 0x040000D1 RID: 209
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Boolean_0;
		}

		// Token: 0x02000017 RID: 23
		public class FloatWeightedProbabilityGenerator : Object
		{
			// Token: 0x06000116 RID: 278 RVA: 0x00008600 File Offset: 0x00006800
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977073, XrefRangeEnd = 977080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatWeightedProbabilityGenerator(IRandom random, float numerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomChance.FloatWeightedProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.FloatWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000117 RID: 279 RVA: 0x00008678 File Offset: 0x00006878
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 977087, RefRangeEnd = 977089, XrefRangeStart = 977080, XrefRangeEnd = 977087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatWeightedProbabilityGenerator(IRandom random, float numerator, float denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomChance.FloatWeightedProbabilityGenerator>.NativeClassPtr))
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.FloatWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000118 RID: 280 RVA: 0x00008700 File Offset: 0x00006900
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977089, XrefRangeEnd = 977092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.FloatWeightedProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000119 RID: 281 RVA: 0x00008750 File Offset: 0x00006950
			// Note: this type is marked as 'beforefieldinit'.
			static FloatWeightedProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomChance.FloatWeightedProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, "FloatWeightedProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomChance.FloatWeightedProbabilityGenerator>.NativeClassPtr);
				RandomChance.FloatWeightedProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomChance.FloatWeightedProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomChance.FloatWeightedProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomChance.FloatWeightedProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomChance.FloatWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance.FloatWeightedProbabilityGenerator>.NativeClassPtr, 100663485);
				RandomChance.FloatWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance.FloatWeightedProbabilityGenerator>.NativeClassPtr, 100663486);
				RandomChance.FloatWeightedProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance.FloatWeightedProbabilityGenerator>.NativeClassPtr, 100663487);
			}

			// Token: 0x0600011A RID: 282 RVA: 0x00002F24 File Offset: 0x00001124
			public FloatWeightedProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x0600011B RID: 283 RVA: 0x000087E0 File Offset: 0x000069E0
			// (set) Token: 0x0600011C RID: 284 RVA: 0x00008814 File Offset: 0x00006A14
			public unsafe IRangeGenerator<float> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.FloatWeightedProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.FloatWeightedProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x0600011D RID: 285 RVA: 0x0000883C File Offset: 0x00006A3C
			// (set) Token: 0x0600011E RID: 286 RVA: 0x00008864 File Offset: 0x00006A64
			public unsafe float _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.FloatWeightedProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.FloatWeightedProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x040000D2 RID: 210
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x040000D3 RID: 211
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x040000D4 RID: 212
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_0;

			// Token: 0x040000D5 RID: 213
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0;

			// Token: 0x040000D6 RID: 214
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Boolean_0;
		}

		// Token: 0x02000018 RID: 24
		public class DoubleWeightedProbabilityGenerator : Object
		{
			// Token: 0x0600011F RID: 287 RVA: 0x00008888 File Offset: 0x00006A88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977092, XrefRangeEnd = 977099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoubleWeightedProbabilityGenerator(IRandom random, double numerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomChance.DoubleWeightedProbabilityGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.DoubleWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000120 RID: 288 RVA: 0x00008900 File Offset: 0x00006B00
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 977106, RefRangeEnd = 977108, XrefRangeStart = 977099, XrefRangeEnd = 977106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoubleWeightedProbabilityGenerator(IRandom random, double numerator, double denominator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomChance.DoubleWeightedProbabilityGenerator>.NativeClassPtr))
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.DoubleWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000121 RID: 289 RVA: 0x00008988 File Offset: 0x00006B88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977108, XrefRangeEnd = 977111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomChance.DoubleWeightedProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000122 RID: 290 RVA: 0x000089D8 File Offset: 0x00006BD8
			// Note: this type is marked as 'beforefieldinit'.
			static DoubleWeightedProbabilityGenerator()
			{
				Il2CppClassPointerStore<RandomChance.DoubleWeightedProbabilityGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomChance>.NativeClassPtr, "DoubleWeightedProbabilityGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomChance.DoubleWeightedProbabilityGenerator>.NativeClassPtr);
				RandomChance.DoubleWeightedProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomChance.DoubleWeightedProbabilityGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomChance.DoubleWeightedProbabilityGenerator.NativeFieldInfoPtr__numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomChance.DoubleWeightedProbabilityGenerator>.NativeClassPtr, "_numerator");
				RandomChance.DoubleWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance.DoubleWeightedProbabilityGenerator>.NativeClassPtr, 100663488);
				RandomChance.DoubleWeightedProbabilityGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance.DoubleWeightedProbabilityGenerator>.NativeClassPtr, 100663489);
				RandomChance.DoubleWeightedProbabilityGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomChance.DoubleWeightedProbabilityGenerator>.NativeClassPtr, 100663490);
			}

			// Token: 0x06000123 RID: 291 RVA: 0x00002F24 File Offset: 0x00001124
			public DoubleWeightedProbabilityGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x06000124 RID: 292 RVA: 0x00008A68 File Offset: 0x00006C68
			// (set) Token: 0x06000125 RID: 293 RVA: 0x00008A9C File Offset: 0x00006C9C
			public unsafe IRangeGenerator<double> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.DoubleWeightedProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<double>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.DoubleWeightedProbabilityGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x06000126 RID: 294 RVA: 0x00008AC4 File Offset: 0x00006CC4
			// (set) Token: 0x06000127 RID: 295 RVA: 0x00008AEC File Offset: 0x00006CEC
			public unsafe double _numerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.DoubleWeightedProbabilityGenerator.NativeFieldInfoPtr__numerator);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomChance.DoubleWeightedProbabilityGenerator.NativeFieldInfoPtr__numerator)) = value;
				}
			}

			// Token: 0x040000D7 RID: 215
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x040000D8 RID: 216
			private static readonly IntPtr NativeFieldInfoPtr__numerator;

			// Token: 0x040000D9 RID: 217
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_0;

			// Token: 0x040000DA RID: 218
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0;

			// Token: 0x040000DB RID: 219
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Boolean_0;
		}
	}
}
