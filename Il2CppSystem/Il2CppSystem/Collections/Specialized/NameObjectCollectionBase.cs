using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Collections.Specialized
{
	// Token: 0x02000324 RID: 804
	[Serializable]
	public class NameObjectCollectionBase : Object
	{
		// Token: 0x06002E24 RID: 11812 RVA: 0x000E8320 File Offset: 0x000E6520
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616424, XrefRangeEnd = 616429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NameObjectCollectionBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002E25 RID: 11813 RVA: 0x000E836C File Offset: 0x000E656C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 616448, RefRangeEnd = 616452, XrefRangeStart = 616429, XrefRangeEnd = 616448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NameObjectCollectionBase(IEqualityComparer equalityComparer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(equalityComparer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NativeMethodInfoPtr__ctor_Protected_Void_IEqualityComparer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002E26 RID: 11814 RVA: 0x000E83D0 File Offset: 0x000E65D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616452, XrefRangeEnd = 616454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NameObjectCollectionBase(int capacity, IEqualityComparer equalityComparer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(equalityComparer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NativeMethodInfoPtr__ctor_Protected_Void_Int32_IEqualityComparer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002E27 RID: 11815 RVA: 0x000E8448 File Offset: 0x000E6648
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NameObjectCollectionBase(DBNull dummy)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dummy);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NativeMethodInfoPtr__ctor_Internal_Void_DBNull_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002E28 RID: 11816 RVA: 0x000E84AC File Offset: 0x000E66AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616454, XrefRangeEnd = 616456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NameObjectCollectionBase(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002E29 RID: 11817 RVA: 0x000E852C File Offset: 0x000E672C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616456, XrefRangeEnd = 616585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NameObjectCollectionBase.NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002E2A RID: 11818 RVA: 0x000E85B0 File Offset: 0x000E67B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616585, XrefRangeEnd = 616698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnDeserialization(Object sender)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NameObjectCollectionBase.NativeMethodInfoPtr_OnDeserialization_Public_Virtual_New_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002E2B RID: 11819 RVA: 0x000E8614 File Offset: 0x000E6814
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616698, XrefRangeEnd = 616711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NativeMethodInfoPtr_Reset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002E2C RID: 11820 RVA: 0x000E8658 File Offset: 0x000E6858
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 616724, RefRangeEnd = 616727, XrefRangeStart = 616711, XrefRangeEnd = 616724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset(int capacity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NativeMethodInfoPtr_Reset_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002E2D RID: 11821 RVA: 0x000E86AC File Offset: 0x000E68AC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 616729, RefRangeEnd = 616735, XrefRangeStart = 616727, XrefRangeEnd = 616729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NameObjectCollectionBase.NameObjectEntry FindEntry(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NativeMethodInfoPtr_FindEntry_Private_NameObjectEntry_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NameObjectCollectionBase.NameObjectEntry>(intPtr3) : null;
			}
		}

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x06002E2E RID: 11822 RVA: 0x000E871C File Offset: 0x000E691C
		public unsafe bool IsReadOnly
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NativeMethodInfoPtr_get_IsReadOnly_Protected_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E2F RID: 11823 RVA: 0x000E876C File Offset: 0x000E696C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 616747, RefRangeEnd = 616750, XrefRangeStart = 616735, XrefRangeEnd = 616747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BaseAdd(string name, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NativeMethodInfoPtr_BaseAdd_Protected_Void_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002E30 RID: 11824 RVA: 0x000E87E0 File Offset: 0x000E69E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 616755, RefRangeEnd = 616756, XrefRangeStart = 616750, XrefRangeEnd = 616755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BaseRemove(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NativeMethodInfoPtr_BaseRemove_Protected_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002E31 RID: 11825 RVA: 0x000E883C File Offset: 0x000E6A3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616756, XrefRangeEnd = 616757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object BaseGet(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NativeMethodInfoPtr_BaseGet_Protected_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002E32 RID: 11826 RVA: 0x000E88AC File Offset: 0x000E6AAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616757, XrefRangeEnd = 616760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BaseSet(string name, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NativeMethodInfoPtr_BaseSet_Protected_Void_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002E33 RID: 11827 RVA: 0x000E8920 File Offset: 0x000E6B20
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 616762, RefRangeEnd = 616764, XrefRangeStart = 616760, XrefRangeEnd = 616762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object BaseGet(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NativeMethodInfoPtr_BaseGet_Protected_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002E34 RID: 11828 RVA: 0x000E8988 File Offset: 0x000E6B88
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 616766, RefRangeEnd = 616768, XrefRangeStart = 616764, XrefRangeEnd = 616766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string BaseGetKey(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NativeMethodInfoPtr_BaseGetKey_Protected_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E35 RID: 11829 RVA: 0x000E89E8 File Offset: 0x000E6BE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616768, XrefRangeEnd = 616773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NameObjectCollectionBase.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_New_IEnumerator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x06002E36 RID: 11830 RVA: 0x000E8A4C File Offset: 0x000E6C4C
		public unsafe virtual int Count
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NameObjectCollectionBase.NativeMethodInfoPtr_get_Count_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E37 RID: 11831 RVA: 0x000E8AA8 File Offset: 0x000E6CA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616773, XrefRangeEnd = 616783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Collections_ICollection_CopyTo(Array array, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NativeMethodInfoPtr_System_Collections_ICollection_CopyTo_Private_Virtual_Final_New_Void_Array_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x06002E38 RID: 11832 RVA: 0x000E8B14 File Offset: 0x000E6D14
		public unsafe virtual Object System.Collections.ICollection.SyncRoot
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616783, XrefRangeEnd = 616788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x06002E39 RID: 11833 RVA: 0x000E8B6C File Offset: 0x000E6D6C
		public unsafe virtual bool System.Collections.ICollection.IsSynchronized
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E3A RID: 11834 RVA: 0x000E8BBC File Offset: 0x000E6DBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616788, XrefRangeEnd = 616795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray BaseGetAllKeys()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NativeMethodInfoPtr_BaseGetAllKeys_Protected_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06002E3B RID: 11835 RVA: 0x000E8C14 File Offset: 0x000E6E14
		// Note: this type is marked as 'beforefieldinit'.
		static NameObjectCollectionBase()
		{
			Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Collections.Specialized", "NameObjectCollectionBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr);
			NameObjectCollectionBase.NativeFieldInfoPtr__readOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, "_readOnly");
			NameObjectCollectionBase.NativeFieldInfoPtr__entriesArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, "_entriesArray");
			NameObjectCollectionBase.NativeFieldInfoPtr__keyComparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, "_keyComparer");
			NameObjectCollectionBase.NativeFieldInfoPtr__entriesTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, "_entriesTable");
			NameObjectCollectionBase.NativeFieldInfoPtr__nullKeyEntry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, "_nullKeyEntry");
			NameObjectCollectionBase.NativeFieldInfoPtr__serializationInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, "_serializationInfo");
			NameObjectCollectionBase.NativeFieldInfoPtr__version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, "_version");
			NameObjectCollectionBase.NativeFieldInfoPtr__syncRoot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, "_syncRoot");
			NameObjectCollectionBase.NativeFieldInfoPtr_defaultComparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, "defaultComparer");
			NameObjectCollectionBase.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668890);
			NameObjectCollectionBase.NativeMethodInfoPtr__ctor_Protected_Void_IEqualityComparer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668891);
			NameObjectCollectionBase.NativeMethodInfoPtr__ctor_Protected_Void_Int32_IEqualityComparer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668892);
			NameObjectCollectionBase.NativeMethodInfoPtr__ctor_Internal_Void_DBNull_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668893);
			NameObjectCollectionBase.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668894);
			NameObjectCollectionBase.NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668895);
			NameObjectCollectionBase.NativeMethodInfoPtr_OnDeserialization_Public_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668896);
			NameObjectCollectionBase.NativeMethodInfoPtr_Reset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668897);
			NameObjectCollectionBase.NativeMethodInfoPtr_Reset_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668898);
			NameObjectCollectionBase.NativeMethodInfoPtr_FindEntry_Private_NameObjectEntry_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668899);
			NameObjectCollectionBase.NativeMethodInfoPtr_get_IsReadOnly_Protected_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668900);
			NameObjectCollectionBase.NativeMethodInfoPtr_BaseAdd_Protected_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668901);
			NameObjectCollectionBase.NativeMethodInfoPtr_BaseRemove_Protected_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668902);
			NameObjectCollectionBase.NativeMethodInfoPtr_BaseGet_Protected_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668903);
			NameObjectCollectionBase.NativeMethodInfoPtr_BaseSet_Protected_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668904);
			NameObjectCollectionBase.NativeMethodInfoPtr_BaseGet_Protected_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668905);
			NameObjectCollectionBase.NativeMethodInfoPtr_BaseGetKey_Protected_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668906);
			NameObjectCollectionBase.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668907);
			NameObjectCollectionBase.NativeMethodInfoPtr_get_Count_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668908);
			NameObjectCollectionBase.NativeMethodInfoPtr_System_Collections_ICollection_CopyTo_Private_Virtual_Final_New_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668909);
			NameObjectCollectionBase.NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668910);
			NameObjectCollectionBase.NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668911);
			NameObjectCollectionBase.NativeMethodInfoPtr_BaseGetAllKeys_Protected_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, 100668912);
		}

		// Token: 0x06002E3C RID: 11836 RVA: 0x0000257C File Offset: 0x0000077C
		public NameObjectCollectionBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x06002E3D RID: 11837 RVA: 0x000E8EC4 File Offset: 0x000E70C4
		// (set) Token: 0x06002E3E RID: 11838 RVA: 0x000E8EEC File Offset: 0x000E70EC
		public unsafe bool _readOnly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NativeFieldInfoPtr__readOnly);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NativeFieldInfoPtr__readOnly)) = value;
			}
		}

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x06002E3F RID: 11839 RVA: 0x000E8F10 File Offset: 0x000E7110
		// (set) Token: 0x06002E40 RID: 11840 RVA: 0x000E8F44 File Offset: 0x000E7144
		public unsafe ArrayList _entriesArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NativeFieldInfoPtr__entriesArray);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NativeFieldInfoPtr__entriesArray), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x06002E41 RID: 11841 RVA: 0x000E8F6C File Offset: 0x000E716C
		// (set) Token: 0x06002E42 RID: 11842 RVA: 0x000E8FA0 File Offset: 0x000E71A0
		public unsafe IEqualityComparer _keyComparer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NativeFieldInfoPtr__keyComparer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEqualityComparer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NativeFieldInfoPtr__keyComparer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x06002E43 RID: 11843 RVA: 0x000E8FC8 File Offset: 0x000E71C8
		// (set) Token: 0x06002E44 RID: 11844 RVA: 0x000E8FFC File Offset: 0x000E71FC
		public unsafe Hashtable _entriesTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NativeFieldInfoPtr__entriesTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NativeFieldInfoPtr__entriesTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x06002E45 RID: 11845 RVA: 0x000E9024 File Offset: 0x000E7224
		// (set) Token: 0x06002E46 RID: 11846 RVA: 0x000E9058 File Offset: 0x000E7258
		public unsafe NameObjectCollectionBase.NameObjectEntry _nullKeyEntry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NativeFieldInfoPtr__nullKeyEntry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NameObjectCollectionBase.NameObjectEntry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NativeFieldInfoPtr__nullKeyEntry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x06002E47 RID: 11847 RVA: 0x000E9080 File Offset: 0x000E7280
		// (set) Token: 0x06002E48 RID: 11848 RVA: 0x000E90B4 File Offset: 0x000E72B4
		public unsafe SerializationInfo _serializationInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NativeFieldInfoPtr__serializationInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerializationInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NativeFieldInfoPtr__serializationInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x06002E49 RID: 11849 RVA: 0x000E90DC File Offset: 0x000E72DC
		// (set) Token: 0x06002E4A RID: 11850 RVA: 0x000E9104 File Offset: 0x000E7304
		public unsafe int _version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NativeFieldInfoPtr__version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NativeFieldInfoPtr__version)) = value;
			}
		}

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x06002E4B RID: 11851 RVA: 0x000E9128 File Offset: 0x000E7328
		// (set) Token: 0x06002E4C RID: 11852 RVA: 0x000E915C File Offset: 0x000E735C
		public unsafe Object _syncRoot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NativeFieldInfoPtr__syncRoot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NativeFieldInfoPtr__syncRoot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x06002E4D RID: 11853 RVA: 0x000E9184 File Offset: 0x000E7384
		// (set) Token: 0x06002E4E RID: 11854 RVA: 0x000E91AF File Offset: 0x000E73AF
		public unsafe static StringComparer defaultComparer
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NameObjectCollectionBase.NativeFieldInfoPtr_defaultComparer, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringComparer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NameObjectCollectionBase.NativeFieldInfoPtr_defaultComparer, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040023F1 RID: 9201
		private static readonly IntPtr NativeFieldInfoPtr__readOnly;

		// Token: 0x040023F2 RID: 9202
		private static readonly IntPtr NativeFieldInfoPtr__entriesArray;

		// Token: 0x040023F3 RID: 9203
		private static readonly IntPtr NativeFieldInfoPtr__keyComparer;

		// Token: 0x040023F4 RID: 9204
		private static readonly IntPtr NativeFieldInfoPtr__entriesTable;

		// Token: 0x040023F5 RID: 9205
		private static readonly IntPtr NativeFieldInfoPtr__nullKeyEntry;

		// Token: 0x040023F6 RID: 9206
		private static readonly IntPtr NativeFieldInfoPtr__serializationInfo;

		// Token: 0x040023F7 RID: 9207
		private static readonly IntPtr NativeFieldInfoPtr__version;

		// Token: 0x040023F8 RID: 9208
		private static readonly IntPtr NativeFieldInfoPtr__syncRoot;

		// Token: 0x040023F9 RID: 9209
		private static readonly IntPtr NativeFieldInfoPtr_defaultComparer;

		// Token: 0x040023FA RID: 9210
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x040023FB RID: 9211
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_IEqualityComparer_0;

		// Token: 0x040023FC RID: 9212
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Int32_IEqualityComparer_0;

		// Token: 0x040023FD RID: 9213
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DBNull_0;

		// Token: 0x040023FE RID: 9214
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040023FF RID: 9215
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04002400 RID: 9216
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserialization_Public_Virtual_New_Void_Object_0;

		// Token: 0x04002401 RID: 9217
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Void_0;

		// Token: 0x04002402 RID: 9218
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Void_Int32_0;

		// Token: 0x04002403 RID: 9219
		private static readonly IntPtr NativeMethodInfoPtr_FindEntry_Private_NameObjectEntry_String_0;

		// Token: 0x04002404 RID: 9220
		private static readonly IntPtr NativeMethodInfoPtr_get_IsReadOnly_Protected_get_Boolean_0;

		// Token: 0x04002405 RID: 9221
		private static readonly IntPtr NativeMethodInfoPtr_BaseAdd_Protected_Void_String_Object_0;

		// Token: 0x04002406 RID: 9222
		private static readonly IntPtr NativeMethodInfoPtr_BaseRemove_Protected_Void_String_0;

		// Token: 0x04002407 RID: 9223
		private static readonly IntPtr NativeMethodInfoPtr_BaseGet_Protected_Object_String_0;

		// Token: 0x04002408 RID: 9224
		private static readonly IntPtr NativeMethodInfoPtr_BaseSet_Protected_Void_String_Object_0;

		// Token: 0x04002409 RID: 9225
		private static readonly IntPtr NativeMethodInfoPtr_BaseGet_Protected_Object_Int32_0;

		// Token: 0x0400240A RID: 9226
		private static readonly IntPtr NativeMethodInfoPtr_BaseGetKey_Protected_String_Int32_0;

		// Token: 0x0400240B RID: 9227
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_New_IEnumerator_0;

		// Token: 0x0400240C RID: 9228
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_New_get_Int32_0;

		// Token: 0x0400240D RID: 9229
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_CopyTo_Private_Virtual_Final_New_Void_Array_Int32_0;

		// Token: 0x0400240E RID: 9230
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x0400240F RID: 9231
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04002410 RID: 9232
		private static readonly IntPtr NativeMethodInfoPtr_BaseGetAllKeys_Protected_Il2CppStringArray_0;

		// Token: 0x02000325 RID: 805
		public class NameObjectEntry : Object
		{
			// Token: 0x06002E4F RID: 11855 RVA: 0x000E91C4 File Offset: 0x000E73C4
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NameObjectEntry(string name, Object value)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NameObjectCollectionBase.NameObjectEntry>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NameObjectEntry.NativeMethodInfoPtr__ctor_Internal_Void_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002E50 RID: 11856 RVA: 0x000E9240 File Offset: 0x000E7440
			// Note: this type is marked as 'beforefieldinit'.
			static NameObjectEntry()
			{
				Il2CppClassPointerStore<NameObjectCollectionBase.NameObjectEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, "NameObjectEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NameObjectCollectionBase.NameObjectEntry>.NativeClassPtr);
				NameObjectCollectionBase.NameObjectEntry.NativeFieldInfoPtr_Key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameObjectCollectionBase.NameObjectEntry>.NativeClassPtr, "Key");
				NameObjectCollectionBase.NameObjectEntry.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameObjectCollectionBase.NameObjectEntry>.NativeClassPtr, "Value");
				NameObjectCollectionBase.NameObjectEntry.NativeMethodInfoPtr__ctor_Internal_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase.NameObjectEntry>.NativeClassPtr, 100668914);
			}

			// Token: 0x06002E51 RID: 11857 RVA: 0x0000257C File Offset: 0x0000077C
			public NameObjectEntry(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000E41 RID: 3649
			// (get) Token: 0x06002E52 RID: 11858 RVA: 0x000E92A8 File Offset: 0x000E74A8
			// (set) Token: 0x06002E53 RID: 11859 RVA: 0x000E92D1 File Offset: 0x000E74D1
			public unsafe string Key
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NameObjectEntry.NativeFieldInfoPtr_Key);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NameObjectEntry.NativeFieldInfoPtr_Key), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000E42 RID: 3650
			// (get) Token: 0x06002E54 RID: 11860 RVA: 0x000E92F8 File Offset: 0x000E74F8
			// (set) Token: 0x06002E55 RID: 11861 RVA: 0x000E932C File Offset: 0x000E752C
			public unsafe Object Value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NameObjectEntry.NativeFieldInfoPtr_Value);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NameObjectEntry.NativeFieldInfoPtr_Value), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002411 RID: 9233
			private static readonly IntPtr NativeFieldInfoPtr_Key;

			// Token: 0x04002412 RID: 9234
			private static readonly IntPtr NativeFieldInfoPtr_Value;

			// Token: 0x04002413 RID: 9235
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Object_0;
		}

		// Token: 0x02000326 RID: 806
		[Serializable]
		public class NameObjectKeysEnumerator : Object
		{
			// Token: 0x06002E56 RID: 11862 RVA: 0x000E9354 File Offset: 0x000E7554
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 616413, RefRangeEnd = 616414, XrefRangeStart = 616411, XrefRangeEnd = 616413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NameObjectKeysEnumerator(NameObjectCollectionBase coll)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NameObjectCollectionBase.NameObjectKeysEnumerator>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(coll);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NameObjectKeysEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_NameObjectCollectionBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002E57 RID: 11863 RVA: 0x000E93B8 File Offset: 0x000E75B8
			[CallerCount(0)]
			public unsafe virtual bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NameObjectKeysEnumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002E58 RID: 11864 RVA: 0x000E9408 File Offset: 0x000E7608
			[CallerCount(0)]
			public unsafe virtual void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NameObjectKeysEnumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000E46 RID: 3654
			// (get) Token: 0x06002E59 RID: 11865 RVA: 0x000E944C File Offset: 0x000E764C
			public unsafe virtual Object Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616414, XrefRangeEnd = 616424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameObjectCollectionBase.NameObjectKeysEnumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06002E5A RID: 11866 RVA: 0x000E94A4 File Offset: 0x000E76A4
			// Note: this type is marked as 'beforefieldinit'.
			static NameObjectKeysEnumerator()
			{
				Il2CppClassPointerStore<NameObjectCollectionBase.NameObjectKeysEnumerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NameObjectCollectionBase>.NativeClassPtr, "NameObjectKeysEnumerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NameObjectCollectionBase.NameObjectKeysEnumerator>.NativeClassPtr);
				NameObjectCollectionBase.NameObjectKeysEnumerator.NativeFieldInfoPtr__pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameObjectCollectionBase.NameObjectKeysEnumerator>.NativeClassPtr, "_pos");
				NameObjectCollectionBase.NameObjectKeysEnumerator.NativeFieldInfoPtr__coll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameObjectCollectionBase.NameObjectKeysEnumerator>.NativeClassPtr, "_coll");
				NameObjectCollectionBase.NameObjectKeysEnumerator.NativeFieldInfoPtr__version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameObjectCollectionBase.NameObjectKeysEnumerator>.NativeClassPtr, "_version");
				NameObjectCollectionBase.NameObjectKeysEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_NameObjectCollectionBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase.NameObjectKeysEnumerator>.NativeClassPtr, 100668915);
				NameObjectCollectionBase.NameObjectKeysEnumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase.NameObjectKeysEnumerator>.NativeClassPtr, 100668916);
				NameObjectCollectionBase.NameObjectKeysEnumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase.NameObjectKeysEnumerator>.NativeClassPtr, 100668917);
				NameObjectCollectionBase.NameObjectKeysEnumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameObjectCollectionBase.NameObjectKeysEnumerator>.NativeClassPtr, 100668918);
			}

			// Token: 0x06002E5B RID: 11867 RVA: 0x0000257C File Offset: 0x0000077C
			public NameObjectKeysEnumerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000E43 RID: 3651
			// (get) Token: 0x06002E5C RID: 11868 RVA: 0x000E955C File Offset: 0x000E775C
			// (set) Token: 0x06002E5D RID: 11869 RVA: 0x000E9584 File Offset: 0x000E7784
			public unsafe int _pos
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NameObjectKeysEnumerator.NativeFieldInfoPtr__pos);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NameObjectKeysEnumerator.NativeFieldInfoPtr__pos)) = value;
				}
			}

			// Token: 0x17000E44 RID: 3652
			// (get) Token: 0x06002E5E RID: 11870 RVA: 0x000E95A8 File Offset: 0x000E77A8
			// (set) Token: 0x06002E5F RID: 11871 RVA: 0x000E95DC File Offset: 0x000E77DC
			public unsafe NameObjectCollectionBase _coll
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NameObjectKeysEnumerator.NativeFieldInfoPtr__coll);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NameObjectCollectionBase>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NameObjectKeysEnumerator.NativeFieldInfoPtr__coll), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000E45 RID: 3653
			// (get) Token: 0x06002E60 RID: 11872 RVA: 0x000E9604 File Offset: 0x000E7804
			// (set) Token: 0x06002E61 RID: 11873 RVA: 0x000E962C File Offset: 0x000E782C
			public unsafe int _version
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NameObjectKeysEnumerator.NativeFieldInfoPtr__version);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameObjectCollectionBase.NameObjectKeysEnumerator.NativeFieldInfoPtr__version)) = value;
				}
			}

			// Token: 0x04002414 RID: 9236
			private static readonly IntPtr NativeFieldInfoPtr__pos;

			// Token: 0x04002415 RID: 9237
			private static readonly IntPtr NativeFieldInfoPtr__coll;

			// Token: 0x04002416 RID: 9238
			private static readonly IntPtr NativeFieldInfoPtr__version;

			// Token: 0x04002417 RID: 9239
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_NameObjectCollectionBase_0;

			// Token: 0x04002418 RID: 9240
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0;

			// Token: 0x04002419 RID: 9241
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0;

			// Token: 0x0400241A RID: 9242
			private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_Object_0;
		}
	}
}
