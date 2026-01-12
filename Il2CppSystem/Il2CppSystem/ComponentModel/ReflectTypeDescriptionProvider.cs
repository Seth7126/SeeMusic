using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002E8 RID: 744
	public sealed class ReflectTypeDescriptionProvider : TypeDescriptionProvider
	{
		// Token: 0x06002AF7 RID: 10999 RVA: 0x000D7300 File Offset: 0x000D5500
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReflectTypeDescriptionProvider()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x06002AF8 RID: 11000 RVA: 0x000D734C File Offset: 0x000D554C
		public unsafe static Hashtable IntrinsicTypeConverters
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 612427, RefRangeEnd = 612428, XrefRangeStart = 612254, XrefRangeEnd = 612427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_get_IntrinsicTypeConverters_Private_Static_get_Hashtable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr3) : null;
			}
		}

		// Token: 0x06002AF9 RID: 11001 RVA: 0x000D7394 File Offset: 0x000D5594
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 612428, XrefRangeEnd = 612448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_CreateInstance_Public_Virtual_Object_IServiceProvider_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002AFA RID: 11002 RVA: 0x000D744C File Offset: 0x000D564C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 612459, RefRangeEnd = 612461, XrefRangeStart = 612448, XrefRangeEnd = 612459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object CreateInstance(Type objectType, Type callingType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callingType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_CreateInstance_Private_Static_Object_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002AFB RID: 11003 RVA: 0x000D74C4 File Offset: 0x000D56C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 612464, RefRangeEnd = 612465, XrefRangeStart = 612461, XrefRangeEnd = 612464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AttributeCollection GetAttributes(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetAttributes_Internal_AttributeCollection_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AttributeCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06002AFC RID: 11004 RVA: 0x000D7534 File Offset: 0x000D5734
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 612465, XrefRangeEnd = 612502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IDictionary GetCache(Object instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetCache_Public_Virtual_IDictionary_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary>(intPtr3) : null;
			}
		}

		// Token: 0x06002AFD RID: 11005 RVA: 0x000D75A4 File Offset: 0x000D57A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 612505, RefRangeEnd = 612506, XrefRangeStart = 612502, XrefRangeEnd = 612505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeConverter GetConverter(Type type, Object instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetConverter_Internal_TypeConverter_Type_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeConverter>(intPtr3) : null;
		}

		// Token: 0x06002AFE RID: 11006 RVA: 0x000D762C File Offset: 0x000D582C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 612506, XrefRangeEnd = 612510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AttributeCollection GetExtendedAttributes(Object instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetExtendedAttributes_Internal_AttributeCollection_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AttributeCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06002AFF RID: 11007 RVA: 0x000D769C File Offset: 0x000D589C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 612514, RefRangeEnd = 612515, XrefRangeStart = 612510, XrefRangeEnd = 612514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeConverter GetExtendedConverter(Object instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetExtendedConverter_Internal_TypeConverter_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeConverter>(intPtr3) : null;
			}
		}

		// Token: 0x06002B00 RID: 11008 RVA: 0x000D770C File Offset: 0x000D590C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 612569, RefRangeEnd = 612571, XrefRangeStart = 612515, XrefRangeEnd = 612569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PropertyDescriptorCollection GetExtendedProperties(Object instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetExtendedProperties_Internal_PropertyDescriptorCollection_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06002B01 RID: 11009 RVA: 0x000D777C File Offset: 0x000D597C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 612571, XrefRangeEnd = 612610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppReferenceArray<IExtenderProvider> GetExtenderProviders(Object instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetExtenderProviders_FamOrAssem_Virtual_Il2CppReferenceArray_1_IExtenderProvider_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IExtenderProvider>>(intPtr3) : null;
			}
		}

		// Token: 0x06002B02 RID: 11010 RVA: 0x000D77EC File Offset: 0x000D59EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 612693, RefRangeEnd = 612694, XrefRangeStart = 612610, XrefRangeEnd = 612693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<IExtenderProvider> GetExtenders(ICollection components, Object instance, IDictionary cache)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(components);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cache);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetExtenders_Private_Static_Il2CppReferenceArray_1_IExtenderProvider_ICollection_Object_IDictionary_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IExtenderProvider>>(intPtr3) : null;
		}

		// Token: 0x06002B03 RID: 11011 RVA: 0x000D787C File Offset: 0x000D5A7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 612694, XrefRangeEnd = 612700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetExtendedPropertyOwner(Object instance, PropertyDescriptor pd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pd);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetExtendedPropertyOwner_Internal_Object_Object_PropertyDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002B04 RID: 11012 RVA: 0x000D7904 File Offset: 0x000D5B04
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override ICustomTypeDescriptor GetExtendedTypeDescriptor(Object instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetExtendedTypeDescriptor_Public_Virtual_ICustomTypeDescriptor_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICustomTypeDescriptor>(intPtr3) : null;
			}
		}

		// Token: 0x06002B05 RID: 11013 RVA: 0x000D7974 File Offset: 0x000D5B74
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 612703, RefRangeEnd = 612705, XrefRangeStart = 612700, XrefRangeEnd = 612703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PropertyDescriptorCollection GetProperties(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetProperties_Internal_PropertyDescriptorCollection_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06002B06 RID: 11014 RVA: 0x000D79E4 File Offset: 0x000D5BE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 612705, XrefRangeEnd = 612709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetPropertyOwner(Type type, Object instance, PropertyDescriptor pd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pd);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetPropertyOwner_Internal_Object_Type_Object_PropertyDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002B07 RID: 11015 RVA: 0x000D7A84 File Offset: 0x000D5C84
		[CallerCount(0)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetReflectionType_Public_Virtual_Type_Type_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06002B08 RID: 11016 RVA: 0x000D7B0C File Offset: 0x000D5D0C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 612731, RefRangeEnd = 612737, XrefRangeStart = 612709, XrefRangeEnd = 612731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReflectTypeDescriptionProvider.ReflectedTypeData GetTypeData(Type type, bool createIfNeeded)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref createIfNeeded;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetTypeData_Private_ReflectedTypeData_Type_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReflectTypeDescriptionProvider.ReflectedTypeData>(intPtr3) : null;
		}

		// Token: 0x06002B09 RID: 11017 RVA: 0x000D7B8C File Offset: 0x000D5D8C
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetTypeDescriptor_Public_Virtual_ICustomTypeDescriptor_Type_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICustomTypeDescriptor>(intPtr3) : null;
		}

		// Token: 0x06002B0A RID: 11018 RVA: 0x000D7C14 File Offset: 0x000D5E14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 612753, RefRangeEnd = 612754, XrefRangeStart = 612737, XrefRangeEnd = 612753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetTypeFromName(string typeName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(typeName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetTypeFromName_Private_Static_Type_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06002B0B RID: 11019 RVA: 0x000D7C74 File Offset: 0x000D5E74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 612755, RefRangeEnd = 612756, XrefRangeStart = 612754, XrefRangeEnd = 612755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsPopulated(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_IsPopulated_Internal_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B0C RID: 11020 RVA: 0x000D7CDC File Offset: 0x000D5EDC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 612815, RefRangeEnd = 612817, XrefRangeStart = 612756, XrefRangeEnd = 612815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Attribute> ReflectGetAttributes(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_ReflectGetAttributes_Private_Static_Il2CppReferenceArray_1_Attribute_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Attribute>>(intPtr3) : null;
			}
		}

		// Token: 0x06002B0D RID: 11021 RVA: 0x000D7D3C File Offset: 0x000D5F3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 612876, RefRangeEnd = 612878, XrefRangeStart = 612817, XrefRangeEnd = 612876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Attribute> ReflectGetAttributes(MemberInfo member)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_ReflectGetAttributes_Internal_Static_Il2CppReferenceArray_1_Attribute_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Attribute>>(intPtr3) : null;
			}
		}

		// Token: 0x06002B0E RID: 11022 RVA: 0x000D7D9C File Offset: 0x000D5F9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 613045, RefRangeEnd = 613046, XrefRangeStart = 612878, XrefRangeEnd = 613045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<PropertyDescriptor> ReflectGetExtendedProperties(IExtenderProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_ReflectGetExtendedProperties_Private_Static_Il2CppReferenceArray_1_PropertyDescriptor_IExtenderProvider_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PropertyDescriptor>>(intPtr3) : null;
			}
		}

		// Token: 0x06002B0F RID: 11023 RVA: 0x000D7DFC File Offset: 0x000D5FFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 613111, RefRangeEnd = 613112, XrefRangeStart = 613046, XrefRangeEnd = 613111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<PropertyDescriptor> ReflectGetProperties(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_ReflectGetProperties_Private_Static_Il2CppReferenceArray_1_PropertyDescriptor_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PropertyDescriptor>>(intPtr3) : null;
			}
		}

		// Token: 0x06002B10 RID: 11024 RVA: 0x000D7E5C File Offset: 0x000D605C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 613114, RefRangeEnd = 613115, XrefRangeStart = 613112, XrefRangeEnd = 613114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Refresh(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_Refresh_Internal_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B11 RID: 11025 RVA: 0x000D7EB8 File Offset: 0x000D60B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 613214, RefRangeEnd = 613215, XrefRangeStart = 613115, XrefRangeEnd = 613214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object SearchIntrinsicTable(Hashtable table, Type callingType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callingType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.NativeMethodInfoPtr_SearchIntrinsicTable_Private_Static_Object_Hashtable_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002B12 RID: 11026 RVA: 0x000D7F30 File Offset: 0x000D6130
		// Note: this type is marked as 'beforefieldinit'.
		static ReflectTypeDescriptionProvider()
		{
			Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "ReflectTypeDescriptionProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr);
			ReflectTypeDescriptionProvider.NativeFieldInfoPtr__typeData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, "_typeData");
			ReflectTypeDescriptionProvider.NativeFieldInfoPtr__typeConstructor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, "_typeConstructor");
			ReflectTypeDescriptionProvider.NativeFieldInfoPtr__intrinsicTypeConverters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, "_intrinsicTypeConverters");
			ReflectTypeDescriptionProvider.NativeFieldInfoPtr__intrinsicReferenceKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, "_intrinsicReferenceKey");
			ReflectTypeDescriptionProvider.NativeFieldInfoPtr__intrinsicNullableKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, "_intrinsicNullableKey");
			ReflectTypeDescriptionProvider.NativeFieldInfoPtr__dictionaryKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, "_dictionaryKey");
			ReflectTypeDescriptionProvider.NativeFieldInfoPtr__propertyCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, "_propertyCache");
			ReflectTypeDescriptionProvider.NativeFieldInfoPtr__attributeCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, "_attributeCache");
			ReflectTypeDescriptionProvider.NativeFieldInfoPtr__extendedPropertyCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, "_extendedPropertyCache");
			ReflectTypeDescriptionProvider.NativeFieldInfoPtr__extenderProviderKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, "_extenderProviderKey");
			ReflectTypeDescriptionProvider.NativeFieldInfoPtr__extenderPropertiesKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, "_extenderPropertiesKey");
			ReflectTypeDescriptionProvider.NativeFieldInfoPtr__extenderProviderPropertiesKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, "_extenderProviderPropertiesKey");
			ReflectTypeDescriptionProvider.NativeFieldInfoPtr__skipInterfaceAttributeList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, "_skipInterfaceAttributeList");
			ReflectTypeDescriptionProvider.NativeFieldInfoPtr__internalSyncObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, "_internalSyncObject");
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668449);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_get_IntrinsicTypeConverters_Private_Static_get_Hashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668450);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_CreateInstance_Public_Virtual_Object_IServiceProvider_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668451);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_CreateInstance_Private_Static_Object_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668452);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetAttributes_Internal_AttributeCollection_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668453);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetCache_Public_Virtual_IDictionary_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668454);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetConverter_Internal_TypeConverter_Type_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668455);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetExtendedAttributes_Internal_AttributeCollection_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668456);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetExtendedConverter_Internal_TypeConverter_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668457);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetExtendedProperties_Internal_PropertyDescriptorCollection_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668458);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetExtenderProviders_FamOrAssem_Virtual_Il2CppReferenceArray_1_IExtenderProvider_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668459);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetExtenders_Private_Static_Il2CppReferenceArray_1_IExtenderProvider_ICollection_Object_IDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668460);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetExtendedPropertyOwner_Internal_Object_Object_PropertyDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668461);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetExtendedTypeDescriptor_Public_Virtual_ICustomTypeDescriptor_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668462);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetProperties_Internal_PropertyDescriptorCollection_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668463);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetPropertyOwner_Internal_Object_Type_Object_PropertyDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668464);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetReflectionType_Public_Virtual_Type_Type_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668465);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetTypeData_Private_ReflectedTypeData_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668466);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetTypeDescriptor_Public_Virtual_ICustomTypeDescriptor_Type_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668467);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_GetTypeFromName_Private_Static_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668468);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_IsPopulated_Internal_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668469);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_ReflectGetAttributes_Private_Static_Il2CppReferenceArray_1_Attribute_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668470);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_ReflectGetAttributes_Internal_Static_Il2CppReferenceArray_1_Attribute_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668471);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_ReflectGetExtendedProperties_Private_Static_Il2CppReferenceArray_1_PropertyDescriptor_IExtenderProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668472);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_ReflectGetProperties_Private_Static_Il2CppReferenceArray_1_PropertyDescriptor_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668473);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_Refresh_Internal_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668474);
			ReflectTypeDescriptionProvider.NativeMethodInfoPtr_SearchIntrinsicTable_Private_Static_Object_Hashtable_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, 100668475);
		}

		// Token: 0x06002B13 RID: 11027 RVA: 0x000C6BFC File Offset: 0x000C4DFC
		public ReflectTypeDescriptionProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x06002B14 RID: 11028 RVA: 0x000D8294 File Offset: 0x000D6494
		// (set) Token: 0x06002B15 RID: 11029 RVA: 0x000D82C8 File Offset: 0x000D64C8
		public unsafe Hashtable _typeData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__typeData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__typeData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x06002B16 RID: 11030 RVA: 0x000D82F0 File Offset: 0x000D64F0
		// (set) Token: 0x06002B17 RID: 11031 RVA: 0x000D831B File Offset: 0x000D651B
		public unsafe static Il2CppReferenceArray<Type> _typeConstructor
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__typeConstructor, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__typeConstructor, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D5E RID: 3422
		// (get) Token: 0x06002B18 RID: 11032 RVA: 0x000D8330 File Offset: 0x000D6530
		// (set) Token: 0x06002B19 RID: 11033 RVA: 0x000D835B File Offset: 0x000D655B
		public unsafe static Hashtable _intrinsicTypeConverters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__intrinsicTypeConverters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__intrinsicTypeConverters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x06002B1A RID: 11034 RVA: 0x000D8370 File Offset: 0x000D6570
		// (set) Token: 0x06002B1B RID: 11035 RVA: 0x000D839B File Offset: 0x000D659B
		public unsafe static Object _intrinsicReferenceKey
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__intrinsicReferenceKey, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__intrinsicReferenceKey, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x06002B1C RID: 11036 RVA: 0x000D83B0 File Offset: 0x000D65B0
		// (set) Token: 0x06002B1D RID: 11037 RVA: 0x000D83DB File Offset: 0x000D65DB
		public unsafe static Object _intrinsicNullableKey
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__intrinsicNullableKey, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__intrinsicNullableKey, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D61 RID: 3425
		// (get) Token: 0x06002B1E RID: 11038 RVA: 0x000D83F0 File Offset: 0x000D65F0
		// (set) Token: 0x06002B1F RID: 11039 RVA: 0x000D841B File Offset: 0x000D661B
		public unsafe static Object _dictionaryKey
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__dictionaryKey, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__dictionaryKey, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x06002B20 RID: 11040 RVA: 0x000D8430 File Offset: 0x000D6630
		// (set) Token: 0x06002B21 RID: 11041 RVA: 0x000D845B File Offset: 0x000D665B
		public unsafe static Hashtable _propertyCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__propertyCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__propertyCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x06002B22 RID: 11042 RVA: 0x000D8470 File Offset: 0x000D6670
		// (set) Token: 0x06002B23 RID: 11043 RVA: 0x000D849B File Offset: 0x000D669B
		public unsafe static Hashtable _attributeCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__attributeCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__attributeCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x06002B24 RID: 11044 RVA: 0x000D84B0 File Offset: 0x000D66B0
		// (set) Token: 0x06002B25 RID: 11045 RVA: 0x000D84DB File Offset: 0x000D66DB
		public unsafe static Hashtable _extendedPropertyCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__extendedPropertyCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__extendedPropertyCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x06002B26 RID: 11046 RVA: 0x000D84F0 File Offset: 0x000D66F0
		// (set) Token: 0x06002B27 RID: 11047 RVA: 0x000D850E File Offset: 0x000D670E
		public unsafe static Guid _extenderProviderKey
		{
			get
			{
				Guid guid;
				IL2CPP.il2cpp_field_static_get_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__extenderProviderKey, (void*)(&guid));
				return guid;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__extenderProviderKey, (void*)(&value));
			}
		}

		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x06002B28 RID: 11048 RVA: 0x000D8520 File Offset: 0x000D6720
		// (set) Token: 0x06002B29 RID: 11049 RVA: 0x000D853E File Offset: 0x000D673E
		public unsafe static Guid _extenderPropertiesKey
		{
			get
			{
				Guid guid;
				IL2CPP.il2cpp_field_static_get_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__extenderPropertiesKey, (void*)(&guid));
				return guid;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__extenderPropertiesKey, (void*)(&value));
			}
		}

		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x06002B2A RID: 11050 RVA: 0x000D8550 File Offset: 0x000D6750
		// (set) Token: 0x06002B2B RID: 11051 RVA: 0x000D856E File Offset: 0x000D676E
		public unsafe static Guid _extenderProviderPropertiesKey
		{
			get
			{
				Guid guid;
				IL2CPP.il2cpp_field_static_get_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__extenderProviderPropertiesKey, (void*)(&guid));
				return guid;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__extenderProviderPropertiesKey, (void*)(&value));
			}
		}

		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x06002B2C RID: 11052 RVA: 0x000D8580 File Offset: 0x000D6780
		// (set) Token: 0x06002B2D RID: 11053 RVA: 0x000D85AB File Offset: 0x000D67AB
		public unsafe static Il2CppReferenceArray<Type> _skipInterfaceAttributeList
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__skipInterfaceAttributeList, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__skipInterfaceAttributeList, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x06002B2E RID: 11054 RVA: 0x000D85C0 File Offset: 0x000D67C0
		// (set) Token: 0x06002B2F RID: 11055 RVA: 0x000D85EB File Offset: 0x000D67EB
		public unsafe static Object _internalSyncObject
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__internalSyncObject, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectTypeDescriptionProvider.NativeFieldInfoPtr__internalSyncObject, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040021B1 RID: 8625
		private static readonly IntPtr NativeFieldInfoPtr__typeData;

		// Token: 0x040021B2 RID: 8626
		private static readonly IntPtr NativeFieldInfoPtr__typeConstructor;

		// Token: 0x040021B3 RID: 8627
		private static readonly IntPtr NativeFieldInfoPtr__intrinsicTypeConverters;

		// Token: 0x040021B4 RID: 8628
		private static readonly IntPtr NativeFieldInfoPtr__intrinsicReferenceKey;

		// Token: 0x040021B5 RID: 8629
		private static readonly IntPtr NativeFieldInfoPtr__intrinsicNullableKey;

		// Token: 0x040021B6 RID: 8630
		private static readonly IntPtr NativeFieldInfoPtr__dictionaryKey;

		// Token: 0x040021B7 RID: 8631
		private static readonly IntPtr NativeFieldInfoPtr__propertyCache;

		// Token: 0x040021B8 RID: 8632
		private static readonly IntPtr NativeFieldInfoPtr__attributeCache;

		// Token: 0x040021B9 RID: 8633
		private static readonly IntPtr NativeFieldInfoPtr__extendedPropertyCache;

		// Token: 0x040021BA RID: 8634
		private static readonly IntPtr NativeFieldInfoPtr__extenderProviderKey;

		// Token: 0x040021BB RID: 8635
		private static readonly IntPtr NativeFieldInfoPtr__extenderPropertiesKey;

		// Token: 0x040021BC RID: 8636
		private static readonly IntPtr NativeFieldInfoPtr__extenderProviderPropertiesKey;

		// Token: 0x040021BD RID: 8637
		private static readonly IntPtr NativeFieldInfoPtr__skipInterfaceAttributeList;

		// Token: 0x040021BE RID: 8638
		private static readonly IntPtr NativeFieldInfoPtr__internalSyncObject;

		// Token: 0x040021BF RID: 8639
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x040021C0 RID: 8640
		private static readonly IntPtr NativeMethodInfoPtr_get_IntrinsicTypeConverters_Private_Static_get_Hashtable_0;

		// Token: 0x040021C1 RID: 8641
		private static readonly IntPtr NativeMethodInfoPtr_CreateInstance_Public_Virtual_Object_IServiceProvider_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_0;

		// Token: 0x040021C2 RID: 8642
		private static readonly IntPtr NativeMethodInfoPtr_CreateInstance_Private_Static_Object_Type_Type_0;

		// Token: 0x040021C3 RID: 8643
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributes_Internal_AttributeCollection_Type_0;

		// Token: 0x040021C4 RID: 8644
		private static readonly IntPtr NativeMethodInfoPtr_GetCache_Public_Virtual_IDictionary_Object_0;

		// Token: 0x040021C5 RID: 8645
		private static readonly IntPtr NativeMethodInfoPtr_GetConverter_Internal_TypeConverter_Type_Object_0;

		// Token: 0x040021C6 RID: 8646
		private static readonly IntPtr NativeMethodInfoPtr_GetExtendedAttributes_Internal_AttributeCollection_Object_0;

		// Token: 0x040021C7 RID: 8647
		private static readonly IntPtr NativeMethodInfoPtr_GetExtendedConverter_Internal_TypeConverter_Object_0;

		// Token: 0x040021C8 RID: 8648
		private static readonly IntPtr NativeMethodInfoPtr_GetExtendedProperties_Internal_PropertyDescriptorCollection_Object_0;

		// Token: 0x040021C9 RID: 8649
		private static readonly IntPtr NativeMethodInfoPtr_GetExtenderProviders_FamOrAssem_Virtual_Il2CppReferenceArray_1_IExtenderProvider_Object_0;

		// Token: 0x040021CA RID: 8650
		private static readonly IntPtr NativeMethodInfoPtr_GetExtenders_Private_Static_Il2CppReferenceArray_1_IExtenderProvider_ICollection_Object_IDictionary_0;

		// Token: 0x040021CB RID: 8651
		private static readonly IntPtr NativeMethodInfoPtr_GetExtendedPropertyOwner_Internal_Object_Object_PropertyDescriptor_0;

		// Token: 0x040021CC RID: 8652
		private static readonly IntPtr NativeMethodInfoPtr_GetExtendedTypeDescriptor_Public_Virtual_ICustomTypeDescriptor_Object_0;

		// Token: 0x040021CD RID: 8653
		private static readonly IntPtr NativeMethodInfoPtr_GetProperties_Internal_PropertyDescriptorCollection_Type_0;

		// Token: 0x040021CE RID: 8654
		private static readonly IntPtr NativeMethodInfoPtr_GetPropertyOwner_Internal_Object_Type_Object_PropertyDescriptor_0;

		// Token: 0x040021CF RID: 8655
		private static readonly IntPtr NativeMethodInfoPtr_GetReflectionType_Public_Virtual_Type_Type_Object_0;

		// Token: 0x040021D0 RID: 8656
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeData_Private_ReflectedTypeData_Type_Boolean_0;

		// Token: 0x040021D1 RID: 8657
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeDescriptor_Public_Virtual_ICustomTypeDescriptor_Type_Object_0;

		// Token: 0x040021D2 RID: 8658
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeFromName_Private_Static_Type_String_0;

		// Token: 0x040021D3 RID: 8659
		private static readonly IntPtr NativeMethodInfoPtr_IsPopulated_Internal_Boolean_Type_0;

		// Token: 0x040021D4 RID: 8660
		private static readonly IntPtr NativeMethodInfoPtr_ReflectGetAttributes_Private_Static_Il2CppReferenceArray_1_Attribute_Type_0;

		// Token: 0x040021D5 RID: 8661
		private static readonly IntPtr NativeMethodInfoPtr_ReflectGetAttributes_Internal_Static_Il2CppReferenceArray_1_Attribute_MemberInfo_0;

		// Token: 0x040021D6 RID: 8662
		private static readonly IntPtr NativeMethodInfoPtr_ReflectGetExtendedProperties_Private_Static_Il2CppReferenceArray_1_PropertyDescriptor_IExtenderProvider_0;

		// Token: 0x040021D7 RID: 8663
		private static readonly IntPtr NativeMethodInfoPtr_ReflectGetProperties_Private_Static_Il2CppReferenceArray_1_PropertyDescriptor_Type_0;

		// Token: 0x040021D8 RID: 8664
		private static readonly IntPtr NativeMethodInfoPtr_Refresh_Internal_Void_Type_0;

		// Token: 0x040021D9 RID: 8665
		private static readonly IntPtr NativeMethodInfoPtr_SearchIntrinsicTable_Private_Static_Object_Hashtable_Type_0;

		// Token: 0x020002E9 RID: 745
		public class ReflectedTypeData : Object
		{
			// Token: 0x06002B30 RID: 11056 RVA: 0x000D8600 File Offset: 0x000D6800
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ReflectedTypeData(Type type)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectTypeDescriptionProvider.ReflectedTypeData>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeMethodInfoPtr__ctor_Internal_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x17000D73 RID: 3443
			// (get) Token: 0x06002B31 RID: 11057 RVA: 0x000D8664 File Offset: 0x000D6864
			public unsafe bool IsPopulated
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeMethodInfoPtr_get_IsPopulated_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002B32 RID: 11058 RVA: 0x000D86B4 File Offset: 0x000D68B4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 612108, RefRangeEnd = 612109, XrefRangeStart = 612034, XrefRangeEnd = 612108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AttributeCollection GetAttributes()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeMethodInfoPtr_GetAttributes_Internal_AttributeCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AttributeCollection>(intPtr3) : null;
			}

			// Token: 0x06002B33 RID: 11059 RVA: 0x000D870C File Offset: 0x000D690C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 612175, RefRangeEnd = 612177, XrefRangeStart = 612109, XrefRangeEnd = 612175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TypeConverter GetConverter(Object instance)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeMethodInfoPtr_GetConverter_Internal_TypeConverter_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeConverter>(intPtr3) : null;
				}
			}

			// Token: 0x06002B34 RID: 11060 RVA: 0x000D877C File Offset: 0x000D697C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 612223, RefRangeEnd = 612224, XrefRangeStart = 612177, XrefRangeEnd = 612223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PropertyDescriptorCollection GetProperties()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeMethodInfoPtr_GetProperties_Internal_PropertyDescriptorCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
			}

			// Token: 0x06002B35 RID: 11061 RVA: 0x000D87D4 File Offset: 0x000D69D4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 612245, RefRangeEnd = 612247, XrefRangeStart = 612224, XrefRangeEnd = 612245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Type GetTypeFromName(string typeName)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(typeName);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeMethodInfoPtr_GetTypeFromName_Private_Type_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
				}
			}

			// Token: 0x06002B36 RID: 11062 RVA: 0x000D8844 File Offset: 0x000D6A44
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 612253, RefRangeEnd = 612254, XrefRangeStart = 612247, XrefRangeEnd = 612253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Refresh()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeMethodInfoPtr_Refresh_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002B37 RID: 11063 RVA: 0x000D8888 File Offset: 0x000D6A88
			// Note: this type is marked as 'beforefieldinit'.
			static ReflectedTypeData()
			{
				Il2CppClassPointerStore<ReflectTypeDescriptionProvider.ReflectedTypeData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ReflectTypeDescriptionProvider>.NativeClassPtr, "ReflectedTypeData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectTypeDescriptionProvider.ReflectedTypeData>.NativeClassPtr);
				ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectTypeDescriptionProvider.ReflectedTypeData>.NativeClassPtr, "_type");
				ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectTypeDescriptionProvider.ReflectedTypeData>.NativeClassPtr, "_attributes");
				ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__events = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectTypeDescriptionProvider.ReflectedTypeData>.NativeClassPtr, "_events");
				ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__properties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectTypeDescriptionProvider.ReflectedTypeData>.NativeClassPtr, "_properties");
				ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__converter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectTypeDescriptionProvider.ReflectedTypeData>.NativeClassPtr, "_converter");
				ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__editors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectTypeDescriptionProvider.ReflectedTypeData>.NativeClassPtr, "_editors");
				ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__editorTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectTypeDescriptionProvider.ReflectedTypeData>.NativeClassPtr, "_editorTypes");
				ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__editorCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectTypeDescriptionProvider.ReflectedTypeData>.NativeClassPtr, "_editorCount");
				ReflectTypeDescriptionProvider.ReflectedTypeData.NativeMethodInfoPtr__ctor_Internal_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider.ReflectedTypeData>.NativeClassPtr, 100668477);
				ReflectTypeDescriptionProvider.ReflectedTypeData.NativeMethodInfoPtr_get_IsPopulated_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider.ReflectedTypeData>.NativeClassPtr, 100668478);
				ReflectTypeDescriptionProvider.ReflectedTypeData.NativeMethodInfoPtr_GetAttributes_Internal_AttributeCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider.ReflectedTypeData>.NativeClassPtr, 100668479);
				ReflectTypeDescriptionProvider.ReflectedTypeData.NativeMethodInfoPtr_GetConverter_Internal_TypeConverter_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider.ReflectedTypeData>.NativeClassPtr, 100668480);
				ReflectTypeDescriptionProvider.ReflectedTypeData.NativeMethodInfoPtr_GetProperties_Internal_PropertyDescriptorCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider.ReflectedTypeData>.NativeClassPtr, 100668481);
				ReflectTypeDescriptionProvider.ReflectedTypeData.NativeMethodInfoPtr_GetTypeFromName_Private_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider.ReflectedTypeData>.NativeClassPtr, 100668482);
				ReflectTypeDescriptionProvider.ReflectedTypeData.NativeMethodInfoPtr_Refresh_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectTypeDescriptionProvider.ReflectedTypeData>.NativeClassPtr, 100668483);
			}

			// Token: 0x06002B38 RID: 11064 RVA: 0x0000257C File Offset: 0x0000077C
			public ReflectedTypeData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000D6B RID: 3435
			// (get) Token: 0x06002B39 RID: 11065 RVA: 0x000D89E0 File Offset: 0x000D6BE0
			// (set) Token: 0x06002B3A RID: 11066 RVA: 0x000D8A14 File Offset: 0x000D6C14
			public unsafe Type _type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000D6C RID: 3436
			// (get) Token: 0x06002B3B RID: 11067 RVA: 0x000D8A3C File Offset: 0x000D6C3C
			// (set) Token: 0x06002B3C RID: 11068 RVA: 0x000D8A70 File Offset: 0x000D6C70
			public unsafe AttributeCollection _attributes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__attributes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AttributeCollection>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__attributes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000D6D RID: 3437
			// (get) Token: 0x06002B3D RID: 11069 RVA: 0x000D8A98 File Offset: 0x000D6C98
			// (set) Token: 0x06002B3E RID: 11070 RVA: 0x000D8ACC File Offset: 0x000D6CCC
			public unsafe EventDescriptorCollection _events
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__events);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventDescriptorCollection>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__events), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000D6E RID: 3438
			// (get) Token: 0x06002B3F RID: 11071 RVA: 0x000D8AF4 File Offset: 0x000D6CF4
			// (set) Token: 0x06002B40 RID: 11072 RVA: 0x000D8B28 File Offset: 0x000D6D28
			public unsafe PropertyDescriptorCollection _properties
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__properties);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__properties), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000D6F RID: 3439
			// (get) Token: 0x06002B41 RID: 11073 RVA: 0x000D8B50 File Offset: 0x000D6D50
			// (set) Token: 0x06002B42 RID: 11074 RVA: 0x000D8B84 File Offset: 0x000D6D84
			public unsafe TypeConverter _converter
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__converter);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeConverter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__converter), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000D70 RID: 3440
			// (get) Token: 0x06002B43 RID: 11075 RVA: 0x000D8BAC File Offset: 0x000D6DAC
			// (set) Token: 0x06002B44 RID: 11076 RVA: 0x000D8BE0 File Offset: 0x000D6DE0
			public unsafe Il2CppReferenceArray<Object> _editors
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__editors);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__editors), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000D71 RID: 3441
			// (get) Token: 0x06002B45 RID: 11077 RVA: 0x000D8C08 File Offset: 0x000D6E08
			// (set) Token: 0x06002B46 RID: 11078 RVA: 0x000D8C3C File Offset: 0x000D6E3C
			public unsafe Il2CppReferenceArray<Type> _editorTypes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__editorTypes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__editorTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000D72 RID: 3442
			// (get) Token: 0x06002B47 RID: 11079 RVA: 0x000D8C64 File Offset: 0x000D6E64
			// (set) Token: 0x06002B48 RID: 11080 RVA: 0x000D8C8C File Offset: 0x000D6E8C
			public unsafe int _editorCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__editorCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectTypeDescriptionProvider.ReflectedTypeData.NativeFieldInfoPtr__editorCount)) = value;
				}
			}

			// Token: 0x040021DA RID: 8666
			private static readonly IntPtr NativeFieldInfoPtr__type;

			// Token: 0x040021DB RID: 8667
			private static readonly IntPtr NativeFieldInfoPtr__attributes;

			// Token: 0x040021DC RID: 8668
			private static readonly IntPtr NativeFieldInfoPtr__events;

			// Token: 0x040021DD RID: 8669
			private static readonly IntPtr NativeFieldInfoPtr__properties;

			// Token: 0x040021DE RID: 8670
			private static readonly IntPtr NativeFieldInfoPtr__converter;

			// Token: 0x040021DF RID: 8671
			private static readonly IntPtr NativeFieldInfoPtr__editors;

			// Token: 0x040021E0 RID: 8672
			private static readonly IntPtr NativeFieldInfoPtr__editorTypes;

			// Token: 0x040021E1 RID: 8673
			private static readonly IntPtr NativeFieldInfoPtr__editorCount;

			// Token: 0x040021E2 RID: 8674
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_0;

			// Token: 0x040021E3 RID: 8675
			private static readonly IntPtr NativeMethodInfoPtr_get_IsPopulated_Internal_get_Boolean_0;

			// Token: 0x040021E4 RID: 8676
			private static readonly IntPtr NativeMethodInfoPtr_GetAttributes_Internal_AttributeCollection_0;

			// Token: 0x040021E5 RID: 8677
			private static readonly IntPtr NativeMethodInfoPtr_GetConverter_Internal_TypeConverter_Object_0;

			// Token: 0x040021E6 RID: 8678
			private static readonly IntPtr NativeMethodInfoPtr_GetProperties_Internal_PropertyDescriptorCollection_0;

			// Token: 0x040021E7 RID: 8679
			private static readonly IntPtr NativeMethodInfoPtr_GetTypeFromName_Private_Type_String_0;

			// Token: 0x040021E8 RID: 8680
			private static readonly IntPtr NativeMethodInfoPtr_Refresh_Internal_Void_0;
		}
	}
}
