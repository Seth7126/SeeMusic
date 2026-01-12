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
	// Token: 0x020000E0 RID: 224
	public class FlexibleDictionaryWrapper<TOut, TIn> : Object
	{
		// Token: 0x06000863 RID: 2147 RVA: 0x0002CA20 File Offset: 0x0002AC20
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FlexibleDictionaryWrapper(IDictionary<string, TIn> toWrap)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toWrap);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr__ctor_Public_Void_IDictionary_2_String_TIn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x0002CA84 File Offset: 0x0002AC84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020953, XrefRangeEnd = 1020962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Add(string key, TOut value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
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
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_String_TOut_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x0002CB34 File Offset: 0x0002AD34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020962, XrefRangeEnd = 1020965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool ContainsKey(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_ContainsKey_Public_Virtual_Final_New_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000866 RID: 2150 RVA: 0x0002CB9C File Offset: 0x0002AD9C
		public unsafe virtual ICollection<string> Keys
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020965, XrefRangeEnd = 1020968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_get_Keys_Public_Virtual_Final_New_get_ICollection_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<string>>(intPtr3) : null;
			}
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x0002CBF4 File Offset: 0x0002ADF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020968, XrefRangeEnd = 1020971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Remove(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x0002CC5C File Offset: 0x0002AE5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020971, XrefRangeEnd = 1020980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool TryGetValue(string key, out TOut value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			IntPtr intPtr2;
			if (!typeof(TOut).IsValueType)
			{
				intPtr = 0;
				intPtr2 = &intPtr;
			}
			else
			{
				intPtr2 = ref value;
			}
			ptr2 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_String_byref_TOut_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			if (!typeof(TOut).IsValueType)
			{
				IntPtr intPtr5 = intPtr;
				value = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<TOut>(intPtr5, false, false));
			}
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x0002CD28 File Offset: 0x0002AF28
		public unsafe virtual ICollection<TOut> Values
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020980, XrefRangeEnd = 1020994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_get_Values_Public_Virtual_Final_New_get_ICollection_1_TOut_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<TOut>>(intPtr3) : null;
			}
		}

		// Token: 0x1700024E RID: 590
		public unsafe virtual TOut this[string key]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020994, XrefRangeEnd = 1021003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_TOut_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TOut>(intPtr, false, true);
				}
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021003, XrefRangeEnd = 1021012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_set_Item_Public_Virtual_Final_New_set_Void_String_TOut_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x0002CE94 File Offset: 0x0002B094
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021012, XrefRangeEnd = 1021022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Add(KeyValuePair<string, TOut> item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(item));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_KeyValuePair_2_String_TOut_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x0002CEF4 File Offset: 0x0002B0F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021022, XrefRangeEnd = 1021025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_Clear_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x0002CF38 File Offset: 0x0002B138
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021025, XrefRangeEnd = 1021035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Contains(KeyValuePair<string, TOut> item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(item));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_Contains_Public_Virtual_Final_New_Boolean_KeyValuePair_2_String_TOut_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x0002CFA4 File Offset: 0x0002B1A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021035, XrefRangeEnd = 1021047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CopyTo(Il2CppReferenceArray<KeyValuePair<string, TOut>> array, int arrayIndex)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppReferenceArray_1_KeyValuePair_2_String_TOut_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000870 RID: 2160 RVA: 0x0002D010 File Offset: 0x0002B210
		public unsafe virtual int Count
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021047, XrefRangeEnd = 1021050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x0002D060 File Offset: 0x0002B260
		public unsafe virtual bool IsReadOnly
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021050, XrefRangeEnd = 1021053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x0002D0B0 File Offset: 0x0002B2B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021053, XrefRangeEnd = 1021063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Remove(KeyValuePair<string, TOut> item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(item));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_KeyValuePair_2_String_TOut_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x0002D11C File Offset: 0x0002B31C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021063, XrefRangeEnd = 1021066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator<KeyValuePair<string, TOut>> GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_TOut_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<KeyValuePair<string, TOut>>>(intPtr3) : null;
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x0002D174 File Offset: 0x0002B374
		[CallerCount(0)]
		public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x0002D1CC File Offset: 0x0002B3CC
		// Note: this type is marked as 'beforefieldinit'.
		static FlexibleDictionaryWrapper()
		{
			Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Common.Internal", "FlexibleDictionaryWrapper`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TOut>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TIn>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr);
			FlexibleDictionaryWrapper<TOut, TIn>.NativeFieldInfoPtr_toWrap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr, "toWrap");
			FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr__ctor_Public_Void_IDictionary_2_String_TIn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr, 100664313);
			FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_String_TOut_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr, 100664314);
			FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_ContainsKey_Public_Virtual_Final_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr, 100664315);
			FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_get_Keys_Public_Virtual_Final_New_get_ICollection_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr, 100664316);
			FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr, 100664317);
			FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_String_byref_TOut_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr, 100664318);
			FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_get_Values_Public_Virtual_Final_New_get_ICollection_1_TOut_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr, 100664319);
			FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_TOut_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr, 100664320);
			FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_set_Item_Public_Virtual_Final_New_set_Void_String_TOut_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr, 100664321);
			FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_KeyValuePair_2_String_TOut_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr, 100664322);
			FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_Clear_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr, 100664323);
			FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_Contains_Public_Virtual_Final_New_Boolean_KeyValuePair_2_String_TOut_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr, 100664324);
			FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppReferenceArray_1_KeyValuePair_2_String_TOut_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr, 100664325);
			FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr, 100664326);
			FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr, 100664327);
			FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_KeyValuePair_2_String_TOut_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr, 100664328);
			FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_TOut_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr, 100664329);
			FlexibleDictionaryWrapper<TOut, TIn>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr, 100664330);
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x00002409 File Offset: 0x00000609
		public FlexibleDictionaryWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x0002D3C8 File Offset: 0x0002B5C8
		// (set) Token: 0x06000878 RID: 2168 RVA: 0x0002D3FC File Offset: 0x0002B5FC
		public unsafe IDictionary<string, TIn> toWrap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FlexibleDictionaryWrapper<TOut, TIn>.NativeFieldInfoPtr_toWrap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, TIn>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FlexibleDictionaryWrapper<TOut, TIn>.NativeFieldInfoPtr_toWrap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040005D2 RID: 1490
		private static readonly IntPtr NativeFieldInfoPtr_toWrap;

		// Token: 0x040005D3 RID: 1491
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IDictionary_2_String_TIn_0;

		// Token: 0x040005D4 RID: 1492
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_String_TOut_0;

		// Token: 0x040005D5 RID: 1493
		private static readonly IntPtr NativeMethodInfoPtr_ContainsKey_Public_Virtual_Final_New_Boolean_String_0;

		// Token: 0x040005D6 RID: 1494
		private static readonly IntPtr NativeMethodInfoPtr_get_Keys_Public_Virtual_Final_New_get_ICollection_1_String_0;

		// Token: 0x040005D7 RID: 1495
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_String_0;

		// Token: 0x040005D8 RID: 1496
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_String_byref_TOut_0;

		// Token: 0x040005D9 RID: 1497
		private static readonly IntPtr NativeMethodInfoPtr_get_Values_Public_Virtual_Final_New_get_ICollection_1_TOut_0;

		// Token: 0x040005DA RID: 1498
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_TOut_String_0;

		// Token: 0x040005DB RID: 1499
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_Virtual_Final_New_set_Void_String_TOut_0;

		// Token: 0x040005DC RID: 1500
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_KeyValuePair_2_String_TOut_0;

		// Token: 0x040005DD RID: 1501
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Virtual_Final_New_Void_0;

		// Token: 0x040005DE RID: 1502
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Virtual_Final_New_Boolean_KeyValuePair_2_String_TOut_0;

		// Token: 0x040005DF RID: 1503
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppReferenceArray_1_KeyValuePair_2_String_TOut_Int32_0;

		// Token: 0x040005E0 RID: 1504
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x040005E1 RID: 1505
		private static readonly IntPtr NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040005E2 RID: 1506
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_KeyValuePair_2_String_TOut_0;

		// Token: 0x040005E3 RID: 1507
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_TOut_0;

		// Token: 0x040005E4 RID: 1508
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x020000E1 RID: 225
		[ObfuscatedName("Parse.Common.Internal.FlexibleDictionaryWrapper`2/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique : Object
		{
			// Token: 0x06000879 RID: 2169 RVA: 0x0002D424 File Offset: 0x0002B624
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600087A RID: 2170 RVA: 0x0002D470 File Offset: 0x0002B670
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020709, XrefRangeEnd = 1020716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TOut _get_Values_b__9_0(TIn item)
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
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique.NativeMethodInfoPtr__get_Values_b__9_0_Internal_TOut_TIn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return IL2CPP.PointerToValueGeneric<TOut>(intPtr2, false, true);
				}
			}

			// Token: 0x0600087B RID: 2171 RVA: 0x0002D514 File Offset: 0x0002B714
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020716, XrefRangeEnd = 1020724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe KeyValuePair<string, TOut> _CopyTo_b__16_0(KeyValuePair<string, TIn> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pair));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique.NativeMethodInfoPtr__CopyTo_b__16_0_Internal_KeyValuePair_2_String_TOut_KeyValuePair_2_String_TIn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new KeyValuePair<string, TOut>(intPtr);
				}
			}

			// Token: 0x0600087C RID: 2172 RVA: 0x0002D57C File Offset: 0x0002B77C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique()
			{
				Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TOut>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TIn>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique>.NativeClassPtr);
				FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique>.NativeClassPtr, "<>9");
				FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique>.NativeClassPtr, "<>9__9_0");
				FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique.NativeFieldInfoPtr___9__16_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique>.NativeClassPtr, "<>9__16_0");
				FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique>.NativeClassPtr, 100664332);
				FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique.NativeMethodInfoPtr__get_Values_b__9_0_Internal_TOut_TIn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique>.NativeClassPtr, 100664333);
				FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique.NativeMethodInfoPtr__CopyTo_b__16_0_Internal_KeyValuePair_2_String_TOut_KeyValuePair_2_String_TIn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique>.NativeClassPtr, 100664334);
			}

			// Token: 0x0600087D RID: 2173 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000251 RID: 593
			// (get) Token: 0x0600087E RID: 2174 RVA: 0x0002D66C File Offset: 0x0002B86C
			// (set) Token: 0x0600087F RID: 2175 RVA: 0x0002D697 File Offset: 0x0002B897
			public unsafe static FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000252 RID: 594
			// (get) Token: 0x06000880 RID: 2176 RVA: 0x0002D6AC File Offset: 0x0002B8AC
			// (set) Token: 0x06000881 RID: 2177 RVA: 0x0002D6D7 File Offset: 0x0002B8D7
			public unsafe static Func<TIn, TOut> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TIn, TOut>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000253 RID: 595
			// (get) Token: 0x06000882 RID: 2178 RVA: 0x0002D6EC File Offset: 0x0002B8EC
			// (set) Token: 0x06000883 RID: 2179 RVA: 0x0002D717 File Offset: 0x0002B917
			public unsafe static Func<KeyValuePair<string, TIn>, KeyValuePair<string, TOut>> __9__16_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique.NativeFieldInfoPtr___9__16_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, TIn>, KeyValuePair<string, TOut>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FlexibleDictionaryWrapper<TOut, TIn>.ObjectCompilerGeneratedNPrivateSealed2TOTIFuKe2TITOFuStUnique.NativeFieldInfoPtr___9__16_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040005E5 RID: 1509
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040005E6 RID: 1510
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x040005E7 RID: 1511
			private static readonly IntPtr NativeFieldInfoPtr___9__16_0;

			// Token: 0x040005E8 RID: 1512
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040005E9 RID: 1513
			private static readonly IntPtr NativeMethodInfoPtr__get_Values_b__9_0_Internal_TOut_TIn_0;

			// Token: 0x040005EA RID: 1514
			private static readonly IntPtr NativeMethodInfoPtr__CopyTo_b__16_0_Internal_KeyValuePair_2_String_TOut_KeyValuePair_2_String_TIn_0;
		}

		// Token: 0x020000E2 RID: 226
		[ObfuscatedName("Parse.Common.Internal.FlexibleDictionaryWrapper`2/<GetEnumerator>d__22")]
		public sealed class _GetEnumerator_d__22 : Object
		{
			// Token: 0x06000884 RID: 2180 RVA: 0x0002D72C File Offset: 0x0002B92C
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetEnumerator_d__22(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000885 RID: 2181 RVA: 0x0002D78C File Offset: 0x0002B98C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000886 RID: 2182 RVA: 0x0002D7D0 File Offset: 0x0002B9D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020724, XrefRangeEnd = 1020747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000887 RID: 2183 RVA: 0x0002D820 File Offset: 0x0002BA20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020747, XrefRangeEnd = 1020750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000258 RID: 600
			// (get) Token: 0x06000888 RID: 2184 RVA: 0x0002D864 File Offset: 0x0002BA64
			public unsafe KeyValuePair<string, TOut> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,TOut>>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Collections_Generic_KeyValuePair_System_String_TOut___get_Current_Private_Virtual_Final_New_get_KeyValuePair_2_String_TOut_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new KeyValuePair<string, TOut>(intPtr);
				}
			}

			// Token: 0x06000889 RID: 2185 RVA: 0x0002D8B0 File Offset: 0x0002BAB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020750, XrefRangeEnd = 1020951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000259 RID: 601
			// (get) Token: 0x0600088A RID: 2186 RVA: 0x0002D8F4 File Offset: 0x0002BAF4
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1020951, XrefRangeEnd = 1020953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600088B RID: 2187 RVA: 0x0002D94C File Offset: 0x0002BB4C
			// Note: this type is marked as 'beforefieldinit'.
			static _GetEnumerator_d__22()
			{
				Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>>.NativeClassPtr, "<GetEnumerator>d__22"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TOut>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TIn>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22>.NativeClassPtr);
				FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22>.NativeClassPtr, "<>1__state");
				FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeFieldInfoPtr_field_Private_KeyValuePair_2_String_TOut_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22>.NativeClassPtr, "<>2__current");
				FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeFieldInfoPtr_field_Public_FlexibleDictionaryWrapper_2_TOut_TIn_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22>.NativeClassPtr, "<>4__this");
				FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22>.NativeClassPtr, "<>7__wrap1");
				FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22>.NativeClassPtr, 100664335);
				FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22>.NativeClassPtr, 100664336);
				FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22>.NativeClassPtr, 100664337);
				FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22>.NativeClassPtr, 100664338);
				FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Collections_Generic_KeyValuePair_System_String_TOut___get_Current_Private_Virtual_Final_New_get_KeyValuePair_2_String_TOut_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22>.NativeClassPtr, 100664339);
				FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22>.NativeClassPtr, 100664340);
				FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22>.NativeClassPtr, 100664341);
			}

			// Token: 0x0600088C RID: 2188 RVA: 0x00002409 File Offset: 0x00000609
			public _GetEnumerator_d__22(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000254 RID: 596
			// (get) Token: 0x0600088D RID: 2189 RVA: 0x0002DAA0 File Offset: 0x0002BCA0
			// (set) Token: 0x0600088E RID: 2190 RVA: 0x0002DAC8 File Offset: 0x0002BCC8
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000255 RID: 597
			// (get) Token: 0x0600088F RID: 2191 RVA: 0x0002DAEC File Offset: 0x0002BCEC
			// (set) Token: 0x06000890 RID: 2192 RVA: 0x0002DB1E File Offset: 0x0002BD1E
			public KeyValuePair<string, TOut> field_Private_KeyValuePair_2_String_TOut_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeFieldInfoPtr_field_Private_KeyValuePair_2_String_TOut_0);
					return new KeyValuePair<string, TOut>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<KeyValuePair<string, TOut>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeFieldInfoPtr_field_Private_KeyValuePair_2_String_TOut_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<KeyValuePair<string, TOut>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000256 RID: 598
			// (get) Token: 0x06000891 RID: 2193 RVA: 0x0002DB54 File Offset: 0x0002BD54
			// (set) Token: 0x06000892 RID: 2194 RVA: 0x0002DB88 File Offset: 0x0002BD88
			public unsafe FlexibleDictionaryWrapper<TOut, TIn> field_Public_FlexibleDictionaryWrapper_2_TOut_TIn_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeFieldInfoPtr_field_Public_FlexibleDictionaryWrapper_2_TOut_TIn_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FlexibleDictionaryWrapper<TOut, TIn>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeFieldInfoPtr_field_Public_FlexibleDictionaryWrapper_2_TOut_TIn_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000257 RID: 599
			// (get) Token: 0x06000893 RID: 2195 RVA: 0x0002DBB0 File Offset: 0x0002BDB0
			// (set) Token: 0x06000894 RID: 2196 RVA: 0x0002DBE4 File Offset: 0x0002BDE4
			public unsafe IEnumerator<KeyValuePair<string, TIn>> __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<KeyValuePair<string, TIn>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FlexibleDictionaryWrapper<TOut, TIn>._GetEnumerator_d__22.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040005EB RID: 1515
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040005EC RID: 1516
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_KeyValuePair_2_String_TOut_0;

			// Token: 0x040005ED RID: 1517
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_FlexibleDictionaryWrapper_2_TOut_TIn_0;

			// Token: 0x040005EE RID: 1518
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x040005EF RID: 1519
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040005F0 RID: 1520
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040005F1 RID: 1521
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040005F2 RID: 1522
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x040005F3 RID: 1523
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Collections_Generic_KeyValuePair_System_String_TOut___get_Current_Private_Virtual_Final_New_get_KeyValuePair_2_String_TOut_0;

			// Token: 0x040005F4 RID: 1524
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040005F5 RID: 1525
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
