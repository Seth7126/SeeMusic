using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.ComponentModel;

namespace Il2CppSystem.Data
{
	// Token: 0x02000031 RID: 49
	public class DataRelationCollection : InternalDataCollectionBase
	{
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x00018D78 File Offset: 0x00016F78
		public unsafe int ObjectID
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.NativeMethodInfoPtr_get_ObjectID_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000D8 RID: 216
		public unsafe virtual DataRelation this[int index]
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataRelationCollection.NativeMethodInfoPtr_get_Item_Public_Abstract_Virtual_New_get_DataRelation_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRelation>(intPtr3) : null;
				}
			}
		}

		// Token: 0x170000D9 RID: 217
		public unsafe virtual DataRelation this[string name]
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataRelationCollection.NativeMethodInfoPtr_get_Item_Public_Abstract_Virtual_New_get_DataRelation_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRelation>(intPtr3) : null;
				}
			}
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00018EB4 File Offset: 0x000170B4
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 684224, RefRangeEnd = 684235, XrefRangeStart = 684190, XrefRangeEnd = 684224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(DataRelation relation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(relation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.NativeMethodInfoPtr_Add_Public_Void_DataRelation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00018F10 File Offset: 0x00017110
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 684250, RefRangeEnd = 684251, XrefRangeStart = 684235, XrefRangeEnd = 684250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddCore(DataRelation relation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(relation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataRelationCollection.NativeMethodInfoPtr_AddCore_Protected_Virtual_New_Void_DataRelation_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00018F74 File Offset: 0x00017174
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 684269, RefRangeEnd = 684271, XrefRangeStart = 684251, XrefRangeEnd = 684269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_CollectionChanged(CollectionChangeEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.NativeMethodInfoPtr_add_CollectionChanged_Public_add_Void_CollectionChangeEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00018FD0 File Offset: 0x000171D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 684289, RefRangeEnd = 684291, XrefRangeStart = 684271, XrefRangeEnd = 684289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_CollectionChanged(CollectionChangeEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.NativeMethodInfoPtr_remove_CollectionChanged_Public_rem_Void_CollectionChangeEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x0001902C File Offset: 0x0001722C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 684291, XrefRangeEnd = 684292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string AssignName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.NativeMethodInfoPtr_AssignName_Internal_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00019078 File Offset: 0x00017278
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 684320, RefRangeEnd = 684321, XrefRangeStart = 684292, XrefRangeEnd = 684320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataRelationCollection.NativeMethodInfoPtr_Clear_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x000190C8 File Offset: 0x000172C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 684321, XrefRangeEnd = 684322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Contains(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataRelationCollection.NativeMethodInfoPtr_Contains_Public_Virtual_New_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0001913C File Offset: 0x0001733C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 684325, RefRangeEnd = 684330, XrefRangeStart = 684322, XrefRangeEnd = 684325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int InternalIndexOf(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.NativeMethodInfoPtr_InternalIndexOf_Internal_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003CB RID: 971 RVA: 0x000191A4 File Offset: 0x000173A4
		[CallerCount(0)]
		public unsafe virtual DataSet GetDataSet()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataRelationCollection.NativeMethodInfoPtr_GetDataSet_Protected_Abstract_Virtual_New_DataSet_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataSet>(intPtr3) : null;
		}

		// Token: 0x060003CC RID: 972 RVA: 0x00019208 File Offset: 0x00017408
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 684334, RefRangeEnd = 684339, XrefRangeStart = 684330, XrefRangeEnd = 684334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string MakeName(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.NativeMethodInfoPtr_MakeName_Private_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00019268 File Offset: 0x00017468
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 684339, XrefRangeEnd = 684348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnCollectionChanged(CollectionChangeEventArgs ccevent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ccevent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataRelationCollection.NativeMethodInfoPtr_OnCollectionChanged_Protected_Virtual_New_Void_CollectionChangeEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003CE RID: 974 RVA: 0x000192CC File Offset: 0x000174CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 684348, XrefRangeEnd = 684357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnCollectionChanging(CollectionChangeEventArgs ccevent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ccevent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataRelationCollection.NativeMethodInfoPtr_OnCollectionChanging_Protected_Virtual_New_Void_CollectionChangeEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00019330 File Offset: 0x00017530
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 684369, RefRangeEnd = 684370, XrefRangeStart = 684357, XrefRangeEnd = 684369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterName(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.NativeMethodInfoPtr_RegisterName_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0001938C File Offset: 0x0001758C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 684391, RefRangeEnd = 684395, XrefRangeStart = 684370, XrefRangeEnd = 684391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove(DataRelation relation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(relation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.NativeMethodInfoPtr_Remove_Public_Void_DataRelation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x000193E8 File Offset: 0x000175E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 684401, RefRangeEnd = 684403, XrefRangeStart = 684395, XrefRangeEnd = 684401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveAt(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.NativeMethodInfoPtr_RemoveAt_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0001943C File Offset: 0x0001763C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 684415, RefRangeEnd = 684416, XrefRangeStart = 684403, XrefRangeEnd = 684415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RemoveCore(DataRelation relation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(relation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataRelationCollection.NativeMethodInfoPtr_RemoveCore_Protected_Virtual_New_Void_DataRelation_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x000194A0 File Offset: 0x000176A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 684428, RefRangeEnd = 684429, XrefRangeStart = 684416, XrefRangeEnd = 684428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterName(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.NativeMethodInfoPtr_UnregisterName_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x000194FC File Offset: 0x000176FC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 684436, RefRangeEnd = 684439, XrefRangeStart = 684429, XrefRangeEnd = 684436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRelationCollection()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00019548 File Offset: 0x00017748
		// Note: this type is marked as 'beforefieldinit'.
		static DataRelationCollection()
		{
			Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataRelationCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr);
			DataRelationCollection.NativeFieldInfoPtr__inTransition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, "_inTransition");
			DataRelationCollection.NativeFieldInfoPtr__defaultNameIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, "_defaultNameIndex");
			DataRelationCollection.NativeFieldInfoPtr__onCollectionChangedDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, "_onCollectionChangedDelegate");
			DataRelationCollection.NativeFieldInfoPtr__onCollectionChangingDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, "_onCollectionChangingDelegate");
			DataRelationCollection.NativeFieldInfoPtr_s_objectTypeCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, "s_objectTypeCount");
			DataRelationCollection.NativeFieldInfoPtr__objectID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, "_objectID");
			DataRelationCollection.NativeMethodInfoPtr_get_ObjectID_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, 100663967);
			DataRelationCollection.NativeMethodInfoPtr_get_Item_Public_Abstract_Virtual_New_get_DataRelation_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, 100663968);
			DataRelationCollection.NativeMethodInfoPtr_get_Item_Public_Abstract_Virtual_New_get_DataRelation_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, 100663969);
			DataRelationCollection.NativeMethodInfoPtr_Add_Public_Void_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, 100663970);
			DataRelationCollection.NativeMethodInfoPtr_AddCore_Protected_Virtual_New_Void_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, 100663971);
			DataRelationCollection.NativeMethodInfoPtr_add_CollectionChanged_Public_add_Void_CollectionChangeEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, 100663972);
			DataRelationCollection.NativeMethodInfoPtr_remove_CollectionChanged_Public_rem_Void_CollectionChangeEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, 100663973);
			DataRelationCollection.NativeMethodInfoPtr_AssignName_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, 100663974);
			DataRelationCollection.NativeMethodInfoPtr_Clear_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, 100663975);
			DataRelationCollection.NativeMethodInfoPtr_Contains_Public_Virtual_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, 100663976);
			DataRelationCollection.NativeMethodInfoPtr_InternalIndexOf_Internal_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, 100663977);
			DataRelationCollection.NativeMethodInfoPtr_GetDataSet_Protected_Abstract_Virtual_New_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, 100663978);
			DataRelationCollection.NativeMethodInfoPtr_MakeName_Private_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, 100663979);
			DataRelationCollection.NativeMethodInfoPtr_OnCollectionChanged_Protected_Virtual_New_Void_CollectionChangeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, 100663980);
			DataRelationCollection.NativeMethodInfoPtr_OnCollectionChanging_Protected_Virtual_New_Void_CollectionChangeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, 100663981);
			DataRelationCollection.NativeMethodInfoPtr_RegisterName_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, 100663982);
			DataRelationCollection.NativeMethodInfoPtr_Remove_Public_Void_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, 100663983);
			DataRelationCollection.NativeMethodInfoPtr_RemoveAt_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, 100663984);
			DataRelationCollection.NativeMethodInfoPtr_RemoveCore_Protected_Virtual_New_Void_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, 100663985);
			DataRelationCollection.NativeMethodInfoPtr_UnregisterName_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, 100663986);
			DataRelationCollection.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, 100663987);
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00005F8C File Offset: 0x0000418C
		public DataRelationCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x00019794 File Offset: 0x00017994
		// (set) Token: 0x060003D8 RID: 984 RVA: 0x000197C8 File Offset: 0x000179C8
		public unsafe DataRelation _inTransition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.NativeFieldInfoPtr__inTransition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataRelation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.NativeFieldInfoPtr__inTransition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x000197F0 File Offset: 0x000179F0
		// (set) Token: 0x060003DA RID: 986 RVA: 0x00019818 File Offset: 0x00017A18
		public unsafe int _defaultNameIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.NativeFieldInfoPtr__defaultNameIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.NativeFieldInfoPtr__defaultNameIndex)) = value;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060003DB RID: 987 RVA: 0x0001983C File Offset: 0x00017A3C
		// (set) Token: 0x060003DC RID: 988 RVA: 0x00019870 File Offset: 0x00017A70
		public unsafe CollectionChangeEventHandler _onCollectionChangedDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.NativeFieldInfoPtr__onCollectionChangedDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CollectionChangeEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.NativeFieldInfoPtr__onCollectionChangedDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060003DD RID: 989 RVA: 0x00019898 File Offset: 0x00017A98
		// (set) Token: 0x060003DE RID: 990 RVA: 0x000198CC File Offset: 0x00017ACC
		public unsafe CollectionChangeEventHandler _onCollectionChangingDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.NativeFieldInfoPtr__onCollectionChangingDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CollectionChangeEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.NativeFieldInfoPtr__onCollectionChangingDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060003DF RID: 991 RVA: 0x000198F4 File Offset: 0x00017AF4
		// (set) Token: 0x060003E0 RID: 992 RVA: 0x00019912 File Offset: 0x00017B12
		public unsafe static int s_objectTypeCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DataRelationCollection.NativeFieldInfoPtr_s_objectTypeCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DataRelationCollection.NativeFieldInfoPtr_s_objectTypeCount, (void*)(&value));
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x00019924 File Offset: 0x00017B24
		// (set) Token: 0x060003E2 RID: 994 RVA: 0x0001994C File Offset: 0x00017B4C
		public unsafe int _objectID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.NativeFieldInfoPtr__objectID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.NativeFieldInfoPtr__objectID)) = value;
			}
		}

		// Token: 0x0400031C RID: 796
		private static readonly IntPtr NativeFieldInfoPtr__inTransition;

		// Token: 0x0400031D RID: 797
		private static readonly IntPtr NativeFieldInfoPtr__defaultNameIndex;

		// Token: 0x0400031E RID: 798
		private static readonly IntPtr NativeFieldInfoPtr__onCollectionChangedDelegate;

		// Token: 0x0400031F RID: 799
		private static readonly IntPtr NativeFieldInfoPtr__onCollectionChangingDelegate;

		// Token: 0x04000320 RID: 800
		private static readonly IntPtr NativeFieldInfoPtr_s_objectTypeCount;

		// Token: 0x04000321 RID: 801
		private static readonly IntPtr NativeFieldInfoPtr__objectID;

		// Token: 0x04000322 RID: 802
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectID_Internal_get_Int32_0;

		// Token: 0x04000323 RID: 803
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Abstract_Virtual_New_get_DataRelation_Int32_0;

		// Token: 0x04000324 RID: 804
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Abstract_Virtual_New_get_DataRelation_String_0;

		// Token: 0x04000325 RID: 805
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_DataRelation_0;

		// Token: 0x04000326 RID: 806
		private static readonly IntPtr NativeMethodInfoPtr_AddCore_Protected_Virtual_New_Void_DataRelation_0;

		// Token: 0x04000327 RID: 807
		private static readonly IntPtr NativeMethodInfoPtr_add_CollectionChanged_Public_add_Void_CollectionChangeEventHandler_0;

		// Token: 0x04000328 RID: 808
		private static readonly IntPtr NativeMethodInfoPtr_remove_CollectionChanged_Public_rem_Void_CollectionChangeEventHandler_0;

		// Token: 0x04000329 RID: 809
		private static readonly IntPtr NativeMethodInfoPtr_AssignName_Internal_String_0;

		// Token: 0x0400032A RID: 810
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Virtual_New_Void_0;

		// Token: 0x0400032B RID: 811
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Virtual_New_Boolean_String_0;

		// Token: 0x0400032C RID: 812
		private static readonly IntPtr NativeMethodInfoPtr_InternalIndexOf_Internal_Int32_String_0;

		// Token: 0x0400032D RID: 813
		private static readonly IntPtr NativeMethodInfoPtr_GetDataSet_Protected_Abstract_Virtual_New_DataSet_0;

		// Token: 0x0400032E RID: 814
		private static readonly IntPtr NativeMethodInfoPtr_MakeName_Private_String_Int32_0;

		// Token: 0x0400032F RID: 815
		private static readonly IntPtr NativeMethodInfoPtr_OnCollectionChanged_Protected_Virtual_New_Void_CollectionChangeEventArgs_0;

		// Token: 0x04000330 RID: 816
		private static readonly IntPtr NativeMethodInfoPtr_OnCollectionChanging_Protected_Virtual_New_Void_CollectionChangeEventArgs_0;

		// Token: 0x04000331 RID: 817
		private static readonly IntPtr NativeMethodInfoPtr_RegisterName_Internal_Void_String_0;

		// Token: 0x04000332 RID: 818
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Void_DataRelation_0;

		// Token: 0x04000333 RID: 819
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAt_Public_Void_Int32_0;

		// Token: 0x04000334 RID: 820
		private static readonly IntPtr NativeMethodInfoPtr_RemoveCore_Protected_Virtual_New_Void_DataRelation_0;

		// Token: 0x04000335 RID: 821
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterName_Internal_Void_String_0;

		// Token: 0x04000336 RID: 822
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x02000032 RID: 50
		public sealed class DataTableRelationCollection : DataRelationCollection
		{
			// Token: 0x060003E3 RID: 995 RVA: 0x00019970 File Offset: 0x00017B70
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 684074, RefRangeEnd = 684079, XrefRangeStart = 684063, XrefRangeEnd = 684074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DataTableRelationCollection(DataTable table, bool fParentCollection)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataRelationCollection.DataTableRelationCollection>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fParentCollection;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000DE RID: 222
			// (get) Token: 0x060003E4 RID: 996 RVA: 0x000199E8 File Offset: 0x00017BE8
			public unsafe override ArrayList List
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr_get_List_Protected_Virtual_get_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
				}
			}

			// Token: 0x060003E5 RID: 997 RVA: 0x00019A40 File Offset: 0x00017C40
			[CallerCount(0)]
			public unsafe void EnsureDataSet()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr_EnsureDataSet_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003E6 RID: 998 RVA: 0x00019A84 File Offset: 0x00017C84
			[CallerCount(0)]
			public unsafe override DataSet GetDataSet()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr_GetDataSet_Protected_Virtual_DataSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataSet>(intPtr3) : null;
			}

			// Token: 0x170000DF RID: 223
			public unsafe override DataRelation this[int index]
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 684079, XrefRangeEnd = 684081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr_get_Item_Public_Virtual_get_DataRelation_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRelation>(intPtr3) : null;
					}
				}
			}

			// Token: 0x170000E0 RID: 224
			public unsafe override DataRelation this[string name]
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 684081, XrefRangeEnd = 684083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr_get_Item_Public_Virtual_get_DataRelation_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRelation>(intPtr3) : null;
					}
				}
			}

			// Token: 0x060003E9 RID: 1001 RVA: 0x00019BB4 File Offset: 0x00017DB4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 684087, RefRangeEnd = 684089, XrefRangeStart = 684083, XrefRangeEnd = 684087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void add_RelationPropertyChanged(CollectionChangeEventHandler value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr_add_RelationPropertyChanged_Internal_add_Void_CollectionChangeEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060003EA RID: 1002 RVA: 0x00019C10 File Offset: 0x00017E10
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 684093, RefRangeEnd = 684095, XrefRangeStart = 684089, XrefRangeEnd = 684093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void remove_RelationPropertyChanged(CollectionChangeEventHandler value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr_remove_RelationPropertyChanged_Internal_rem_Void_CollectionChangeEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060003EB RID: 1003 RVA: 0x00019C6C File Offset: 0x00017E6C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 684095, XrefRangeEnd = 684096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void AddCache(DataRelation relation)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(relation);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr_AddCache_Private_Void_DataRelation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060003EC RID: 1004 RVA: 0x00019CC8 File Offset: 0x00017EC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 684096, XrefRangeEnd = 684099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void AddCore(DataRelation relation)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(relation);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr_AddCore_Protected_Virtual_Void_DataRelation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060003ED RID: 1005 RVA: 0x00019D24 File Offset: 0x00017F24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 684099, XrefRangeEnd = 684101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void RemoveCache(DataRelation relation)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(relation);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr_RemoveCache_Private_Void_DataRelation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060003EE RID: 1006 RVA: 0x00019D80 File Offset: 0x00017F80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 684101, XrefRangeEnd = 684105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void RemoveCore(DataRelation relation)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(relation);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr_RemoveCore_Protected_Virtual_Void_DataRelation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060003EF RID: 1007 RVA: 0x00019DDC File Offset: 0x00017FDC
			// Note: this type is marked as 'beforefieldinit'.
			static DataTableRelationCollection()
			{
				Il2CppClassPointerStore<DataRelationCollection.DataTableRelationCollection>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, "DataTableRelationCollection");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataRelationCollection.DataTableRelationCollection>.NativeClassPtr);
				DataRelationCollection.DataTableRelationCollection.NativeFieldInfoPtr__table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelationCollection.DataTableRelationCollection>.NativeClassPtr, "_table");
				DataRelationCollection.DataTableRelationCollection.NativeFieldInfoPtr__relations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelationCollection.DataTableRelationCollection>.NativeClassPtr, "_relations");
				DataRelationCollection.DataTableRelationCollection.NativeFieldInfoPtr__fParentCollection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelationCollection.DataTableRelationCollection>.NativeClassPtr, "_fParentCollection");
				DataRelationCollection.DataTableRelationCollection.NativeFieldInfoPtr_RelationPropertyChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelationCollection.DataTableRelationCollection>.NativeClassPtr, "RelationPropertyChanged");
				DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection.DataTableRelationCollection>.NativeClassPtr, 100663988);
				DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr_get_List_Protected_Virtual_get_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection.DataTableRelationCollection>.NativeClassPtr, 100663989);
				DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr_EnsureDataSet_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection.DataTableRelationCollection>.NativeClassPtr, 100663990);
				DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr_GetDataSet_Protected_Virtual_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection.DataTableRelationCollection>.NativeClassPtr, 100663991);
				DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr_get_Item_Public_Virtual_get_DataRelation_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection.DataTableRelationCollection>.NativeClassPtr, 100663992);
				DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr_get_Item_Public_Virtual_get_DataRelation_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection.DataTableRelationCollection>.NativeClassPtr, 100663993);
				DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr_add_RelationPropertyChanged_Internal_add_Void_CollectionChangeEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection.DataTableRelationCollection>.NativeClassPtr, 100663994);
				DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr_remove_RelationPropertyChanged_Internal_rem_Void_CollectionChangeEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection.DataTableRelationCollection>.NativeClassPtr, 100663995);
				DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr_AddCache_Private_Void_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection.DataTableRelationCollection>.NativeClassPtr, 100663996);
				DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr_AddCore_Protected_Virtual_Void_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection.DataTableRelationCollection>.NativeClassPtr, 100663997);
				DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr_RemoveCache_Private_Void_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection.DataTableRelationCollection>.NativeClassPtr, 100663998);
				DataRelationCollection.DataTableRelationCollection.NativeMethodInfoPtr_RemoveCore_Protected_Virtual_Void_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection.DataTableRelationCollection>.NativeClassPtr, 100663999);
			}

			// Token: 0x060003F0 RID: 1008 RVA: 0x00019F47 File Offset: 0x00018147
			public DataTableRelationCollection(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000DA RID: 218
			// (get) Token: 0x060003F1 RID: 1009 RVA: 0x00019F50 File Offset: 0x00018150
			// (set) Token: 0x060003F2 RID: 1010 RVA: 0x00019F84 File Offset: 0x00018184
			public unsafe DataTable _table
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.DataTableRelationCollection.NativeFieldInfoPtr__table);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.DataTableRelationCollection.NativeFieldInfoPtr__table), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000DB RID: 219
			// (get) Token: 0x060003F3 RID: 1011 RVA: 0x00019FAC File Offset: 0x000181AC
			// (set) Token: 0x060003F4 RID: 1012 RVA: 0x00019FE0 File Offset: 0x000181E0
			public unsafe ArrayList _relations
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.DataTableRelationCollection.NativeFieldInfoPtr__relations);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.DataTableRelationCollection.NativeFieldInfoPtr__relations), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000DC RID: 220
			// (get) Token: 0x060003F5 RID: 1013 RVA: 0x0001A008 File Offset: 0x00018208
			// (set) Token: 0x060003F6 RID: 1014 RVA: 0x0001A030 File Offset: 0x00018230
			public unsafe bool _fParentCollection
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.DataTableRelationCollection.NativeFieldInfoPtr__fParentCollection);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.DataTableRelationCollection.NativeFieldInfoPtr__fParentCollection)) = value;
				}
			}

			// Token: 0x170000DD RID: 221
			// (get) Token: 0x060003F7 RID: 1015 RVA: 0x0001A054 File Offset: 0x00018254
			// (set) Token: 0x060003F8 RID: 1016 RVA: 0x0001A088 File Offset: 0x00018288
			public unsafe CollectionChangeEventHandler RelationPropertyChanged
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.DataTableRelationCollection.NativeFieldInfoPtr_RelationPropertyChanged);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CollectionChangeEventHandler>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.DataTableRelationCollection.NativeFieldInfoPtr_RelationPropertyChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000337 RID: 823
			private static readonly IntPtr NativeFieldInfoPtr__table;

			// Token: 0x04000338 RID: 824
			private static readonly IntPtr NativeFieldInfoPtr__relations;

			// Token: 0x04000339 RID: 825
			private static readonly IntPtr NativeFieldInfoPtr__fParentCollection;

			// Token: 0x0400033A RID: 826
			private static readonly IntPtr NativeFieldInfoPtr_RelationPropertyChanged;

			// Token: 0x0400033B RID: 827
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Boolean_0;

			// Token: 0x0400033C RID: 828
			private static readonly IntPtr NativeMethodInfoPtr_get_List_Protected_Virtual_get_ArrayList_0;

			// Token: 0x0400033D RID: 829
			private static readonly IntPtr NativeMethodInfoPtr_EnsureDataSet_Private_Void_0;

			// Token: 0x0400033E RID: 830
			private static readonly IntPtr NativeMethodInfoPtr_GetDataSet_Protected_Virtual_DataSet_0;

			// Token: 0x0400033F RID: 831
			private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Virtual_get_DataRelation_Int32_0;

			// Token: 0x04000340 RID: 832
			private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Virtual_get_DataRelation_String_0;

			// Token: 0x04000341 RID: 833
			private static readonly IntPtr NativeMethodInfoPtr_add_RelationPropertyChanged_Internal_add_Void_CollectionChangeEventHandler_0;

			// Token: 0x04000342 RID: 834
			private static readonly IntPtr NativeMethodInfoPtr_remove_RelationPropertyChanged_Internal_rem_Void_CollectionChangeEventHandler_0;

			// Token: 0x04000343 RID: 835
			private static readonly IntPtr NativeMethodInfoPtr_AddCache_Private_Void_DataRelation_0;

			// Token: 0x04000344 RID: 836
			private static readonly IntPtr NativeMethodInfoPtr_AddCore_Protected_Virtual_Void_DataRelation_0;

			// Token: 0x04000345 RID: 837
			private static readonly IntPtr NativeMethodInfoPtr_RemoveCache_Private_Void_DataRelation_0;

			// Token: 0x04000346 RID: 838
			private static readonly IntPtr NativeMethodInfoPtr_RemoveCore_Protected_Virtual_Void_DataRelation_0;
		}

		// Token: 0x02000033 RID: 51
		public sealed class DataSetRelationCollection : DataRelationCollection
		{
			// Token: 0x060003F9 RID: 1017 RVA: 0x0001A0B0 File Offset: 0x000182B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 684105, XrefRangeEnd = 684116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DataSetRelationCollection(DataSet dataSet)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataRelationCollection.DataSetRelationCollection>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataSet);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.DataSetRelationCollection.NativeMethodInfoPtr__ctor_Internal_Void_DataSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x170000E4 RID: 228
			// (get) Token: 0x060003FA RID: 1018 RVA: 0x0001A114 File Offset: 0x00018314
			public unsafe override ArrayList List
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.DataSetRelationCollection.NativeMethodInfoPtr_get_List_Protected_Virtual_get_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
				}
			}

			// Token: 0x060003FB RID: 1019 RVA: 0x0001A16C File Offset: 0x0001836C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 684116, XrefRangeEnd = 684118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Clear()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.DataSetRelationCollection.NativeMethodInfoPtr_Clear_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003FC RID: 1020 RVA: 0x0001A1B0 File Offset: 0x000183B0
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override DataSet GetDataSet()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.DataSetRelationCollection.NativeMethodInfoPtr_GetDataSet_Protected_Virtual_DataSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataSet>(intPtr3) : null;
			}

			// Token: 0x170000E5 RID: 229
			public unsafe override DataRelation this[int index]
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 684118, XrefRangeEnd = 684120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.DataSetRelationCollection.NativeMethodInfoPtr_get_Item_Public_Virtual_get_DataRelation_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRelation>(intPtr3) : null;
					}
				}
			}

			// Token: 0x170000E6 RID: 230
			public unsafe override DataRelation this[string name]
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 684120, XrefRangeEnd = 684122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.DataSetRelationCollection.NativeMethodInfoPtr_get_Item_Public_Virtual_get_DataRelation_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRelation>(intPtr3) : null;
					}
				}
			}

			// Token: 0x060003FF RID: 1023 RVA: 0x0001A2E0 File Offset: 0x000184E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 684122, XrefRangeEnd = 684172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void AddCore(DataRelation relation)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(relation);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.DataSetRelationCollection.NativeMethodInfoPtr_AddCore_Protected_Virtual_Void_DataRelation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000400 RID: 1024 RVA: 0x0001A33C File Offset: 0x0001853C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 684172, XrefRangeEnd = 684190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void RemoveCore(DataRelation relation)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(relation);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelationCollection.DataSetRelationCollection.NativeMethodInfoPtr_RemoveCore_Protected_Virtual_Void_DataRelation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000401 RID: 1025 RVA: 0x0001A398 File Offset: 0x00018598
			// Note: this type is marked as 'beforefieldinit'.
			static DataSetRelationCollection()
			{
				Il2CppClassPointerStore<DataRelationCollection.DataSetRelationCollection>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DataRelationCollection>.NativeClassPtr, "DataSetRelationCollection");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataRelationCollection.DataSetRelationCollection>.NativeClassPtr);
				DataRelationCollection.DataSetRelationCollection.NativeFieldInfoPtr__dataSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelationCollection.DataSetRelationCollection>.NativeClassPtr, "_dataSet");
				DataRelationCollection.DataSetRelationCollection.NativeFieldInfoPtr__relations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelationCollection.DataSetRelationCollection>.NativeClassPtr, "_relations");
				DataRelationCollection.DataSetRelationCollection.NativeFieldInfoPtr__delayLoadingRelations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelationCollection.DataSetRelationCollection>.NativeClassPtr, "_delayLoadingRelations");
				DataRelationCollection.DataSetRelationCollection.NativeMethodInfoPtr__ctor_Internal_Void_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection.DataSetRelationCollection>.NativeClassPtr, 100664000);
				DataRelationCollection.DataSetRelationCollection.NativeMethodInfoPtr_get_List_Protected_Virtual_get_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection.DataSetRelationCollection>.NativeClassPtr, 100664001);
				DataRelationCollection.DataSetRelationCollection.NativeMethodInfoPtr_Clear_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection.DataSetRelationCollection>.NativeClassPtr, 100664002);
				DataRelationCollection.DataSetRelationCollection.NativeMethodInfoPtr_GetDataSet_Protected_Virtual_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection.DataSetRelationCollection>.NativeClassPtr, 100664003);
				DataRelationCollection.DataSetRelationCollection.NativeMethodInfoPtr_get_Item_Public_Virtual_get_DataRelation_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection.DataSetRelationCollection>.NativeClassPtr, 100664004);
				DataRelationCollection.DataSetRelationCollection.NativeMethodInfoPtr_get_Item_Public_Virtual_get_DataRelation_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection.DataSetRelationCollection>.NativeClassPtr, 100664005);
				DataRelationCollection.DataSetRelationCollection.NativeMethodInfoPtr_AddCore_Protected_Virtual_Void_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection.DataSetRelationCollection>.NativeClassPtr, 100664006);
				DataRelationCollection.DataSetRelationCollection.NativeMethodInfoPtr_RemoveCore_Protected_Virtual_Void_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelationCollection.DataSetRelationCollection>.NativeClassPtr, 100664007);
			}

			// Token: 0x06000402 RID: 1026 RVA: 0x00019F47 File Offset: 0x00018147
			public DataSetRelationCollection(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000E1 RID: 225
			// (get) Token: 0x06000403 RID: 1027 RVA: 0x0001A4A0 File Offset: 0x000186A0
			// (set) Token: 0x06000404 RID: 1028 RVA: 0x0001A4D4 File Offset: 0x000186D4
			public unsafe DataSet _dataSet
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.DataSetRelationCollection.NativeFieldInfoPtr__dataSet);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataSet>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.DataSetRelationCollection.NativeFieldInfoPtr__dataSet), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E2 RID: 226
			// (get) Token: 0x06000405 RID: 1029 RVA: 0x0001A4FC File Offset: 0x000186FC
			// (set) Token: 0x06000406 RID: 1030 RVA: 0x0001A530 File Offset: 0x00018730
			public unsafe ArrayList _relations
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.DataSetRelationCollection.NativeFieldInfoPtr__relations);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.DataSetRelationCollection.NativeFieldInfoPtr__relations), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E3 RID: 227
			// (get) Token: 0x06000407 RID: 1031 RVA: 0x0001A558 File Offset: 0x00018758
			// (set) Token: 0x06000408 RID: 1032 RVA: 0x0001A58C File Offset: 0x0001878C
			public unsafe Il2CppReferenceArray<DataRelation> _delayLoadingRelations
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.DataSetRelationCollection.NativeFieldInfoPtr__delayLoadingRelations);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataRelation>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelationCollection.DataSetRelationCollection.NativeFieldInfoPtr__delayLoadingRelations), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000347 RID: 839
			private static readonly IntPtr NativeFieldInfoPtr__dataSet;

			// Token: 0x04000348 RID: 840
			private static readonly IntPtr NativeFieldInfoPtr__relations;

			// Token: 0x04000349 RID: 841
			private static readonly IntPtr NativeFieldInfoPtr__delayLoadingRelations;

			// Token: 0x0400034A RID: 842
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataSet_0;

			// Token: 0x0400034B RID: 843
			private static readonly IntPtr NativeMethodInfoPtr_get_List_Protected_Virtual_get_ArrayList_0;

			// Token: 0x0400034C RID: 844
			private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Virtual_Void_0;

			// Token: 0x0400034D RID: 845
			private static readonly IntPtr NativeMethodInfoPtr_GetDataSet_Protected_Virtual_DataSet_0;

			// Token: 0x0400034E RID: 846
			private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Virtual_get_DataRelation_Int32_0;

			// Token: 0x0400034F RID: 847
			private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Virtual_get_DataRelation_String_0;

			// Token: 0x04000350 RID: 848
			private static readonly IntPtr NativeMethodInfoPtr_AddCore_Protected_Virtual_Void_DataRelation_0;

			// Token: 0x04000351 RID: 849
			private static readonly IntPtr NativeMethodInfoPtr_RemoveCore_Protected_Virtual_Void_DataRelation_0;
		}
	}
}
