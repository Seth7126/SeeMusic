using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004C5 RID: 1221
	public class ObjectManager : Object
	{
		// Token: 0x06003AF6 RID: 15094 RVA: 0x001452F0 File Offset: 0x001434F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1327581, RefRangeEnd = 1327583, XrefRangeStart = 1327574, XrefRangeEnd = 1327581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectManager(ISurrogateSelector selector, StreamingContext context, bool checkSecurity, bool isCrossAppDomain)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(selector);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkSecurity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isCrossAppDomain;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectManager.NativeMethodInfoPtr__ctor_Internal_Void_ISurrogateSelector_StreamingContext_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003AF7 RID: 15095 RVA: 0x00145398 File Offset: 0x00143598
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanCallGetType(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectManager.NativeMethodInfoPtr_CanCallGetType_Private_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x06003AF9 RID: 15097 RVA: 0x0014545C File Offset: 0x0014365C
		// (set) Token: 0x06003AF8 RID: 15096 RVA: 0x00145400 File Offset: 0x00143600
		public unsafe Object TopObject
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectManager.NativeMethodInfoPtr_get_TopObject_Internal_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectManager.NativeMethodInfoPtr_set_TopObject_Internal_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x06003AFA RID: 15098 RVA: 0x001454B4 File Offset: 0x001436B4
		public unsafe ObjectHolderList SpecialFixupObjects
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1327592, RefRangeEnd = 1327597, XrefRangeStart = 1327583, XrefRangeEnd = 1327592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectManager.NativeMethodInfoPtr_get_SpecialFixupObjects_Internal_get_ObjectHolderList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectHolderList>(intPtr3) : null;
			}
		}

		// Token: 0x06003AFB RID: 15099 RVA: 0x0014550C File Offset: 0x0014370C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1327597, RefRangeEnd = 1327599, XrefRangeStart = 1327597, XrefRangeEnd = 1327597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectHolder FindObjectHolder(long objectID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref objectID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectManager.NativeMethodInfoPtr_FindObjectHolder_Internal_ObjectHolder_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectHolder>(intPtr3) : null;
			}
		}

		// Token: 0x06003AFC RID: 15100 RVA: 0x00145574 File Offset: 0x00143774
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1327610, RefRangeEnd = 1327620, XrefRangeStart = 1327599, XrefRangeEnd = 1327610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectHolder FindOrCreateObjectHolder(long objectID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref objectID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectManager.NativeMethodInfoPtr_FindOrCreateObjectHolder_Internal_ObjectHolder_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectHolder>(intPtr3) : null;
			}
		}

		// Token: 0x06003AFD RID: 15101 RVA: 0x001455DC File Offset: 0x001437DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1327633, RefRangeEnd = 1327635, XrefRangeStart = 1327620, XrefRangeEnd = 1327633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddObjectHolder(ObjectHolder holder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(holder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectManager.NativeMethodInfoPtr_AddObjectHolder_Private_Void_ObjectHolder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003AFE RID: 15102 RVA: 0x00145638 File Offset: 0x00143838
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1327635, XrefRangeEnd = 1327641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetCompletionInfo(FixupHolder fixup, out ObjectHolder holder, out Object member, bool bThrowIfMissing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fixup);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bThrowIfMissing;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ObjectManager.NativeMethodInfoPtr_GetCompletionInfo_Private_Boolean_FixupHolder_byref_ObjectHolder_byref_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			holder = ((intPtr5 == 0) ? null : new ObjectHolder(intPtr5));
			IntPtr intPtr6 = intPtr2;
			member = ((intPtr6 == 0) ? null : new Object(intPtr6));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x06003AFF RID: 15103 RVA: 0x00145710 File Offset: 0x00143910
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1327678, RefRangeEnd = 1327679, XrefRangeStart = 1327641, XrefRangeEnd = 1327678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixupSpecialObject(ObjectHolder holder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(holder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectManager.NativeMethodInfoPtr_FixupSpecialObject_Private_Void_ObjectHolder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003B00 RID: 15104 RVA: 0x0014576C File Offset: 0x0014396C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1327690, RefRangeEnd = 1327691, XrefRangeStart = 1327679, XrefRangeEnd = 1327690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ResolveObjectReference(ObjectHolder holder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(holder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectManager.NativeMethodInfoPtr_ResolveObjectReference_Private_Boolean_ObjectHolder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003B01 RID: 15105 RVA: 0x001457D4 File Offset: 0x001439D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1327737, RefRangeEnd = 1327739, XrefRangeStart = 1327691, XrefRangeEnd = 1327737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DoValueTypeFixup(FieldInfo memberToFix, ObjectHolder holder, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(memberToFix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(holder);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectManager.NativeMethodInfoPtr_DoValueTypeFixup_Private_Boolean_FieldInfo_ObjectHolder_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003B02 RID: 15106 RVA: 0x0014586C File Offset: 0x00143A6C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1327794, RefRangeEnd = 1327799, XrefRangeStart = 1327739, XrefRangeEnd = 1327794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompleteObject(ObjectHolder holder, bool bObjectFullyComplete)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(holder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bObjectFullyComplete;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectManager.NativeMethodInfoPtr_CompleteObject_Internal_Void_ObjectHolder_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003B03 RID: 15107 RVA: 0x001458D8 File Offset: 0x00143AD8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1327806, RefRangeEnd = 1327809, XrefRangeStart = 1327799, XrefRangeEnd = 1327806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoNewlyRegisteredObjectFixups(ObjectHolder holder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(holder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectManager.NativeMethodInfoPtr_DoNewlyRegisteredObjectFixups_Private_Void_ObjectHolder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003B04 RID: 15108 RVA: 0x00145934 File Offset: 0x00143B34
		[CallerCount(0)]
		public unsafe virtual Object GetObject(long objectID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref objectID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectManager.NativeMethodInfoPtr_GetObject_Public_Virtual_New_Object_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06003B05 RID: 15109 RVA: 0x001459A8 File Offset: 0x00143BA8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1327824, RefRangeEnd = 1327827, XrefRangeStart = 1327809, XrefRangeEnd = 1327824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterString(string obj, long objectID, SerializationInfo info, long idOfContainingObj, MemberInfo member)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref objectID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idOfContainingObj;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectManager.NativeMethodInfoPtr_RegisterString_Internal_Void_String_Int64_SerializationInfo_Int64_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003B06 RID: 15110 RVA: 0x00145A58 File Offset: 0x00143C58
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1327880, RefRangeEnd = 1327883, XrefRangeStart = 1327827, XrefRangeEnd = 1327880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterObject(Object obj, long objectID, SerializationInfo info, long idOfContainingObj, MemberInfo member, Il2CppStructArray<int> arrayIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref objectID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idOfContainingObj;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arrayIndex);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectManager.NativeMethodInfoPtr_RegisterObject_Public_Void_Object_Int64_SerializationInfo_Int64_MemberInfo_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003B07 RID: 15111 RVA: 0x00145B20 File Offset: 0x00143D20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1327896, RefRangeEnd = 1327897, XrefRangeStart = 1327883, XrefRangeEnd = 1327896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompleteISerializableObject(Object obj, SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectManager.NativeMethodInfoPtr_CompleteISerializableObject_Internal_Void_Object_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003B08 RID: 15112 RVA: 0x00145BB0 File Offset: 0x00143DB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1327902, RefRangeEnd = 1327903, XrefRangeStart = 1327897, XrefRangeEnd = 1327902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RuntimeConstructorInfo GetConstructor(RuntimeType t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectManager.NativeMethodInfoPtr_GetConstructor_Internal_Static_RuntimeConstructorInfo_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeConstructorInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06003B09 RID: 15113 RVA: 0x00145C10 File Offset: 0x00143E10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1327903, XrefRangeEnd = 1327919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DoFixups()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectManager.NativeMethodInfoPtr_DoFixups_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003B0A RID: 15114 RVA: 0x00145C60 File Offset: 0x00143E60
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1327946, RefRangeEnd = 1327949, XrefRangeStart = 1327919, XrefRangeEnd = 1327946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterFixup(FixupHolder fixup, long objectToBeFixed, long objectRequired)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fixup);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref objectToBeFixed;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref objectRequired;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectManager.NativeMethodInfoPtr_RegisterFixup_Private_Void_FixupHolder_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003B0B RID: 15115 RVA: 0x00145CE0 File Offset: 0x00143EE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1327949, XrefRangeEnd = 1327992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RecordFixup(long objectToBeFixed, MemberInfo member, long objectRequired)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref objectToBeFixed;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref objectRequired;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectManager.NativeMethodInfoPtr_RecordFixup_Public_Virtual_New_Void_Int64_MemberInfo_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003B0C RID: 15116 RVA: 0x00145D6C File Offset: 0x00143F6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1327992, XrefRangeEnd = 1328015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RecordDelayedFixup(long objectToBeFixed, string memberName, long objectRequired)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref objectToBeFixed;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(memberName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref objectRequired;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectManager.NativeMethodInfoPtr_RecordDelayedFixup_Public_Virtual_New_Void_Int64_String_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003B0D RID: 15117 RVA: 0x00145DF8 File Offset: 0x00143FF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328015, XrefRangeEnd = 1328038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RecordArrayElementFixup(long arrayToBeFixed, Il2CppStructArray<int> indices, long objectRequired)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref arrayToBeFixed;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indices);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref objectRequired;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectManager.NativeMethodInfoPtr_RecordArrayElementFixup_Public_Virtual_New_Void_Int64_Il2CppStructArray_1_Int32_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003B0E RID: 15118 RVA: 0x00145E84 File Offset: 0x00144084
		[CallerCount(0)]
		public unsafe virtual void RaiseDeserializationEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectManager.NativeMethodInfoPtr_RaiseDeserializationEvent_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003B0F RID: 15119 RVA: 0x00145ED4 File Offset: 0x001440D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328038, XrefRangeEnd = 1328046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddOnDeserialization(DeserializationEventHandler handler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectManager.NativeMethodInfoPtr_AddOnDeserialization_Internal_Virtual_New_Void_DeserializationEventHandler_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003B10 RID: 15120 RVA: 0x00145F38 File Offset: 0x00144138
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328046, XrefRangeEnd = 1328054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddOnDeserialized(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectManager.NativeMethodInfoPtr_AddOnDeserialized_Internal_Virtual_New_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003B11 RID: 15121 RVA: 0x00145F9C File Offset: 0x0014419C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328054, XrefRangeEnd = 1328060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RaiseOnDeserializedEvent(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectManager.NativeMethodInfoPtr_RaiseOnDeserializedEvent_Internal_Virtual_New_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003B12 RID: 15122 RVA: 0x00146000 File Offset: 0x00144200
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1328066, RefRangeEnd = 1328067, XrefRangeStart = 1328060, XrefRangeEnd = 1328066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RaiseOnDeserializingEvent(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectManager.NativeMethodInfoPtr_RaiseOnDeserializingEvent_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003B13 RID: 15123 RVA: 0x0014605C File Offset: 0x0014425C
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectManager()
		{
			Il2CppClassPointerStore<ObjectManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "ObjectManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr);
			ObjectManager.NativeFieldInfoPtr_m_onDeserializationHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, "m_onDeserializationHandler");
			ObjectManager.NativeFieldInfoPtr_m_onDeserializedHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, "m_onDeserializedHandler");
			ObjectManager.NativeFieldInfoPtr_m_objects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, "m_objects");
			ObjectManager.NativeFieldInfoPtr_m_topObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, "m_topObject");
			ObjectManager.NativeFieldInfoPtr_m_specialFixupObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, "m_specialFixupObjects");
			ObjectManager.NativeFieldInfoPtr_m_fixupCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, "m_fixupCount");
			ObjectManager.NativeFieldInfoPtr_m_selector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, "m_selector");
			ObjectManager.NativeFieldInfoPtr_m_context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, "m_context");
			ObjectManager.NativeMethodInfoPtr__ctor_Internal_Void_ISurrogateSelector_StreamingContext_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671439);
			ObjectManager.NativeMethodInfoPtr_CanCallGetType_Private_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671440);
			ObjectManager.NativeMethodInfoPtr_set_TopObject_Internal_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671441);
			ObjectManager.NativeMethodInfoPtr_get_TopObject_Internal_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671442);
			ObjectManager.NativeMethodInfoPtr_get_SpecialFixupObjects_Internal_get_ObjectHolderList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671443);
			ObjectManager.NativeMethodInfoPtr_FindObjectHolder_Internal_ObjectHolder_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671444);
			ObjectManager.NativeMethodInfoPtr_FindOrCreateObjectHolder_Internal_ObjectHolder_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671445);
			ObjectManager.NativeMethodInfoPtr_AddObjectHolder_Private_Void_ObjectHolder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671446);
			ObjectManager.NativeMethodInfoPtr_GetCompletionInfo_Private_Boolean_FixupHolder_byref_ObjectHolder_byref_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671447);
			ObjectManager.NativeMethodInfoPtr_FixupSpecialObject_Private_Void_ObjectHolder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671448);
			ObjectManager.NativeMethodInfoPtr_ResolveObjectReference_Private_Boolean_ObjectHolder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671449);
			ObjectManager.NativeMethodInfoPtr_DoValueTypeFixup_Private_Boolean_FieldInfo_ObjectHolder_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671450);
			ObjectManager.NativeMethodInfoPtr_CompleteObject_Internal_Void_ObjectHolder_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671451);
			ObjectManager.NativeMethodInfoPtr_DoNewlyRegisteredObjectFixups_Private_Void_ObjectHolder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671452);
			ObjectManager.NativeMethodInfoPtr_GetObject_Public_Virtual_New_Object_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671453);
			ObjectManager.NativeMethodInfoPtr_RegisterString_Internal_Void_String_Int64_SerializationInfo_Int64_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671454);
			ObjectManager.NativeMethodInfoPtr_RegisterObject_Public_Void_Object_Int64_SerializationInfo_Int64_MemberInfo_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671455);
			ObjectManager.NativeMethodInfoPtr_CompleteISerializableObject_Internal_Void_Object_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671456);
			ObjectManager.NativeMethodInfoPtr_GetConstructor_Internal_Static_RuntimeConstructorInfo_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671457);
			ObjectManager.NativeMethodInfoPtr_DoFixups_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671458);
			ObjectManager.NativeMethodInfoPtr_RegisterFixup_Private_Void_FixupHolder_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671459);
			ObjectManager.NativeMethodInfoPtr_RecordFixup_Public_Virtual_New_Void_Int64_MemberInfo_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671460);
			ObjectManager.NativeMethodInfoPtr_RecordDelayedFixup_Public_Virtual_New_Void_Int64_String_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671461);
			ObjectManager.NativeMethodInfoPtr_RecordArrayElementFixup_Public_Virtual_New_Void_Int64_Il2CppStructArray_1_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671462);
			ObjectManager.NativeMethodInfoPtr_RaiseDeserializationEvent_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671463);
			ObjectManager.NativeMethodInfoPtr_AddOnDeserialization_Internal_Virtual_New_Void_DeserializationEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671464);
			ObjectManager.NativeMethodInfoPtr_AddOnDeserialized_Internal_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671465);
			ObjectManager.NativeMethodInfoPtr_RaiseOnDeserializedEvent_Internal_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671466);
			ObjectManager.NativeMethodInfoPtr_RaiseOnDeserializingEvent_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectManager>.NativeClassPtr, 100671467);
		}

		// Token: 0x06003B14 RID: 15124 RVA: 0x0000215C File Offset: 0x0000035C
		public ObjectManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x06003B15 RID: 15125 RVA: 0x00146370 File Offset: 0x00144570
		// (set) Token: 0x06003B16 RID: 15126 RVA: 0x001463A4 File Offset: 0x001445A4
		public unsafe DeserializationEventHandler m_onDeserializationHandler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectManager.NativeFieldInfoPtr_m_onDeserializationHandler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DeserializationEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectManager.NativeFieldInfoPtr_m_onDeserializationHandler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x06003B17 RID: 15127 RVA: 0x001463CC File Offset: 0x001445CC
		// (set) Token: 0x06003B18 RID: 15128 RVA: 0x00146400 File Offset: 0x00144600
		public unsafe SerializationEventHandler m_onDeserializedHandler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectManager.NativeFieldInfoPtr_m_onDeserializedHandler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerializationEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectManager.NativeFieldInfoPtr_m_onDeserializedHandler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x06003B19 RID: 15129 RVA: 0x00146428 File Offset: 0x00144628
		// (set) Token: 0x06003B1A RID: 15130 RVA: 0x0014645C File Offset: 0x0014465C
		public unsafe Il2CppReferenceArray<ObjectHolder> m_objects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectManager.NativeFieldInfoPtr_m_objects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ObjectHolder>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectManager.NativeFieldInfoPtr_m_objects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x06003B1B RID: 15131 RVA: 0x00146484 File Offset: 0x00144684
		// (set) Token: 0x06003B1C RID: 15132 RVA: 0x001464B8 File Offset: 0x001446B8
		public unsafe Object m_topObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectManager.NativeFieldInfoPtr_m_topObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectManager.NativeFieldInfoPtr_m_topObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x06003B1D RID: 15133 RVA: 0x001464E0 File Offset: 0x001446E0
		// (set) Token: 0x06003B1E RID: 15134 RVA: 0x00146514 File Offset: 0x00144714
		public unsafe ObjectHolderList m_specialFixupObjects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectManager.NativeFieldInfoPtr_m_specialFixupObjects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectHolderList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectManager.NativeFieldInfoPtr_m_specialFixupObjects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x06003B1F RID: 15135 RVA: 0x0014653C File Offset: 0x0014473C
		// (set) Token: 0x06003B20 RID: 15136 RVA: 0x00146564 File Offset: 0x00144764
		public unsafe long m_fixupCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectManager.NativeFieldInfoPtr_m_fixupCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectManager.NativeFieldInfoPtr_m_fixupCount)) = value;
			}
		}

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x06003B21 RID: 15137 RVA: 0x00146588 File Offset: 0x00144788
		// (set) Token: 0x06003B22 RID: 15138 RVA: 0x001465BC File Offset: 0x001447BC
		public unsafe ISurrogateSelector m_selector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectManager.NativeFieldInfoPtr_m_selector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISurrogateSelector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectManager.NativeFieldInfoPtr_m_selector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x06003B23 RID: 15139 RVA: 0x001465E4 File Offset: 0x001447E4
		// (set) Token: 0x06003B24 RID: 15140 RVA: 0x00146616 File Offset: 0x00144816
		public StreamingContext m_context
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectManager.NativeFieldInfoPtr_m_context);
				return new StreamingContext(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectManager.NativeFieldInfoPtr_m_context), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x0400320A RID: 12810
		private static readonly IntPtr NativeFieldInfoPtr_m_onDeserializationHandler;

		// Token: 0x0400320B RID: 12811
		private static readonly IntPtr NativeFieldInfoPtr_m_onDeserializedHandler;

		// Token: 0x0400320C RID: 12812
		private static readonly IntPtr NativeFieldInfoPtr_m_objects;

		// Token: 0x0400320D RID: 12813
		private static readonly IntPtr NativeFieldInfoPtr_m_topObject;

		// Token: 0x0400320E RID: 12814
		private static readonly IntPtr NativeFieldInfoPtr_m_specialFixupObjects;

		// Token: 0x0400320F RID: 12815
		private static readonly IntPtr NativeFieldInfoPtr_m_fixupCount;

		// Token: 0x04003210 RID: 12816
		private static readonly IntPtr NativeFieldInfoPtr_m_selector;

		// Token: 0x04003211 RID: 12817
		private static readonly IntPtr NativeFieldInfoPtr_m_context;

		// Token: 0x04003212 RID: 12818
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ISurrogateSelector_StreamingContext_Boolean_Boolean_0;

		// Token: 0x04003213 RID: 12819
		private static readonly IntPtr NativeMethodInfoPtr_CanCallGetType_Private_Boolean_Object_0;

		// Token: 0x04003214 RID: 12820
		private static readonly IntPtr NativeMethodInfoPtr_set_TopObject_Internal_set_Void_Object_0;

		// Token: 0x04003215 RID: 12821
		private static readonly IntPtr NativeMethodInfoPtr_get_TopObject_Internal_get_Object_0;

		// Token: 0x04003216 RID: 12822
		private static readonly IntPtr NativeMethodInfoPtr_get_SpecialFixupObjects_Internal_get_ObjectHolderList_0;

		// Token: 0x04003217 RID: 12823
		private static readonly IntPtr NativeMethodInfoPtr_FindObjectHolder_Internal_ObjectHolder_Int64_0;

		// Token: 0x04003218 RID: 12824
		private static readonly IntPtr NativeMethodInfoPtr_FindOrCreateObjectHolder_Internal_ObjectHolder_Int64_0;

		// Token: 0x04003219 RID: 12825
		private static readonly IntPtr NativeMethodInfoPtr_AddObjectHolder_Private_Void_ObjectHolder_0;

		// Token: 0x0400321A RID: 12826
		private static readonly IntPtr NativeMethodInfoPtr_GetCompletionInfo_Private_Boolean_FixupHolder_byref_ObjectHolder_byref_Object_Boolean_0;

		// Token: 0x0400321B RID: 12827
		private static readonly IntPtr NativeMethodInfoPtr_FixupSpecialObject_Private_Void_ObjectHolder_0;

		// Token: 0x0400321C RID: 12828
		private static readonly IntPtr NativeMethodInfoPtr_ResolveObjectReference_Private_Boolean_ObjectHolder_0;

		// Token: 0x0400321D RID: 12829
		private static readonly IntPtr NativeMethodInfoPtr_DoValueTypeFixup_Private_Boolean_FieldInfo_ObjectHolder_Object_0;

		// Token: 0x0400321E RID: 12830
		private static readonly IntPtr NativeMethodInfoPtr_CompleteObject_Internal_Void_ObjectHolder_Boolean_0;

		// Token: 0x0400321F RID: 12831
		private static readonly IntPtr NativeMethodInfoPtr_DoNewlyRegisteredObjectFixups_Private_Void_ObjectHolder_0;

		// Token: 0x04003220 RID: 12832
		private static readonly IntPtr NativeMethodInfoPtr_GetObject_Public_Virtual_New_Object_Int64_0;

		// Token: 0x04003221 RID: 12833
		private static readonly IntPtr NativeMethodInfoPtr_RegisterString_Internal_Void_String_Int64_SerializationInfo_Int64_MemberInfo_0;

		// Token: 0x04003222 RID: 12834
		private static readonly IntPtr NativeMethodInfoPtr_RegisterObject_Public_Void_Object_Int64_SerializationInfo_Int64_MemberInfo_Il2CppStructArray_1_Int32_0;

		// Token: 0x04003223 RID: 12835
		private static readonly IntPtr NativeMethodInfoPtr_CompleteISerializableObject_Internal_Void_Object_SerializationInfo_StreamingContext_0;

		// Token: 0x04003224 RID: 12836
		private static readonly IntPtr NativeMethodInfoPtr_GetConstructor_Internal_Static_RuntimeConstructorInfo_RuntimeType_0;

		// Token: 0x04003225 RID: 12837
		private static readonly IntPtr NativeMethodInfoPtr_DoFixups_Public_Virtual_New_Void_0;

		// Token: 0x04003226 RID: 12838
		private static readonly IntPtr NativeMethodInfoPtr_RegisterFixup_Private_Void_FixupHolder_Int64_Int64_0;

		// Token: 0x04003227 RID: 12839
		private static readonly IntPtr NativeMethodInfoPtr_RecordFixup_Public_Virtual_New_Void_Int64_MemberInfo_Int64_0;

		// Token: 0x04003228 RID: 12840
		private static readonly IntPtr NativeMethodInfoPtr_RecordDelayedFixup_Public_Virtual_New_Void_Int64_String_Int64_0;

		// Token: 0x04003229 RID: 12841
		private static readonly IntPtr NativeMethodInfoPtr_RecordArrayElementFixup_Public_Virtual_New_Void_Int64_Il2CppStructArray_1_Int32_Int64_0;

		// Token: 0x0400322A RID: 12842
		private static readonly IntPtr NativeMethodInfoPtr_RaiseDeserializationEvent_Public_Virtual_New_Void_0;

		// Token: 0x0400322B RID: 12843
		private static readonly IntPtr NativeMethodInfoPtr_AddOnDeserialization_Internal_Virtual_New_Void_DeserializationEventHandler_0;

		// Token: 0x0400322C RID: 12844
		private static readonly IntPtr NativeMethodInfoPtr_AddOnDeserialized_Internal_Virtual_New_Void_Object_0;

		// Token: 0x0400322D RID: 12845
		private static readonly IntPtr NativeMethodInfoPtr_RaiseOnDeserializedEvent_Internal_Virtual_New_Void_Object_0;

		// Token: 0x0400322E RID: 12846
		private static readonly IntPtr NativeMethodInfoPtr_RaiseOnDeserializingEvent_Public_Void_Object_0;
	}
}
