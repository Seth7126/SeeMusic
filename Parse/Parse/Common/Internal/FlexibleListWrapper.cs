using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace Parse.Common.Internal
{
	// Token: 0x020000E3 RID: 227
	public class FlexibleListWrapper<TOut, TIn> : Object
	{
		// Token: 0x06000895 RID: 2197 RVA: 0x0002DC0C File Offset: 0x0002BE0C
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FlexibleListWrapper(IList<TIn> toWrap)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toWrap);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr__ctor_Public_Void_IList_1_TIn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x0002DC70 File Offset: 0x0002BE70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021117, XrefRangeEnd = 1021126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int IndexOf(TOut item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TOut).IsValueType)
				{
					TOut tout = item;
					intPtr = ((tout is string) ? IL2CPP.ManagedStringToIl2Cpp(tout as string) : IL2CPP.Il2CppObjectBaseToPtr(tout as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_IndexOf_Public_Virtual_Final_New_Int32_TOut_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x0002DD18 File Offset: 0x0002BF18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021126, XrefRangeEnd = 1021135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Insert(int index, TOut item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(TOut).IsValueType)
			{
				TOut tout = item;
				intPtr = ((tout is string) ? IL2CPP.ManagedStringToIl2Cpp(tout as string) : IL2CPP.Il2CppObjectBaseToPtr(tout as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref item;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_Insert_Public_Virtual_Final_New_Void_Int32_TOut_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x0002DDC4 File Offset: 0x0002BFC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021135, XrefRangeEnd = 1021147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RemoveAt(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_RemoveAt_Public_Virtual_Final_New_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700025B RID: 603
		public unsafe virtual TOut this[int index]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021147, XrefRangeEnd = 1021156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_TOut_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TOut>(intPtr, false, true);
				}
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021156, XrefRangeEnd = 1021165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr;
				if (!typeof(TOut).IsValueType)
				{
					TOut tout = value;
					intPtr = ((tout is string) ? IL2CPP.ManagedStringToIl2Cpp(tout as string) : IL2CPP.Il2CppObjectBaseToPtr(tout as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_set_Item_Public_Virtual_Final_New_set_Void_Int32_TOut_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x0002DF24 File Offset: 0x0002C124
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021165, XrefRangeEnd = 1021174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Add(TOut item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TOut).IsValueType)
				{
					TOut tout = item;
					intPtr = ((tout is string) ? IL2CPP.ManagedStringToIl2Cpp(tout as string) : IL2CPP.Il2CppObjectBaseToPtr(tout as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_TOut_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x0002DFBC File Offset: 0x0002C1BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021174, XrefRangeEnd = 1021186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_Clear_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x0002E000 File Offset: 0x0002C200
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021186, XrefRangeEnd = 1021195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Contains(TOut item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TOut).IsValueType)
				{
					TOut tout = item;
					intPtr = ((tout is string) ? IL2CPP.ManagedStringToIl2Cpp(tout as string) : IL2CPP.Il2CppObjectBaseToPtr(tout as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_Contains_Public_Virtual_Final_New_Boolean_TOut_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x0002E0A8 File Offset: 0x0002C2A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021195, XrefRangeEnd = 1021207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CopyTo(Il2CppArrayBase<TOut> array, int arrayIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arrayIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppArrayBase_1_TOut_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x0600089F RID: 2207 RVA: 0x0002E114 File Offset: 0x0002C314
		public unsafe virtual int Count
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021207, XrefRangeEnd = 1021210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060008A0 RID: 2208 RVA: 0x0002E164 File Offset: 0x0002C364
		public unsafe virtual bool IsReadOnly
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021210, XrefRangeEnd = 1021220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x0002E1B4 File Offset: 0x0002C3B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021220, XrefRangeEnd = 1021229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Remove(TOut item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TOut).IsValueType)
				{
					TOut tout = item;
					intPtr = ((tout is string) ? IL2CPP.ManagedStringToIl2Cpp(tout as string) : IL2CPP.Il2CppObjectBaseToPtr(tout as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_TOut_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x0002E25C File Offset: 0x0002C45C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021229, XrefRangeEnd = 1021232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator<TOut> GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_TOut_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<TOut>>(intPtr3) : null;
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x0002E2B4 File Offset: 0x0002C4B4
		[CallerCount(0)]
		public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x0002E30C File Offset: 0x0002C50C
		// Note: this type is marked as 'beforefieldinit'.
		static FlexibleListWrapper()
		{
			Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Common.Internal", "FlexibleListWrapper`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TOut>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TIn>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>>.NativeClassPtr);
			FlexibleListWrapper<TOut, TIn>.NativeFieldInfoPtr_toWrap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>>.NativeClassPtr, "toWrap");
			FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr__ctor_Public_Void_IList_1_TIn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>>.NativeClassPtr, 100664342);
			FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_IndexOf_Public_Virtual_Final_New_Int32_TOut_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>>.NativeClassPtr, 100664343);
			FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_Insert_Public_Virtual_Final_New_Void_Int32_TOut_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>>.NativeClassPtr, 100664344);
			FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_RemoveAt_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>>.NativeClassPtr, 100664345);
			FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_TOut_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>>.NativeClassPtr, 100664346);
			FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_set_Item_Public_Virtual_Final_New_set_Void_Int32_TOut_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>>.NativeClassPtr, 100664347);
			FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_TOut_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>>.NativeClassPtr, 100664348);
			FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_Clear_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>>.NativeClassPtr, 100664349);
			FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_Contains_Public_Virtual_Final_New_Boolean_TOut_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>>.NativeClassPtr, 100664350);
			FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppArrayBase_1_TOut_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>>.NativeClassPtr, 100664351);
			FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>>.NativeClassPtr, 100664352);
			FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>>.NativeClassPtr, 100664353);
			FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_TOut_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>>.NativeClassPtr, 100664354);
			FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_TOut_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>>.NativeClassPtr, 100664355);
			FlexibleListWrapper<TOut, TIn>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>>.NativeClassPtr, 100664356);
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00002409 File Offset: 0x00000609
		public FlexibleListWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060008A6 RID: 2214 RVA: 0x0002E4CC File Offset: 0x0002C6CC
		// (set) Token: 0x060008A7 RID: 2215 RVA: 0x0002E500 File Offset: 0x0002C700
		public unsafe IList<TIn> toWrap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FlexibleListWrapper<TOut, TIn>.NativeFieldInfoPtr_toWrap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList<TIn>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FlexibleListWrapper<TOut, TIn>.NativeFieldInfoPtr_toWrap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040005F6 RID: 1526
		private static readonly IntPtr NativeFieldInfoPtr_toWrap;

		// Token: 0x040005F7 RID: 1527
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IList_1_TIn_0;

		// Token: 0x040005F8 RID: 1528
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Virtual_Final_New_Int32_TOut_0;

		// Token: 0x040005F9 RID: 1529
		private static readonly IntPtr NativeMethodInfoPtr_Insert_Public_Virtual_Final_New_Void_Int32_TOut_0;

		// Token: 0x040005FA RID: 1530
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAt_Public_Virtual_Final_New_Void_Int32_0;

		// Token: 0x040005FB RID: 1531
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_TOut_Int32_0;

		// Token: 0x040005FC RID: 1532
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_Virtual_Final_New_set_Void_Int32_TOut_0;

		// Token: 0x040005FD RID: 1533
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_TOut_0;

		// Token: 0x040005FE RID: 1534
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Virtual_Final_New_Void_0;

		// Token: 0x040005FF RID: 1535
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Virtual_Final_New_Boolean_TOut_0;

		// Token: 0x04000600 RID: 1536
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppArrayBase_1_TOut_Int32_0;

		// Token: 0x04000601 RID: 1537
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x04000602 RID: 1538
		private static readonly IntPtr NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000603 RID: 1539
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_TOut_0;

		// Token: 0x04000604 RID: 1540
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_TOut_0;

		// Token: 0x04000605 RID: 1541
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x020000E4 RID: 228
		[ObfuscatedName("Parse.Common.Internal.FlexibleListWrapper`2/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique : Object
		{
			// Token: 0x060008A8 RID: 2216 RVA: 0x0002E528 File Offset: 0x0002C728
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008A9 RID: 2217 RVA: 0x0002E574 File Offset: 0x0002C774
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021066, XrefRangeEnd = 1021073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TOut _CopyTo_b__11_0(TIn item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TIn).IsValueType)
					{
						TIn tin = item;
						intPtr = ((tin is string) ? IL2CPP.ManagedStringToIl2Cpp(tin as string) : IL2CPP.Il2CppObjectBaseToPtr(tin as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref item;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique.NativeMethodInfoPtr__CopyTo_b__11_0_Internal_TOut_TIn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return IL2CPP.PointerToValueGeneric<TOut>(intPtr2, false, true);
				}
			}

			// Token: 0x060008AA RID: 2218 RVA: 0x0002E618 File Offset: 0x0002C818
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique()
			{
				Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TOut>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TIn>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique>.NativeClassPtr);
				FlexibleListWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique>.NativeClassPtr, "<>9");
				FlexibleListWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique.NativeFieldInfoPtr___9__11_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique>.NativeClassPtr, "<>9__11_0");
				FlexibleListWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique>.NativeClassPtr, 100664358);
				FlexibleListWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique.NativeMethodInfoPtr__CopyTo_b__11_0_Internal_TOut_TIn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique>.NativeClassPtr, 100664359);
			}

			// Token: 0x060008AB RID: 2219 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700025E RID: 606
			// (get) Token: 0x060008AC RID: 2220 RVA: 0x0002E6E0 File Offset: 0x0002C8E0
			// (set) Token: 0x060008AD RID: 2221 RVA: 0x0002E70B File Offset: 0x0002C90B
			public unsafe static FlexibleListWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FlexibleListWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FlexibleListWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FlexibleListWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700025F RID: 607
			// (get) Token: 0x060008AE RID: 2222 RVA: 0x0002E720 File Offset: 0x0002C920
			// (set) Token: 0x060008AF RID: 2223 RVA: 0x0002E74B File Offset: 0x0002C94B
			public unsafe static Func<TIn, TOut> __9__11_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FlexibleListWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique.NativeFieldInfoPtr___9__11_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TIn, TOut>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FlexibleListWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFu2TITOUnique.NativeFieldInfoPtr___9__11_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000606 RID: 1542
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000607 RID: 1543
			private static readonly IntPtr NativeFieldInfoPtr___9__11_0;

			// Token: 0x04000608 RID: 1544
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000609 RID: 1545
			private static readonly IntPtr NativeMethodInfoPtr__CopyTo_b__11_0_Internal_TOut_TIn_0;
		}

		// Token: 0x020000E5 RID: 229
		[ObfuscatedName("Parse.Common.Internal.FlexibleListWrapper`2/<GetEnumerator>d__17")]
		public sealed class _GetEnumerator_d__17 : Object
		{
			// Token: 0x060008B0 RID: 2224 RVA: 0x0002E760 File Offset: 0x0002C960
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetEnumerator_d__17(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060008B1 RID: 2225 RVA: 0x0002E7C0 File Offset: 0x0002C9C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008B2 RID: 2226 RVA: 0x0002E804 File Offset: 0x0002CA04
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021073, XrefRangeEnd = 1021092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060008B3 RID: 2227 RVA: 0x0002E854 File Offset: 0x0002CA54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021092, XrefRangeEnd = 1021097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000264 RID: 612
			// (get) Token: 0x060008B4 RID: 2228 RVA: 0x0002E898 File Offset: 0x0002CA98
			public unsafe TOut System.Collections.Generic.IEnumerator<TOut>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TOut__get_Current_Private_Virtual_Final_New_get_TOut_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TOut>(intPtr, false, true);
				}
			}

			// Token: 0x060008B5 RID: 2229 RVA: 0x0002E8E8 File Offset: 0x0002CAE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021097, XrefRangeEnd = 1021115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000265 RID: 613
			// (get) Token: 0x060008B6 RID: 2230 RVA: 0x0002E92C File Offset: 0x0002CB2C
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021115, XrefRangeEnd = 1021117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060008B7 RID: 2231 RVA: 0x0002E984 File Offset: 0x0002CB84
			// Note: this type is marked as 'beforefieldinit'.
			static _GetEnumerator_d__17()
			{
				Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>>.NativeClassPtr, "<GetEnumerator>d__17"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TOut>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TIn>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17>.NativeClassPtr);
				FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17>.NativeClassPtr, "<>1__state");
				FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeFieldInfoPtr_field_Private_TOut_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17>.NativeClassPtr, "<>2__current");
				FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeFieldInfoPtr_field_Public_FlexibleListWrapper_2_TOut_TIn_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17>.NativeClassPtr, "<>4__this");
				FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17>.NativeClassPtr, "<>7__wrap1");
				FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17>.NativeClassPtr, 100664360);
				FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17>.NativeClassPtr, 100664361);
				FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17>.NativeClassPtr, 100664362);
				FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17>.NativeClassPtr, 100664363);
				FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TOut__get_Current_Private_Virtual_Final_New_get_TOut_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17>.NativeClassPtr, 100664364);
				FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17>.NativeClassPtr, 100664365);
				FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17>.NativeClassPtr, 100664366);
			}

			// Token: 0x060008B8 RID: 2232 RVA: 0x00002409 File Offset: 0x00000609
			public _GetEnumerator_d__17(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000260 RID: 608
			// (get) Token: 0x060008B9 RID: 2233 RVA: 0x0002EAD8 File Offset: 0x0002CCD8
			// (set) Token: 0x060008BA RID: 2234 RVA: 0x0002EB00 File Offset: 0x0002CD00
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000261 RID: 609
			// (get) Token: 0x060008BB RID: 2235 RVA: 0x0002EB24 File Offset: 0x0002CD24
			// (set) Token: 0x060008BC RID: 2236 RVA: 0x0002EB50 File Offset: 0x0002CD50
			public unsafe TOut field_Private_TOut_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeFieldInfoPtr_field_Private_TOut_0);
					return IL2CPP.PointerToValueGeneric<TOut>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeFieldInfoPtr_field_Private_TOut_0);
					Type typeFromHandle = typeof(TOut);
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

			// Token: 0x17000262 RID: 610
			// (get) Token: 0x060008BD RID: 2237 RVA: 0x0002EC0C File Offset: 0x0002CE0C
			// (set) Token: 0x060008BE RID: 2238 RVA: 0x0002EC40 File Offset: 0x0002CE40
			public unsafe FlexibleListWrapper<TOut, TIn> field_Public_FlexibleListWrapper_2_TOut_TIn_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeFieldInfoPtr_field_Public_FlexibleListWrapper_2_TOut_TIn_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FlexibleListWrapper<TOut, TIn>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeFieldInfoPtr_field_Public_FlexibleListWrapper_2_TOut_TIn_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000263 RID: 611
			// (get) Token: 0x060008BF RID: 2239 RVA: 0x0002EC68 File Offset: 0x0002CE68
			// (set) Token: 0x060008C0 RID: 2240 RVA: 0x0002EC9C File Offset: 0x0002CE9C
			public unsafe IEnumerator __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FlexibleListWrapper<TOut, TIn>._GetEnumerator_d__17.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400060A RID: 1546
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400060B RID: 1547
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_TOut_0;

			// Token: 0x0400060C RID: 1548
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_FlexibleListWrapper_2_TOut_TIn_0;

			// Token: 0x0400060D RID: 1549
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x0400060E RID: 1550
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400060F RID: 1551
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000610 RID: 1552
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000611 RID: 1553
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x04000612 RID: 1554
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_TOut__get_Current_Private_Virtual_Final_New_get_TOut_0;

			// Token: 0x04000613 RID: 1555
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000614 RID: 1556
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
