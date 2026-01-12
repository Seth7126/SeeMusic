using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.CompilerServices;

namespace Parse.Common.Internal
{
	// Token: 0x020000F8 RID: 248
	public class LockSet : Object
	{
		// Token: 0x0600094A RID: 2378 RVA: 0x000316F0 File Offset: 0x0002F8F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1021937, RefRangeEnd = 1021938, XrefRangeStart = 1021913, XrefRangeEnd = 1021937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LockSet(IEnumerable<Object> mutexes)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LockSet>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mutexes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockSet.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x00031754 File Offset: 0x0002F954
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1021956, RefRangeEnd = 1021957, XrefRangeStart = 1021938, XrefRangeEnd = 1021956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Enter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockSet.NativeMethodInfoPtr_Enter_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x00031798 File Offset: 0x0002F998
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1021975, RefRangeEnd = 1021977, XrefRangeStart = 1021957, XrefRangeEnd = 1021975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Exit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockSet.NativeMethodInfoPtr_Exit_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x000317DC File Offset: 0x0002F9DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1022006, RefRangeEnd = 1022007, XrefRangeStart = 1021977, XrefRangeEnd = 1022006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IComparable GetStableId(Object mutex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mutex);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockSet.NativeMethodInfoPtr_GetStableId_Private_Static_IComparable_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IComparable>(intPtr3) : null;
			}
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0003183C File Offset: 0x0002FA3C
		// Note: this type is marked as 'beforefieldinit'.
		static LockSet()
		{
			Il2CppClassPointerStore<LockSet>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Common.Internal", "LockSet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LockSet>.NativeClassPtr);
			LockSet.NativeFieldInfoPtr_stableIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LockSet>.NativeClassPtr, "stableIds");
			LockSet.NativeFieldInfoPtr_nextStableId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LockSet>.NativeClassPtr, "nextStableId");
			LockSet.NativeFieldInfoPtr_mutexes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LockSet>.NativeClassPtr, "mutexes");
			LockSet.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockSet>.NativeClassPtr, 100664422);
			LockSet.NativeMethodInfoPtr_Enter_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockSet>.NativeClassPtr, 100664423);
			LockSet.NativeMethodInfoPtr_Exit_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockSet>.NativeClassPtr, 100664424);
			LockSet.NativeMethodInfoPtr_GetStableId_Private_Static_IComparable_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockSet>.NativeClassPtr, 100664425);
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x00002409 File Offset: 0x00000609
		public LockSet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000950 RID: 2384 RVA: 0x000318F8 File Offset: 0x0002FAF8
		// (set) Token: 0x06000951 RID: 2385 RVA: 0x00031923 File Offset: 0x0002FB23
		public unsafe static ConditionalWeakTable<Object, IComparable> stableIds
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LockSet.NativeFieldInfoPtr_stableIds, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConditionalWeakTable<Object, IComparable>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LockSet.NativeFieldInfoPtr_stableIds, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000952 RID: 2386 RVA: 0x00031938 File Offset: 0x0002FB38
		// (set) Token: 0x06000953 RID: 2387 RVA: 0x00031956 File Offset: 0x0002FB56
		public unsafe static long nextStableId
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(LockSet.NativeFieldInfoPtr_nextStableId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LockSet.NativeFieldInfoPtr_nextStableId, (void*)(&value));
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x00031968 File Offset: 0x0002FB68
		// (set) Token: 0x06000955 RID: 2389 RVA: 0x0003199C File Offset: 0x0002FB9C
		public unsafe IEnumerable<Object> mutexes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LockSet.NativeFieldInfoPtr_mutexes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LockSet.NativeFieldInfoPtr_mutexes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400066B RID: 1643
		private static readonly IntPtr NativeFieldInfoPtr_stableIds;

		// Token: 0x0400066C RID: 1644
		private static readonly IntPtr NativeFieldInfoPtr_nextStableId;

		// Token: 0x0400066D RID: 1645
		private static readonly IntPtr NativeFieldInfoPtr_mutexes;

		// Token: 0x0400066E RID: 1646
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_Object_0;

		// Token: 0x0400066F RID: 1647
		private static readonly IntPtr NativeMethodInfoPtr_Enter_Public_Void_0;

		// Token: 0x04000670 RID: 1648
		private static readonly IntPtr NativeMethodInfoPtr_Exit_Public_Void_0;

		// Token: 0x04000671 RID: 1649
		private static readonly IntPtr NativeMethodInfoPtr_GetStableId_Private_Static_IComparable_Object_0;

		// Token: 0x020000F9 RID: 249
		[ObfuscatedName("Parse.Common.Internal.LockSet/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique : Object
		{
			// Token: 0x06000956 RID: 2390 RVA: 0x000319C4 File Offset: 0x0002FBC4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000957 RID: 2391 RVA: 0x00031A10 File Offset: 0x0002FC10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021902, XrefRangeEnd = 1021906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IComparable __ctor_b__3_0(Object mutex)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(mutex);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique.NativeMethodInfoPtr___ctor_b__3_0_Internal_IComparable_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IComparable>(intPtr3) : null;
				}
			}

			// Token: 0x06000958 RID: 2392 RVA: 0x00031A80 File Offset: 0x0002FC80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021906, XrefRangeEnd = 1021913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IComparable _GetStableId_b__6_0(Object k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(k);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique.NativeMethodInfoPtr__GetStableId_b__6_0_Internal_IComparable_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IComparable>(intPtr3) : null;
				}
			}

			// Token: 0x06000959 RID: 2393 RVA: 0x00031AF0 File Offset: 0x0002FCF0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique()
			{
				Il2CppClassPointerStore<LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LockSet>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique>.NativeClassPtr);
				LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique>.NativeClassPtr, "<>9");
				LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique>.NativeClassPtr, "<>9__3_0");
				LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique>.NativeClassPtr, "<>9__6_0");
				LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique>.NativeClassPtr, 100664428);
				LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique.NativeMethodInfoPtr___ctor_b__3_0_Internal_IComparable_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique>.NativeClassPtr, 100664429);
				LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique.NativeMethodInfoPtr__GetStableId_b__6_0_Internal_IComparable_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique>.NativeClassPtr, 100664430);
			}

			// Token: 0x0600095A RID: 2394 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000287 RID: 647
			// (get) Token: 0x0600095B RID: 2395 RVA: 0x00031B94 File Offset: 0x0002FD94
			// (set) Token: 0x0600095C RID: 2396 RVA: 0x00031BBF File Offset: 0x0002FDBF
			public unsafe static LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000288 RID: 648
			// (get) Token: 0x0600095D RID: 2397 RVA: 0x00031BD4 File Offset: 0x0002FDD4
			// (set) Token: 0x0600095E RID: 2398 RVA: 0x00031BFF File Offset: 0x0002FDFF
			public unsafe static Func<Object, IComparable> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, IComparable>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000289 RID: 649
			// (get) Token: 0x0600095F RID: 2399 RVA: 0x00031C14 File Offset: 0x0002FE14
			// (set) Token: 0x06000960 RID: 2400 RVA: 0x00031C3F File Offset: 0x0002FE3F
			public unsafe static ConditionalWeakTable<Object, IComparable>.CreateValueCallback __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConditionalWeakTable<Object, IComparable>.CreateValueCallback>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LockSet.ObjectCompilerGeneratedNPrivateSealedObFu2ICObCr2ICObUnique.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000672 RID: 1650
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000673 RID: 1651
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x04000674 RID: 1652
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x04000675 RID: 1653
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000676 RID: 1654
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__3_0_Internal_IComparable_Object_0;

			// Token: 0x04000677 RID: 1655
			private static readonly IntPtr NativeMethodInfoPtr__GetStableId_b__6_0_Internal_IComparable_Object_0;
		}
	}
}
