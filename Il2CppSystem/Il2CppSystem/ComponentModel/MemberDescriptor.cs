using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002E6 RID: 742
	public class MemberDescriptor : Object
	{
		// Token: 0x06002A7A RID: 10874 RVA: 0x000D4D2C File Offset: 0x000D2F2C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 611129, RefRangeEnd = 611131, XrefRangeStart = 611119, XrefRangeEnd = 611129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MemberDescriptor(string name, Il2CppReferenceArray<Attribute> attributes)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberDescriptor.NativeMethodInfoPtr__ctor_Protected_Void_String_Il2CppReferenceArray_1_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A7B RID: 10875 RVA: 0x000D4DA8 File Offset: 0x000D2FA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 611168, RefRangeEnd = 611170, XrefRangeStart = 611131, XrefRangeEnd = 611168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MemberDescriptor(MemberDescriptor oldMemberDescriptor, Il2CppReferenceArray<Attribute> newAttributes)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(oldMemberDescriptor);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newAttributes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberDescriptor.NativeMethodInfoPtr__ctor_Protected_Void_MemberDescriptor_Il2CppReferenceArray_1_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x06002A7C RID: 10876 RVA: 0x000D4E24 File Offset: 0x000D3024
		// (set) Token: 0x06002A7D RID: 10877 RVA: 0x000D4E88 File Offset: 0x000D3088
		public unsafe virtual Il2CppReferenceArray<Attribute> AttributeArray
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 611170, XrefRangeEnd = 611172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MemberDescriptor.NativeMethodInfoPtr_get_AttributeArray_Protected_Virtual_New_get_Il2CppReferenceArray_1_Attribute_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Attribute>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 611172, XrefRangeEnd = 611179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MemberDescriptor.NativeMethodInfoPtr_set_AttributeArray_Protected_Virtual_New_set_Void_Il2CppReferenceArray_1_Attribute_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x06002A7E RID: 10878 RVA: 0x000D4EEC File Offset: 0x000D30EC
		public unsafe virtual AttributeCollection Attributes
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 611185, RefRangeEnd = 611188, XrefRangeStart = 611179, XrefRangeEnd = 611185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MemberDescriptor.NativeMethodInfoPtr_get_Attributes_Public_Virtual_New_get_AttributeCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AttributeCollection>(intPtr3) : null;
			}
		}

		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x06002A7F RID: 10879 RVA: 0x000D4F50 File Offset: 0x000D3150
		public unsafe virtual string Name
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 611188, XrefRangeEnd = 611190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MemberDescriptor.NativeMethodInfoPtr_get_Name_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x06002A80 RID: 10880 RVA: 0x000D4FA8 File Offset: 0x000D31A8
		public unsafe virtual int NameHashCode
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MemberDescriptor.NativeMethodInfoPtr_get_NameHashCode_Protected_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x06002A81 RID: 10881 RVA: 0x000D5004 File Offset: 0x000D3204
		public unsafe virtual string DisplayName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 611190, XrefRangeEnd = 611198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MemberDescriptor.NativeMethodInfoPtr_get_DisplayName_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002A82 RID: 10882 RVA: 0x000D505C File Offset: 0x000D325C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 611206, RefRangeEnd = 611208, XrefRangeStart = 611198, XrefRangeEnd = 611206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckAttributesValid()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberDescriptor.NativeMethodInfoPtr_CheckAttributesValid_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A83 RID: 10883 RVA: 0x000D50A0 File Offset: 0x000D32A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 611208, XrefRangeEnd = 611212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual AttributeCollection CreateAttributeCollection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MemberDescriptor.NativeMethodInfoPtr_CreateAttributeCollection_Protected_Virtual_New_AttributeCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AttributeCollection>(intPtr3) : null;
		}

		// Token: 0x06002A84 RID: 10884 RVA: 0x000D5104 File Offset: 0x000D3304
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 611212, XrefRangeEnd = 611226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MemberDescriptor.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002A85 RID: 10885 RVA: 0x000D5178 File Offset: 0x000D3378
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 611226, XrefRangeEnd = 611231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void FillAttributes(IList attributeList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributeList);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MemberDescriptor.NativeMethodInfoPtr_FillAttributes_Protected_Virtual_New_Void_IList_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002A86 RID: 10886 RVA: 0x000D51DC File Offset: 0x000D33DC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 611290, RefRangeEnd = 611293, XrefRangeStart = 611231, XrefRangeEnd = 611290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FilterAttributesIfNeeded()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberDescriptor.NativeMethodInfoPtr_FilterAttributesIfNeeded_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A87 RID: 10887 RVA: 0x000D5220 File Offset: 0x000D3420
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 611293, XrefRangeEnd = 611295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo FindMethod(Type componentClass, string name, Il2CppReferenceArray<Type> args, Type returnType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(componentClass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(returnType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberDescriptor.NativeMethodInfoPtr_FindMethod_Protected_Static_MethodInfo_Type_String_Il2CppReferenceArray_1_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
		}

		// Token: 0x06002A88 RID: 10888 RVA: 0x000D52C8 File Offset: 0x000D34C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 611299, RefRangeEnd = 611301, XrefRangeStart = 611295, XrefRangeEnd = 611299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo FindMethod(Type componentClass, string name, Il2CppReferenceArray<Type> args, Type returnType, bool publicOnly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(componentClass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(returnType);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref publicOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberDescriptor.NativeMethodInfoPtr_FindMethod_Protected_Static_MethodInfo_Type_String_Il2CppReferenceArray_1_Type_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
		}

		// Token: 0x06002A89 RID: 10889 RVA: 0x000D5384 File Offset: 0x000D3584
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MemberDescriptor.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002A8A RID: 10890 RVA: 0x000D53E0 File Offset: 0x000D35E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 611301, XrefRangeEnd = 611323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object GetInvocationTarget(Type type, Object instance)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MemberDescriptor.NativeMethodInfoPtr_GetInvocationTarget_Protected_Virtual_New_Object_Type_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002A8B RID: 10891 RVA: 0x000D5470 File Offset: 0x000D3670
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 611332, RefRangeEnd = 611337, XrefRangeStart = 611323, XrefRangeEnd = 611332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISite GetSite(Object component)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberDescriptor.NativeMethodInfoPtr_GetSite_Protected_Static_ISite_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISite>(intPtr3) : null;
			}
		}

		// Token: 0x06002A8C RID: 10892 RVA: 0x000D54D0 File Offset: 0x000D36D0
		// Note: this type is marked as 'beforefieldinit'.
		static MemberDescriptor()
		{
			Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "MemberDescriptor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr);
			MemberDescriptor.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, "name");
			MemberDescriptor.NativeFieldInfoPtr_displayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, "displayName");
			MemberDescriptor.NativeFieldInfoPtr_nameHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, "nameHash");
			MemberDescriptor.NativeFieldInfoPtr_attributeCollection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, "attributeCollection");
			MemberDescriptor.NativeFieldInfoPtr_attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, "attributes");
			MemberDescriptor.NativeFieldInfoPtr_originalAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, "originalAttributes");
			MemberDescriptor.NativeFieldInfoPtr_attributesFiltered = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, "attributesFiltered");
			MemberDescriptor.NativeFieldInfoPtr_attributesFilled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, "attributesFilled");
			MemberDescriptor.NativeFieldInfoPtr_metadataVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, "metadataVersion");
			MemberDescriptor.NativeFieldInfoPtr_category = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, "category");
			MemberDescriptor.NativeFieldInfoPtr_description = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, "description");
			MemberDescriptor.NativeFieldInfoPtr_lockCookie = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, "lockCookie");
			MemberDescriptor.NativeMethodInfoPtr__ctor_Protected_Void_String_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, 100668403);
			MemberDescriptor.NativeMethodInfoPtr__ctor_Protected_Void_MemberDescriptor_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, 100668404);
			MemberDescriptor.NativeMethodInfoPtr_get_AttributeArray_Protected_Virtual_New_get_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, 100668405);
			MemberDescriptor.NativeMethodInfoPtr_set_AttributeArray_Protected_Virtual_New_set_Void_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, 100668406);
			MemberDescriptor.NativeMethodInfoPtr_get_Attributes_Public_Virtual_New_get_AttributeCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, 100668407);
			MemberDescriptor.NativeMethodInfoPtr_get_Name_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, 100668408);
			MemberDescriptor.NativeMethodInfoPtr_get_NameHashCode_Protected_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, 100668409);
			MemberDescriptor.NativeMethodInfoPtr_get_DisplayName_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, 100668410);
			MemberDescriptor.NativeMethodInfoPtr_CheckAttributesValid_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, 100668411);
			MemberDescriptor.NativeMethodInfoPtr_CreateAttributeCollection_Protected_Virtual_New_AttributeCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, 100668412);
			MemberDescriptor.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, 100668413);
			MemberDescriptor.NativeMethodInfoPtr_FillAttributes_Protected_Virtual_New_Void_IList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, 100668414);
			MemberDescriptor.NativeMethodInfoPtr_FilterAttributesIfNeeded_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, 100668415);
			MemberDescriptor.NativeMethodInfoPtr_FindMethod_Protected_Static_MethodInfo_Type_String_Il2CppReferenceArray_1_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, 100668416);
			MemberDescriptor.NativeMethodInfoPtr_FindMethod_Protected_Static_MethodInfo_Type_String_Il2CppReferenceArray_1_Type_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, 100668417);
			MemberDescriptor.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, 100668418);
			MemberDescriptor.NativeMethodInfoPtr_GetInvocationTarget_Protected_Virtual_New_Object_Type_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, 100668419);
			MemberDescriptor.NativeMethodInfoPtr_GetSite_Protected_Static_ISite_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberDescriptor>.NativeClassPtr, 100668420);
		}

		// Token: 0x06002A8D RID: 10893 RVA: 0x0000257C File Offset: 0x0000077C
		public MemberDescriptor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06002A8E RID: 10894 RVA: 0x000D5758 File Offset: 0x000D3958
		// (set) Token: 0x06002A8F RID: 10895 RVA: 0x000D5781 File Offset: 0x000D3981
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06002A90 RID: 10896 RVA: 0x000D57A8 File Offset: 0x000D39A8
		// (set) Token: 0x06002A91 RID: 10897 RVA: 0x000D57D1 File Offset: 0x000D39D1
		public unsafe string displayName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_displayName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_displayName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06002A92 RID: 10898 RVA: 0x000D57F8 File Offset: 0x000D39F8
		// (set) Token: 0x06002A93 RID: 10899 RVA: 0x000D5820 File Offset: 0x000D3A20
		public unsafe int nameHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_nameHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_nameHash)) = value;
			}
		}

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06002A94 RID: 10900 RVA: 0x000D5844 File Offset: 0x000D3A44
		// (set) Token: 0x06002A95 RID: 10901 RVA: 0x000D5878 File Offset: 0x000D3A78
		public unsafe AttributeCollection attributeCollection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_attributeCollection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AttributeCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_attributeCollection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06002A96 RID: 10902 RVA: 0x000D58A0 File Offset: 0x000D3AA0
		// (set) Token: 0x06002A97 RID: 10903 RVA: 0x000D58D4 File Offset: 0x000D3AD4
		public unsafe Il2CppReferenceArray<Attribute> attributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_attributes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Attribute>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_attributes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x06002A98 RID: 10904 RVA: 0x000D58FC File Offset: 0x000D3AFC
		// (set) Token: 0x06002A99 RID: 10905 RVA: 0x000D5930 File Offset: 0x000D3B30
		public unsafe Il2CppReferenceArray<Attribute> originalAttributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_originalAttributes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Attribute>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_originalAttributes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x06002A9A RID: 10906 RVA: 0x000D5958 File Offset: 0x000D3B58
		// (set) Token: 0x06002A9B RID: 10907 RVA: 0x000D5980 File Offset: 0x000D3B80
		public unsafe bool attributesFiltered
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_attributesFiltered);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_attributesFiltered)) = value;
			}
		}

		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x06002A9C RID: 10908 RVA: 0x000D59A4 File Offset: 0x000D3BA4
		// (set) Token: 0x06002A9D RID: 10909 RVA: 0x000D59CC File Offset: 0x000D3BCC
		public unsafe bool attributesFilled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_attributesFilled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_attributesFilled)) = value;
			}
		}

		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x06002A9E RID: 10910 RVA: 0x000D59F0 File Offset: 0x000D3BF0
		// (set) Token: 0x06002A9F RID: 10911 RVA: 0x000D5A18 File Offset: 0x000D3C18
		public unsafe int metadataVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_metadataVersion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_metadataVersion)) = value;
			}
		}

		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x06002AA0 RID: 10912 RVA: 0x000D5A3C File Offset: 0x000D3C3C
		// (set) Token: 0x06002AA1 RID: 10913 RVA: 0x000D5A65 File Offset: 0x000D3C65
		public unsafe string category
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_category);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_category), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x06002AA2 RID: 10914 RVA: 0x000D5A8C File Offset: 0x000D3C8C
		// (set) Token: 0x06002AA3 RID: 10915 RVA: 0x000D5AB5 File Offset: 0x000D3CB5
		public unsafe string description
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_description);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_description), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x06002AA4 RID: 10916 RVA: 0x000D5ADC File Offset: 0x000D3CDC
		// (set) Token: 0x06002AA5 RID: 10917 RVA: 0x000D5B10 File Offset: 0x000D3D10
		public unsafe Object lockCookie
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_lockCookie);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberDescriptor.NativeFieldInfoPtr_lockCookie), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400215E RID: 8542
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x0400215F RID: 8543
		private static readonly IntPtr NativeFieldInfoPtr_displayName;

		// Token: 0x04002160 RID: 8544
		private static readonly IntPtr NativeFieldInfoPtr_nameHash;

		// Token: 0x04002161 RID: 8545
		private static readonly IntPtr NativeFieldInfoPtr_attributeCollection;

		// Token: 0x04002162 RID: 8546
		private static readonly IntPtr NativeFieldInfoPtr_attributes;

		// Token: 0x04002163 RID: 8547
		private static readonly IntPtr NativeFieldInfoPtr_originalAttributes;

		// Token: 0x04002164 RID: 8548
		private static readonly IntPtr NativeFieldInfoPtr_attributesFiltered;

		// Token: 0x04002165 RID: 8549
		private static readonly IntPtr NativeFieldInfoPtr_attributesFilled;

		// Token: 0x04002166 RID: 8550
		private static readonly IntPtr NativeFieldInfoPtr_metadataVersion;

		// Token: 0x04002167 RID: 8551
		private static readonly IntPtr NativeFieldInfoPtr_category;

		// Token: 0x04002168 RID: 8552
		private static readonly IntPtr NativeFieldInfoPtr_description;

		// Token: 0x04002169 RID: 8553
		private static readonly IntPtr NativeFieldInfoPtr_lockCookie;

		// Token: 0x0400216A RID: 8554
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_String_Il2CppReferenceArray_1_Attribute_0;

		// Token: 0x0400216B RID: 8555
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_MemberDescriptor_Il2CppReferenceArray_1_Attribute_0;

		// Token: 0x0400216C RID: 8556
		private static readonly IntPtr NativeMethodInfoPtr_get_AttributeArray_Protected_Virtual_New_get_Il2CppReferenceArray_1_Attribute_0;

		// Token: 0x0400216D RID: 8557
		private static readonly IntPtr NativeMethodInfoPtr_set_AttributeArray_Protected_Virtual_New_set_Void_Il2CppReferenceArray_1_Attribute_0;

		// Token: 0x0400216E RID: 8558
		private static readonly IntPtr NativeMethodInfoPtr_get_Attributes_Public_Virtual_New_get_AttributeCollection_0;

		// Token: 0x0400216F RID: 8559
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Virtual_New_get_String_0;

		// Token: 0x04002170 RID: 8560
		private static readonly IntPtr NativeMethodInfoPtr_get_NameHashCode_Protected_Virtual_New_get_Int32_0;

		// Token: 0x04002171 RID: 8561
		private static readonly IntPtr NativeMethodInfoPtr_get_DisplayName_Public_Virtual_New_get_String_0;

		// Token: 0x04002172 RID: 8562
		private static readonly IntPtr NativeMethodInfoPtr_CheckAttributesValid_Private_Void_0;

		// Token: 0x04002173 RID: 8563
		private static readonly IntPtr NativeMethodInfoPtr_CreateAttributeCollection_Protected_Virtual_New_AttributeCollection_0;

		// Token: 0x04002174 RID: 8564
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04002175 RID: 8565
		private static readonly IntPtr NativeMethodInfoPtr_FillAttributes_Protected_Virtual_New_Void_IList_0;

		// Token: 0x04002176 RID: 8566
		private static readonly IntPtr NativeMethodInfoPtr_FilterAttributesIfNeeded_Private_Void_0;

		// Token: 0x04002177 RID: 8567
		private static readonly IntPtr NativeMethodInfoPtr_FindMethod_Protected_Static_MethodInfo_Type_String_Il2CppReferenceArray_1_Type_Type_0;

		// Token: 0x04002178 RID: 8568
		private static readonly IntPtr NativeMethodInfoPtr_FindMethod_Protected_Static_MethodInfo_Type_String_Il2CppReferenceArray_1_Type_Type_Boolean_0;

		// Token: 0x04002179 RID: 8569
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400217A RID: 8570
		private static readonly IntPtr NativeMethodInfoPtr_GetInvocationTarget_Protected_Virtual_New_Object_Type_Object_0;

		// Token: 0x0400217B RID: 8571
		private static readonly IntPtr NativeMethodInfoPtr_GetSite_Protected_Static_ISite_Object_0;
	}
}
