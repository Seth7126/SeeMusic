using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000BB RID: 187
	public static class EnumerableExtensions : Object
	{
		// Token: 0x0600072C RID: 1836 RVA: 0x00021BE8 File Offset: 0x0001FDE8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1069091, RefRangeEnd = 1069093, XrefRangeStart = 1069079, XrefRangeEnd = 1069091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<T> NonNull<T>(this IEnumerable<T> enumerable)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(enumerable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions.MethodInfoStoreGeneric_NonNull_Public_Static_IEnumerable_1_T_IEnumerable_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr3) : null;
			}
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x00021C48 File Offset: 0x0001FE48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 849324, RefRangeEnd = 849325, XrefRangeStart = 849324, XrefRangeEnd = 849325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<T> IgnoreExceptions<T, TException>(this IEnumerable<T> enumerable, Action<TException> onException = null) where TException : Exception
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(enumerable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions.MethodInfoStoreGeneric_IgnoreExceptions_Public_Static_IEnumerable_1_T_IEnumerable_1_T_Action_1_TException_0<T, TException>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr3) : null;
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00021CC0 File Offset: 0x0001FEC0
		// Note: this type is marked as 'beforefieldinit'.
		static EnumerableExtensions()
		{
			Il2CppClassPointerStore<EnumerableExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "EnumerableExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumerableExtensions>.NativeClassPtr);
			EnumerableExtensions.NativeMethodInfoPtr_NonNull_Public_Static_IEnumerable_1_T_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions>.NativeClassPtr, 100663970);
			EnumerableExtensions.NativeMethodInfoPtr_IgnoreExceptions_Public_Static_IEnumerable_1_T_IEnumerable_1_T_Action_1_TException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions>.NativeClassPtr, 100663971);
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00002510 File Offset: 0x00000710
		public EnumerableExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004AC RID: 1196
		private static readonly IntPtr NativeMethodInfoPtr_NonNull_Public_Static_IEnumerable_1_T_IEnumerable_1_T_0;

		// Token: 0x040004AD RID: 1197
		private static readonly IntPtr NativeMethodInfoPtr_IgnoreExceptions_Public_Static_IEnumerable_1_T_IEnumerable_1_T_Action_1_TException_0;

		// Token: 0x020000BC RID: 188
		[ObfuscatedName("UnityEngine.Purchasing.EnumerableExtensions/<>c__0`1")]
		[Serializable]
		public sealed class __c__0<T> : Object
		{
			// Token: 0x06000730 RID: 1840 RVA: 0x00021D18 File Offset: 0x0001FF18
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnumerableExtensions.__c__0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions.__c__0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000731 RID: 1841 RVA: 0x00021D64 File Offset: 0x0001FF64
			[CallerCount(0)]
			public unsafe bool _NonNull_b__0_0(T obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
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
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions.__c__0<T>.NativeMethodInfoPtr__NonNull_b__0_0_Internal_Boolean_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x06000732 RID: 1842 RVA: 0x00021E0C File Offset: 0x0002000C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__0()
			{
				Il2CppClassPointerStore<EnumerableExtensions.__c__0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EnumerableExtensions>.NativeClassPtr, "<>c__0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumerableExtensions.__c__0<T>>.NativeClassPtr);
				EnumerableExtensions.__c__0<T>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerableExtensions.__c__0<T>>.NativeClassPtr, "<>9");
				EnumerableExtensions.__c__0<T>.NativeFieldInfoPtr___9__0_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerableExtensions.__c__0<T>>.NativeClassPtr, "<>9__0_0");
				EnumerableExtensions.__c__0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions.__c__0<T>>.NativeClassPtr, 100663973);
				EnumerableExtensions.__c__0<T>.NativeMethodInfoPtr__NonNull_b__0_0_Internal_Boolean_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions.__c__0<T>>.NativeClassPtr, 100663974);
			}

			// Token: 0x06000733 RID: 1843 RVA: 0x00002510 File Offset: 0x00000710
			public __c__0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001C0 RID: 448
			// (get) Token: 0x06000734 RID: 1844 RVA: 0x00021EC4 File Offset: 0x000200C4
			// (set) Token: 0x06000735 RID: 1845 RVA: 0x00021EEF File Offset: 0x000200EF
			public unsafe static EnumerableExtensions.__c__0<T> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(EnumerableExtensions.__c__0<T>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnumerableExtensions.__c__0<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(EnumerableExtensions.__c__0<T>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001C1 RID: 449
			// (get) Token: 0x06000736 RID: 1846 RVA: 0x00021F04 File Offset: 0x00020104
			// (set) Token: 0x06000737 RID: 1847 RVA: 0x00021F2F File Offset: 0x0002012F
			public unsafe static Func<T, bool> __9__0_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(EnumerableExtensions.__c__0<T>.NativeFieldInfoPtr___9__0_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(EnumerableExtensions.__c__0<T>.NativeFieldInfoPtr___9__0_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004AE RID: 1198
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040004AF RID: 1199
			private static readonly IntPtr NativeFieldInfoPtr___9__0_0;

			// Token: 0x040004B0 RID: 1200
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004B1 RID: 1201
			private static readonly IntPtr NativeMethodInfoPtr__NonNull_b__0_0_Internal_Boolean_T_0;
		}

		// Token: 0x020000BD RID: 189
		[ObfuscatedName("UnityEngine.Purchasing.EnumerableExtensions/<IgnoreExceptions>d__1`2")]
		public sealed class _IgnoreExceptions_d__1<T, TException> : Object where TException : Exception
		{
			// Token: 0x06000738 RID: 1848 RVA: 0x00021F44 File Offset: 0x00020144
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _IgnoreExceptions_d__1(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnumerableExtensions._IgnoreExceptions_d__1<T, TException>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000739 RID: 1849 RVA: 0x00021FA4 File Offset: 0x000201A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600073A RID: 1850 RVA: 0x00021FE8 File Offset: 0x000201E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069047, XrefRangeEnd = 1069064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600073B RID: 1851 RVA: 0x00022038 File Offset: 0x00020238
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069064, XrefRangeEnd = 1069067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170001CB RID: 459
			// (get) Token: 0x0600073C RID: 1852 RVA: 0x0002207C File Offset: 0x0002027C
			public unsafe T System.Collections.Generic.IEnumerator<T>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_T__get_Current_Private_Virtual_Final_New_get_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x0600073D RID: 1853 RVA: 0x000220CC File Offset: 0x000202CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069067, XrefRangeEnd = 1069073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170001CC RID: 460
			// (get) Token: 0x0600073E RID: 1854 RVA: 0x00022110 File Offset: 0x00020310
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600073F RID: 1855 RVA: 0x00022168 File Offset: 0x00020368
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069073, XrefRangeEnd = 1069079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<T> System_Collections_Generic_IEnumerable_T__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_T__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<T>>(intPtr3) : null;
			}

			// Token: 0x06000740 RID: 1856 RVA: 0x000221C0 File Offset: 0x000203C0
			[CallerCount(0)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06000741 RID: 1857 RVA: 0x00022218 File Offset: 0x00020418
			// Note: this type is marked as 'beforefieldinit'.
			static _IgnoreExceptions_d__1()
			{
				Il2CppClassPointerStore<EnumerableExtensions._IgnoreExceptions_d__1<T, TException>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EnumerableExtensions>.NativeClassPtr, "<IgnoreExceptions>d__1`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TException>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumerableExtensions._IgnoreExceptions_d__1<T, TException>>.NativeClassPtr);
				EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerableExtensions._IgnoreExceptions_d__1<T, TException>>.NativeClassPtr, "<>1__state");
				EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr_field_Private_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerableExtensions._IgnoreExceptions_d__1<T, TException>>.NativeClassPtr, "<>2__current");
				EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerableExtensions._IgnoreExceptions_d__1<T, TException>>.NativeClassPtr, "<>l__initialThreadId");
				EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr_enumerable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerableExtensions._IgnoreExceptions_d__1<T, TException>>.NativeClassPtr, "enumerable");
				EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr___3__enumerable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerableExtensions._IgnoreExceptions_d__1<T, TException>>.NativeClassPtr, "<>3__enumerable");
				EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr_onException = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerableExtensions._IgnoreExceptions_d__1<T, TException>>.NativeClassPtr, "onException");
				EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr___3__onException = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerableExtensions._IgnoreExceptions_d__1<T, TException>>.NativeClassPtr, "<>3__onException");
				EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr__enumerator_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerableExtensions._IgnoreExceptions_d__1<T, TException>>.NativeClassPtr, "<enumerator>5__2");
				EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr__hasNext_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumerableExtensions._IgnoreExceptions_d__1<T, TException>>.NativeClassPtr, "<hasNext>5__3");
				EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions._IgnoreExceptions_d__1<T, TException>>.NativeClassPtr, 100663975);
				EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions._IgnoreExceptions_d__1<T, TException>>.NativeClassPtr, 100663976);
				EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions._IgnoreExceptions_d__1<T, TException>>.NativeClassPtr, 100663977);
				EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions._IgnoreExceptions_d__1<T, TException>>.NativeClassPtr, 100663978);
				EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_T__get_Current_Private_Virtual_Final_New_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions._IgnoreExceptions_d__1<T, TException>>.NativeClassPtr, 100663979);
				EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions._IgnoreExceptions_d__1<T, TException>>.NativeClassPtr, 100663980);
				EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions._IgnoreExceptions_d__1<T, TException>>.NativeClassPtr, 100663981);
				EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_T__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions._IgnoreExceptions_d__1<T, TException>>.NativeClassPtr, 100663982);
				EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableExtensions._IgnoreExceptions_d__1<T, TException>>.NativeClassPtr, 100663983);
			}

			// Token: 0x06000742 RID: 1858 RVA: 0x00002510 File Offset: 0x00000710
			public _IgnoreExceptions_d__1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001C2 RID: 450
			// (get) Token: 0x06000743 RID: 1859 RVA: 0x000223F8 File Offset: 0x000205F8
			// (set) Token: 0x06000744 RID: 1860 RVA: 0x00022420 File Offset: 0x00020620
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170001C3 RID: 451
			// (get) Token: 0x06000745 RID: 1861 RVA: 0x00022444 File Offset: 0x00020644
			// (set) Token: 0x06000746 RID: 1862 RVA: 0x00022470 File Offset: 0x00020670
			public unsafe T field_Private_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr_field_Private_T_0);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr_field_Private_T_0);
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

			// Token: 0x170001C4 RID: 452
			// (get) Token: 0x06000747 RID: 1863 RVA: 0x0002252C File Offset: 0x0002072C
			// (set) Token: 0x06000748 RID: 1864 RVA: 0x00022554 File Offset: 0x00020754
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x170001C5 RID: 453
			// (get) Token: 0x06000749 RID: 1865 RVA: 0x00022578 File Offset: 0x00020778
			// (set) Token: 0x0600074A RID: 1866 RVA: 0x000225AC File Offset: 0x000207AC
			public unsafe IEnumerable<T> enumerable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr_enumerable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr_enumerable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001C6 RID: 454
			// (get) Token: 0x0600074B RID: 1867 RVA: 0x000225D4 File Offset: 0x000207D4
			// (set) Token: 0x0600074C RID: 1868 RVA: 0x00022608 File Offset: 0x00020808
			public unsafe IEnumerable<T> __3__enumerable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr___3__enumerable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr___3__enumerable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001C7 RID: 455
			// (get) Token: 0x0600074D RID: 1869 RVA: 0x00022630 File Offset: 0x00020830
			// (set) Token: 0x0600074E RID: 1870 RVA: 0x00022664 File Offset: 0x00020864
			public unsafe Action<TException> onException
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr_onException);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<TException>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr_onException), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001C8 RID: 456
			// (get) Token: 0x0600074F RID: 1871 RVA: 0x0002268C File Offset: 0x0002088C
			// (set) Token: 0x06000750 RID: 1872 RVA: 0x000226C0 File Offset: 0x000208C0
			public unsafe Action<TException> __3__onException
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr___3__onException);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<TException>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr___3__onException), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001C9 RID: 457
			// (get) Token: 0x06000751 RID: 1873 RVA: 0x000226E8 File Offset: 0x000208E8
			// (set) Token: 0x06000752 RID: 1874 RVA: 0x0002271C File Offset: 0x0002091C
			public unsafe IEnumerator<T> _enumerator_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr__enumerator_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr__enumerator_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001CA RID: 458
			// (get) Token: 0x06000753 RID: 1875 RVA: 0x00022744 File Offset: 0x00020944
			// (set) Token: 0x06000754 RID: 1876 RVA: 0x0002276C File Offset: 0x0002096C
			public unsafe bool _hasNext_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr__hasNext_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumerableExtensions._IgnoreExceptions_d__1<T, TException>.NativeFieldInfoPtr__hasNext_5__3)) = value;
				}
			}

			// Token: 0x040004B2 RID: 1202
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040004B3 RID: 1203
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_T_0;

			// Token: 0x040004B4 RID: 1204
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x040004B5 RID: 1205
			private static readonly IntPtr NativeFieldInfoPtr_enumerable;

			// Token: 0x040004B6 RID: 1206
			private static readonly IntPtr NativeFieldInfoPtr___3__enumerable;

			// Token: 0x040004B7 RID: 1207
			private static readonly IntPtr NativeFieldInfoPtr_onException;

			// Token: 0x040004B8 RID: 1208
			private static readonly IntPtr NativeFieldInfoPtr___3__onException;

			// Token: 0x040004B9 RID: 1209
			private static readonly IntPtr NativeFieldInfoPtr__enumerator_5__2;

			// Token: 0x040004BA RID: 1210
			private static readonly IntPtr NativeFieldInfoPtr__hasNext_5__3;

			// Token: 0x040004BB RID: 1211
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040004BC RID: 1212
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040004BD RID: 1213
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040004BE RID: 1214
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x040004BF RID: 1215
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_T__get_Current_Private_Virtual_Final_New_get_T_0;

			// Token: 0x040004C0 RID: 1216
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040004C1 RID: 1217
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040004C2 RID: 1218
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_T__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_T_0;

			// Token: 0x040004C3 RID: 1219
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x020000BE RID: 190
		private sealed class MethodInfoStoreGeneric_NonNull_Public_Static_IEnumerable_1_T_IEnumerable_1_T_0<T>
		{
			// Token: 0x040004C4 RID: 1220
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumerableExtensions.NativeMethodInfoPtr_NonNull_Public_Static_IEnumerable_1_T_IEnumerable_1_T_0, Il2CppClassPointerStore<EnumerableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000BF RID: 191
		private sealed class MethodInfoStoreGeneric_IgnoreExceptions_Public_Static_IEnumerable_1_T_IEnumerable_1_T_Action_1_TException_0<T, TException>
		{
			// Token: 0x040004C5 RID: 1221
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumerableExtensions.NativeMethodInfoPtr_IgnoreExceptions_Public_Static_IEnumerable_1_T_IEnumerable_1_T_Action_1_TException_0, Il2CppClassPointerStore<EnumerableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TException>.NativeClassPtr))
			}))));
		}
	}
}
