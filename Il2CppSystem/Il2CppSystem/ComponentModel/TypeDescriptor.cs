using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.ComponentModel.Design;
using Il2CppSystem.Diagnostics;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002ED RID: 749
	public sealed class TypeDescriptor : Object
	{
		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x06002B95 RID: 11157 RVA: 0x000DAE0C File Offset: 0x000D900C
		public unsafe static Type ComObjectType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613706, XrefRangeEnd = 613712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_get_ComObjectType_Public_Static_get_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x06002B96 RID: 11158 RVA: 0x000DAE54 File Offset: 0x000D9054
		public unsafe static Type InterfaceType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613712, XrefRangeEnd = 613718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_get_InterfaceType_Public_Static_get_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x06002B97 RID: 11159 RVA: 0x000DAE9C File Offset: 0x000D909C
		public unsafe static int MetadataVersion
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613718, XrefRangeEnd = 613722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_get_MetadataVersion_Internal_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B98 RID: 11160 RVA: 0x000DAEE0 File Offset: 0x000D90E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 613748, RefRangeEnd = 613749, XrefRangeStart = 613722, XrefRangeEnd = 613748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddProvider(TypeDescriptionProvider provider, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_AddProvider_Public_Static_Void_TypeDescriptionProvider_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B99 RID: 11161 RVA: 0x000DAF44 File Offset: 0x000D9144
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 613833, RefRangeEnd = 613835, XrefRangeStart = 613749, XrefRangeEnd = 613833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckDefaultProvider(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_CheckDefaultProvider_Private_Static_Void_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B9A RID: 11162 RVA: 0x000DAF90 File Offset: 0x000D9190
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 613858, RefRangeEnd = 613859, XrefRangeStart = 613835, XrefRangeEnd = 613858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object CreateInstance(IServiceProvider provider, Type objectType, Il2CppReferenceArray<Type> argTypes, Il2CppReferenceArray<Object> args)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argTypes);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_CreateInstance_Public_Static_Object_IServiceProvider_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002B9B RID: 11163 RVA: 0x000DB038 File Offset: 0x000D9238
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613859, XrefRangeEnd = 613882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ArrayList FilterMembers(IList members, Il2CppReferenceArray<Attribute> attributes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(members);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_FilterMembers_Private_Static_ArrayList_IList_Il2CppReferenceArray_1_Attribute_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
		}

		// Token: 0x06002B9C RID: 11164 RVA: 0x000DB0B0 File Offset: 0x000D92B0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 613930, RefRangeEnd = 613934, XrefRangeStart = 613882, XrefRangeEnd = 613930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object GetAssociation(Type type, Object primary)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(primary);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_GetAssociation_Public_Static_Object_Type_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002B9D RID: 11165 RVA: 0x000DB128 File Offset: 0x000D9328
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 613951, RefRangeEnd = 613956, XrefRangeStart = 613934, XrefRangeEnd = 613951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AttributeCollection GetAttributes(Type componentType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(componentType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_GetAttributes_Public_Static_AttributeCollection_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AttributeCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06002B9E RID: 11166 RVA: 0x000DB188 File Offset: 0x000D9388
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613956, XrefRangeEnd = 613960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AttributeCollection GetAttributes(Object component)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_GetAttributes_Public_Static_AttributeCollection_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AttributeCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06002B9F RID: 11167 RVA: 0x000DB1E8 File Offset: 0x000D93E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 614006, RefRangeEnd = 614008, XrefRangeStart = 613960, XrefRangeEnd = 614006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AttributeCollection GetAttributes(Object component, bool noCustomTypeDesc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref noCustomTypeDesc;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_GetAttributes_Public_Static_AttributeCollection_Object_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AttributeCollection>(intPtr3) : null;
		}

		// Token: 0x06002BA0 RID: 11168 RVA: 0x000DB25C File Offset: 0x000D945C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 614016, RefRangeEnd = 614021, XrefRangeStart = 614008, XrefRangeEnd = 614016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IDictionary GetCache(Object instance)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_GetCache_Internal_Static_IDictionary_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary>(intPtr3) : null;
			}
		}

		// Token: 0x06002BA1 RID: 11169 RVA: 0x000DB2BC File Offset: 0x000D94BC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 614031, RefRangeEnd = 614035, XrefRangeStart = 614021, XrefRangeEnd = 614031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeConverter GetConverter(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_GetConverter_Public_Static_TypeConverter_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeConverter>(intPtr3) : null;
			}
		}

		// Token: 0x06002BA2 RID: 11170 RVA: 0x000DB31C File Offset: 0x000D951C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 614054, RefRangeEnd = 614056, XrefRangeStart = 614035, XrefRangeEnd = 614054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ICustomTypeDescriptor GetDescriptor(Type type, string typeName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(typeName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_GetDescriptor_Internal_Static_ICustomTypeDescriptor_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICustomTypeDescriptor>(intPtr3) : null;
		}

		// Token: 0x06002BA3 RID: 11171 RVA: 0x000DB394 File Offset: 0x000D9594
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 614076, RefRangeEnd = 614078, XrefRangeStart = 614056, XrefRangeEnd = 614076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ICustomTypeDescriptor GetDescriptor(Object component, bool noCustomTypeDesc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref noCustomTypeDesc;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_GetDescriptor_Internal_Static_ICustomTypeDescriptor_Object_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICustomTypeDescriptor>(intPtr3) : null;
		}

		// Token: 0x06002BA4 RID: 11172 RVA: 0x000DB408 File Offset: 0x000D9608
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 614093, RefRangeEnd = 614097, XrefRangeStart = 614078, XrefRangeEnd = 614093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ICustomTypeDescriptor GetExtendedDescriptor(Object component)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_GetExtendedDescriptor_Internal_Static_ICustomTypeDescriptor_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICustomTypeDescriptor>(intPtr3) : null;
			}
		}

		// Token: 0x06002BA5 RID: 11173 RVA: 0x000DB468 File Offset: 0x000D9668
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 614097, XrefRangeEnd = 614131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetExtenderCollisionSuffix(MemberDescriptor member)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_GetExtenderCollisionSuffix_Private_Static_String_MemberDescriptor_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002BA6 RID: 11174 RVA: 0x000DB4BC File Offset: 0x000D96BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 614145, RefRangeEnd = 614146, XrefRangeStart = 614131, XrefRangeEnd = 614145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetNodeForBaseType(Type searchType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(searchType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_GetNodeForBaseType_Private_Static_Type_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06002BA7 RID: 11175 RVA: 0x000DB51C File Offset: 0x000D971C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 614153, RefRangeEnd = 614158, XrefRangeStart = 614146, XrefRangeEnd = 614153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PropertyDescriptorCollection GetProperties(Object component)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_GetProperties_Public_Static_PropertyDescriptorCollection_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06002BA8 RID: 11176 RVA: 0x000DB57C File Offset: 0x000D977C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 614158, XrefRangeEnd = 614162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PropertyDescriptorCollection GetProperties(Object component, bool noCustomTypeDesc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref noCustomTypeDesc;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_GetProperties_Public_Static_PropertyDescriptorCollection_Object_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
		}

		// Token: 0x06002BA9 RID: 11177 RVA: 0x000DB5F0 File Offset: 0x000D97F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 614169, RefRangeEnd = 614171, XrefRangeStart = 614162, XrefRangeEnd = 614169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PropertyDescriptorCollection GetProperties(Object component, Il2CppReferenceArray<Attribute> attributes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_GetProperties_Public_Static_PropertyDescriptorCollection_Object_Il2CppReferenceArray_1_Attribute_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
		}

		// Token: 0x06002BAA RID: 11178 RVA: 0x000DB668 File Offset: 0x000D9868
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 614171, XrefRangeEnd = 614175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PropertyDescriptorCollection GetProperties(Object component, Il2CppReferenceArray<Attribute> attributes, bool noCustomTypeDesc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref noCustomTypeDesc;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_GetProperties_Public_Static_PropertyDescriptorCollection_Object_Il2CppReferenceArray_1_Attribute_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
		}

		// Token: 0x06002BAB RID: 11179 RVA: 0x000DB6F4 File Offset: 0x000D98F4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 614236, RefRangeEnd = 614241, XrefRangeStart = 614175, XrefRangeEnd = 614236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PropertyDescriptorCollection GetPropertiesImpl(Object component, Il2CppReferenceArray<Attribute> attributes, bool noCustomTypeDesc, bool noAttributes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref noCustomTypeDesc;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref noAttributes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_GetPropertiesImpl_Private_Static_PropertyDescriptorCollection_Object_Il2CppReferenceArray_1_Attribute_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
		}

		// Token: 0x06002BAC RID: 11180 RVA: 0x000DB790 File Offset: 0x000D9990
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 614245, RefRangeEnd = 614252, XrefRangeStart = 614241, XrefRangeEnd = 614245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeDescriptionProvider GetProviderRecursive(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_GetProviderRecursive_Internal_Static_TypeDescriptionProvider_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeDescriptionProvider>(intPtr3) : null;
			}
		}

		// Token: 0x06002BAD RID: 11181 RVA: 0x000DB7F0 File Offset: 0x000D99F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 614272, RefRangeEnd = 614274, XrefRangeStart = 614252, XrefRangeEnd = 614272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetReflectionType(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_GetReflectionType_Public_Static_Type_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06002BAE RID: 11182 RVA: 0x000DB850 File Offset: 0x000D9A50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 614274, XrefRangeEnd = 614278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeDescriptor.TypeDescriptionNode NodeFor(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_NodeFor_Private_Static_TypeDescriptionNode_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeDescriptor.TypeDescriptionNode>(intPtr3) : null;
			}
		}

		// Token: 0x06002BAF RID: 11183 RVA: 0x000DB8B0 File Offset: 0x000D9AB0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 614347, RefRangeEnd = 614354, XrefRangeStart = 614278, XrefRangeEnd = 614347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeDescriptor.TypeDescriptionNode NodeFor(Type type, bool createDelegator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref createDelegator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_NodeFor_Private_Static_TypeDescriptionNode_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeDescriptor.TypeDescriptionNode>(intPtr3) : null;
		}

		// Token: 0x06002BB0 RID: 11184 RVA: 0x000DB924 File Offset: 0x000D9B24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 614354, XrefRangeEnd = 614358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeDescriptor.TypeDescriptionNode NodeFor(Object instance)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_NodeFor_Private_Static_TypeDescriptionNode_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeDescriptor.TypeDescriptionNode>(intPtr3) : null;
			}
		}

		// Token: 0x06002BB1 RID: 11185 RVA: 0x000DB984 File Offset: 0x000D9B84
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 614382, RefRangeEnd = 614386, XrefRangeStart = 614358, XrefRangeEnd = 614382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeDescriptor.TypeDescriptionNode NodeFor(Object instance, bool createDelegator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref createDelegator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_NodeFor_Private_Static_TypeDescriptionNode_Object_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeDescriptor.TypeDescriptionNode>(intPtr3) : null;
		}

		// Token: 0x06002BB2 RID: 11186 RVA: 0x000DB9F8 File Offset: 0x000D9BF8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 614411, RefRangeEnd = 614413, XrefRangeStart = 614386, XrefRangeEnd = 614411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ICollection PipelineAttributeFilter(int pipelineType, ICollection members, Il2CppReferenceArray<Attribute> filter, Object instance, IDictionary cache)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pipelineType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(members);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(filter);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cache);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_PipelineAttributeFilter_Private_Static_ICollection_Int32_ICollection_Il2CppReferenceArray_1_Attribute_Object_IDictionary_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr3) : null;
		}

		// Token: 0x06002BB3 RID: 11187 RVA: 0x000DBAB4 File Offset: 0x000D9CB4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 614676, RefRangeEnd = 614680, XrefRangeStart = 614413, XrefRangeEnd = 614676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ICollection PipelineFilter(int pipelineType, ICollection members, Object instance, IDictionary cache)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pipelineType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(members);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cache);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_PipelineFilter_Private_Static_ICollection_Int32_ICollection_Object_IDictionary_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr3) : null;
		}

		// Token: 0x06002BB4 RID: 11188 RVA: 0x000DBB58 File Offset: 0x000D9D58
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 614733, RefRangeEnd = 614735, XrefRangeStart = 614680, XrefRangeEnd = 614733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ICollection PipelineInitialize(int pipelineType, ICollection members, IDictionary cache)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pipelineType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(members);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cache);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_PipelineInitialize_Private_Static_ICollection_Int32_ICollection_IDictionary_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr3) : null;
		}

		// Token: 0x06002BB5 RID: 11189 RVA: 0x000DBBE4 File Offset: 0x000D9DE4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 614868, RefRangeEnd = 614872, XrefRangeStart = 614735, XrefRangeEnd = 614868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ICollection PipelineMerge(int pipelineType, ICollection primary, ICollection secondary, Object instance, IDictionary cache)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pipelineType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(primary);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(secondary);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cache);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_PipelineMerge_Private_Static_ICollection_Int32_ICollection_ICollection_Object_IDictionary_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr3) : null;
		}

		// Token: 0x06002BB6 RID: 11190 RVA: 0x000DBCA0 File Offset: 0x000D9EA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 614872, XrefRangeEnd = 614881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RaiseRefresh(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_RaiseRefresh_Private_Static_Void_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002BB7 RID: 11191 RVA: 0x000DBCEC File Offset: 0x000D9EEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 614945, RefRangeEnd = 614946, XrefRangeStart = 614881, XrefRangeEnd = 614945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Refresh(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_Refresh_Public_Static_Void_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002BB8 RID: 11192 RVA: 0x000DBD38 File Offset: 0x000D9F38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 614947, RefRangeEnd = 614948, XrefRangeStart = 614946, XrefRangeEnd = 614947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ShouldHideMember(MemberDescriptor member, Attribute attribute)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attribute);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_ShouldHideMember_Private_Static_Boolean_MemberDescriptor_Attribute_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002BB9 RID: 11193 RVA: 0x000DBDA8 File Offset: 0x000D9FA8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 615040, RefRangeEnd = 615044, XrefRangeStart = 614948, XrefRangeEnd = 615040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SortDescriptorArray(IList infos)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(infos);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.NativeMethodInfoPtr_SortDescriptorArray_Public_Static_Void_IList_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002BBA RID: 11194 RVA: 0x000DBDF4 File Offset: 0x000D9FF4
		// Note: this type is marked as 'beforefieldinit'.
		static TypeDescriptor()
		{
			Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "TypeDescriptor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr);
			TypeDescriptor.NativeFieldInfoPtr__providerTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, "_providerTable");
			TypeDescriptor.NativeFieldInfoPtr__providerTypeTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, "_providerTypeTable");
			TypeDescriptor.NativeFieldInfoPtr__defaultProviders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, "_defaultProviders");
			TypeDescriptor.NativeFieldInfoPtr__associationTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, "_associationTable");
			TypeDescriptor.NativeFieldInfoPtr__metadataVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, "_metadataVersion");
			TypeDescriptor.NativeFieldInfoPtr__collisionIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, "_collisionIndex");
			TypeDescriptor.NativeFieldInfoPtr_TraceDescriptor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, "TraceDescriptor");
			TypeDescriptor.NativeFieldInfoPtr__pipelineInitializeKeys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, "_pipelineInitializeKeys");
			TypeDescriptor.NativeFieldInfoPtr__pipelineMergeKeys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, "_pipelineMergeKeys");
			TypeDescriptor.NativeFieldInfoPtr__pipelineFilterKeys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, "_pipelineFilterKeys");
			TypeDescriptor.NativeFieldInfoPtr__pipelineAttributeFilterKeys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, "_pipelineAttributeFilterKeys");
			TypeDescriptor.NativeFieldInfoPtr__internalSyncObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, "_internalSyncObject");
			TypeDescriptor.NativeFieldInfoPtr_Refreshed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, "Refreshed");
			TypeDescriptor.NativeMethodInfoPtr_get_ComObjectType_Public_Static_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668542);
			TypeDescriptor.NativeMethodInfoPtr_get_InterfaceType_Public_Static_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668543);
			TypeDescriptor.NativeMethodInfoPtr_get_MetadataVersion_Internal_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668544);
			TypeDescriptor.NativeMethodInfoPtr_AddProvider_Public_Static_Void_TypeDescriptionProvider_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668545);
			TypeDescriptor.NativeMethodInfoPtr_CheckDefaultProvider_Private_Static_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668546);
			TypeDescriptor.NativeMethodInfoPtr_CreateInstance_Public_Static_Object_IServiceProvider_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668547);
			TypeDescriptor.NativeMethodInfoPtr_FilterMembers_Private_Static_ArrayList_IList_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668548);
			TypeDescriptor.NativeMethodInfoPtr_GetAssociation_Public_Static_Object_Type_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668549);
			TypeDescriptor.NativeMethodInfoPtr_GetAttributes_Public_Static_AttributeCollection_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668550);
			TypeDescriptor.NativeMethodInfoPtr_GetAttributes_Public_Static_AttributeCollection_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668551);
			TypeDescriptor.NativeMethodInfoPtr_GetAttributes_Public_Static_AttributeCollection_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668552);
			TypeDescriptor.NativeMethodInfoPtr_GetCache_Internal_Static_IDictionary_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668553);
			TypeDescriptor.NativeMethodInfoPtr_GetConverter_Public_Static_TypeConverter_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668554);
			TypeDescriptor.NativeMethodInfoPtr_GetDescriptor_Internal_Static_ICustomTypeDescriptor_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668555);
			TypeDescriptor.NativeMethodInfoPtr_GetDescriptor_Internal_Static_ICustomTypeDescriptor_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668556);
			TypeDescriptor.NativeMethodInfoPtr_GetExtendedDescriptor_Internal_Static_ICustomTypeDescriptor_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668557);
			TypeDescriptor.NativeMethodInfoPtr_GetExtenderCollisionSuffix_Private_Static_String_MemberDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668558);
			TypeDescriptor.NativeMethodInfoPtr_GetNodeForBaseType_Private_Static_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668559);
			TypeDescriptor.NativeMethodInfoPtr_GetProperties_Public_Static_PropertyDescriptorCollection_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668560);
			TypeDescriptor.NativeMethodInfoPtr_GetProperties_Public_Static_PropertyDescriptorCollection_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668561);
			TypeDescriptor.NativeMethodInfoPtr_GetProperties_Public_Static_PropertyDescriptorCollection_Object_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668562);
			TypeDescriptor.NativeMethodInfoPtr_GetProperties_Public_Static_PropertyDescriptorCollection_Object_Il2CppReferenceArray_1_Attribute_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668563);
			TypeDescriptor.NativeMethodInfoPtr_GetPropertiesImpl_Private_Static_PropertyDescriptorCollection_Object_Il2CppReferenceArray_1_Attribute_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668564);
			TypeDescriptor.NativeMethodInfoPtr_GetProviderRecursive_Internal_Static_TypeDescriptionProvider_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668565);
			TypeDescriptor.NativeMethodInfoPtr_GetReflectionType_Public_Static_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668566);
			TypeDescriptor.NativeMethodInfoPtr_NodeFor_Private_Static_TypeDescriptionNode_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668567);
			TypeDescriptor.NativeMethodInfoPtr_NodeFor_Private_Static_TypeDescriptionNode_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668568);
			TypeDescriptor.NativeMethodInfoPtr_NodeFor_Private_Static_TypeDescriptionNode_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668569);
			TypeDescriptor.NativeMethodInfoPtr_NodeFor_Private_Static_TypeDescriptionNode_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668570);
			TypeDescriptor.NativeMethodInfoPtr_PipelineAttributeFilter_Private_Static_ICollection_Int32_ICollection_Il2CppReferenceArray_1_Attribute_Object_IDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668571);
			TypeDescriptor.NativeMethodInfoPtr_PipelineFilter_Private_Static_ICollection_Int32_ICollection_Object_IDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668572);
			TypeDescriptor.NativeMethodInfoPtr_PipelineInitialize_Private_Static_ICollection_Int32_ICollection_IDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668573);
			TypeDescriptor.NativeMethodInfoPtr_PipelineMerge_Private_Static_ICollection_Int32_ICollection_ICollection_Object_IDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668574);
			TypeDescriptor.NativeMethodInfoPtr_RaiseRefresh_Private_Static_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668575);
			TypeDescriptor.NativeMethodInfoPtr_Refresh_Public_Static_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668576);
			TypeDescriptor.NativeMethodInfoPtr_ShouldHideMember_Private_Static_Boolean_MemberDescriptor_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668577);
			TypeDescriptor.NativeMethodInfoPtr_SortDescriptorArray_Public_Static_Void_IList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, 100668578);
		}

		// Token: 0x06002BBB RID: 11195 RVA: 0x0000257C File Offset: 0x0000077C
		public TypeDescriptor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x06002BBC RID: 11196 RVA: 0x000DC20C File Offset: 0x000DA40C
		// (set) Token: 0x06002BBD RID: 11197 RVA: 0x000DC237 File Offset: 0x000DA437
		public unsafe static WeakHashtable _providerTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeDescriptor.NativeFieldInfoPtr__providerTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeakHashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeDescriptor.NativeFieldInfoPtr__providerTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06002BBE RID: 11198 RVA: 0x000DC24C File Offset: 0x000DA44C
		// (set) Token: 0x06002BBF RID: 11199 RVA: 0x000DC277 File Offset: 0x000DA477
		public unsafe static Hashtable _providerTypeTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeDescriptor.NativeFieldInfoPtr__providerTypeTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeDescriptor.NativeFieldInfoPtr__providerTypeTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x06002BC0 RID: 11200 RVA: 0x000DC28C File Offset: 0x000DA48C
		// (set) Token: 0x06002BC1 RID: 11201 RVA: 0x000DC2B7 File Offset: 0x000DA4B7
		public unsafe static Hashtable _defaultProviders
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeDescriptor.NativeFieldInfoPtr__defaultProviders, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeDescriptor.NativeFieldInfoPtr__defaultProviders, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x06002BC2 RID: 11202 RVA: 0x000DC2CC File Offset: 0x000DA4CC
		// (set) Token: 0x06002BC3 RID: 11203 RVA: 0x000DC2F7 File Offset: 0x000DA4F7
		public unsafe static WeakHashtable _associationTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeDescriptor.NativeFieldInfoPtr__associationTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeakHashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeDescriptor.NativeFieldInfoPtr__associationTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x06002BC4 RID: 11204 RVA: 0x000DC30C File Offset: 0x000DA50C
		// (set) Token: 0x06002BC5 RID: 11205 RVA: 0x000DC32A File Offset: 0x000DA52A
		public unsafe static int _metadataVersion
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TypeDescriptor.NativeFieldInfoPtr__metadataVersion, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeDescriptor.NativeFieldInfoPtr__metadataVersion, (void*)(&value));
			}
		}

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x06002BC6 RID: 11206 RVA: 0x000DC33C File Offset: 0x000DA53C
		// (set) Token: 0x06002BC7 RID: 11207 RVA: 0x000DC35A File Offset: 0x000DA55A
		public unsafe static int _collisionIndex
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TypeDescriptor.NativeFieldInfoPtr__collisionIndex, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeDescriptor.NativeFieldInfoPtr__collisionIndex, (void*)(&value));
			}
		}

		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x06002BC8 RID: 11208 RVA: 0x000DC36C File Offset: 0x000DA56C
		// (set) Token: 0x06002BC9 RID: 11209 RVA: 0x000DC397 File Offset: 0x000DA597
		public unsafe static BooleanSwitch TraceDescriptor
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeDescriptor.NativeFieldInfoPtr_TraceDescriptor, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BooleanSwitch>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeDescriptor.NativeFieldInfoPtr_TraceDescriptor, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x06002BCA RID: 11210 RVA: 0x000DC3AC File Offset: 0x000DA5AC
		// (set) Token: 0x06002BCB RID: 11211 RVA: 0x000DC3D7 File Offset: 0x000DA5D7
		public unsafe static Il2CppStructArray<Guid> _pipelineInitializeKeys
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeDescriptor.NativeFieldInfoPtr__pipelineInitializeKeys, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Guid>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeDescriptor.NativeFieldInfoPtr__pipelineInitializeKeys, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x06002BCC RID: 11212 RVA: 0x000DC3EC File Offset: 0x000DA5EC
		// (set) Token: 0x06002BCD RID: 11213 RVA: 0x000DC417 File Offset: 0x000DA617
		public unsafe static Il2CppStructArray<Guid> _pipelineMergeKeys
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeDescriptor.NativeFieldInfoPtr__pipelineMergeKeys, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Guid>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeDescriptor.NativeFieldInfoPtr__pipelineMergeKeys, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x06002BCE RID: 11214 RVA: 0x000DC42C File Offset: 0x000DA62C
		// (set) Token: 0x06002BCF RID: 11215 RVA: 0x000DC457 File Offset: 0x000DA657
		public unsafe static Il2CppStructArray<Guid> _pipelineFilterKeys
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeDescriptor.NativeFieldInfoPtr__pipelineFilterKeys, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Guid>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeDescriptor.NativeFieldInfoPtr__pipelineFilterKeys, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x06002BD0 RID: 11216 RVA: 0x000DC46C File Offset: 0x000DA66C
		// (set) Token: 0x06002BD1 RID: 11217 RVA: 0x000DC497 File Offset: 0x000DA697
		public unsafe static Il2CppStructArray<Guid> _pipelineAttributeFilterKeys
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeDescriptor.NativeFieldInfoPtr__pipelineAttributeFilterKeys, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Guid>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeDescriptor.NativeFieldInfoPtr__pipelineAttributeFilterKeys, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x06002BD2 RID: 11218 RVA: 0x000DC4AC File Offset: 0x000DA6AC
		// (set) Token: 0x06002BD3 RID: 11219 RVA: 0x000DC4D7 File Offset: 0x000DA6D7
		public unsafe static Object _internalSyncObject
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeDescriptor.NativeFieldInfoPtr__internalSyncObject, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeDescriptor.NativeFieldInfoPtr__internalSyncObject, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x06002BD4 RID: 11220 RVA: 0x000DC4EC File Offset: 0x000DA6EC
		// (set) Token: 0x06002BD5 RID: 11221 RVA: 0x000DC517 File Offset: 0x000DA717
		public unsafe static RefreshEventHandler Refreshed
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeDescriptor.NativeFieldInfoPtr_Refreshed, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RefreshEventHandler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeDescriptor.NativeFieldInfoPtr_Refreshed, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002229 RID: 8745
		private static readonly IntPtr NativeFieldInfoPtr__providerTable;

		// Token: 0x0400222A RID: 8746
		private static readonly IntPtr NativeFieldInfoPtr__providerTypeTable;

		// Token: 0x0400222B RID: 8747
		private static readonly IntPtr NativeFieldInfoPtr__defaultProviders;

		// Token: 0x0400222C RID: 8748
		private static readonly IntPtr NativeFieldInfoPtr__associationTable;

		// Token: 0x0400222D RID: 8749
		private static readonly IntPtr NativeFieldInfoPtr__metadataVersion;

		// Token: 0x0400222E RID: 8750
		private static readonly IntPtr NativeFieldInfoPtr__collisionIndex;

		// Token: 0x0400222F RID: 8751
		private static readonly IntPtr NativeFieldInfoPtr_TraceDescriptor;

		// Token: 0x04002230 RID: 8752
		private static readonly IntPtr NativeFieldInfoPtr__pipelineInitializeKeys;

		// Token: 0x04002231 RID: 8753
		private static readonly IntPtr NativeFieldInfoPtr__pipelineMergeKeys;

		// Token: 0x04002232 RID: 8754
		private static readonly IntPtr NativeFieldInfoPtr__pipelineFilterKeys;

		// Token: 0x04002233 RID: 8755
		private static readonly IntPtr NativeFieldInfoPtr__pipelineAttributeFilterKeys;

		// Token: 0x04002234 RID: 8756
		private static readonly IntPtr NativeFieldInfoPtr__internalSyncObject;

		// Token: 0x04002235 RID: 8757
		private static readonly IntPtr NativeFieldInfoPtr_Refreshed;

		// Token: 0x04002236 RID: 8758
		private static readonly IntPtr NativeMethodInfoPtr_get_ComObjectType_Public_Static_get_Type_0;

		// Token: 0x04002237 RID: 8759
		private static readonly IntPtr NativeMethodInfoPtr_get_InterfaceType_Public_Static_get_Type_0;

		// Token: 0x04002238 RID: 8760
		private static readonly IntPtr NativeMethodInfoPtr_get_MetadataVersion_Internal_Static_get_Int32_0;

		// Token: 0x04002239 RID: 8761
		private static readonly IntPtr NativeMethodInfoPtr_AddProvider_Public_Static_Void_TypeDescriptionProvider_Type_0;

		// Token: 0x0400223A RID: 8762
		private static readonly IntPtr NativeMethodInfoPtr_CheckDefaultProvider_Private_Static_Void_Type_0;

		// Token: 0x0400223B RID: 8763
		private static readonly IntPtr NativeMethodInfoPtr_CreateInstance_Public_Static_Object_IServiceProvider_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_0;

		// Token: 0x0400223C RID: 8764
		private static readonly IntPtr NativeMethodInfoPtr_FilterMembers_Private_Static_ArrayList_IList_Il2CppReferenceArray_1_Attribute_0;

		// Token: 0x0400223D RID: 8765
		private static readonly IntPtr NativeMethodInfoPtr_GetAssociation_Public_Static_Object_Type_Object_0;

		// Token: 0x0400223E RID: 8766
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributes_Public_Static_AttributeCollection_Type_0;

		// Token: 0x0400223F RID: 8767
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributes_Public_Static_AttributeCollection_Object_0;

		// Token: 0x04002240 RID: 8768
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributes_Public_Static_AttributeCollection_Object_Boolean_0;

		// Token: 0x04002241 RID: 8769
		private static readonly IntPtr NativeMethodInfoPtr_GetCache_Internal_Static_IDictionary_Object_0;

		// Token: 0x04002242 RID: 8770
		private static readonly IntPtr NativeMethodInfoPtr_GetConverter_Public_Static_TypeConverter_Type_0;

		// Token: 0x04002243 RID: 8771
		private static readonly IntPtr NativeMethodInfoPtr_GetDescriptor_Internal_Static_ICustomTypeDescriptor_Type_String_0;

		// Token: 0x04002244 RID: 8772
		private static readonly IntPtr NativeMethodInfoPtr_GetDescriptor_Internal_Static_ICustomTypeDescriptor_Object_Boolean_0;

		// Token: 0x04002245 RID: 8773
		private static readonly IntPtr NativeMethodInfoPtr_GetExtendedDescriptor_Internal_Static_ICustomTypeDescriptor_Object_0;

		// Token: 0x04002246 RID: 8774
		private static readonly IntPtr NativeMethodInfoPtr_GetExtenderCollisionSuffix_Private_Static_String_MemberDescriptor_0;

		// Token: 0x04002247 RID: 8775
		private static readonly IntPtr NativeMethodInfoPtr_GetNodeForBaseType_Private_Static_Type_Type_0;

		// Token: 0x04002248 RID: 8776
		private static readonly IntPtr NativeMethodInfoPtr_GetProperties_Public_Static_PropertyDescriptorCollection_Object_0;

		// Token: 0x04002249 RID: 8777
		private static readonly IntPtr NativeMethodInfoPtr_GetProperties_Public_Static_PropertyDescriptorCollection_Object_Boolean_0;

		// Token: 0x0400224A RID: 8778
		private static readonly IntPtr NativeMethodInfoPtr_GetProperties_Public_Static_PropertyDescriptorCollection_Object_Il2CppReferenceArray_1_Attribute_0;

		// Token: 0x0400224B RID: 8779
		private static readonly IntPtr NativeMethodInfoPtr_GetProperties_Public_Static_PropertyDescriptorCollection_Object_Il2CppReferenceArray_1_Attribute_Boolean_0;

		// Token: 0x0400224C RID: 8780
		private static readonly IntPtr NativeMethodInfoPtr_GetPropertiesImpl_Private_Static_PropertyDescriptorCollection_Object_Il2CppReferenceArray_1_Attribute_Boolean_Boolean_0;

		// Token: 0x0400224D RID: 8781
		private static readonly IntPtr NativeMethodInfoPtr_GetProviderRecursive_Internal_Static_TypeDescriptionProvider_Type_0;

		// Token: 0x0400224E RID: 8782
		private static readonly IntPtr NativeMethodInfoPtr_GetReflectionType_Public_Static_Type_Type_0;

		// Token: 0x0400224F RID: 8783
		private static readonly IntPtr NativeMethodInfoPtr_NodeFor_Private_Static_TypeDescriptionNode_Type_0;

		// Token: 0x04002250 RID: 8784
		private static readonly IntPtr NativeMethodInfoPtr_NodeFor_Private_Static_TypeDescriptionNode_Type_Boolean_0;

		// Token: 0x04002251 RID: 8785
		private static readonly IntPtr NativeMethodInfoPtr_NodeFor_Private_Static_TypeDescriptionNode_Object_0;

		// Token: 0x04002252 RID: 8786
		private static readonly IntPtr NativeMethodInfoPtr_NodeFor_Private_Static_TypeDescriptionNode_Object_Boolean_0;

		// Token: 0x04002253 RID: 8787
		private static readonly IntPtr NativeMethodInfoPtr_PipelineAttributeFilter_Private_Static_ICollection_Int32_ICollection_Il2CppReferenceArray_1_Attribute_Object_IDictionary_0;

		// Token: 0x04002254 RID: 8788
		private static readonly IntPtr NativeMethodInfoPtr_PipelineFilter_Private_Static_ICollection_Int32_ICollection_Object_IDictionary_0;

		// Token: 0x04002255 RID: 8789
		private static readonly IntPtr NativeMethodInfoPtr_PipelineInitialize_Private_Static_ICollection_Int32_ICollection_IDictionary_0;

		// Token: 0x04002256 RID: 8790
		private static readonly IntPtr NativeMethodInfoPtr_PipelineMerge_Private_Static_ICollection_Int32_ICollection_ICollection_Object_IDictionary_0;

		// Token: 0x04002257 RID: 8791
		private static readonly IntPtr NativeMethodInfoPtr_RaiseRefresh_Private_Static_Void_Type_0;

		// Token: 0x04002258 RID: 8792
		private static readonly IntPtr NativeMethodInfoPtr_Refresh_Public_Static_Void_Type_0;

		// Token: 0x04002259 RID: 8793
		private static readonly IntPtr NativeMethodInfoPtr_ShouldHideMember_Private_Static_Boolean_MemberDescriptor_Attribute_0;

		// Token: 0x0400225A RID: 8794
		private static readonly IntPtr NativeMethodInfoPtr_SortDescriptorArray_Public_Static_Void_IList_0;

		// Token: 0x020002EE RID: 750
		public sealed class AttributeFilterCacheItem : Object
		{
			// Token: 0x06002BD6 RID: 11222 RVA: 0x000DC52C File Offset: 0x000DA72C
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AttributeFilterCacheItem(Il2CppReferenceArray<Attribute> filter, ICollection filteredMembers)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeDescriptor.AttributeFilterCacheItem>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(filter);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(filteredMembers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.AttributeFilterCacheItem.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_Attribute_ICollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002BD7 RID: 11223 RVA: 0x000DC5A8 File Offset: 0x000DA7A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613539, XrefRangeEnd = 613540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool IsValid(Il2CppReferenceArray<Attribute> filter)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(filter);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.AttributeFilterCacheItem.NativeMethodInfoPtr_IsValid_Internal_Boolean_Il2CppReferenceArray_1_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002BD8 RID: 11224 RVA: 0x000DC610 File Offset: 0x000DA810
			// Note: this type is marked as 'beforefieldinit'.
			static AttributeFilterCacheItem()
			{
				Il2CppClassPointerStore<TypeDescriptor.AttributeFilterCacheItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, "AttributeFilterCacheItem");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeDescriptor.AttributeFilterCacheItem>.NativeClassPtr);
				TypeDescriptor.AttributeFilterCacheItem.NativeFieldInfoPtr__filter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor.AttributeFilterCacheItem>.NativeClassPtr, "_filter");
				TypeDescriptor.AttributeFilterCacheItem.NativeFieldInfoPtr_FilteredMembers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor.AttributeFilterCacheItem>.NativeClassPtr, "FilteredMembers");
				TypeDescriptor.AttributeFilterCacheItem.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_Attribute_ICollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.AttributeFilterCacheItem>.NativeClassPtr, 100668580);
				TypeDescriptor.AttributeFilterCacheItem.NativeMethodInfoPtr_IsValid_Internal_Boolean_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.AttributeFilterCacheItem>.NativeClassPtr, 100668581);
			}

			// Token: 0x06002BD9 RID: 11225 RVA: 0x0000257C File Offset: 0x0000077C
			public AttributeFilterCacheItem(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000D93 RID: 3475
			// (get) Token: 0x06002BDA RID: 11226 RVA: 0x000DC68C File Offset: 0x000DA88C
			// (set) Token: 0x06002BDB RID: 11227 RVA: 0x000DC6C0 File Offset: 0x000DA8C0
			public unsafe Il2CppReferenceArray<Attribute> _filter
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.AttributeFilterCacheItem.NativeFieldInfoPtr__filter);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Attribute>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.AttributeFilterCacheItem.NativeFieldInfoPtr__filter), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000D94 RID: 3476
			// (get) Token: 0x06002BDC RID: 11228 RVA: 0x000DC6E8 File Offset: 0x000DA8E8
			// (set) Token: 0x06002BDD RID: 11229 RVA: 0x000DC71C File Offset: 0x000DA91C
			public unsafe ICollection FilteredMembers
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.AttributeFilterCacheItem.NativeFieldInfoPtr_FilteredMembers);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.AttributeFilterCacheItem.NativeFieldInfoPtr_FilteredMembers), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400225B RID: 8795
			private static readonly IntPtr NativeFieldInfoPtr__filter;

			// Token: 0x0400225C RID: 8796
			private static readonly IntPtr NativeFieldInfoPtr_FilteredMembers;

			// Token: 0x0400225D RID: 8797
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_Attribute_ICollection_0;

			// Token: 0x0400225E RID: 8798
			private static readonly IntPtr NativeMethodInfoPtr_IsValid_Internal_Boolean_Il2CppReferenceArray_1_Attribute_0;
		}

		// Token: 0x020002EF RID: 751
		public sealed class FilterCacheItem : Object
		{
			// Token: 0x06002BDE RID: 11230 RVA: 0x000DC744 File Offset: 0x000DA944
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FilterCacheItem(ITypeDescriptorFilterService filterService, ICollection filteredMembers)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeDescriptor.FilterCacheItem>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(filterService);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(filteredMembers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.FilterCacheItem.NativeMethodInfoPtr__ctor_Internal_Void_ITypeDescriptorFilterService_ICollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002BDF RID: 11231 RVA: 0x000DC7C0 File Offset: 0x000DA9C0
			[CallerCount(0)]
			public unsafe bool IsValid(ITypeDescriptorFilterService filterService)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(filterService);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.FilterCacheItem.NativeMethodInfoPtr_IsValid_Internal_Boolean_ITypeDescriptorFilterService_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002BE0 RID: 11232 RVA: 0x000DC828 File Offset: 0x000DAA28
			// Note: this type is marked as 'beforefieldinit'.
			static FilterCacheItem()
			{
				Il2CppClassPointerStore<TypeDescriptor.FilterCacheItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, "FilterCacheItem");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeDescriptor.FilterCacheItem>.NativeClassPtr);
				TypeDescriptor.FilterCacheItem.NativeFieldInfoPtr__filterService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor.FilterCacheItem>.NativeClassPtr, "_filterService");
				TypeDescriptor.FilterCacheItem.NativeFieldInfoPtr_FilteredMembers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor.FilterCacheItem>.NativeClassPtr, "FilteredMembers");
				TypeDescriptor.FilterCacheItem.NativeMethodInfoPtr__ctor_Internal_Void_ITypeDescriptorFilterService_ICollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.FilterCacheItem>.NativeClassPtr, 100668582);
				TypeDescriptor.FilterCacheItem.NativeMethodInfoPtr_IsValid_Internal_Boolean_ITypeDescriptorFilterService_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.FilterCacheItem>.NativeClassPtr, 100668583);
			}

			// Token: 0x06002BE1 RID: 11233 RVA: 0x0000257C File Offset: 0x0000077C
			public FilterCacheItem(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000D95 RID: 3477
			// (get) Token: 0x06002BE2 RID: 11234 RVA: 0x000DC8A4 File Offset: 0x000DAAA4
			// (set) Token: 0x06002BE3 RID: 11235 RVA: 0x000DC8D8 File Offset: 0x000DAAD8
			public unsafe ITypeDescriptorFilterService _filterService
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.FilterCacheItem.NativeFieldInfoPtr__filterService);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITypeDescriptorFilterService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.FilterCacheItem.NativeFieldInfoPtr__filterService), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000D96 RID: 3478
			// (get) Token: 0x06002BE4 RID: 11236 RVA: 0x000DC900 File Offset: 0x000DAB00
			// (set) Token: 0x06002BE5 RID: 11237 RVA: 0x000DC934 File Offset: 0x000DAB34
			public unsafe ICollection FilteredMembers
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.FilterCacheItem.NativeFieldInfoPtr_FilteredMembers);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.FilterCacheItem.NativeFieldInfoPtr_FilteredMembers), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400225F RID: 8799
			private static readonly IntPtr NativeFieldInfoPtr__filterService;

			// Token: 0x04002260 RID: 8800
			private static readonly IntPtr NativeFieldInfoPtr_FilteredMembers;

			// Token: 0x04002261 RID: 8801
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ITypeDescriptorFilterService_ICollection_0;

			// Token: 0x04002262 RID: 8802
			private static readonly IntPtr NativeMethodInfoPtr_IsValid_Internal_Boolean_ITypeDescriptorFilterService_0;
		}

		// Token: 0x020002F0 RID: 752
		public class IUnimplemented : Il2CppObjectBase
		{
			// Token: 0x06002BE6 RID: 11238 RVA: 0x000DC959 File Offset: 0x000DAB59
			// Note: this type is marked as 'beforefieldinit'.
			static IUnimplemented()
			{
				Il2CppClassPointerStore<TypeDescriptor.IUnimplemented>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, "IUnimplemented");
			}

			// Token: 0x06002BE7 RID: 11239 RVA: 0x00014B1A File Offset: 0x00012D1A
			public IUnimplemented(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020002F1 RID: 753
		public sealed class MemberDescriptorComparer : Object
		{
			// Token: 0x06002BE8 RID: 11240 RVA: 0x000DC970 File Offset: 0x000DAB70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613540, XrefRangeEnd = 613548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int Compare(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.MemberDescriptorComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002BE9 RID: 11241 RVA: 0x000DC9F0 File Offset: 0x000DABF0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MemberDescriptorComparer()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeDescriptor.MemberDescriptorComparer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.MemberDescriptorComparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002BEA RID: 11242 RVA: 0x000DCA3C File Offset: 0x000DAC3C
			// Note: this type is marked as 'beforefieldinit'.
			static MemberDescriptorComparer()
			{
				Il2CppClassPointerStore<TypeDescriptor.MemberDescriptorComparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, "MemberDescriptorComparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeDescriptor.MemberDescriptorComparer>.NativeClassPtr);
				TypeDescriptor.MemberDescriptorComparer.NativeFieldInfoPtr_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor.MemberDescriptorComparer>.NativeClassPtr, "Instance");
				TypeDescriptor.MemberDescriptorComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.MemberDescriptorComparer>.NativeClassPtr, 100668584);
				TypeDescriptor.MemberDescriptorComparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.MemberDescriptorComparer>.NativeClassPtr, 100668585);
			}

			// Token: 0x06002BEB RID: 11243 RVA: 0x0000257C File Offset: 0x0000077C
			public MemberDescriptorComparer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000D97 RID: 3479
			// (get) Token: 0x06002BEC RID: 11244 RVA: 0x000DCAA4 File Offset: 0x000DACA4
			// (set) Token: 0x06002BED RID: 11245 RVA: 0x000DCACF File Offset: 0x000DACCF
			public unsafe static TypeDescriptor.MemberDescriptorComparer Instance
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TypeDescriptor.MemberDescriptorComparer.NativeFieldInfoPtr_Instance, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeDescriptor.MemberDescriptorComparer>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TypeDescriptor.MemberDescriptorComparer.NativeFieldInfoPtr_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002263 RID: 8803
			private static readonly IntPtr NativeFieldInfoPtr_Instance;

			// Token: 0x04002264 RID: 8804
			private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_Object_Object_0;

			// Token: 0x04002265 RID: 8805
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002F2 RID: 754
		public sealed class MergedTypeDescriptor : Object
		{
			// Token: 0x06002BEE RID: 11246 RVA: 0x000DCAE4 File Offset: 0x000DACE4
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MergedTypeDescriptor(ICustomTypeDescriptor primary, ICustomTypeDescriptor secondary)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeDescriptor.MergedTypeDescriptor>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(primary);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(secondary);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.MergedTypeDescriptor.NativeMethodInfoPtr__ctor_Internal_Void_ICustomTypeDescriptor_ICustomTypeDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002BEF RID: 11247 RVA: 0x000DCB60 File Offset: 0x000DAD60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613548, XrefRangeEnd = 613553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AttributeCollection System_ComponentModel_ICustomTypeDescriptor_GetAttributes()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.MergedTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetAttributes_Private_Virtual_Final_New_AttributeCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AttributeCollection>(intPtr3) : null;
			}

			// Token: 0x06002BF0 RID: 11248 RVA: 0x000DCBB8 File Offset: 0x000DADB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613553, XrefRangeEnd = 613558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TypeConverter System_ComponentModel_ICustomTypeDescriptor_GetConverter()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.MergedTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetConverter_Private_Virtual_Final_New_TypeConverter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeConverter>(intPtr3) : null;
			}

			// Token: 0x06002BF1 RID: 11249 RVA: 0x000DCC10 File Offset: 0x000DAE10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613558, XrefRangeEnd = 613563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PropertyDescriptorCollection System_ComponentModel_ICustomTypeDescriptor_GetProperties()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.MergedTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
			}

			// Token: 0x06002BF2 RID: 11250 RVA: 0x000DCC68 File Offset: 0x000DAE68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613563, XrefRangeEnd = 613568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PropertyDescriptorCollection System_ComponentModel_ICustomTypeDescriptor_GetProperties(Il2CppReferenceArray<Attribute> attributes)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributes);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.MergedTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_Il2CppReferenceArray_1_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
				}
			}

			// Token: 0x06002BF3 RID: 11251 RVA: 0x000DCCD8 File Offset: 0x000DAED8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613568, XrefRangeEnd = 613573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object System_ComponentModel_ICustomTypeDescriptor_GetPropertyOwner(PropertyDescriptor pd)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pd);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.MergedTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetPropertyOwner_Private_Virtual_Final_New_Object_PropertyDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06002BF4 RID: 11252 RVA: 0x000DCD48 File Offset: 0x000DAF48
			// Note: this type is marked as 'beforefieldinit'.
			static MergedTypeDescriptor()
			{
				Il2CppClassPointerStore<TypeDescriptor.MergedTypeDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, "MergedTypeDescriptor");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeDescriptor.MergedTypeDescriptor>.NativeClassPtr);
				TypeDescriptor.MergedTypeDescriptor.NativeFieldInfoPtr__primary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor.MergedTypeDescriptor>.NativeClassPtr, "_primary");
				TypeDescriptor.MergedTypeDescriptor.NativeFieldInfoPtr__secondary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor.MergedTypeDescriptor>.NativeClassPtr, "_secondary");
				TypeDescriptor.MergedTypeDescriptor.NativeMethodInfoPtr__ctor_Internal_Void_ICustomTypeDescriptor_ICustomTypeDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.MergedTypeDescriptor>.NativeClassPtr, 100668587);
				TypeDescriptor.MergedTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetAttributes_Private_Virtual_Final_New_AttributeCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.MergedTypeDescriptor>.NativeClassPtr, 100668588);
				TypeDescriptor.MergedTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetConverter_Private_Virtual_Final_New_TypeConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.MergedTypeDescriptor>.NativeClassPtr, 100668589);
				TypeDescriptor.MergedTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.MergedTypeDescriptor>.NativeClassPtr, 100668590);
				TypeDescriptor.MergedTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.MergedTypeDescriptor>.NativeClassPtr, 100668591);
				TypeDescriptor.MergedTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetPropertyOwner_Private_Virtual_Final_New_Object_PropertyDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.MergedTypeDescriptor>.NativeClassPtr, 100668592);
			}

			// Token: 0x06002BF5 RID: 11253 RVA: 0x0000257C File Offset: 0x0000077C
			public MergedTypeDescriptor(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000D98 RID: 3480
			// (get) Token: 0x06002BF6 RID: 11254 RVA: 0x000DCE14 File Offset: 0x000DB014
			// (set) Token: 0x06002BF7 RID: 11255 RVA: 0x000DCE48 File Offset: 0x000DB048
			public unsafe ICustomTypeDescriptor _primary
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.MergedTypeDescriptor.NativeFieldInfoPtr__primary);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICustomTypeDescriptor>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.MergedTypeDescriptor.NativeFieldInfoPtr__primary), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000D99 RID: 3481
			// (get) Token: 0x06002BF8 RID: 11256 RVA: 0x000DCE70 File Offset: 0x000DB070
			// (set) Token: 0x06002BF9 RID: 11257 RVA: 0x000DCEA4 File Offset: 0x000DB0A4
			public unsafe ICustomTypeDescriptor _secondary
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.MergedTypeDescriptor.NativeFieldInfoPtr__secondary);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICustomTypeDescriptor>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.MergedTypeDescriptor.NativeFieldInfoPtr__secondary), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002266 RID: 8806
			private static readonly IntPtr NativeFieldInfoPtr__primary;

			// Token: 0x04002267 RID: 8807
			private static readonly IntPtr NativeFieldInfoPtr__secondary;

			// Token: 0x04002268 RID: 8808
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ICustomTypeDescriptor_ICustomTypeDescriptor_0;

			// Token: 0x04002269 RID: 8809
			private static readonly IntPtr NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetAttributes_Private_Virtual_Final_New_AttributeCollection_0;

			// Token: 0x0400226A RID: 8810
			private static readonly IntPtr NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetConverter_Private_Virtual_Final_New_TypeConverter_0;

			// Token: 0x0400226B RID: 8811
			private static readonly IntPtr NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_0;

			// Token: 0x0400226C RID: 8812
			private static readonly IntPtr NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_Il2CppReferenceArray_1_Attribute_0;

			// Token: 0x0400226D RID: 8813
			private static readonly IntPtr NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetPropertyOwner_Private_Virtual_Final_New_Object_PropertyDescriptor_0;
		}

		// Token: 0x020002F3 RID: 755
		public sealed class TypeDescriptionNode : TypeDescriptionProvider
		{
			// Token: 0x06002BFA RID: 11258 RVA: 0x000DCECC File Offset: 0x000DB0CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613634, XrefRangeEnd = 613636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TypeDescriptionNode(TypeDescriptionProvider provider)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.TypeDescriptionNode.NativeMethodInfoPtr__ctor_Internal_Void_TypeDescriptionProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002BFB RID: 11259 RVA: 0x000DCF30 File Offset: 0x000DB130
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613636, XrefRangeEnd = 613663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Object CreateInstance(IServiceProvider provider, Type objectType, Il2CppReferenceArray<Type> argTypes, Il2CppReferenceArray<Object> args)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argTypes);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.TypeDescriptionNode.NativeMethodInfoPtr_CreateInstance_Public_Virtual_Object_IServiceProvider_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06002BFC RID: 11260 RVA: 0x000DCFE8 File Offset: 0x000DB1E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613663, XrefRangeEnd = 613671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override IDictionary GetCache(Object instance)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.TypeDescriptionNode.NativeMethodInfoPtr_GetCache_Public_Virtual_IDictionary_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary>(intPtr3) : null;
				}
			}

			// Token: 0x06002BFD RID: 11261 RVA: 0x000DD058 File Offset: 0x000DB258
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613671, XrefRangeEnd = 613676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override ICustomTypeDescriptor GetExtendedTypeDescriptor(Object instance)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.TypeDescriptionNode.NativeMethodInfoPtr_GetExtendedTypeDescriptor_Public_Virtual_ICustomTypeDescriptor_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICustomTypeDescriptor>(intPtr3) : null;
				}
			}

			// Token: 0x06002BFE RID: 11262 RVA: 0x000DD0C8 File Offset: 0x000DB2C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613676, XrefRangeEnd = 613684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Il2CppReferenceArray<IExtenderProvider> GetExtenderProviders(Object instance)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.TypeDescriptionNode.NativeMethodInfoPtr_GetExtenderProviders_FamOrAssem_Virtual_Il2CppReferenceArray_1_IExtenderProvider_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IExtenderProvider>>(intPtr3) : null;
				}
			}

			// Token: 0x06002BFF RID: 11263 RVA: 0x000DD138 File Offset: 0x000DB338
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613684, XrefRangeEnd = 613696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Type GetReflectionType(Type objectType, Object instance)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.TypeDescriptionNode.NativeMethodInfoPtr_GetReflectionType_Public_Virtual_Type_Type_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}

			// Token: 0x06002C00 RID: 11264 RVA: 0x000DD1C0 File Offset: 0x000DB3C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613696, XrefRangeEnd = 613706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override ICustomTypeDescriptor GetTypeDescriptor(Type objectType, Object instance)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.TypeDescriptionNode.NativeMethodInfoPtr_GetTypeDescriptor_Public_Virtual_ICustomTypeDescriptor_Type_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICustomTypeDescriptor>(intPtr3) : null;
			}

			// Token: 0x06002C01 RID: 11265 RVA: 0x000DD248 File Offset: 0x000DB448
			// Note: this type is marked as 'beforefieldinit'.
			static TypeDescriptionNode()
			{
				Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, "TypeDescriptionNode");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode>.NativeClassPtr);
				TypeDescriptor.TypeDescriptionNode.NativeFieldInfoPtr_Next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode>.NativeClassPtr, "Next");
				TypeDescriptor.TypeDescriptionNode.NativeFieldInfoPtr_Provider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode>.NativeClassPtr, "Provider");
				TypeDescriptor.TypeDescriptionNode.NativeMethodInfoPtr__ctor_Internal_Void_TypeDescriptionProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode>.NativeClassPtr, 100668593);
				TypeDescriptor.TypeDescriptionNode.NativeMethodInfoPtr_CreateInstance_Public_Virtual_Object_IServiceProvider_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode>.NativeClassPtr, 100668594);
				TypeDescriptor.TypeDescriptionNode.NativeMethodInfoPtr_GetCache_Public_Virtual_IDictionary_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode>.NativeClassPtr, 100668595);
				TypeDescriptor.TypeDescriptionNode.NativeMethodInfoPtr_GetExtendedTypeDescriptor_Public_Virtual_ICustomTypeDescriptor_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode>.NativeClassPtr, 100668596);
				TypeDescriptor.TypeDescriptionNode.NativeMethodInfoPtr_GetExtenderProviders_FamOrAssem_Virtual_Il2CppReferenceArray_1_IExtenderProvider_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode>.NativeClassPtr, 100668597);
				TypeDescriptor.TypeDescriptionNode.NativeMethodInfoPtr_GetReflectionType_Public_Virtual_Type_Type_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode>.NativeClassPtr, 100668598);
				TypeDescriptor.TypeDescriptionNode.NativeMethodInfoPtr_GetTypeDescriptor_Public_Virtual_ICustomTypeDescriptor_Type_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode>.NativeClassPtr, 100668599);
			}

			// Token: 0x06002C02 RID: 11266 RVA: 0x000C6BFC File Offset: 0x000C4DFC
			public TypeDescriptionNode(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000D9A RID: 3482
			// (get) Token: 0x06002C03 RID: 11267 RVA: 0x000DD328 File Offset: 0x000DB528
			// (set) Token: 0x06002C04 RID: 11268 RVA: 0x000DD35C File Offset: 0x000DB55C
			public unsafe TypeDescriptor.TypeDescriptionNode Next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.TypeDescriptionNode.NativeFieldInfoPtr_Next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeDescriptor.TypeDescriptionNode>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.TypeDescriptionNode.NativeFieldInfoPtr_Next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000D9B RID: 3483
			// (get) Token: 0x06002C05 RID: 11269 RVA: 0x000DD384 File Offset: 0x000DB584
			// (set) Token: 0x06002C06 RID: 11270 RVA: 0x000DD3B8 File Offset: 0x000DB5B8
			public unsafe TypeDescriptionProvider Provider
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.TypeDescriptionNode.NativeFieldInfoPtr_Provider);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeDescriptionProvider>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.TypeDescriptionNode.NativeFieldInfoPtr_Provider), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400226E RID: 8814
			private static readonly IntPtr NativeFieldInfoPtr_Next;

			// Token: 0x0400226F RID: 8815
			private static readonly IntPtr NativeFieldInfoPtr_Provider;

			// Token: 0x04002270 RID: 8816
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_TypeDescriptionProvider_0;

			// Token: 0x04002271 RID: 8817
			private static readonly IntPtr NativeMethodInfoPtr_CreateInstance_Public_Virtual_Object_IServiceProvider_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_0;

			// Token: 0x04002272 RID: 8818
			private static readonly IntPtr NativeMethodInfoPtr_GetCache_Public_Virtual_IDictionary_Object_0;

			// Token: 0x04002273 RID: 8819
			private static readonly IntPtr NativeMethodInfoPtr_GetExtendedTypeDescriptor_Public_Virtual_ICustomTypeDescriptor_Object_0;

			// Token: 0x04002274 RID: 8820
			private static readonly IntPtr NativeMethodInfoPtr_GetExtenderProviders_FamOrAssem_Virtual_Il2CppReferenceArray_1_IExtenderProvider_Object_0;

			// Token: 0x04002275 RID: 8821
			private static readonly IntPtr NativeMethodInfoPtr_GetReflectionType_Public_Virtual_Type_Type_Object_0;

			// Token: 0x04002276 RID: 8822
			private static readonly IntPtr NativeMethodInfoPtr_GetTypeDescriptor_Public_Virtual_ICustomTypeDescriptor_Type_Object_0;

			// Token: 0x020002F4 RID: 756
			public sealed class DefaultExtendedTypeDescriptor : ValueType
			{
				// Token: 0x06002C07 RID: 11271 RVA: 0x000DD3E0 File Offset: 0x000DB5E0
				[CallerCount(141)]
				[CachedScanResults(RefRangeStart = 4319, RefRangeEnd = 4460, XrefRangeStart = 4319, XrefRangeEnd = 4460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe DefaultExtendedTypeDescriptor(TypeDescriptor.TypeDescriptionNode node, Object instance)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor.NativeMethodInfoPtr__ctor_Internal_Void_TypeDescriptionNode_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06002C08 RID: 11272 RVA: 0x000DD460 File Offset: 0x000DB660
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613573, XrefRangeEnd = 613582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe AttributeCollection System_ComponentModel_ICustomTypeDescriptor_GetAttributes()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetAttributes_Private_Virtual_Final_New_AttributeCollection_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<AttributeCollection>(intPtr3) : null;
				}

				// Token: 0x06002C09 RID: 11273 RVA: 0x000DD4BC File Offset: 0x000DB6BC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613582, XrefRangeEnd = 613588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe TypeConverter System_ComponentModel_ICustomTypeDescriptor_GetConverter()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetConverter_Private_Virtual_Final_New_TypeConverter_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeConverter>(intPtr3) : null;
				}

				// Token: 0x06002C0A RID: 11274 RVA: 0x000DD518 File Offset: 0x000DB718
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613588, XrefRangeEnd = 613594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PropertyDescriptorCollection System_ComponentModel_ICustomTypeDescriptor_GetProperties()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
				}

				// Token: 0x06002C0B RID: 11275 RVA: 0x000DD574 File Offset: 0x000DB774
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613594, XrefRangeEnd = 613600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PropertyDescriptorCollection System_ComponentModel_ICustomTypeDescriptor_GetProperties(Il2CppReferenceArray<Attribute> attributes)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributes);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_Il2CppReferenceArray_1_Attribute_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
					}
				}

				// Token: 0x06002C0C RID: 11276 RVA: 0x000DD5E8 File Offset: 0x000DB7E8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613600, XrefRangeEnd = 613604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Object System_ComponentModel_ICustomTypeDescriptor_GetPropertyOwner(PropertyDescriptor pd)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(pd);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetPropertyOwner_Private_Virtual_Final_New_Object_PropertyDescriptor_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}

				// Token: 0x06002C0D RID: 11277 RVA: 0x000DD65C File Offset: 0x000DB85C
				// Note: this type is marked as 'beforefieldinit'.
				static DefaultExtendedTypeDescriptor()
				{
					Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode>.NativeClassPtr, "DefaultExtendedTypeDescriptor");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor>.NativeClassPtr);
					TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor.NativeFieldInfoPtr__node = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor>.NativeClassPtr, "_node");
					TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor.NativeFieldInfoPtr__instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor>.NativeClassPtr, "_instance");
					TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor.NativeMethodInfoPtr__ctor_Internal_Void_TypeDescriptionNode_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor>.NativeClassPtr, 100668600);
					TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetAttributes_Private_Virtual_Final_New_AttributeCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor>.NativeClassPtr, 100668601);
					TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetConverter_Private_Virtual_Final_New_TypeConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor>.NativeClassPtr, 100668602);
					TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor>.NativeClassPtr, 100668603);
					TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor>.NativeClassPtr, 100668604);
					TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetPropertyOwner_Private_Virtual_Final_New_Object_PropertyDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor>.NativeClassPtr, 100668605);
				}

				// Token: 0x06002C0E RID: 11278 RVA: 0x000042F3 File Offset: 0x000024F3
				public DefaultExtendedTypeDescriptor(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x06002C0F RID: 11279 RVA: 0x000DD727 File Offset: 0x000DB927
				public DefaultExtendedTypeDescriptor()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor>.NativeClassPtr))
				{
				}

				// Token: 0x17000D9C RID: 3484
				// (get) Token: 0x06002C10 RID: 11280 RVA: 0x000DD73C File Offset: 0x000DB93C
				// (set) Token: 0x06002C11 RID: 11281 RVA: 0x000DD770 File Offset: 0x000DB970
				public unsafe TypeDescriptor.TypeDescriptionNode _node
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor.NativeFieldInfoPtr__node);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeDescriptor.TypeDescriptionNode>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor.NativeFieldInfoPtr__node), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000D9D RID: 3485
				// (get) Token: 0x06002C12 RID: 11282 RVA: 0x000DD798 File Offset: 0x000DB998
				// (set) Token: 0x06002C13 RID: 11283 RVA: 0x000DD7CC File Offset: 0x000DB9CC
				public unsafe Object _instance
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor.NativeFieldInfoPtr__instance);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.TypeDescriptionNode.DefaultExtendedTypeDescriptor.NativeFieldInfoPtr__instance), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04002277 RID: 8823
				private static readonly IntPtr NativeFieldInfoPtr__node;

				// Token: 0x04002278 RID: 8824
				private static readonly IntPtr NativeFieldInfoPtr__instance;

				// Token: 0x04002279 RID: 8825
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_TypeDescriptionNode_Object_0;

				// Token: 0x0400227A RID: 8826
				private static readonly IntPtr NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetAttributes_Private_Virtual_Final_New_AttributeCollection_0;

				// Token: 0x0400227B RID: 8827
				private static readonly IntPtr NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetConverter_Private_Virtual_Final_New_TypeConverter_0;

				// Token: 0x0400227C RID: 8828
				private static readonly IntPtr NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_0;

				// Token: 0x0400227D RID: 8829
				private static readonly IntPtr NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_Il2CppReferenceArray_1_Attribute_0;

				// Token: 0x0400227E RID: 8830
				private static readonly IntPtr NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetPropertyOwner_Private_Virtual_Final_New_Object_PropertyDescriptor_0;
			}

			// Token: 0x020002F5 RID: 757
			public sealed class DefaultTypeDescriptor : ValueType
			{
				// Token: 0x06002C14 RID: 11284 RVA: 0x000DD7F4 File Offset: 0x000DB9F4
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 492950, RefRangeEnd = 492952, XrefRangeStart = 492950, XrefRangeEnd = 492952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe DefaultTypeDescriptor(TypeDescriptor.TypeDescriptionNode node, Type objectType, Object instance)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor.NativeMethodInfoPtr__ctor_Internal_Void_TypeDescriptionNode_Type_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06002C15 RID: 11285 RVA: 0x000DD88C File Offset: 0x000DBA8C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613604, XrefRangeEnd = 613610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe AttributeCollection System_ComponentModel_ICustomTypeDescriptor_GetAttributes()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetAttributes_Private_Virtual_Final_New_AttributeCollection_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<AttributeCollection>(intPtr3) : null;
				}

				// Token: 0x06002C16 RID: 11286 RVA: 0x000DD8E8 File Offset: 0x000DBAE8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613610, XrefRangeEnd = 613617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe TypeConverter System_ComponentModel_ICustomTypeDescriptor_GetConverter()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetConverter_Private_Virtual_Final_New_TypeConverter_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeConverter>(intPtr3) : null;
				}

				// Token: 0x06002C17 RID: 11287 RVA: 0x000DD944 File Offset: 0x000DBB44
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613617, XrefRangeEnd = 613623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PropertyDescriptorCollection System_ComponentModel_ICustomTypeDescriptor_GetProperties()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
				}

				// Token: 0x06002C18 RID: 11288 RVA: 0x000DD9A0 File Offset: 0x000DBBA0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613623, XrefRangeEnd = 613629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe PropertyDescriptorCollection System_ComponentModel_ICustomTypeDescriptor_GetProperties(Il2CppReferenceArray<Attribute> attributes)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributes);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_Il2CppReferenceArray_1_Attribute_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
					}
				}

				// Token: 0x06002C19 RID: 11289 RVA: 0x000DDA14 File Offset: 0x000DBC14
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613629, XrefRangeEnd = 613634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Object System_ComponentModel_ICustomTypeDescriptor_GetPropertyOwner(PropertyDescriptor pd)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(pd);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetPropertyOwner_Private_Virtual_Final_New_Object_PropertyDescriptor_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}

				// Token: 0x06002C1A RID: 11290 RVA: 0x000DDA88 File Offset: 0x000DBC88
				// Note: this type is marked as 'beforefieldinit'.
				static DefaultTypeDescriptor()
				{
					Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode>.NativeClassPtr, "DefaultTypeDescriptor");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor>.NativeClassPtr);
					TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor.NativeFieldInfoPtr__node = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor>.NativeClassPtr, "_node");
					TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor.NativeFieldInfoPtr__objectType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor>.NativeClassPtr, "_objectType");
					TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor.NativeFieldInfoPtr__instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor>.NativeClassPtr, "_instance");
					TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor.NativeMethodInfoPtr__ctor_Internal_Void_TypeDescriptionNode_Type_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor>.NativeClassPtr, 100668606);
					TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetAttributes_Private_Virtual_Final_New_AttributeCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor>.NativeClassPtr, 100668607);
					TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetConverter_Private_Virtual_Final_New_TypeConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor>.NativeClassPtr, 100668608);
					TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor>.NativeClassPtr, 100668609);
					TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor>.NativeClassPtr, 100668610);
					TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetPropertyOwner_Private_Virtual_Final_New_Object_PropertyDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor>.NativeClassPtr, 100668611);
				}

				// Token: 0x06002C1B RID: 11291 RVA: 0x000042F3 File Offset: 0x000024F3
				public DefaultTypeDescriptor(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x06002C1C RID: 11292 RVA: 0x000DDB67 File Offset: 0x000DBD67
				public DefaultTypeDescriptor()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor>.NativeClassPtr))
				{
				}

				// Token: 0x17000D9E RID: 3486
				// (get) Token: 0x06002C1D RID: 11293 RVA: 0x000DDB7C File Offset: 0x000DBD7C
				// (set) Token: 0x06002C1E RID: 11294 RVA: 0x000DDBB0 File Offset: 0x000DBDB0
				public unsafe TypeDescriptor.TypeDescriptionNode _node
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor.NativeFieldInfoPtr__node);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeDescriptor.TypeDescriptionNode>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor.NativeFieldInfoPtr__node), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000D9F RID: 3487
				// (get) Token: 0x06002C1F RID: 11295 RVA: 0x000DDBD8 File Offset: 0x000DBDD8
				// (set) Token: 0x06002C20 RID: 11296 RVA: 0x000DDC0C File Offset: 0x000DBE0C
				public unsafe Type _objectType
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor.NativeFieldInfoPtr__objectType);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor.NativeFieldInfoPtr__objectType), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000DA0 RID: 3488
				// (get) Token: 0x06002C21 RID: 11297 RVA: 0x000DDC34 File Offset: 0x000DBE34
				// (set) Token: 0x06002C22 RID: 11298 RVA: 0x000DDC68 File Offset: 0x000DBE68
				public unsafe Object _instance
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor.NativeFieldInfoPtr__instance);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptor.TypeDescriptionNode.DefaultTypeDescriptor.NativeFieldInfoPtr__instance), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400227F RID: 8831
				private static readonly IntPtr NativeFieldInfoPtr__node;

				// Token: 0x04002280 RID: 8832
				private static readonly IntPtr NativeFieldInfoPtr__objectType;

				// Token: 0x04002281 RID: 8833
				private static readonly IntPtr NativeFieldInfoPtr__instance;

				// Token: 0x04002282 RID: 8834
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_TypeDescriptionNode_Type_Object_0;

				// Token: 0x04002283 RID: 8835
				private static readonly IntPtr NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetAttributes_Private_Virtual_Final_New_AttributeCollection_0;

				// Token: 0x04002284 RID: 8836
				private static readonly IntPtr NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetConverter_Private_Virtual_Final_New_TypeConverter_0;

				// Token: 0x04002285 RID: 8837
				private static readonly IntPtr NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_0;

				// Token: 0x04002286 RID: 8838
				private static readonly IntPtr NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_Il2CppReferenceArray_1_Attribute_0;

				// Token: 0x04002287 RID: 8839
				private static readonly IntPtr NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetPropertyOwner_Private_Virtual_Final_New_Object_PropertyDescriptor_0;
			}
		}

		// Token: 0x020002F6 RID: 758
		public sealed class TypeDescriptorComObject : Object
		{
			// Token: 0x06002C23 RID: 11299 RVA: 0x000DDC8D File Offset: 0x000DBE8D
			// Note: this type is marked as 'beforefieldinit'.
			static TypeDescriptorComObject()
			{
				Il2CppClassPointerStore<TypeDescriptor.TypeDescriptorComObject>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, "TypeDescriptorComObject");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptorComObject>.NativeClassPtr);
			}

			// Token: 0x06002C24 RID: 11300 RVA: 0x0000257C File Offset: 0x0000077C
			public TypeDescriptorComObject(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020002F7 RID: 759
		public sealed class TypeDescriptorInterface : Object
		{
			// Token: 0x06002C25 RID: 11301 RVA: 0x000DDCAD File Offset: 0x000DBEAD
			// Note: this type is marked as 'beforefieldinit'.
			static TypeDescriptorInterface()
			{
				Il2CppClassPointerStore<TypeDescriptor.TypeDescriptorInterface>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypeDescriptor>.NativeClassPtr, "TypeDescriptorInterface");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeDescriptor.TypeDescriptorInterface>.NativeClassPtr);
			}

			// Token: 0x06002C26 RID: 11302 RVA: 0x0000257C File Offset: 0x0000077C
			public TypeDescriptorInterface(IntPtr pointer)
				: base(pointer)
			{
			}
		}
	}
}
