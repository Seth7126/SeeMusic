using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Parse
{
	// Token: 0x02000023 RID: 35
	public static class ParseExtensions : Object
	{
		// Token: 0x06000157 RID: 343 RVA: 0x0000927C File Offset: 0x0000747C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009283, XrefRangeEnd = 1009286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task SaveAllAsync<T>(this IEnumerable<T> objects) where T : ParseObject
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objects);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseExtensions.MethodInfoStoreGeneric_SaveAllAsync_Public_Static_Task_IEnumerable_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x000092DC File Offset: 0x000074DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009286, XrefRangeEnd = 1009289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task SaveAllAsync<T>(this IEnumerable<T> objects, CancellationToken cancellationToken) where T : ParseObject
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objects);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseExtensions.MethodInfoStoreGeneric_SaveAllAsync_Public_Static_Task_IEnumerable_1_T_CancellationToken_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00009358 File Offset: 0x00007558
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009289, XrefRangeEnd = 1009292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<IEnumerable<T>> FetchAllAsync<T>(this IEnumerable<T> objects) where T : ParseObject
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objects);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseExtensions.MethodInfoStoreGeneric_FetchAllAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IEnumerable<T>>>(intPtr3) : null;
			}
		}

		// Token: 0x0600015A RID: 346 RVA: 0x000093B8 File Offset: 0x000075B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009292, XrefRangeEnd = 1009295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<IEnumerable<T>> FetchAllAsync<T>(this IEnumerable<T> objects, CancellationToken cancellationToken) where T : ParseObject
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objects);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseExtensions.MethodInfoStoreGeneric_FetchAllAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_CancellationToken_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IEnumerable<T>>>(intPtr3) : null;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00009434 File Offset: 0x00007634
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009295, XrefRangeEnd = 1009298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<IEnumerable<T>> FetchAllIfNeededAsync<T>(this IEnumerable<T> objects) where T : ParseObject
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objects);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseExtensions.MethodInfoStoreGeneric_FetchAllIfNeededAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IEnumerable<T>>>(intPtr3) : null;
			}
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00009494 File Offset: 0x00007694
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009298, XrefRangeEnd = 1009301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<IEnumerable<T>> FetchAllIfNeededAsync<T>(this IEnumerable<T> objects, CancellationToken cancellationToken) where T : ParseObject
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objects);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseExtensions.MethodInfoStoreGeneric_FetchAllIfNeededAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_CancellationToken_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IEnumerable<T>>>(intPtr3) : null;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00009510 File Offset: 0x00007710
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009301, XrefRangeEnd = 1009309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParseQuery<!!0> Or(this ParseQuery<!!0> source, Il2CppReferenceArray<ParseQuery<!!0>> queries = null)
		{
			if (queries == null)
			{
				queries = new Il2CppReferenceArray<ParseQuery<!!0>>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(queries);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseExtensions.MethodInfoStoreGeneric_Or_Public_Static_ParseQuery_1_T_ParseQuery_1_T_Il2CppReferenceArray_1_ParseQuery_1_T_0<!!0>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<!!0>>(intPtr3) : null;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0000959C File Offset: 0x0000779C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1009326, RefRangeEnd = 1009329, XrefRangeStart = 1009309, XrefRangeEnd = 1009326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<T> FetchAsync<T>(this T obj) where T : ParseObject
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = obj;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref obj;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParseExtensions.MethodInfoStoreGeneric_FetchAsync_Public_Static_Task_1_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr2;
				return (intPtr4 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr4) : null;
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00009638 File Offset: 0x00007838
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009329, XrefRangeEnd = 1009342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<T> FetchAsync<T>(this T obj, CancellationToken cancellationToken) where T : ParseObject
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = obj;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref obj;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParseExtensions.MethodInfoStoreGeneric_FetchAsync_Public_Static_Task_1_T_T_CancellationToken_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr2;
			return (intPtr4 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr4) : null;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x000096F4 File Offset: 0x000078F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009342, XrefRangeEnd = 1009359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<T> FetchIfNeededAsync<T>(this T obj) where T : ParseObject
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = obj;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref obj;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParseExtensions.MethodInfoStoreGeneric_FetchIfNeededAsync_Public_Static_Task_1_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr2;
				return (intPtr4 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr4) : null;
			}
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00009790 File Offset: 0x00007990
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009359, XrefRangeEnd = 1009372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<T> FetchIfNeededAsync<T>(this T obj, CancellationToken cancellationToken) where T : ParseObject
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = obj;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref obj;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParseExtensions.MethodInfoStoreGeneric_FetchIfNeededAsync_Public_Static_Task_1_T_T_CancellationToken_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr2;
			return (intPtr4 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr4) : null;
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00009849 File Offset: 0x00007A49
		public static ParseQuery<T> Or<T, T>(ParseQuery<T> source, params ParseQuery[] queries) where T : ParseObject where T : ParseObject
		{
			return source.Or(new Il2CppReferenceArray<ParseQuery>(queries));
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00009860 File Offset: 0x00007A60
		// Note: this type is marked as 'beforefieldinit'.
		static ParseExtensions()
		{
			Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParseExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr);
			ParseExtensions.NativeMethodInfoPtr_SaveAllAsync_Public_Static_Task_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr, 100663468);
			ParseExtensions.NativeMethodInfoPtr_SaveAllAsync_Public_Static_Task_IEnumerable_1_T_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr, 100663469);
			ParseExtensions.NativeMethodInfoPtr_FetchAllAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr, 100663470);
			ParseExtensions.NativeMethodInfoPtr_FetchAllAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr, 100663471);
			ParseExtensions.NativeMethodInfoPtr_FetchAllIfNeededAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr, 100663472);
			ParseExtensions.NativeMethodInfoPtr_FetchAllIfNeededAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr, 100663473);
			ParseExtensions.NativeMethodInfoPtr_Or_Public_Static_ParseQuery_1_T_ParseQuery_1_T_Il2CppReferenceArray_1_ParseQuery_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr, 100663474);
			ParseExtensions.NativeMethodInfoPtr_FetchAsync_Public_Static_Task_1_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr, 100663475);
			ParseExtensions.NativeMethodInfoPtr_FetchAsync_Public_Static_Task_1_T_T_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr, 100663476);
			ParseExtensions.NativeMethodInfoPtr_FetchIfNeededAsync_Public_Static_Task_1_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr, 100663477);
			ParseExtensions.NativeMethodInfoPtr_FetchIfNeededAsync_Public_Static_Task_1_T_T_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr, 100663478);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00002409 File Offset: 0x00000609
		public ParseExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000113 RID: 275
		private static readonly IntPtr NativeMethodInfoPtr_SaveAllAsync_Public_Static_Task_IEnumerable_1_T_0;

		// Token: 0x04000114 RID: 276
		private static readonly IntPtr NativeMethodInfoPtr_SaveAllAsync_Public_Static_Task_IEnumerable_1_T_CancellationToken_0;

		// Token: 0x04000115 RID: 277
		private static readonly IntPtr NativeMethodInfoPtr_FetchAllAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_0;

		// Token: 0x04000116 RID: 278
		private static readonly IntPtr NativeMethodInfoPtr_FetchAllAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_CancellationToken_0;

		// Token: 0x04000117 RID: 279
		private static readonly IntPtr NativeMethodInfoPtr_FetchAllIfNeededAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_0;

		// Token: 0x04000118 RID: 280
		private static readonly IntPtr NativeMethodInfoPtr_FetchAllIfNeededAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_CancellationToken_0;

		// Token: 0x04000119 RID: 281
		private static readonly IntPtr NativeMethodInfoPtr_Or_Public_Static_ParseQuery_1_T_ParseQuery_1_T_Il2CppReferenceArray_1_ParseQuery_1_T_0;

		// Token: 0x0400011A RID: 282
		private static readonly IntPtr NativeMethodInfoPtr_FetchAsync_Public_Static_Task_1_T_T_0;

		// Token: 0x0400011B RID: 283
		private static readonly IntPtr NativeMethodInfoPtr_FetchAsync_Public_Static_Task_1_T_T_CancellationToken_0;

		// Token: 0x0400011C RID: 284
		private static readonly IntPtr NativeMethodInfoPtr_FetchIfNeededAsync_Public_Static_Task_1_T_T_0;

		// Token: 0x0400011D RID: 285
		private static readonly IntPtr NativeMethodInfoPtr_FetchIfNeededAsync_Public_Static_Task_1_T_T_CancellationToken_0;

		// Token: 0x02000024 RID: 36
		[ObfuscatedName("Parse.ParseExtensions/<>c__7`1")]
		[Serializable]
		public sealed class __c__7<T> : Object where T : ParseObject
		{
			// Token: 0x06000165 RID: 357 RVA: 0x0000996C File Offset: 0x00007B6C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__7()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseExtensions.__c__7<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseExtensions.__c__7<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000166 RID: 358 RVA: 0x000099B8 File Offset: 0x00007BB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009267, XrefRangeEnd = 1009271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe T _FetchAsync_b__7_0(Task<ParseObject> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseExtensions.__c__7<T>.NativeMethodInfoPtr__FetchAsync_b__7_0_Internal_T_Task_1_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x06000167 RID: 359 RVA: 0x00009A1C File Offset: 0x00007C1C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__7()
			{
				Il2CppClassPointerStore<ParseExtensions.__c__7<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr, "<>c__7`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseExtensions.__c__7<T>>.NativeClassPtr);
				ParseExtensions.__c__7<T>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseExtensions.__c__7<T>>.NativeClassPtr, "<>9");
				ParseExtensions.__c__7<T>.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseExtensions.__c__7<T>>.NativeClassPtr, "<>9__7_0");
				ParseExtensions.__c__7<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseExtensions.__c__7<T>>.NativeClassPtr, 100663480);
				ParseExtensions.__c__7<T>.NativeMethodInfoPtr__FetchAsync_b__7_0_Internal_T_Task_1_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseExtensions.__c__7<T>>.NativeClassPtr, 100663481);
			}

			// Token: 0x06000168 RID: 360 RVA: 0x00002409 File Offset: 0x00000609
			public __c__7(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700006D RID: 109
			// (get) Token: 0x06000169 RID: 361 RVA: 0x00009AD4 File Offset: 0x00007CD4
			// (set) Token: 0x0600016A RID: 362 RVA: 0x00009AFF File Offset: 0x00007CFF
			public unsafe static ParseExtensions.__c__7<T> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseExtensions.__c__7<T>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseExtensions.__c__7<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseExtensions.__c__7<T>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700006E RID: 110
			// (get) Token: 0x0600016B RID: 363 RVA: 0x00009B14 File Offset: 0x00007D14
			// (set) Token: 0x0600016C RID: 364 RVA: 0x00009B3F File Offset: 0x00007D3F
			public unsafe static Func<Task<ParseObject>, T> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseExtensions.__c__7<T>.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<ParseObject>, T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseExtensions.__c__7<T>.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400011E RID: 286
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400011F RID: 287
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x04000120 RID: 288
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000121 RID: 289
			private static readonly IntPtr NativeMethodInfoPtr__FetchAsync_b__7_0_Internal_T_Task_1_ParseObject_0;
		}

		// Token: 0x02000025 RID: 37
		[ObfuscatedName("Parse.ParseExtensions/<>c__8`1")]
		[Serializable]
		public sealed class __c__8<T> : Object where T : ParseObject
		{
			// Token: 0x0600016D RID: 365 RVA: 0x00009B54 File Offset: 0x00007D54
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__8()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseExtensions.__c__8<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseExtensions.__c__8<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600016E RID: 366 RVA: 0x00009BA0 File Offset: 0x00007DA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009271, XrefRangeEnd = 1009275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe T _FetchAsync_b__8_0(Task<ParseObject> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseExtensions.__c__8<T>.NativeMethodInfoPtr__FetchAsync_b__8_0_Internal_T_Task_1_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x0600016F RID: 367 RVA: 0x00009C04 File Offset: 0x00007E04
			// Note: this type is marked as 'beforefieldinit'.
			static __c__8()
			{
				Il2CppClassPointerStore<ParseExtensions.__c__8<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr, "<>c__8`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseExtensions.__c__8<T>>.NativeClassPtr);
				ParseExtensions.__c__8<T>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseExtensions.__c__8<T>>.NativeClassPtr, "<>9");
				ParseExtensions.__c__8<T>.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseExtensions.__c__8<T>>.NativeClassPtr, "<>9__8_0");
				ParseExtensions.__c__8<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseExtensions.__c__8<T>>.NativeClassPtr, 100663483);
				ParseExtensions.__c__8<T>.NativeMethodInfoPtr__FetchAsync_b__8_0_Internal_T_Task_1_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseExtensions.__c__8<T>>.NativeClassPtr, 100663484);
			}

			// Token: 0x06000170 RID: 368 RVA: 0x00002409 File Offset: 0x00000609
			public __c__8(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700006F RID: 111
			// (get) Token: 0x06000171 RID: 369 RVA: 0x00009CBC File Offset: 0x00007EBC
			// (set) Token: 0x06000172 RID: 370 RVA: 0x00009CE7 File Offset: 0x00007EE7
			public unsafe static ParseExtensions.__c__8<T> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseExtensions.__c__8<T>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseExtensions.__c__8<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseExtensions.__c__8<T>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000070 RID: 112
			// (get) Token: 0x06000173 RID: 371 RVA: 0x00009CFC File Offset: 0x00007EFC
			// (set) Token: 0x06000174 RID: 372 RVA: 0x00009D27 File Offset: 0x00007F27
			public unsafe static Func<Task<ParseObject>, T> __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseExtensions.__c__8<T>.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<ParseObject>, T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseExtensions.__c__8<T>.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000122 RID: 290
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000123 RID: 291
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x04000124 RID: 292
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000125 RID: 293
			private static readonly IntPtr NativeMethodInfoPtr__FetchAsync_b__8_0_Internal_T_Task_1_ParseObject_0;
		}

		// Token: 0x02000026 RID: 38
		[ObfuscatedName("Parse.ParseExtensions/<>c__9`1")]
		[Serializable]
		public sealed class __c__9<T> : Object where T : ParseObject
		{
			// Token: 0x06000175 RID: 373 RVA: 0x00009D3C File Offset: 0x00007F3C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__9()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseExtensions.__c__9<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseExtensions.__c__9<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000176 RID: 374 RVA: 0x00009D88 File Offset: 0x00007F88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009275, XrefRangeEnd = 1009279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe T _FetchIfNeededAsync_b__9_0(Task<ParseObject> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseExtensions.__c__9<T>.NativeMethodInfoPtr__FetchIfNeededAsync_b__9_0_Internal_T_Task_1_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x06000177 RID: 375 RVA: 0x00009DEC File Offset: 0x00007FEC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__9()
			{
				Il2CppClassPointerStore<ParseExtensions.__c__9<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr, "<>c__9`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseExtensions.__c__9<T>>.NativeClassPtr);
				ParseExtensions.__c__9<T>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseExtensions.__c__9<T>>.NativeClassPtr, "<>9");
				ParseExtensions.__c__9<T>.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseExtensions.__c__9<T>>.NativeClassPtr, "<>9__9_0");
				ParseExtensions.__c__9<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseExtensions.__c__9<T>>.NativeClassPtr, 100663486);
				ParseExtensions.__c__9<T>.NativeMethodInfoPtr__FetchIfNeededAsync_b__9_0_Internal_T_Task_1_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseExtensions.__c__9<T>>.NativeClassPtr, 100663487);
			}

			// Token: 0x06000178 RID: 376 RVA: 0x00002409 File Offset: 0x00000609
			public __c__9(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000071 RID: 113
			// (get) Token: 0x06000179 RID: 377 RVA: 0x00009EA4 File Offset: 0x000080A4
			// (set) Token: 0x0600017A RID: 378 RVA: 0x00009ECF File Offset: 0x000080CF
			public unsafe static ParseExtensions.__c__9<T> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseExtensions.__c__9<T>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseExtensions.__c__9<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseExtensions.__c__9<T>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000072 RID: 114
			// (get) Token: 0x0600017B RID: 379 RVA: 0x00009EE4 File Offset: 0x000080E4
			// (set) Token: 0x0600017C RID: 380 RVA: 0x00009F0F File Offset: 0x0000810F
			public unsafe static Func<Task<ParseObject>, T> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseExtensions.__c__9<T>.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<ParseObject>, T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseExtensions.__c__9<T>.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000126 RID: 294
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000127 RID: 295
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x04000128 RID: 296
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000129 RID: 297
			private static readonly IntPtr NativeMethodInfoPtr__FetchIfNeededAsync_b__9_0_Internal_T_Task_1_ParseObject_0;
		}

		// Token: 0x02000027 RID: 39
		[ObfuscatedName("Parse.ParseExtensions/<>c__10`1")]
		[Serializable]
		public sealed class __c__10<T> : Object where T : ParseObject
		{
			// Token: 0x0600017D RID: 381 RVA: 0x00009F24 File Offset: 0x00008124
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__10()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseExtensions.__c__10<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseExtensions.__c__10<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600017E RID: 382 RVA: 0x00009F70 File Offset: 0x00008170
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009279, XrefRangeEnd = 1009283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe T _FetchIfNeededAsync_b__10_0(Task<ParseObject> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseExtensions.__c__10<T>.NativeMethodInfoPtr__FetchIfNeededAsync_b__10_0_Internal_T_Task_1_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x0600017F RID: 383 RVA: 0x00009FD4 File Offset: 0x000081D4
			// Note: this type is marked as 'beforefieldinit'.
			static __c__10()
			{
				Il2CppClassPointerStore<ParseExtensions.__c__10<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr, "<>c__10`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseExtensions.__c__10<T>>.NativeClassPtr);
				ParseExtensions.__c__10<T>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseExtensions.__c__10<T>>.NativeClassPtr, "<>9");
				ParseExtensions.__c__10<T>.NativeFieldInfoPtr___9__10_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseExtensions.__c__10<T>>.NativeClassPtr, "<>9__10_0");
				ParseExtensions.__c__10<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseExtensions.__c__10<T>>.NativeClassPtr, 100663489);
				ParseExtensions.__c__10<T>.NativeMethodInfoPtr__FetchIfNeededAsync_b__10_0_Internal_T_Task_1_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseExtensions.__c__10<T>>.NativeClassPtr, 100663490);
			}

			// Token: 0x06000180 RID: 384 RVA: 0x00002409 File Offset: 0x00000609
			public __c__10(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000073 RID: 115
			// (get) Token: 0x06000181 RID: 385 RVA: 0x0000A08C File Offset: 0x0000828C
			// (set) Token: 0x06000182 RID: 386 RVA: 0x0000A0B7 File Offset: 0x000082B7
			public unsafe static ParseExtensions.__c__10<T> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseExtensions.__c__10<T>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseExtensions.__c__10<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseExtensions.__c__10<T>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000074 RID: 116
			// (get) Token: 0x06000183 RID: 387 RVA: 0x0000A0CC File Offset: 0x000082CC
			// (set) Token: 0x06000184 RID: 388 RVA: 0x0000A0F7 File Offset: 0x000082F7
			public unsafe static Func<Task<ParseObject>, T> __9__10_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseExtensions.__c__10<T>.NativeFieldInfoPtr___9__10_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<ParseObject>, T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseExtensions.__c__10<T>.NativeFieldInfoPtr___9__10_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400012A RID: 298
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400012B RID: 299
			private static readonly IntPtr NativeFieldInfoPtr___9__10_0;

			// Token: 0x0400012C RID: 300
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400012D RID: 301
			private static readonly IntPtr NativeMethodInfoPtr__FetchIfNeededAsync_b__10_0_Internal_T_Task_1_ParseObject_0;
		}

		// Token: 0x02000028 RID: 40
		private sealed class MethodInfoStoreGeneric_SaveAllAsync_Public_Static_Task_IEnumerable_1_T_0<T>
		{
			// Token: 0x0400012E RID: 302
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseExtensions.NativeMethodInfoPtr_SaveAllAsync_Public_Static_Task_IEnumerable_1_T_0, Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000029 RID: 41
		private sealed class MethodInfoStoreGeneric_SaveAllAsync_Public_Static_Task_IEnumerable_1_T_CancellationToken_0<T>
		{
			// Token: 0x0400012F RID: 303
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseExtensions.NativeMethodInfoPtr_SaveAllAsync_Public_Static_Task_IEnumerable_1_T_CancellationToken_0, Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200002A RID: 42
		private sealed class MethodInfoStoreGeneric_FetchAllAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_0<T>
		{
			// Token: 0x04000130 RID: 304
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseExtensions.NativeMethodInfoPtr_FetchAllAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_0, Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200002B RID: 43
		private sealed class MethodInfoStoreGeneric_FetchAllAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_CancellationToken_0<T>
		{
			// Token: 0x04000131 RID: 305
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseExtensions.NativeMethodInfoPtr_FetchAllAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_CancellationToken_0, Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200002C RID: 44
		private sealed class MethodInfoStoreGeneric_FetchAllIfNeededAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_0<T>
		{
			// Token: 0x04000132 RID: 306
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseExtensions.NativeMethodInfoPtr_FetchAllIfNeededAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_0, Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200002D RID: 45
		private sealed class MethodInfoStoreGeneric_FetchAllIfNeededAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_CancellationToken_0<T>
		{
			// Token: 0x04000133 RID: 307
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseExtensions.NativeMethodInfoPtr_FetchAllIfNeededAsync_Public_Static_Task_1_IEnumerable_1_T_IEnumerable_1_T_CancellationToken_0, Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200002E RID: 46
		private sealed class MethodInfoStoreGeneric_Or_Public_Static_ParseQuery_1_T_ParseQuery_1_T_Il2CppReferenceArray_1_ParseQuery_1_T_0<T>
		{
			// Token: 0x04000134 RID: 308
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseExtensions.NativeMethodInfoPtr_Or_Public_Static_ParseQuery_1_T_ParseQuery_1_T_Il2CppReferenceArray_1_ParseQuery_1_T_0, Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200002F RID: 47
		private sealed class MethodInfoStoreGeneric_FetchAsync_Public_Static_Task_1_T_T_0<T>
		{
			// Token: 0x04000135 RID: 309
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseExtensions.NativeMethodInfoPtr_FetchAsync_Public_Static_Task_1_T_T_0, Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000030 RID: 48
		private sealed class MethodInfoStoreGeneric_FetchAsync_Public_Static_Task_1_T_T_CancellationToken_0<T>
		{
			// Token: 0x04000136 RID: 310
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseExtensions.NativeMethodInfoPtr_FetchAsync_Public_Static_Task_1_T_T_CancellationToken_0, Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000031 RID: 49
		private sealed class MethodInfoStoreGeneric_FetchIfNeededAsync_Public_Static_Task_1_T_T_0<T>
		{
			// Token: 0x04000137 RID: 311
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseExtensions.NativeMethodInfoPtr_FetchIfNeededAsync_Public_Static_Task_1_T_T_0, Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000032 RID: 50
		private sealed class MethodInfoStoreGeneric_FetchIfNeededAsync_Public_Static_Task_1_T_T_CancellationToken_0<T>
		{
			// Token: 0x04000138 RID: 312
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseExtensions.NativeMethodInfoPtr_FetchIfNeededAsync_Public_Static_Task_1_T_T_CancellationToken_0, Il2CppClassPointerStore<ParseExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
