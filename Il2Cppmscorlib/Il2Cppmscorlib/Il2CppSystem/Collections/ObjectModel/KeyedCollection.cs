using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Collections.ObjectModel
{
	// Token: 0x020006FD RID: 1789
	[Serializable]
	public class KeyedCollection<TKey, TItem> : Collection<TItem>
	{
		// Token: 0x06005800 RID: 22528 RVA: 0x001DC52C File Offset: 0x001DA72C
		[CallerCount(536)]
		[CachedScanResults(RefRangeStart = 938223, RefRangeEnd = 938759, XrefRangeStart = 938223, XrefRangeEnd = 938759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyedCollection()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyedCollection<TKey, TItem>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005801 RID: 22529 RVA: 0x001DC578 File Offset: 0x001DA778
		[CallerCount(29)]
		[CachedScanResults(RefRangeStart = 1287356, RefRangeEnd = 1287385, XrefRangeStart = 1287356, XrefRangeEnd = 1287385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyedCollection(IEqualityComparer<TKey> comparer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(comparer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyedCollection<TKey, TItem>.NativeMethodInfoPtr__ctor_Protected_Void_IEqualityComparer_1_TKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005802 RID: 22530 RVA: 0x001DC5DC File Offset: 0x001DA7DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1360041, XrefRangeEnd = 1360044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyedCollection(IEqualityComparer<TKey> comparer, int dictionaryCreationThreshold)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dictionaryCreationThreshold;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyedCollection<TKey, TItem>.NativeMethodInfoPtr__ctor_Protected_Void_IEqualityComparer_1_TKey_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001663 RID: 5731
		// (get) Token: 0x06005803 RID: 22531 RVA: 0x001DC654 File Offset: 0x001DA854
		public new unsafe List<TItem> Items
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1360044, XrefRangeEnd = 1360045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_get_Items_Private_get_List_1_TItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<TItem>>(intPtr3) : null;
			}
		}

		// Token: 0x17001664 RID: 5732
		public unsafe TItem this[TKey key]
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1360045, RefRangeEnd = 1360046, XrefRangeStart = 1360045, XrefRangeEnd = 1360045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TKey).IsValueType)
					{
						TKey tkey = key;
						intPtr = ((tkey is string) ? IL2CPP.ManagedStringToIl2Cpp(tkey as string) : IL2CPP.Il2CppObjectBaseToPtr(tkey as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref key;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_get_Item_Public_get_TItem_TKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return IL2CPP.PointerToValueGeneric<TItem>(intPtr2, false, true);
				}
			}
		}

		// Token: 0x06005805 RID: 22533 RVA: 0x001DC750 File Offset: 0x001DA950
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1360050, RefRangeEnd = 1360058, XrefRangeStart = 1360046, XrefRangeEnd = 1360050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Contains(TKey key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TKey).IsValueType)
				{
					TKey tkey = key;
					intPtr = ((tkey is string) ? IL2CPP.ManagedStringToIl2Cpp(tkey as string) : IL2CPP.Il2CppObjectBaseToPtr(tkey as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref key;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_Contains_Public_Boolean_TKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06005806 RID: 22534 RVA: 0x001DC7F8 File Offset: 0x001DA9F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1360058, XrefRangeEnd = 1360063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetValue(TKey key, out TItem item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TKey).IsValueType)
				{
					TKey tkey = key;
					intPtr = ((tkey is string) ? IL2CPP.ManagedStringToIl2Cpp(tkey as string) : IL2CPP.Il2CppObjectBaseToPtr(tkey as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref key;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			IntPtr intPtr3;
			if (!typeof(TItem).IsValueType)
			{
				intPtr2 = 0;
				intPtr3 = &intPtr2;
			}
			else
			{
				intPtr3 = ref item;
			}
			ptr3 = intPtr3;
			IntPtr intPtr5;
			IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_TryGetValue_Public_Boolean_TKey_byref_TItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr5);
			Il2CppException.RaiseExceptionIfNecessary(intPtr5);
			if (!typeof(TItem).IsValueType)
			{
				IntPtr intPtr6 = intPtr2;
				item = ((intPtr6 == 0) ? null : IL2CPP.PointerToValueGeneric<TItem>(intPtr6, false, false));
			}
			return *IL2CPP.il2cpp_object_unbox(intPtr4);
		}

		// Token: 0x17001665 RID: 5733
		// (get) Token: 0x06005807 RID: 22535 RVA: 0x001DC904 File Offset: 0x001DAB04
		public unsafe IDictionary<TKey, TItem> Dictionary
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_get_Dictionary_Protected_get_IDictionary_2_TKey_TItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<TKey, TItem>>(intPtr3) : null;
			}
		}

		// Token: 0x06005808 RID: 22536 RVA: 0x001DC95C File Offset: 0x001DAB5C
		[CallerCount(0)]
		public unsafe override void ClearItems()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_ClearItems_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005809 RID: 22537 RVA: 0x001DC9AC File Offset: 0x001DABAC
		[CallerCount(0)]
		public unsafe virtual TKey GetKeyForItem(TItem item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TItem).IsValueType)
				{
					TItem titem = item;
					intPtr = ((titem is string) ? IL2CPP.ManagedStringToIl2Cpp(titem as string) : IL2CPP.Il2CppObjectBaseToPtr(titem as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_GetKeyForItem_Protected_Abstract_Virtual_New_TKey_TItem_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<TKey>(intPtr2, false, true);
			}
		}

		// Token: 0x0600580A RID: 22538 RVA: 0x001DCA5C File Offset: 0x001DAC5C
		[CallerCount(0)]
		public unsafe override void InsertItem(int index, TItem item)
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
			if (!typeof(TItem).IsValueType)
			{
				TItem titem = item;
				intPtr = ((titem is string) ? IL2CPP.ManagedStringToIl2Cpp(titem as string) : IL2CPP.Il2CppObjectBaseToPtr(titem as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref item;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_InsertItem_Protected_Virtual_Void_Int32_TItem_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x0600580B RID: 22539 RVA: 0x001DCB14 File Offset: 0x001DAD14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1360063, XrefRangeEnd = 1360064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RemoveItem(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_RemoveItem_Protected_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600580C RID: 22540 RVA: 0x001DCB74 File Offset: 0x001DAD74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1360064, XrefRangeEnd = 1360068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetItem(int index, TItem item)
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
			if (!typeof(TItem).IsValueType)
			{
				TItem titem = item;
				intPtr = ((titem is string) ? IL2CPP.ManagedStringToIl2Cpp(titem as string) : IL2CPP.Il2CppObjectBaseToPtr(titem as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref item;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_SetItem_Protected_Virtual_Void_Int32_TItem_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x0600580D RID: 22541 RVA: 0x001DCC2C File Offset: 0x001DAE2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1360068, XrefRangeEnd = 1360070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddKey(TKey key, TItem item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TKey).IsValueType)
				{
					TKey tkey = key;
					intPtr = ((tkey is string) ? IL2CPP.ManagedStringToIl2Cpp(tkey as string) : IL2CPP.Il2CppObjectBaseToPtr(tkey as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref key;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(TItem).IsValueType)
			{
				TItem titem = item;
				intPtr2 = ((titem is string) ? IL2CPP.ManagedStringToIl2Cpp(titem as string) : IL2CPP.Il2CppObjectBaseToPtr(titem as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref item;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_AddKey_Private_Void_TKey_TItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
		}

		// Token: 0x0600580E RID: 22542 RVA: 0x001DCD1C File Offset: 0x001DAF1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1360070, XrefRangeEnd = 1360078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateDictionary()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_CreateDictionary_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600580F RID: 22543 RVA: 0x001DCD60 File Offset: 0x001DAF60
		[CallerCount(0)]
		public unsafe void RemoveKey(TKey key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TKey).IsValueType)
				{
					TKey tkey = key;
					intPtr = ((tkey is string) ? IL2CPP.ManagedStringToIl2Cpp(tkey as string) : IL2CPP.Il2CppObjectBaseToPtr(tkey as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref key;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_RemoveKey_Private_Void_TKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06005810 RID: 22544 RVA: 0x001DCDF8 File Offset: 0x001DAFF8
		// Note: this type is marked as 'beforefieldinit'.
		static KeyedCollection()
		{
			Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections.ObjectModel", "KeyedCollection`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TItem>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr);
			KeyedCollection<TKey, TItem>.NativeFieldInfoPtr_comparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr, "comparer");
			KeyedCollection<TKey, TItem>.NativeFieldInfoPtr_dict = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr, "dict");
			KeyedCollection<TKey, TItem>.NativeFieldInfoPtr_keyCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr, "keyCount");
			KeyedCollection<TKey, TItem>.NativeFieldInfoPtr_threshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr, "threshold");
			KeyedCollection<TKey, TItem>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr, 100675059);
			KeyedCollection<TKey, TItem>.NativeMethodInfoPtr__ctor_Protected_Void_IEqualityComparer_1_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr, 100675060);
			KeyedCollection<TKey, TItem>.NativeMethodInfoPtr__ctor_Protected_Void_IEqualityComparer_1_TKey_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr, 100675061);
			KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_get_Items_Private_get_List_1_TItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr, 100675062);
			KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_get_Item_Public_get_TItem_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr, 100675063);
			KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_Contains_Public_Boolean_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr, 100675064);
			KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_TryGetValue_Public_Boolean_TKey_byref_TItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr, 100675065);
			KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_get_Dictionary_Protected_get_IDictionary_2_TKey_TItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr, 100675066);
			KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_ClearItems_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr, 100675067);
			KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_GetKeyForItem_Protected_Abstract_Virtual_New_TKey_TItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr, 100675068);
			KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_InsertItem_Protected_Virtual_Void_Int32_TItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr, 100675069);
			KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_RemoveItem_Protected_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr, 100675070);
			KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_SetItem_Protected_Virtual_Void_Int32_TItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr, 100675071);
			KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_AddKey_Private_Void_TKey_TItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr, 100675072);
			KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_CreateDictionary_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr, 100675073);
			KeyedCollection<TKey, TItem>.NativeMethodInfoPtr_RemoveKey_Private_Void_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedCollection<TKey, TItem>>.NativeClassPtr, 100675074);
		}

		// Token: 0x06005811 RID: 22545 RVA: 0x001DD005 File Offset: 0x001DB205
		public KeyedCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700165F RID: 5727
		// (get) Token: 0x06005812 RID: 22546 RVA: 0x001DD010 File Offset: 0x001DB210
		// (set) Token: 0x06005813 RID: 22547 RVA: 0x001DD044 File Offset: 0x001DB244
		public unsafe IEqualityComparer<TKey> comparer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyedCollection<TKey, TItem>.NativeFieldInfoPtr_comparer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEqualityComparer<TKey>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyedCollection<TKey, TItem>.NativeFieldInfoPtr_comparer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001660 RID: 5728
		// (get) Token: 0x06005814 RID: 22548 RVA: 0x001DD06C File Offset: 0x001DB26C
		// (set) Token: 0x06005815 RID: 22549 RVA: 0x001DD0A0 File Offset: 0x001DB2A0
		public unsafe Dictionary<TKey, TItem> dict
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyedCollection<TKey, TItem>.NativeFieldInfoPtr_dict);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<TKey, TItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyedCollection<TKey, TItem>.NativeFieldInfoPtr_dict), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001661 RID: 5729
		// (get) Token: 0x06005816 RID: 22550 RVA: 0x001DD0C8 File Offset: 0x001DB2C8
		// (set) Token: 0x06005817 RID: 22551 RVA: 0x001DD0F0 File Offset: 0x001DB2F0
		public unsafe int keyCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyedCollection<TKey, TItem>.NativeFieldInfoPtr_keyCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyedCollection<TKey, TItem>.NativeFieldInfoPtr_keyCount)) = value;
			}
		}

		// Token: 0x17001662 RID: 5730
		// (get) Token: 0x06005818 RID: 22552 RVA: 0x001DD114 File Offset: 0x001DB314
		// (set) Token: 0x06005819 RID: 22553 RVA: 0x001DD13C File Offset: 0x001DB33C
		public unsafe int threshold
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyedCollection<TKey, TItem>.NativeFieldInfoPtr_threshold);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyedCollection<TKey, TItem>.NativeFieldInfoPtr_threshold)) = value;
			}
		}

		// Token: 0x04004A04 RID: 18948
		private static readonly IntPtr NativeFieldInfoPtr_comparer;

		// Token: 0x04004A05 RID: 18949
		private static readonly IntPtr NativeFieldInfoPtr_dict;

		// Token: 0x04004A06 RID: 18950
		private static readonly IntPtr NativeFieldInfoPtr_keyCount;

		// Token: 0x04004A07 RID: 18951
		private static readonly IntPtr NativeFieldInfoPtr_threshold;

		// Token: 0x04004A08 RID: 18952
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04004A09 RID: 18953
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_IEqualityComparer_1_TKey_0;

		// Token: 0x04004A0A RID: 18954
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_IEqualityComparer_1_TKey_Int32_0;

		// Token: 0x04004A0B RID: 18955
		private static readonly IntPtr NativeMethodInfoPtr_get_Items_Private_get_List_1_TItem_0;

		// Token: 0x04004A0C RID: 18956
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_TItem_TKey_0;

		// Token: 0x04004A0D RID: 18957
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Boolean_TKey_0;

		// Token: 0x04004A0E RID: 18958
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Boolean_TKey_byref_TItem_0;

		// Token: 0x04004A0F RID: 18959
		private static readonly IntPtr NativeMethodInfoPtr_get_Dictionary_Protected_get_IDictionary_2_TKey_TItem_0;

		// Token: 0x04004A10 RID: 18960
		private static readonly IntPtr NativeMethodInfoPtr_ClearItems_Protected_Virtual_Void_0;

		// Token: 0x04004A11 RID: 18961
		private static readonly IntPtr NativeMethodInfoPtr_GetKeyForItem_Protected_Abstract_Virtual_New_TKey_TItem_0;

		// Token: 0x04004A12 RID: 18962
		private static readonly IntPtr NativeMethodInfoPtr_InsertItem_Protected_Virtual_Void_Int32_TItem_0;

		// Token: 0x04004A13 RID: 18963
		private static readonly IntPtr NativeMethodInfoPtr_RemoveItem_Protected_Virtual_Void_Int32_0;

		// Token: 0x04004A14 RID: 18964
		private static readonly IntPtr NativeMethodInfoPtr_SetItem_Protected_Virtual_Void_Int32_TItem_0;

		// Token: 0x04004A15 RID: 18965
		private static readonly IntPtr NativeMethodInfoPtr_AddKey_Private_Void_TKey_TItem_0;

		// Token: 0x04004A16 RID: 18966
		private static readonly IntPtr NativeMethodInfoPtr_CreateDictionary_Private_Void_0;

		// Token: 0x04004A17 RID: 18967
		private static readonly IntPtr NativeMethodInfoPtr_RemoveKey_Private_Void_TKey_0;
	}
}
