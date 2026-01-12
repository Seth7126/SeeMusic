using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Text.RegularExpressions;

namespace MakeIt.Random
{
	// Token: 0x0200001A RID: 26
	public static class RandomDice : Object
	{
		// Token: 0x0600012D RID: 301 RVA: 0x00008C98 File Offset: 0x00006E98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977332, XrefRangeEnd = 977333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RollDie(this IRandom random, int sides)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDie_Public_Static_Int32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00008D04 File Offset: 0x00006F04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977333, XrefRangeEnd = 977337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RollDie(this IRangeGenerator<int> dieGenerator)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDie_Public_Static_Int32_IRangeGenerator_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00008D5C File Offset: 0x00006F5C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 977343, RefRangeEnd = 977347, XrefRangeStart = 977337, XrefRangeEnd = 977343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<int> RollDice(this IRandom random, int quantity, int sides)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDice_Public_Static_Il2CppStructArray_1_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00008DE0 File Offset: 0x00006FE0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 977353, RefRangeEnd = 977357, XrefRangeStart = 977347, XrefRangeEnd = 977353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<int> RollDice(this IRangeGenerator<int> dieGenerator, int quantity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDice_Public_Static_Il2CppStructArray_1_Int32_IRangeGenerator_1_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00008E54 File Offset: 0x00007054
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 977360, RefRangeEnd = 977368, XrefRangeStart = 977357, XrefRangeEnd = 977360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDice(this IRandom random, int quantity, int sides, Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDice_Public_Static_Void_IRandom_Int32_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00008EDC File Offset: 0x000070DC
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 977371, RefRangeEnd = 977381, XrefRangeStart = 977368, XrefRangeEnd = 977371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDice(this IRangeGenerator<int> dieGenerator, int quantity, Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDice_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00008F54 File Offset: 0x00007154
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 977391, RefRangeEnd = 977397, XrefRangeStart = 977381, XrefRangeEnd = 977391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDice(this IRandom random, int quantity, int sides, List<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDice_Public_Static_Void_IRandom_Int32_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00008FDC File Offset: 0x000071DC
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 977407, RefRangeEnd = 977419, XrefRangeStart = 977397, XrefRangeEnd = 977407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDice(this IRangeGenerator<int> dieGenerator, int quantity, List<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDice_Public_Static_Void_IRangeGenerator_1_Int32_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00009054 File Offset: 0x00007254
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977419, XrefRangeEnd = 977422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDice(this IRandom random, int quantity, int sides)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000090D4 File Offset: 0x000072D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977422, XrefRangeEnd = 977425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDice(this IRangeGenerator<int> dieGenerator, int quantity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00009140 File Offset: 0x00007340
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977425, XrefRangeEnd = 977432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDice(this IRandom random, int quantity, int sides, out Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRandom_Int32_Int32_byref_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			dice = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x000091F0 File Offset: 0x000073F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977432, XrefRangeEnd = 977439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDice(this IRangeGenerator<int> dieGenerator, int quantity, out Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_byref_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			dice = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000928C File Offset: 0x0000748C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977439, XrefRangeEnd = 977442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDice(this IRandom random, int quantity, int sides, Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRandom_Int32_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00009324 File Offset: 0x00007524
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 977445, RefRangeEnd = 977446, XrefRangeStart = 977442, XrefRangeEnd = 977445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDice(this IRangeGenerator<int> dieGenerator, int quantity, Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x000093A8 File Offset: 0x000075A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977446, XrefRangeEnd = 977456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDice(this IRandom random, int quantity, int sides, List<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRandom_Int32_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00009440 File Offset: 0x00007640
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977456, XrefRangeEnd = 977466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDice(this IRangeGenerator<int> dieGenerator, int quantity, List<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x000094C4 File Offset: 0x000076C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977466, XrefRangeEnd = 977467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Sum(Il2CppStructArray<int> dice)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dice);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_Sum_Private_Static_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000951C File Offset: 0x0000771C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977467, XrefRangeEnd = 977472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Sum(List<int> dice)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dice);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_Sum_Private_Static_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00009574 File Offset: 0x00007774
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 977485, RefRangeEnd = 977503, XrefRangeStart = 977472, XrefRangeEnd = 977485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FindMinIndex(IList<int> dice)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dice);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_FindMinIndex_Private_Static_Int32_IList_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000095CC File Offset: 0x000077CC
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 977516, RefRangeEnd = 977534, XrefRangeStart = 977503, XrefRangeEnd = 977516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FindMaxIndex(IList<int> dice)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dice);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_FindMaxIndex_Private_Static_Int32_IList_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00009624 File Offset: 0x00007824
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 977544, RefRangeEnd = 977550, XrefRangeStart = 977534, XrefRangeEnd = 977544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollAdditionalKeepHighest(this IRandom random, int additionalQuantity, int sides, IList<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref additionalQuantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollAdditionalKeepHighest_Private_Static_Void_IRandom_Int32_Int32_IList_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x000096AC File Offset: 0x000078AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977550, XrefRangeEnd = 977562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollAdditionalKeepHighest(this IRangeGenerator<int> dieGenerator, int additionalQuantity, IList<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref additionalQuantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollAdditionalKeepHighest_Private_Static_Void_IRangeGenerator_1_Int32_Int32_IList_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00009724 File Offset: 0x00007924
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 977573, RefRangeEnd = 977575, XrefRangeStart = 977562, XrefRangeEnd = 977573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollAdditionalKeepHighest(this IRandom random, int additionalQuantity, int sides, IList<int> dice, Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref additionalQuantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollAdditionalKeepHighest_Private_Static_Void_IRandom_Int32_Int32_IList_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000097C4 File Offset: 0x000079C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 977588, RefRangeEnd = 977590, XrefRangeStart = 977575, XrefRangeEnd = 977588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollAdditionalKeepHighest(this IRangeGenerator<int> dieGenerator, int additionalQuantity, IList<int> dice, Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref additionalQuantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollAdditionalKeepHighest_Private_Static_Void_IRangeGenerator_1_Int32_Int32_IList_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00009854 File Offset: 0x00007A54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977590, XrefRangeEnd = 977608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollAdditionalKeepHighest(this IRandom random, int additionalQuantity, int sides, IList<int> dice, List<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref additionalQuantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollAdditionalKeepHighest_Private_Static_Void_IRandom_Int32_Int32_IList_1_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x000098F4 File Offset: 0x00007AF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977608, XrefRangeEnd = 977628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollAdditionalKeepHighest(this IRangeGenerator<int> dieGenerator, int additionalQuantity, IList<int> dice, List<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref additionalQuantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollAdditionalKeepHighest_Private_Static_Void_IRangeGenerator_1_Int32_Int32_IList_1_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00009984 File Offset: 0x00007B84
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 977638, RefRangeEnd = 977644, XrefRangeStart = 977628, XrefRangeEnd = 977638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollAdditionalKeepLowest(this IRandom random, int additionalQuantity, int sides, IList<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref additionalQuantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollAdditionalKeepLowest_Private_Static_Void_IRandom_Int32_Int32_IList_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00009A0C File Offset: 0x00007C0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977644, XrefRangeEnd = 977656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollAdditionalKeepLowest(this IRangeGenerator<int> dieGenerator, int additionalQuantity, IList<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref additionalQuantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollAdditionalKeepLowest_Private_Static_Void_IRangeGenerator_1_Int32_Int32_IList_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00009A84 File Offset: 0x00007C84
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 977667, RefRangeEnd = 977669, XrefRangeStart = 977656, XrefRangeEnd = 977667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollAdditionalKeepLowest(this IRandom random, int additionalQuantity, int sides, IList<int> dice, Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref additionalQuantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollAdditionalKeepLowest_Private_Static_Void_IRandom_Int32_Int32_IList_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00009B24 File Offset: 0x00007D24
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 977682, RefRangeEnd = 977684, XrefRangeStart = 977669, XrefRangeEnd = 977682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollAdditionalKeepLowest(this IRangeGenerator<int> dieGenerator, int additionalQuantity, IList<int> dice, Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref additionalQuantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollAdditionalKeepLowest_Private_Static_Void_IRangeGenerator_1_Int32_Int32_IList_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00009BB4 File Offset: 0x00007DB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977684, XrefRangeEnd = 977702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollAdditionalKeepLowest(this IRandom random, int additionalQuantity, int sides, IList<int> dice, List<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref additionalQuantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollAdditionalKeepLowest_Private_Static_Void_IRandom_Int32_Int32_IList_1_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00009C54 File Offset: 0x00007E54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977702, XrefRangeEnd = 977722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollAdditionalKeepLowest(this IRangeGenerator<int> dieGenerator, int additionalQuantity, IList<int> dice, List<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref additionalQuantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollAdditionalKeepLowest_Private_Static_Void_IRangeGenerator_1_Int32_Int32_IList_1_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00009CE4 File Offset: 0x00007EE4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 977727, RefRangeEnd = 977731, XrefRangeStart = 977722, XrefRangeEnd = 977727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<int> RollDiceKeepHighest(this IRandom random, int quantity, int sides, int keepQuantity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Il2CppStructArray_1_Int32_IRandom_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00009D7C File Offset: 0x00007F7C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 977747, RefRangeEnd = 977751, XrefRangeStart = 977731, XrefRangeEnd = 977747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<int> RollDiceKeepHighest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Il2CppStructArray_1_Int32_IRangeGenerator_1_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00009E00 File Offset: 0x00008000
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 977756, RefRangeEnd = 977758, XrefRangeStart = 977751, XrefRangeEnd = 977756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceKeepHighest(this IRandom random, int quantity, int sides, int keepQuantity, Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00009E9C File Offset: 0x0000809C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977758, XrefRangeEnd = 977774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceKeepHighest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity, Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00009F24 File Offset: 0x00008124
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 977779, RefRangeEnd = 977783, XrefRangeStart = 977774, XrefRangeEnd = 977779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceKeepHighest(this IRandom random, int quantity, int sides, int keepQuantity, Il2CppStructArray<int> dice, Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00009FD8 File Offset: 0x000081D8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 977788, RefRangeEnd = 977791, XrefRangeStart = 977783, XrefRangeEnd = 977788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceKeepHighest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity, Il2CppStructArray<int> dice, Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000A078 File Offset: 0x00008278
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 977796, RefRangeEnd = 977798, XrefRangeStart = 977791, XrefRangeEnd = 977796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceKeepHighest(this IRandom random, int quantity, int sides, int keepQuantity, List<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000A114 File Offset: 0x00008314
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977798, XrefRangeEnd = 977814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceKeepHighest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity, List<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000A19C File Offset: 0x0000839C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 977836, RefRangeEnd = 977839, XrefRangeStart = 977814, XrefRangeEnd = 977836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceKeepHighest(this IRandom random, int quantity, int sides, int keepQuantity, List<int> dice, List<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0000A250 File Offset: 0x00008450
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977839, XrefRangeEnd = 977863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceKeepHighest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity, List<int> dice, List<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000A2F0 File Offset: 0x000084F0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 977868, RefRangeEnd = 977872, XrefRangeStart = 977863, XrefRangeEnd = 977868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<int> RollDiceKeepLowest(this IRandom random, int quantity, int sides, int keepQuantity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Il2CppStructArray_1_Int32_IRandom_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0000A388 File Offset: 0x00008588
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 977888, RefRangeEnd = 977892, XrefRangeStart = 977872, XrefRangeEnd = 977888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<int> RollDiceKeepLowest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Il2CppStructArray_1_Int32_IRangeGenerator_1_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000A40C File Offset: 0x0000860C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 977897, RefRangeEnd = 977899, XrefRangeStart = 977892, XrefRangeEnd = 977897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceKeepLowest(this IRandom random, int quantity, int sides, int keepQuantity, Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000A4A8 File Offset: 0x000086A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977899, XrefRangeEnd = 977915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceKeepLowest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity, Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0000A530 File Offset: 0x00008730
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 977920, RefRangeEnd = 977924, XrefRangeStart = 977915, XrefRangeEnd = 977920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceKeepLowest(this IRandom random, int quantity, int sides, int keepQuantity, Il2CppStructArray<int> dice, Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000A5E4 File Offset: 0x000087E4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 977929, RefRangeEnd = 977932, XrefRangeStart = 977924, XrefRangeEnd = 977929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceKeepLowest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity, Il2CppStructArray<int> dice, Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000A684 File Offset: 0x00008884
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 977937, RefRangeEnd = 977939, XrefRangeStart = 977932, XrefRangeEnd = 977937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceKeepLowest(this IRandom random, int quantity, int sides, int keepQuantity, List<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0000A720 File Offset: 0x00008920
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977939, XrefRangeEnd = 977955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceKeepLowest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity, List<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000A7A8 File Offset: 0x000089A8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 977977, RefRangeEnd = 977980, XrefRangeStart = 977955, XrefRangeEnd = 977977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceKeepLowest(this IRandom random, int quantity, int sides, int keepQuantity, List<int> dice, List<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000A85C File Offset: 0x00008A5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977980, XrefRangeEnd = 978004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceKeepLowest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity, List<int> dice, List<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000A8FC File Offset: 0x00008AFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978004, XrefRangeEnd = 978012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<int> RollDiceDropHighest(this IRandom random, int quantity, int sides, int dropQuantity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Il2CppStructArray_1_Int32_IRandom_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000A994 File Offset: 0x00008B94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978012, XrefRangeEnd = 978031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<int> RollDiceDropHighest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Il2CppStructArray_1_Int32_IRangeGenerator_1_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000AA18 File Offset: 0x00008C18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978031, XrefRangeEnd = 978039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceDropHighest(this IRandom random, int quantity, int sides, int dropQuantity, Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000AAB4 File Offset: 0x00008CB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978039, XrefRangeEnd = 978058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceDropHighest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity, Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000AB3C File Offset: 0x00008D3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978058, XrefRangeEnd = 978066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceDropHighest(this IRandom random, int quantity, int sides, int dropQuantity, Il2CppStructArray<int> dice, Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000ABF0 File Offset: 0x00008DF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978066, XrefRangeEnd = 978074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceDropHighest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity, Il2CppStructArray<int> dice, Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000AC90 File Offset: 0x00008E90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978074, XrefRangeEnd = 978082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceDropHighest(this IRandom random, int quantity, int sides, int dropQuantity, List<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000AD2C File Offset: 0x00008F2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978082, XrefRangeEnd = 978101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceDropHighest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity, List<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000ADB4 File Offset: 0x00008FB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978101, XrefRangeEnd = 978105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceDropHighest(this IRandom random, int quantity, int sides, int dropQuantity, List<int> dice, List<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0000AE68 File Offset: 0x00009068
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978105, XrefRangeEnd = 978132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceDropHighest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity, List<int> dice, List<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000AF08 File Offset: 0x00009108
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978132, XrefRangeEnd = 978140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<int> RollDiceDropLowest(this IRandom random, int quantity, int sides, int dropQuantity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Il2CppStructArray_1_Int32_IRandom_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000AFA0 File Offset: 0x000091A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978140, XrefRangeEnd = 978159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<int> RollDiceDropLowest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Il2CppStructArray_1_Int32_IRangeGenerator_1_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000B024 File Offset: 0x00009224
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978159, XrefRangeEnd = 978167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceDropLowest(this IRandom random, int quantity, int sides, int dropQuantity, Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000B0C0 File Offset: 0x000092C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978167, XrefRangeEnd = 978186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceDropLowest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity, Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000B148 File Offset: 0x00009348
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978186, XrefRangeEnd = 978194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceDropLowest(this IRandom random, int quantity, int sides, int dropQuantity, Il2CppStructArray<int> dice, Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000B1FC File Offset: 0x000093FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978194, XrefRangeEnd = 978202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceDropLowest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity, Il2CppStructArray<int> dice, Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000B29C File Offset: 0x0000949C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978202, XrefRangeEnd = 978210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceDropLowest(this IRandom random, int quantity, int sides, int dropQuantity, List<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000B338 File Offset: 0x00009538
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978210, XrefRangeEnd = 978229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceDropLowest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity, List<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000B3C0 File Offset: 0x000095C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978229, XrefRangeEnd = 978233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceDropLowest(this IRandom random, int quantity, int sides, int dropQuantity, List<int> dice, List<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000B474 File Offset: 0x00009674
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978233, XrefRangeEnd = 978260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RollDiceDropLowest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity, List<int> dice, List<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000B514 File Offset: 0x00009714
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978260, XrefRangeEnd = 978265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepHighest(this IRandom random, int quantity, int sides, int keepQuantity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000B5A8 File Offset: 0x000097A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978265, XrefRangeEnd = 978270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepHighest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000B628 File Offset: 0x00009828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978270, XrefRangeEnd = 978276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepHighest(this IRandom random, int quantity, int sides, int keepQuantity, out Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			dice = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000B6E8 File Offset: 0x000098E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978276, XrefRangeEnd = 978282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepHighest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity, out Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			dice = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000B798 File Offset: 0x00009998
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978282, XrefRangeEnd = 978294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepHighest(this IRandom random, int quantity, int sides, int keepQuantity, out Il2CppStructArray<int> dice, out Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			dice = ((intPtr5 == 0) ? null : new Il2CppStructArray(intPtr5));
			IntPtr intPtr6 = intPtr2;
			discardedDice = ((intPtr6 == 0) ? null : new Il2CppStructArray(intPtr6));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000B888 File Offset: 0x00009A88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978294, XrefRangeEnd = 978306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepHighest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity, out Il2CppStructArray<int> dice, out Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			dice = ((intPtr5 == 0) ? null : new Il2CppStructArray(intPtr5));
			IntPtr intPtr6 = intPtr2;
			discardedDice = ((intPtr6 == 0) ? null : new Il2CppStructArray(intPtr6));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000B964 File Offset: 0x00009B64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978306, XrefRangeEnd = 978311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepHighest(this IRandom random, int quantity, int sides, int keepQuantity, Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000BA10 File Offset: 0x00009C10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 978332, RefRangeEnd = 978333, XrefRangeStart = 978311, XrefRangeEnd = 978332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepHighest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity, Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000BAA8 File Offset: 0x00009CA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978333, XrefRangeEnd = 978338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepHighest(this IRandom random, int quantity, int sides, int keepQuantity, Il2CppStructArray<int> dice, Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000BB6C File Offset: 0x00009D6C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 978343, RefRangeEnd = 978345, XrefRangeStart = 978338, XrefRangeEnd = 978343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepHighest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity, Il2CppStructArray<int> dice, Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000BC1C File Offset: 0x00009E1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978345, XrefRangeEnd = 978354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepHighest(this IRandom random, int quantity, int sides, int keepQuantity, List<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000BCC8 File Offset: 0x00009EC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 978378, RefRangeEnd = 978379, XrefRangeStart = 978354, XrefRangeEnd = 978378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepHighest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity, List<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000BD60 File Offset: 0x00009F60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978379, XrefRangeEnd = 978388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepHighest(this IRandom random, int quantity, int sides, int keepQuantity, List<int> dice, List<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0000BE24 File Offset: 0x0000A024
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 978420, RefRangeEnd = 978421, XrefRangeStart = 978388, XrefRangeEnd = 978420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepHighest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity, List<int> dice, List<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000BED4 File Offset: 0x0000A0D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978421, XrefRangeEnd = 978426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepLowest(this IRandom random, int quantity, int sides, int keepQuantity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000BF68 File Offset: 0x0000A168
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978426, XrefRangeEnd = 978431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepLowest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000BFE8 File Offset: 0x0000A1E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978431, XrefRangeEnd = 978437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepLowest(this IRandom random, int quantity, int sides, int keepQuantity, out Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			dice = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0000C0A8 File Offset: 0x0000A2A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978437, XrefRangeEnd = 978443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepLowest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity, out Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			dice = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0000C158 File Offset: 0x0000A358
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978443, XrefRangeEnd = 978455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepLowest(this IRandom random, int quantity, int sides, int keepQuantity, out Il2CppStructArray<int> dice, out Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			dice = ((intPtr5 == 0) ? null : new Il2CppStructArray(intPtr5));
			IntPtr intPtr6 = intPtr2;
			discardedDice = ((intPtr6 == 0) ? null : new Il2CppStructArray(intPtr6));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0000C248 File Offset: 0x0000A448
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978455, XrefRangeEnd = 978467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepLowest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity, out Il2CppStructArray<int> dice, out Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			dice = ((intPtr5 == 0) ? null : new Il2CppStructArray(intPtr5));
			IntPtr intPtr6 = intPtr2;
			discardedDice = ((intPtr6 == 0) ? null : new Il2CppStructArray(intPtr6));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000C324 File Offset: 0x0000A524
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978467, XrefRangeEnd = 978472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepLowest(this IRandom random, int quantity, int sides, int keepQuantity, Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000C3D0 File Offset: 0x0000A5D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 978493, RefRangeEnd = 978494, XrefRangeStart = 978472, XrefRangeEnd = 978493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepLowest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity, Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0000C468 File Offset: 0x0000A668
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978494, XrefRangeEnd = 978499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepLowest(this IRandom random, int quantity, int sides, int keepQuantity, Il2CppStructArray<int> dice, Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000C52C File Offset: 0x0000A72C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 978504, RefRangeEnd = 978506, XrefRangeStart = 978499, XrefRangeEnd = 978504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepLowest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity, Il2CppStructArray<int> dice, Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000C5DC File Offset: 0x0000A7DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978506, XrefRangeEnd = 978515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepLowest(this IRandom random, int quantity, int sides, int keepQuantity, List<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000C688 File Offset: 0x0000A888
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 978539, RefRangeEnd = 978540, XrefRangeStart = 978515, XrefRangeEnd = 978539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepLowest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity, List<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000C720 File Offset: 0x0000A920
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978540, XrefRangeEnd = 978549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepLowest(this IRandom random, int quantity, int sides, int keepQuantity, List<int> dice, List<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000C7E4 File Offset: 0x0000A9E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 978581, RefRangeEnd = 978582, XrefRangeStart = 978549, XrefRangeEnd = 978581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceKeepLowest(this IRangeGenerator<int> dieGenerator, int quantity, int keepQuantity, List<int> dice, List<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000C894 File Offset: 0x0000AA94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978582, XrefRangeEnd = 978590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropHighest(this IRandom random, int quantity, int sides, int dropQuantity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000C928 File Offset: 0x0000AB28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978590, XrefRangeEnd = 978598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropHighest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000C9A8 File Offset: 0x0000ABA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978598, XrefRangeEnd = 978607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropHighest(this IRandom random, int quantity, int sides, int dropQuantity, out Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			dice = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000CA68 File Offset: 0x0000AC68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978607, XrefRangeEnd = 978616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropHighest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity, out Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			dice = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0000CB18 File Offset: 0x0000AD18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978616, XrefRangeEnd = 978631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropHighest(this IRandom random, int quantity, int sides, int dropQuantity, out Il2CppStructArray<int> dice, out Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			dice = ((intPtr5 == 0) ? null : new Il2CppStructArray(intPtr5));
			IntPtr intPtr6 = intPtr2;
			discardedDice = ((intPtr6 == 0) ? null : new Il2CppStructArray(intPtr6));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000CC08 File Offset: 0x0000AE08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978631, XrefRangeEnd = 978646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropHighest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity, out Il2CppStructArray<int> dice, out Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			dice = ((intPtr5 == 0) ? null : new Il2CppStructArray(intPtr5));
			IntPtr intPtr6 = intPtr2;
			discardedDice = ((intPtr6 == 0) ? null : new Il2CppStructArray(intPtr6));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000CCE4 File Offset: 0x0000AEE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978646, XrefRangeEnd = 978654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropHighest(this IRandom random, int quantity, int sides, int dropQuantity, Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000CD90 File Offset: 0x0000AF90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978654, XrefRangeEnd = 978658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropHighest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity, Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000CE28 File Offset: 0x0000B028
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978658, XrefRangeEnd = 978666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropHighest(this IRandom random, int quantity, int sides, int dropQuantity, Il2CppStructArray<int> dice, Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000CEEC File Offset: 0x0000B0EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978666, XrefRangeEnd = 978670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropHighest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity, Il2CppStructArray<int> dice, Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000CF9C File Offset: 0x0000B19C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978670, XrefRangeEnd = 978682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropHighest(this IRandom random, int quantity, int sides, int dropQuantity, List<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0000D048 File Offset: 0x0000B248
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978682, XrefRangeEnd = 978686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropHighest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity, List<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0000D0E0 File Offset: 0x0000B2E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978686, XrefRangeEnd = 978698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropHighest(this IRandom random, int quantity, int sides, int dropQuantity, List<int> dice, List<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0000D1A4 File Offset: 0x0000B3A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978698, XrefRangeEnd = 978702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropHighest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity, List<int> dice, List<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000D254 File Offset: 0x0000B454
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978702, XrefRangeEnd = 978710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropLowest(this IRandom random, int quantity, int sides, int dropQuantity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000D2E8 File Offset: 0x0000B4E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978710, XrefRangeEnd = 978718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropLowest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000D368 File Offset: 0x0000B568
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978718, XrefRangeEnd = 978727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropLowest(this IRandom random, int quantity, int sides, int dropQuantity, out Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			dice = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000D428 File Offset: 0x0000B628
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978727, XrefRangeEnd = 978736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropLowest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity, out Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			dice = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000D4D8 File Offset: 0x0000B6D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978736, XrefRangeEnd = 978751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropLowest(this IRandom random, int quantity, int sides, int dropQuantity, out Il2CppStructArray<int> dice, out Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			dice = ((intPtr5 == 0) ? null : new Il2CppStructArray(intPtr5));
			IntPtr intPtr6 = intPtr2;
			discardedDice = ((intPtr6 == 0) ? null : new Il2CppStructArray(intPtr6));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0000D5C8 File Offset: 0x0000B7C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978751, XrefRangeEnd = 978766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropLowest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity, out Il2CppStructArray<int> dice, out Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			dice = ((intPtr5 == 0) ? null : new Il2CppStructArray(intPtr5));
			IntPtr intPtr6 = intPtr2;
			discardedDice = ((intPtr6 == 0) ? null : new Il2CppStructArray(intPtr6));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000D6A4 File Offset: 0x0000B8A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978766, XrefRangeEnd = 978774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropLowest(this IRandom random, int quantity, int sides, int dropQuantity, Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000D750 File Offset: 0x0000B950
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978774, XrefRangeEnd = 978778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropLowest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity, Il2CppStructArray<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000D7E8 File Offset: 0x0000B9E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978778, XrefRangeEnd = 978786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropLowest(this IRandom random, int quantity, int sides, int dropQuantity, Il2CppStructArray<int> dice, Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0000D8AC File Offset: 0x0000BAAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978786, XrefRangeEnd = 978790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropLowest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity, Il2CppStructArray<int> dice, Il2CppStructArray<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0000D95C File Offset: 0x0000BB5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978790, XrefRangeEnd = 978802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropLowest(this IRandom random, int quantity, int sides, int dropQuantity, List<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000DA08 File Offset: 0x0000BC08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978802, XrefRangeEnd = 978806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropLowest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity, List<int> dice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000DAA0 File Offset: 0x0000BCA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978806, XrefRangeEnd = 978818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropLowest(this IRandom random, int quantity, int sides, int dropQuantity, List<int> dice, List<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000DB64 File Offset: 0x0000BD64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978818, XrefRangeEnd = 978822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SumRollDiceDropLowest(this IRangeGenerator<int> dieGenerator, int quantity, int dropQuantity, List<int> dice, List<int> discardedDice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dieGenerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dice);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discardedDice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000DC14 File Offset: 0x0000BE14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978822, XrefRangeEnd = 978823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RollD4(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollD4_Public_Static_Int32_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000DC6C File Offset: 0x0000BE6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978823, XrefRangeEnd = 978824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RollD6(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollD6_Public_Static_Int32_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000DCC4 File Offset: 0x0000BEC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978824, XrefRangeEnd = 978825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RollD8(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollD8_Public_Static_Int32_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000DD1C File Offset: 0x0000BF1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978825, XrefRangeEnd = 978826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RollD10(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollD10_Public_Static_Int32_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000DD74 File Offset: 0x0000BF74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978826, XrefRangeEnd = 978827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RollD12(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollD12_Public_Static_Int32_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000DDCC File Offset: 0x0000BFCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978827, XrefRangeEnd = 978828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RollD20(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_RollD20_Public_Static_Int32_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000DE24 File Offset: 0x0000C024
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978828, XrefRangeEnd = 978829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<int> MakeDieGenerator(this IRandom random, int sides)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_MakeDieGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr3) : null;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000DE98 File Offset: 0x0000C098
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978829, XrefRangeEnd = 978833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IDiceGenerator MakeDiceGenerator(this IRandom random, int quantity, int sides)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_MakeDiceGenerator_Public_Static_IDiceGenerator_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDiceGenerator>(intPtr3) : null;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000DF1C File Offset: 0x0000C11C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978833, XrefRangeEnd = 978837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IDiceGenerator MakeDiceGeneratorKeepHighest(this IRandom random, int quantity, int sides, int keepQuantity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_MakeDiceGeneratorKeepHighest_Public_Static_IDiceGenerator_IRandom_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDiceGenerator>(intPtr3) : null;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000DFB4 File Offset: 0x0000C1B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978837, XrefRangeEnd = 978841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IDiceGenerator MakeDiceGeneratorKeepLowest(this IRandom random, int quantity, int sides, int keepQuantity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_MakeDiceGeneratorKeepLowest_Public_Static_IDiceGenerator_IRandom_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDiceGenerator>(intPtr3) : null;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000E04C File Offset: 0x0000C24C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978841, XrefRangeEnd = 978845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IDiceGenerator MakeDiceGeneratorDropHighest(this IRandom random, int quantity, int sides, int dropQuantity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_MakeDiceGeneratorDropHighest_Public_Static_IDiceGenerator_IRandom_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDiceGenerator>(intPtr3) : null;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000E0E4 File Offset: 0x0000C2E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978845, XrefRangeEnd = 978849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IDiceGenerator MakeDiceGeneratorDropLowest(this IRandom random, int quantity, int sides, int dropQuantity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_MakeDiceGeneratorDropLowest_Public_Static_IDiceGenerator_IRandom_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDiceGenerator>(intPtr3) : null;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000E17C File Offset: 0x0000C37C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 978849, XrefRangeEnd = 978923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IDiceGenerator MakeDiceGenerator(this IRandom random, string notation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(notation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.NativeMethodInfoPtr_MakeDiceGenerator_Public_Static_IDiceGenerator_IRandom_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDiceGenerator>(intPtr3) : null;
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000E1F4 File Offset: 0x0000C3F4
		// Note: this type is marked as 'beforefieldinit'.
		static RandomDice()
		{
			Il2CppClassPointerStore<RandomDice>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "RandomDice");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomDice>.NativeClassPtr);
			RandomDice.NativeFieldInfoPtr__diceNotationRegex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, "_diceNotationRegex");
			RandomDice.NativeMethodInfoPtr_RollDie_Public_Static_Int32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663494);
			RandomDice.NativeMethodInfoPtr_RollDie_Public_Static_Int32_IRangeGenerator_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663495);
			RandomDice.NativeMethodInfoPtr_RollDice_Public_Static_Il2CppStructArray_1_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663496);
			RandomDice.NativeMethodInfoPtr_RollDice_Public_Static_Il2CppStructArray_1_Int32_IRangeGenerator_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663497);
			RandomDice.NativeMethodInfoPtr_RollDice_Public_Static_Void_IRandom_Int32_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663498);
			RandomDice.NativeMethodInfoPtr_RollDice_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663499);
			RandomDice.NativeMethodInfoPtr_RollDice_Public_Static_Void_IRandom_Int32_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663500);
			RandomDice.NativeMethodInfoPtr_RollDice_Public_Static_Void_IRangeGenerator_1_Int32_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663501);
			RandomDice.NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663502);
			RandomDice.NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663503);
			RandomDice.NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRandom_Int32_Int32_byref_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663504);
			RandomDice.NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_byref_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663505);
			RandomDice.NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRandom_Int32_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663506);
			RandomDice.NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663507);
			RandomDice.NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRandom_Int32_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663508);
			RandomDice.NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663509);
			RandomDice.NativeMethodInfoPtr_Sum_Private_Static_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663510);
			RandomDice.NativeMethodInfoPtr_Sum_Private_Static_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663511);
			RandomDice.NativeMethodInfoPtr_FindMinIndex_Private_Static_Int32_IList_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663512);
			RandomDice.NativeMethodInfoPtr_FindMaxIndex_Private_Static_Int32_IList_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663513);
			RandomDice.NativeMethodInfoPtr_RollAdditionalKeepHighest_Private_Static_Void_IRandom_Int32_Int32_IList_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663514);
			RandomDice.NativeMethodInfoPtr_RollAdditionalKeepHighest_Private_Static_Void_IRangeGenerator_1_Int32_Int32_IList_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663515);
			RandomDice.NativeMethodInfoPtr_RollAdditionalKeepHighest_Private_Static_Void_IRandom_Int32_Int32_IList_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663516);
			RandomDice.NativeMethodInfoPtr_RollAdditionalKeepHighest_Private_Static_Void_IRangeGenerator_1_Int32_Int32_IList_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663517);
			RandomDice.NativeMethodInfoPtr_RollAdditionalKeepHighest_Private_Static_Void_IRandom_Int32_Int32_IList_1_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663518);
			RandomDice.NativeMethodInfoPtr_RollAdditionalKeepHighest_Private_Static_Void_IRangeGenerator_1_Int32_Int32_IList_1_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663519);
			RandomDice.NativeMethodInfoPtr_RollAdditionalKeepLowest_Private_Static_Void_IRandom_Int32_Int32_IList_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663520);
			RandomDice.NativeMethodInfoPtr_RollAdditionalKeepLowest_Private_Static_Void_IRangeGenerator_1_Int32_Int32_IList_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663521);
			RandomDice.NativeMethodInfoPtr_RollAdditionalKeepLowest_Private_Static_Void_IRandom_Int32_Int32_IList_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663522);
			RandomDice.NativeMethodInfoPtr_RollAdditionalKeepLowest_Private_Static_Void_IRangeGenerator_1_Int32_Int32_IList_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663523);
			RandomDice.NativeMethodInfoPtr_RollAdditionalKeepLowest_Private_Static_Void_IRandom_Int32_Int32_IList_1_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663524);
			RandomDice.NativeMethodInfoPtr_RollAdditionalKeepLowest_Private_Static_Void_IRangeGenerator_1_Int32_Int32_IList_1_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663525);
			RandomDice.NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Il2CppStructArray_1_Int32_IRandom_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663526);
			RandomDice.NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Il2CppStructArray_1_Int32_IRangeGenerator_1_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663527);
			RandomDice.NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663528);
			RandomDice.NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663529);
			RandomDice.NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663530);
			RandomDice.NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663531);
			RandomDice.NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663532);
			RandomDice.NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663533);
			RandomDice.NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663534);
			RandomDice.NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663535);
			RandomDice.NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Il2CppStructArray_1_Int32_IRandom_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663536);
			RandomDice.NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Il2CppStructArray_1_Int32_IRangeGenerator_1_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663537);
			RandomDice.NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663538);
			RandomDice.NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663539);
			RandomDice.NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663540);
			RandomDice.NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663541);
			RandomDice.NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663542);
			RandomDice.NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663543);
			RandomDice.NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663544);
			RandomDice.NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663545);
			RandomDice.NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Il2CppStructArray_1_Int32_IRandom_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663546);
			RandomDice.NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Il2CppStructArray_1_Int32_IRangeGenerator_1_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663547);
			RandomDice.NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663548);
			RandomDice.NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663549);
			RandomDice.NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663550);
			RandomDice.NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663551);
			RandomDice.NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663552);
			RandomDice.NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663553);
			RandomDice.NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663554);
			RandomDice.NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663555);
			RandomDice.NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Il2CppStructArray_1_Int32_IRandom_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663556);
			RandomDice.NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Il2CppStructArray_1_Int32_IRangeGenerator_1_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663557);
			RandomDice.NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663558);
			RandomDice.NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663559);
			RandomDice.NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663560);
			RandomDice.NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663561);
			RandomDice.NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663562);
			RandomDice.NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663563);
			RandomDice.NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663564);
			RandomDice.NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663565);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663566);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663567);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663568);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663569);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663570);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663571);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663572);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663573);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663574);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663575);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663576);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663577);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663578);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663579);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663580);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663581);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663582);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663583);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663584);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663585);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663586);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663587);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663588);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663589);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663590);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663591);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663592);
			RandomDice.NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663593);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663594);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663595);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663596);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663597);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663598);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663599);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663600);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663601);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663602);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663603);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663604);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663605);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663606);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663607);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663608);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663609);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663610);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663611);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663612);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663613);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663614);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663615);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663616);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663617);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663618);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663619);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663620);
			RandomDice.NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663621);
			RandomDice.NativeMethodInfoPtr_RollD4_Public_Static_Int32_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663622);
			RandomDice.NativeMethodInfoPtr_RollD6_Public_Static_Int32_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663623);
			RandomDice.NativeMethodInfoPtr_RollD8_Public_Static_Int32_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663624);
			RandomDice.NativeMethodInfoPtr_RollD10_Public_Static_Int32_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663625);
			RandomDice.NativeMethodInfoPtr_RollD12_Public_Static_Int32_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663626);
			RandomDice.NativeMethodInfoPtr_RollD20_Public_Static_Int32_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663627);
			RandomDice.NativeMethodInfoPtr_MakeDieGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663628);
			RandomDice.NativeMethodInfoPtr_MakeDiceGenerator_Public_Static_IDiceGenerator_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663629);
			RandomDice.NativeMethodInfoPtr_MakeDiceGeneratorKeepHighest_Public_Static_IDiceGenerator_IRandom_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663630);
			RandomDice.NativeMethodInfoPtr_MakeDiceGeneratorKeepLowest_Public_Static_IDiceGenerator_IRandom_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663631);
			RandomDice.NativeMethodInfoPtr_MakeDiceGeneratorDropHighest_Public_Static_IDiceGenerator_IRandom_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663632);
			RandomDice.NativeMethodInfoPtr_MakeDiceGeneratorDropLowest_Public_Static_IDiceGenerator_IRandom_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663633);
			RandomDice.NativeMethodInfoPtr_MakeDiceGenerator_Public_Static_IDiceGenerator_IRandom_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, 100663634);
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00002F24 File Offset: 0x00001124
		public RandomDice(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060001BC RID: 444 RVA: 0x0000ED3C File Offset: 0x0000CF3C
		// (set) Token: 0x060001BD RID: 445 RVA: 0x0000ED67 File Offset: 0x0000CF67
		public unsafe static Regex _diceNotationRegex
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RandomDice.NativeFieldInfoPtr__diceNotationRegex, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomDice.NativeFieldInfoPtr__diceNotationRegex, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeFieldInfoPtr__diceNotationRegex;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeMethodInfoPtr_RollDie_Public_Static_Int32_IRandom_Int32_0;

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeMethodInfoPtr_RollDie_Public_Static_Int32_IRangeGenerator_1_Int32_0;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeMethodInfoPtr_RollDice_Public_Static_Il2CppStructArray_1_Int32_IRandom_Int32_Int32_0;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeMethodInfoPtr_RollDice_Public_Static_Il2CppStructArray_1_Int32_IRangeGenerator_1_Int32_Int32_0;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeMethodInfoPtr_RollDice_Public_Static_Void_IRandom_Int32_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeMethodInfoPtr_RollDice_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeMethodInfoPtr_RollDice_Public_Static_Void_IRandom_Int32_Int32_List_1_Int32_0;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeMethodInfoPtr_RollDice_Public_Static_Void_IRangeGenerator_1_Int32_Int32_List_1_Int32_0;

		// Token: 0x040000E8 RID: 232
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRandom_Int32_Int32_0;

		// Token: 0x040000E9 RID: 233
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_0;

		// Token: 0x040000EA RID: 234
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRandom_Int32_Int32_byref_Il2CppStructArray_1_Int32_0;

		// Token: 0x040000EB RID: 235
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_byref_Il2CppStructArray_1_Int32_0;

		// Token: 0x040000EC RID: 236
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRandom_Int32_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x040000ED RID: 237
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x040000EE RID: 238
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRandom_Int32_Int32_List_1_Int32_0;

		// Token: 0x040000EF RID: 239
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDice_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_List_1_Int32_0;

		// Token: 0x040000F0 RID: 240
		private static readonly IntPtr NativeMethodInfoPtr_Sum_Private_Static_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x040000F1 RID: 241
		private static readonly IntPtr NativeMethodInfoPtr_Sum_Private_Static_Int32_List_1_Int32_0;

		// Token: 0x040000F2 RID: 242
		private static readonly IntPtr NativeMethodInfoPtr_FindMinIndex_Private_Static_Int32_IList_1_Int32_0;

		// Token: 0x040000F3 RID: 243
		private static readonly IntPtr NativeMethodInfoPtr_FindMaxIndex_Private_Static_Int32_IList_1_Int32_0;

		// Token: 0x040000F4 RID: 244
		private static readonly IntPtr NativeMethodInfoPtr_RollAdditionalKeepHighest_Private_Static_Void_IRandom_Int32_Int32_IList_1_Int32_0;

		// Token: 0x040000F5 RID: 245
		private static readonly IntPtr NativeMethodInfoPtr_RollAdditionalKeepHighest_Private_Static_Void_IRangeGenerator_1_Int32_Int32_IList_1_Int32_0;

		// Token: 0x040000F6 RID: 246
		private static readonly IntPtr NativeMethodInfoPtr_RollAdditionalKeepHighest_Private_Static_Void_IRandom_Int32_Int32_IList_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x040000F7 RID: 247
		private static readonly IntPtr NativeMethodInfoPtr_RollAdditionalKeepHighest_Private_Static_Void_IRangeGenerator_1_Int32_Int32_IList_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x040000F8 RID: 248
		private static readonly IntPtr NativeMethodInfoPtr_RollAdditionalKeepHighest_Private_Static_Void_IRandom_Int32_Int32_IList_1_Int32_List_1_Int32_0;

		// Token: 0x040000F9 RID: 249
		private static readonly IntPtr NativeMethodInfoPtr_RollAdditionalKeepHighest_Private_Static_Void_IRangeGenerator_1_Int32_Int32_IList_1_Int32_List_1_Int32_0;

		// Token: 0x040000FA RID: 250
		private static readonly IntPtr NativeMethodInfoPtr_RollAdditionalKeepLowest_Private_Static_Void_IRandom_Int32_Int32_IList_1_Int32_0;

		// Token: 0x040000FB RID: 251
		private static readonly IntPtr NativeMethodInfoPtr_RollAdditionalKeepLowest_Private_Static_Void_IRangeGenerator_1_Int32_Int32_IList_1_Int32_0;

		// Token: 0x040000FC RID: 252
		private static readonly IntPtr NativeMethodInfoPtr_RollAdditionalKeepLowest_Private_Static_Void_IRandom_Int32_Int32_IList_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x040000FD RID: 253
		private static readonly IntPtr NativeMethodInfoPtr_RollAdditionalKeepLowest_Private_Static_Void_IRangeGenerator_1_Int32_Int32_IList_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x040000FE RID: 254
		private static readonly IntPtr NativeMethodInfoPtr_RollAdditionalKeepLowest_Private_Static_Void_IRandom_Int32_Int32_IList_1_Int32_List_1_Int32_0;

		// Token: 0x040000FF RID: 255
		private static readonly IntPtr NativeMethodInfoPtr_RollAdditionalKeepLowest_Private_Static_Void_IRangeGenerator_1_Int32_Int32_IList_1_Int32_List_1_Int32_0;

		// Token: 0x04000100 RID: 256
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Il2CppStructArray_1_Int32_IRandom_Int32_Int32_Int32_0;

		// Token: 0x04000101 RID: 257
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Il2CppStructArray_1_Int32_IRangeGenerator_1_Int32_Int32_Int32_0;

		// Token: 0x04000102 RID: 258
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000103 RID: 259
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000104 RID: 260
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000105 RID: 261
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000106 RID: 262
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_0;

		// Token: 0x04000107 RID: 263
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0;

		// Token: 0x04000108 RID: 264
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0;

		// Token: 0x04000109 RID: 265
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceKeepHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0;

		// Token: 0x0400010A RID: 266
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Il2CppStructArray_1_Int32_IRandom_Int32_Int32_Int32_0;

		// Token: 0x0400010B RID: 267
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Il2CppStructArray_1_Int32_IRangeGenerator_1_Int32_Int32_Int32_0;

		// Token: 0x0400010C RID: 268
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400010D RID: 269
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400010E RID: 270
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400010F RID: 271
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000110 RID: 272
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_0;

		// Token: 0x04000111 RID: 273
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0;

		// Token: 0x04000112 RID: 274
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0;

		// Token: 0x04000113 RID: 275
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceKeepLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0;

		// Token: 0x04000114 RID: 276
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Il2CppStructArray_1_Int32_IRandom_Int32_Int32_Int32_0;

		// Token: 0x04000115 RID: 277
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Il2CppStructArray_1_Int32_IRangeGenerator_1_Int32_Int32_Int32_0;

		// Token: 0x04000116 RID: 278
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000117 RID: 279
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000118 RID: 280
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000119 RID: 281
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400011A RID: 282
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_0;

		// Token: 0x0400011B RID: 283
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0;

		// Token: 0x0400011C RID: 284
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0;

		// Token: 0x0400011D RID: 285
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceDropHighest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0;

		// Token: 0x0400011E RID: 286
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Il2CppStructArray_1_Int32_IRandom_Int32_Int32_Int32_0;

		// Token: 0x0400011F RID: 287
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Il2CppStructArray_1_Int32_IRangeGenerator_1_Int32_Int32_Int32_0;

		// Token: 0x04000120 RID: 288
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000121 RID: 289
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000122 RID: 290
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000123 RID: 291
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000124 RID: 292
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_0;

		// Token: 0x04000125 RID: 293
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0;

		// Token: 0x04000126 RID: 294
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0;

		// Token: 0x04000127 RID: 295
		private static readonly IntPtr NativeMethodInfoPtr_RollDiceDropLowest_Public_Static_Void_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0;

		// Token: 0x04000128 RID: 296
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_0;

		// Token: 0x04000129 RID: 297
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_0;

		// Token: 0x0400012A RID: 298
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400012B RID: 299
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400012C RID: 300
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400012D RID: 301
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400012E RID: 302
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400012F RID: 303
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000130 RID: 304
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000131 RID: 305
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000132 RID: 306
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_0;

		// Token: 0x04000133 RID: 307
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0;

		// Token: 0x04000134 RID: 308
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0;

		// Token: 0x04000135 RID: 309
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0;

		// Token: 0x04000136 RID: 310
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_0;

		// Token: 0x04000137 RID: 311
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_0;

		// Token: 0x04000138 RID: 312
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000139 RID: 313
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400013A RID: 314
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400013B RID: 315
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400013C RID: 316
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400013D RID: 317
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400013E RID: 318
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400013F RID: 319
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000140 RID: 320
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_0;

		// Token: 0x04000141 RID: 321
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0;

		// Token: 0x04000142 RID: 322
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0;

		// Token: 0x04000143 RID: 323
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceKeepLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0;

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_0;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_0;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400014E RID: 334
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_0;

		// Token: 0x0400014F RID: 335
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0;

		// Token: 0x04000150 RID: 336
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0;

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropHighest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0;

		// Token: 0x04000152 RID: 338
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_0;

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_0;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000155 RID: 341
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000156 RID: 342
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000157 RID: 343
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_byref_Il2CppStructArray_1_Int32_byref_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000158 RID: 344
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000159 RID: 345
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400015A RID: 346
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400015B RID: 347
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400015C RID: 348
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_0;

		// Token: 0x0400015D RID: 349
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_0;

		// Token: 0x0400015E RID: 350
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRandom_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0;

		// Token: 0x0400015F RID: 351
		private static readonly IntPtr NativeMethodInfoPtr_SumRollDiceDropLowest_Public_Static_Int32_IRangeGenerator_1_Int32_Int32_Int32_List_1_Int32_List_1_Int32_0;

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeMethodInfoPtr_RollD4_Public_Static_Int32_IRandom_0;

		// Token: 0x04000161 RID: 353
		private static readonly IntPtr NativeMethodInfoPtr_RollD6_Public_Static_Int32_IRandom_0;

		// Token: 0x04000162 RID: 354
		private static readonly IntPtr NativeMethodInfoPtr_RollD8_Public_Static_Int32_IRandom_0;

		// Token: 0x04000163 RID: 355
		private static readonly IntPtr NativeMethodInfoPtr_RollD10_Public_Static_Int32_IRandom_0;

		// Token: 0x04000164 RID: 356
		private static readonly IntPtr NativeMethodInfoPtr_RollD12_Public_Static_Int32_IRandom_0;

		// Token: 0x04000165 RID: 357
		private static readonly IntPtr NativeMethodInfoPtr_RollD20_Public_Static_Int32_IRandom_0;

		// Token: 0x04000166 RID: 358
		private static readonly IntPtr NativeMethodInfoPtr_MakeDieGenerator_Public_Static_IRangeGenerator_1_Int32_IRandom_Int32_0;

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeMethodInfoPtr_MakeDiceGenerator_Public_Static_IDiceGenerator_IRandom_Int32_Int32_0;

		// Token: 0x04000168 RID: 360
		private static readonly IntPtr NativeMethodInfoPtr_MakeDiceGeneratorKeepHighest_Public_Static_IDiceGenerator_IRandom_Int32_Int32_Int32_0;

		// Token: 0x04000169 RID: 361
		private static readonly IntPtr NativeMethodInfoPtr_MakeDiceGeneratorKeepLowest_Public_Static_IDiceGenerator_IRandom_Int32_Int32_Int32_0;

		// Token: 0x0400016A RID: 362
		private static readonly IntPtr NativeMethodInfoPtr_MakeDiceGeneratorDropHighest_Public_Static_IDiceGenerator_IRandom_Int32_Int32_Int32_0;

		// Token: 0x0400016B RID: 363
		private static readonly IntPtr NativeMethodInfoPtr_MakeDiceGeneratorDropLowest_Public_Static_IDiceGenerator_IRandom_Int32_Int32_Int32_0;

		// Token: 0x0400016C RID: 364
		private static readonly IntPtr NativeMethodInfoPtr_MakeDiceGenerator_Public_Static_IDiceGenerator_IRandom_String_0;

		// Token: 0x0200001B RID: 27
		public class DiceGeneratorBase : Object
		{
			// Token: 0x060001BE RID: 446 RVA: 0x0000ED7C File Offset: 0x0000CF7C
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 977308, RefRangeEnd = 977317, XrefRangeStart = 977295, XrefRangeEnd = 977308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DiceGeneratorBase(IRandom random, int sides, int keepQuantity, int dropQuantity)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomDice.DiceGeneratorBase>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dropQuantity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.DiceGeneratorBase.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000027 RID: 39
			// (get) Token: 0x060001BF RID: 447 RVA: 0x0000EE18 File Offset: 0x0000D018
			public unsafe virtual Il2CppStructArray<int> dice
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.DiceGeneratorBase.NativeMethodInfoPtr_get_dice_Public_Virtual_Final_New_get_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
				}
			}

			// Token: 0x17000028 RID: 40
			// (get) Token: 0x060001C0 RID: 448 RVA: 0x0000EE70 File Offset: 0x0000D070
			public unsafe virtual Il2CppStructArray<int> discardedDice
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.DiceGeneratorBase.NativeMethodInfoPtr_get_discardedDice_Public_Virtual_Final_New_get_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
				}
			}

			// Token: 0x060001C1 RID: 449 RVA: 0x0000EEC8 File Offset: 0x0000D0C8
			// Note: this type is marked as 'beforefieldinit'.
			static DiceGeneratorBase()
			{
				Il2CppClassPointerStore<RandomDice.DiceGeneratorBase>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, "DiceGeneratorBase");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomDice.DiceGeneratorBase>.NativeClassPtr);
				RandomDice.DiceGeneratorBase.NativeFieldInfoPtr__dieGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomDice.DiceGeneratorBase>.NativeClassPtr, "_dieGenerator");
				RandomDice.DiceGeneratorBase.NativeFieldInfoPtr__dice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomDice.DiceGeneratorBase>.NativeClassPtr, "_dice");
				RandomDice.DiceGeneratorBase.NativeFieldInfoPtr__discardedDice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomDice.DiceGeneratorBase>.NativeClassPtr, "_discardedDice");
				RandomDice.DiceGeneratorBase.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice.DiceGeneratorBase>.NativeClassPtr, 100663636);
				RandomDice.DiceGeneratorBase.NativeMethodInfoPtr_get_dice_Public_Virtual_Final_New_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice.DiceGeneratorBase>.NativeClassPtr, 100663637);
				RandomDice.DiceGeneratorBase.NativeMethodInfoPtr_get_discardedDice_Public_Virtual_Final_New_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice.DiceGeneratorBase>.NativeClassPtr, 100663638);
			}

			// Token: 0x060001C2 RID: 450 RVA: 0x00002F24 File Offset: 0x00001124
			public DiceGeneratorBase(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x060001C3 RID: 451 RVA: 0x0000EF6C File Offset: 0x0000D16C
			// (set) Token: 0x060001C4 RID: 452 RVA: 0x0000EFA0 File Offset: 0x0000D1A0
			public unsafe IRangeGenerator<int> _dieGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomDice.DiceGeneratorBase.NativeFieldInfoPtr__dieGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomDice.DiceGeneratorBase.NativeFieldInfoPtr__dieGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000EFC8 File Offset: 0x0000D1C8
			// (set) Token: 0x060001C6 RID: 454 RVA: 0x0000EFFC File Offset: 0x0000D1FC
			public unsafe Il2CppStructArray<int> _dice
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomDice.DiceGeneratorBase.NativeFieldInfoPtr__dice);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomDice.DiceGeneratorBase.NativeFieldInfoPtr__dice), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000026 RID: 38
			// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000F024 File Offset: 0x0000D224
			// (set) Token: 0x060001C8 RID: 456 RVA: 0x0000F058 File Offset: 0x0000D258
			public unsafe Il2CppStructArray<int> _discardedDice
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomDice.DiceGeneratorBase.NativeFieldInfoPtr__discardedDice);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomDice.DiceGeneratorBase.NativeFieldInfoPtr__discardedDice), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400016D RID: 365
			private static readonly IntPtr NativeFieldInfoPtr__dieGenerator;

			// Token: 0x0400016E RID: 366
			private static readonly IntPtr NativeFieldInfoPtr__dice;

			// Token: 0x0400016F RID: 367
			private static readonly IntPtr NativeFieldInfoPtr__discardedDice;

			// Token: 0x04000170 RID: 368
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_Int32_0;

			// Token: 0x04000171 RID: 369
			private static readonly IntPtr NativeMethodInfoPtr_get_dice_Public_Virtual_Final_New_get_Il2CppStructArray_1_Int32_0;

			// Token: 0x04000172 RID: 370
			private static readonly IntPtr NativeMethodInfoPtr_get_discardedDice_Public_Virtual_Final_New_get_Il2CppStructArray_1_Int32_0;
		}

		// Token: 0x0200001C RID: 28
		public class SimpleDiceGenerator : RandomDice.DiceGeneratorBase
		{
			// Token: 0x060001C9 RID: 457 RVA: 0x0000F080 File Offset: 0x0000D280
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977317, XrefRangeEnd = 977318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SimpleDiceGenerator(IRandom random, int quantity, int sides)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomDice.SimpleDiceGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.SimpleDiceGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001CA RID: 458 RVA: 0x0000F108 File Offset: 0x0000D308
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977318, XrefRangeEnd = 977323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Roll()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.SimpleDiceGenerator.NativeMethodInfoPtr_Roll_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060001CB RID: 459 RVA: 0x0000F158 File Offset: 0x0000D358
			// Note: this type is marked as 'beforefieldinit'.
			static SimpleDiceGenerator()
			{
				Il2CppClassPointerStore<RandomDice.SimpleDiceGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, "SimpleDiceGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomDice.SimpleDiceGenerator>.NativeClassPtr);
				RandomDice.SimpleDiceGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice.SimpleDiceGenerator>.NativeClassPtr, 100663639);
				RandomDice.SimpleDiceGenerator.NativeMethodInfoPtr_Roll_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice.SimpleDiceGenerator>.NativeClassPtr, 100663640);
			}

			// Token: 0x060001CC RID: 460 RVA: 0x0000F1AB File Offset: 0x0000D3AB
			public SimpleDiceGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000173 RID: 371
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_0;

			// Token: 0x04000174 RID: 372
			private static readonly IntPtr NativeMethodInfoPtr_Roll_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x0200001D RID: 29
		public class KeepHighestDiceGenerator : RandomDice.DiceGeneratorBase
		{
			// Token: 0x060001CD RID: 461 RVA: 0x0000F1B4 File Offset: 0x0000D3B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977323, XrefRangeEnd = 977324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe KeepHighestDiceGenerator(IRandom random, int quantity, int sides, int keepQuantity)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomDice.KeepHighestDiceGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.KeepHighestDiceGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001CE RID: 462 RVA: 0x0000F250 File Offset: 0x0000D450
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977324, XrefRangeEnd = 977328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Roll()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.KeepHighestDiceGenerator.NativeMethodInfoPtr_Roll_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060001CF RID: 463 RVA: 0x0000F2A0 File Offset: 0x0000D4A0
			// Note: this type is marked as 'beforefieldinit'.
			static KeepHighestDiceGenerator()
			{
				Il2CppClassPointerStore<RandomDice.KeepHighestDiceGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, "KeepHighestDiceGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomDice.KeepHighestDiceGenerator>.NativeClassPtr);
				RandomDice.KeepHighestDiceGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice.KeepHighestDiceGenerator>.NativeClassPtr, 100663641);
				RandomDice.KeepHighestDiceGenerator.NativeMethodInfoPtr_Roll_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice.KeepHighestDiceGenerator>.NativeClassPtr, 100663642);
			}

			// Token: 0x060001D0 RID: 464 RVA: 0x0000F1AB File Offset: 0x0000D3AB
			public KeepHighestDiceGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000175 RID: 373
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_Int32_0;

			// Token: 0x04000176 RID: 374
			private static readonly IntPtr NativeMethodInfoPtr_Roll_Public_Virtual_Final_New_Int32_0;
		}

		// Token: 0x0200001E RID: 30
		public class KeepLowestDiceGenerator : RandomDice.DiceGeneratorBase
		{
			// Token: 0x060001D1 RID: 465 RVA: 0x0000F2F4 File Offset: 0x0000D4F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe KeepLowestDiceGenerator(IRandom random, int quantity, int sides, int keepQuantity)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomDice.KeepLowestDiceGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quantity;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepQuantity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.KeepLowestDiceGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001D2 RID: 466 RVA: 0x0000F390 File Offset: 0x0000D590
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977328, XrefRangeEnd = 977332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Roll()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomDice.KeepLowestDiceGenerator.NativeMethodInfoPtr_Roll_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060001D3 RID: 467 RVA: 0x0000F3E0 File Offset: 0x0000D5E0
			// Note: this type is marked as 'beforefieldinit'.
			static KeepLowestDiceGenerator()
			{
				Il2CppClassPointerStore<RandomDice.KeepLowestDiceGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomDice>.NativeClassPtr, "KeepLowestDiceGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomDice.KeepLowestDiceGenerator>.NativeClassPtr);
				RandomDice.KeepLowestDiceGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice.KeepLowestDiceGenerator>.NativeClassPtr, 100663643);
				RandomDice.KeepLowestDiceGenerator.NativeMethodInfoPtr_Roll_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomDice.KeepLowestDiceGenerator>.NativeClassPtr, 100663644);
			}

			// Token: 0x060001D4 RID: 468 RVA: 0x0000F1AB File Offset: 0x0000D3AB
			public KeepLowestDiceGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000177 RID: 375
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_Int32_Int32_0;

			// Token: 0x04000178 RID: 376
			private static readonly IntPtr NativeMethodInfoPtr_Roll_Public_Virtual_Final_New_Int32_0;
		}
	}
}
