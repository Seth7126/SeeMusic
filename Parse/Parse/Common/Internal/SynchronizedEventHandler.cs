using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Common.Internal
{
	// Token: 0x020000FE RID: 254
	public class SynchronizedEventHandler<T> : Object
	{
		// Token: 0x0600098A RID: 2442 RVA: 0x000328CC File Offset: 0x00030ACC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1022245, RefRangeEnd = 1022247, XrefRangeStart = 1022210, XrefRangeEnd = 1022245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(Delegate del)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(del);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizedEventHandler<T>.NativeMethodInfoPtr_Add_Public_Void_Delegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x00032928 File Offset: 0x00030B28
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1022266, RefRangeEnd = 1022268, XrefRangeStart = 1022247, XrefRangeEnd = 1022266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove(Delegate del)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(del);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizedEventHandler<T>.NativeMethodInfoPtr_Remove_Public_Void_Delegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x00032984 File Offset: 0x00030B84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1022306, RefRangeEnd = 1022307, XrefRangeStart = 1022268, XrefRangeEnd = 1022306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task Invoke(Object sender, T args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = args;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref args;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(SynchronizedEventHandler<T>.NativeMethodInfoPtr_Invoke_Public_Task_Object_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr2;
			return (intPtr4 != 0) ? Il2CppObjectPool.Get<Task>(intPtr4) : null;
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x00032A48 File Offset: 0x00030C48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1022316, RefRangeEnd = 1022317, XrefRangeStart = 1022307, XrefRangeEnd = 1022316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SynchronizedEventHandler()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SynchronizedEventHandler<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizedEventHandler<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x00032A94 File Offset: 0x00030C94
		// Note: this type is marked as 'beforefieldinit'.
		static SynchronizedEventHandler()
		{
			Il2CppClassPointerStore<SynchronizedEventHandler<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Common.Internal", "SynchronizedEventHandler`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SynchronizedEventHandler<T>>.NativeClassPtr);
			SynchronizedEventHandler<T>.NativeFieldInfoPtr_delegates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynchronizedEventHandler<T>>.NativeClassPtr, "delegates");
			SynchronizedEventHandler<T>.NativeMethodInfoPtr_Add_Public_Void_Delegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizedEventHandler<T>>.NativeClassPtr, 100664451);
			SynchronizedEventHandler<T>.NativeMethodInfoPtr_Remove_Public_Void_Delegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizedEventHandler<T>>.NativeClassPtr, 100664452);
			SynchronizedEventHandler<T>.NativeMethodInfoPtr_Invoke_Public_Task_Object_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizedEventHandler<T>>.NativeClassPtr, 100664453);
			SynchronizedEventHandler<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizedEventHandler<T>>.NativeClassPtr, 100664454);
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x00002409 File Offset: 0x00000609
		public SynchronizedEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000990 RID: 2448 RVA: 0x00032B64 File Offset: 0x00030D64
		// (set) Token: 0x06000991 RID: 2449 RVA: 0x00032B98 File Offset: 0x00030D98
		public unsafe LinkedList<Tuple<Delegate, TaskFactory>> delegates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynchronizedEventHandler<T>.NativeFieldInfoPtr_delegates);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LinkedList<Tuple<Delegate, TaskFactory>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynchronizedEventHandler<T>.NativeFieldInfoPtr_delegates), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000693 RID: 1683
		private static readonly IntPtr NativeFieldInfoPtr_delegates;

		// Token: 0x04000694 RID: 1684
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_Delegate_0;

		// Token: 0x04000695 RID: 1685
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Void_Delegate_0;

		// Token: 0x04000696 RID: 1686
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Task_Object_T_0;

		// Token: 0x04000697 RID: 1687
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020000FF RID: 255
		[ObfuscatedName("Parse.Common.Internal.SynchronizedEventHandler`1/<>c__DisplayClass3_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique : Object
		{
			// Token: 0x06000992 RID: 2450 RVA: 0x00032BC0 File Offset: 0x00030DC0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000993 RID: 2451 RVA: 0x00032C0C File Offset: 0x00030E0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1022179, XrefRangeEnd = 1022192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<Object> _Invoke_b__0(Tuple<Delegate, TaskFactory> p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique.NativeMethodInfoPtr__Invoke_b__0_Internal_Task_1_Object_Tuple_2_Delegate_TaskFactory_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Object>>(intPtr3) : null;
				}
			}

			// Token: 0x06000994 RID: 2452 RVA: 0x00032C7C File Offset: 0x00030E7C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique()
			{
				Il2CppClassPointerStore<SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SynchronizedEventHandler<T>>.NativeClassPtr, "<>c__DisplayClass3_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique>.NativeClassPtr);
				SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique.NativeFieldInfoPtr_toContinue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique>.NativeClassPtr, "toContinue");
				SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique.NativeFieldInfoPtr_sender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique>.NativeClassPtr, "sender");
				SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique.NativeFieldInfoPtr_args = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique>.NativeClassPtr, "args");
				SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique>.NativeClassPtr, 100664455);
				SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique.NativeMethodInfoPtr__Invoke_b__0_Internal_Task_1_Object_Tuple_2_Delegate_TaskFactory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique>.NativeClassPtr, 100664456);
			}

			// Token: 0x06000995 RID: 2453 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000292 RID: 658
			// (get) Token: 0x06000996 RID: 2454 RVA: 0x00032D48 File Offset: 0x00030F48
			// (set) Token: 0x06000997 RID: 2455 RVA: 0x00032D7C File Offset: 0x00030F7C
			public unsafe Il2CppReferenceArray<Task<int>> toContinue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique.NativeFieldInfoPtr_toContinue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Task<int>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique.NativeFieldInfoPtr_toContinue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000293 RID: 659
			// (get) Token: 0x06000998 RID: 2456 RVA: 0x00032DA4 File Offset: 0x00030FA4
			// (set) Token: 0x06000999 RID: 2457 RVA: 0x00032DD8 File Offset: 0x00030FD8
			public unsafe Object sender
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique.NativeFieldInfoPtr_sender);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique.NativeFieldInfoPtr_sender), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000294 RID: 660
			// (get) Token: 0x0600099A RID: 2458 RVA: 0x00032E00 File Offset: 0x00031000
			// (set) Token: 0x0600099B RID: 2459 RVA: 0x00032E2C File Offset: 0x0003102C
			public unsafe T args
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique.NativeFieldInfoPtr_args);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique.NativeFieldInfoPtr_args);
					Type typeFromHandle = typeof(T);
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

			// Token: 0x04000698 RID: 1688
			private static readonly IntPtr NativeFieldInfoPtr_toContinue;

			// Token: 0x04000699 RID: 1689
			private static readonly IntPtr NativeFieldInfoPtr_sender;

			// Token: 0x0400069A RID: 1690
			private static readonly IntPtr NativeFieldInfoPtr_args;

			// Token: 0x0400069B RID: 1691
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400069C RID: 1692
			private static readonly IntPtr NativeMethodInfoPtr__Invoke_b__0_Internal_Task_1_Object_Tuple_2_Delegate_TaskFactory_0;
		}

		// Token: 0x02000100 RID: 256
		[ObfuscatedName("Parse.Common.Internal.SynchronizedEventHandler`1/<>c__DisplayClass3_1")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTu2DeTap1TUnique : Object
		{
			// Token: 0x0600099C RID: 2460 RVA: 0x00032EE8 File Offset: 0x000310E8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTu2DeTap1TUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTu2DeTap1TUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTu2DeTap1TUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600099D RID: 2461 RVA: 0x00032F34 File Offset: 0x00031134
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1022192, XrefRangeEnd = 1022210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _Invoke_b__1(Il2CppReferenceArray<Task<int>> _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTu2DeTap1TUnique.NativeMethodInfoPtr__Invoke_b__1_Internal_Object_Il2CppReferenceArray_1_Task_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600099E RID: 2462 RVA: 0x00032FA4 File Offset: 0x000311A4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTu2DeTap1TUnique()
			{
				Il2CppClassPointerStore<SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTu2DeTap1TUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SynchronizedEventHandler<T>>.NativeClassPtr, "<>c__DisplayClass3_1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTu2DeTap1TUnique>.NativeClassPtr);
				SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTu2DeTap1TUnique.NativeFieldInfoPtr_p = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTu2DeTap1TUnique>.NativeClassPtr, "p");
				SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTu2DeTap1TUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTu2DeTap1TUnique>.NativeClassPtr, "CS$<>8__locals1");
				SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTu2DeTap1TUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTu2DeTap1TUnique>.NativeClassPtr, 100664457);
				SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTu2DeTap1TUnique.NativeMethodInfoPtr__Invoke_b__1_Internal_Object_Il2CppReferenceArray_1_Task_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTu2DeTap1TUnique>.NativeClassPtr, 100664458);
			}

			// Token: 0x0600099F RID: 2463 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedTu2DeTap1TUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000295 RID: 661
			// (get) Token: 0x060009A0 RID: 2464 RVA: 0x0003305C File Offset: 0x0003125C
			// (set) Token: 0x060009A1 RID: 2465 RVA: 0x00033090 File Offset: 0x00031290
			public unsafe Tuple<Delegate, TaskFactory> p
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTu2DeTap1TUnique.NativeFieldInfoPtr_p);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Tuple<Delegate, TaskFactory>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTu2DeTap1TUnique.NativeFieldInfoPtr_p), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000296 RID: 662
			// (get) Token: 0x060009A2 RID: 2466 RVA: 0x000330B8 File Offset: 0x000312B8
			// (set) Token: 0x060009A3 RID: 2467 RVA: 0x000330EC File Offset: 0x000312EC
			public unsafe SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique field_Public_ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTu2DeTap1TUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique_1_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynchronizedEventHandler<T>.ObjectCompilerGeneratedNPrivateSealedTu2DeTap1TUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400069D RID: 1693
			private static readonly IntPtr NativeFieldInfoPtr_p;

			// Token: 0x0400069E RID: 1694
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedTa1IntoObseTarUnique_1_T_0;

			// Token: 0x0400069F RID: 1695
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040006A0 RID: 1696
			private static readonly IntPtr NativeMethodInfoPtr__Invoke_b__1_Internal_Object_Il2CppReferenceArray_1_Task_1_Int32_0;
		}
	}
}
