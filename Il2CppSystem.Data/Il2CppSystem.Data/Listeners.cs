using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Data
{
	// Token: 0x0200008C RID: 140
	public sealed class Listeners<TElem> : Object where TElem : class
	{
		// Token: 0x06000B5C RID: 2908 RVA: 0x000431E0 File Offset: 0x000413E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 697526, RefRangeEnd = 697527, XrefRangeStart = 697521, XrefRangeEnd = 697526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Listeners(int ObjectID, Listeners<TElem>.Func<TElem, bool> notifyFilter)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Listeners<TElem>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ObjectID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(notifyFilter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Listeners<TElem>.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Func_2_TElem_TElem_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000B5D RID: 2909 RVA: 0x00043258 File Offset: 0x00041458
		public unsafe bool HasListeners
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 697527, RefRangeEnd = 697533, XrefRangeStart = 697527, XrefRangeEnd = 697527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Listeners<TElem>.NativeMethodInfoPtr_get_HasListeners_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x000432A8 File Offset: 0x000414A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 697534, RefRangeEnd = 697536, XrefRangeStart = 697533, XrefRangeEnd = 697534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(TElem listener)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TElem).IsValueType)
				{
					TElem telem = listener;
					intPtr = ((telem is string) ? IL2CPP.ManagedStringToIl2Cpp(telem as string) : IL2CPP.Il2CppObjectBaseToPtr(telem as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref listener;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Listeners<TElem>.NativeMethodInfoPtr_Add_Internal_Void_TElem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x00043340 File Offset: 0x00041540
		[CallerCount(0)]
		public unsafe int IndexOfReference(TElem listener)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TElem).IsValueType)
				{
					TElem telem = listener;
					intPtr = ((telem is string) ? IL2CPP.ManagedStringToIl2Cpp(telem as string) : IL2CPP.Il2CppObjectBaseToPtr(telem as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref listener;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Listeners<TElem>.NativeMethodInfoPtr_IndexOfReference_Internal_Int32_TElem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x000433E8 File Offset: 0x000415E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 697536, RefRangeEnd = 697537, XrefRangeStart = 697536, XrefRangeEnd = 697536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove(TElem listener)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TElem).IsValueType)
				{
					TElem telem = listener;
					intPtr = ((telem is string) ? IL2CPP.ManagedStringToIl2Cpp(telem as string) : IL2CPP.Il2CppObjectBaseToPtr(telem as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref listener;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Listeners<TElem>.NativeMethodInfoPtr_Remove_Internal_Void_TElem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x00043480 File Offset: 0x00041680
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 697540, RefRangeEnd = 697541, XrefRangeStart = 697537, XrefRangeEnd = 697540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Notify<T1, T2, T3>(T1 arg1, T2 arg2, T3 arg3, Listeners<TElem>.Action<TElem, T1, T2, T3> action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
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
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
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
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3;
			if (!typeof(T3).IsValueType)
			{
				T3 t3 = arg3;
				intPtr3 = ((t3 is string) ? IL2CPP.ManagedStringToIl2Cpp(t3 as string) : IL2CPP.Il2CppObjectBaseToPtr(t3 as Il2CppObjectBase));
			}
			else
			{
				intPtr3 = ref arg3;
			}
			ptr4 = intPtr3;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr5;
			IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(Listeners<T1>.MethodInfoStoreGeneric_Notify_Internal_Void_T1_T2_T3_Action_4_TElem_TElem_T1_T2_T3_0<T2, T3>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr5);
			Il2CppException.RaiseExceptionIfNecessary(intPtr5);
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x000435DC File Offset: 0x000417DC
		[CallerCount(0)]
		public unsafe void RemoveNullListeners(int nullIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nullIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Listeners<TElem>.NativeMethodInfoPtr_RemoveNullListeners_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x00043630 File Offset: 0x00041830
		// Note: this type is marked as 'beforefieldinit'.
		static Listeners()
		{
			Il2CppClassPointerStore<Listeners<TElem>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "Listeners`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElem>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Listeners<TElem>>.NativeClassPtr);
			Listeners<TElem>.NativeFieldInfoPtr__listeners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Listeners<TElem>>.NativeClassPtr, "_listeners");
			Listeners<TElem>.NativeFieldInfoPtr__filter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Listeners<TElem>>.NativeClassPtr, "_filter");
			Listeners<TElem>.NativeFieldInfoPtr__objectID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Listeners<TElem>>.NativeClassPtr, "_objectID");
			Listeners<TElem>.NativeFieldInfoPtr__listenerReaderCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Listeners<TElem>>.NativeClassPtr, "_listenerReaderCount");
			Listeners<TElem>.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Func_2_TElem_TElem_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Listeners<TElem>>.NativeClassPtr, 100665061);
			Listeners<TElem>.NativeMethodInfoPtr_get_HasListeners_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Listeners<TElem>>.NativeClassPtr, 100665062);
			Listeners<TElem>.NativeMethodInfoPtr_Add_Internal_Void_TElem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Listeners<TElem>>.NativeClassPtr, 100665063);
			Listeners<TElem>.NativeMethodInfoPtr_IndexOfReference_Internal_Int32_TElem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Listeners<TElem>>.NativeClassPtr, 100665064);
			Listeners<TElem>.NativeMethodInfoPtr_Remove_Internal_Void_TElem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Listeners<TElem>>.NativeClassPtr, 100665065);
			Listeners<TElem>.NativeMethodInfoPtr_Notify_Internal_Void_T1_T2_T3_Action_4_TElem_TElem_T1_T2_T3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Listeners<TElem>>.NativeClassPtr, 100665066);
			Listeners<TElem>.NativeMethodInfoPtr_RemoveNullListeners_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Listeners<TElem>>.NativeClassPtr, 100665067);
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x000022B0 File Offset: 0x000004B0
		public Listeners(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000B65 RID: 2917 RVA: 0x00043778 File Offset: 0x00041978
		// (set) Token: 0x06000B66 RID: 2918 RVA: 0x000437AC File Offset: 0x000419AC
		public unsafe List<TElem> _listeners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Listeners<TElem>.NativeFieldInfoPtr__listeners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TElem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Listeners<TElem>.NativeFieldInfoPtr__listeners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000B67 RID: 2919 RVA: 0x000437D4 File Offset: 0x000419D4
		// (set) Token: 0x06000B68 RID: 2920 RVA: 0x00043808 File Offset: 0x00041A08
		public unsafe Listeners<TElem>.Func<TElem, bool> _filter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Listeners<TElem>.NativeFieldInfoPtr__filter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Listeners<TElem>.Func<TElem, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Listeners<TElem>.NativeFieldInfoPtr__filter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000B69 RID: 2921 RVA: 0x00043830 File Offset: 0x00041A30
		// (set) Token: 0x06000B6A RID: 2922 RVA: 0x00043858 File Offset: 0x00041A58
		public unsafe int _objectID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Listeners<TElem>.NativeFieldInfoPtr__objectID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Listeners<TElem>.NativeFieldInfoPtr__objectID)) = value;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000B6B RID: 2923 RVA: 0x0004387C File Offset: 0x00041A7C
		// (set) Token: 0x06000B6C RID: 2924 RVA: 0x000438A4 File Offset: 0x00041AA4
		public unsafe int _listenerReaderCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Listeners<TElem>.NativeFieldInfoPtr__listenerReaderCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Listeners<TElem>.NativeFieldInfoPtr__listenerReaderCount)) = value;
			}
		}

		// Token: 0x04000989 RID: 2441
		private static readonly IntPtr NativeFieldInfoPtr__listeners;

		// Token: 0x0400098A RID: 2442
		private static readonly IntPtr NativeFieldInfoPtr__filter;

		// Token: 0x0400098B RID: 2443
		private static readonly IntPtr NativeFieldInfoPtr__objectID;

		// Token: 0x0400098C RID: 2444
		private static readonly IntPtr NativeFieldInfoPtr__listenerReaderCount;

		// Token: 0x0400098D RID: 2445
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_Func_2_TElem_TElem_Boolean_0;

		// Token: 0x0400098E RID: 2446
		private static readonly IntPtr NativeMethodInfoPtr_get_HasListeners_Internal_get_Boolean_0;

		// Token: 0x0400098F RID: 2447
		private static readonly IntPtr NativeMethodInfoPtr_Add_Internal_Void_TElem_0;

		// Token: 0x04000990 RID: 2448
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfReference_Internal_Int32_TElem_0;

		// Token: 0x04000991 RID: 2449
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Internal_Void_TElem_0;

		// Token: 0x04000992 RID: 2450
		private static readonly IntPtr NativeMethodInfoPtr_Notify_Internal_Void_T1_T2_T3_Action_4_TElem_TElem_T1_T2_T3_0;

		// Token: 0x04000993 RID: 2451
		private static readonly IntPtr NativeMethodInfoPtr_RemoveNullListeners_Private_Void_Int32_0;

		// Token: 0x0200008D RID: 141
		public sealed class Action<T1, T2, T3, T4> : MulticastDelegate
		{
			// Token: 0x06000B6D RID: 2925 RVA: 0x000438C8 File Offset: 0x00041AC8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 697446, RefRangeEnd = 697447, XrefRangeStart = 697434, XrefRangeEnd = 697446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Action(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Listeners<TElem>.Action<T1, T2, T3, T4>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Listeners<TElem>.Action<T1, T2, T3, T4>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B6E RID: 2926 RVA: 0x00043940 File Offset: 0x00041B40
			[CallerCount(0)]
			public unsafe void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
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
				}
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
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
				ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr3;
				if (!typeof(T3).IsValueType)
				{
					T3 t3 = arg3;
					intPtr3 = ((t3 is string) ? IL2CPP.ManagedStringToIl2Cpp(t3 as string) : IL2CPP.Il2CppObjectBaseToPtr(t3 as Il2CppObjectBase));
				}
				else
				{
					intPtr3 = ref arg3;
				}
				ptr4 = intPtr3;
				ref IntPtr ptr5 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr4;
				if (!typeof(T4).IsValueType)
				{
					T4 t4 = arg4;
					intPtr4 = ((t4 is string) ? IL2CPP.ManagedStringToIl2Cpp(t4 as string) : IL2CPP.Il2CppObjectBaseToPtr(t4 as Il2CppObjectBase));
				}
				else
				{
					intPtr4 = ref arg4;
				}
				ptr5 = intPtr4;
				IntPtr intPtr6;
				IntPtr intPtr5 = IL2CPP.il2cpp_runtime_invoke(Listeners<TElem>.Action<T1, T2, T3, T4>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_T1_T2_T3_T4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr6);
				Il2CppException.RaiseExceptionIfNecessary(intPtr6);
			}

			// Token: 0x06000B6F RID: 2927 RVA: 0x00043ADC File Offset: 0x00041CDC
			// Note: this type is marked as 'beforefieldinit'.
			static Action()
			{
				Il2CppClassPointerStore<Listeners<TElem>.Action<T1, T2, T3, T4>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Listeners<TElem>>.NativeClassPtr, "Action`4"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElem>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T1>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T2>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T3>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T4>.NativeClassPtr))
				})).TypeHandle.value);
				Listeners<TElem>.Action<T1, T2, T3, T4>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Listeners<TElem>.Action<T1, T2, T3, T4>>.NativeClassPtr, 100665068);
				Listeners<TElem>.Action<T1, T2, T3, T4>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_T1_T2_T3_T4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Listeners<TElem>.Action<T1, T2, T3, T4>>.NativeClassPtr, 100665069);
			}

			// Token: 0x06000B70 RID: 2928 RVA: 0x0000C312 File Offset: 0x0000A512
			public Action(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000B71 RID: 2929 RVA: 0x00043BA8 File Offset: 0x00041DA8
			public static implicit operator Listeners<TElem>.Action<T1, T2, T3, T4>(global::System.Action<T1, T2, T3, T4> A_0)
			{
				return DelegateSupport.ConvertDelegate<Listeners<TElem>.Action<T1, T2, T3, T4>>(A_0);
			}

			// Token: 0x06000B72 RID: 2930 RVA: 0x00043BB0 File Offset: 0x00041DB0
			public static Listeners<TElem>.Action<T1, T2, T3, T4>operator +(Listeners<TElem>.Action<T1, T2, T3, T4> A_0, Listeners<TElem>.Action<T1, T2, T3, T4> A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<Listeners<TElem>.Action<T1, T2, T3, T4>>();
			}

			// Token: 0x06000B73 RID: 2931 RVA: 0x00043BBE File Offset: 0x00041DBE
			public static Listeners<TElem>.Action<T1, T2, T3, T4>operator -(Listeners<TElem>.Action<T1, T2, T3, T4> A_0, Listeners<TElem>.Action<T1, T2, T3, T4> A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<Listeners<TElem>.Action<T1, T2, T3, T4>>();
				}
				return delegate2;
			}

			// Token: 0x04000994 RID: 2452
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000995 RID: 2453
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_T1_T2_T3_T4_0;
		}

		// Token: 0x0200008E RID: 142
		public sealed class Func<T1, TResult> : MulticastDelegate
		{
			// Token: 0x06000B74 RID: 2932 RVA: 0x00043BD0 File Offset: 0x00041DD0
			[CallerCount(62)]
			[CachedScanResults(RefRangeStart = 697459, RefRangeEnd = 697521, XrefRangeStart = 697447, XrefRangeEnd = 697459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Func(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Listeners<TElem>.Func<T1, TResult>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Listeners<TElem>.Func<T1, TResult>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B75 RID: 2933 RVA: 0x00043C48 File Offset: 0x00041E48
			[CallerCount(0)]
			public unsafe TResult Invoke(T1 arg1)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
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
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Listeners<TElem>.Func<T1, TResult>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_TResult_T1_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return IL2CPP.PointerToValueGeneric<TResult>(intPtr2, false, true);
				}
			}

			// Token: 0x06000B76 RID: 2934 RVA: 0x00043CEC File Offset: 0x00041EEC
			// Note: this type is marked as 'beforefieldinit'.
			static Func()
			{
				Il2CppClassPointerStore<Listeners<TElem>.Func<T1, TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Listeners<TElem>>.NativeClassPtr, "Func`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElem>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T1>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
				})).TypeHandle.value);
				Listeners<TElem>.Func<T1, TResult>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Listeners<TElem>.Func<T1, TResult>>.NativeClassPtr, 100665070);
				Listeners<TElem>.Func<T1, TResult>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_TResult_T1_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Listeners<TElem>.Func<T1, TResult>>.NativeClassPtr, 100665071);
			}

			// Token: 0x06000B77 RID: 2935 RVA: 0x0000C312 File Offset: 0x0000A512
			public Func(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000B78 RID: 2936 RVA: 0x00043D94 File Offset: 0x00041F94
			public static implicit operator Listeners<TElem>.Func<T1, TResult>(global::System.Func<T1, TResult> A_0)
			{
				return DelegateSupport.ConvertDelegate<Listeners<TElem>.Func<T1, TResult>>(A_0);
			}

			// Token: 0x06000B79 RID: 2937 RVA: 0x00043D9C File Offset: 0x00041F9C
			public static Listeners<TElem>.Func<T1, TResult>operator +(Listeners<TElem>.Func<T1, TResult> A_0, Listeners<TElem>.Func<T1, TResult> A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<Listeners<TElem>.Func<T1, TResult>>();
			}

			// Token: 0x06000B7A RID: 2938 RVA: 0x00043DAA File Offset: 0x00041FAA
			public static Listeners<TElem>.Func<T1, TResult>operator -(Listeners<TElem>.Func<T1, TResult> A_0, Listeners<TElem>.Func<T1, TResult> A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<Listeners<TElem>.Func<T1, TResult>>();
				}
				return delegate2;
			}

			// Token: 0x04000996 RID: 2454
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000997 RID: 2455
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_TResult_T1_0;
		}

		// Token: 0x0200008F RID: 143
		private sealed class MethodInfoStoreGeneric_Notify_Internal_Void_T1_T2_T3_Action_4_TElem_TElem_T1_T2_T3_0<T2, T3>
		{
			// Token: 0x04000998 RID: 2456
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Listeners<T1>.NativeMethodInfoPtr_Notify_Internal_Void_T1_T2_T3_Action_4_TElem_TElem_T1_T2_T3_0, Il2CppClassPointerStore<Listeners<T1>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T1>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T2>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T3>.NativeClassPtr))
			}))));
		}
	}
}
