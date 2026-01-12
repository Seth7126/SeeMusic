using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x02000129 RID: 297
	public sealed class StackGuard : Object
	{
		// Token: 0x06000AAF RID: 2735 RVA: 0x00044A98 File Offset: 0x00042C98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 860141, RefRangeEnd = 860142, XrefRangeStart = 860140, XrefRangeEnd = 860141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryEnterOnCurrentStack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackGuard.NativeMethodInfoPtr_TryEnterOnCurrentStack_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x00044AE8 File Offset: 0x00042CE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860142, XrefRangeEnd = 860159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RunOnEmptyStack<T1, T2>(Action<T1, T2> action, T1 arg1, T2 arg2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T1).IsValueType)
			{
				T1 t = arg1;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref arg1;
			}
			ptr2 = intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T2).IsValueType)
			{
				T2 t2 = arg2;
				intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref arg2;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(StackGuard.MethodInfoStoreGeneric_RunOnEmptyStack_Public_Void_Action_2_T1_T2_T1_T2_0<T1, T2>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x00044BF0 File Offset: 0x00042DF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 860184, RefRangeEnd = 860185, XrefRangeStart = 860159, XrefRangeEnd = 860184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe R RunOnEmptyStackCore<R>(Func<Object, R> action, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackGuard.MethodInfoStoreGeneric_RunOnEmptyStackCore_Private_R_Func_2_Object_R_Object_0<R>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<R>(intPtr, false, true);
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x00044C6C File Offset: 0x00042E6C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StackGuard()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StackGuard>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackGuard.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x00044CB8 File Offset: 0x00042EB8
		// Note: this type is marked as 'beforefieldinit'.
		static StackGuard()
		{
			Il2CppClassPointerStore<StackGuard>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "StackGuard");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StackGuard>.NativeClassPtr);
			StackGuard.NativeFieldInfoPtr__executionStackCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackGuard>.NativeClassPtr, "_executionStackCount");
			StackGuard.NativeMethodInfoPtr_TryEnterOnCurrentStack_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackGuard>.NativeClassPtr, 100664704);
			StackGuard.NativeMethodInfoPtr_RunOnEmptyStack_Public_Void_Action_2_T1_T2_T1_T2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackGuard>.NativeClassPtr, 100664705);
			StackGuard.NativeMethodInfoPtr_RunOnEmptyStackCore_Private_R_Func_2_Object_R_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackGuard>.NativeClassPtr, 100664706);
			StackGuard.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackGuard>.NativeClassPtr, 100664707);
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00002075 File Offset: 0x00000275
		public StackGuard(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000AB5 RID: 2741 RVA: 0x00044D4C File Offset: 0x00042F4C
		// (set) Token: 0x06000AB6 RID: 2742 RVA: 0x00044D74 File Offset: 0x00042F74
		public unsafe int _executionStackCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackGuard.NativeFieldInfoPtr__executionStackCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackGuard.NativeFieldInfoPtr__executionStackCount)) = value;
			}
		}

		// Token: 0x040007E0 RID: 2016
		private static readonly IntPtr NativeFieldInfoPtr__executionStackCount;

		// Token: 0x040007E1 RID: 2017
		private static readonly IntPtr NativeMethodInfoPtr_TryEnterOnCurrentStack_Public_Boolean_0;

		// Token: 0x040007E2 RID: 2018
		private static readonly IntPtr NativeMethodInfoPtr_RunOnEmptyStack_Public_Void_Action_2_T1_T2_T1_T2_0;

		// Token: 0x040007E3 RID: 2019
		private static readonly IntPtr NativeMethodInfoPtr_RunOnEmptyStackCore_Private_R_Func_2_Object_R_Object_0;

		// Token: 0x040007E4 RID: 2020
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200012A RID: 298
		[ObfuscatedName("System.Linq.Expressions.StackGuard/<>c__3`2")]
		[Serializable]
		public sealed class __c__3<T1, T2> : Object
		{
			// Token: 0x06000AB7 RID: 2743 RVA: 0x00044D98 File Offset: 0x00042F98
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__3()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StackGuard.__c__3<T1, T2>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackGuard.__c__3<T1, T2>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000AB8 RID: 2744 RVA: 0x00044DE4 File Offset: 0x00042FE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860139, XrefRangeEnd = 860140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _RunOnEmptyStack_b__3_0(Object s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackGuard.__c__3<T1, T2>.NativeMethodInfoPtr__RunOnEmptyStack_b__3_0_Internal_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000AB9 RID: 2745 RVA: 0x00044E54 File Offset: 0x00043054
			// Note: this type is marked as 'beforefieldinit'.
			static __c__3()
			{
				Il2CppClassPointerStore<StackGuard.__c__3<T1, T2>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StackGuard>.NativeClassPtr, "<>c__3`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T1>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T2>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StackGuard.__c__3<T1, T2>>.NativeClassPtr);
				StackGuard.__c__3<T1, T2>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackGuard.__c__3<T1, T2>>.NativeClassPtr, "<>9");
				StackGuard.__c__3<T1, T2>.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackGuard.__c__3<T1, T2>>.NativeClassPtr, "<>9__3_0");
				StackGuard.__c__3<T1, T2>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackGuard.__c__3<T1, T2>>.NativeClassPtr, 100664709);
				StackGuard.__c__3<T1, T2>.NativeMethodInfoPtr__RunOnEmptyStack_b__3_0_Internal_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackGuard.__c__3<T1, T2>>.NativeClassPtr, 100664710);
			}

			// Token: 0x06000ABA RID: 2746 RVA: 0x00002075 File Offset: 0x00000275
			public __c__3(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700029C RID: 668
			// (get) Token: 0x06000ABB RID: 2747 RVA: 0x00044F1C File Offset: 0x0004311C
			// (set) Token: 0x06000ABC RID: 2748 RVA: 0x00044F47 File Offset: 0x00043147
			public unsafe static StackGuard.__c__3<T1, T2> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(StackGuard.__c__3<T1, T2>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StackGuard.__c__3<T1, T2>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(StackGuard.__c__3<T1, T2>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700029D RID: 669
			// (get) Token: 0x06000ABD RID: 2749 RVA: 0x00044F5C File Offset: 0x0004315C
			// (set) Token: 0x06000ABE RID: 2750 RVA: 0x00044F87 File Offset: 0x00043187
			public unsafe static Func<Object, Object> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(StackGuard.__c__3<T1, T2>.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(StackGuard.__c__3<T1, T2>.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040007E5 RID: 2021
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040007E6 RID: 2022
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x040007E7 RID: 2023
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040007E8 RID: 2024
			private static readonly IntPtr NativeMethodInfoPtr__RunOnEmptyStack_b__3_0_Internal_Object_Object_0;
		}

		// Token: 0x0200012B RID: 299
		private sealed class MethodInfoStoreGeneric_RunOnEmptyStack_Public_Void_Action_2_T1_T2_T1_T2_0<T1, T2>
		{
			// Token: 0x040007E9 RID: 2025
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(StackGuard.NativeMethodInfoPtr_RunOnEmptyStack_Public_Void_Action_2_T1_T2_T1_T2_0, Il2CppClassPointerStore<StackGuard>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T1>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T2>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200012C RID: 300
		private sealed class MethodInfoStoreGeneric_RunOnEmptyStackCore_Private_R_Func_2_Object_R_Object_0<R>
		{
			// Token: 0x040007EA RID: 2026
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(StackGuard.NativeMethodInfoPtr_RunOnEmptyStackCore_Private_R_Func_2_Object_R_Object_0, Il2CppClassPointerStore<StackGuard>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<R>.NativeClassPtr)) }))));
		}
	}
}
