using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.Specialized;
using Il2CppSystem.ComponentModel;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Collections.ObjectModel
{
	// Token: 0x0200030F RID: 783
	[Serializable]
	public class ObservableCollection<T> : Collection<T>
	{
		// Token: 0x06002CD6 RID: 11478 RVA: 0x000E11CC File Offset: 0x000DF3CC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 615500, RefRangeEnd = 615507, XrefRangeStart = 615500, XrefRangeEnd = 615500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObservableCollection()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObservableCollection<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CD7 RID: 11479 RVA: 0x000E1218 File Offset: 0x000DF418
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615507, XrefRangeEnd = 615509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObservableCollection(IEnumerable<T> collection)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObservableCollection<T>.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CD8 RID: 11480 RVA: 0x000E127C File Offset: 0x000DF47C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615509, XrefRangeEnd = 615514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<T> CreateCopy(IEnumerable<T> collection, string paramName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObservableCollection<T>.NativeMethodInfoPtr_CreateCopy_Private_Static_List_1_T_IEnumerable_1_T_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<T>>(intPtr3) : null;
		}

		// Token: 0x06002CD9 RID: 11481 RVA: 0x000E12F4 File Offset: 0x000DF4F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615514, XrefRangeEnd = 615518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_CollectionChanged(NotifyCollectionChangedEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObservableCollection<T>.NativeMethodInfoPtr_add_CollectionChanged_Public_Virtual_New_add_Void_NotifyCollectionChangedEventHandler_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CDA RID: 11482 RVA: 0x000E1358 File Offset: 0x000DF558
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615518, XrefRangeEnd = 615522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void remove_CollectionChanged(NotifyCollectionChangedEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObservableCollection<T>.NativeMethodInfoPtr_remove_CollectionChanged_Public_Virtual_New_rem_Void_NotifyCollectionChangedEventHandler_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CDB RID: 11483 RVA: 0x000E13BC File Offset: 0x000DF5BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615522, XrefRangeEnd = 615523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ClearItems()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObservableCollection<T>.NativeMethodInfoPtr_ClearItems_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CDC RID: 11484 RVA: 0x000E140C File Offset: 0x000DF60C
		[CallerCount(0)]
		public unsafe override void RemoveItem(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObservableCollection<T>.NativeMethodInfoPtr_RemoveItem_Protected_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CDD RID: 11485 RVA: 0x000E146C File Offset: 0x000DF66C
		[CallerCount(0)]
		public unsafe override void InsertItem(int index, T item)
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
			if (!typeof(T).IsValueType)
			{
				T t = item;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref item;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObservableCollection<T>.NativeMethodInfoPtr_InsertItem_Protected_Virtual_Void_Int32_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06002CDE RID: 11486 RVA: 0x000E1524 File Offset: 0x000DF724
		[CallerCount(0)]
		public unsafe override void SetItem(int index, T item)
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
			if (!typeof(T).IsValueType)
			{
				T t = item;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref item;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObservableCollection<T>.NativeMethodInfoPtr_SetItem_Protected_Virtual_Void_Int32_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06002CDF RID: 11487 RVA: 0x000E15DC File Offset: 0x000DF7DC
		[CallerCount(0)]
		public unsafe virtual void OnPropertyChanged(PropertyChangedEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObservableCollection<T>.NativeMethodInfoPtr_OnPropertyChanged_Protected_Virtual_New_Void_PropertyChangedEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CE0 RID: 11488 RVA: 0x000E1640 File Offset: 0x000DF840
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615523, XrefRangeEnd = 615524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObservableCollection<T>.NativeMethodInfoPtr_OnCollectionChanged_Protected_Virtual_New_Void_NotifyCollectionChangedEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CE1 RID: 11489 RVA: 0x000E16A4 File Offset: 0x000DF8A4
		[CallerCount(0)]
		public unsafe void CheckReentrancy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObservableCollection<T>.NativeMethodInfoPtr_CheckReentrancy_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CE2 RID: 11490 RVA: 0x000E16E8 File Offset: 0x000DF8E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615524, XrefRangeEnd = 615528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCountPropertyChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObservableCollection<T>.NativeMethodInfoPtr_OnCountPropertyChanged_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CE3 RID: 11491 RVA: 0x000E172C File Offset: 0x000DF92C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615528, XrefRangeEnd = 615532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnIndexerPropertyChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObservableCollection<T>.NativeMethodInfoPtr_OnIndexerPropertyChanged_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CE4 RID: 11492 RVA: 0x000E1770 File Offset: 0x000DF970
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615532, XrefRangeEnd = 615537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCollectionChanged(NotifyCollectionChangedAction action, Object item, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref action;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(item);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObservableCollection<T>.NativeMethodInfoPtr_OnCollectionChanged_Private_Void_NotifyCollectionChangedAction_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CE5 RID: 11493 RVA: 0x000E17F0 File Offset: 0x000DF9F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615537, XrefRangeEnd = 615542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCollectionChanged(NotifyCollectionChangedAction action, Object oldItem, Object newItem, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref action;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(oldItem);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newItem);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObservableCollection<T>.NativeMethodInfoPtr_OnCollectionChanged_Private_Void_NotifyCollectionChangedAction_Object_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CE6 RID: 11494 RVA: 0x000E1888 File Offset: 0x000DFA88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615542, XrefRangeEnd = 615546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCollectionReset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObservableCollection<T>.NativeMethodInfoPtr_OnCollectionReset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CE7 RID: 11495 RVA: 0x000E18CC File Offset: 0x000DFACC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615546, XrefRangeEnd = 615549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObservableCollection<T>.SimpleMonitor EnsureMonitorInitialized()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObservableCollection<T>.NativeMethodInfoPtr_EnsureMonitorInitialized_Private_SimpleMonitor_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObservableCollection<T>.SimpleMonitor>(intPtr3) : null;
		}

		// Token: 0x06002CE8 RID: 11496 RVA: 0x000E1924 File Offset: 0x000DFB24
		[CallerCount(0)]
		public unsafe void OnSerializing(StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObservableCollection<T>.NativeMethodInfoPtr_OnSerializing_Private_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CE9 RID: 11497 RVA: 0x000E1984 File Offset: 0x000DFB84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615549, XrefRangeEnd = 615550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeserialized(StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObservableCollection<T>.NativeMethodInfoPtr_OnDeserialized_Private_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CEA RID: 11498 RVA: 0x000E19E4 File Offset: 0x000DFBE4
		// Note: this type is marked as 'beforefieldinit'.
		static ObservableCollection()
		{
			Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.dll", "System.Collections.ObjectModel", "ObservableCollection`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr);
			ObservableCollection<T>.NativeFieldInfoPtr__monitor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, "_monitor");
			ObservableCollection<T>.NativeFieldInfoPtr__blockReentrancyCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, "_blockReentrancyCount");
			ObservableCollection<T>.NativeFieldInfoPtr_CollectionChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, "CollectionChanged");
			ObservableCollection<T>.NativeFieldInfoPtr_PropertyChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, "PropertyChanged");
			ObservableCollection<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, 100668696);
			ObservableCollection<T>.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, 100668697);
			ObservableCollection<T>.NativeMethodInfoPtr_CreateCopy_Private_Static_List_1_T_IEnumerable_1_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, 100668698);
			ObservableCollection<T>.NativeMethodInfoPtr_add_CollectionChanged_Public_Virtual_New_add_Void_NotifyCollectionChangedEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, 100668699);
			ObservableCollection<T>.NativeMethodInfoPtr_remove_CollectionChanged_Public_Virtual_New_rem_Void_NotifyCollectionChangedEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, 100668700);
			ObservableCollection<T>.NativeMethodInfoPtr_ClearItems_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, 100668701);
			ObservableCollection<T>.NativeMethodInfoPtr_RemoveItem_Protected_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, 100668702);
			ObservableCollection<T>.NativeMethodInfoPtr_InsertItem_Protected_Virtual_Void_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, 100668703);
			ObservableCollection<T>.NativeMethodInfoPtr_SetItem_Protected_Virtual_Void_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, 100668704);
			ObservableCollection<T>.NativeMethodInfoPtr_OnPropertyChanged_Protected_Virtual_New_Void_PropertyChangedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, 100668705);
			ObservableCollection<T>.NativeMethodInfoPtr_OnCollectionChanged_Protected_Virtual_New_Void_NotifyCollectionChangedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, 100668706);
			ObservableCollection<T>.NativeMethodInfoPtr_CheckReentrancy_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, 100668707);
			ObservableCollection<T>.NativeMethodInfoPtr_OnCountPropertyChanged_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, 100668708);
			ObservableCollection<T>.NativeMethodInfoPtr_OnIndexerPropertyChanged_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, 100668709);
			ObservableCollection<T>.NativeMethodInfoPtr_OnCollectionChanged_Private_Void_NotifyCollectionChangedAction_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, 100668710);
			ObservableCollection<T>.NativeMethodInfoPtr_OnCollectionChanged_Private_Void_NotifyCollectionChangedAction_Object_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, 100668711);
			ObservableCollection<T>.NativeMethodInfoPtr_OnCollectionReset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, 100668712);
			ObservableCollection<T>.NativeMethodInfoPtr_EnsureMonitorInitialized_Private_SimpleMonitor_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, 100668713);
			ObservableCollection<T>.NativeMethodInfoPtr_OnSerializing_Private_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, 100668714);
			ObservableCollection<T>.NativeMethodInfoPtr_OnDeserialized_Private_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, 100668715);
		}

		// Token: 0x06002CEB RID: 11499 RVA: 0x000E1C2F File Offset: 0x000DFE2F
		public ObservableCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x06002CEC RID: 11500 RVA: 0x000E1C38 File Offset: 0x000DFE38
		// (set) Token: 0x06002CED RID: 11501 RVA: 0x000E1C6C File Offset: 0x000DFE6C
		public unsafe ObservableCollection<T>.SimpleMonitor _monitor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObservableCollection<T>.NativeFieldInfoPtr__monitor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableCollection<T>.SimpleMonitor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObservableCollection<T>.NativeFieldInfoPtr__monitor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x06002CEE RID: 11502 RVA: 0x000E1C94 File Offset: 0x000DFE94
		// (set) Token: 0x06002CEF RID: 11503 RVA: 0x000E1CBC File Offset: 0x000DFEBC
		public unsafe int _blockReentrancyCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObservableCollection<T>.NativeFieldInfoPtr__blockReentrancyCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObservableCollection<T>.NativeFieldInfoPtr__blockReentrancyCount)) = value;
			}
		}

		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x06002CF0 RID: 11504 RVA: 0x000E1CE0 File Offset: 0x000DFEE0
		// (set) Token: 0x06002CF1 RID: 11505 RVA: 0x000E1D14 File Offset: 0x000DFF14
		public unsafe NotifyCollectionChangedEventHandler CollectionChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObservableCollection<T>.NativeFieldInfoPtr_CollectionChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NotifyCollectionChangedEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObservableCollection<T>.NativeFieldInfoPtr_CollectionChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x06002CF2 RID: 11506 RVA: 0x000E1D3C File Offset: 0x000DFF3C
		// (set) Token: 0x06002CF3 RID: 11507 RVA: 0x000E1D70 File Offset: 0x000DFF70
		public unsafe PropertyChangedEventHandler PropertyChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObservableCollection<T>.NativeFieldInfoPtr_PropertyChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyChangedEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObservableCollection<T>.NativeFieldInfoPtr_PropertyChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040022F7 RID: 8951
		private static readonly IntPtr NativeFieldInfoPtr__monitor;

		// Token: 0x040022F8 RID: 8952
		private static readonly IntPtr NativeFieldInfoPtr__blockReentrancyCount;

		// Token: 0x040022F9 RID: 8953
		private static readonly IntPtr NativeFieldInfoPtr_CollectionChanged;

		// Token: 0x040022FA RID: 8954
		private static readonly IntPtr NativeFieldInfoPtr_PropertyChanged;

		// Token: 0x040022FB RID: 8955
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040022FC RID: 8956
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_T_0;

		// Token: 0x040022FD RID: 8957
		private static readonly IntPtr NativeMethodInfoPtr_CreateCopy_Private_Static_List_1_T_IEnumerable_1_T_String_0;

		// Token: 0x040022FE RID: 8958
		private static readonly IntPtr NativeMethodInfoPtr_add_CollectionChanged_Public_Virtual_New_add_Void_NotifyCollectionChangedEventHandler_0;

		// Token: 0x040022FF RID: 8959
		private static readonly IntPtr NativeMethodInfoPtr_remove_CollectionChanged_Public_Virtual_New_rem_Void_NotifyCollectionChangedEventHandler_0;

		// Token: 0x04002300 RID: 8960
		private static readonly IntPtr NativeMethodInfoPtr_ClearItems_Protected_Virtual_Void_0;

		// Token: 0x04002301 RID: 8961
		private static readonly IntPtr NativeMethodInfoPtr_RemoveItem_Protected_Virtual_Void_Int32_0;

		// Token: 0x04002302 RID: 8962
		private static readonly IntPtr NativeMethodInfoPtr_InsertItem_Protected_Virtual_Void_Int32_T_0;

		// Token: 0x04002303 RID: 8963
		private static readonly IntPtr NativeMethodInfoPtr_SetItem_Protected_Virtual_Void_Int32_T_0;

		// Token: 0x04002304 RID: 8964
		private static readonly IntPtr NativeMethodInfoPtr_OnPropertyChanged_Protected_Virtual_New_Void_PropertyChangedEventArgs_0;

		// Token: 0x04002305 RID: 8965
		private static readonly IntPtr NativeMethodInfoPtr_OnCollectionChanged_Protected_Virtual_New_Void_NotifyCollectionChangedEventArgs_0;

		// Token: 0x04002306 RID: 8966
		private static readonly IntPtr NativeMethodInfoPtr_CheckReentrancy_Protected_Void_0;

		// Token: 0x04002307 RID: 8967
		private static readonly IntPtr NativeMethodInfoPtr_OnCountPropertyChanged_Private_Void_0;

		// Token: 0x04002308 RID: 8968
		private static readonly IntPtr NativeMethodInfoPtr_OnIndexerPropertyChanged_Private_Void_0;

		// Token: 0x04002309 RID: 8969
		private static readonly IntPtr NativeMethodInfoPtr_OnCollectionChanged_Private_Void_NotifyCollectionChangedAction_Object_Int32_0;

		// Token: 0x0400230A RID: 8970
		private static readonly IntPtr NativeMethodInfoPtr_OnCollectionChanged_Private_Void_NotifyCollectionChangedAction_Object_Object_Int32_0;

		// Token: 0x0400230B RID: 8971
		private static readonly IntPtr NativeMethodInfoPtr_OnCollectionReset_Private_Void_0;

		// Token: 0x0400230C RID: 8972
		private static readonly IntPtr NativeMethodInfoPtr_EnsureMonitorInitialized_Private_SimpleMonitor_T_0;

		// Token: 0x0400230D RID: 8973
		private static readonly IntPtr NativeMethodInfoPtr_OnSerializing_Private_Void_StreamingContext_0;

		// Token: 0x0400230E RID: 8974
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserialized_Private_Void_StreamingContext_0;

		// Token: 0x02000310 RID: 784
		[Serializable]
		public sealed class SimpleMonitor : Object
		{
			// Token: 0x06002CF4 RID: 11508 RVA: 0x000E1D98 File Offset: 0x000DFF98
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 52561, RefRangeEnd = 52573, XrefRangeStart = 52561, XrefRangeEnd = 52573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SimpleMonitor(ObservableCollection<T> collection)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObservableCollection<T>.SimpleMonitor>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObservableCollection<T>.SimpleMonitor.NativeMethodInfoPtr__ctor_Public_Void_ObservableCollection_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002CF5 RID: 11509 RVA: 0x000E1DFC File Offset: 0x000DFFFC
			[CallerCount(0)]
			public unsafe void Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObservableCollection<T>.SimpleMonitor.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002CF6 RID: 11510 RVA: 0x000E1E40 File Offset: 0x000E0040
			// Note: this type is marked as 'beforefieldinit'.
			static SimpleMonitor()
			{
				Il2CppClassPointerStore<ObservableCollection<T>.SimpleMonitor>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ObservableCollection<T>>.NativeClassPtr, "SimpleMonitor"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObservableCollection<T>.SimpleMonitor>.NativeClassPtr);
				ObservableCollection<T>.SimpleMonitor.NativeFieldInfoPtr__busyCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObservableCollection<T>.SimpleMonitor>.NativeClassPtr, "_busyCount");
				ObservableCollection<T>.SimpleMonitor.NativeFieldInfoPtr__collection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObservableCollection<T>.SimpleMonitor>.NativeClassPtr, "_collection");
				ObservableCollection<T>.SimpleMonitor.NativeMethodInfoPtr__ctor_Public_Void_ObservableCollection_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollection<T>.SimpleMonitor>.NativeClassPtr, 100668716);
				ObservableCollection<T>.SimpleMonitor.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollection<T>.SimpleMonitor>.NativeClassPtr, 100668717);
			}

			// Token: 0x06002CF7 RID: 11511 RVA: 0x0000257C File Offset: 0x0000077C
			public SimpleMonitor(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000DD3 RID: 3539
			// (get) Token: 0x06002CF8 RID: 11512 RVA: 0x000E1EF8 File Offset: 0x000E00F8
			// (set) Token: 0x06002CF9 RID: 11513 RVA: 0x000E1F20 File Offset: 0x000E0120
			public unsafe int _busyCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObservableCollection<T>.SimpleMonitor.NativeFieldInfoPtr__busyCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObservableCollection<T>.SimpleMonitor.NativeFieldInfoPtr__busyCount)) = value;
				}
			}

			// Token: 0x17000DD4 RID: 3540
			// (get) Token: 0x06002CFA RID: 11514 RVA: 0x000E1F44 File Offset: 0x000E0144
			// (set) Token: 0x06002CFB RID: 11515 RVA: 0x000E1F78 File Offset: 0x000E0178
			public unsafe ObservableCollection<T> _collection
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObservableCollection<T>.SimpleMonitor.NativeFieldInfoPtr__collection);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableCollection<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObservableCollection<T>.SimpleMonitor.NativeFieldInfoPtr__collection), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400230F RID: 8975
			private static readonly IntPtr NativeFieldInfoPtr__busyCount;

			// Token: 0x04002310 RID: 8976
			private static readonly IntPtr NativeFieldInfoPtr__collection;

			// Token: 0x04002311 RID: 8977
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ObservableCollection_1_T_0;

			// Token: 0x04002312 RID: 8978
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;
		}
	}
}
