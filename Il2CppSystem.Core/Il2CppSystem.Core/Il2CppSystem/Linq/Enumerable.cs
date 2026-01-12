using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Linq
{
	// Token: 0x0200001F RID: 31
	public static class Enumerable : Object
	{
		// Token: 0x060000C0 RID: 192 RVA: 0x0000B0D4 File Offset: 0x000092D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 849287, RefRangeEnd = 849289, XrefRangeStart = 849270, XrefRangeEnd = 849287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TSource> Where<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Where_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr3) : null;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000B14C File Offset: 0x0000934C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 849297, RefRangeEnd = 849298, XrefRangeStart = 849289, XrefRangeEnd = 849297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TSource> Where<TSource>(this IEnumerable<TSource> source, Func<TSource, int, bool> predicate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Where_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Func_3_TSource_Int32_Boolean_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr3) : null;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000B1C4 File Offset: 0x000093C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849298, XrefRangeEnd = 849302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TSource> WhereIterator<TSource>(IEnumerable<TSource> source, Func<TSource, int, bool> predicate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_WhereIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Func_3_TSource_Int32_Boolean_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr3) : null;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000B23C File Offset: 0x0000943C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849302, XrefRangeEnd = 849306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TResult> Select<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(selector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Select_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_TResult_0<TSource, TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000B2B4 File Offset: 0x000094B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 849318, RefRangeEnd = 849320, XrefRangeStart = 849306, XrefRangeEnd = 849318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TResult> Select<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, int, TResult> selector)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(selector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Select_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_3_TSource_Int32_TResult_0<TSource, TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000B32C File Offset: 0x0000952C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 849324, RefRangeEnd = 849325, XrefRangeStart = 849320, XrefRangeEnd = 849324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TResult> SelectIterator<TSource, TResult>(IEnumerable<TSource> source, Func<TSource, int, TResult> selector)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(selector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_SelectIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_3_TSource_Int32_TResult_0<TSource, TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000B3A4 File Offset: 0x000095A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849325, XrefRangeEnd = 849331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Func<TSource, bool> CombinePredicates<TSource>(Func<TSource, bool> predicate1, Func<TSource, bool> predicate2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(predicate1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_CombinePredicates_Private_Static_Func_2_TSource_Boolean_Func_2_TSource_Boolean_Func_2_TSource_Boolean_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<TSource, bool>>(intPtr3) : null;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000B41C File Offset: 0x0000961C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849331, XrefRangeEnd = 849337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Func<TSource, TResult> CombineSelectors<TSource, TMiddle, TResult>(Func<TSource, TMiddle> selector1, Func<TMiddle, TResult> selector2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(selector1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(selector2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_CombineSelectors_Private_Static_Func_2_TSource_TResult_Func_2_TSource_TMiddle_Func_2_TMiddle_TResult_0<TSource, TMiddle, TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<TSource, TResult>>(intPtr3) : null;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000B494 File Offset: 0x00009694
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 849357, RefRangeEnd = 849358, XrefRangeStart = 849337, XrefRangeEnd = 849357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TResult> SelectMany<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, IEnumerable<TResult>> selector)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(selector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_SelectMany_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_IEnumerable_1_TResult_0<TSource, TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000B50C File Offset: 0x0000970C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 849324, RefRangeEnd = 849325, XrefRangeStart = 849324, XrefRangeEnd = 849325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TResult> SelectManyIterator<TSource, TResult>(IEnumerable<TSource> source, Func<TSource, IEnumerable<TResult>> selector)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(selector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_SelectManyIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_IEnumerable_1_TResult_0<TSource, TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000B584 File Offset: 0x00009784
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849358, XrefRangeEnd = 849378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TResult> SelectMany<TSource, TCollection, TResult>(this IEnumerable<TSource> source, Func<TSource, IEnumerable<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(collectionSelector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resultSelector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_SelectMany_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_IEnumerable_1_TCollection_Func_3_TSource_TCollection_TResult_0<TSource, TCollection, TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000B614 File Offset: 0x00009814
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849378, XrefRangeEnd = 849383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TResult> SelectManyIterator<TSource, TCollection, TResult>(IEnumerable<TSource> source, Func<TSource, IEnumerable<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(collectionSelector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resultSelector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_SelectManyIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_IEnumerable_1_TCollection_Func_3_TSource_TCollection_TResult_0<TSource, TCollection, TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000B6A4 File Offset: 0x000098A4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 849391, RefRangeEnd = 849397, XrefRangeStart = 849383, XrefRangeEnd = 849391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TSource> Take<TSource>(this IEnumerable<TSource> source, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Take_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Int32_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr3) : null;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000B718 File Offset: 0x00009918
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849397, XrefRangeEnd = 849400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TSource> TakeIterator<TSource>(IEnumerable<TSource> source, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_TakeIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Int32_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr3) : null;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000B78C File Offset: 0x0000998C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 849408, RefRangeEnd = 849414, XrefRangeStart = 849400, XrefRangeEnd = 849408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TSource> Skip<TSource>(this IEnumerable<TSource> source, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Skip_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Int32_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr3) : null;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0000B800 File Offset: 0x00009A00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849414, XrefRangeEnd = 849417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TSource> SkipIterator<TSource>(IEnumerable<TSource> source, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_SkipIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Int32_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr3) : null;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000B874 File Offset: 0x00009A74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 849417, RefRangeEnd = 849418, XrefRangeStart = 849417, XrefRangeEnd = 849417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TResult> Join<TOuter, TInner, TKey, TResult>(this IEnumerable<TOuter> outer, IEnumerable<TInner> inner, Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector, Func<TOuter, TInner, TResult> resultSelector)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(outer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inner);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outerKeySelector);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerKeySelector);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resultSelector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Join_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TOuter_IEnumerable_1_TInner_Func_2_TOuter_TKey_Func_2_TInner_TKey_Func_3_TOuter_TInner_TResult_0<TOuter, TInner, TKey, TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000B934 File Offset: 0x00009B34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849418, XrefRangeEnd = 849426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TResult> JoinIterator<TOuter, TInner, TKey, TResult>(IEnumerable<TOuter> outer, IEnumerable<TInner> inner, Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector, Func<TOuter, TInner, TResult> resultSelector, IEqualityComparer<TKey> comparer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(outer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inner);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outerKeySelector);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerKeySelector);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resultSelector);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_JoinIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TOuter_IEnumerable_1_TInner_Func_2_TOuter_TKey_Func_2_TInner_TKey_Func_3_TOuter_TInner_TResult_IEqualityComparer_1_TKey_0<TOuter, TInner, TKey, TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000BA0C File Offset: 0x00009C0C
		[CallerCount(29)]
		[CachedScanResults(RefRangeStart = 849428, RefRangeEnd = 849457, XrefRangeStart = 849426, XrefRangeEnd = 849428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IOrderedEnumerable<TSource> OrderBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keySelector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_OrderBy_Public_Static_IOrderedEnumerable_1_TSource_IEnumerable_1_TSource_Func_2_TSource_TKey_0<TSource, TKey>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IOrderedEnumerable<TSource>>(intPtr3) : null;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000BA84 File Offset: 0x00009C84
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 849459, RefRangeEnd = 849462, XrefRangeStart = 849457, XrefRangeEnd = 849459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IOrderedEnumerable<TSource> OrderByDescending<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keySelector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_OrderByDescending_Public_Static_IOrderedEnumerable_1_TSource_IEnumerable_1_TSource_Func_2_TSource_TKey_0<TSource, TKey>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IOrderedEnumerable<TSource>>(intPtr3) : null;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000BAFC File Offset: 0x00009CFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 849464, RefRangeEnd = 849465, XrefRangeStart = 849462, XrefRangeEnd = 849464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IOrderedEnumerable<TSource> ThenBy<TSource, TKey>(this IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keySelector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_ThenBy_Public_Static_IOrderedEnumerable_1_TSource_IOrderedEnumerable_1_TSource_Func_2_TSource_TKey_0<TSource, TKey>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IOrderedEnumerable<TSource>>(intPtr3) : null;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000BB74 File Offset: 0x00009D74
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 849467, RefRangeEnd = 849469, XrefRangeStart = 849465, XrefRangeEnd = 849467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<IGrouping<TKey, TSource>> GroupBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keySelector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_GroupBy_Public_Static_IEnumerable_1_IGrouping_2_TKey_TSource_IEnumerable_1_TSource_Func_2_TSource_TKey_0<TSource, TKey>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IGrouping<TKey, TSource>>>(intPtr3) : null;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000BBEC File Offset: 0x00009DEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849469, XrefRangeEnd = 849471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<IGrouping<TKey, TElement>> GroupBy<TSource, TKey, TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keySelector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(elementSelector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_GroupBy_Public_Static_IEnumerable_1_IGrouping_2_TKey_TElement_IEnumerable_1_TSource_Func_2_TSource_TKey_Func_2_TSource_TElement_0<TSource, TKey, TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IGrouping<TKey, TElement>>>(intPtr3) : null;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000BC7C File Offset: 0x00009E7C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 849484, RefRangeEnd = 849492, XrefRangeStart = 849471, XrefRangeEnd = 849484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TSource> Concat<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(first);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(second);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Concat_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr3) : null;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000BCF4 File Offset: 0x00009EF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 849324, RefRangeEnd = 849325, XrefRangeStart = 849324, XrefRangeEnd = 849325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TSource> ConcatIterator<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(first);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(second);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_ConcatIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr3) : null;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000BD6C File Offset: 0x00009F6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 849516, RefRangeEnd = 849517, XrefRangeStart = 849492, XrefRangeEnd = 849516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TResult> Zip<TFirst, TSecond, TResult>(this IEnumerable<TFirst> first, IEnumerable<TSecond> second, Func<TFirst, TSecond, TResult> resultSelector)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(first);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(second);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resultSelector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Zip_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TFirst_IEnumerable_1_TSecond_Func_3_TFirst_TSecond_TResult_0<TFirst, TSecond, TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000BDFC File Offset: 0x00009FFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849517, XrefRangeEnd = 849522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TResult> ZipIterator<TFirst, TSecond, TResult>(IEnumerable<TFirst> first, IEnumerable<TSecond> second, Func<TFirst, TSecond, TResult> resultSelector)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(first);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(second);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resultSelector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_ZipIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TFirst_IEnumerable_1_TSecond_Func_3_TFirst_TSecond_TResult_0<TFirst, TSecond, TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000BE8C File Offset: 0x0000A08C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 849526, RefRangeEnd = 849531, XrefRangeStart = 849522, XrefRangeEnd = 849526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TSource> Distinct<TSource>(this IEnumerable<TSource> source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Distinct_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr3) : null;
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000BEEC File Offset: 0x0000A0EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849531, XrefRangeEnd = 849535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TSource> DistinctIterator<TSource>(IEnumerable<TSource> source, IEqualityComparer<TSource> comparer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_DistinctIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr3) : null;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000BF64 File Offset: 0x0000A164
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849535, XrefRangeEnd = 849551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TSource> Union<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(first);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(second);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Union_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr3) : null;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000BFDC File Offset: 0x0000A1DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849551, XrefRangeEnd = 849556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TSource> UnionIterator<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(first);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(second);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_UnionIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr3) : null;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000C06C File Offset: 0x0000A26C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 849564, RefRangeEnd = 849566, XrefRangeStart = 849556, XrefRangeEnd = 849564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TSource> Except<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(first);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(second);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Except_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr3) : null;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000C0E4 File Offset: 0x0000A2E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 849574, RefRangeEnd = 849575, XrefRangeStart = 849566, XrefRangeEnd = 849574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TSource> Except<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(first);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(second);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Except_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr3) : null;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000C174 File Offset: 0x0000A374
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849575, XrefRangeEnd = 849580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TSource> ExceptIterator<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(first);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(second);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_ExceptIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr3) : null;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000C204 File Offset: 0x0000A404
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 849580, RefRangeEnd = 849583, XrefRangeStart = 849580, XrefRangeEnd = 849580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SequenceEqual<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(first);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(second);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_SequenceEqual_Public_Static_Boolean_IEnumerable_1_TSource_IEnumerable_1_TSource_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000C274 File Offset: 0x0000A474
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849583, XrefRangeEnd = 849616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SequenceEqual<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(first);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(second);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_SequenceEqual_Public_Static_Boolean_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000C2FC File Offset: 0x0000A4FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 849618, RefRangeEnd = 849620, XrefRangeStart = 849616, XrefRangeEnd = 849618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<TSource> ToArray<TSource>(this IEnumerable<TSource> source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_ToArray_Public_Static_Il2CppArrayBase_1_TSource_IEnumerable_1_TSource_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return Il2CppArrayBase<TSource>.WrapNativeGenericArrayPointer(intPtr);
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000C350 File Offset: 0x0000A550
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849620, XrefRangeEnd = 849622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<TSource> ToList<TSource>(this IEnumerable<TSource> source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_ToList_Public_Static_List_1_TSource_IEnumerable_1_TSource_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<TSource>>(intPtr3) : null;
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000C3B0 File Offset: 0x0000A5B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 849622, RefRangeEnd = 849624, XrefRangeStart = 849622, XrefRangeEnd = 849622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dictionary<TKey, TSource> ToDictionary<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keySelector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_ToDictionary_Public_Static_Dictionary_2_TKey_TSource_IEnumerable_1_TSource_Func_2_TSource_TKey_0<TSource, TKey>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<TKey, TSource>>(intPtr3) : null;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000C428 File Offset: 0x0000A628
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 849624, RefRangeEnd = 849639, XrefRangeStart = 849624, XrefRangeEnd = 849624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keySelector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(elementSelector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_ToDictionary_Public_Static_Dictionary_2_TKey_TElement_IEnumerable_1_TSource_Func_2_TSource_TKey_Func_2_TSource_TElement_0<TSource, TKey, TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<TKey, TElement>>(intPtr3) : null;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000C4B8 File Offset: 0x0000A6B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849639, XrefRangeEnd = 849656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keySelector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(elementSelector);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_ToDictionary_Public_Static_Dictionary_2_TKey_TElement_IEnumerable_1_TSource_Func_2_TSource_TKey_Func_2_TSource_TElement_IEqualityComparer_1_TKey_0<TSource, TKey, TElement>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<TKey, TElement>>(intPtr3) : null;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000C560 File Offset: 0x0000A760
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849656, XrefRangeEnd = 849664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TResult> OfType<TResult>(this IEnumerable source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_OfType_Public_Static_IEnumerable_1_TResult_IEnumerable_0<TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000C5C0 File Offset: 0x0000A7C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849664, XrefRangeEnd = 849667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TResult> OfTypeIterator<TResult>(IEnumerable source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_OfTypeIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_0<TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000C620 File Offset: 0x0000A820
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 849669, RefRangeEnd = 849670, XrefRangeStart = 849667, XrefRangeEnd = 849669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TResult> Cast<TResult>(this IEnumerable source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Cast_Public_Static_IEnumerable_1_TResult_IEnumerable_0<TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000C680 File Offset: 0x0000A880
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849670, XrefRangeEnd = 849673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TResult> CastIterator<TResult>(IEnumerable source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_CastIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_0<TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000C6E0 File Offset: 0x0000A8E0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 849687, RefRangeEnd = 849692, XrefRangeStart = 849673, XrefRangeEnd = 849687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TSource First<TSource>(this IEnumerable<TSource> source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_First_Public_Static_TSource_IEnumerable_1_TSource_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TSource>(intPtr, false, true);
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000C738 File Offset: 0x0000A938
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 849702, RefRangeEnd = 849704, XrefRangeStart = 849692, XrefRangeEnd = 849702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TSource First<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_First_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TSource>(intPtr, false, true);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000C7A8 File Offset: 0x0000A9A8
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 849719, RefRangeEnd = 849731, XrefRangeStart = 849704, XrefRangeEnd = 849719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TSource FirstOrDefault<TSource>(this IEnumerable<TSource> source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_FirstOrDefault_Public_Static_TSource_IEnumerable_1_TSource_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TSource>(intPtr, false, true);
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000C800 File Offset: 0x0000AA00
		[CallerCount(36)]
		[CachedScanResults(RefRangeStart = 849741, RefRangeEnd = 849777, XrefRangeStart = 849731, XrefRangeEnd = 849741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TSource FirstOrDefault<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_FirstOrDefault_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TSource>(intPtr, false, true);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000C870 File Offset: 0x0000AA70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 849793, RefRangeEnd = 849794, XrefRangeStart = 849777, XrefRangeEnd = 849793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TSource Last<TSource>(this IEnumerable<TSource> source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Last_Public_Static_TSource_IEnumerable_1_TSource_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TSource>(intPtr, false, true);
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000C8C8 File Offset: 0x0000AAC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 849809, RefRangeEnd = 849810, XrefRangeStart = 849794, XrefRangeEnd = 849809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TSource LastOrDefault<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_LastOrDefault_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TSource>(intPtr, false, true);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0000C938 File Offset: 0x0000AB38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 849826, RefRangeEnd = 849827, XrefRangeStart = 849810, XrefRangeEnd = 849826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TSource Single<TSource>(this IEnumerable<TSource> source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Single_Public_Static_TSource_IEnumerable_1_TSource_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TSource>(intPtr, false, true);
			}
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0000C990 File Offset: 0x0000AB90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 849842, RefRangeEnd = 849843, XrefRangeStart = 849827, XrefRangeEnd = 849842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TSource Single<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Single_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TSource>(intPtr, false, true);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x0000CA00 File Offset: 0x0000AC00
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 849862, RefRangeEnd = 849866, XrefRangeStart = 849843, XrefRangeEnd = 849862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TSource SingleOrDefault<TSource>(this IEnumerable<TSource> source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_SingleOrDefault_Public_Static_TSource_IEnumerable_1_TSource_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TSource>(intPtr, false, true);
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000CA58 File Offset: 0x0000AC58
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 849881, RefRangeEnd = 849894, XrefRangeStart = 849866, XrefRangeEnd = 849881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TSource SingleOrDefault<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_SingleOrDefault_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TSource>(intPtr, false, true);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000CAC8 File Offset: 0x0000ACC8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 849911, RefRangeEnd = 849913, XrefRangeStart = 849894, XrefRangeEnd = 849911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TSource ElementAt<TSource>(this IEnumerable<TSource> source, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_ElementAt_Public_Static_TSource_IEnumerable_1_TSource_Int32_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TSource>(intPtr, false, true);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000CB30 File Offset: 0x0000AD30
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 849918, RefRangeEnd = 849924, XrefRangeStart = 849913, XrefRangeEnd = 849918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<int> Range(int start, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.NativeMethodInfoPtr_Range_Public_Static_IEnumerable_1_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<int>>(intPtr3) : null;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000CB9C File Offset: 0x0000AD9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849924, XrefRangeEnd = 849929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<int> RangeIterator(int start, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.NativeMethodInfoPtr_RangeIterator_Private_Static_IEnumerable_1_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<int>>(intPtr3) : null;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000CC08 File Offset: 0x0000AE08
		[CallerCount(347)]
		[CachedScanResults(RefRangeStart = 849931, RefRangeEnd = 850278, XrefRangeStart = 849929, XrefRangeEnd = 849931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<TResult> Empty<TResult>()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Empty_Public_Static_IEnumerable_1_TResult_0<TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000CC50 File Offset: 0x0000AE50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 850289, RefRangeEnd = 850290, XrefRangeStart = 850278, XrefRangeEnd = 850289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Any<TSource>(this IEnumerable<TSource> source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Any_Public_Static_Boolean_IEnumerable_1_TSource_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000CCA8 File Offset: 0x0000AEA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 850300, RefRangeEnd = 850301, XrefRangeStart = 850290, XrefRangeEnd = 850300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Any<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Any_Public_Static_Boolean_IEnumerable_1_TSource_Func_2_TSource_Boolean_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000CD18 File Offset: 0x0000AF18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 850311, RefRangeEnd = 850312, XrefRangeStart = 850301, XrefRangeEnd = 850311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool All<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_All_Public_Static_Boolean_IEnumerable_1_TSource_Func_2_TSource_Boolean_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000CD88 File Offset: 0x0000AF88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 850330, RefRangeEnd = 850331, XrefRangeStart = 850312, XrefRangeEnd = 850330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Count<TSource>(this IEnumerable<TSource> source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Count_Public_Static_Int32_IEnumerable_1_TSource_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000CDE0 File Offset: 0x0000AFE0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 850346, RefRangeEnd = 850348, XrefRangeStart = 850331, XrefRangeEnd = 850346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Count<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Count_Public_Static_Int32_IEnumerable_1_TSource_Func_2_TSource_Boolean_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000CE50 File Offset: 0x0000B050
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850348, XrefRangeEnd = 850353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Contains<TSource>(this IEnumerable<TSource> source, TSource value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(TSource).IsValueType)
			{
				TSource tsource = value;
				intPtr = ((tsource is string) ? IL2CPP.ManagedStringToIl2Cpp(tsource as string) : IL2CPP.Il2CppObjectBaseToPtr(tsource as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref value;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Contains_Public_Static_Boolean_IEnumerable_1_TSource_TSource_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000CF00 File Offset: 0x0000B100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850353, XrefRangeEnd = 850365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Contains<TSource>(this IEnumerable<TSource> source, TSource value, IEqualityComparer<TSource> comparer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(TSource).IsValueType)
			{
				TSource tsource = value;
				intPtr = ((tsource is string) ? IL2CPP.ManagedStringToIl2Cpp(tsource as string) : IL2CPP.Il2CppObjectBaseToPtr(tsource as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref value;
			}
			ptr2 = intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Contains_Public_Static_Boolean_IEnumerable_1_TSource_TSource_IEqualityComparer_1_TSource_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000CFC8 File Offset: 0x0000B1C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850365, XrefRangeEnd = 850380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TAccumulate Aggregate<TSource, TAccumulate>(this IEnumerable<TSource> source, TAccumulate seed, Func<TAccumulate, TSource, TAccumulate> func)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(TAccumulate).IsValueType)
			{
				TAccumulate taccumulate = seed;
				intPtr = ((taccumulate is string) ? IL2CPP.ManagedStringToIl2Cpp(taccumulate as string) : IL2CPP.Il2CppObjectBaseToPtr(taccumulate as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref seed;
			}
			ptr2 = intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(func);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Enumerable.MethodInfoStoreGeneric_Aggregate_Public_Static_TAccumulate_IEnumerable_1_TSource_TAccumulate_Func_3_TAccumulate_TSource_TAccumulate_0<TSource, TAccumulate>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return IL2CPP.PointerToValueGeneric<TAccumulate>(intPtr2, false, true);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000D08C File Offset: 0x0000B28C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 850397, RefRangeEnd = 850398, XrefRangeStart = 850380, XrefRangeEnd = 850397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Sum(this IEnumerable<int> source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.NativeMethodInfoPtr_Sum_Public_Static_Int32_IEnumerable_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000D0E4 File Offset: 0x0000B2E4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 850416, RefRangeEnd = 850419, XrefRangeStart = 850398, XrefRangeEnd = 850416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Min(this IEnumerable<int> source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.NativeMethodInfoPtr_Min_Public_Static_Int32_IEnumerable_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000D13C File Offset: 0x0000B33C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 850437, RefRangeEnd = 850440, XrefRangeStart = 850419, XrefRangeEnd = 850437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Max(this IEnumerable<int> source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.NativeMethodInfoPtr_Max_Public_Static_Int32_IEnumerable_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000D194 File Offset: 0x0000B394
		// Note: this type is marked as 'beforefieldinit'.
		static Enumerable()
		{
			Il2CppClassPointerStore<Enumerable>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq", "Enumerable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable>.NativeClassPtr);
			Enumerable.NativeMethodInfoPtr_Where_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663402);
			Enumerable.NativeMethodInfoPtr_Where_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Func_3_TSource_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663403);
			Enumerable.NativeMethodInfoPtr_WhereIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Func_3_TSource_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663404);
			Enumerable.NativeMethodInfoPtr_Select_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663405);
			Enumerable.NativeMethodInfoPtr_Select_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_3_TSource_Int32_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663406);
			Enumerable.NativeMethodInfoPtr_SelectIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_3_TSource_Int32_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663407);
			Enumerable.NativeMethodInfoPtr_CombinePredicates_Private_Static_Func_2_TSource_Boolean_Func_2_TSource_Boolean_Func_2_TSource_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663408);
			Enumerable.NativeMethodInfoPtr_CombineSelectors_Private_Static_Func_2_TSource_TResult_Func_2_TSource_TMiddle_Func_2_TMiddle_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663409);
			Enumerable.NativeMethodInfoPtr_SelectMany_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_IEnumerable_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663410);
			Enumerable.NativeMethodInfoPtr_SelectManyIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_IEnumerable_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663411);
			Enumerable.NativeMethodInfoPtr_SelectMany_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_IEnumerable_1_TCollection_Func_3_TSource_TCollection_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663412);
			Enumerable.NativeMethodInfoPtr_SelectManyIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_IEnumerable_1_TCollection_Func_3_TSource_TCollection_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663413);
			Enumerable.NativeMethodInfoPtr_Take_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663414);
			Enumerable.NativeMethodInfoPtr_TakeIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663415);
			Enumerable.NativeMethodInfoPtr_Skip_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663416);
			Enumerable.NativeMethodInfoPtr_SkipIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663417);
			Enumerable.NativeMethodInfoPtr_Join_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TOuter_IEnumerable_1_TInner_Func_2_TOuter_TKey_Func_2_TInner_TKey_Func_3_TOuter_TInner_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663418);
			Enumerable.NativeMethodInfoPtr_JoinIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TOuter_IEnumerable_1_TInner_Func_2_TOuter_TKey_Func_2_TInner_TKey_Func_3_TOuter_TInner_TResult_IEqualityComparer_1_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663419);
			Enumerable.NativeMethodInfoPtr_OrderBy_Public_Static_IOrderedEnumerable_1_TSource_IEnumerable_1_TSource_Func_2_TSource_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663420);
			Enumerable.NativeMethodInfoPtr_OrderByDescending_Public_Static_IOrderedEnumerable_1_TSource_IEnumerable_1_TSource_Func_2_TSource_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663421);
			Enumerable.NativeMethodInfoPtr_ThenBy_Public_Static_IOrderedEnumerable_1_TSource_IOrderedEnumerable_1_TSource_Func_2_TSource_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663422);
			Enumerable.NativeMethodInfoPtr_GroupBy_Public_Static_IEnumerable_1_IGrouping_2_TKey_TSource_IEnumerable_1_TSource_Func_2_TSource_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663423);
			Enumerable.NativeMethodInfoPtr_GroupBy_Public_Static_IEnumerable_1_IGrouping_2_TKey_TElement_IEnumerable_1_TSource_Func_2_TSource_TKey_Func_2_TSource_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663424);
			Enumerable.NativeMethodInfoPtr_Concat_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663425);
			Enumerable.NativeMethodInfoPtr_ConcatIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663426);
			Enumerable.NativeMethodInfoPtr_Zip_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TFirst_IEnumerable_1_TSecond_Func_3_TFirst_TSecond_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663427);
			Enumerable.NativeMethodInfoPtr_ZipIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TFirst_IEnumerable_1_TSecond_Func_3_TFirst_TSecond_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663428);
			Enumerable.NativeMethodInfoPtr_Distinct_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663429);
			Enumerable.NativeMethodInfoPtr_DistinctIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663430);
			Enumerable.NativeMethodInfoPtr_Union_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663431);
			Enumerable.NativeMethodInfoPtr_UnionIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663432);
			Enumerable.NativeMethodInfoPtr_Except_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663433);
			Enumerable.NativeMethodInfoPtr_Except_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663434);
			Enumerable.NativeMethodInfoPtr_ExceptIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663435);
			Enumerable.NativeMethodInfoPtr_SequenceEqual_Public_Static_Boolean_IEnumerable_1_TSource_IEnumerable_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663436);
			Enumerable.NativeMethodInfoPtr_SequenceEqual_Public_Static_Boolean_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663437);
			Enumerable.NativeMethodInfoPtr_ToArray_Public_Static_Il2CppArrayBase_1_TSource_IEnumerable_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663438);
			Enumerable.NativeMethodInfoPtr_ToList_Public_Static_List_1_TSource_IEnumerable_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663439);
			Enumerable.NativeMethodInfoPtr_ToDictionary_Public_Static_Dictionary_2_TKey_TSource_IEnumerable_1_TSource_Func_2_TSource_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663440);
			Enumerable.NativeMethodInfoPtr_ToDictionary_Public_Static_Dictionary_2_TKey_TElement_IEnumerable_1_TSource_Func_2_TSource_TKey_Func_2_TSource_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663441);
			Enumerable.NativeMethodInfoPtr_ToDictionary_Public_Static_Dictionary_2_TKey_TElement_IEnumerable_1_TSource_Func_2_TSource_TKey_Func_2_TSource_TElement_IEqualityComparer_1_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663442);
			Enumerable.NativeMethodInfoPtr_OfType_Public_Static_IEnumerable_1_TResult_IEnumerable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663443);
			Enumerable.NativeMethodInfoPtr_OfTypeIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663444);
			Enumerable.NativeMethodInfoPtr_Cast_Public_Static_IEnumerable_1_TResult_IEnumerable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663445);
			Enumerable.NativeMethodInfoPtr_CastIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663446);
			Enumerable.NativeMethodInfoPtr_First_Public_Static_TSource_IEnumerable_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663447);
			Enumerable.NativeMethodInfoPtr_First_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663448);
			Enumerable.NativeMethodInfoPtr_FirstOrDefault_Public_Static_TSource_IEnumerable_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663449);
			Enumerable.NativeMethodInfoPtr_FirstOrDefault_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663450);
			Enumerable.NativeMethodInfoPtr_Last_Public_Static_TSource_IEnumerable_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663451);
			Enumerable.NativeMethodInfoPtr_LastOrDefault_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663452);
			Enumerable.NativeMethodInfoPtr_Single_Public_Static_TSource_IEnumerable_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663453);
			Enumerable.NativeMethodInfoPtr_Single_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663454);
			Enumerable.NativeMethodInfoPtr_SingleOrDefault_Public_Static_TSource_IEnumerable_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663455);
			Enumerable.NativeMethodInfoPtr_SingleOrDefault_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663456);
			Enumerable.NativeMethodInfoPtr_ElementAt_Public_Static_TSource_IEnumerable_1_TSource_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663457);
			Enumerable.NativeMethodInfoPtr_Range_Public_Static_IEnumerable_1_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663458);
			Enumerable.NativeMethodInfoPtr_RangeIterator_Private_Static_IEnumerable_1_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663459);
			Enumerable.NativeMethodInfoPtr_Empty_Public_Static_IEnumerable_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663460);
			Enumerable.NativeMethodInfoPtr_Any_Public_Static_Boolean_IEnumerable_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663461);
			Enumerable.NativeMethodInfoPtr_Any_Public_Static_Boolean_IEnumerable_1_TSource_Func_2_TSource_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663462);
			Enumerable.NativeMethodInfoPtr_All_Public_Static_Boolean_IEnumerable_1_TSource_Func_2_TSource_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663463);
			Enumerable.NativeMethodInfoPtr_Count_Public_Static_Int32_IEnumerable_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663464);
			Enumerable.NativeMethodInfoPtr_Count_Public_Static_Int32_IEnumerable_1_TSource_Func_2_TSource_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663465);
			Enumerable.NativeMethodInfoPtr_Contains_Public_Static_Boolean_IEnumerable_1_TSource_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663466);
			Enumerable.NativeMethodInfoPtr_Contains_Public_Static_Boolean_IEnumerable_1_TSource_TSource_IEqualityComparer_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663467);
			Enumerable.NativeMethodInfoPtr_Aggregate_Public_Static_TAccumulate_IEnumerable_1_TSource_TAccumulate_Func_3_TAccumulate_TSource_TAccumulate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663468);
			Enumerable.NativeMethodInfoPtr_Sum_Public_Static_Int32_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663469);
			Enumerable.NativeMethodInfoPtr_Min_Public_Static_Int32_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663470);
			Enumerable.NativeMethodInfoPtr_Max_Public_Static_Int32_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, 100663471);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00002075 File Offset: 0x00000275
		public Enumerable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_Where_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_Where_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Func_3_TSource_Int32_Boolean_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_WhereIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Func_3_TSource_Int32_Boolean_0;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeMethodInfoPtr_Select_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_TResult_0;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeMethodInfoPtr_Select_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_3_TSource_Int32_TResult_0;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeMethodInfoPtr_SelectIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_3_TSource_Int32_TResult_0;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_CombinePredicates_Private_Static_Func_2_TSource_Boolean_Func_2_TSource_Boolean_Func_2_TSource_Boolean_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_CombineSelectors_Private_Static_Func_2_TSource_TResult_Func_2_TSource_TMiddle_Func_2_TMiddle_TResult_0;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr_SelectMany_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_IEnumerable_1_TResult_0;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeMethodInfoPtr_SelectManyIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_IEnumerable_1_TResult_0;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeMethodInfoPtr_SelectMany_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_IEnumerable_1_TCollection_Func_3_TSource_TCollection_TResult_0;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeMethodInfoPtr_SelectManyIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_IEnumerable_1_TCollection_Func_3_TSource_TCollection_TResult_0;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeMethodInfoPtr_Take_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Int32_0;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeMethodInfoPtr_TakeIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Int32_0;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeMethodInfoPtr_Skip_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Int32_0;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeMethodInfoPtr_SkipIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Int32_0;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeMethodInfoPtr_Join_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TOuter_IEnumerable_1_TInner_Func_2_TOuter_TKey_Func_2_TInner_TKey_Func_3_TOuter_TInner_TResult_0;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeMethodInfoPtr_JoinIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TOuter_IEnumerable_1_TInner_Func_2_TOuter_TKey_Func_2_TInner_TKey_Func_3_TOuter_TInner_TResult_IEqualityComparer_1_TKey_0;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr_OrderBy_Public_Static_IOrderedEnumerable_1_TSource_IEnumerable_1_TSource_Func_2_TSource_TKey_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_OrderByDescending_Public_Static_IOrderedEnumerable_1_TSource_IEnumerable_1_TSource_Func_2_TSource_TKey_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_ThenBy_Public_Static_IOrderedEnumerable_1_TSource_IOrderedEnumerable_1_TSource_Func_2_TSource_TKey_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_GroupBy_Public_Static_IEnumerable_1_IGrouping_2_TKey_TSource_IEnumerable_1_TSource_Func_2_TSource_TKey_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_GroupBy_Public_Static_IEnumerable_1_IGrouping_2_TKey_TElement_IEnumerable_1_TSource_Func_2_TSource_TKey_Func_2_TSource_TElement_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_Concat_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_0;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeMethodInfoPtr_ConcatIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_0;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeMethodInfoPtr_Zip_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TFirst_IEnumerable_1_TSecond_Func_3_TFirst_TSecond_TResult_0;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeMethodInfoPtr_ZipIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TFirst_IEnumerable_1_TSecond_Func_3_TFirst_TSecond_TResult_0;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeMethodInfoPtr_Distinct_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_0;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeMethodInfoPtr_DistinctIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeMethodInfoPtr_Union_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_0;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeMethodInfoPtr_UnionIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeMethodInfoPtr_Except_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_0;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeMethodInfoPtr_Except_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeMethodInfoPtr_ExceptIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeMethodInfoPtr_SequenceEqual_Public_Static_Boolean_IEnumerable_1_TSource_IEnumerable_1_TSource_0;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeMethodInfoPtr_SequenceEqual_Public_Static_Boolean_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeMethodInfoPtr_ToArray_Public_Static_Il2CppArrayBase_1_TSource_IEnumerable_1_TSource_0;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeMethodInfoPtr_ToList_Public_Static_List_1_TSource_IEnumerable_1_TSource_0;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeMethodInfoPtr_ToDictionary_Public_Static_Dictionary_2_TKey_TSource_IEnumerable_1_TSource_Func_2_TSource_TKey_0;

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeMethodInfoPtr_ToDictionary_Public_Static_Dictionary_2_TKey_TElement_IEnumerable_1_TSource_Func_2_TSource_TKey_Func_2_TSource_TElement_0;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeMethodInfoPtr_ToDictionary_Public_Static_Dictionary_2_TKey_TElement_IEnumerable_1_TSource_Func_2_TSource_TKey_Func_2_TSource_TElement_IEqualityComparer_1_TKey_0;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeMethodInfoPtr_OfType_Public_Static_IEnumerable_1_TResult_IEnumerable_0;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeMethodInfoPtr_OfTypeIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_0;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeMethodInfoPtr_Cast_Public_Static_IEnumerable_1_TResult_IEnumerable_0;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeMethodInfoPtr_CastIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_0;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeMethodInfoPtr_First_Public_Static_TSource_IEnumerable_1_TSource_0;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeMethodInfoPtr_First_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeMethodInfoPtr_FirstOrDefault_Public_Static_TSource_IEnumerable_1_TSource_0;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeMethodInfoPtr_FirstOrDefault_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeMethodInfoPtr_Last_Public_Static_TSource_IEnumerable_1_TSource_0;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeMethodInfoPtr_LastOrDefault_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeMethodInfoPtr_Single_Public_Static_TSource_IEnumerable_1_TSource_0;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeMethodInfoPtr_Single_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeMethodInfoPtr_SingleOrDefault_Public_Static_TSource_IEnumerable_1_TSource_0;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeMethodInfoPtr_SingleOrDefault_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeMethodInfoPtr_ElementAt_Public_Static_TSource_IEnumerable_1_TSource_Int32_0;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeMethodInfoPtr_Range_Public_Static_IEnumerable_1_Int32_Int32_Int32_0;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeMethodInfoPtr_RangeIterator_Private_Static_IEnumerable_1_Int32_Int32_Int32_0;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeMethodInfoPtr_Empty_Public_Static_IEnumerable_1_TResult_0;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeMethodInfoPtr_Any_Public_Static_Boolean_IEnumerable_1_TSource_0;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeMethodInfoPtr_Any_Public_Static_Boolean_IEnumerable_1_TSource_Func_2_TSource_Boolean_0;

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeMethodInfoPtr_All_Public_Static_Boolean_IEnumerable_1_TSource_Func_2_TSource_Boolean_0;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeMethodInfoPtr_Count_Public_Static_Int32_IEnumerable_1_TSource_0;

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeMethodInfoPtr_Count_Public_Static_Int32_IEnumerable_1_TSource_Func_2_TSource_Boolean_0;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Static_Boolean_IEnumerable_1_TSource_TSource_0;

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Static_Boolean_IEnumerable_1_TSource_TSource_IEqualityComparer_1_TSource_0;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeMethodInfoPtr_Aggregate_Public_Static_TAccumulate_IEnumerable_1_TSource_TAccumulate_Func_3_TAccumulate_TSource_TAccumulate_0;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeMethodInfoPtr_Sum_Public_Static_Int32_IEnumerable_1_Int32_0;

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeMethodInfoPtr_Min_Public_Static_Int32_IEnumerable_1_Int32_0;

		// Token: 0x040000C6 RID: 198
		private static readonly IntPtr NativeMethodInfoPtr_Max_Public_Static_Int32_IEnumerable_1_Int32_0;

		// Token: 0x02000020 RID: 32
		public class Iterator<TSource> : Object
		{
			// Token: 0x06000108 RID: 264 RVA: 0x0000D73C File Offset: 0x0000B93C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848160, XrefRangeEnd = 848163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Iterator()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable.Iterator<TSource>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.Iterator<TSource>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x06000109 RID: 265 RVA: 0x0000D788 File Offset: 0x0000B988
			public unsafe virtual TSource Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.Iterator<TSource>.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_TSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TSource>(intPtr, false, true);
				}
			}

			// Token: 0x0600010A RID: 266 RVA: 0x0000D7D8 File Offset: 0x0000B9D8
			[CallerCount(0)]
			public unsafe virtual Enumerable.Iterator<TSource> Clone()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.Iterator<TSource>.NativeMethodInfoPtr_Clone_Public_Abstract_Virtual_New_Iterator_1_TSource_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Enumerable.Iterator<TSource>>(intPtr3) : null;
			}

			// Token: 0x0600010B RID: 267 RVA: 0x0000D83C File Offset: 0x0000BA3C
			[CallerCount(0)]
			public unsafe virtual void Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.Iterator<TSource>.NativeMethodInfoPtr_Dispose_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600010C RID: 268 RVA: 0x0000D88C File Offset: 0x0000BA8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848163, XrefRangeEnd = 848165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IEnumerator<TSource> GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.Iterator<TSource>.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_TSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<TSource>>(intPtr3) : null;
			}

			// Token: 0x0600010D RID: 269 RVA: 0x0000D8E4 File Offset: 0x0000BAE4
			[CallerCount(0)]
			public unsafe virtual bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.Iterator<TSource>.NativeMethodInfoPtr_MoveNext_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600010E RID: 270 RVA: 0x0000D940 File Offset: 0x0000BB40
			[CallerCount(0)]
			public unsafe virtual IEnumerable<TResult> Select<TResult>(Func<TSource, TResult> selector)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(selector);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.Iterator<TResult>.MethodInfoStoreGeneric_Select_Public_Abstract_Virtual_New_IEnumerable_1_TResult_Func_2_TSource_TResult_0.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
				}
			}

			// Token: 0x0600010F RID: 271 RVA: 0x0000D9B8 File Offset: 0x0000BBB8
			[CallerCount(0)]
			public unsafe virtual IEnumerable<TSource> Where(Func<TSource, bool> predicate)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(predicate);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.Iterator<TSource>.NativeMethodInfoPtr_Where_Public_Abstract_Virtual_New_IEnumerable_1_TSource_Func_2_TSource_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr3) : null;
				}
			}

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x06000110 RID: 272 RVA: 0x0000DA30 File Offset: 0x0000BC30
			public unsafe virtual Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848165, XrefRangeEnd = 848167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.Iterator<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000111 RID: 273 RVA: 0x0000DA88 File Offset: 0x0000BC88
			[CallerCount(0)]
			public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.Iterator<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06000112 RID: 274 RVA: 0x0000DAE0 File Offset: 0x0000BCE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848167, XrefRangeEnd = 848367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.Iterator<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000113 RID: 275 RVA: 0x0000DB24 File Offset: 0x0000BD24
			// Note: this type is marked as 'beforefieldinit'.
			static Iterator()
			{
				Il2CppClassPointerStore<Enumerable.Iterator<TSource>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "Iterator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable.Iterator<TSource>>.NativeClassPtr);
				Enumerable.Iterator<TSource>.NativeFieldInfoPtr_threadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.Iterator<TSource>>.NativeClassPtr, "threadId");
				Enumerable.Iterator<TSource>.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.Iterator<TSource>>.NativeClassPtr, "state");
				Enumerable.Iterator<TSource>.NativeFieldInfoPtr_current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.Iterator<TSource>>.NativeClassPtr, "current");
				Enumerable.Iterator<TSource>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.Iterator<TSource>>.NativeClassPtr, 100663472);
				Enumerable.Iterator<TSource>.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.Iterator<TSource>>.NativeClassPtr, 100663473);
				Enumerable.Iterator<TSource>.NativeMethodInfoPtr_Clone_Public_Abstract_Virtual_New_Iterator_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.Iterator<TSource>>.NativeClassPtr, 100663474);
				Enumerable.Iterator<TSource>.NativeMethodInfoPtr_Dispose_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.Iterator<TSource>>.NativeClassPtr, 100663475);
				Enumerable.Iterator<TSource>.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.Iterator<TSource>>.NativeClassPtr, 100663476);
				Enumerable.Iterator<TSource>.NativeMethodInfoPtr_MoveNext_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.Iterator<TSource>>.NativeClassPtr, 100663477);
				Enumerable.Iterator<TSource>.NativeMethodInfoPtr_Select_Public_Abstract_Virtual_New_IEnumerable_1_TResult_Func_2_TSource_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.Iterator<TSource>>.NativeClassPtr, 100663478);
				Enumerable.Iterator<TSource>.NativeMethodInfoPtr_Where_Public_Abstract_Virtual_New_IEnumerable_1_TSource_Func_2_TSource_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.Iterator<TSource>>.NativeClassPtr, 100663479);
				Enumerable.Iterator<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.Iterator<TSource>>.NativeClassPtr, 100663480);
				Enumerable.Iterator<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.Iterator<TSource>>.NativeClassPtr, 100663481);
				Enumerable.Iterator<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.Iterator<TSource>>.NativeClassPtr, 100663482);
			}

			// Token: 0x06000114 RID: 276 RVA: 0x00002075 File Offset: 0x00000275
			public Iterator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x06000115 RID: 277 RVA: 0x0000DCA4 File Offset: 0x0000BEA4
			// (set) Token: 0x06000116 RID: 278 RVA: 0x0000DCCC File Offset: 0x0000BECC
			public unsafe int threadId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.Iterator<TSource>.NativeFieldInfoPtr_threadId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.Iterator<TSource>.NativeFieldInfoPtr_threadId)) = value;
				}
			}

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x06000117 RID: 279 RVA: 0x0000DCF0 File Offset: 0x0000BEF0
			// (set) Token: 0x06000118 RID: 280 RVA: 0x0000DD18 File Offset: 0x0000BF18
			public unsafe int state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.Iterator<TSource>.NativeFieldInfoPtr_state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.Iterator<TSource>.NativeFieldInfoPtr_state)) = value;
				}
			}

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x06000119 RID: 281 RVA: 0x0000DD3C File Offset: 0x0000BF3C
			// (set) Token: 0x0600011A RID: 282 RVA: 0x0000DD68 File Offset: 0x0000BF68
			public unsafe TSource current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.Iterator<TSource>.NativeFieldInfoPtr_current);
					return IL2CPP.PointerToValueGeneric<TSource>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.Iterator<TSource>.NativeFieldInfoPtr_current);
					Type typeFromHandle = typeof(TSource);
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

			// Token: 0x040000C7 RID: 199
			private static readonly IntPtr NativeFieldInfoPtr_threadId;

			// Token: 0x040000C8 RID: 200
			private static readonly IntPtr NativeFieldInfoPtr_state;

			// Token: 0x040000C9 RID: 201
			private static readonly IntPtr NativeFieldInfoPtr_current;

			// Token: 0x040000CA RID: 202
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040000CB RID: 203
			private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_TSource_0;

			// Token: 0x040000CC RID: 204
			private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Abstract_Virtual_New_Iterator_1_TSource_0;

			// Token: 0x040000CD RID: 205
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_New_Void_0;

			// Token: 0x040000CE RID: 206
			private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_TSource_0;

			// Token: 0x040000CF RID: 207
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Abstract_Virtual_New_Boolean_0;

			// Token: 0x040000D0 RID: 208
			private static readonly IntPtr NativeMethodInfoPtr_Select_Public_Abstract_Virtual_New_IEnumerable_1_TResult_Func_2_TSource_TResult_0;

			// Token: 0x040000D1 RID: 209
			private static readonly IntPtr NativeMethodInfoPtr_Where_Public_Abstract_Virtual_New_IEnumerable_1_TSource_Func_2_TSource_Boolean_0;

			// Token: 0x040000D2 RID: 210
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040000D3 RID: 211
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

			// Token: 0x040000D4 RID: 212
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x02000021 RID: 33
			private sealed class MethodInfoStoreGeneric_Select_Public_Abstract_Virtual_New_IEnumerable_1_TResult_Func_2_TSource_TResult_0
			{
				// Token: 0x040000D5 RID: 213
				internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.Iterator<TResult>.NativeMethodInfoPtr_Select_Public_Abstract_Virtual_New_IEnumerable_1_TResult_Func_2_TSource_TResult_0, Il2CppClassPointerStore<Enumerable.Iterator<TResult>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
			}
		}

		// Token: 0x02000022 RID: 34
		public class WhereEnumerableIterator<TSource> : Enumerable.Iterator<TSource>
		{
			// Token: 0x0600011C RID: 284 RVA: 0x0000DE78 File Offset: 0x0000C078
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848367, XrefRangeEnd = 848373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WhereEnumerableIterator(IEnumerable<TSource> source, Func<TSource, bool> predicate)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable.WhereEnumerableIterator<TSource>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.WhereEnumerableIterator<TSource>.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_TSource_Func_2_TSource_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600011D RID: 285 RVA: 0x0000DEF4 File Offset: 0x0000C0F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848373, XrefRangeEnd = 848375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Enumerable.Iterator<TSource> Clone()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereEnumerableIterator<TSource>.NativeMethodInfoPtr_Clone_Public_Virtual_Iterator_1_TSource_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Enumerable.Iterator<TSource>>(intPtr3) : null;
			}

			// Token: 0x0600011E RID: 286 RVA: 0x0000DF58 File Offset: 0x0000C158
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848375, XrefRangeEnd = 848471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereEnumerableIterator<TSource>.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600011F RID: 287 RVA: 0x0000DFA8 File Offset: 0x0000C1A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848471, XrefRangeEnd = 848483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereEnumerableIterator<TSource>.NativeMethodInfoPtr_MoveNext_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000120 RID: 288 RVA: 0x0000E004 File Offset: 0x0000C204
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848483, XrefRangeEnd = 848485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override IEnumerable<TResult> Select<TResult>(Func<TSource, TResult> selector)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(selector);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereEnumerableIterator<TResult>.MethodInfoStoreGeneric_Select_Public_Virtual_IEnumerable_1_TResult_Func_2_TSource_TResult_0.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
				}
			}

			// Token: 0x06000121 RID: 289 RVA: 0x0000E07C File Offset: 0x0000C27C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848485, XrefRangeEnd = 848487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override IEnumerable<TSource> Where(Func<TSource, bool> predicate)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(predicate);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereEnumerableIterator<TSource>.NativeMethodInfoPtr_Where_Public_Virtual_IEnumerable_1_TSource_Func_2_TSource_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr3) : null;
				}
			}

			// Token: 0x06000122 RID: 290 RVA: 0x0000E0F4 File Offset: 0x0000C2F4
			// Note: this type is marked as 'beforefieldinit'.
			static WhereEnumerableIterator()
			{
				Il2CppClassPointerStore<Enumerable.WhereEnumerableIterator<TSource>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "WhereEnumerableIterator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable.WhereEnumerableIterator<TSource>>.NativeClassPtr);
				Enumerable.WhereEnumerableIterator<TSource>.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.WhereEnumerableIterator<TSource>>.NativeClassPtr, "source");
				Enumerable.WhereEnumerableIterator<TSource>.NativeFieldInfoPtr_predicate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.WhereEnumerableIterator<TSource>>.NativeClassPtr, "predicate");
				Enumerable.WhereEnumerableIterator<TSource>.NativeFieldInfoPtr_enumerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.WhereEnumerableIterator<TSource>>.NativeClassPtr, "enumerator");
				Enumerable.WhereEnumerableIterator<TSource>.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_TSource_Func_2_TSource_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereEnumerableIterator<TSource>>.NativeClassPtr, 100663483);
				Enumerable.WhereEnumerableIterator<TSource>.NativeMethodInfoPtr_Clone_Public_Virtual_Iterator_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereEnumerableIterator<TSource>>.NativeClassPtr, 100663484);
				Enumerable.WhereEnumerableIterator<TSource>.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereEnumerableIterator<TSource>>.NativeClassPtr, 100663485);
				Enumerable.WhereEnumerableIterator<TSource>.NativeMethodInfoPtr_MoveNext_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereEnumerableIterator<TSource>>.NativeClassPtr, 100663486);
				Enumerable.WhereEnumerableIterator<TSource>.NativeMethodInfoPtr_Select_Public_Virtual_IEnumerable_1_TResult_Func_2_TSource_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereEnumerableIterator<TSource>>.NativeClassPtr, 100663487);
				Enumerable.WhereEnumerableIterator<TSource>.NativeMethodInfoPtr_Where_Public_Virtual_IEnumerable_1_TSource_Func_2_TSource_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereEnumerableIterator<TSource>>.NativeClassPtr, 100663488);
			}

			// Token: 0x06000123 RID: 291 RVA: 0x0000E20E File Offset: 0x0000C40E
			public WhereEnumerableIterator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x06000124 RID: 292 RVA: 0x0000E218 File Offset: 0x0000C418
			// (set) Token: 0x06000125 RID: 293 RVA: 0x0000E24C File Offset: 0x0000C44C
			public unsafe IEnumerable<TSource> source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereEnumerableIterator<TSource>.NativeFieldInfoPtr_source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereEnumerableIterator<TSource>.NativeFieldInfoPtr_source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x06000126 RID: 294 RVA: 0x0000E274 File Offset: 0x0000C474
			// (set) Token: 0x06000127 RID: 295 RVA: 0x0000E2A8 File Offset: 0x0000C4A8
			public unsafe Func<TSource, bool> predicate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereEnumerableIterator<TSource>.NativeFieldInfoPtr_predicate);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereEnumerableIterator<TSource>.NativeFieldInfoPtr_predicate), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000023 RID: 35
			// (get) Token: 0x06000128 RID: 296 RVA: 0x0000E2D0 File Offset: 0x0000C4D0
			// (set) Token: 0x06000129 RID: 297 RVA: 0x0000E304 File Offset: 0x0000C504
			public unsafe IEnumerator<TSource> enumerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereEnumerableIterator<TSource>.NativeFieldInfoPtr_enumerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereEnumerableIterator<TSource>.NativeFieldInfoPtr_enumerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000D6 RID: 214
			private static readonly IntPtr NativeFieldInfoPtr_source;

			// Token: 0x040000D7 RID: 215
			private static readonly IntPtr NativeFieldInfoPtr_predicate;

			// Token: 0x040000D8 RID: 216
			private static readonly IntPtr NativeFieldInfoPtr_enumerator;

			// Token: 0x040000D9 RID: 217
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_TSource_Func_2_TSource_Boolean_0;

			// Token: 0x040000DA RID: 218
			private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_Iterator_1_TSource_0;

			// Token: 0x040000DB RID: 219
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0;

			// Token: 0x040000DC RID: 220
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Boolean_0;

			// Token: 0x040000DD RID: 221
			private static readonly IntPtr NativeMethodInfoPtr_Select_Public_Virtual_IEnumerable_1_TResult_Func_2_TSource_TResult_0;

			// Token: 0x040000DE RID: 222
			private static readonly IntPtr NativeMethodInfoPtr_Where_Public_Virtual_IEnumerable_1_TSource_Func_2_TSource_Boolean_0;

			// Token: 0x02000023 RID: 35
			private sealed class MethodInfoStoreGeneric_Select_Public_Virtual_IEnumerable_1_TResult_Func_2_TSource_TResult_0
			{
				// Token: 0x040000DF RID: 223
				internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.WhereEnumerableIterator<TResult>.NativeMethodInfoPtr_Select_Public_Virtual_IEnumerable_1_TResult_Func_2_TSource_TResult_0, Il2CppClassPointerStore<Enumerable.WhereEnumerableIterator<TResult>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
			}
		}

		// Token: 0x02000024 RID: 36
		public class WhereArrayIterator<TSource> : Enumerable.Iterator<TSource>
		{
			// Token: 0x0600012B RID: 299 RVA: 0x0000E380 File Offset: 0x0000C580
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WhereArrayIterator(Il2CppArrayBase<TSource> source, Func<TSource, bool> predicate)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable.WhereArrayIterator<TSource>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.WhereArrayIterator<TSource>.NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_TSource_Func_2_TSource_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600012C RID: 300 RVA: 0x0000E3FC File Offset: 0x0000C5FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Enumerable.Iterator<TSource> Clone()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereArrayIterator<TSource>.NativeMethodInfoPtr_Clone_Public_Virtual_Iterator_1_TSource_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Enumerable.Iterator<TSource>>(intPtr3) : null;
			}

			// Token: 0x0600012D RID: 301 RVA: 0x0000E460 File Offset: 0x0000C660
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848487, XrefRangeEnd = 848488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereArrayIterator<TSource>.NativeMethodInfoPtr_MoveNext_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600012E RID: 302 RVA: 0x0000E4BC File Offset: 0x0000C6BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override IEnumerable<TResult> Select<TResult>(Func<TSource, TResult> selector)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(selector);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereArrayIterator<TResult>.MethodInfoStoreGeneric_Select_Public_Virtual_IEnumerable_1_TResult_Func_2_TSource_TResult_0.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
				}
			}

			// Token: 0x0600012F RID: 303 RVA: 0x0000E534 File Offset: 0x0000C734
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848488, XrefRangeEnd = 848490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override IEnumerable<TSource> Where(Func<TSource, bool> predicate)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(predicate);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereArrayIterator<TSource>.NativeMethodInfoPtr_Where_Public_Virtual_IEnumerable_1_TSource_Func_2_TSource_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr3) : null;
				}
			}

			// Token: 0x06000130 RID: 304 RVA: 0x0000E5AC File Offset: 0x0000C7AC
			// Note: this type is marked as 'beforefieldinit'.
			static WhereArrayIterator()
			{
				Il2CppClassPointerStore<Enumerable.WhereArrayIterator<TSource>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "WhereArrayIterator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable.WhereArrayIterator<TSource>>.NativeClassPtr);
				Enumerable.WhereArrayIterator<TSource>.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.WhereArrayIterator<TSource>>.NativeClassPtr, "source");
				Enumerable.WhereArrayIterator<TSource>.NativeFieldInfoPtr_predicate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.WhereArrayIterator<TSource>>.NativeClassPtr, "predicate");
				Enumerable.WhereArrayIterator<TSource>.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.WhereArrayIterator<TSource>>.NativeClassPtr, "index");
				Enumerable.WhereArrayIterator<TSource>.NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_TSource_Func_2_TSource_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereArrayIterator<TSource>>.NativeClassPtr, 100663489);
				Enumerable.WhereArrayIterator<TSource>.NativeMethodInfoPtr_Clone_Public_Virtual_Iterator_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereArrayIterator<TSource>>.NativeClassPtr, 100663490);
				Enumerable.WhereArrayIterator<TSource>.NativeMethodInfoPtr_MoveNext_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereArrayIterator<TSource>>.NativeClassPtr, 100663491);
				Enumerable.WhereArrayIterator<TSource>.NativeMethodInfoPtr_Select_Public_Virtual_IEnumerable_1_TResult_Func_2_TSource_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereArrayIterator<TSource>>.NativeClassPtr, 100663492);
				Enumerable.WhereArrayIterator<TSource>.NativeMethodInfoPtr_Where_Public_Virtual_IEnumerable_1_TSource_Func_2_TSource_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereArrayIterator<TSource>>.NativeClassPtr, 100663493);
			}

			// Token: 0x06000131 RID: 305 RVA: 0x0000E20E File Offset: 0x0000C40E
			public WhereArrayIterator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x06000132 RID: 306 RVA: 0x0000E6B4 File Offset: 0x0000C8B4
			// (set) Token: 0x06000133 RID: 307 RVA: 0x0000E6DD File Offset: 0x0000C8DD
			public unsafe Il2CppArrayBase<TSource> source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereArrayIterator<TSource>.NativeFieldInfoPtr_source);
					return Il2CppArrayBase<TSource>.WrapNativeGenericArrayPointer(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereArrayIterator<TSource>.NativeFieldInfoPtr_source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x06000134 RID: 308 RVA: 0x0000E704 File Offset: 0x0000C904
			// (set) Token: 0x06000135 RID: 309 RVA: 0x0000E738 File Offset: 0x0000C938
			public unsafe Func<TSource, bool> predicate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereArrayIterator<TSource>.NativeFieldInfoPtr_predicate);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereArrayIterator<TSource>.NativeFieldInfoPtr_predicate), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000026 RID: 38
			// (get) Token: 0x06000136 RID: 310 RVA: 0x0000E760 File Offset: 0x0000C960
			// (set) Token: 0x06000137 RID: 311 RVA: 0x0000E788 File Offset: 0x0000C988
			public unsafe int index
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereArrayIterator<TSource>.NativeFieldInfoPtr_index);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereArrayIterator<TSource>.NativeFieldInfoPtr_index)) = value;
				}
			}

			// Token: 0x040000E0 RID: 224
			private static readonly IntPtr NativeFieldInfoPtr_source;

			// Token: 0x040000E1 RID: 225
			private static readonly IntPtr NativeFieldInfoPtr_predicate;

			// Token: 0x040000E2 RID: 226
			private static readonly IntPtr NativeFieldInfoPtr_index;

			// Token: 0x040000E3 RID: 227
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_TSource_Func_2_TSource_Boolean_0;

			// Token: 0x040000E4 RID: 228
			private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_Iterator_1_TSource_0;

			// Token: 0x040000E5 RID: 229
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Boolean_0;

			// Token: 0x040000E6 RID: 230
			private static readonly IntPtr NativeMethodInfoPtr_Select_Public_Virtual_IEnumerable_1_TResult_Func_2_TSource_TResult_0;

			// Token: 0x040000E7 RID: 231
			private static readonly IntPtr NativeMethodInfoPtr_Where_Public_Virtual_IEnumerable_1_TSource_Func_2_TSource_Boolean_0;

			// Token: 0x02000025 RID: 37
			private sealed class MethodInfoStoreGeneric_Select_Public_Virtual_IEnumerable_1_TResult_Func_2_TSource_TResult_0
			{
				// Token: 0x040000E8 RID: 232
				internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.WhereArrayIterator<TResult>.NativeMethodInfoPtr_Select_Public_Virtual_IEnumerable_1_TResult_Func_2_TSource_TResult_0, Il2CppClassPointerStore<Enumerable.WhereArrayIterator<TResult>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
			}
		}

		// Token: 0x02000026 RID: 38
		public class WhereListIterator<TSource> : Enumerable.Iterator<TSource>
		{
			// Token: 0x06000139 RID: 313 RVA: 0x0000E800 File Offset: 0x0000CA00
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WhereListIterator(List<TSource> source, Func<TSource, bool> predicate)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable.WhereListIterator<TSource>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.WhereListIterator<TSource>.NativeMethodInfoPtr__ctor_Public_Void_List_1_TSource_Func_2_TSource_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600013A RID: 314 RVA: 0x0000E87C File Offset: 0x0000CA7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Enumerable.Iterator<TSource> Clone()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereListIterator<TSource>.NativeMethodInfoPtr_Clone_Public_Virtual_Iterator_1_TSource_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Enumerable.Iterator<TSource>>(intPtr3) : null;
			}

			// Token: 0x0600013B RID: 315 RVA: 0x0000E8E0 File Offset: 0x0000CAE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848490, XrefRangeEnd = 848494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereListIterator<TSource>.NativeMethodInfoPtr_MoveNext_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600013C RID: 316 RVA: 0x0000E93C File Offset: 0x0000CB3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override IEnumerable<TResult> Select<TResult>(Func<TSource, TResult> selector)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(selector);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereListIterator<TResult>.MethodInfoStoreGeneric_Select_Public_Virtual_IEnumerable_1_TResult_Func_2_TSource_TResult_0.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
				}
			}

			// Token: 0x0600013D RID: 317 RVA: 0x0000E9B4 File Offset: 0x0000CBB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848494, XrefRangeEnd = 848496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override IEnumerable<TSource> Where(Func<TSource, bool> predicate)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(predicate);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereListIterator<TSource>.NativeMethodInfoPtr_Where_Public_Virtual_IEnumerable_1_TSource_Func_2_TSource_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr3) : null;
				}
			}

			// Token: 0x0600013E RID: 318 RVA: 0x0000EA2C File Offset: 0x0000CC2C
			// Note: this type is marked as 'beforefieldinit'.
			static WhereListIterator()
			{
				Il2CppClassPointerStore<Enumerable.WhereListIterator<TSource>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "WhereListIterator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable.WhereListIterator<TSource>>.NativeClassPtr);
				Enumerable.WhereListIterator<TSource>.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.WhereListIterator<TSource>>.NativeClassPtr, "source");
				Enumerable.WhereListIterator<TSource>.NativeFieldInfoPtr_predicate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.WhereListIterator<TSource>>.NativeClassPtr, "predicate");
				Enumerable.WhereListIterator<TSource>.NativeFieldInfoPtr_enumerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.WhereListIterator<TSource>>.NativeClassPtr, "enumerator");
				Enumerable.WhereListIterator<TSource>.NativeMethodInfoPtr__ctor_Public_Void_List_1_TSource_Func_2_TSource_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereListIterator<TSource>>.NativeClassPtr, 100663494);
				Enumerable.WhereListIterator<TSource>.NativeMethodInfoPtr_Clone_Public_Virtual_Iterator_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereListIterator<TSource>>.NativeClassPtr, 100663495);
				Enumerable.WhereListIterator<TSource>.NativeMethodInfoPtr_MoveNext_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereListIterator<TSource>>.NativeClassPtr, 100663496);
				Enumerable.WhereListIterator<TSource>.NativeMethodInfoPtr_Select_Public_Virtual_IEnumerable_1_TResult_Func_2_TSource_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereListIterator<TSource>>.NativeClassPtr, 100663497);
				Enumerable.WhereListIterator<TSource>.NativeMethodInfoPtr_Where_Public_Virtual_IEnumerable_1_TSource_Func_2_TSource_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereListIterator<TSource>>.NativeClassPtr, 100663498);
			}

			// Token: 0x0600013F RID: 319 RVA: 0x0000E20E File Offset: 0x0000C40E
			public WhereListIterator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000027 RID: 39
			// (get) Token: 0x06000140 RID: 320 RVA: 0x0000EB34 File Offset: 0x0000CD34
			// (set) Token: 0x06000141 RID: 321 RVA: 0x0000EB68 File Offset: 0x0000CD68
			public unsafe List<TSource> source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereListIterator<TSource>.NativeFieldInfoPtr_source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereListIterator<TSource>.NativeFieldInfoPtr_source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000028 RID: 40
			// (get) Token: 0x06000142 RID: 322 RVA: 0x0000EB90 File Offset: 0x0000CD90
			// (set) Token: 0x06000143 RID: 323 RVA: 0x0000EBC4 File Offset: 0x0000CDC4
			public unsafe Func<TSource, bool> predicate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereListIterator<TSource>.NativeFieldInfoPtr_predicate);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereListIterator<TSource>.NativeFieldInfoPtr_predicate), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000029 RID: 41
			// (get) Token: 0x06000144 RID: 324 RVA: 0x0000EBEC File Offset: 0x0000CDEC
			// (set) Token: 0x06000145 RID: 325 RVA: 0x0000EC20 File Offset: 0x0000CE20
			public unsafe List<TSource>.Enumerator enumerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereListIterator<TSource>.NativeFieldInfoPtr_enumerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TSource>.Enumerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereListIterator<TSource>.NativeFieldInfoPtr_enumerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000E9 RID: 233
			private static readonly IntPtr NativeFieldInfoPtr_source;

			// Token: 0x040000EA RID: 234
			private static readonly IntPtr NativeFieldInfoPtr_predicate;

			// Token: 0x040000EB RID: 235
			private static readonly IntPtr NativeFieldInfoPtr_enumerator;

			// Token: 0x040000EC RID: 236
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_List_1_TSource_Func_2_TSource_Boolean_0;

			// Token: 0x040000ED RID: 237
			private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_Iterator_1_TSource_0;

			// Token: 0x040000EE RID: 238
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Boolean_0;

			// Token: 0x040000EF RID: 239
			private static readonly IntPtr NativeMethodInfoPtr_Select_Public_Virtual_IEnumerable_1_TResult_Func_2_TSource_TResult_0;

			// Token: 0x040000F0 RID: 240
			private static readonly IntPtr NativeMethodInfoPtr_Where_Public_Virtual_IEnumerable_1_TSource_Func_2_TSource_Boolean_0;

			// Token: 0x02000027 RID: 39
			private sealed class MethodInfoStoreGeneric_Select_Public_Virtual_IEnumerable_1_TResult_Func_2_TSource_TResult_0
			{
				// Token: 0x040000F1 RID: 241
				internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.WhereListIterator<TResult>.NativeMethodInfoPtr_Select_Public_Virtual_IEnumerable_1_TResult_Func_2_TSource_TResult_0, Il2CppClassPointerStore<Enumerable.WhereListIterator<TResult>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
			}
		}

		// Token: 0x02000028 RID: 40
		public class WhereSelectEnumerableIterator<TSource, TResult> : Enumerable.Iterator<TResult>
		{
			// Token: 0x06000147 RID: 327 RVA: 0x0000EC9C File Offset: 0x0000CE9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848496, XrefRangeEnd = 848501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WhereSelectEnumerableIterator(IEnumerable<TSource> source, Func<TSource, bool> predicate, Func<TSource, TResult> selector)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable.WhereSelectEnumerableIterator<TSource, TResult>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(selector);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_TSource_Func_2_TSource_Boolean_Func_2_TSource_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000148 RID: 328 RVA: 0x0000ED30 File Offset: 0x0000CF30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848501, XrefRangeEnd = 848503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Enumerable.Iterator<TResult> Clone()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeMethodInfoPtr_Clone_Public_Virtual_Iterator_1_TResult_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Enumerable.Iterator<TResult>>(intPtr3) : null;
			}

			// Token: 0x06000149 RID: 329 RVA: 0x0000ED94 File Offset: 0x0000CF94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848503, XrefRangeEnd = 848647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600014A RID: 330 RVA: 0x0000EDE4 File Offset: 0x0000CFE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848647, XrefRangeEnd = 848659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeMethodInfoPtr_MoveNext_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600014B RID: 331 RVA: 0x0000EE40 File Offset: 0x0000D040
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848659, XrefRangeEnd = 848661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector)
			{
				/*
An exception occurred when decompiling this method (0600014B)

ICSharpCode.Decompiler.DecompilerException: Error decompiling Il2CppSystem.Collections.Generic.IEnumerable`1<TResult2> Il2CppSystem.Linq.Enumerable/WhereSelectEnumerableIterator`2::Select<TResult2>(Il2CppSystem.Func`2<TResult,TResult2>)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'count')
   at System.Collections.Generic.List`1.GetRange(Int32 index, Int32 count)
   at ICSharpCode.Decompiler.Ast.AstBuilder.ApplyTypeArgumentsTo(AstType baseType, List`1 typeArguments) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 947
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(TypeSig type, IHasCustomAttribute typeAttributes, Int32& typeIndex, ConvertTypeOptions options, Int32 depth, StringBuilder sb) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 712
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(ITypeDefOrRef type, IHasCustomAttribute typeAttributes, Int32& typeIndex, ConvertTypeOptions options, Int32 depth, StringBuilder sb) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 817
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(ITypeDefOrRef type, StringBuilder sb, IHasCustomAttribute typeAttributes, ConvertTypeOptions options) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 666
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformByteCode(ILExpression byteCode) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 874
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformExpression(ILExpression expr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 407
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformByteCode(ILExpression byteCode) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 488
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformExpression(ILExpression expr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 407
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformByteCode(ILExpression byteCode) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 488
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformExpression(ILExpression expr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 407
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformByteCode(ILExpression byteCode) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 488
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformExpression(ILExpression expr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 407
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformNode(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 268
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformBlock(ILBlock block) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 252
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 150
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 88
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 92
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1686
*/;
			}

			// Token: 0x0600014C RID: 332 RVA: 0x0000EEB8 File Offset: 0x0000D0B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848661, XrefRangeEnd = 848663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override IEnumerable<TResult> Where(Func<TResult, bool> predicate)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(predicate);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeMethodInfoPtr_Where_Public_Virtual_IEnumerable_1_TResult_Func_2_TResult_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
				}
			}

			// Token: 0x0600014D RID: 333 RVA: 0x0000EF30 File Offset: 0x0000D130
			// Note: this type is marked as 'beforefieldinit'.
			static WhereSelectEnumerableIterator()
			{
				Il2CppClassPointerStore<Enumerable.WhereSelectEnumerableIterator<TSource, TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "WhereSelectEnumerableIterator`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable.WhereSelectEnumerableIterator<TSource, TResult>>.NativeClassPtr);
				Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.WhereSelectEnumerableIterator<TSource, TResult>>.NativeClassPtr, "source");
				Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeFieldInfoPtr_predicate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.WhereSelectEnumerableIterator<TSource, TResult>>.NativeClassPtr, "predicate");
				Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeFieldInfoPtr_selector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.WhereSelectEnumerableIterator<TSource, TResult>>.NativeClassPtr, "selector");
				Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeFieldInfoPtr_enumerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.WhereSelectEnumerableIterator<TSource, TResult>>.NativeClassPtr, "enumerator");
				Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_TSource_Func_2_TSource_Boolean_Func_2_TSource_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereSelectEnumerableIterator<TSource, TResult>>.NativeClassPtr, 100663499);
				Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeMethodInfoPtr_Clone_Public_Virtual_Iterator_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereSelectEnumerableIterator<TSource, TResult>>.NativeClassPtr, 100663500);
				Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereSelectEnumerableIterator<TSource, TResult>>.NativeClassPtr, 100663501);
				Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeMethodInfoPtr_MoveNext_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereSelectEnumerableIterator<TSource, TResult>>.NativeClassPtr, 100663502);
				Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeMethodInfoPtr_Select_Public_Virtual_IEnumerable_1_TResult2_Func_2_TResult_TResult2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereSelectEnumerableIterator<TSource, TResult>>.NativeClassPtr, 100663503);
				Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeMethodInfoPtr_Where_Public_Virtual_IEnumerable_1_TResult_Func_2_TResult_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereSelectEnumerableIterator<TSource, TResult>>.NativeClassPtr, 100663504);
			}

			// Token: 0x0600014E RID: 334 RVA: 0x0000F070 File Offset: 0x0000D270
			public WhereSelectEnumerableIterator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700002A RID: 42
			// (get) Token: 0x0600014F RID: 335 RVA: 0x0000F07C File Offset: 0x0000D27C
			// (set) Token: 0x06000150 RID: 336 RVA: 0x0000F0B0 File Offset: 0x0000D2B0
			public unsafe IEnumerable<TSource> source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeFieldInfoPtr_source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeFieldInfoPtr_source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002B RID: 43
			// (get) Token: 0x06000151 RID: 337 RVA: 0x0000F0D8 File Offset: 0x0000D2D8
			// (set) Token: 0x06000152 RID: 338 RVA: 0x0000F10C File Offset: 0x0000D30C
			public unsafe Func<TSource, bool> predicate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeFieldInfoPtr_predicate);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeFieldInfoPtr_predicate), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002C RID: 44
			// (get) Token: 0x06000153 RID: 339 RVA: 0x0000F134 File Offset: 0x0000D334
			// (set) Token: 0x06000154 RID: 340 RVA: 0x0000F168 File Offset: 0x0000D368
			public unsafe Func<TSource, TResult> selector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeFieldInfoPtr_selector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeFieldInfoPtr_selector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002D RID: 45
			// (get) Token: 0x06000155 RID: 341 RVA: 0x0000F190 File Offset: 0x0000D390
			// (set) Token: 0x06000156 RID: 342 RVA: 0x0000F1C4 File Offset: 0x0000D3C4
			public unsafe IEnumerator<TSource> enumerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeFieldInfoPtr_enumerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectEnumerableIterator<TSource, TResult>.NativeFieldInfoPtr_enumerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000F2 RID: 242
			private static readonly IntPtr NativeFieldInfoPtr_source;

			// Token: 0x040000F3 RID: 243
			private static readonly IntPtr NativeFieldInfoPtr_predicate;

			// Token: 0x040000F4 RID: 244
			private static readonly IntPtr NativeFieldInfoPtr_selector;

			// Token: 0x040000F5 RID: 245
			private static readonly IntPtr NativeFieldInfoPtr_enumerator;

			// Token: 0x040000F6 RID: 246
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_TSource_Func_2_TSource_Boolean_Func_2_TSource_TResult_0;

			// Token: 0x040000F7 RID: 247
			private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_Iterator_1_TResult_0;

			// Token: 0x040000F8 RID: 248
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0;

			// Token: 0x040000F9 RID: 249
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Boolean_0;

			// Token: 0x040000FA RID: 250
			private static readonly IntPtr NativeMethodInfoPtr_Select_Public_Virtual_IEnumerable_1_TResult2_Func_2_TResult_TResult2_0;

			// Token: 0x040000FB RID: 251
			private static readonly IntPtr NativeMethodInfoPtr_Where_Public_Virtual_IEnumerable_1_TResult_Func_2_TResult_Boolean_0;

			// Token: 0x02000029 RID: 41
			private sealed class MethodInfoStoreGeneric_Select_Public_Virtual_IEnumerable_1_TResult2_Func_2_TResult_TResult2_0
			{
				// Token: 0x06000157 RID: 343 RVA: 0x0000F1EC File Offset: 0x0000D3EC
				// Note: this type is marked as 'beforefieldinit'.
				static MethodInfoStoreGeneric_Select_Public_Virtual_IEnumerable_1_TResult2_Func_2_TResult_TResult2_0()
				{
					/*
An exception occurred when decompiling this method (06000157)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void Il2CppSystem.Linq.Enumerable/WhereSelectEnumerableIterator`2/MethodInfoStoreGeneric_Select_Public_Virtual_IEnumerable_1_TResult2_Func_2_TResult_TResult2_0`1::.cctor()

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'count')
   at System.Collections.Generic.List`1.GetRange(Int32 index, Int32 count)
   at ICSharpCode.Decompiler.Ast.AstBuilder.ApplyTypeArgumentsTo(AstType baseType, List`1 typeArguments) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 947
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(TypeSig type, IHasCustomAttribute typeAttributes, Int32& typeIndex, ConvertTypeOptions options, Int32 depth, StringBuilder sb) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 712
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(ITypeDefOrRef type, IHasCustomAttribute typeAttributes, Int32& typeIndex, ConvertTypeOptions options, Int32 depth, StringBuilder sb) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 817
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(ITypeDefOrRef type, StringBuilder sb, IHasCustomAttribute typeAttributes, ConvertTypeOptions options) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 666
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformByteCode(ILExpression byteCode) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 881
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformExpression(ILExpression expr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 407
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformNode(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 268
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformBlock(ILBlock block) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 252
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 150
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 88
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 92
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1686
*/;
				}

				// Token: 0x040000FC RID: 252
				internal static IntPtr Pointer;
			}
		}

		// Token: 0x0200002A RID: 42
		public class WhereSelectArrayIterator<TSource, TResult> : Enumerable.Iterator<TResult>
		{
			// Token: 0x06000158 RID: 344 RVA: 0x0000F240 File Offset: 0x0000D440
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WhereSelectArrayIterator(Il2CppArrayBase<TSource> source, Func<TSource, bool> predicate, Func<TSource, TResult> selector)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable.WhereSelectArrayIterator<TSource, TResult>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(selector);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.WhereSelectArrayIterator<TSource, TResult>.NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_TSource_Func_2_TSource_Boolean_Func_2_TSource_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000159 RID: 345 RVA: 0x0000F2D4 File Offset: 0x0000D4D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Enumerable.Iterator<TResult> Clone()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereSelectArrayIterator<TSource, TResult>.NativeMethodInfoPtr_Clone_Public_Virtual_Iterator_1_TResult_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Enumerable.Iterator<TResult>>(intPtr3) : null;
			}

			// Token: 0x0600015A RID: 346 RVA: 0x0000F338 File Offset: 0x0000D538
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848663, XrefRangeEnd = 848664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereSelectArrayIterator<TSource, TResult>.NativeMethodInfoPtr_MoveNext_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600015B RID: 347 RVA: 0x0000F394 File Offset: 0x0000D594
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector)
			{
				/*
An exception occurred when decompiling this method (0600015B)

ICSharpCode.Decompiler.DecompilerException: Error decompiling Il2CppSystem.Collections.Generic.IEnumerable`1<TResult2> Il2CppSystem.Linq.Enumerable/WhereSelectArrayIterator`2::Select<TResult2>(Il2CppSystem.Func`2<TResult,TResult2>)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'count')
   at System.Collections.Generic.List`1.GetRange(Int32 index, Int32 count)
   at ICSharpCode.Decompiler.Ast.AstBuilder.ApplyTypeArgumentsTo(AstType baseType, List`1 typeArguments) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 947
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(TypeSig type, IHasCustomAttribute typeAttributes, Int32& typeIndex, ConvertTypeOptions options, Int32 depth, StringBuilder sb) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 712
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(ITypeDefOrRef type, IHasCustomAttribute typeAttributes, Int32& typeIndex, ConvertTypeOptions options, Int32 depth, StringBuilder sb) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 817
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(ITypeDefOrRef type, StringBuilder sb, IHasCustomAttribute typeAttributes, ConvertTypeOptions options) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 666
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformByteCode(ILExpression byteCode) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 874
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformExpression(ILExpression expr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 407
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformByteCode(ILExpression byteCode) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 488
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformExpression(ILExpression expr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 407
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformByteCode(ILExpression byteCode) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 488
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformExpression(ILExpression expr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 407
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformByteCode(ILExpression byteCode) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 488
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformExpression(ILExpression expr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 407
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformNode(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 268
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformBlock(ILBlock block) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 252
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 150
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 88
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 92
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1686
*/;
			}

			// Token: 0x0600015C RID: 348 RVA: 0x0000F40C File Offset: 0x0000D60C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848664, XrefRangeEnd = 848666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override IEnumerable<TResult> Where(Func<TResult, bool> predicate)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(predicate);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereSelectArrayIterator<TSource, TResult>.NativeMethodInfoPtr_Where_Public_Virtual_IEnumerable_1_TResult_Func_2_TResult_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
				}
			}

			// Token: 0x0600015D RID: 349 RVA: 0x0000F484 File Offset: 0x0000D684
			// Note: this type is marked as 'beforefieldinit'.
			static WhereSelectArrayIterator()
			{
				Il2CppClassPointerStore<Enumerable.WhereSelectArrayIterator<TSource, TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "WhereSelectArrayIterator`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable.WhereSelectArrayIterator<TSource, TResult>>.NativeClassPtr);
				Enumerable.WhereSelectArrayIterator<TSource, TResult>.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.WhereSelectArrayIterator<TSource, TResult>>.NativeClassPtr, "source");
				Enumerable.WhereSelectArrayIterator<TSource, TResult>.NativeFieldInfoPtr_predicate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.WhereSelectArrayIterator<TSource, TResult>>.NativeClassPtr, "predicate");
				Enumerable.WhereSelectArrayIterator<TSource, TResult>.NativeFieldInfoPtr_selector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.WhereSelectArrayIterator<TSource, TResult>>.NativeClassPtr, "selector");
				Enumerable.WhereSelectArrayIterator<TSource, TResult>.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.WhereSelectArrayIterator<TSource, TResult>>.NativeClassPtr, "index");
				Enumerable.WhereSelectArrayIterator<TSource, TResult>.NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_TSource_Func_2_TSource_Boolean_Func_2_TSource_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereSelectArrayIterator<TSource, TResult>>.NativeClassPtr, 100663505);
				Enumerable.WhereSelectArrayIterator<TSource, TResult>.NativeMethodInfoPtr_Clone_Public_Virtual_Iterator_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereSelectArrayIterator<TSource, TResult>>.NativeClassPtr, 100663506);
				Enumerable.WhereSelectArrayIterator<TSource, TResult>.NativeMethodInfoPtr_MoveNext_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereSelectArrayIterator<TSource, TResult>>.NativeClassPtr, 100663507);
				Enumerable.WhereSelectArrayIterator<TSource, TResult>.NativeMethodInfoPtr_Select_Public_Virtual_IEnumerable_1_TResult2_Func_2_TResult_TResult2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereSelectArrayIterator<TSource, TResult>>.NativeClassPtr, 100663508);
				Enumerable.WhereSelectArrayIterator<TSource, TResult>.NativeMethodInfoPtr_Where_Public_Virtual_IEnumerable_1_TResult_Func_2_TResult_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereSelectArrayIterator<TSource, TResult>>.NativeClassPtr, 100663509);
			}

			// Token: 0x0600015E RID: 350 RVA: 0x0000F070 File Offset: 0x0000D270
			public WhereSelectArrayIterator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700002E RID: 46
			// (get) Token: 0x0600015F RID: 351 RVA: 0x0000F5B0 File Offset: 0x0000D7B0
			// (set) Token: 0x06000160 RID: 352 RVA: 0x0000F5D9 File Offset: 0x0000D7D9
			public unsafe Il2CppArrayBase<TSource> source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectArrayIterator<TSource, TResult>.NativeFieldInfoPtr_source);
					return Il2CppArrayBase<TSource>.WrapNativeGenericArrayPointer(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectArrayIterator<TSource, TResult>.NativeFieldInfoPtr_source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002F RID: 47
			// (get) Token: 0x06000161 RID: 353 RVA: 0x0000F600 File Offset: 0x0000D800
			// (set) Token: 0x06000162 RID: 354 RVA: 0x0000F634 File Offset: 0x0000D834
			public unsafe Func<TSource, bool> predicate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectArrayIterator<TSource, TResult>.NativeFieldInfoPtr_predicate);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectArrayIterator<TSource, TResult>.NativeFieldInfoPtr_predicate), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000030 RID: 48
			// (get) Token: 0x06000163 RID: 355 RVA: 0x0000F65C File Offset: 0x0000D85C
			// (set) Token: 0x06000164 RID: 356 RVA: 0x0000F690 File Offset: 0x0000D890
			public unsafe Func<TSource, TResult> selector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectArrayIterator<TSource, TResult>.NativeFieldInfoPtr_selector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectArrayIterator<TSource, TResult>.NativeFieldInfoPtr_selector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000031 RID: 49
			// (get) Token: 0x06000165 RID: 357 RVA: 0x0000F6B8 File Offset: 0x0000D8B8
			// (set) Token: 0x06000166 RID: 358 RVA: 0x0000F6E0 File Offset: 0x0000D8E0
			public unsafe int index
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectArrayIterator<TSource, TResult>.NativeFieldInfoPtr_index);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectArrayIterator<TSource, TResult>.NativeFieldInfoPtr_index)) = value;
				}
			}

			// Token: 0x040000FD RID: 253
			private static readonly IntPtr NativeFieldInfoPtr_source;

			// Token: 0x040000FE RID: 254
			private static readonly IntPtr NativeFieldInfoPtr_predicate;

			// Token: 0x040000FF RID: 255
			private static readonly IntPtr NativeFieldInfoPtr_selector;

			// Token: 0x04000100 RID: 256
			private static readonly IntPtr NativeFieldInfoPtr_index;

			// Token: 0x04000101 RID: 257
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_TSource_Func_2_TSource_Boolean_Func_2_TSource_TResult_0;

			// Token: 0x04000102 RID: 258
			private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_Iterator_1_TResult_0;

			// Token: 0x04000103 RID: 259
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Boolean_0;

			// Token: 0x04000104 RID: 260
			private static readonly IntPtr NativeMethodInfoPtr_Select_Public_Virtual_IEnumerable_1_TResult2_Func_2_TResult_TResult2_0;

			// Token: 0x04000105 RID: 261
			private static readonly IntPtr NativeMethodInfoPtr_Where_Public_Virtual_IEnumerable_1_TResult_Func_2_TResult_Boolean_0;

			// Token: 0x0200002B RID: 43
			private sealed class MethodInfoStoreGeneric_Select_Public_Virtual_IEnumerable_1_TResult2_Func_2_TResult_TResult2_0
			{
				// Token: 0x06000167 RID: 359 RVA: 0x0000F704 File Offset: 0x0000D904
				// Note: this type is marked as 'beforefieldinit'.
				static MethodInfoStoreGeneric_Select_Public_Virtual_IEnumerable_1_TResult2_Func_2_TResult_TResult2_0()
				{
					/*
An exception occurred when decompiling this method (06000167)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void Il2CppSystem.Linq.Enumerable/WhereSelectArrayIterator`2/MethodInfoStoreGeneric_Select_Public_Virtual_IEnumerable_1_TResult2_Func_2_TResult_TResult2_0`1::.cctor()

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'count')
   at System.Collections.Generic.List`1.GetRange(Int32 index, Int32 count)
   at ICSharpCode.Decompiler.Ast.AstBuilder.ApplyTypeArgumentsTo(AstType baseType, List`1 typeArguments) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 947
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(TypeSig type, IHasCustomAttribute typeAttributes, Int32& typeIndex, ConvertTypeOptions options, Int32 depth, StringBuilder sb) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 712
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(ITypeDefOrRef type, IHasCustomAttribute typeAttributes, Int32& typeIndex, ConvertTypeOptions options, Int32 depth, StringBuilder sb) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 817
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(ITypeDefOrRef type, StringBuilder sb, IHasCustomAttribute typeAttributes, ConvertTypeOptions options) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 666
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformByteCode(ILExpression byteCode) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 881
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformExpression(ILExpression expr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 407
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformNode(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 268
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformBlock(ILBlock block) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 252
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 150
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 88
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 92
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1686
*/;
				}

				// Token: 0x04000106 RID: 262
				internal static IntPtr Pointer;
			}
		}

		// Token: 0x0200002C RID: 44
		public class WhereSelectListIterator<TSource, TResult> : Enumerable.Iterator<TResult>
		{
			// Token: 0x06000168 RID: 360 RVA: 0x0000F758 File Offset: 0x0000D958
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WhereSelectListIterator(List<TSource> source, Func<TSource, bool> predicate, Func<TSource, TResult> selector)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable.WhereSelectListIterator<TSource, TResult>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(selector);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.WhereSelectListIterator<TSource, TResult>.NativeMethodInfoPtr__ctor_Public_Void_List_1_TSource_Func_2_TSource_Boolean_Func_2_TSource_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000169 RID: 361 RVA: 0x0000F7EC File Offset: 0x0000D9EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Enumerable.Iterator<TResult> Clone()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereSelectListIterator<TSource, TResult>.NativeMethodInfoPtr_Clone_Public_Virtual_Iterator_1_TResult_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Enumerable.Iterator<TResult>>(intPtr3) : null;
			}

			// Token: 0x0600016A RID: 362 RVA: 0x0000F850 File Offset: 0x0000DA50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848666, XrefRangeEnd = 848671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereSelectListIterator<TSource, TResult>.NativeMethodInfoPtr_MoveNext_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600016B RID: 363 RVA: 0x0000F8AC File Offset: 0x0000DAAC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector)
			{
				/*
An exception occurred when decompiling this method (0600016B)

ICSharpCode.Decompiler.DecompilerException: Error decompiling Il2CppSystem.Collections.Generic.IEnumerable`1<TResult2> Il2CppSystem.Linq.Enumerable/WhereSelectListIterator`2::Select<TResult2>(Il2CppSystem.Func`2<TResult,TResult2>)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'count')
   at System.Collections.Generic.List`1.GetRange(Int32 index, Int32 count)
   at ICSharpCode.Decompiler.Ast.AstBuilder.ApplyTypeArgumentsTo(AstType baseType, List`1 typeArguments) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 947
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(TypeSig type, IHasCustomAttribute typeAttributes, Int32& typeIndex, ConvertTypeOptions options, Int32 depth, StringBuilder sb) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 712
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(ITypeDefOrRef type, IHasCustomAttribute typeAttributes, Int32& typeIndex, ConvertTypeOptions options, Int32 depth, StringBuilder sb) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 817
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(ITypeDefOrRef type, StringBuilder sb, IHasCustomAttribute typeAttributes, ConvertTypeOptions options) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 666
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformByteCode(ILExpression byteCode) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 874
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformExpression(ILExpression expr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 407
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformByteCode(ILExpression byteCode) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 488
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformExpression(ILExpression expr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 407
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformByteCode(ILExpression byteCode) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 488
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformExpression(ILExpression expr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 407
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformByteCode(ILExpression byteCode) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 488
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformExpression(ILExpression expr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 407
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformNode(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 268
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformBlock(ILBlock block) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 252
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 150
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 88
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 92
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1686
*/;
			}

			// Token: 0x0600016C RID: 364 RVA: 0x0000F924 File Offset: 0x0000DB24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848671, XrefRangeEnd = 848673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override IEnumerable<TResult> Where(Func<TResult, bool> predicate)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(predicate);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Enumerable.WhereSelectListIterator<TSource, TResult>.NativeMethodInfoPtr_Where_Public_Virtual_IEnumerable_1_TResult_Func_2_TResult_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TResult>>(intPtr3) : null;
				}
			}

			// Token: 0x0600016D RID: 365 RVA: 0x0000F99C File Offset: 0x0000DB9C
			// Note: this type is marked as 'beforefieldinit'.
			static WhereSelectListIterator()
			{
				Il2CppClassPointerStore<Enumerable.WhereSelectListIterator<TSource, TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "WhereSelectListIterator`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable.WhereSelectListIterator<TSource, TResult>>.NativeClassPtr);
				Enumerable.WhereSelectListIterator<TSource, TResult>.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.WhereSelectListIterator<TSource, TResult>>.NativeClassPtr, "source");
				Enumerable.WhereSelectListIterator<TSource, TResult>.NativeFieldInfoPtr_predicate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.WhereSelectListIterator<TSource, TResult>>.NativeClassPtr, "predicate");
				Enumerable.WhereSelectListIterator<TSource, TResult>.NativeFieldInfoPtr_selector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.WhereSelectListIterator<TSource, TResult>>.NativeClassPtr, "selector");
				Enumerable.WhereSelectListIterator<TSource, TResult>.NativeFieldInfoPtr_enumerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.WhereSelectListIterator<TSource, TResult>>.NativeClassPtr, "enumerator");
				Enumerable.WhereSelectListIterator<TSource, TResult>.NativeMethodInfoPtr__ctor_Public_Void_List_1_TSource_Func_2_TSource_Boolean_Func_2_TSource_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereSelectListIterator<TSource, TResult>>.NativeClassPtr, 100663510);
				Enumerable.WhereSelectListIterator<TSource, TResult>.NativeMethodInfoPtr_Clone_Public_Virtual_Iterator_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereSelectListIterator<TSource, TResult>>.NativeClassPtr, 100663511);
				Enumerable.WhereSelectListIterator<TSource, TResult>.NativeMethodInfoPtr_MoveNext_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereSelectListIterator<TSource, TResult>>.NativeClassPtr, 100663512);
				Enumerable.WhereSelectListIterator<TSource, TResult>.NativeMethodInfoPtr_Select_Public_Virtual_IEnumerable_1_TResult2_Func_2_TResult_TResult2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereSelectListIterator<TSource, TResult>>.NativeClassPtr, 100663513);
				Enumerable.WhereSelectListIterator<TSource, TResult>.NativeMethodInfoPtr_Where_Public_Virtual_IEnumerable_1_TResult_Func_2_TResult_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.WhereSelectListIterator<TSource, TResult>>.NativeClassPtr, 100663514);
			}

			// Token: 0x0600016E RID: 366 RVA: 0x0000F070 File Offset: 0x0000D270
			public WhereSelectListIterator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000032 RID: 50
			// (get) Token: 0x0600016F RID: 367 RVA: 0x0000FAC8 File Offset: 0x0000DCC8
			// (set) Token: 0x06000170 RID: 368 RVA: 0x0000FAFC File Offset: 0x0000DCFC
			public unsafe List<TSource> source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectListIterator<TSource, TResult>.NativeFieldInfoPtr_source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectListIterator<TSource, TResult>.NativeFieldInfoPtr_source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000033 RID: 51
			// (get) Token: 0x06000171 RID: 369 RVA: 0x0000FB24 File Offset: 0x0000DD24
			// (set) Token: 0x06000172 RID: 370 RVA: 0x0000FB58 File Offset: 0x0000DD58
			public unsafe Func<TSource, bool> predicate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectListIterator<TSource, TResult>.NativeFieldInfoPtr_predicate);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectListIterator<TSource, TResult>.NativeFieldInfoPtr_predicate), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000034 RID: 52
			// (get) Token: 0x06000173 RID: 371 RVA: 0x0000FB80 File Offset: 0x0000DD80
			// (set) Token: 0x06000174 RID: 372 RVA: 0x0000FBB4 File Offset: 0x0000DDB4
			public unsafe Func<TSource, TResult> selector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectListIterator<TSource, TResult>.NativeFieldInfoPtr_selector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectListIterator<TSource, TResult>.NativeFieldInfoPtr_selector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000035 RID: 53
			// (get) Token: 0x06000175 RID: 373 RVA: 0x0000FBDC File Offset: 0x0000DDDC
			// (set) Token: 0x06000176 RID: 374 RVA: 0x0000FC10 File Offset: 0x0000DE10
			public unsafe List<TSource>.Enumerator enumerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectListIterator<TSource, TResult>.NativeFieldInfoPtr_enumerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TSource>.Enumerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.WhereSelectListIterator<TSource, TResult>.NativeFieldInfoPtr_enumerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000107 RID: 263
			private static readonly IntPtr NativeFieldInfoPtr_source;

			// Token: 0x04000108 RID: 264
			private static readonly IntPtr NativeFieldInfoPtr_predicate;

			// Token: 0x04000109 RID: 265
			private static readonly IntPtr NativeFieldInfoPtr_selector;

			// Token: 0x0400010A RID: 266
			private static readonly IntPtr NativeFieldInfoPtr_enumerator;

			// Token: 0x0400010B RID: 267
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_List_1_TSource_Func_2_TSource_Boolean_Func_2_TSource_TResult_0;

			// Token: 0x0400010C RID: 268
			private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_Iterator_1_TResult_0;

			// Token: 0x0400010D RID: 269
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Boolean_0;

			// Token: 0x0400010E RID: 270
			private static readonly IntPtr NativeMethodInfoPtr_Select_Public_Virtual_IEnumerable_1_TResult2_Func_2_TResult_TResult2_0;

			// Token: 0x0400010F RID: 271
			private static readonly IntPtr NativeMethodInfoPtr_Where_Public_Virtual_IEnumerable_1_TResult_Func_2_TResult_Boolean_0;

			// Token: 0x0200002D RID: 45
			private sealed class MethodInfoStoreGeneric_Select_Public_Virtual_IEnumerable_1_TResult2_Func_2_TResult_TResult2_0
			{
				// Token: 0x06000177 RID: 375 RVA: 0x0000FC38 File Offset: 0x0000DE38
				// Note: this type is marked as 'beforefieldinit'.
				static MethodInfoStoreGeneric_Select_Public_Virtual_IEnumerable_1_TResult2_Func_2_TResult_TResult2_0()
				{
					/*
An exception occurred when decompiling this method (06000177)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void Il2CppSystem.Linq.Enumerable/WhereSelectListIterator`2/MethodInfoStoreGeneric_Select_Public_Virtual_IEnumerable_1_TResult2_Func_2_TResult_TResult2_0`1::.cctor()

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'count')
   at System.Collections.Generic.List`1.GetRange(Int32 index, Int32 count)
   at ICSharpCode.Decompiler.Ast.AstBuilder.ApplyTypeArgumentsTo(AstType baseType, List`1 typeArguments) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 947
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(TypeSig type, IHasCustomAttribute typeAttributes, Int32& typeIndex, ConvertTypeOptions options, Int32 depth, StringBuilder sb) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 712
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(ITypeDefOrRef type, IHasCustomAttribute typeAttributes, Int32& typeIndex, ConvertTypeOptions options, Int32 depth, StringBuilder sb) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 817
   at ICSharpCode.Decompiler.Ast.AstBuilder.ConvertType(ITypeDefOrRef type, StringBuilder sb, IHasCustomAttribute typeAttributes, ConvertTypeOptions options) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 666
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformByteCode(ILExpression byteCode) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 881
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformExpression(ILExpression expr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 407
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformNode(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 268
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformBlock(ILBlock block) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 252
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 150
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 88
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 92
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1686
*/;
				}

				// Token: 0x04000110 RID: 272
				internal static IntPtr Pointer;
			}
		}

		// Token: 0x0200002E RID: 46
		[ObfuscatedName("System.Linq.Enumerable/<WhereIterator>d__2`1")]
		public sealed class _WhereIterator_d__2<TSource> : Object
		{
			// Token: 0x06000178 RID: 376 RVA: 0x0000FC8C File Offset: 0x0000DE8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848673, XrefRangeEnd = 848675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _WhereIterator_d__2(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable._WhereIterator_d__2<TSource>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._WhereIterator_d__2<TSource>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000179 RID: 377 RVA: 0x0000FCEC File Offset: 0x0000DEEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848675, XrefRangeEnd = 848676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._WhereIterator_d__2<TSource>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600017A RID: 378 RVA: 0x0000FD30 File Offset: 0x0000DF30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848676, XrefRangeEnd = 848690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._WhereIterator_d__2<TSource>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600017B RID: 379 RVA: 0x0000FD80 File Offset: 0x0000DF80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848690, XrefRangeEnd = 848693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._WhereIterator_d__2<TSource>.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700003F RID: 63
			// (get) Token: 0x0600017C RID: 380 RVA: 0x0000FDC4 File Offset: 0x0000DFC4
			public unsafe TSource System.Collections.Generic.IEnumerator<TSource>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._WhereIterator_d__2<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TSource__get_Current_Private_Virtual_Final_New_get_TSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TSource>(intPtr, false, true);
				}
			}

			// Token: 0x0600017D RID: 381 RVA: 0x0000FE14 File Offset: 0x0000E014
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848693, XrefRangeEnd = 848699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._WhereIterator_d__2<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000040 RID: 64
			// (get) Token: 0x0600017E RID: 382 RVA: 0x0000FE58 File Offset: 0x0000E058
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848699, XrefRangeEnd = 848701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._WhereIterator_d__2<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600017F RID: 383 RVA: 0x0000FEB0 File Offset: 0x0000E0B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848701, XrefRangeEnd = 848707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<TSource> System_Collections_Generic_IEnumerable_TSource__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._WhereIterator_d__2<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TSource__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<TSource>>(intPtr3) : null;
			}

			// Token: 0x06000180 RID: 384 RVA: 0x0000FF08 File Offset: 0x0000E108
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848707, XrefRangeEnd = 848713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._WhereIterator_d__2<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06000181 RID: 385 RVA: 0x0000FF60 File Offset: 0x0000E160
			// Note: this type is marked as 'beforefieldinit'.
			static _WhereIterator_d__2()
			{
				Il2CppClassPointerStore<Enumerable._WhereIterator_d__2<TSource>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "<WhereIterator>d__2`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable._WhereIterator_d__2<TSource>>.NativeClassPtr);
				Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._WhereIterator_d__2<TSource>>.NativeClassPtr, "<>1__state");
				Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr_field_Private_TSource_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._WhereIterator_d__2<TSource>>.NativeClassPtr, "<>2__current");
				Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._WhereIterator_d__2<TSource>>.NativeClassPtr, "<>l__initialThreadId");
				Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._WhereIterator_d__2<TSource>>.NativeClassPtr, "source");
				Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr___3__source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._WhereIterator_d__2<TSource>>.NativeClassPtr, "<>3__source");
				Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr_predicate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._WhereIterator_d__2<TSource>>.NativeClassPtr, "predicate");
				Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr___3__predicate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._WhereIterator_d__2<TSource>>.NativeClassPtr, "<>3__predicate");
				Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr__index_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._WhereIterator_d__2<TSource>>.NativeClassPtr, "<index>5__2");
				Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr___7__wrap2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._WhereIterator_d__2<TSource>>.NativeClassPtr, "<>7__wrap2");
				Enumerable._WhereIterator_d__2<TSource>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._WhereIterator_d__2<TSource>>.NativeClassPtr, 100663515);
				Enumerable._WhereIterator_d__2<TSource>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._WhereIterator_d__2<TSource>>.NativeClassPtr, 100663516);
				Enumerable._WhereIterator_d__2<TSource>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._WhereIterator_d__2<TSource>>.NativeClassPtr, 100663517);
				Enumerable._WhereIterator_d__2<TSource>.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._WhereIterator_d__2<TSource>>.NativeClassPtr, 100663518);
				Enumerable._WhereIterator_d__2<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TSource__get_Current_Private_Virtual_Final_New_get_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._WhereIterator_d__2<TSource>>.NativeClassPtr, 100663519);
				Enumerable._WhereIterator_d__2<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._WhereIterator_d__2<TSource>>.NativeClassPtr, 100663520);
				Enumerable._WhereIterator_d__2<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._WhereIterator_d__2<TSource>>.NativeClassPtr, 100663521);
				Enumerable._WhereIterator_d__2<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TSource__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._WhereIterator_d__2<TSource>>.NativeClassPtr, 100663522);
				Enumerable._WhereIterator_d__2<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._WhereIterator_d__2<TSource>>.NativeClassPtr, 100663523);
			}

			// Token: 0x06000182 RID: 386 RVA: 0x00002075 File Offset: 0x00000275
			public _WhereIterator_d__2(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000036 RID: 54
			// (get) Token: 0x06000183 RID: 387 RVA: 0x00010130 File Offset: 0x0000E330
			// (set) Token: 0x06000184 RID: 388 RVA: 0x00010158 File Offset: 0x0000E358
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000037 RID: 55
			// (get) Token: 0x06000185 RID: 389 RVA: 0x0001017C File Offset: 0x0000E37C
			// (set) Token: 0x06000186 RID: 390 RVA: 0x000101A8 File Offset: 0x0000E3A8
			public unsafe TSource field_Private_TSource_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr_field_Private_TSource_0);
					return IL2CPP.PointerToValueGeneric<TSource>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr_field_Private_TSource_0);
					Type typeFromHandle = typeof(TSource);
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

			// Token: 0x17000038 RID: 56
			// (get) Token: 0x06000187 RID: 391 RVA: 0x00010264 File Offset: 0x0000E464
			// (set) Token: 0x06000188 RID: 392 RVA: 0x0001028C File Offset: 0x0000E48C
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x17000039 RID: 57
			// (get) Token: 0x06000189 RID: 393 RVA: 0x000102B0 File Offset: 0x0000E4B0
			// (set) Token: 0x0600018A RID: 394 RVA: 0x000102E4 File Offset: 0x0000E4E4
			public unsafe IEnumerable<TSource> source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr_source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr_source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700003A RID: 58
			// (get) Token: 0x0600018B RID: 395 RVA: 0x0001030C File Offset: 0x0000E50C
			// (set) Token: 0x0600018C RID: 396 RVA: 0x00010340 File Offset: 0x0000E540
			public unsafe IEnumerable<TSource> __3__source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr___3__source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr___3__source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700003B RID: 59
			// (get) Token: 0x0600018D RID: 397 RVA: 0x00010368 File Offset: 0x0000E568
			// (set) Token: 0x0600018E RID: 398 RVA: 0x0001039C File Offset: 0x0000E59C
			public unsafe Func<TSource, int, bool> predicate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr_predicate);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, int, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr_predicate), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700003C RID: 60
			// (get) Token: 0x0600018F RID: 399 RVA: 0x000103C4 File Offset: 0x0000E5C4
			// (set) Token: 0x06000190 RID: 400 RVA: 0x000103F8 File Offset: 0x0000E5F8
			public unsafe Func<TSource, int, bool> __3__predicate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr___3__predicate);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, int, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr___3__predicate), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700003D RID: 61
			// (get) Token: 0x06000191 RID: 401 RVA: 0x00010420 File Offset: 0x0000E620
			// (set) Token: 0x06000192 RID: 402 RVA: 0x00010448 File Offset: 0x0000E648
			public unsafe int _index_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr__index_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr__index_5__2)) = value;
				}
			}

			// Token: 0x1700003E RID: 62
			// (get) Token: 0x06000193 RID: 403 RVA: 0x0001046C File Offset: 0x0000E66C
			// (set) Token: 0x06000194 RID: 404 RVA: 0x000104A0 File Offset: 0x0000E6A0
			public unsafe IEnumerator<TSource> __7__wrap2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr___7__wrap2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._WhereIterator_d__2<TSource>.NativeFieldInfoPtr___7__wrap2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000111 RID: 273
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000112 RID: 274
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_TSource_0;

			// Token: 0x04000113 RID: 275
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x04000114 RID: 276
			private static readonly IntPtr NativeFieldInfoPtr_source;

			// Token: 0x04000115 RID: 277
			private static readonly IntPtr NativeFieldInfoPtr___3__source;

			// Token: 0x04000116 RID: 278
			private static readonly IntPtr NativeFieldInfoPtr_predicate;

			// Token: 0x04000117 RID: 279
			private static readonly IntPtr NativeFieldInfoPtr___3__predicate;

			// Token: 0x04000118 RID: 280
			private static readonly IntPtr NativeFieldInfoPtr__index_5__2;

			// Token: 0x04000119 RID: 281
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap2;

			// Token: 0x0400011A RID: 282
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400011B RID: 283
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400011C RID: 284
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400011D RID: 285
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x0400011E RID: 286
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TSource__get_Current_Private_Virtual_Final_New_get_TSource_0;

			// Token: 0x0400011F RID: 287
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000120 RID: 288
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000121 RID: 289
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TSource__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TSource_0;

			// Token: 0x04000122 RID: 290
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x0200002F RID: 47
		[ObfuscatedName("System.Linq.Enumerable/<SelectIterator>d__5`2")]
		public sealed class _SelectIterator_d__5<TSource, TResult> : Object
		{
			// Token: 0x06000195 RID: 405 RVA: 0x000104C8 File Offset: 0x0000E6C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848713, XrefRangeEnd = 848715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _SelectIterator_d__5(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable._SelectIterator_d__5<TSource, TResult>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000196 RID: 406 RVA: 0x00010528 File Offset: 0x0000E728
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000197 RID: 407 RVA: 0x0001056C File Offset: 0x0000E76C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848715, XrefRangeEnd = 848730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000198 RID: 408 RVA: 0x000105BC File Offset: 0x0000E7BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848730, XrefRangeEnd = 848733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700004A RID: 74
			// (get) Token: 0x06000199 RID: 409 RVA: 0x00010600 File Offset: 0x0000E800
			public unsafe TResult System.Collections.Generic.IEnumerator<TResult>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TResult__get_Current_Private_Virtual_Final_New_get_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TResult>(intPtr, false, true);
				}
			}

			// Token: 0x0600019A RID: 410 RVA: 0x00010650 File Offset: 0x0000E850
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848733, XrefRangeEnd = 848742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700004B RID: 75
			// (get) Token: 0x0600019B RID: 411 RVA: 0x00010694 File Offset: 0x0000E894
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600019C RID: 412 RVA: 0x000106EC File Offset: 0x0000E8EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848742, XrefRangeEnd = 848748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<TResult> System_Collections_Generic_IEnumerable_TResult__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TResult__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<TResult>>(intPtr3) : null;
			}

			// Token: 0x0600019D RID: 413 RVA: 0x00010744 File Offset: 0x0000E944
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x0600019E RID: 414 RVA: 0x0001079C File Offset: 0x0000E99C
			// Note: this type is marked as 'beforefieldinit'.
			static _SelectIterator_d__5()
			{
				Il2CppClassPointerStore<Enumerable._SelectIterator_d__5<TSource, TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "<SelectIterator>d__5`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable._SelectIterator_d__5<TSource, TResult>>.NativeClassPtr);
				Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectIterator_d__5<TSource, TResult>>.NativeClassPtr, "<>1__state");
				Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr_field_Private_TResult_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectIterator_d__5<TSource, TResult>>.NativeClassPtr, "<>2__current");
				Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectIterator_d__5<TSource, TResult>>.NativeClassPtr, "<>l__initialThreadId");
				Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectIterator_d__5<TSource, TResult>>.NativeClassPtr, "source");
				Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr___3__source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectIterator_d__5<TSource, TResult>>.NativeClassPtr, "<>3__source");
				Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr_selector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectIterator_d__5<TSource, TResult>>.NativeClassPtr, "selector");
				Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr___3__selector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectIterator_d__5<TSource, TResult>>.NativeClassPtr, "<>3__selector");
				Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr__index_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectIterator_d__5<TSource, TResult>>.NativeClassPtr, "<index>5__2");
				Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr___7__wrap2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectIterator_d__5<TSource, TResult>>.NativeClassPtr, "<>7__wrap2");
				Enumerable._SelectIterator_d__5<TSource, TResult>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectIterator_d__5<TSource, TResult>>.NativeClassPtr, 100663524);
				Enumerable._SelectIterator_d__5<TSource, TResult>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectIterator_d__5<TSource, TResult>>.NativeClassPtr, 100663525);
				Enumerable._SelectIterator_d__5<TSource, TResult>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectIterator_d__5<TSource, TResult>>.NativeClassPtr, 100663526);
				Enumerable._SelectIterator_d__5<TSource, TResult>.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectIterator_d__5<TSource, TResult>>.NativeClassPtr, 100663527);
				Enumerable._SelectIterator_d__5<TSource, TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TResult__get_Current_Private_Virtual_Final_New_get_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectIterator_d__5<TSource, TResult>>.NativeClassPtr, 100663528);
				Enumerable._SelectIterator_d__5<TSource, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectIterator_d__5<TSource, TResult>>.NativeClassPtr, 100663529);
				Enumerable._SelectIterator_d__5<TSource, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectIterator_d__5<TSource, TResult>>.NativeClassPtr, 100663530);
				Enumerable._SelectIterator_d__5<TSource, TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TResult__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectIterator_d__5<TSource, TResult>>.NativeClassPtr, 100663531);
				Enumerable._SelectIterator_d__5<TSource, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectIterator_d__5<TSource, TResult>>.NativeClassPtr, 100663532);
			}

			// Token: 0x0600019F RID: 415 RVA: 0x00002075 File Offset: 0x00000275
			public _SelectIterator_d__5(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000041 RID: 65
			// (get) Token: 0x060001A0 RID: 416 RVA: 0x0001097C File Offset: 0x0000EB7C
			// (set) Token: 0x060001A1 RID: 417 RVA: 0x000109A4 File Offset: 0x0000EBA4
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000042 RID: 66
			// (get) Token: 0x060001A2 RID: 418 RVA: 0x000109C8 File Offset: 0x0000EBC8
			// (set) Token: 0x060001A3 RID: 419 RVA: 0x000109F4 File Offset: 0x0000EBF4
			public unsafe TResult field_Private_TResult_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr_field_Private_TResult_0);
					return IL2CPP.PointerToValueGeneric<TResult>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr_field_Private_TResult_0);
					Type typeFromHandle = typeof(TResult);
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

			// Token: 0x17000043 RID: 67
			// (get) Token: 0x060001A4 RID: 420 RVA: 0x00010AB0 File Offset: 0x0000ECB0
			// (set) Token: 0x060001A5 RID: 421 RVA: 0x00010AD8 File Offset: 0x0000ECD8
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x17000044 RID: 68
			// (get) Token: 0x060001A6 RID: 422 RVA: 0x00010AFC File Offset: 0x0000ECFC
			// (set) Token: 0x060001A7 RID: 423 RVA: 0x00010B30 File Offset: 0x0000ED30
			public unsafe IEnumerable<TSource> source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr_source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr_source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000045 RID: 69
			// (get) Token: 0x060001A8 RID: 424 RVA: 0x00010B58 File Offset: 0x0000ED58
			// (set) Token: 0x060001A9 RID: 425 RVA: 0x00010B8C File Offset: 0x0000ED8C
			public unsafe IEnumerable<TSource> __3__source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr___3__source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr___3__source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000046 RID: 70
			// (get) Token: 0x060001AA RID: 426 RVA: 0x00010BB4 File Offset: 0x0000EDB4
			// (set) Token: 0x060001AB RID: 427 RVA: 0x00010BE8 File Offset: 0x0000EDE8
			public unsafe Func<TSource, int, TResult> selector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr_selector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, int, TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr_selector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000047 RID: 71
			// (get) Token: 0x060001AC RID: 428 RVA: 0x00010C10 File Offset: 0x0000EE10
			// (set) Token: 0x060001AD RID: 429 RVA: 0x00010C44 File Offset: 0x0000EE44
			public unsafe Func<TSource, int, TResult> __3__selector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr___3__selector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, int, TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr___3__selector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000048 RID: 72
			// (get) Token: 0x060001AE RID: 430 RVA: 0x00010C6C File Offset: 0x0000EE6C
			// (set) Token: 0x060001AF RID: 431 RVA: 0x00010C94 File Offset: 0x0000EE94
			public unsafe int _index_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr__index_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr__index_5__2)) = value;
				}
			}

			// Token: 0x17000049 RID: 73
			// (get) Token: 0x060001B0 RID: 432 RVA: 0x00010CB8 File Offset: 0x0000EEB8
			// (set) Token: 0x060001B1 RID: 433 RVA: 0x00010CEC File Offset: 0x0000EEEC
			public unsafe IEnumerator<TSource> __7__wrap2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr___7__wrap2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectIterator_d__5<TSource, TResult>.NativeFieldInfoPtr___7__wrap2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000123 RID: 291
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000124 RID: 292
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_TResult_0;

			// Token: 0x04000125 RID: 293
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x04000126 RID: 294
			private static readonly IntPtr NativeFieldInfoPtr_source;

			// Token: 0x04000127 RID: 295
			private static readonly IntPtr NativeFieldInfoPtr___3__source;

			// Token: 0x04000128 RID: 296
			private static readonly IntPtr NativeFieldInfoPtr_selector;

			// Token: 0x04000129 RID: 297
			private static readonly IntPtr NativeFieldInfoPtr___3__selector;

			// Token: 0x0400012A RID: 298
			private static readonly IntPtr NativeFieldInfoPtr__index_5__2;

			// Token: 0x0400012B RID: 299
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap2;

			// Token: 0x0400012C RID: 300
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400012D RID: 301
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400012E RID: 302
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400012F RID: 303
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x04000130 RID: 304
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TResult__get_Current_Private_Virtual_Final_New_get_TResult_0;

			// Token: 0x04000131 RID: 305
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000132 RID: 306
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000133 RID: 307
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TResult__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TResult_0;

			// Token: 0x04000134 RID: 308
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x02000030 RID: 48
		[ObfuscatedName("System.Linq.Enumerable/<>c__DisplayClass6_0`1")]
		public sealed class __c__DisplayClass6_0<TSource> : Object
		{
			// Token: 0x060001B2 RID: 434 RVA: 0x00010D14 File Offset: 0x0000EF14
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass6_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable.__c__DisplayClass6_0<TSource>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.__c__DisplayClass6_0<TSource>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001B3 RID: 435 RVA: 0x00010D60 File Offset: 0x0000EF60
			[CallerCount(0)]
			public unsafe bool _CombinePredicates_b__0(TSource x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TSource).IsValueType)
					{
						TSource tsource = x;
						intPtr = ((tsource is string) ? IL2CPP.ManagedStringToIl2Cpp(tsource as string) : IL2CPP.Il2CppObjectBaseToPtr(tsource as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref x;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Enumerable.__c__DisplayClass6_0<TSource>.NativeMethodInfoPtr__CombinePredicates_b__0_Internal_Boolean_TSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x060001B4 RID: 436 RVA: 0x00010E08 File Offset: 0x0000F008
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass6_0()
			{
				Il2CppClassPointerStore<Enumerable.__c__DisplayClass6_0<TSource>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "<>c__DisplayClass6_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable.__c__DisplayClass6_0<TSource>>.NativeClassPtr);
				Enumerable.__c__DisplayClass6_0<TSource>.NativeFieldInfoPtr_predicate1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.__c__DisplayClass6_0<TSource>>.NativeClassPtr, "predicate1");
				Enumerable.__c__DisplayClass6_0<TSource>.NativeFieldInfoPtr_predicate2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.__c__DisplayClass6_0<TSource>>.NativeClassPtr, "predicate2");
				Enumerable.__c__DisplayClass6_0<TSource>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.__c__DisplayClass6_0<TSource>>.NativeClassPtr, 100663533);
				Enumerable.__c__DisplayClass6_0<TSource>.NativeMethodInfoPtr__CombinePredicates_b__0_Internal_Boolean_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.__c__DisplayClass6_0<TSource>>.NativeClassPtr, 100663534);
			}

			// Token: 0x060001B5 RID: 437 RVA: 0x00002075 File Offset: 0x00000275
			public __c__DisplayClass6_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700004C RID: 76
			// (get) Token: 0x060001B6 RID: 438 RVA: 0x00010EC0 File Offset: 0x0000F0C0
			// (set) Token: 0x060001B7 RID: 439 RVA: 0x00010EF4 File Offset: 0x0000F0F4
			public unsafe Func<TSource, bool> predicate1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.__c__DisplayClass6_0<TSource>.NativeFieldInfoPtr_predicate1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.__c__DisplayClass6_0<TSource>.NativeFieldInfoPtr_predicate1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700004D RID: 77
			// (get) Token: 0x060001B8 RID: 440 RVA: 0x00010F1C File Offset: 0x0000F11C
			// (set) Token: 0x060001B9 RID: 441 RVA: 0x00010F50 File Offset: 0x0000F150
			public unsafe Func<TSource, bool> predicate2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.__c__DisplayClass6_0<TSource>.NativeFieldInfoPtr_predicate2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.__c__DisplayClass6_0<TSource>.NativeFieldInfoPtr_predicate2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000135 RID: 309
			private static readonly IntPtr NativeFieldInfoPtr_predicate1;

			// Token: 0x04000136 RID: 310
			private static readonly IntPtr NativeFieldInfoPtr_predicate2;

			// Token: 0x04000137 RID: 311
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000138 RID: 312
			private static readonly IntPtr NativeMethodInfoPtr__CombinePredicates_b__0_Internal_Boolean_TSource_0;
		}

		// Token: 0x02000031 RID: 49
		[ObfuscatedName("System.Linq.Enumerable/<>c__DisplayClass7_0`3")]
		public sealed class __c__DisplayClass7_0<TSource, TMiddle, TResult> : Object
		{
			// Token: 0x060001BA RID: 442 RVA: 0x00010F78 File Offset: 0x0000F178
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass7_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable.__c__DisplayClass7_0<TSource, TMiddle, TResult>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable.__c__DisplayClass7_0<TSource, TMiddle, TResult>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001BB RID: 443 RVA: 0x00010FC4 File Offset: 0x0000F1C4
			[CallerCount(0)]
			public unsafe TResult _CombineSelectors_b__0(TSource x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TSource).IsValueType)
					{
						TSource tsource = x;
						intPtr = ((tsource is string) ? IL2CPP.ManagedStringToIl2Cpp(tsource as string) : IL2CPP.Il2CppObjectBaseToPtr(tsource as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref x;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Enumerable.__c__DisplayClass7_0<TSource, TMiddle, TResult>.NativeMethodInfoPtr__CombineSelectors_b__0_Internal_TResult_TSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return IL2CPP.PointerToValueGeneric<TResult>(intPtr2, false, true);
				}
			}

			// Token: 0x060001BC RID: 444 RVA: 0x00011068 File Offset: 0x0000F268
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass7_0()
			{
				Il2CppClassPointerStore<Enumerable.__c__DisplayClass7_0<TSource, TMiddle, TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "<>c__DisplayClass7_0`3"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TMiddle>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable.__c__DisplayClass7_0<TSource, TMiddle, TResult>>.NativeClassPtr);
				Enumerable.__c__DisplayClass7_0<TSource, TMiddle, TResult>.NativeFieldInfoPtr_selector2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.__c__DisplayClass7_0<TSource, TMiddle, TResult>>.NativeClassPtr, "selector2");
				Enumerable.__c__DisplayClass7_0<TSource, TMiddle, TResult>.NativeFieldInfoPtr_selector1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable.__c__DisplayClass7_0<TSource, TMiddle, TResult>>.NativeClassPtr, "selector1");
				Enumerable.__c__DisplayClass7_0<TSource, TMiddle, TResult>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.__c__DisplayClass7_0<TSource, TMiddle, TResult>>.NativeClassPtr, 100663535);
				Enumerable.__c__DisplayClass7_0<TSource, TMiddle, TResult>.NativeMethodInfoPtr__CombineSelectors_b__0_Internal_TResult_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable.__c__DisplayClass7_0<TSource, TMiddle, TResult>>.NativeClassPtr, 100663536);
			}

			// Token: 0x060001BD RID: 445 RVA: 0x00002075 File Offset: 0x00000275
			public __c__DisplayClass7_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700004E RID: 78
			// (get) Token: 0x060001BE RID: 446 RVA: 0x00011144 File Offset: 0x0000F344
			// (set) Token: 0x060001BF RID: 447 RVA: 0x00011178 File Offset: 0x0000F378
			public unsafe Func<TMiddle, TResult> selector2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.__c__DisplayClass7_0<TSource, TMiddle, TResult>.NativeFieldInfoPtr_selector2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TMiddle, TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.__c__DisplayClass7_0<TSource, TMiddle, TResult>.NativeFieldInfoPtr_selector2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700004F RID: 79
			// (get) Token: 0x060001C0 RID: 448 RVA: 0x000111A0 File Offset: 0x0000F3A0
			// (set) Token: 0x060001C1 RID: 449 RVA: 0x000111D4 File Offset: 0x0000F3D4
			public unsafe Func<TSource, TMiddle> selector1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.__c__DisplayClass7_0<TSource, TMiddle, TResult>.NativeFieldInfoPtr_selector1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, TMiddle>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable.__c__DisplayClass7_0<TSource, TMiddle, TResult>.NativeFieldInfoPtr_selector1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000139 RID: 313
			private static readonly IntPtr NativeFieldInfoPtr_selector2;

			// Token: 0x0400013A RID: 314
			private static readonly IntPtr NativeFieldInfoPtr_selector1;

			// Token: 0x0400013B RID: 315
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400013C RID: 316
			private static readonly IntPtr NativeMethodInfoPtr__CombineSelectors_b__0_Internal_TResult_TSource_0;
		}

		// Token: 0x02000032 RID: 50
		[ObfuscatedName("System.Linq.Enumerable/<SelectManyIterator>d__17`2")]
		public sealed class _SelectManyIterator_d__17<TSource, TResult> : Object
		{
			// Token: 0x060001C2 RID: 450 RVA: 0x000111FC File Offset: 0x0000F3FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _SelectManyIterator_d__17(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__17<TSource, TResult>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001C3 RID: 451 RVA: 0x0001125C File Offset: 0x0000F45C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848748, XrefRangeEnd = 848750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001C4 RID: 452 RVA: 0x000112A0 File Offset: 0x0000F4A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848750, XrefRangeEnd = 848774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060001C5 RID: 453 RVA: 0x000112F0 File Offset: 0x0000F4F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848774, XrefRangeEnd = 848777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001C6 RID: 454 RVA: 0x00011334 File Offset: 0x0000F534
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848777, XrefRangeEnd = 848780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally2()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeMethodInfoPtr___m__Finally2_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000059 RID: 89
			// (get) Token: 0x060001C7 RID: 455 RVA: 0x00011378 File Offset: 0x0000F578
			public unsafe TResult System.Collections.Generic.IEnumerator<TResult>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TResult__get_Current_Private_Virtual_Final_New_get_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TResult>(intPtr, false, true);
				}
			}

			// Token: 0x060001C8 RID: 456 RVA: 0x000113C8 File Offset: 0x0000F5C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848780, XrefRangeEnd = 848798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700005A RID: 90
			// (get) Token: 0x060001C9 RID: 457 RVA: 0x0001140C File Offset: 0x0000F60C
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060001CA RID: 458 RVA: 0x00011464 File Offset: 0x0000F664
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848798, XrefRangeEnd = 848804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<TResult> System_Collections_Generic_IEnumerable_TResult__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TResult__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<TResult>>(intPtr3) : null;
			}

			// Token: 0x060001CB RID: 459 RVA: 0x000114BC File Offset: 0x0000F6BC
			[CallerCount(0)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060001CC RID: 460 RVA: 0x00011514 File Offset: 0x0000F714
			// Note: this type is marked as 'beforefieldinit'.
			static _SelectManyIterator_d__17()
			{
				Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__17<TSource, TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "<SelectManyIterator>d__17`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__17<TSource, TResult>>.NativeClassPtr);
				Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__17<TSource, TResult>>.NativeClassPtr, "<>1__state");
				Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr_field_Private_TResult_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__17<TSource, TResult>>.NativeClassPtr, "<>2__current");
				Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__17<TSource, TResult>>.NativeClassPtr, "<>l__initialThreadId");
				Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__17<TSource, TResult>>.NativeClassPtr, "source");
				Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr___3__source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__17<TSource, TResult>>.NativeClassPtr, "<>3__source");
				Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr_selector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__17<TSource, TResult>>.NativeClassPtr, "selector");
				Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr___3__selector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__17<TSource, TResult>>.NativeClassPtr, "<>3__selector");
				Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__17<TSource, TResult>>.NativeClassPtr, "<>7__wrap1");
				Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr___7__wrap2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__17<TSource, TResult>>.NativeClassPtr, "<>7__wrap2");
				Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__17<TSource, TResult>>.NativeClassPtr, 100663537);
				Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__17<TSource, TResult>>.NativeClassPtr, 100663538);
				Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__17<TSource, TResult>>.NativeClassPtr, 100663539);
				Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__17<TSource, TResult>>.NativeClassPtr, 100663540);
				Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeMethodInfoPtr___m__Finally2_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__17<TSource, TResult>>.NativeClassPtr, 100663541);
				Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TResult__get_Current_Private_Virtual_Final_New_get_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__17<TSource, TResult>>.NativeClassPtr, 100663542);
				Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__17<TSource, TResult>>.NativeClassPtr, 100663543);
				Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__17<TSource, TResult>>.NativeClassPtr, 100663544);
				Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TResult__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__17<TSource, TResult>>.NativeClassPtr, 100663545);
				Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__17<TSource, TResult>>.NativeClassPtr, 100663546);
			}

			// Token: 0x060001CD RID: 461 RVA: 0x00002075 File Offset: 0x00000275
			public _SelectManyIterator_d__17(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000050 RID: 80
			// (get) Token: 0x060001CE RID: 462 RVA: 0x00011708 File Offset: 0x0000F908
			// (set) Token: 0x060001CF RID: 463 RVA: 0x00011730 File Offset: 0x0000F930
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000051 RID: 81
			// (get) Token: 0x060001D0 RID: 464 RVA: 0x00011754 File Offset: 0x0000F954
			// (set) Token: 0x060001D1 RID: 465 RVA: 0x00011780 File Offset: 0x0000F980
			public unsafe TResult field_Private_TResult_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr_field_Private_TResult_0);
					return IL2CPP.PointerToValueGeneric<TResult>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr_field_Private_TResult_0);
					Type typeFromHandle = typeof(TResult);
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

			// Token: 0x17000052 RID: 82
			// (get) Token: 0x060001D2 RID: 466 RVA: 0x0001183C File Offset: 0x0000FA3C
			// (set) Token: 0x060001D3 RID: 467 RVA: 0x00011864 File Offset: 0x0000FA64
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x17000053 RID: 83
			// (get) Token: 0x060001D4 RID: 468 RVA: 0x00011888 File Offset: 0x0000FA88
			// (set) Token: 0x060001D5 RID: 469 RVA: 0x000118BC File Offset: 0x0000FABC
			public unsafe IEnumerable<TSource> source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr_source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr_source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000054 RID: 84
			// (get) Token: 0x060001D6 RID: 470 RVA: 0x000118E4 File Offset: 0x0000FAE4
			// (set) Token: 0x060001D7 RID: 471 RVA: 0x00011918 File Offset: 0x0000FB18
			public unsafe IEnumerable<TSource> __3__source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr___3__source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr___3__source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000055 RID: 85
			// (get) Token: 0x060001D8 RID: 472 RVA: 0x00011940 File Offset: 0x0000FB40
			// (set) Token: 0x060001D9 RID: 473 RVA: 0x00011974 File Offset: 0x0000FB74
			public unsafe Func<TSource, IEnumerable<TResult>> selector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr_selector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, IEnumerable<TResult>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr_selector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000056 RID: 86
			// (get) Token: 0x060001DA RID: 474 RVA: 0x0001199C File Offset: 0x0000FB9C
			// (set) Token: 0x060001DB RID: 475 RVA: 0x000119D0 File Offset: 0x0000FBD0
			public unsafe Func<TSource, IEnumerable<TResult>> __3__selector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr___3__selector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, IEnumerable<TResult>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr___3__selector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000057 RID: 87
			// (get) Token: 0x060001DC RID: 476 RVA: 0x000119F8 File Offset: 0x0000FBF8
			// (set) Token: 0x060001DD RID: 477 RVA: 0x00011A2C File Offset: 0x0000FC2C
			public unsafe IEnumerator<TSource> __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000058 RID: 88
			// (get) Token: 0x060001DE RID: 478 RVA: 0x00011A54 File Offset: 0x0000FC54
			// (set) Token: 0x060001DF RID: 479 RVA: 0x00011A88 File Offset: 0x0000FC88
			public unsafe IEnumerator<TResult> __7__wrap2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr___7__wrap2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__17<TSource, TResult>.NativeFieldInfoPtr___7__wrap2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400013D RID: 317
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400013E RID: 318
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_TResult_0;

			// Token: 0x0400013F RID: 319
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x04000140 RID: 320
			private static readonly IntPtr NativeFieldInfoPtr_source;

			// Token: 0x04000141 RID: 321
			private static readonly IntPtr NativeFieldInfoPtr___3__source;

			// Token: 0x04000142 RID: 322
			private static readonly IntPtr NativeFieldInfoPtr_selector;

			// Token: 0x04000143 RID: 323
			private static readonly IntPtr NativeFieldInfoPtr___3__selector;

			// Token: 0x04000144 RID: 324
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x04000145 RID: 325
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap2;

			// Token: 0x04000146 RID: 326
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000147 RID: 327
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000148 RID: 328
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000149 RID: 329
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x0400014A RID: 330
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally2_Private_Void_0;

			// Token: 0x0400014B RID: 331
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TResult__get_Current_Private_Virtual_Final_New_get_TResult_0;

			// Token: 0x0400014C RID: 332
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400014D RID: 333
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400014E RID: 334
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TResult__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TResult_0;

			// Token: 0x0400014F RID: 335
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x02000033 RID: 51
		[ObfuscatedName("System.Linq.Enumerable/<SelectManyIterator>d__23`3")]
		public sealed class _SelectManyIterator_d__23<TSource, TCollection, TResult> : Object
		{
			// Token: 0x060001E0 RID: 480 RVA: 0x00011AB0 File Offset: 0x0000FCB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _SelectManyIterator_d__23(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001E1 RID: 481 RVA: 0x00011B10 File Offset: 0x0000FD10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001E2 RID: 482 RVA: 0x00011B54 File Offset: 0x0000FD54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848804, XrefRangeEnd = 848828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060001E3 RID: 483 RVA: 0x00011BA4 File Offset: 0x0000FDA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848828, XrefRangeEnd = 848831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001E4 RID: 484 RVA: 0x00011BE8 File Offset: 0x0000FDE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848831, XrefRangeEnd = 848834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally2()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeMethodInfoPtr___m__Finally2_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000067 RID: 103
			// (get) Token: 0x060001E5 RID: 485 RVA: 0x00011C2C File Offset: 0x0000FE2C
			public unsafe TResult System.Collections.Generic.IEnumerator<TResult>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TResult__get_Current_Private_Virtual_Final_New_get_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TResult>(intPtr, false, true);
				}
			}

			// Token: 0x060001E6 RID: 486 RVA: 0x00011C7C File Offset: 0x0000FE7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848834, XrefRangeEnd = 848840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000068 RID: 104
			// (get) Token: 0x060001E7 RID: 487 RVA: 0x00011CC0 File Offset: 0x0000FEC0
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060001E8 RID: 488 RVA: 0x00011D18 File Offset: 0x0000FF18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848840, XrefRangeEnd = 848847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<TResult> System_Collections_Generic_IEnumerable_TResult__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TResult__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<TResult>>(intPtr3) : null;
			}

			// Token: 0x060001E9 RID: 489 RVA: 0x00011D70 File Offset: 0x0000FF70
			[CallerCount(0)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060001EA RID: 490 RVA: 0x00011DC8 File Offset: 0x0000FFC8
			// Note: this type is marked as 'beforefieldinit'.
			static _SelectManyIterator_d__23()
			{
				Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "<SelectManyIterator>d__23`3"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TCollection>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr);
				Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr, "<>1__state");
				Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr_field_Private_TResult_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr, "<>2__current");
				Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr, "<>l__initialThreadId");
				Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr, "source");
				Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr___3__source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr, "<>3__source");
				Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr_collectionSelector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr, "collectionSelector");
				Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr___3__collectionSelector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr, "<>3__collectionSelector");
				Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr_resultSelector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr, "resultSelector");
				Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr___3__resultSelector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr, "<>3__resultSelector");
				Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr, "<>7__wrap1");
				Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr__element_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr, "<element>5__3");
				Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr___7__wrap3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr, "<>7__wrap3");
				Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr, 100663547);
				Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr, 100663548);
				Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr, 100663549);
				Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr, 100663550);
				Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeMethodInfoPtr___m__Finally2_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr, 100663551);
				Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TResult__get_Current_Private_Virtual_Final_New_get_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr, 100663552);
				Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr, 100663553);
				Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr, 100663554);
				Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TResult__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr, 100663555);
				Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>>.NativeClassPtr, 100663556);
			}

			// Token: 0x060001EB RID: 491 RVA: 0x00002075 File Offset: 0x00000275
			public _SelectManyIterator_d__23(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700005B RID: 91
			// (get) Token: 0x060001EC RID: 492 RVA: 0x0001200C File Offset: 0x0001020C
			// (set) Token: 0x060001ED RID: 493 RVA: 0x00012034 File Offset: 0x00010234
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700005C RID: 92
			// (get) Token: 0x060001EE RID: 494 RVA: 0x00012058 File Offset: 0x00010258
			// (set) Token: 0x060001EF RID: 495 RVA: 0x00012084 File Offset: 0x00010284
			public unsafe TResult field_Private_TResult_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr_field_Private_TResult_0);
					return IL2CPP.PointerToValueGeneric<TResult>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr_field_Private_TResult_0);
					Type typeFromHandle = typeof(TResult);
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

			// Token: 0x1700005D RID: 93
			// (get) Token: 0x060001F0 RID: 496 RVA: 0x00012140 File Offset: 0x00010340
			// (set) Token: 0x060001F1 RID: 497 RVA: 0x00012168 File Offset: 0x00010368
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x1700005E RID: 94
			// (get) Token: 0x060001F2 RID: 498 RVA: 0x0001218C File Offset: 0x0001038C
			// (set) Token: 0x060001F3 RID: 499 RVA: 0x000121C0 File Offset: 0x000103C0
			public unsafe IEnumerable<TSource> source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr_source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr_source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700005F RID: 95
			// (get) Token: 0x060001F4 RID: 500 RVA: 0x000121E8 File Offset: 0x000103E8
			// (set) Token: 0x060001F5 RID: 501 RVA: 0x0001221C File Offset: 0x0001041C
			public unsafe IEnumerable<TSource> __3__source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr___3__source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr___3__source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000060 RID: 96
			// (get) Token: 0x060001F6 RID: 502 RVA: 0x00012244 File Offset: 0x00010444
			// (set) Token: 0x060001F7 RID: 503 RVA: 0x00012278 File Offset: 0x00010478
			public unsafe Func<TSource, IEnumerable<TCollection>> collectionSelector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr_collectionSelector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, IEnumerable<TCollection>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr_collectionSelector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000061 RID: 97
			// (get) Token: 0x060001F8 RID: 504 RVA: 0x000122A0 File Offset: 0x000104A0
			// (set) Token: 0x060001F9 RID: 505 RVA: 0x000122D4 File Offset: 0x000104D4
			public unsafe Func<TSource, IEnumerable<TCollection>> __3__collectionSelector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr___3__collectionSelector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, IEnumerable<TCollection>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr___3__collectionSelector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000062 RID: 98
			// (get) Token: 0x060001FA RID: 506 RVA: 0x000122FC File Offset: 0x000104FC
			// (set) Token: 0x060001FB RID: 507 RVA: 0x00012330 File Offset: 0x00010530
			public unsafe Func<TSource, TCollection, TResult> resultSelector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr_resultSelector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, TCollection, TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr_resultSelector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000063 RID: 99
			// (get) Token: 0x060001FC RID: 508 RVA: 0x00012358 File Offset: 0x00010558
			// (set) Token: 0x060001FD RID: 509 RVA: 0x0001238C File Offset: 0x0001058C
			public unsafe Func<TSource, TCollection, TResult> __3__resultSelector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr___3__resultSelector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, TCollection, TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr___3__resultSelector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000064 RID: 100
			// (get) Token: 0x060001FE RID: 510 RVA: 0x000123B4 File Offset: 0x000105B4
			// (set) Token: 0x060001FF RID: 511 RVA: 0x000123E8 File Offset: 0x000105E8
			public unsafe IEnumerator<TSource> __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000065 RID: 101
			// (get) Token: 0x06000200 RID: 512 RVA: 0x00012410 File Offset: 0x00010610
			// (set) Token: 0x06000201 RID: 513 RVA: 0x0001243C File Offset: 0x0001063C
			public unsafe TSource _element_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr__element_5__3);
					return IL2CPP.PointerToValueGeneric<TSource>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr__element_5__3);
					Type typeFromHandle = typeof(TSource);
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

			// Token: 0x17000066 RID: 102
			// (get) Token: 0x06000202 RID: 514 RVA: 0x000124F8 File Offset: 0x000106F8
			// (set) Token: 0x06000203 RID: 515 RVA: 0x0001252C File Offset: 0x0001072C
			public unsafe IEnumerator<TCollection> __7__wrap3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr___7__wrap3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<TCollection>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SelectManyIterator_d__23<TSource, TCollection, TResult>.NativeFieldInfoPtr___7__wrap3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000150 RID: 336
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000151 RID: 337
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_TResult_0;

			// Token: 0x04000152 RID: 338
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x04000153 RID: 339
			private static readonly IntPtr NativeFieldInfoPtr_source;

			// Token: 0x04000154 RID: 340
			private static readonly IntPtr NativeFieldInfoPtr___3__source;

			// Token: 0x04000155 RID: 341
			private static readonly IntPtr NativeFieldInfoPtr_collectionSelector;

			// Token: 0x04000156 RID: 342
			private static readonly IntPtr NativeFieldInfoPtr___3__collectionSelector;

			// Token: 0x04000157 RID: 343
			private static readonly IntPtr NativeFieldInfoPtr_resultSelector;

			// Token: 0x04000158 RID: 344
			private static readonly IntPtr NativeFieldInfoPtr___3__resultSelector;

			// Token: 0x04000159 RID: 345
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x0400015A RID: 346
			private static readonly IntPtr NativeFieldInfoPtr__element_5__3;

			// Token: 0x0400015B RID: 347
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap3;

			// Token: 0x0400015C RID: 348
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400015D RID: 349
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400015E RID: 350
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400015F RID: 351
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x04000160 RID: 352
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally2_Private_Void_0;

			// Token: 0x04000161 RID: 353
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TResult__get_Current_Private_Virtual_Final_New_get_TResult_0;

			// Token: 0x04000162 RID: 354
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000163 RID: 355
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000164 RID: 356
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TResult__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TResult_0;

			// Token: 0x04000165 RID: 357
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x02000034 RID: 52
		[ObfuscatedName("System.Linq.Enumerable/<TakeIterator>d__25`1")]
		public sealed class _TakeIterator_d__25<TSource> : Object
		{
			// Token: 0x06000204 RID: 516 RVA: 0x00012554 File Offset: 0x00010754
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _TakeIterator_d__25(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable._TakeIterator_d__25<TSource>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._TakeIterator_d__25<TSource>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000205 RID: 517 RVA: 0x000125B4 File Offset: 0x000107B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._TakeIterator_d__25<TSource>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000206 RID: 518 RVA: 0x000125F8 File Offset: 0x000107F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848847, XrefRangeEnd = 848860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._TakeIterator_d__25<TSource>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000207 RID: 519 RVA: 0x00012648 File Offset: 0x00010848
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848860, XrefRangeEnd = 848863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._TakeIterator_d__25<TSource>.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000071 RID: 113
			// (get) Token: 0x06000208 RID: 520 RVA: 0x0001268C File Offset: 0x0001088C
			public unsafe TSource System.Collections.Generic.IEnumerator<TSource>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._TakeIterator_d__25<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TSource__get_Current_Private_Virtual_Final_New_get_TSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TSource>(intPtr, false, true);
				}
			}

			// Token: 0x06000209 RID: 521 RVA: 0x000126DC File Offset: 0x000108DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848863, XrefRangeEnd = 848869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._TakeIterator_d__25<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000072 RID: 114
			// (get) Token: 0x0600020A RID: 522 RVA: 0x00012720 File Offset: 0x00010920
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848869, XrefRangeEnd = 848871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._TakeIterator_d__25<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600020B RID: 523 RVA: 0x00012778 File Offset: 0x00010978
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848871, XrefRangeEnd = 848876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<TSource> System_Collections_Generic_IEnumerable_TSource__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._TakeIterator_d__25<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TSource__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<TSource>>(intPtr3) : null;
			}

			// Token: 0x0600020C RID: 524 RVA: 0x000127D0 File Offset: 0x000109D0
			[CallerCount(0)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._TakeIterator_d__25<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x0600020D RID: 525 RVA: 0x00012828 File Offset: 0x00010A28
			// Note: this type is marked as 'beforefieldinit'.
			static _TakeIterator_d__25()
			{
				Il2CppClassPointerStore<Enumerable._TakeIterator_d__25<TSource>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "<TakeIterator>d__25`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable._TakeIterator_d__25<TSource>>.NativeClassPtr);
				Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._TakeIterator_d__25<TSource>>.NativeClassPtr, "<>1__state");
				Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr_field_Private_TSource_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._TakeIterator_d__25<TSource>>.NativeClassPtr, "<>2__current");
				Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._TakeIterator_d__25<TSource>>.NativeClassPtr, "<>l__initialThreadId");
				Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._TakeIterator_d__25<TSource>>.NativeClassPtr, "count");
				Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr___3__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._TakeIterator_d__25<TSource>>.NativeClassPtr, "<>3__count");
				Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._TakeIterator_d__25<TSource>>.NativeClassPtr, "source");
				Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr___3__source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._TakeIterator_d__25<TSource>>.NativeClassPtr, "<>3__source");
				Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._TakeIterator_d__25<TSource>>.NativeClassPtr, "<>7__wrap1");
				Enumerable._TakeIterator_d__25<TSource>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._TakeIterator_d__25<TSource>>.NativeClassPtr, 100663557);
				Enumerable._TakeIterator_d__25<TSource>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._TakeIterator_d__25<TSource>>.NativeClassPtr, 100663558);
				Enumerable._TakeIterator_d__25<TSource>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._TakeIterator_d__25<TSource>>.NativeClassPtr, 100663559);
				Enumerable._TakeIterator_d__25<TSource>.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._TakeIterator_d__25<TSource>>.NativeClassPtr, 100663560);
				Enumerable._TakeIterator_d__25<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TSource__get_Current_Private_Virtual_Final_New_get_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._TakeIterator_d__25<TSource>>.NativeClassPtr, 100663561);
				Enumerable._TakeIterator_d__25<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._TakeIterator_d__25<TSource>>.NativeClassPtr, 100663562);
				Enumerable._TakeIterator_d__25<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._TakeIterator_d__25<TSource>>.NativeClassPtr, 100663563);
				Enumerable._TakeIterator_d__25<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TSource__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._TakeIterator_d__25<TSource>>.NativeClassPtr, 100663564);
				Enumerable._TakeIterator_d__25<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._TakeIterator_d__25<TSource>>.NativeClassPtr, 100663565);
			}

			// Token: 0x0600020E RID: 526 RVA: 0x00002075 File Offset: 0x00000275
			public _TakeIterator_d__25(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000069 RID: 105
			// (get) Token: 0x0600020F RID: 527 RVA: 0x000129E4 File Offset: 0x00010BE4
			// (set) Token: 0x06000210 RID: 528 RVA: 0x00012A0C File Offset: 0x00010C0C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700006A RID: 106
			// (get) Token: 0x06000211 RID: 529 RVA: 0x00012A30 File Offset: 0x00010C30
			// (set) Token: 0x06000212 RID: 530 RVA: 0x00012A5C File Offset: 0x00010C5C
			public unsafe TSource field_Private_TSource_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr_field_Private_TSource_0);
					return IL2CPP.PointerToValueGeneric<TSource>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr_field_Private_TSource_0);
					Type typeFromHandle = typeof(TSource);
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

			// Token: 0x1700006B RID: 107
			// (get) Token: 0x06000213 RID: 531 RVA: 0x00012B18 File Offset: 0x00010D18
			// (set) Token: 0x06000214 RID: 532 RVA: 0x00012B40 File Offset: 0x00010D40
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x1700006C RID: 108
			// (get) Token: 0x06000215 RID: 533 RVA: 0x00012B64 File Offset: 0x00010D64
			// (set) Token: 0x06000216 RID: 534 RVA: 0x00012B8C File Offset: 0x00010D8C
			public unsafe int count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr_count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr_count)) = value;
				}
			}

			// Token: 0x1700006D RID: 109
			// (get) Token: 0x06000217 RID: 535 RVA: 0x00012BB0 File Offset: 0x00010DB0
			// (set) Token: 0x06000218 RID: 536 RVA: 0x00012BD8 File Offset: 0x00010DD8
			public unsafe int __3__count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr___3__count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr___3__count)) = value;
				}
			}

			// Token: 0x1700006E RID: 110
			// (get) Token: 0x06000219 RID: 537 RVA: 0x00012BFC File Offset: 0x00010DFC
			// (set) Token: 0x0600021A RID: 538 RVA: 0x00012C30 File Offset: 0x00010E30
			public unsafe IEnumerable<TSource> source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr_source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr_source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700006F RID: 111
			// (get) Token: 0x0600021B RID: 539 RVA: 0x00012C58 File Offset: 0x00010E58
			// (set) Token: 0x0600021C RID: 540 RVA: 0x00012C8C File Offset: 0x00010E8C
			public unsafe IEnumerable<TSource> __3__source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr___3__source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr___3__source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000070 RID: 112
			// (get) Token: 0x0600021D RID: 541 RVA: 0x00012CB4 File Offset: 0x00010EB4
			// (set) Token: 0x0600021E RID: 542 RVA: 0x00012CE8 File Offset: 0x00010EE8
			public unsafe IEnumerator<TSource> __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._TakeIterator_d__25<TSource>.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000166 RID: 358
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000167 RID: 359
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_TSource_0;

			// Token: 0x04000168 RID: 360
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x04000169 RID: 361
			private static readonly IntPtr NativeFieldInfoPtr_count;

			// Token: 0x0400016A RID: 362
			private static readonly IntPtr NativeFieldInfoPtr___3__count;

			// Token: 0x0400016B RID: 363
			private static readonly IntPtr NativeFieldInfoPtr_source;

			// Token: 0x0400016C RID: 364
			private static readonly IntPtr NativeFieldInfoPtr___3__source;

			// Token: 0x0400016D RID: 365
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x0400016E RID: 366
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400016F RID: 367
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000170 RID: 368
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000171 RID: 369
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x04000172 RID: 370
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TSource__get_Current_Private_Virtual_Final_New_get_TSource_0;

			// Token: 0x04000173 RID: 371
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000174 RID: 372
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000175 RID: 373
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TSource__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TSource_0;

			// Token: 0x04000176 RID: 374
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x02000035 RID: 53
		[ObfuscatedName("System.Linq.Enumerable/<SkipIterator>d__31`1")]
		public sealed class _SkipIterator_d__31<TSource> : Object
		{
			// Token: 0x0600021F RID: 543 RVA: 0x00012D10 File Offset: 0x00010F10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _SkipIterator_d__31(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable._SkipIterator_d__31<TSource>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SkipIterator_d__31<TSource>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000220 RID: 544 RVA: 0x00012D70 File Offset: 0x00010F70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SkipIterator_d__31<TSource>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000221 RID: 545 RVA: 0x00012DB4 File Offset: 0x00010FB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848876, XrefRangeEnd = 848893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SkipIterator_d__31<TSource>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000222 RID: 546 RVA: 0x00012E04 File Offset: 0x00011004
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848893, XrefRangeEnd = 848896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SkipIterator_d__31<TSource>.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700007B RID: 123
			// (get) Token: 0x06000223 RID: 547 RVA: 0x00012E48 File Offset: 0x00011048
			public unsafe TSource System.Collections.Generic.IEnumerator<TSource>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SkipIterator_d__31<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TSource__get_Current_Private_Virtual_Final_New_get_TSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TSource>(intPtr, false, true);
				}
			}

			// Token: 0x06000224 RID: 548 RVA: 0x00012E98 File Offset: 0x00011098
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848896, XrefRangeEnd = 848908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SkipIterator_d__31<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700007C RID: 124
			// (get) Token: 0x06000225 RID: 549 RVA: 0x00012EDC File Offset: 0x000110DC
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SkipIterator_d__31<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000226 RID: 550 RVA: 0x00012F34 File Offset: 0x00011134
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848908, XrefRangeEnd = 848913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<TSource> System_Collections_Generic_IEnumerable_TSource__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SkipIterator_d__31<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TSource__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<TSource>>(intPtr3) : null;
			}

			// Token: 0x06000227 RID: 551 RVA: 0x00012F8C File Offset: 0x0001118C
			[CallerCount(0)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._SkipIterator_d__31<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06000228 RID: 552 RVA: 0x00012FE4 File Offset: 0x000111E4
			// Note: this type is marked as 'beforefieldinit'.
			static _SkipIterator_d__31()
			{
				Il2CppClassPointerStore<Enumerable._SkipIterator_d__31<TSource>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "<SkipIterator>d__31`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable._SkipIterator_d__31<TSource>>.NativeClassPtr);
				Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SkipIterator_d__31<TSource>>.NativeClassPtr, "<>1__state");
				Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr_field_Private_TSource_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SkipIterator_d__31<TSource>>.NativeClassPtr, "<>2__current");
				Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SkipIterator_d__31<TSource>>.NativeClassPtr, "<>l__initialThreadId");
				Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SkipIterator_d__31<TSource>>.NativeClassPtr, "source");
				Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr___3__source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SkipIterator_d__31<TSource>>.NativeClassPtr, "<>3__source");
				Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SkipIterator_d__31<TSource>>.NativeClassPtr, "count");
				Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr___3__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SkipIterator_d__31<TSource>>.NativeClassPtr, "<>3__count");
				Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr__e_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._SkipIterator_d__31<TSource>>.NativeClassPtr, "<e>5__2");
				Enumerable._SkipIterator_d__31<TSource>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SkipIterator_d__31<TSource>>.NativeClassPtr, 100663566);
				Enumerable._SkipIterator_d__31<TSource>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SkipIterator_d__31<TSource>>.NativeClassPtr, 100663567);
				Enumerable._SkipIterator_d__31<TSource>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SkipIterator_d__31<TSource>>.NativeClassPtr, 100663568);
				Enumerable._SkipIterator_d__31<TSource>.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SkipIterator_d__31<TSource>>.NativeClassPtr, 100663569);
				Enumerable._SkipIterator_d__31<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TSource__get_Current_Private_Virtual_Final_New_get_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SkipIterator_d__31<TSource>>.NativeClassPtr, 100663570);
				Enumerable._SkipIterator_d__31<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SkipIterator_d__31<TSource>>.NativeClassPtr, 100663571);
				Enumerable._SkipIterator_d__31<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SkipIterator_d__31<TSource>>.NativeClassPtr, 100663572);
				Enumerable._SkipIterator_d__31<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TSource__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SkipIterator_d__31<TSource>>.NativeClassPtr, 100663573);
				Enumerable._SkipIterator_d__31<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._SkipIterator_d__31<TSource>>.NativeClassPtr, 100663574);
			}

			// Token: 0x06000229 RID: 553 RVA: 0x00002075 File Offset: 0x00000275
			public _SkipIterator_d__31(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000073 RID: 115
			// (get) Token: 0x0600022A RID: 554 RVA: 0x000131A0 File Offset: 0x000113A0
			// (set) Token: 0x0600022B RID: 555 RVA: 0x000131C8 File Offset: 0x000113C8
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000074 RID: 116
			// (get) Token: 0x0600022C RID: 556 RVA: 0x000131EC File Offset: 0x000113EC
			// (set) Token: 0x0600022D RID: 557 RVA: 0x00013218 File Offset: 0x00011418
			public unsafe TSource field_Private_TSource_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr_field_Private_TSource_0);
					return IL2CPP.PointerToValueGeneric<TSource>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr_field_Private_TSource_0);
					Type typeFromHandle = typeof(TSource);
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
			// (get) Token: 0x0600022E RID: 558 RVA: 0x000132D4 File Offset: 0x000114D4
			// (set) Token: 0x0600022F RID: 559 RVA: 0x000132FC File Offset: 0x000114FC
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x17000076 RID: 118
			// (get) Token: 0x06000230 RID: 560 RVA: 0x00013320 File Offset: 0x00011520
			// (set) Token: 0x06000231 RID: 561 RVA: 0x00013354 File Offset: 0x00011554
			public unsafe IEnumerable<TSource> source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr_source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr_source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000077 RID: 119
			// (get) Token: 0x06000232 RID: 562 RVA: 0x0001337C File Offset: 0x0001157C
			// (set) Token: 0x06000233 RID: 563 RVA: 0x000133B0 File Offset: 0x000115B0
			public unsafe IEnumerable<TSource> __3__source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr___3__source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr___3__source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000078 RID: 120
			// (get) Token: 0x06000234 RID: 564 RVA: 0x000133D8 File Offset: 0x000115D8
			// (set) Token: 0x06000235 RID: 565 RVA: 0x00013400 File Offset: 0x00011600
			public unsafe int count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr_count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr_count)) = value;
				}
			}

			// Token: 0x17000079 RID: 121
			// (get) Token: 0x06000236 RID: 566 RVA: 0x00013424 File Offset: 0x00011624
			// (set) Token: 0x06000237 RID: 567 RVA: 0x0001344C File Offset: 0x0001164C
			public unsafe int __3__count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr___3__count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr___3__count)) = value;
				}
			}

			// Token: 0x1700007A RID: 122
			// (get) Token: 0x06000238 RID: 568 RVA: 0x00013470 File Offset: 0x00011670
			// (set) Token: 0x06000239 RID: 569 RVA: 0x000134A4 File Offset: 0x000116A4
			public unsafe IEnumerator<TSource> _e_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr__e_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._SkipIterator_d__31<TSource>.NativeFieldInfoPtr__e_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000177 RID: 375
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000178 RID: 376
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_TSource_0;

			// Token: 0x04000179 RID: 377
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x0400017A RID: 378
			private static readonly IntPtr NativeFieldInfoPtr_source;

			// Token: 0x0400017B RID: 379
			private static readonly IntPtr NativeFieldInfoPtr___3__source;

			// Token: 0x0400017C RID: 380
			private static readonly IntPtr NativeFieldInfoPtr_count;

			// Token: 0x0400017D RID: 381
			private static readonly IntPtr NativeFieldInfoPtr___3__count;

			// Token: 0x0400017E RID: 382
			private static readonly IntPtr NativeFieldInfoPtr__e_5__2;

			// Token: 0x0400017F RID: 383
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000180 RID: 384
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000181 RID: 385
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000182 RID: 386
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x04000183 RID: 387
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TSource__get_Current_Private_Virtual_Final_New_get_TSource_0;

			// Token: 0x04000184 RID: 388
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000185 RID: 389
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000186 RID: 390
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TSource__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TSource_0;

			// Token: 0x04000187 RID: 391
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x02000036 RID: 54
		[ObfuscatedName("System.Linq.Enumerable/<JoinIterator>d__38`4")]
		public sealed class _JoinIterator_d__38<TOuter, TInner, TKey, TResult> : Object
		{
			// Token: 0x0600023A RID: 570 RVA: 0x000134CC File Offset: 0x000116CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _JoinIterator_d__38(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600023B RID: 571 RVA: 0x0001352C File Offset: 0x0001172C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600023C RID: 572 RVA: 0x00013570 File Offset: 0x00011770
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848913, XrefRangeEnd = 848933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600023D RID: 573 RVA: 0x000135C0 File Offset: 0x000117C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848933, XrefRangeEnd = 848936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000091 RID: 145
			// (get) Token: 0x0600023E RID: 574 RVA: 0x00013604 File Offset: 0x00011804
			public unsafe TResult System.Collections.Generic.IEnumerator<TResult>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TResult__get_Current_Private_Virtual_Final_New_get_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TResult>(intPtr, false, true);
				}
			}

			// Token: 0x0600023F RID: 575 RVA: 0x00013654 File Offset: 0x00011854
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848936, XrefRangeEnd = 848951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000092 RID: 146
			// (get) Token: 0x06000240 RID: 576 RVA: 0x00013698 File Offset: 0x00011898
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000241 RID: 577 RVA: 0x000136F0 File Offset: 0x000118F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848951, XrefRangeEnd = 848961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<TResult> System_Collections_Generic_IEnumerable_TResult__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TResult__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<TResult>>(intPtr3) : null;
			}

			// Token: 0x06000242 RID: 578 RVA: 0x00013748 File Offset: 0x00011948
			[CallerCount(0)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06000243 RID: 579 RVA: 0x000137A0 File Offset: 0x000119A0
			// Note: this type is marked as 'beforefieldinit'.
			static _JoinIterator_d__38()
			{
				Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "<JoinIterator>d__38`4"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TOuter>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TInner>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr);
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, "<>1__state");
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_field_Private_TResult_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, "<>2__current");
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, "<>l__initialThreadId");
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_inner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, "inner");
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___3__inner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, "<>3__inner");
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_innerKeySelector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, "innerKeySelector");
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___3__innerKeySelector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, "<>3__innerKeySelector");
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_comparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, "comparer");
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___3__comparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, "<>3__comparer");
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_outer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, "outer");
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___3__outer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, "<>3__outer");
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_outerKeySelector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, "outerKeySelector");
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___3__outerKeySelector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, "<>3__outerKeySelector");
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_resultSelector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, "resultSelector");
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___3__resultSelector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, "<>3__resultSelector");
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr__lookup_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, "<lookup>5__2");
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___7__wrap2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, "<>7__wrap2");
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr__item_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, "<item>5__4");
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr__g_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, "<g>5__5");
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr__i_5__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, "<i>5__6");
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, 100663575);
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, 100663576);
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, 100663577);
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, 100663578);
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TResult__get_Current_Private_Virtual_Final_New_get_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, 100663579);
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, 100663580);
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, 100663581);
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TResult__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, 100663582);
				Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>>.NativeClassPtr, 100663583);
			}

			// Token: 0x06000244 RID: 580 RVA: 0x00002075 File Offset: 0x00000275
			public _JoinIterator_d__38(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700007D RID: 125
			// (get) Token: 0x06000245 RID: 581 RVA: 0x00013A80 File Offset: 0x00011C80
			// (set) Token: 0x06000246 RID: 582 RVA: 0x00013AA8 File Offset: 0x00011CA8
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700007E RID: 126
			// (get) Token: 0x06000247 RID: 583 RVA: 0x00013ACC File Offset: 0x00011CCC
			// (set) Token: 0x06000248 RID: 584 RVA: 0x00013AF8 File Offset: 0x00011CF8
			public unsafe TResult field_Private_TResult_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_field_Private_TResult_0);
					return IL2CPP.PointerToValueGeneric<TResult>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_field_Private_TResult_0);
					Type typeFromHandle = typeof(TResult);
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

			// Token: 0x1700007F RID: 127
			// (get) Token: 0x06000249 RID: 585 RVA: 0x00013BB4 File Offset: 0x00011DB4
			// (set) Token: 0x0600024A RID: 586 RVA: 0x00013BDC File Offset: 0x00011DDC
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x17000080 RID: 128
			// (get) Token: 0x0600024B RID: 587 RVA: 0x00013C00 File Offset: 0x00011E00
			// (set) Token: 0x0600024C RID: 588 RVA: 0x00013C34 File Offset: 0x00011E34
			public unsafe IEnumerable<TInner> inner
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_inner);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TInner>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_inner), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000081 RID: 129
			// (get) Token: 0x0600024D RID: 589 RVA: 0x00013C5C File Offset: 0x00011E5C
			// (set) Token: 0x0600024E RID: 590 RVA: 0x00013C90 File Offset: 0x00011E90
			public unsafe IEnumerable<TInner> __3__inner
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___3__inner);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TInner>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___3__inner), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000082 RID: 130
			// (get) Token: 0x0600024F RID: 591 RVA: 0x00013CB8 File Offset: 0x00011EB8
			// (set) Token: 0x06000250 RID: 592 RVA: 0x00013CEC File Offset: 0x00011EEC
			public unsafe Func<TInner, TKey> innerKeySelector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_innerKeySelector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TInner, TKey>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_innerKeySelector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000083 RID: 131
			// (get) Token: 0x06000251 RID: 593 RVA: 0x00013D14 File Offset: 0x00011F14
			// (set) Token: 0x06000252 RID: 594 RVA: 0x00013D48 File Offset: 0x00011F48
			public unsafe Func<TInner, TKey> __3__innerKeySelector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___3__innerKeySelector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TInner, TKey>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___3__innerKeySelector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000084 RID: 132
			// (get) Token: 0x06000253 RID: 595 RVA: 0x00013D70 File Offset: 0x00011F70
			// (set) Token: 0x06000254 RID: 596 RVA: 0x00013DA4 File Offset: 0x00011FA4
			public unsafe IEqualityComparer<TKey> comparer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_comparer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEqualityComparer<TKey>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_comparer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000085 RID: 133
			// (get) Token: 0x06000255 RID: 597 RVA: 0x00013DCC File Offset: 0x00011FCC
			// (set) Token: 0x06000256 RID: 598 RVA: 0x00013E00 File Offset: 0x00012000
			public unsafe IEqualityComparer<TKey> __3__comparer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___3__comparer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEqualityComparer<TKey>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___3__comparer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000086 RID: 134
			// (get) Token: 0x06000257 RID: 599 RVA: 0x00013E28 File Offset: 0x00012028
			// (set) Token: 0x06000258 RID: 600 RVA: 0x00013E5C File Offset: 0x0001205C
			public unsafe IEnumerable<TOuter> outer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_outer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TOuter>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_outer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000087 RID: 135
			// (get) Token: 0x06000259 RID: 601 RVA: 0x00013E84 File Offset: 0x00012084
			// (set) Token: 0x0600025A RID: 602 RVA: 0x00013EB8 File Offset: 0x000120B8
			public unsafe IEnumerable<TOuter> __3__outer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___3__outer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TOuter>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___3__outer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000088 RID: 136
			// (get) Token: 0x0600025B RID: 603 RVA: 0x00013EE0 File Offset: 0x000120E0
			// (set) Token: 0x0600025C RID: 604 RVA: 0x00013F14 File Offset: 0x00012114
			public unsafe Func<TOuter, TKey> outerKeySelector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_outerKeySelector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TOuter, TKey>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_outerKeySelector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000089 RID: 137
			// (get) Token: 0x0600025D RID: 605 RVA: 0x00013F3C File Offset: 0x0001213C
			// (set) Token: 0x0600025E RID: 606 RVA: 0x00013F70 File Offset: 0x00012170
			public unsafe Func<TOuter, TKey> __3__outerKeySelector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___3__outerKeySelector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TOuter, TKey>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___3__outerKeySelector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008A RID: 138
			// (get) Token: 0x0600025F RID: 607 RVA: 0x00013F98 File Offset: 0x00012198
			// (set) Token: 0x06000260 RID: 608 RVA: 0x00013FCC File Offset: 0x000121CC
			public unsafe Func<TOuter, TInner, TResult> resultSelector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_resultSelector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TOuter, TInner, TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr_resultSelector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008B RID: 139
			// (get) Token: 0x06000261 RID: 609 RVA: 0x00013FF4 File Offset: 0x000121F4
			// (set) Token: 0x06000262 RID: 610 RVA: 0x00014028 File Offset: 0x00012228
			public unsafe Func<TOuter, TInner, TResult> __3__resultSelector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___3__resultSelector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TOuter, TInner, TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___3__resultSelector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008C RID: 140
			// (get) Token: 0x06000263 RID: 611 RVA: 0x00014050 File Offset: 0x00012250
			// (set) Token: 0x06000264 RID: 612 RVA: 0x00014084 File Offset: 0x00012284
			public unsafe Lookup<TKey, TInner> _lookup_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr__lookup_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Lookup<TKey, TInner>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr__lookup_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008D RID: 141
			// (get) Token: 0x06000265 RID: 613 RVA: 0x000140AC File Offset: 0x000122AC
			// (set) Token: 0x06000266 RID: 614 RVA: 0x000140E0 File Offset: 0x000122E0
			public unsafe IEnumerator<TOuter> __7__wrap2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___7__wrap2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<TOuter>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___7__wrap2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008E RID: 142
			// (get) Token: 0x06000267 RID: 615 RVA: 0x00014108 File Offset: 0x00012308
			// (set) Token: 0x06000268 RID: 616 RVA: 0x00014134 File Offset: 0x00012334
			public unsafe TOuter _item_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr__item_5__4);
					return IL2CPP.PointerToValueGeneric<TOuter>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr__item_5__4);
					Type typeFromHandle = typeof(TOuter);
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

			// Token: 0x1700008F RID: 143
			// (get) Token: 0x06000269 RID: 617 RVA: 0x000141F0 File Offset: 0x000123F0
			// (set) Token: 0x0600026A RID: 618 RVA: 0x00014224 File Offset: 0x00012424
			public unsafe Lookup<TKey, TInner>.Grouping _g_5__5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr__g_5__5);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Lookup<TKey, TInner>.Grouping>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr__g_5__5), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000090 RID: 144
			// (get) Token: 0x0600026B RID: 619 RVA: 0x0001424C File Offset: 0x0001244C
			// (set) Token: 0x0600026C RID: 620 RVA: 0x00014274 File Offset: 0x00012474
			public unsafe int _i_5__6
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr__i_5__6);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._JoinIterator_d__38<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr__i_5__6)) = value;
				}
			}

			// Token: 0x04000188 RID: 392
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000189 RID: 393
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_TResult_0;

			// Token: 0x0400018A RID: 394
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x0400018B RID: 395
			private static readonly IntPtr NativeFieldInfoPtr_inner;

			// Token: 0x0400018C RID: 396
			private static readonly IntPtr NativeFieldInfoPtr___3__inner;

			// Token: 0x0400018D RID: 397
			private static readonly IntPtr NativeFieldInfoPtr_innerKeySelector;

			// Token: 0x0400018E RID: 398
			private static readonly IntPtr NativeFieldInfoPtr___3__innerKeySelector;

			// Token: 0x0400018F RID: 399
			private static readonly IntPtr NativeFieldInfoPtr_comparer;

			// Token: 0x04000190 RID: 400
			private static readonly IntPtr NativeFieldInfoPtr___3__comparer;

			// Token: 0x04000191 RID: 401
			private static readonly IntPtr NativeFieldInfoPtr_outer;

			// Token: 0x04000192 RID: 402
			private static readonly IntPtr NativeFieldInfoPtr___3__outer;

			// Token: 0x04000193 RID: 403
			private static readonly IntPtr NativeFieldInfoPtr_outerKeySelector;

			// Token: 0x04000194 RID: 404
			private static readonly IntPtr NativeFieldInfoPtr___3__outerKeySelector;

			// Token: 0x04000195 RID: 405
			private static readonly IntPtr NativeFieldInfoPtr_resultSelector;

			// Token: 0x04000196 RID: 406
			private static readonly IntPtr NativeFieldInfoPtr___3__resultSelector;

			// Token: 0x04000197 RID: 407
			private static readonly IntPtr NativeFieldInfoPtr__lookup_5__2;

			// Token: 0x04000198 RID: 408
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap2;

			// Token: 0x04000199 RID: 409
			private static readonly IntPtr NativeFieldInfoPtr__item_5__4;

			// Token: 0x0400019A RID: 410
			private static readonly IntPtr NativeFieldInfoPtr__g_5__5;

			// Token: 0x0400019B RID: 411
			private static readonly IntPtr NativeFieldInfoPtr__i_5__6;

			// Token: 0x0400019C RID: 412
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400019D RID: 413
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400019E RID: 414
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400019F RID: 415
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x040001A0 RID: 416
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TResult__get_Current_Private_Virtual_Final_New_get_TResult_0;

			// Token: 0x040001A1 RID: 417
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001A2 RID: 418
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040001A3 RID: 419
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TResult__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TResult_0;

			// Token: 0x040001A4 RID: 420
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x02000037 RID: 55
		[ObfuscatedName("System.Linq.Enumerable/<ConcatIterator>d__59`1")]
		public sealed class _ConcatIterator_d__59<TSource> : Object
		{
			// Token: 0x0600026D RID: 621 RVA: 0x00014298 File Offset: 0x00012498
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _ConcatIterator_d__59(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable._ConcatIterator_d__59<TSource>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ConcatIterator_d__59<TSource>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600026E RID: 622 RVA: 0x000142F8 File Offset: 0x000124F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848961, XrefRangeEnd = 848963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ConcatIterator_d__59<TSource>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600026F RID: 623 RVA: 0x0001433C File Offset: 0x0001253C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848963, XrefRangeEnd = 848988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ConcatIterator_d__59<TSource>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000270 RID: 624 RVA: 0x0001438C File Offset: 0x0001258C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848988, XrefRangeEnd = 848991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ConcatIterator_d__59<TSource>.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000271 RID: 625 RVA: 0x000143D0 File Offset: 0x000125D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848991, XrefRangeEnd = 848994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally2()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ConcatIterator_d__59<TSource>.NativeMethodInfoPtr___m__Finally2_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700009B RID: 155
			// (get) Token: 0x06000272 RID: 626 RVA: 0x00014414 File Offset: 0x00012614
			public unsafe TSource System.Collections.Generic.IEnumerator<TSource>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ConcatIterator_d__59<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TSource__get_Current_Private_Virtual_Final_New_get_TSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TSource>(intPtr, false, true);
				}
			}

			// Token: 0x06000273 RID: 627 RVA: 0x00014464 File Offset: 0x00012664
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848994, XrefRangeEnd = 849000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ConcatIterator_d__59<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700009C RID: 156
			// (get) Token: 0x06000274 RID: 628 RVA: 0x000144A8 File Offset: 0x000126A8
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ConcatIterator_d__59<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000275 RID: 629 RVA: 0x00014500 File Offset: 0x00012700
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849000, XrefRangeEnd = 849006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<TSource> System_Collections_Generic_IEnumerable_TSource__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ConcatIterator_d__59<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TSource__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<TSource>>(intPtr3) : null;
			}

			// Token: 0x06000276 RID: 630 RVA: 0x00014558 File Offset: 0x00012758
			[CallerCount(0)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ConcatIterator_d__59<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06000277 RID: 631 RVA: 0x000145B0 File Offset: 0x000127B0
			// Note: this type is marked as 'beforefieldinit'.
			static _ConcatIterator_d__59()
			{
				Il2CppClassPointerStore<Enumerable._ConcatIterator_d__59<TSource>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "<ConcatIterator>d__59`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable._ConcatIterator_d__59<TSource>>.NativeClassPtr);
				Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ConcatIterator_d__59<TSource>>.NativeClassPtr, "<>1__state");
				Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr_field_Private_TSource_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ConcatIterator_d__59<TSource>>.NativeClassPtr, "<>2__current");
				Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ConcatIterator_d__59<TSource>>.NativeClassPtr, "<>l__initialThreadId");
				Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr_first = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ConcatIterator_d__59<TSource>>.NativeClassPtr, "first");
				Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr___3__first = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ConcatIterator_d__59<TSource>>.NativeClassPtr, "<>3__first");
				Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr_second = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ConcatIterator_d__59<TSource>>.NativeClassPtr, "second");
				Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr___3__second = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ConcatIterator_d__59<TSource>>.NativeClassPtr, "<>3__second");
				Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ConcatIterator_d__59<TSource>>.NativeClassPtr, "<>7__wrap1");
				Enumerable._ConcatIterator_d__59<TSource>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ConcatIterator_d__59<TSource>>.NativeClassPtr, 100663584);
				Enumerable._ConcatIterator_d__59<TSource>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ConcatIterator_d__59<TSource>>.NativeClassPtr, 100663585);
				Enumerable._ConcatIterator_d__59<TSource>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ConcatIterator_d__59<TSource>>.NativeClassPtr, 100663586);
				Enumerable._ConcatIterator_d__59<TSource>.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ConcatIterator_d__59<TSource>>.NativeClassPtr, 100663587);
				Enumerable._ConcatIterator_d__59<TSource>.NativeMethodInfoPtr___m__Finally2_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ConcatIterator_d__59<TSource>>.NativeClassPtr, 100663588);
				Enumerable._ConcatIterator_d__59<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TSource__get_Current_Private_Virtual_Final_New_get_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ConcatIterator_d__59<TSource>>.NativeClassPtr, 100663589);
				Enumerable._ConcatIterator_d__59<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ConcatIterator_d__59<TSource>>.NativeClassPtr, 100663590);
				Enumerable._ConcatIterator_d__59<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ConcatIterator_d__59<TSource>>.NativeClassPtr, 100663591);
				Enumerable._ConcatIterator_d__59<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TSource__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ConcatIterator_d__59<TSource>>.NativeClassPtr, 100663592);
				Enumerable._ConcatIterator_d__59<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ConcatIterator_d__59<TSource>>.NativeClassPtr, 100663593);
			}

			// Token: 0x06000278 RID: 632 RVA: 0x00002075 File Offset: 0x00000275
			public _ConcatIterator_d__59(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000093 RID: 147
			// (get) Token: 0x06000279 RID: 633 RVA: 0x00014780 File Offset: 0x00012980
			// (set) Token: 0x0600027A RID: 634 RVA: 0x000147A8 File Offset: 0x000129A8
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000094 RID: 148
			// (get) Token: 0x0600027B RID: 635 RVA: 0x000147CC File Offset: 0x000129CC
			// (set) Token: 0x0600027C RID: 636 RVA: 0x000147F8 File Offset: 0x000129F8
			public unsafe TSource field_Private_TSource_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr_field_Private_TSource_0);
					return IL2CPP.PointerToValueGeneric<TSource>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr_field_Private_TSource_0);
					Type typeFromHandle = typeof(TSource);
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

			// Token: 0x17000095 RID: 149
			// (get) Token: 0x0600027D RID: 637 RVA: 0x000148B4 File Offset: 0x00012AB4
			// (set) Token: 0x0600027E RID: 638 RVA: 0x000148DC File Offset: 0x00012ADC
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x17000096 RID: 150
			// (get) Token: 0x0600027F RID: 639 RVA: 0x00014900 File Offset: 0x00012B00
			// (set) Token: 0x06000280 RID: 640 RVA: 0x00014934 File Offset: 0x00012B34
			public unsafe IEnumerable<TSource> first
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr_first);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr_first), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000097 RID: 151
			// (get) Token: 0x06000281 RID: 641 RVA: 0x0001495C File Offset: 0x00012B5C
			// (set) Token: 0x06000282 RID: 642 RVA: 0x00014990 File Offset: 0x00012B90
			public unsafe IEnumerable<TSource> __3__first
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr___3__first);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr___3__first), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000098 RID: 152
			// (get) Token: 0x06000283 RID: 643 RVA: 0x000149B8 File Offset: 0x00012BB8
			// (set) Token: 0x06000284 RID: 644 RVA: 0x000149EC File Offset: 0x00012BEC
			public unsafe IEnumerable<TSource> second
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr_second);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr_second), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000099 RID: 153
			// (get) Token: 0x06000285 RID: 645 RVA: 0x00014A14 File Offset: 0x00012C14
			// (set) Token: 0x06000286 RID: 646 RVA: 0x00014A48 File Offset: 0x00012C48
			public unsafe IEnumerable<TSource> __3__second
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr___3__second);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr___3__second), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009A RID: 154
			// (get) Token: 0x06000287 RID: 647 RVA: 0x00014A70 File Offset: 0x00012C70
			// (set) Token: 0x06000288 RID: 648 RVA: 0x00014AA4 File Offset: 0x00012CA4
			public unsafe IEnumerator<TSource> __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ConcatIterator_d__59<TSource>.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001A5 RID: 421
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040001A6 RID: 422
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_TSource_0;

			// Token: 0x040001A7 RID: 423
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x040001A8 RID: 424
			private static readonly IntPtr NativeFieldInfoPtr_first;

			// Token: 0x040001A9 RID: 425
			private static readonly IntPtr NativeFieldInfoPtr___3__first;

			// Token: 0x040001AA RID: 426
			private static readonly IntPtr NativeFieldInfoPtr_second;

			// Token: 0x040001AB RID: 427
			private static readonly IntPtr NativeFieldInfoPtr___3__second;

			// Token: 0x040001AC RID: 428
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x040001AD RID: 429
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040001AE RID: 430
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001AF RID: 431
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040001B0 RID: 432
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x040001B1 RID: 433
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally2_Private_Void_0;

			// Token: 0x040001B2 RID: 434
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TSource__get_Current_Private_Virtual_Final_New_get_TSource_0;

			// Token: 0x040001B3 RID: 435
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001B4 RID: 436
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040001B5 RID: 437
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TSource__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TSource_0;

			// Token: 0x040001B6 RID: 438
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x02000038 RID: 56
		[ObfuscatedName("System.Linq.Enumerable/<ZipIterator>d__65`3")]
		public sealed class _ZipIterator_d__65<TFirst, TSecond, TResult> : Object
		{
			// Token: 0x06000289 RID: 649 RVA: 0x00014ACC File Offset: 0x00012CCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _ZipIterator_d__65(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600028A RID: 650 RVA: 0x00014B2C File Offset: 0x00012D2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600028B RID: 651 RVA: 0x00014B70 File Offset: 0x00012D70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849006, XrefRangeEnd = 849027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600028C RID: 652 RVA: 0x00014BC0 File Offset: 0x00012DC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849027, XrefRangeEnd = 849030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600028D RID: 653 RVA: 0x00014C04 File Offset: 0x00012E04
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849030, XrefRangeEnd = 849033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally2()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeMethodInfoPtr___m__Finally2_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000A8 RID: 168
			// (get) Token: 0x0600028E RID: 654 RVA: 0x00014C48 File Offset: 0x00012E48
			public unsafe TResult System.Collections.Generic.IEnumerator<TResult>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TResult__get_Current_Private_Virtual_Final_New_get_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TResult>(intPtr, false, true);
				}
			}

			// Token: 0x0600028F RID: 655 RVA: 0x00014C98 File Offset: 0x00012E98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849033, XrefRangeEnd = 849039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000A9 RID: 169
			// (get) Token: 0x06000290 RID: 656 RVA: 0x00014CDC File Offset: 0x00012EDC
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849039, XrefRangeEnd = 849041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000291 RID: 657 RVA: 0x00014D34 File Offset: 0x00012F34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849041, XrefRangeEnd = 849048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<TResult> System_Collections_Generic_IEnumerable_TResult__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TResult__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<TResult>>(intPtr3) : null;
			}

			// Token: 0x06000292 RID: 658 RVA: 0x00014D8C File Offset: 0x00012F8C
			[CallerCount(0)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06000293 RID: 659 RVA: 0x00014DE4 File Offset: 0x00012FE4
			// Note: this type is marked as 'beforefieldinit'.
			static _ZipIterator_d__65()
			{
				Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "<ZipIterator>d__65`3"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TFirst>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSecond>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr);
				Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr, "<>1__state");
				Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr_field_Private_TResult_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr, "<>2__current");
				Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr, "<>l__initialThreadId");
				Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr_first = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr, "first");
				Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr___3__first = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr, "<>3__first");
				Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr_second = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr, "second");
				Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr___3__second = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr, "<>3__second");
				Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr_resultSelector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr, "resultSelector");
				Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr___3__resultSelector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr, "<>3__resultSelector");
				Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr__e1_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr, "<e1>5__2");
				Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr__e2_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr, "<e2>5__3");
				Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr, 100663594);
				Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr, 100663595);
				Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr, 100663596);
				Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr, 100663597);
				Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeMethodInfoPtr___m__Finally2_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr, 100663598);
				Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TResult__get_Current_Private_Virtual_Final_New_get_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr, 100663599);
				Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr, 100663600);
				Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr, 100663601);
				Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TResult__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr, 100663602);
				Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>>.NativeClassPtr, 100663603);
			}

			// Token: 0x06000294 RID: 660 RVA: 0x00002075 File Offset: 0x00000275
			public _ZipIterator_d__65(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700009D RID: 157
			// (get) Token: 0x06000295 RID: 661 RVA: 0x00015014 File Offset: 0x00013214
			// (set) Token: 0x06000296 RID: 662 RVA: 0x0001503C File Offset: 0x0001323C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700009E RID: 158
			// (get) Token: 0x06000297 RID: 663 RVA: 0x00015060 File Offset: 0x00013260
			// (set) Token: 0x06000298 RID: 664 RVA: 0x0001508C File Offset: 0x0001328C
			public unsafe TResult field_Private_TResult_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr_field_Private_TResult_0);
					return IL2CPP.PointerToValueGeneric<TResult>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr_field_Private_TResult_0);
					Type typeFromHandle = typeof(TResult);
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

			// Token: 0x1700009F RID: 159
			// (get) Token: 0x06000299 RID: 665 RVA: 0x00015148 File Offset: 0x00013348
			// (set) Token: 0x0600029A RID: 666 RVA: 0x00015170 File Offset: 0x00013370
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x170000A0 RID: 160
			// (get) Token: 0x0600029B RID: 667 RVA: 0x00015194 File Offset: 0x00013394
			// (set) Token: 0x0600029C RID: 668 RVA: 0x000151C8 File Offset: 0x000133C8
			public unsafe IEnumerable<TFirst> first
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr_first);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TFirst>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr_first), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A1 RID: 161
			// (get) Token: 0x0600029D RID: 669 RVA: 0x000151F0 File Offset: 0x000133F0
			// (set) Token: 0x0600029E RID: 670 RVA: 0x00015224 File Offset: 0x00013424
			public unsafe IEnumerable<TFirst> __3__first
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr___3__first);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TFirst>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr___3__first), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A2 RID: 162
			// (get) Token: 0x0600029F RID: 671 RVA: 0x0001524C File Offset: 0x0001344C
			// (set) Token: 0x060002A0 RID: 672 RVA: 0x00015280 File Offset: 0x00013480
			public unsafe IEnumerable<TSecond> second
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr_second);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSecond>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr_second), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A3 RID: 163
			// (get) Token: 0x060002A1 RID: 673 RVA: 0x000152A8 File Offset: 0x000134A8
			// (set) Token: 0x060002A2 RID: 674 RVA: 0x000152DC File Offset: 0x000134DC
			public unsafe IEnumerable<TSecond> __3__second
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr___3__second);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSecond>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr___3__second), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A4 RID: 164
			// (get) Token: 0x060002A3 RID: 675 RVA: 0x00015304 File Offset: 0x00013504
			// (set) Token: 0x060002A4 RID: 676 RVA: 0x00015338 File Offset: 0x00013538
			public unsafe Func<TFirst, TSecond, TResult> resultSelector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr_resultSelector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TFirst, TSecond, TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr_resultSelector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A5 RID: 165
			// (get) Token: 0x060002A5 RID: 677 RVA: 0x00015360 File Offset: 0x00013560
			// (set) Token: 0x060002A6 RID: 678 RVA: 0x00015394 File Offset: 0x00013594
			public unsafe Func<TFirst, TSecond, TResult> __3__resultSelector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr___3__resultSelector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TFirst, TSecond, TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr___3__resultSelector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A6 RID: 166
			// (get) Token: 0x060002A7 RID: 679 RVA: 0x000153BC File Offset: 0x000135BC
			// (set) Token: 0x060002A8 RID: 680 RVA: 0x000153F0 File Offset: 0x000135F0
			public unsafe IEnumerator<TFirst> _e1_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr__e1_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<TFirst>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr__e1_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A7 RID: 167
			// (get) Token: 0x060002A9 RID: 681 RVA: 0x00015418 File Offset: 0x00013618
			// (set) Token: 0x060002AA RID: 682 RVA: 0x0001544C File Offset: 0x0001364C
			public unsafe IEnumerator<TSecond> _e2_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr__e2_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<TSecond>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ZipIterator_d__65<TFirst, TSecond, TResult>.NativeFieldInfoPtr__e2_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001B7 RID: 439
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040001B8 RID: 440
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_TResult_0;

			// Token: 0x040001B9 RID: 441
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x040001BA RID: 442
			private static readonly IntPtr NativeFieldInfoPtr_first;

			// Token: 0x040001BB RID: 443
			private static readonly IntPtr NativeFieldInfoPtr___3__first;

			// Token: 0x040001BC RID: 444
			private static readonly IntPtr NativeFieldInfoPtr_second;

			// Token: 0x040001BD RID: 445
			private static readonly IntPtr NativeFieldInfoPtr___3__second;

			// Token: 0x040001BE RID: 446
			private static readonly IntPtr NativeFieldInfoPtr_resultSelector;

			// Token: 0x040001BF RID: 447
			private static readonly IntPtr NativeFieldInfoPtr___3__resultSelector;

			// Token: 0x040001C0 RID: 448
			private static readonly IntPtr NativeFieldInfoPtr__e1_5__2;

			// Token: 0x040001C1 RID: 449
			private static readonly IntPtr NativeFieldInfoPtr__e2_5__3;

			// Token: 0x040001C2 RID: 450
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040001C3 RID: 451
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001C4 RID: 452
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040001C5 RID: 453
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x040001C6 RID: 454
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally2_Private_Void_0;

			// Token: 0x040001C7 RID: 455
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TResult__get_Current_Private_Virtual_Final_New_get_TResult_0;

			// Token: 0x040001C8 RID: 456
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001C9 RID: 457
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040001CA RID: 458
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TResult__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TResult_0;

			// Token: 0x040001CB RID: 459
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x02000039 RID: 57
		[ObfuscatedName("System.Linq.Enumerable/<DistinctIterator>d__68`1")]
		public sealed class _DistinctIterator_d__68<TSource> : Object
		{
			// Token: 0x060002AB RID: 683 RVA: 0x00015474 File Offset: 0x00013674
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _DistinctIterator_d__68(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable._DistinctIterator_d__68<TSource>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._DistinctIterator_d__68<TSource>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002AC RID: 684 RVA: 0x000154D4 File Offset: 0x000136D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._DistinctIterator_d__68<TSource>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002AD RID: 685 RVA: 0x00015518 File Offset: 0x00013718
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849048, XrefRangeEnd = 849065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._DistinctIterator_d__68<TSource>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002AE RID: 686 RVA: 0x00015568 File Offset: 0x00013768
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849065, XrefRangeEnd = 849068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._DistinctIterator_d__68<TSource>.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000B3 RID: 179
			// (get) Token: 0x060002AF RID: 687 RVA: 0x000155AC File Offset: 0x000137AC
			public unsafe TSource System.Collections.Generic.IEnumerator<TSource>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._DistinctIterator_d__68<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TSource__get_Current_Private_Virtual_Final_New_get_TSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TSource>(intPtr, false, true);
				}
			}

			// Token: 0x060002B0 RID: 688 RVA: 0x000155FC File Offset: 0x000137FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849068, XrefRangeEnd = 849074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._DistinctIterator_d__68<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000B4 RID: 180
			// (get) Token: 0x060002B1 RID: 689 RVA: 0x00015640 File Offset: 0x00013840
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._DistinctIterator_d__68<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060002B2 RID: 690 RVA: 0x00015698 File Offset: 0x00013898
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849074, XrefRangeEnd = 849080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<TSource> System_Collections_Generic_IEnumerable_TSource__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._DistinctIterator_d__68<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TSource__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<TSource>>(intPtr3) : null;
			}

			// Token: 0x060002B3 RID: 691 RVA: 0x000156F0 File Offset: 0x000138F0
			[CallerCount(0)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._DistinctIterator_d__68<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060002B4 RID: 692 RVA: 0x00015748 File Offset: 0x00013948
			// Note: this type is marked as 'beforefieldinit'.
			static _DistinctIterator_d__68()
			{
				Il2CppClassPointerStore<Enumerable._DistinctIterator_d__68<TSource>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "<DistinctIterator>d__68`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable._DistinctIterator_d__68<TSource>>.NativeClassPtr);
				Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._DistinctIterator_d__68<TSource>>.NativeClassPtr, "<>1__state");
				Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr_field_Private_TSource_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._DistinctIterator_d__68<TSource>>.NativeClassPtr, "<>2__current");
				Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._DistinctIterator_d__68<TSource>>.NativeClassPtr, "<>l__initialThreadId");
				Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr_comparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._DistinctIterator_d__68<TSource>>.NativeClassPtr, "comparer");
				Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr___3__comparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._DistinctIterator_d__68<TSource>>.NativeClassPtr, "<>3__comparer");
				Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._DistinctIterator_d__68<TSource>>.NativeClassPtr, "source");
				Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr___3__source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._DistinctIterator_d__68<TSource>>.NativeClassPtr, "<>3__source");
				Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr__set_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._DistinctIterator_d__68<TSource>>.NativeClassPtr, "<set>5__2");
				Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr___7__wrap2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._DistinctIterator_d__68<TSource>>.NativeClassPtr, "<>7__wrap2");
				Enumerable._DistinctIterator_d__68<TSource>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._DistinctIterator_d__68<TSource>>.NativeClassPtr, 100663604);
				Enumerable._DistinctIterator_d__68<TSource>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._DistinctIterator_d__68<TSource>>.NativeClassPtr, 100663605);
				Enumerable._DistinctIterator_d__68<TSource>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._DistinctIterator_d__68<TSource>>.NativeClassPtr, 100663606);
				Enumerable._DistinctIterator_d__68<TSource>.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._DistinctIterator_d__68<TSource>>.NativeClassPtr, 100663607);
				Enumerable._DistinctIterator_d__68<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TSource__get_Current_Private_Virtual_Final_New_get_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._DistinctIterator_d__68<TSource>>.NativeClassPtr, 100663608);
				Enumerable._DistinctIterator_d__68<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._DistinctIterator_d__68<TSource>>.NativeClassPtr, 100663609);
				Enumerable._DistinctIterator_d__68<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._DistinctIterator_d__68<TSource>>.NativeClassPtr, 100663610);
				Enumerable._DistinctIterator_d__68<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TSource__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._DistinctIterator_d__68<TSource>>.NativeClassPtr, 100663611);
				Enumerable._DistinctIterator_d__68<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._DistinctIterator_d__68<TSource>>.NativeClassPtr, 100663612);
			}

			// Token: 0x060002B5 RID: 693 RVA: 0x00002075 File Offset: 0x00000275
			public _DistinctIterator_d__68(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000AA RID: 170
			// (get) Token: 0x060002B6 RID: 694 RVA: 0x00015918 File Offset: 0x00013B18
			// (set) Token: 0x060002B7 RID: 695 RVA: 0x00015940 File Offset: 0x00013B40
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170000AB RID: 171
			// (get) Token: 0x060002B8 RID: 696 RVA: 0x00015964 File Offset: 0x00013B64
			// (set) Token: 0x060002B9 RID: 697 RVA: 0x00015990 File Offset: 0x00013B90
			public unsafe TSource field_Private_TSource_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr_field_Private_TSource_0);
					return IL2CPP.PointerToValueGeneric<TSource>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr_field_Private_TSource_0);
					Type typeFromHandle = typeof(TSource);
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

			// Token: 0x170000AC RID: 172
			// (get) Token: 0x060002BA RID: 698 RVA: 0x00015A4C File Offset: 0x00013C4C
			// (set) Token: 0x060002BB RID: 699 RVA: 0x00015A74 File Offset: 0x00013C74
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x170000AD RID: 173
			// (get) Token: 0x060002BC RID: 700 RVA: 0x00015A98 File Offset: 0x00013C98
			// (set) Token: 0x060002BD RID: 701 RVA: 0x00015ACC File Offset: 0x00013CCC
			public unsafe IEqualityComparer<TSource> comparer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr_comparer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEqualityComparer<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr_comparer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000AE RID: 174
			// (get) Token: 0x060002BE RID: 702 RVA: 0x00015AF4 File Offset: 0x00013CF4
			// (set) Token: 0x060002BF RID: 703 RVA: 0x00015B28 File Offset: 0x00013D28
			public unsafe IEqualityComparer<TSource> __3__comparer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr___3__comparer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEqualityComparer<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr___3__comparer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000AF RID: 175
			// (get) Token: 0x060002C0 RID: 704 RVA: 0x00015B50 File Offset: 0x00013D50
			// (set) Token: 0x060002C1 RID: 705 RVA: 0x00015B84 File Offset: 0x00013D84
			public unsafe IEnumerable<TSource> source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr_source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr_source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B0 RID: 176
			// (get) Token: 0x060002C2 RID: 706 RVA: 0x00015BAC File Offset: 0x00013DAC
			// (set) Token: 0x060002C3 RID: 707 RVA: 0x00015BE0 File Offset: 0x00013DE0
			public unsafe IEnumerable<TSource> __3__source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr___3__source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr___3__source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B1 RID: 177
			// (get) Token: 0x060002C4 RID: 708 RVA: 0x00015C08 File Offset: 0x00013E08
			// (set) Token: 0x060002C5 RID: 709 RVA: 0x00015C3C File Offset: 0x00013E3C
			public unsafe Set<TSource> _set_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr__set_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Set<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr__set_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B2 RID: 178
			// (get) Token: 0x060002C6 RID: 710 RVA: 0x00015C64 File Offset: 0x00013E64
			// (set) Token: 0x060002C7 RID: 711 RVA: 0x00015C98 File Offset: 0x00013E98
			public unsafe IEnumerator<TSource> __7__wrap2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr___7__wrap2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._DistinctIterator_d__68<TSource>.NativeFieldInfoPtr___7__wrap2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001CC RID: 460
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040001CD RID: 461
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_TSource_0;

			// Token: 0x040001CE RID: 462
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x040001CF RID: 463
			private static readonly IntPtr NativeFieldInfoPtr_comparer;

			// Token: 0x040001D0 RID: 464
			private static readonly IntPtr NativeFieldInfoPtr___3__comparer;

			// Token: 0x040001D1 RID: 465
			private static readonly IntPtr NativeFieldInfoPtr_source;

			// Token: 0x040001D2 RID: 466
			private static readonly IntPtr NativeFieldInfoPtr___3__source;

			// Token: 0x040001D3 RID: 467
			private static readonly IntPtr NativeFieldInfoPtr__set_5__2;

			// Token: 0x040001D4 RID: 468
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap2;

			// Token: 0x040001D5 RID: 469
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040001D6 RID: 470
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001D7 RID: 471
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040001D8 RID: 472
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x040001D9 RID: 473
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TSource__get_Current_Private_Virtual_Final_New_get_TSource_0;

			// Token: 0x040001DA RID: 474
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001DB RID: 475
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040001DC RID: 476
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TSource__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TSource_0;

			// Token: 0x040001DD RID: 477
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x0200003A RID: 58
		[ObfuscatedName("System.Linq.Enumerable/<UnionIterator>d__71`1")]
		public sealed class _UnionIterator_d__71<TSource> : Object
		{
			// Token: 0x060002C8 RID: 712 RVA: 0x00015CC0 File Offset: 0x00013EC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _UnionIterator_d__71(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._UnionIterator_d__71<TSource>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002C9 RID: 713 RVA: 0x00015D20 File Offset: 0x00013F20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._UnionIterator_d__71<TSource>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002CA RID: 714 RVA: 0x00015D64 File Offset: 0x00013F64
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849080, XrefRangeEnd = 849106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._UnionIterator_d__71<TSource>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002CB RID: 715 RVA: 0x00015DB4 File Offset: 0x00013FB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849106, XrefRangeEnd = 849109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._UnionIterator_d__71<TSource>.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002CC RID: 716 RVA: 0x00015DF8 File Offset: 0x00013FF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849109, XrefRangeEnd = 849112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally2()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._UnionIterator_d__71<TSource>.NativeMethodInfoPtr___m__Finally2_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x060002CD RID: 717 RVA: 0x00015E3C File Offset: 0x0001403C
			public unsafe TSource System.Collections.Generic.IEnumerator<TSource>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._UnionIterator_d__71<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TSource__get_Current_Private_Virtual_Final_New_get_TSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TSource>(intPtr, false, true);
				}
			}

			// Token: 0x060002CE RID: 718 RVA: 0x00015E8C File Offset: 0x0001408C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849112, XrefRangeEnd = 849124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._UnionIterator_d__71<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000C1 RID: 193
			// (get) Token: 0x060002CF RID: 719 RVA: 0x00015ED0 File Offset: 0x000140D0
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849124, XrefRangeEnd = 849126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._UnionIterator_d__71<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060002D0 RID: 720 RVA: 0x00015F28 File Offset: 0x00014128
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849126, XrefRangeEnd = 849133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<TSource> System_Collections_Generic_IEnumerable_TSource__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._UnionIterator_d__71<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TSource__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<TSource>>(intPtr3) : null;
			}

			// Token: 0x060002D1 RID: 721 RVA: 0x00015F80 File Offset: 0x00014180
			[CallerCount(0)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._UnionIterator_d__71<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060002D2 RID: 722 RVA: 0x00015FD8 File Offset: 0x000141D8
			// Note: this type is marked as 'beforefieldinit'.
			static _UnionIterator_d__71()
			{
				Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "<UnionIterator>d__71`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr);
				Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr, "<>1__state");
				Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr_field_Private_TSource_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr, "<>2__current");
				Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr, "<>l__initialThreadId");
				Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr_comparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr, "comparer");
				Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr___3__comparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr, "<>3__comparer");
				Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr_first = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr, "first");
				Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr___3__first = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr, "<>3__first");
				Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr_second = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr, "second");
				Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr___3__second = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr, "<>3__second");
				Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr__set_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr, "<set>5__2");
				Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr___7__wrap2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr, "<>7__wrap2");
				Enumerable._UnionIterator_d__71<TSource>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr, 100663613);
				Enumerable._UnionIterator_d__71<TSource>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr, 100663614);
				Enumerable._UnionIterator_d__71<TSource>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr, 100663615);
				Enumerable._UnionIterator_d__71<TSource>.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr, 100663616);
				Enumerable._UnionIterator_d__71<TSource>.NativeMethodInfoPtr___m__Finally2_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr, 100663617);
				Enumerable._UnionIterator_d__71<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TSource__get_Current_Private_Virtual_Final_New_get_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr, 100663618);
				Enumerable._UnionIterator_d__71<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr, 100663619);
				Enumerable._UnionIterator_d__71<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr, 100663620);
				Enumerable._UnionIterator_d__71<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TSource__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr, 100663621);
				Enumerable._UnionIterator_d__71<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._UnionIterator_d__71<TSource>>.NativeClassPtr, 100663622);
			}

			// Token: 0x060002D3 RID: 723 RVA: 0x00002075 File Offset: 0x00000275
			public _UnionIterator_d__71(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000B5 RID: 181
			// (get) Token: 0x060002D4 RID: 724 RVA: 0x000161E4 File Offset: 0x000143E4
			// (set) Token: 0x060002D5 RID: 725 RVA: 0x0001620C File Offset: 0x0001440C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170000B6 RID: 182
			// (get) Token: 0x060002D6 RID: 726 RVA: 0x00016230 File Offset: 0x00014430
			// (set) Token: 0x060002D7 RID: 727 RVA: 0x0001625C File Offset: 0x0001445C
			public unsafe TSource field_Private_TSource_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr_field_Private_TSource_0);
					return IL2CPP.PointerToValueGeneric<TSource>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr_field_Private_TSource_0);
					Type typeFromHandle = typeof(TSource);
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

			// Token: 0x170000B7 RID: 183
			// (get) Token: 0x060002D8 RID: 728 RVA: 0x00016318 File Offset: 0x00014518
			// (set) Token: 0x060002D9 RID: 729 RVA: 0x00016340 File Offset: 0x00014540
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x170000B8 RID: 184
			// (get) Token: 0x060002DA RID: 730 RVA: 0x00016364 File Offset: 0x00014564
			// (set) Token: 0x060002DB RID: 731 RVA: 0x00016398 File Offset: 0x00014598
			public unsafe IEqualityComparer<TSource> comparer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr_comparer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEqualityComparer<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr_comparer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B9 RID: 185
			// (get) Token: 0x060002DC RID: 732 RVA: 0x000163C0 File Offset: 0x000145C0
			// (set) Token: 0x060002DD RID: 733 RVA: 0x000163F4 File Offset: 0x000145F4
			public unsafe IEqualityComparer<TSource> __3__comparer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr___3__comparer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEqualityComparer<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr___3__comparer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BA RID: 186
			// (get) Token: 0x060002DE RID: 734 RVA: 0x0001641C File Offset: 0x0001461C
			// (set) Token: 0x060002DF RID: 735 RVA: 0x00016450 File Offset: 0x00014650
			public unsafe IEnumerable<TSource> first
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr_first);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr_first), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BB RID: 187
			// (get) Token: 0x060002E0 RID: 736 RVA: 0x00016478 File Offset: 0x00014678
			// (set) Token: 0x060002E1 RID: 737 RVA: 0x000164AC File Offset: 0x000146AC
			public unsafe IEnumerable<TSource> __3__first
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr___3__first);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr___3__first), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BC RID: 188
			// (get) Token: 0x060002E2 RID: 738 RVA: 0x000164D4 File Offset: 0x000146D4
			// (set) Token: 0x060002E3 RID: 739 RVA: 0x00016508 File Offset: 0x00014708
			public unsafe IEnumerable<TSource> second
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr_second);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr_second), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BD RID: 189
			// (get) Token: 0x060002E4 RID: 740 RVA: 0x00016530 File Offset: 0x00014730
			// (set) Token: 0x060002E5 RID: 741 RVA: 0x00016564 File Offset: 0x00014764
			public unsafe IEnumerable<TSource> __3__second
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr___3__second);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr___3__second), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x060002E6 RID: 742 RVA: 0x0001658C File Offset: 0x0001478C
			// (set) Token: 0x060002E7 RID: 743 RVA: 0x000165C0 File Offset: 0x000147C0
			public unsafe Set<TSource> _set_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr__set_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Set<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr__set_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BF RID: 191
			// (get) Token: 0x060002E8 RID: 744 RVA: 0x000165E8 File Offset: 0x000147E8
			// (set) Token: 0x060002E9 RID: 745 RVA: 0x0001661C File Offset: 0x0001481C
			public unsafe IEnumerator<TSource> __7__wrap2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr___7__wrap2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._UnionIterator_d__71<TSource>.NativeFieldInfoPtr___7__wrap2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001DE RID: 478
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040001DF RID: 479
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_TSource_0;

			// Token: 0x040001E0 RID: 480
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x040001E1 RID: 481
			private static readonly IntPtr NativeFieldInfoPtr_comparer;

			// Token: 0x040001E2 RID: 482
			private static readonly IntPtr NativeFieldInfoPtr___3__comparer;

			// Token: 0x040001E3 RID: 483
			private static readonly IntPtr NativeFieldInfoPtr_first;

			// Token: 0x040001E4 RID: 484
			private static readonly IntPtr NativeFieldInfoPtr___3__first;

			// Token: 0x040001E5 RID: 485
			private static readonly IntPtr NativeFieldInfoPtr_second;

			// Token: 0x040001E6 RID: 486
			private static readonly IntPtr NativeFieldInfoPtr___3__second;

			// Token: 0x040001E7 RID: 487
			private static readonly IntPtr NativeFieldInfoPtr__set_5__2;

			// Token: 0x040001E8 RID: 488
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap2;

			// Token: 0x040001E9 RID: 489
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040001EA RID: 490
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001EB RID: 491
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040001EC RID: 492
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x040001ED RID: 493
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally2_Private_Void_0;

			// Token: 0x040001EE RID: 494
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TSource__get_Current_Private_Virtual_Final_New_get_TSource_0;

			// Token: 0x040001EF RID: 495
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001F0 RID: 496
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040001F1 RID: 497
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TSource__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TSource_0;

			// Token: 0x040001F2 RID: 498
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x0200003B RID: 59
		[ObfuscatedName("System.Linq.Enumerable/<ExceptIterator>d__77`1")]
		public sealed class _ExceptIterator_d__77<TSource> : Object
		{
			// Token: 0x060002EA RID: 746 RVA: 0x00016644 File Offset: 0x00014844
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _ExceptIterator_d__77(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ExceptIterator_d__77<TSource>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002EB RID: 747 RVA: 0x000166A4 File Offset: 0x000148A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ExceptIterator_d__77<TSource>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002EC RID: 748 RVA: 0x000166E8 File Offset: 0x000148E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849133, XrefRangeEnd = 849166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ExceptIterator_d__77<TSource>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002ED RID: 749 RVA: 0x00016738 File Offset: 0x00014938
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849166, XrefRangeEnd = 849169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ExceptIterator_d__77<TSource>.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000CD RID: 205
			// (get) Token: 0x060002EE RID: 750 RVA: 0x0001677C File Offset: 0x0001497C
			public unsafe TSource System.Collections.Generic.IEnumerator<TSource>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ExceptIterator_d__77<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TSource__get_Current_Private_Virtual_Final_New_get_TSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TSource>(intPtr, false, true);
				}
			}

			// Token: 0x060002EF RID: 751 RVA: 0x000167CC File Offset: 0x000149CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849169, XrefRangeEnd = 849175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ExceptIterator_d__77<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000CE RID: 206
			// (get) Token: 0x060002F0 RID: 752 RVA: 0x00016810 File Offset: 0x00014A10
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ExceptIterator_d__77<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060002F1 RID: 753 RVA: 0x00016868 File Offset: 0x00014A68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849175, XrefRangeEnd = 849182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<TSource> System_Collections_Generic_IEnumerable_TSource__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ExceptIterator_d__77<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TSource__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<TSource>>(intPtr3) : null;
			}

			// Token: 0x060002F2 RID: 754 RVA: 0x000168C0 File Offset: 0x00014AC0
			[CallerCount(0)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._ExceptIterator_d__77<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060002F3 RID: 755 RVA: 0x00016918 File Offset: 0x00014B18
			// Note: this type is marked as 'beforefieldinit'.
			static _ExceptIterator_d__77()
			{
				Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "<ExceptIterator>d__77`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr);
				Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr, "<>1__state");
				Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr_field_Private_TSource_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr, "<>2__current");
				Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr, "<>l__initialThreadId");
				Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr_comparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr, "comparer");
				Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr___3__comparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr, "<>3__comparer");
				Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr_second = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr, "second");
				Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr___3__second = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr, "<>3__second");
				Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr_first = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr, "first");
				Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr___3__first = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr, "<>3__first");
				Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr__set_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr, "<set>5__2");
				Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr___7__wrap2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr, "<>7__wrap2");
				Enumerable._ExceptIterator_d__77<TSource>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr, 100663623);
				Enumerable._ExceptIterator_d__77<TSource>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr, 100663624);
				Enumerable._ExceptIterator_d__77<TSource>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr, 100663625);
				Enumerable._ExceptIterator_d__77<TSource>.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr, 100663626);
				Enumerable._ExceptIterator_d__77<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TSource__get_Current_Private_Virtual_Final_New_get_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr, 100663627);
				Enumerable._ExceptIterator_d__77<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr, 100663628);
				Enumerable._ExceptIterator_d__77<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr, 100663629);
				Enumerable._ExceptIterator_d__77<TSource>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TSource__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr, 100663630);
				Enumerable._ExceptIterator_d__77<TSource>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._ExceptIterator_d__77<TSource>>.NativeClassPtr, 100663631);
			}

			// Token: 0x060002F4 RID: 756 RVA: 0x00002075 File Offset: 0x00000275
			public _ExceptIterator_d__77(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000C2 RID: 194
			// (get) Token: 0x060002F5 RID: 757 RVA: 0x00016B10 File Offset: 0x00014D10
			// (set) Token: 0x060002F6 RID: 758 RVA: 0x00016B38 File Offset: 0x00014D38
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170000C3 RID: 195
			// (get) Token: 0x060002F7 RID: 759 RVA: 0x00016B5C File Offset: 0x00014D5C
			// (set) Token: 0x060002F8 RID: 760 RVA: 0x00016B88 File Offset: 0x00014D88
			public unsafe TSource field_Private_TSource_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr_field_Private_TSource_0);
					return IL2CPP.PointerToValueGeneric<TSource>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr_field_Private_TSource_0);
					Type typeFromHandle = typeof(TSource);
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

			// Token: 0x170000C4 RID: 196
			// (get) Token: 0x060002F9 RID: 761 RVA: 0x00016C44 File Offset: 0x00014E44
			// (set) Token: 0x060002FA RID: 762 RVA: 0x00016C6C File Offset: 0x00014E6C
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x170000C5 RID: 197
			// (get) Token: 0x060002FB RID: 763 RVA: 0x00016C90 File Offset: 0x00014E90
			// (set) Token: 0x060002FC RID: 764 RVA: 0x00016CC4 File Offset: 0x00014EC4
			public unsafe IEqualityComparer<TSource> comparer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr_comparer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEqualityComparer<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr_comparer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C6 RID: 198
			// (get) Token: 0x060002FD RID: 765 RVA: 0x00016CEC File Offset: 0x00014EEC
			// (set) Token: 0x060002FE RID: 766 RVA: 0x00016D20 File Offset: 0x00014F20
			public unsafe IEqualityComparer<TSource> __3__comparer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr___3__comparer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEqualityComparer<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr___3__comparer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C7 RID: 199
			// (get) Token: 0x060002FF RID: 767 RVA: 0x00016D48 File Offset: 0x00014F48
			// (set) Token: 0x06000300 RID: 768 RVA: 0x00016D7C File Offset: 0x00014F7C
			public unsafe IEnumerable<TSource> second
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr_second);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr_second), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C8 RID: 200
			// (get) Token: 0x06000301 RID: 769 RVA: 0x00016DA4 File Offset: 0x00014FA4
			// (set) Token: 0x06000302 RID: 770 RVA: 0x00016DD8 File Offset: 0x00014FD8
			public unsafe IEnumerable<TSource> __3__second
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr___3__second);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr___3__second), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C9 RID: 201
			// (get) Token: 0x06000303 RID: 771 RVA: 0x00016E00 File Offset: 0x00015000
			// (set) Token: 0x06000304 RID: 772 RVA: 0x00016E34 File Offset: 0x00015034
			public unsafe IEnumerable<TSource> first
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr_first);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr_first), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CA RID: 202
			// (get) Token: 0x06000305 RID: 773 RVA: 0x00016E5C File Offset: 0x0001505C
			// (set) Token: 0x06000306 RID: 774 RVA: 0x00016E90 File Offset: 0x00015090
			public unsafe IEnumerable<TSource> __3__first
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr___3__first);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr___3__first), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CB RID: 203
			// (get) Token: 0x06000307 RID: 775 RVA: 0x00016EB8 File Offset: 0x000150B8
			// (set) Token: 0x06000308 RID: 776 RVA: 0x00016EEC File Offset: 0x000150EC
			public unsafe Set<TSource> _set_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr__set_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Set<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr__set_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CC RID: 204
			// (get) Token: 0x06000309 RID: 777 RVA: 0x00016F14 File Offset: 0x00015114
			// (set) Token: 0x0600030A RID: 778 RVA: 0x00016F48 File Offset: 0x00015148
			public unsafe IEnumerator<TSource> __7__wrap2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr___7__wrap2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<TSource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._ExceptIterator_d__77<TSource>.NativeFieldInfoPtr___7__wrap2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001F3 RID: 499
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040001F4 RID: 500
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_TSource_0;

			// Token: 0x040001F5 RID: 501
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x040001F6 RID: 502
			private static readonly IntPtr NativeFieldInfoPtr_comparer;

			// Token: 0x040001F7 RID: 503
			private static readonly IntPtr NativeFieldInfoPtr___3__comparer;

			// Token: 0x040001F8 RID: 504
			private static readonly IntPtr NativeFieldInfoPtr_second;

			// Token: 0x040001F9 RID: 505
			private static readonly IntPtr NativeFieldInfoPtr___3__second;

			// Token: 0x040001FA RID: 506
			private static readonly IntPtr NativeFieldInfoPtr_first;

			// Token: 0x040001FB RID: 507
			private static readonly IntPtr NativeFieldInfoPtr___3__first;

			// Token: 0x040001FC RID: 508
			private static readonly IntPtr NativeFieldInfoPtr__set_5__2;

			// Token: 0x040001FD RID: 509
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap2;

			// Token: 0x040001FE RID: 510
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040001FF RID: 511
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000200 RID: 512
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000201 RID: 513
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x04000202 RID: 514
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TSource__get_Current_Private_Virtual_Final_New_get_TSource_0;

			// Token: 0x04000203 RID: 515
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000204 RID: 516
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000205 RID: 517
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TSource__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TSource_0;

			// Token: 0x04000206 RID: 518
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x0200003C RID: 60
		[ObfuscatedName("System.Linq.Enumerable/<OfTypeIterator>d__97`1")]
		public sealed class _OfTypeIterator_d__97<TResult> : Object
		{
			// Token: 0x0600030B RID: 779 RVA: 0x00016F70 File Offset: 0x00015170
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _OfTypeIterator_d__97(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable._OfTypeIterator_d__97<TResult>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._OfTypeIterator_d__97<TResult>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600030C RID: 780 RVA: 0x00016FD0 File Offset: 0x000151D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._OfTypeIterator_d__97<TResult>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600030D RID: 781 RVA: 0x00017014 File Offset: 0x00015214
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849182, XrefRangeEnd = 849200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._OfTypeIterator_d__97<TResult>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600030E RID: 782 RVA: 0x00017064 File Offset: 0x00015264
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849200, XrefRangeEnd = 849205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._OfTypeIterator_d__97<TResult>.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000D5 RID: 213
			// (get) Token: 0x0600030F RID: 783 RVA: 0x000170A8 File Offset: 0x000152A8
			public unsafe TResult System.Collections.Generic.IEnumerator<TResult>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._OfTypeIterator_d__97<TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TResult__get_Current_Private_Virtual_Final_New_get_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TResult>(intPtr, false, true);
				}
			}

			// Token: 0x06000310 RID: 784 RVA: 0x000170F8 File Offset: 0x000152F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849205, XrefRangeEnd = 849211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._OfTypeIterator_d__97<TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000D6 RID: 214
			// (get) Token: 0x06000311 RID: 785 RVA: 0x0001713C File Offset: 0x0001533C
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849211, XrefRangeEnd = 849213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._OfTypeIterator_d__97<TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000312 RID: 786 RVA: 0x00017194 File Offset: 0x00015394
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849213, XrefRangeEnd = 849218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<TResult> System_Collections_Generic_IEnumerable_TResult__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._OfTypeIterator_d__97<TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TResult__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<TResult>>(intPtr3) : null;
			}

			// Token: 0x06000313 RID: 787 RVA: 0x000171EC File Offset: 0x000153EC
			[CallerCount(0)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._OfTypeIterator_d__97<TResult>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06000314 RID: 788 RVA: 0x00017244 File Offset: 0x00015444
			// Note: this type is marked as 'beforefieldinit'.
			static _OfTypeIterator_d__97()
			{
				Il2CppClassPointerStore<Enumerable._OfTypeIterator_d__97<TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "<OfTypeIterator>d__97`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable._OfTypeIterator_d__97<TResult>>.NativeClassPtr);
				Enumerable._OfTypeIterator_d__97<TResult>.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._OfTypeIterator_d__97<TResult>>.NativeClassPtr, "<>1__state");
				Enumerable._OfTypeIterator_d__97<TResult>.NativeFieldInfoPtr_field_Private_TResult_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._OfTypeIterator_d__97<TResult>>.NativeClassPtr, "<>2__current");
				Enumerable._OfTypeIterator_d__97<TResult>.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._OfTypeIterator_d__97<TResult>>.NativeClassPtr, "<>l__initialThreadId");
				Enumerable._OfTypeIterator_d__97<TResult>.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._OfTypeIterator_d__97<TResult>>.NativeClassPtr, "source");
				Enumerable._OfTypeIterator_d__97<TResult>.NativeFieldInfoPtr___3__source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._OfTypeIterator_d__97<TResult>>.NativeClassPtr, "<>3__source");
				Enumerable._OfTypeIterator_d__97<TResult>.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._OfTypeIterator_d__97<TResult>>.NativeClassPtr, "<>7__wrap1");
				Enumerable._OfTypeIterator_d__97<TResult>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._OfTypeIterator_d__97<TResult>>.NativeClassPtr, 100663632);
				Enumerable._OfTypeIterator_d__97<TResult>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._OfTypeIterator_d__97<TResult>>.NativeClassPtr, 100663633);
				Enumerable._OfTypeIterator_d__97<TResult>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._OfTypeIterator_d__97<TResult>>.NativeClassPtr, 100663634);
				Enumerable._OfTypeIterator_d__97<TResult>.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._OfTypeIterator_d__97<TResult>>.NativeClassPtr, 100663635);
				Enumerable._OfTypeIterator_d__97<TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TResult__get_Current_Private_Virtual_Final_New_get_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._OfTypeIterator_d__97<TResult>>.NativeClassPtr, 100663636);
				Enumerable._OfTypeIterator_d__97<TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._OfTypeIterator_d__97<TResult>>.NativeClassPtr, 100663637);
				Enumerable._OfTypeIterator_d__97<TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._OfTypeIterator_d__97<TResult>>.NativeClassPtr, 100663638);
				Enumerable._OfTypeIterator_d__97<TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TResult__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._OfTypeIterator_d__97<TResult>>.NativeClassPtr, 100663639);
				Enumerable._OfTypeIterator_d__97<TResult>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._OfTypeIterator_d__97<TResult>>.NativeClassPtr, 100663640);
			}

			// Token: 0x06000315 RID: 789 RVA: 0x00002075 File Offset: 0x00000275
			public _OfTypeIterator_d__97(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000CF RID: 207
			// (get) Token: 0x06000316 RID: 790 RVA: 0x000173D8 File Offset: 0x000155D8
			// (set) Token: 0x06000317 RID: 791 RVA: 0x00017400 File Offset: 0x00015600
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._OfTypeIterator_d__97<TResult>.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._OfTypeIterator_d__97<TResult>.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170000D0 RID: 208
			// (get) Token: 0x06000318 RID: 792 RVA: 0x00017424 File Offset: 0x00015624
			// (set) Token: 0x06000319 RID: 793 RVA: 0x00017450 File Offset: 0x00015650
			public unsafe TResult field_Private_TResult_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._OfTypeIterator_d__97<TResult>.NativeFieldInfoPtr_field_Private_TResult_0);
					return IL2CPP.PointerToValueGeneric<TResult>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._OfTypeIterator_d__97<TResult>.NativeFieldInfoPtr_field_Private_TResult_0);
					Type typeFromHandle = typeof(TResult);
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

			// Token: 0x170000D1 RID: 209
			// (get) Token: 0x0600031A RID: 794 RVA: 0x0001750C File Offset: 0x0001570C
			// (set) Token: 0x0600031B RID: 795 RVA: 0x00017534 File Offset: 0x00015734
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._OfTypeIterator_d__97<TResult>.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._OfTypeIterator_d__97<TResult>.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x170000D2 RID: 210
			// (get) Token: 0x0600031C RID: 796 RVA: 0x00017558 File Offset: 0x00015758
			// (set) Token: 0x0600031D RID: 797 RVA: 0x0001758C File Offset: 0x0001578C
			public unsafe IEnumerable source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._OfTypeIterator_d__97<TResult>.NativeFieldInfoPtr_source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._OfTypeIterator_d__97<TResult>.NativeFieldInfoPtr_source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D3 RID: 211
			// (get) Token: 0x0600031E RID: 798 RVA: 0x000175B4 File Offset: 0x000157B4
			// (set) Token: 0x0600031F RID: 799 RVA: 0x000175E8 File Offset: 0x000157E8
			public unsafe IEnumerable __3__source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._OfTypeIterator_d__97<TResult>.NativeFieldInfoPtr___3__source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._OfTypeIterator_d__97<TResult>.NativeFieldInfoPtr___3__source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D4 RID: 212
			// (get) Token: 0x06000320 RID: 800 RVA: 0x00017610 File Offset: 0x00015810
			// (set) Token: 0x06000321 RID: 801 RVA: 0x00017644 File Offset: 0x00015844
			public unsafe IEnumerator __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._OfTypeIterator_d__97<TResult>.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._OfTypeIterator_d__97<TResult>.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000207 RID: 519
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000208 RID: 520
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_TResult_0;

			// Token: 0x04000209 RID: 521
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x0400020A RID: 522
			private static readonly IntPtr NativeFieldInfoPtr_source;

			// Token: 0x0400020B RID: 523
			private static readonly IntPtr NativeFieldInfoPtr___3__source;

			// Token: 0x0400020C RID: 524
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x0400020D RID: 525
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400020E RID: 526
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400020F RID: 527
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000210 RID: 528
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x04000211 RID: 529
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TResult__get_Current_Private_Virtual_Final_New_get_TResult_0;

			// Token: 0x04000212 RID: 530
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000213 RID: 531
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000214 RID: 532
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TResult__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TResult_0;

			// Token: 0x04000215 RID: 533
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x0200003D RID: 61
		[ObfuscatedName("System.Linq.Enumerable/<CastIterator>d__99`1")]
		public sealed class _CastIterator_d__99<TResult> : Object
		{
			// Token: 0x06000322 RID: 802 RVA: 0x0001766C File Offset: 0x0001586C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _CastIterator_d__99(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable._CastIterator_d__99<TResult>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._CastIterator_d__99<TResult>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000323 RID: 803 RVA: 0x000176CC File Offset: 0x000158CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._CastIterator_d__99<TResult>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000324 RID: 804 RVA: 0x00017710 File Offset: 0x00015910
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849218, XrefRangeEnd = 849235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._CastIterator_d__99<TResult>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000325 RID: 805 RVA: 0x00017760 File Offset: 0x00015960
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849235, XrefRangeEnd = 849240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._CastIterator_d__99<TResult>.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000DD RID: 221
			// (get) Token: 0x06000326 RID: 806 RVA: 0x000177A4 File Offset: 0x000159A4
			public unsafe TResult System.Collections.Generic.IEnumerator<TResult>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._CastIterator_d__99<TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TResult__get_Current_Private_Virtual_Final_New_get_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TResult>(intPtr, false, true);
				}
			}

			// Token: 0x06000327 RID: 807 RVA: 0x000177F4 File Offset: 0x000159F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849240, XrefRangeEnd = 849246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._CastIterator_d__99<TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000DE RID: 222
			// (get) Token: 0x06000328 RID: 808 RVA: 0x00017838 File Offset: 0x00015A38
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849246, XrefRangeEnd = 849248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._CastIterator_d__99<TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000329 RID: 809 RVA: 0x00017890 File Offset: 0x00015A90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849248, XrefRangeEnd = 849253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<TResult> System_Collections_Generic_IEnumerable_TResult__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._CastIterator_d__99<TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TResult__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<TResult>>(intPtr3) : null;
			}

			// Token: 0x0600032A RID: 810 RVA: 0x000178E8 File Offset: 0x00015AE8
			[CallerCount(0)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._CastIterator_d__99<TResult>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x0600032B RID: 811 RVA: 0x00017940 File Offset: 0x00015B40
			// Note: this type is marked as 'beforefieldinit'.
			static _CastIterator_d__99()
			{
				Il2CppClassPointerStore<Enumerable._CastIterator_d__99<TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "<CastIterator>d__99`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable._CastIterator_d__99<TResult>>.NativeClassPtr);
				Enumerable._CastIterator_d__99<TResult>.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._CastIterator_d__99<TResult>>.NativeClassPtr, "<>1__state");
				Enumerable._CastIterator_d__99<TResult>.NativeFieldInfoPtr_field_Private_TResult_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._CastIterator_d__99<TResult>>.NativeClassPtr, "<>2__current");
				Enumerable._CastIterator_d__99<TResult>.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._CastIterator_d__99<TResult>>.NativeClassPtr, "<>l__initialThreadId");
				Enumerable._CastIterator_d__99<TResult>.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._CastIterator_d__99<TResult>>.NativeClassPtr, "source");
				Enumerable._CastIterator_d__99<TResult>.NativeFieldInfoPtr___3__source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._CastIterator_d__99<TResult>>.NativeClassPtr, "<>3__source");
				Enumerable._CastIterator_d__99<TResult>.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._CastIterator_d__99<TResult>>.NativeClassPtr, "<>7__wrap1");
				Enumerable._CastIterator_d__99<TResult>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._CastIterator_d__99<TResult>>.NativeClassPtr, 100663641);
				Enumerable._CastIterator_d__99<TResult>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._CastIterator_d__99<TResult>>.NativeClassPtr, 100663642);
				Enumerable._CastIterator_d__99<TResult>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._CastIterator_d__99<TResult>>.NativeClassPtr, 100663643);
				Enumerable._CastIterator_d__99<TResult>.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._CastIterator_d__99<TResult>>.NativeClassPtr, 100663644);
				Enumerable._CastIterator_d__99<TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TResult__get_Current_Private_Virtual_Final_New_get_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._CastIterator_d__99<TResult>>.NativeClassPtr, 100663645);
				Enumerable._CastIterator_d__99<TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._CastIterator_d__99<TResult>>.NativeClassPtr, 100663646);
				Enumerable._CastIterator_d__99<TResult>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._CastIterator_d__99<TResult>>.NativeClassPtr, 100663647);
				Enumerable._CastIterator_d__99<TResult>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TResult__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._CastIterator_d__99<TResult>>.NativeClassPtr, 100663648);
				Enumerable._CastIterator_d__99<TResult>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._CastIterator_d__99<TResult>>.NativeClassPtr, 100663649);
			}

			// Token: 0x0600032C RID: 812 RVA: 0x00002075 File Offset: 0x00000275
			public _CastIterator_d__99(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000D7 RID: 215
			// (get) Token: 0x0600032D RID: 813 RVA: 0x00017AD4 File Offset: 0x00015CD4
			// (set) Token: 0x0600032E RID: 814 RVA: 0x00017AFC File Offset: 0x00015CFC
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._CastIterator_d__99<TResult>.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._CastIterator_d__99<TResult>.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170000D8 RID: 216
			// (get) Token: 0x0600032F RID: 815 RVA: 0x00017B20 File Offset: 0x00015D20
			// (set) Token: 0x06000330 RID: 816 RVA: 0x00017B4C File Offset: 0x00015D4C
			public unsafe TResult field_Private_TResult_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._CastIterator_d__99<TResult>.NativeFieldInfoPtr_field_Private_TResult_0);
					return IL2CPP.PointerToValueGeneric<TResult>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._CastIterator_d__99<TResult>.NativeFieldInfoPtr_field_Private_TResult_0);
					Type typeFromHandle = typeof(TResult);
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

			// Token: 0x170000D9 RID: 217
			// (get) Token: 0x06000331 RID: 817 RVA: 0x00017C08 File Offset: 0x00015E08
			// (set) Token: 0x06000332 RID: 818 RVA: 0x00017C30 File Offset: 0x00015E30
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._CastIterator_d__99<TResult>.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._CastIterator_d__99<TResult>.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x170000DA RID: 218
			// (get) Token: 0x06000333 RID: 819 RVA: 0x00017C54 File Offset: 0x00015E54
			// (set) Token: 0x06000334 RID: 820 RVA: 0x00017C88 File Offset: 0x00015E88
			public unsafe IEnumerable source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._CastIterator_d__99<TResult>.NativeFieldInfoPtr_source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._CastIterator_d__99<TResult>.NativeFieldInfoPtr_source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000DB RID: 219
			// (get) Token: 0x06000335 RID: 821 RVA: 0x00017CB0 File Offset: 0x00015EB0
			// (set) Token: 0x06000336 RID: 822 RVA: 0x00017CE4 File Offset: 0x00015EE4
			public unsafe IEnumerable __3__source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._CastIterator_d__99<TResult>.NativeFieldInfoPtr___3__source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._CastIterator_d__99<TResult>.NativeFieldInfoPtr___3__source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000DC RID: 220
			// (get) Token: 0x06000337 RID: 823 RVA: 0x00017D0C File Offset: 0x00015F0C
			// (set) Token: 0x06000338 RID: 824 RVA: 0x00017D40 File Offset: 0x00015F40
			public unsafe IEnumerator __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._CastIterator_d__99<TResult>.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._CastIterator_d__99<TResult>.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000216 RID: 534
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000217 RID: 535
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_TResult_0;

			// Token: 0x04000218 RID: 536
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x04000219 RID: 537
			private static readonly IntPtr NativeFieldInfoPtr_source;

			// Token: 0x0400021A RID: 538
			private static readonly IntPtr NativeFieldInfoPtr___3__source;

			// Token: 0x0400021B RID: 539
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x0400021C RID: 540
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400021D RID: 541
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400021E RID: 542
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400021F RID: 543
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x04000220 RID: 544
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TResult__get_Current_Private_Virtual_Final_New_get_TResult_0;

			// Token: 0x04000221 RID: 545
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000222 RID: 546
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000223 RID: 547
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_TResult__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_TResult_0;

			// Token: 0x04000224 RID: 548
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x0200003E RID: 62
		[ObfuscatedName("System.Linq.Enumerable/<RangeIterator>d__115")]
		public sealed class _RangeIterator_d__115 : Object
		{
			// Token: 0x06000339 RID: 825 RVA: 0x00017D68 File Offset: 0x00015F68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _RangeIterator_d__115(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Enumerable._RangeIterator_d__115>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._RangeIterator_d__115.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600033A RID: 826 RVA: 0x00017DC8 File Offset: 0x00015FC8
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._RangeIterator_d__115.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600033B RID: 827 RVA: 0x00017E0C File Offset: 0x0001600C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849253, XrefRangeEnd = 849254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._RangeIterator_d__115.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170000E7 RID: 231
			// (get) Token: 0x0600033C RID: 828 RVA: 0x00017E5C File Offset: 0x0001605C
			public unsafe int System.Collections.Generic.IEnumerator<System.Int32>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._RangeIterator_d__115.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Int32__get_Current_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600033D RID: 829 RVA: 0x00017EAC File Offset: 0x000160AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849254, XrefRangeEnd = 849260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._RangeIterator_d__115.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000E8 RID: 232
			// (get) Token: 0x0600033E RID: 830 RVA: 0x00017EF0 File Offset: 0x000160F0
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849260, XrefRangeEnd = 849263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._RangeIterator_d__115.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600033F RID: 831 RVA: 0x00017F48 File Offset: 0x00016148
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 849263, XrefRangeEnd = 849270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<int> System_Collections_Generic_IEnumerable_System_Int32__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._RangeIterator_d__115.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Int32__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<int>>(intPtr3) : null;
			}

			// Token: 0x06000340 RID: 832 RVA: 0x00017FA0 File Offset: 0x000161A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Enumerable._RangeIterator_d__115.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06000341 RID: 833 RVA: 0x00017FF8 File Offset: 0x000161F8
			// Note: this type is marked as 'beforefieldinit'.
			static _RangeIterator_d__115()
			{
				Il2CppClassPointerStore<Enumerable._RangeIterator_d__115>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Enumerable>.NativeClassPtr, "<RangeIterator>d__115");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Enumerable._RangeIterator_d__115>.NativeClassPtr);
				Enumerable._RangeIterator_d__115.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._RangeIterator_d__115>.NativeClassPtr, "<>1__state");
				Enumerable._RangeIterator_d__115.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._RangeIterator_d__115>.NativeClassPtr, "<>2__current");
				Enumerable._RangeIterator_d__115.NativeFieldInfoPtr_field_Private_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._RangeIterator_d__115>.NativeClassPtr, "<>l__initialThreadId");
				Enumerable._RangeIterator_d__115.NativeFieldInfoPtr_start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._RangeIterator_d__115>.NativeClassPtr, "start");
				Enumerable._RangeIterator_d__115.NativeFieldInfoPtr___3__start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._RangeIterator_d__115>.NativeClassPtr, "<>3__start");
				Enumerable._RangeIterator_d__115.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._RangeIterator_d__115>.NativeClassPtr, "count");
				Enumerable._RangeIterator_d__115.NativeFieldInfoPtr___3__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._RangeIterator_d__115>.NativeClassPtr, "<>3__count");
				Enumerable._RangeIterator_d__115.NativeFieldInfoPtr__i_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Enumerable._RangeIterator_d__115>.NativeClassPtr, "<i>5__2");
				Enumerable._RangeIterator_d__115.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._RangeIterator_d__115>.NativeClassPtr, 100663650);
				Enumerable._RangeIterator_d__115.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._RangeIterator_d__115>.NativeClassPtr, 100663651);
				Enumerable._RangeIterator_d__115.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._RangeIterator_d__115>.NativeClassPtr, 100663652);
				Enumerable._RangeIterator_d__115.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Int32__get_Current_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._RangeIterator_d__115>.NativeClassPtr, 100663653);
				Enumerable._RangeIterator_d__115.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._RangeIterator_d__115>.NativeClassPtr, 100663654);
				Enumerable._RangeIterator_d__115.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._RangeIterator_d__115>.NativeClassPtr, 100663655);
				Enumerable._RangeIterator_d__115.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Int32__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._RangeIterator_d__115>.NativeClassPtr, 100663656);
				Enumerable._RangeIterator_d__115.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Enumerable._RangeIterator_d__115>.NativeClassPtr, 100663657);
			}

			// Token: 0x06000342 RID: 834 RVA: 0x00002075 File Offset: 0x00000275
			public _RangeIterator_d__115(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000DF RID: 223
			// (get) Token: 0x06000343 RID: 835 RVA: 0x00018164 File Offset: 0x00016364
			// (set) Token: 0x06000344 RID: 836 RVA: 0x0001818C File Offset: 0x0001638C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._RangeIterator_d__115.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._RangeIterator_d__115.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170000E0 RID: 224
			// (get) Token: 0x06000345 RID: 837 RVA: 0x000181B0 File Offset: 0x000163B0
			// (set) Token: 0x06000346 RID: 838 RVA: 0x000181D8 File Offset: 0x000163D8
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._RangeIterator_d__115.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._RangeIterator_d__115.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x170000E1 RID: 225
			// (get) Token: 0x06000347 RID: 839 RVA: 0x000181FC File Offset: 0x000163FC
			// (set) Token: 0x06000348 RID: 840 RVA: 0x00018224 File Offset: 0x00016424
			public unsafe int field_Private_Int32_2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._RangeIterator_d__115.NativeFieldInfoPtr_field_Private_Int32_2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._RangeIterator_d__115.NativeFieldInfoPtr_field_Private_Int32_2)) = value;
				}
			}

			// Token: 0x170000E2 RID: 226
			// (get) Token: 0x06000349 RID: 841 RVA: 0x00018248 File Offset: 0x00016448
			// (set) Token: 0x0600034A RID: 842 RVA: 0x00018270 File Offset: 0x00016470
			public unsafe int start
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._RangeIterator_d__115.NativeFieldInfoPtr_start);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._RangeIterator_d__115.NativeFieldInfoPtr_start)) = value;
				}
			}

			// Token: 0x170000E3 RID: 227
			// (get) Token: 0x0600034B RID: 843 RVA: 0x00018294 File Offset: 0x00016494
			// (set) Token: 0x0600034C RID: 844 RVA: 0x000182BC File Offset: 0x000164BC
			public unsafe int __3__start
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._RangeIterator_d__115.NativeFieldInfoPtr___3__start);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._RangeIterator_d__115.NativeFieldInfoPtr___3__start)) = value;
				}
			}

			// Token: 0x170000E4 RID: 228
			// (get) Token: 0x0600034D RID: 845 RVA: 0x000182E0 File Offset: 0x000164E0
			// (set) Token: 0x0600034E RID: 846 RVA: 0x00018308 File Offset: 0x00016508
			public unsafe int count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._RangeIterator_d__115.NativeFieldInfoPtr_count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._RangeIterator_d__115.NativeFieldInfoPtr_count)) = value;
				}
			}

			// Token: 0x170000E5 RID: 229
			// (get) Token: 0x0600034F RID: 847 RVA: 0x0001832C File Offset: 0x0001652C
			// (set) Token: 0x06000350 RID: 848 RVA: 0x00018354 File Offset: 0x00016554
			public unsafe int __3__count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._RangeIterator_d__115.NativeFieldInfoPtr___3__count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._RangeIterator_d__115.NativeFieldInfoPtr___3__count)) = value;
				}
			}

			// Token: 0x170000E6 RID: 230
			// (get) Token: 0x06000351 RID: 849 RVA: 0x00018378 File Offset: 0x00016578
			// (set) Token: 0x06000352 RID: 850 RVA: 0x000183A0 File Offset: 0x000165A0
			public unsafe int _i_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._RangeIterator_d__115.NativeFieldInfoPtr__i_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Enumerable._RangeIterator_d__115.NativeFieldInfoPtr__i_5__2)) = value;
				}
			}

			// Token: 0x04000225 RID: 549
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000226 RID: 550
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x04000227 RID: 551
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_2;

			// Token: 0x04000228 RID: 552
			private static readonly IntPtr NativeFieldInfoPtr_start;

			// Token: 0x04000229 RID: 553
			private static readonly IntPtr NativeFieldInfoPtr___3__start;

			// Token: 0x0400022A RID: 554
			private static readonly IntPtr NativeFieldInfoPtr_count;

			// Token: 0x0400022B RID: 555
			private static readonly IntPtr NativeFieldInfoPtr___3__count;

			// Token: 0x0400022C RID: 556
			private static readonly IntPtr NativeFieldInfoPtr__i_5__2;

			// Token: 0x0400022D RID: 557
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400022E RID: 558
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400022F RID: 559
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000230 RID: 560
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Int32__get_Current_Private_Virtual_Final_New_get_Int32_0;

			// Token: 0x04000231 RID: 561
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000232 RID: 562
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000233 RID: 563
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Int32__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Int32_0;

			// Token: 0x04000234 RID: 564
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x0200003F RID: 63
		private sealed class MethodInfoStoreGeneric_Where_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0<TSource>
		{
			// Token: 0x04000235 RID: 565
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Where_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x02000040 RID: 64
		private sealed class MethodInfoStoreGeneric_Where_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Func_3_TSource_Int32_Boolean_0<TSource>
		{
			// Token: 0x04000236 RID: 566
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Where_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Func_3_TSource_Int32_Boolean_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x02000041 RID: 65
		private sealed class MethodInfoStoreGeneric_WhereIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Func_3_TSource_Int32_Boolean_0<TSource>
		{
			// Token: 0x04000237 RID: 567
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_WhereIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Func_3_TSource_Int32_Boolean_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x02000042 RID: 66
		private sealed class MethodInfoStoreGeneric_Select_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_TResult_0<TSource, TResult>
		{
			// Token: 0x04000238 RID: 568
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Select_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_TResult_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000043 RID: 67
		private sealed class MethodInfoStoreGeneric_Select_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_3_TSource_Int32_TResult_0<TSource, TResult>
		{
			// Token: 0x04000239 RID: 569
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Select_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_3_TSource_Int32_TResult_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000044 RID: 68
		private sealed class MethodInfoStoreGeneric_SelectIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_3_TSource_Int32_TResult_0<TSource, TResult>
		{
			// Token: 0x0400023A RID: 570
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_SelectIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_3_TSource_Int32_TResult_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000045 RID: 69
		private sealed class MethodInfoStoreGeneric_CombinePredicates_Private_Static_Func_2_TSource_Boolean_Func_2_TSource_Boolean_Func_2_TSource_Boolean_0<TSource>
		{
			// Token: 0x0400023B RID: 571
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_CombinePredicates_Private_Static_Func_2_TSource_Boolean_Func_2_TSource_Boolean_Func_2_TSource_Boolean_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x02000046 RID: 70
		private sealed class MethodInfoStoreGeneric_CombineSelectors_Private_Static_Func_2_TSource_TResult_Func_2_TSource_TMiddle_Func_2_TMiddle_TResult_0<TSource, TMiddle, TResult>
		{
			// Token: 0x0400023C RID: 572
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_CombineSelectors_Private_Static_Func_2_TSource_TResult_Func_2_TSource_TMiddle_Func_2_TMiddle_TResult_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TMiddle>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000047 RID: 71
		private sealed class MethodInfoStoreGeneric_SelectMany_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_IEnumerable_1_TResult_0<TSource, TResult>
		{
			// Token: 0x0400023D RID: 573
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_SelectMany_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_IEnumerable_1_TResult_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000048 RID: 72
		private sealed class MethodInfoStoreGeneric_SelectManyIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_IEnumerable_1_TResult_0<TSource, TResult>
		{
			// Token: 0x0400023E RID: 574
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_SelectManyIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_IEnumerable_1_TResult_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000049 RID: 73
		private sealed class MethodInfoStoreGeneric_SelectMany_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_IEnumerable_1_TCollection_Func_3_TSource_TCollection_TResult_0<TSource, TCollection, TResult>
		{
			// Token: 0x0400023F RID: 575
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_SelectMany_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_IEnumerable_1_TCollection_Func_3_TSource_TCollection_TResult_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TCollection>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200004A RID: 74
		private sealed class MethodInfoStoreGeneric_SelectManyIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_IEnumerable_1_TCollection_Func_3_TSource_TCollection_TResult_0<TSource, TCollection, TResult>
		{
			// Token: 0x04000240 RID: 576
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_SelectManyIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TSource_Func_2_TSource_IEnumerable_1_TCollection_Func_3_TSource_TCollection_TResult_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TCollection>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200004B RID: 75
		private sealed class MethodInfoStoreGeneric_Take_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Int32_0<TSource>
		{
			// Token: 0x04000241 RID: 577
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Take_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Int32_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x0200004C RID: 76
		private sealed class MethodInfoStoreGeneric_TakeIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Int32_0<TSource>
		{
			// Token: 0x04000242 RID: 578
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_TakeIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Int32_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x0200004D RID: 77
		private sealed class MethodInfoStoreGeneric_Skip_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Int32_0<TSource>
		{
			// Token: 0x04000243 RID: 579
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Skip_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Int32_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x0200004E RID: 78
		private sealed class MethodInfoStoreGeneric_SkipIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Int32_0<TSource>
		{
			// Token: 0x04000244 RID: 580
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_SkipIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_Int32_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x0200004F RID: 79
		private sealed class MethodInfoStoreGeneric_Join_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TOuter_IEnumerable_1_TInner_Func_2_TOuter_TKey_Func_2_TInner_TKey_Func_3_TOuter_TInner_TResult_0<TOuter, TInner, TKey, TResult>
		{
			// Token: 0x04000245 RID: 581
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Join_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TOuter_IEnumerable_1_TInner_Func_2_TOuter_TKey_Func_2_TInner_TKey_Func_3_TOuter_TInner_TResult_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TOuter>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TInner>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000050 RID: 80
		private sealed class MethodInfoStoreGeneric_JoinIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TOuter_IEnumerable_1_TInner_Func_2_TOuter_TKey_Func_2_TInner_TKey_Func_3_TOuter_TInner_TResult_IEqualityComparer_1_TKey_0<TOuter, TInner, TKey, TResult>
		{
			// Token: 0x04000246 RID: 582
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_JoinIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TOuter_IEnumerable_1_TInner_Func_2_TOuter_TKey_Func_2_TInner_TKey_Func_3_TOuter_TInner_TResult_IEqualityComparer_1_TKey_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TOuter>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TInner>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000051 RID: 81
		private sealed class MethodInfoStoreGeneric_OrderBy_Public_Static_IOrderedEnumerable_1_TSource_IEnumerable_1_TSource_Func_2_TSource_TKey_0<TSource, TKey>
		{
			// Token: 0x04000247 RID: 583
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_OrderBy_Public_Static_IOrderedEnumerable_1_TSource_IEnumerable_1_TSource_Func_2_TSource_TKey_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000052 RID: 82
		private sealed class MethodInfoStoreGeneric_OrderByDescending_Public_Static_IOrderedEnumerable_1_TSource_IEnumerable_1_TSource_Func_2_TSource_TKey_0<TSource, TKey>
		{
			// Token: 0x04000248 RID: 584
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_OrderByDescending_Public_Static_IOrderedEnumerable_1_TSource_IEnumerable_1_TSource_Func_2_TSource_TKey_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000053 RID: 83
		private sealed class MethodInfoStoreGeneric_ThenBy_Public_Static_IOrderedEnumerable_1_TSource_IOrderedEnumerable_1_TSource_Func_2_TSource_TKey_0<TSource, TKey>
		{
			// Token: 0x04000249 RID: 585
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_ThenBy_Public_Static_IOrderedEnumerable_1_TSource_IOrderedEnumerable_1_TSource_Func_2_TSource_TKey_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000054 RID: 84
		private sealed class MethodInfoStoreGeneric_GroupBy_Public_Static_IEnumerable_1_IGrouping_2_TKey_TSource_IEnumerable_1_TSource_Func_2_TSource_TKey_0<TSource, TKey>
		{
			// Token: 0x0400024A RID: 586
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_GroupBy_Public_Static_IEnumerable_1_IGrouping_2_TKey_TSource_IEnumerable_1_TSource_Func_2_TSource_TKey_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000055 RID: 85
		private sealed class MethodInfoStoreGeneric_GroupBy_Public_Static_IEnumerable_1_IGrouping_2_TKey_TElement_IEnumerable_1_TSource_Func_2_TSource_TKey_Func_2_TSource_TElement_0<TSource, TKey, TElement>
		{
			// Token: 0x0400024B RID: 587
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_GroupBy_Public_Static_IEnumerable_1_IGrouping_2_TKey_TElement_IEnumerable_1_TSource_Func_2_TSource_TKey_Func_2_TSource_TElement_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000056 RID: 86
		private sealed class MethodInfoStoreGeneric_Concat_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_0<TSource>
		{
			// Token: 0x0400024C RID: 588
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Concat_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x02000057 RID: 87
		private sealed class MethodInfoStoreGeneric_ConcatIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_0<TSource>
		{
			// Token: 0x0400024D RID: 589
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_ConcatIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x02000058 RID: 88
		private sealed class MethodInfoStoreGeneric_Zip_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TFirst_IEnumerable_1_TSecond_Func_3_TFirst_TSecond_TResult_0<TFirst, TSecond, TResult>
		{
			// Token: 0x0400024E RID: 590
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Zip_Public_Static_IEnumerable_1_TResult_IEnumerable_1_TFirst_IEnumerable_1_TSecond_Func_3_TFirst_TSecond_TResult_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TFirst>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSecond>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000059 RID: 89
		private sealed class MethodInfoStoreGeneric_ZipIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TFirst_IEnumerable_1_TSecond_Func_3_TFirst_TSecond_TResult_0<TFirst, TSecond, TResult>
		{
			// Token: 0x0400024F RID: 591
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_ZipIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_1_TFirst_IEnumerable_1_TSecond_Func_3_TFirst_TSecond_TResult_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TFirst>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSecond>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200005A RID: 90
		private sealed class MethodInfoStoreGeneric_Distinct_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_0<TSource>
		{
			// Token: 0x04000250 RID: 592
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Distinct_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x0200005B RID: 91
		private sealed class MethodInfoStoreGeneric_DistinctIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0<TSource>
		{
			// Token: 0x04000251 RID: 593
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_DistinctIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x0200005C RID: 92
		private sealed class MethodInfoStoreGeneric_Union_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_0<TSource>
		{
			// Token: 0x04000252 RID: 594
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Union_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x0200005D RID: 93
		private sealed class MethodInfoStoreGeneric_UnionIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0<TSource>
		{
			// Token: 0x04000253 RID: 595
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_UnionIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x0200005E RID: 94
		private sealed class MethodInfoStoreGeneric_Except_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_0<TSource>
		{
			// Token: 0x04000254 RID: 596
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Except_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x0200005F RID: 95
		private sealed class MethodInfoStoreGeneric_Except_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0<TSource>
		{
			// Token: 0x04000255 RID: 597
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Except_Public_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x02000060 RID: 96
		private sealed class MethodInfoStoreGeneric_ExceptIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0<TSource>
		{
			// Token: 0x04000256 RID: 598
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_ExceptIterator_Private_Static_IEnumerable_1_TSource_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x02000061 RID: 97
		private sealed class MethodInfoStoreGeneric_SequenceEqual_Public_Static_Boolean_IEnumerable_1_TSource_IEnumerable_1_TSource_0<TSource>
		{
			// Token: 0x04000257 RID: 599
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_SequenceEqual_Public_Static_Boolean_IEnumerable_1_TSource_IEnumerable_1_TSource_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x02000062 RID: 98
		private sealed class MethodInfoStoreGeneric_SequenceEqual_Public_Static_Boolean_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0<TSource>
		{
			// Token: 0x04000258 RID: 600
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_SequenceEqual_Public_Static_Boolean_IEnumerable_1_TSource_IEnumerable_1_TSource_IEqualityComparer_1_TSource_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x02000063 RID: 99
		private sealed class MethodInfoStoreGeneric_ToArray_Public_Static_Il2CppArrayBase_1_TSource_IEnumerable_1_TSource_0<TSource>
		{
			// Token: 0x04000259 RID: 601
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_ToArray_Public_Static_Il2CppArrayBase_1_TSource_IEnumerable_1_TSource_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x02000064 RID: 100
		private sealed class MethodInfoStoreGeneric_ToList_Public_Static_List_1_TSource_IEnumerable_1_TSource_0<TSource>
		{
			// Token: 0x0400025A RID: 602
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_ToList_Public_Static_List_1_TSource_IEnumerable_1_TSource_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x02000065 RID: 101
		private sealed class MethodInfoStoreGeneric_ToDictionary_Public_Static_Dictionary_2_TKey_TSource_IEnumerable_1_TSource_Func_2_TSource_TKey_0<TSource, TKey>
		{
			// Token: 0x0400025B RID: 603
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_ToDictionary_Public_Static_Dictionary_2_TKey_TSource_IEnumerable_1_TSource_Func_2_TSource_TKey_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000066 RID: 102
		private sealed class MethodInfoStoreGeneric_ToDictionary_Public_Static_Dictionary_2_TKey_TElement_IEnumerable_1_TSource_Func_2_TSource_TKey_Func_2_TSource_TElement_0<TSource, TKey, TElement>
		{
			// Token: 0x0400025C RID: 604
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_ToDictionary_Public_Static_Dictionary_2_TKey_TElement_IEnumerable_1_TSource_Func_2_TSource_TKey_Func_2_TSource_TElement_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000067 RID: 103
		private sealed class MethodInfoStoreGeneric_ToDictionary_Public_Static_Dictionary_2_TKey_TElement_IEnumerable_1_TSource_Func_2_TSource_TKey_Func_2_TSource_TElement_IEqualityComparer_1_TKey_0<TSource, TKey, TElement>
		{
			// Token: 0x0400025D RID: 605
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_ToDictionary_Public_Static_Dictionary_2_TKey_TElement_IEnumerable_1_TSource_Func_2_TSource_TKey_Func_2_TSource_TElement_IEqualityComparer_1_TKey_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000068 RID: 104
		private sealed class MethodInfoStoreGeneric_OfType_Public_Static_IEnumerable_1_TResult_IEnumerable_0<TResult>
		{
			// Token: 0x0400025E RID: 606
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_OfType_Public_Static_IEnumerable_1_TResult_IEnumerable_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}

		// Token: 0x02000069 RID: 105
		private sealed class MethodInfoStoreGeneric_OfTypeIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_0<TResult>
		{
			// Token: 0x0400025F RID: 607
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_OfTypeIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006A RID: 106
		private sealed class MethodInfoStoreGeneric_Cast_Public_Static_IEnumerable_1_TResult_IEnumerable_0<TResult>
		{
			// Token: 0x04000260 RID: 608
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Cast_Public_Static_IEnumerable_1_TResult_IEnumerable_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006B RID: 107
		private sealed class MethodInfoStoreGeneric_CastIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_0<TResult>
		{
			// Token: 0x04000261 RID: 609
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_CastIterator_Private_Static_IEnumerable_1_TResult_IEnumerable_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006C RID: 108
		private sealed class MethodInfoStoreGeneric_First_Public_Static_TSource_IEnumerable_1_TSource_0<TSource>
		{
			// Token: 0x04000262 RID: 610
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_First_Public_Static_TSource_IEnumerable_1_TSource_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006D RID: 109
		private sealed class MethodInfoStoreGeneric_First_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0<TSource>
		{
			// Token: 0x04000263 RID: 611
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_First_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006E RID: 110
		private sealed class MethodInfoStoreGeneric_FirstOrDefault_Public_Static_TSource_IEnumerable_1_TSource_0<TSource>
		{
			// Token: 0x04000264 RID: 612
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_FirstOrDefault_Public_Static_TSource_IEnumerable_1_TSource_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006F RID: 111
		private sealed class MethodInfoStoreGeneric_FirstOrDefault_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0<TSource>
		{
			// Token: 0x04000265 RID: 613
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_FirstOrDefault_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x02000070 RID: 112
		private sealed class MethodInfoStoreGeneric_Last_Public_Static_TSource_IEnumerable_1_TSource_0<TSource>
		{
			// Token: 0x04000266 RID: 614
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Last_Public_Static_TSource_IEnumerable_1_TSource_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x02000071 RID: 113
		private sealed class MethodInfoStoreGeneric_LastOrDefault_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0<TSource>
		{
			// Token: 0x04000267 RID: 615
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_LastOrDefault_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x02000072 RID: 114
		private sealed class MethodInfoStoreGeneric_Single_Public_Static_TSource_IEnumerable_1_TSource_0<TSource>
		{
			// Token: 0x04000268 RID: 616
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Single_Public_Static_TSource_IEnumerable_1_TSource_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x02000073 RID: 115
		private sealed class MethodInfoStoreGeneric_Single_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0<TSource>
		{
			// Token: 0x04000269 RID: 617
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Single_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x02000074 RID: 116
		private sealed class MethodInfoStoreGeneric_SingleOrDefault_Public_Static_TSource_IEnumerable_1_TSource_0<TSource>
		{
			// Token: 0x0400026A RID: 618
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_SingleOrDefault_Public_Static_TSource_IEnumerable_1_TSource_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x02000075 RID: 117
		private sealed class MethodInfoStoreGeneric_SingleOrDefault_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0<TSource>
		{
			// Token: 0x0400026B RID: 619
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_SingleOrDefault_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_Boolean_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x02000076 RID: 118
		private sealed class MethodInfoStoreGeneric_ElementAt_Public_Static_TSource_IEnumerable_1_TSource_Int32_0<TSource>
		{
			// Token: 0x0400026C RID: 620
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_ElementAt_Public_Static_TSource_IEnumerable_1_TSource_Int32_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x02000077 RID: 119
		private sealed class MethodInfoStoreGeneric_Empty_Public_Static_IEnumerable_1_TResult_0<TResult>
		{
			// Token: 0x0400026D RID: 621
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Empty_Public_Static_IEnumerable_1_TResult_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}

		// Token: 0x02000078 RID: 120
		private sealed class MethodInfoStoreGeneric_Any_Public_Static_Boolean_IEnumerable_1_TSource_0<TSource>
		{
			// Token: 0x0400026E RID: 622
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Any_Public_Static_Boolean_IEnumerable_1_TSource_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x02000079 RID: 121
		private sealed class MethodInfoStoreGeneric_Any_Public_Static_Boolean_IEnumerable_1_TSource_Func_2_TSource_Boolean_0<TSource>
		{
			// Token: 0x0400026F RID: 623
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Any_Public_Static_Boolean_IEnumerable_1_TSource_Func_2_TSource_Boolean_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x0200007A RID: 122
		private sealed class MethodInfoStoreGeneric_All_Public_Static_Boolean_IEnumerable_1_TSource_Func_2_TSource_Boolean_0<TSource>
		{
			// Token: 0x04000270 RID: 624
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_All_Public_Static_Boolean_IEnumerable_1_TSource_Func_2_TSource_Boolean_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x0200007B RID: 123
		private sealed class MethodInfoStoreGeneric_Count_Public_Static_Int32_IEnumerable_1_TSource_0<TSource>
		{
			// Token: 0x04000271 RID: 625
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Count_Public_Static_Int32_IEnumerable_1_TSource_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x0200007C RID: 124
		private sealed class MethodInfoStoreGeneric_Count_Public_Static_Int32_IEnumerable_1_TSource_Func_2_TSource_Boolean_0<TSource>
		{
			// Token: 0x04000272 RID: 626
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Count_Public_Static_Int32_IEnumerable_1_TSource_Func_2_TSource_Boolean_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x0200007D RID: 125
		private sealed class MethodInfoStoreGeneric_Contains_Public_Static_Boolean_IEnumerable_1_TSource_TSource_0<TSource>
		{
			// Token: 0x04000273 RID: 627
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Contains_Public_Static_Boolean_IEnumerable_1_TSource_TSource_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x0200007E RID: 126
		private sealed class MethodInfoStoreGeneric_Contains_Public_Static_Boolean_IEnumerable_1_TSource_TSource_IEqualityComparer_1_TSource_0<TSource>
		{
			// Token: 0x04000274 RID: 628
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Contains_Public_Static_Boolean_IEnumerable_1_TSource_TSource_IEqualityComparer_1_TSource_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x0200007F RID: 127
		private sealed class MethodInfoStoreGeneric_Aggregate_Public_Static_TAccumulate_IEnumerable_1_TSource_TAccumulate_Func_3_TAccumulate_TSource_TAccumulate_0<TSource, TAccumulate>
		{
			// Token: 0x04000275 RID: 629
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Enumerable.NativeMethodInfoPtr_Aggregate_Public_Static_TAccumulate_IEnumerable_1_TSource_TAccumulate_Func_3_TAccumulate_TSource_TAccumulate_0, Il2CppClassPointerStore<Enumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TAccumulate>.NativeClassPtr))
			}))));
		}
	}
}
