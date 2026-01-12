using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace MakeIt.Random
{
	// Token: 0x020001F9 RID: 505
	public static class RandomShuffle : Object
	{
		// Token: 0x06000C86 RID: 3206 RVA: 0x00050060 File Offset: 0x0004E260
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984155, XrefRangeEnd = 984160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<T> Shuffle<T>(this IRandom random, IList<T> list, bool forceMoveAll = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceMoveAll;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomShuffle.MethodInfoStoreGeneric_Shuffle_Public_Static_IList_1_T_IRandom_IList_1_T_Boolean_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<T>>(intPtr3) : null;
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x000500EC File Offset: 0x0004E2EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984160, XrefRangeEnd = 984165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<T> ShuffleInto<T>(this IRandom random, IEnumerable<T> source, IList<T> target, bool forceMoveAll = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceMoveAll;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomShuffle.MethodInfoStoreGeneric_ShuffleInto_Public_Static_IList_1_T_IRandom_IEnumerable_1_T_IList_1_T_Boolean_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<T>>(intPtr3) : null;
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x00050190 File Offset: 0x0004E390
		[CallerCount(0)]
		public unsafe static IList<T> Shuffle<T>(this IList<T> list, IRandom random, bool forceMoveAll = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceMoveAll;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomShuffle.MethodInfoStoreGeneric_Shuffle_Public_Static_IList_1_T_IList_1_T_IRandom_Boolean_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<T>>(intPtr3) : null;
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x0005021C File Offset: 0x0004E41C
		[CallerCount(0)]
		public unsafe static IList<T> ShuffleInto<T>(this IEnumerable<T> source, IList<T> target, IRandom random, bool forceMoveAll = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceMoveAll;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomShuffle.MethodInfoStoreGeneric_ShuffleInto_Public_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_Boolean_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<T>>(intPtr3) : null;
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x000502C0 File Offset: 0x0004E4C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984165, XrefRangeEnd = 984168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> Knuth_ShuffleArray<T>(Il2CppArrayBase<T> array, IRandom random)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomShuffle.MethodInfoStoreGeneric_Knuth_ShuffleArray_Private_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_IRandom_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x0005032C File Offset: 0x0004E52C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984168, XrefRangeEnd = 984179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<T> Knuth_ShuffleList<T>(IList<T> list, IRandom random)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomShuffle.MethodInfoStoreGeneric_Knuth_ShuffleList_Private_Static_IList_1_T_IList_1_T_IRandom_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<T>>(intPtr3) : null;
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x000503A4 File Offset: 0x0004E5A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984179, XrefRangeEnd = 984200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<T> Knuth_ShuffleListInto<T>(IList<T> source, IList<T> target, IRandom random)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomShuffle.MethodInfoStoreGeneric_Knuth_ShuffleListInto_Private_Static_IList_1_T_IList_1_T_IList_1_T_IRandom_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<T>>(intPtr3) : null;
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x00050434 File Offset: 0x0004E634
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984200, XrefRangeEnd = 984218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<T> Knuth_ShuffleListAppendedInto<T>(IList<T> source, IList<T> target, IRandom random)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomShuffle.MethodInfoStoreGeneric_Knuth_ShuffleListAppendedInto_Private_Static_IList_1_T_IList_1_T_IList_1_T_IRandom_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<T>>(intPtr3) : null;
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x000504C4 File Offset: 0x0004E6C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984218, XrefRangeEnd = 984243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<T> Knuth_ShuffleEnumerableInto<T>(IEnumerable<T> source, IList<T> target, IRandom random)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomShuffle.MethodInfoStoreGeneric_Knuth_ShuffleEnumerableInto_Private_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<T>>(intPtr3) : null;
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x00050554 File Offset: 0x0004E754
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984243, XrefRangeEnd = 984248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<T> Knuth_ShuffleEnumerableAppendedInto<T>(IEnumerable<T> source, IList<T> target, IRandom random)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomShuffle.MethodInfoStoreGeneric_Knuth_ShuffleEnumerableAppendedInto_Private_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<T>>(intPtr3) : null;
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x000505E4 File Offset: 0x0004E7E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984248, XrefRangeEnd = 984271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<T> Knuth_ShuffleEnumerableAppendedInto<T>(IEnumerator<T> enumerator, IList<T> target, IRandom random)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(enumerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomShuffle.MethodInfoStoreGeneric_Knuth_ShuffleEnumerableAppendedInto_Private_Static_IList_1_T_IEnumerator_1_T_IList_1_T_IRandom_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<T>>(intPtr3) : null;
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x00050674 File Offset: 0x0004E874
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984271, XrefRangeEnd = 984274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> Sattolo_ShuffleArray<T>(Il2CppArrayBase<T> array, IRandom random)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomShuffle.MethodInfoStoreGeneric_Sattolo_ShuffleArray_Private_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_IRandom_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x000506E0 File Offset: 0x0004E8E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984274, XrefRangeEnd = 984285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<T> Sattolo_ShuffleList<T>(IList<T> list, IRandom random)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomShuffle.MethodInfoStoreGeneric_Sattolo_ShuffleList_Private_Static_IList_1_T_IList_1_T_IRandom_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<T>>(intPtr3) : null;
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x00050758 File Offset: 0x0004E958
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984285, XrefRangeEnd = 984314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<T> Sattolo_ShuffleListInto<T>(IList<T> source, IList<T> target, IRandom random)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomShuffle.MethodInfoStoreGeneric_Sattolo_ShuffleListInto_Private_Static_IList_1_T_IList_1_T_IList_1_T_IRandom_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<T>>(intPtr3) : null;
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x000507E8 File Offset: 0x0004E9E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984314, XrefRangeEnd = 984335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<T> Sattolo_ShuffleListAppendedInto<T>(IList<T> source, IList<T> target, IRandom random)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomShuffle.MethodInfoStoreGeneric_Sattolo_ShuffleListAppendedInto_Private_Static_IList_1_T_IList_1_T_IList_1_T_IRandom_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<T>>(intPtr3) : null;
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x00050878 File Offset: 0x0004EA78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984335, XrefRangeEnd = 984360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<T> Sattolo_ShuffleEnumerableInto<T>(IEnumerable<T> source, IList<T> target, IRandom random)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomShuffle.MethodInfoStoreGeneric_Sattolo_ShuffleEnumerableInto_Private_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<T>>(intPtr3) : null;
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x00050908 File Offset: 0x0004EB08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984360, XrefRangeEnd = 984365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<T> Sattolo_ShuffleEnumerableAppendedInto<T>(IEnumerable<T> source, IList<T> target, IRandom random)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomShuffle.MethodInfoStoreGeneric_Sattolo_ShuffleEnumerableAppendedInto_Private_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<T>>(intPtr3) : null;
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x00050998 File Offset: 0x0004EB98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984365, XrefRangeEnd = 984390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<T> Sattolo_ShuffleEnumerableAppendedInto<T>(IEnumerator<T> enumerator, IList<T> target, IRandom random)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(enumerator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(random);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomShuffle.MethodInfoStoreGeneric_Sattolo_ShuffleEnumerableAppendedInto_Private_Static_IList_1_T_IEnumerator_1_T_IList_1_T_IRandom_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<T>>(intPtr3) : null;
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x00050A28 File Offset: 0x0004EC28
		// Note: this type is marked as 'beforefieldinit'.
		static RandomShuffle()
		{
			Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "RandomShuffle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr);
			RandomShuffle.NativeMethodInfoPtr_Shuffle_Public_Static_IList_1_T_IRandom_IList_1_T_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr, 100665074);
			RandomShuffle.NativeMethodInfoPtr_ShuffleInto_Public_Static_IList_1_T_IRandom_IEnumerable_1_T_IList_1_T_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr, 100665075);
			RandomShuffle.NativeMethodInfoPtr_Shuffle_Public_Static_IList_1_T_IList_1_T_IRandom_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr, 100665076);
			RandomShuffle.NativeMethodInfoPtr_ShuffleInto_Public_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr, 100665077);
			RandomShuffle.NativeMethodInfoPtr_Knuth_ShuffleArray_Private_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr, 100665078);
			RandomShuffle.NativeMethodInfoPtr_Knuth_ShuffleList_Private_Static_IList_1_T_IList_1_T_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr, 100665079);
			RandomShuffle.NativeMethodInfoPtr_Knuth_ShuffleListInto_Private_Static_IList_1_T_IList_1_T_IList_1_T_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr, 100665080);
			RandomShuffle.NativeMethodInfoPtr_Knuth_ShuffleListAppendedInto_Private_Static_IList_1_T_IList_1_T_IList_1_T_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr, 100665081);
			RandomShuffle.NativeMethodInfoPtr_Knuth_ShuffleEnumerableInto_Private_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr, 100665082);
			RandomShuffle.NativeMethodInfoPtr_Knuth_ShuffleEnumerableAppendedInto_Private_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr, 100665083);
			RandomShuffle.NativeMethodInfoPtr_Knuth_ShuffleEnumerableAppendedInto_Private_Static_IList_1_T_IEnumerator_1_T_IList_1_T_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr, 100665084);
			RandomShuffle.NativeMethodInfoPtr_Sattolo_ShuffleArray_Private_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr, 100665085);
			RandomShuffle.NativeMethodInfoPtr_Sattolo_ShuffleList_Private_Static_IList_1_T_IList_1_T_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr, 100665086);
			RandomShuffle.NativeMethodInfoPtr_Sattolo_ShuffleListInto_Private_Static_IList_1_T_IList_1_T_IList_1_T_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr, 100665087);
			RandomShuffle.NativeMethodInfoPtr_Sattolo_ShuffleListAppendedInto_Private_Static_IList_1_T_IList_1_T_IList_1_T_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr, 100665088);
			RandomShuffle.NativeMethodInfoPtr_Sattolo_ShuffleEnumerableInto_Private_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr, 100665089);
			RandomShuffle.NativeMethodInfoPtr_Sattolo_ShuffleEnumerableAppendedInto_Private_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr, 100665090);
			RandomShuffle.NativeMethodInfoPtr_Sattolo_ShuffleEnumerableAppendedInto_Private_Static_IList_1_T_IEnumerator_1_T_IList_1_T_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr, 100665091);
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x00002F24 File Offset: 0x00001124
		public RandomShuffle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400093B RID: 2363
		private static readonly IntPtr NativeMethodInfoPtr_Shuffle_Public_Static_IList_1_T_IRandom_IList_1_T_Boolean_0;

		// Token: 0x0400093C RID: 2364
		private static readonly IntPtr NativeMethodInfoPtr_ShuffleInto_Public_Static_IList_1_T_IRandom_IEnumerable_1_T_IList_1_T_Boolean_0;

		// Token: 0x0400093D RID: 2365
		private static readonly IntPtr NativeMethodInfoPtr_Shuffle_Public_Static_IList_1_T_IList_1_T_IRandom_Boolean_0;

		// Token: 0x0400093E RID: 2366
		private static readonly IntPtr NativeMethodInfoPtr_ShuffleInto_Public_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_Boolean_0;

		// Token: 0x0400093F RID: 2367
		private static readonly IntPtr NativeMethodInfoPtr_Knuth_ShuffleArray_Private_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_IRandom_0;

		// Token: 0x04000940 RID: 2368
		private static readonly IntPtr NativeMethodInfoPtr_Knuth_ShuffleList_Private_Static_IList_1_T_IList_1_T_IRandom_0;

		// Token: 0x04000941 RID: 2369
		private static readonly IntPtr NativeMethodInfoPtr_Knuth_ShuffleListInto_Private_Static_IList_1_T_IList_1_T_IList_1_T_IRandom_0;

		// Token: 0x04000942 RID: 2370
		private static readonly IntPtr NativeMethodInfoPtr_Knuth_ShuffleListAppendedInto_Private_Static_IList_1_T_IList_1_T_IList_1_T_IRandom_0;

		// Token: 0x04000943 RID: 2371
		private static readonly IntPtr NativeMethodInfoPtr_Knuth_ShuffleEnumerableInto_Private_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_0;

		// Token: 0x04000944 RID: 2372
		private static readonly IntPtr NativeMethodInfoPtr_Knuth_ShuffleEnumerableAppendedInto_Private_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_0;

		// Token: 0x04000945 RID: 2373
		private static readonly IntPtr NativeMethodInfoPtr_Knuth_ShuffleEnumerableAppendedInto_Private_Static_IList_1_T_IEnumerator_1_T_IList_1_T_IRandom_0;

		// Token: 0x04000946 RID: 2374
		private static readonly IntPtr NativeMethodInfoPtr_Sattolo_ShuffleArray_Private_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_IRandom_0;

		// Token: 0x04000947 RID: 2375
		private static readonly IntPtr NativeMethodInfoPtr_Sattolo_ShuffleList_Private_Static_IList_1_T_IList_1_T_IRandom_0;

		// Token: 0x04000948 RID: 2376
		private static readonly IntPtr NativeMethodInfoPtr_Sattolo_ShuffleListInto_Private_Static_IList_1_T_IList_1_T_IList_1_T_IRandom_0;

		// Token: 0x04000949 RID: 2377
		private static readonly IntPtr NativeMethodInfoPtr_Sattolo_ShuffleListAppendedInto_Private_Static_IList_1_T_IList_1_T_IList_1_T_IRandom_0;

		// Token: 0x0400094A RID: 2378
		private static readonly IntPtr NativeMethodInfoPtr_Sattolo_ShuffleEnumerableInto_Private_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_0;

		// Token: 0x0400094B RID: 2379
		private static readonly IntPtr NativeMethodInfoPtr_Sattolo_ShuffleEnumerableAppendedInto_Private_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_0;

		// Token: 0x0400094C RID: 2380
		private static readonly IntPtr NativeMethodInfoPtr_Sattolo_ShuffleEnumerableAppendedInto_Private_Static_IList_1_T_IEnumerator_1_T_IList_1_T_IRandom_0;

		// Token: 0x020001FA RID: 506
		private sealed class MethodInfoStoreGeneric_Shuffle_Public_Static_IList_1_T_IRandom_IList_1_T_Boolean_0<T>
		{
			// Token: 0x0400094D RID: 2381
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomShuffle.NativeMethodInfoPtr_Shuffle_Public_Static_IList_1_T_IRandom_IList_1_T_Boolean_0, Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020001FB RID: 507
		private sealed class MethodInfoStoreGeneric_ShuffleInto_Public_Static_IList_1_T_IRandom_IEnumerable_1_T_IList_1_T_Boolean_0<T>
		{
			// Token: 0x0400094E RID: 2382
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomShuffle.NativeMethodInfoPtr_ShuffleInto_Public_Static_IList_1_T_IRandom_IEnumerable_1_T_IList_1_T_Boolean_0, Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020001FC RID: 508
		private sealed class MethodInfoStoreGeneric_Shuffle_Public_Static_IList_1_T_IList_1_T_IRandom_Boolean_0<T>
		{
			// Token: 0x0400094F RID: 2383
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomShuffle.NativeMethodInfoPtr_Shuffle_Public_Static_IList_1_T_IList_1_T_IRandom_Boolean_0, Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020001FD RID: 509
		private sealed class MethodInfoStoreGeneric_ShuffleInto_Public_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_Boolean_0<T>
		{
			// Token: 0x04000950 RID: 2384
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomShuffle.NativeMethodInfoPtr_ShuffleInto_Public_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_Boolean_0, Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020001FE RID: 510
		private sealed class MethodInfoStoreGeneric_Knuth_ShuffleArray_Private_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_IRandom_0<T>
		{
			// Token: 0x04000951 RID: 2385
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomShuffle.NativeMethodInfoPtr_Knuth_ShuffleArray_Private_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_IRandom_0, Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020001FF RID: 511
		private sealed class MethodInfoStoreGeneric_Knuth_ShuffleList_Private_Static_IList_1_T_IList_1_T_IRandom_0<T>
		{
			// Token: 0x04000952 RID: 2386
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomShuffle.NativeMethodInfoPtr_Knuth_ShuffleList_Private_Static_IList_1_T_IList_1_T_IRandom_0, Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000200 RID: 512
		private sealed class MethodInfoStoreGeneric_Knuth_ShuffleListInto_Private_Static_IList_1_T_IList_1_T_IList_1_T_IRandom_0<T>
		{
			// Token: 0x04000953 RID: 2387
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomShuffle.NativeMethodInfoPtr_Knuth_ShuffleListInto_Private_Static_IList_1_T_IList_1_T_IList_1_T_IRandom_0, Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000201 RID: 513
		private sealed class MethodInfoStoreGeneric_Knuth_ShuffleListAppendedInto_Private_Static_IList_1_T_IList_1_T_IList_1_T_IRandom_0<T>
		{
			// Token: 0x04000954 RID: 2388
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomShuffle.NativeMethodInfoPtr_Knuth_ShuffleListAppendedInto_Private_Static_IList_1_T_IList_1_T_IList_1_T_IRandom_0, Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000202 RID: 514
		private sealed class MethodInfoStoreGeneric_Knuth_ShuffleEnumerableInto_Private_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_0<T>
		{
			// Token: 0x04000955 RID: 2389
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomShuffle.NativeMethodInfoPtr_Knuth_ShuffleEnumerableInto_Private_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_0, Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000203 RID: 515
		private sealed class MethodInfoStoreGeneric_Knuth_ShuffleEnumerableAppendedInto_Private_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_0<T>
		{
			// Token: 0x04000956 RID: 2390
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomShuffle.NativeMethodInfoPtr_Knuth_ShuffleEnumerableAppendedInto_Private_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_0, Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000204 RID: 516
		private sealed class MethodInfoStoreGeneric_Knuth_ShuffleEnumerableAppendedInto_Private_Static_IList_1_T_IEnumerator_1_T_IList_1_T_IRandom_0<T>
		{
			// Token: 0x04000957 RID: 2391
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomShuffle.NativeMethodInfoPtr_Knuth_ShuffleEnumerableAppendedInto_Private_Static_IList_1_T_IEnumerator_1_T_IList_1_T_IRandom_0, Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000205 RID: 517
		private sealed class MethodInfoStoreGeneric_Sattolo_ShuffleArray_Private_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_IRandom_0<T>
		{
			// Token: 0x04000958 RID: 2392
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomShuffle.NativeMethodInfoPtr_Sattolo_ShuffleArray_Private_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_IRandom_0, Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000206 RID: 518
		private sealed class MethodInfoStoreGeneric_Sattolo_ShuffleList_Private_Static_IList_1_T_IList_1_T_IRandom_0<T>
		{
			// Token: 0x04000959 RID: 2393
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomShuffle.NativeMethodInfoPtr_Sattolo_ShuffleList_Private_Static_IList_1_T_IList_1_T_IRandom_0, Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000207 RID: 519
		private sealed class MethodInfoStoreGeneric_Sattolo_ShuffleListInto_Private_Static_IList_1_T_IList_1_T_IList_1_T_IRandom_0<T>
		{
			// Token: 0x0400095A RID: 2394
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomShuffle.NativeMethodInfoPtr_Sattolo_ShuffleListInto_Private_Static_IList_1_T_IList_1_T_IList_1_T_IRandom_0, Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000208 RID: 520
		private sealed class MethodInfoStoreGeneric_Sattolo_ShuffleListAppendedInto_Private_Static_IList_1_T_IList_1_T_IList_1_T_IRandom_0<T>
		{
			// Token: 0x0400095B RID: 2395
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomShuffle.NativeMethodInfoPtr_Sattolo_ShuffleListAppendedInto_Private_Static_IList_1_T_IList_1_T_IList_1_T_IRandom_0, Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000209 RID: 521
		private sealed class MethodInfoStoreGeneric_Sattolo_ShuffleEnumerableInto_Private_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_0<T>
		{
			// Token: 0x0400095C RID: 2396
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomShuffle.NativeMethodInfoPtr_Sattolo_ShuffleEnumerableInto_Private_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_0, Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200020A RID: 522
		private sealed class MethodInfoStoreGeneric_Sattolo_ShuffleEnumerableAppendedInto_Private_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_0<T>
		{
			// Token: 0x0400095D RID: 2397
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomShuffle.NativeMethodInfoPtr_Sattolo_ShuffleEnumerableAppendedInto_Private_Static_IList_1_T_IEnumerable_1_T_IList_1_T_IRandom_0, Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200020B RID: 523
		private sealed class MethodInfoStoreGeneric_Sattolo_ShuffleEnumerableAppendedInto_Private_Static_IList_1_T_IEnumerator_1_T_IList_1_T_IRandom_0<T>
		{
			// Token: 0x0400095E RID: 2398
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomShuffle.NativeMethodInfoPtr_Sattolo_ShuffleEnumerableAppendedInto_Private_Static_IList_1_T_IEnumerator_1_T_IList_1_T_IRandom_0, Il2CppClassPointerStore<RandomShuffle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
