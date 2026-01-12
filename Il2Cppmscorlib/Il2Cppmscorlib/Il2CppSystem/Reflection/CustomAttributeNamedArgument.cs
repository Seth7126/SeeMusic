using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x0200061A RID: 1562
	public sealed class CustomAttributeNamedArgument : ValueType
	{
		// Token: 0x06004885 RID: 18565 RVA: 0x00187A30 File Offset: 0x00185C30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1342034, XrefRangeEnd = 1342039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CustomAttributeNamedArgument(Type attributeType, string memberName, bool isField, CustomAttributeTypedArgument typedValue)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(memberName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isField;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(typedValue));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeNamedArgument.NativeMethodInfoPtr__ctor_Internal_Void_Type_String_Boolean_CustomAttributeTypedArgument_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004886 RID: 18566 RVA: 0x00187AE0 File Offset: 0x00185CE0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1342076, RefRangeEnd = 1342084, XrefRangeStart = 1342039, XrefRangeEnd = 1342076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CustomAttributeNamedArgument(MemberInfo memberInfo, Object value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(memberInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeNamedArgument.NativeMethodInfoPtr__ctor_Public_Void_MemberInfo_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004887 RID: 18567 RVA: 0x00187B60 File Offset: 0x00185D60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1342084, XrefRangeEnd = 1342104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CustomAttributeNamedArgument(MemberInfo memberInfo, CustomAttributeTypedArgument typedArgument)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(memberInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(typedArgument));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeNamedArgument.NativeMethodInfoPtr__ctor_Public_Void_MemberInfo_CustomAttributeTypedArgument_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001152 RID: 4434
		// (get) Token: 0x06004888 RID: 18568 RVA: 0x00187BE4 File Offset: 0x00185DE4
		public unsafe CustomAttributeTypedArgument TypedValue
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 722961, RefRangeEnd = 722967, XrefRangeStart = 722961, XrefRangeEnd = 722967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeNamedArgument.NativeMethodInfoPtr_get_TypedValue_Public_get_CustomAttributeTypedArgument_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new CustomAttributeTypedArgument(intPtr);
			}
		}

		// Token: 0x17001153 RID: 4435
		// (get) Token: 0x06004889 RID: 18569 RVA: 0x00187C34 File Offset: 0x00185E34
		public unsafe bool IsField
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeNamedArgument.NativeMethodInfoPtr_get_IsField_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001154 RID: 4436
		// (get) Token: 0x0600488A RID: 18570 RVA: 0x00187C8C File Offset: 0x00185E8C
		public unsafe string MemberName
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeNamedArgument.NativeMethodInfoPtr_get_MemberName_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001155 RID: 4437
		// (get) Token: 0x0600488B RID: 18571 RVA: 0x00187CDC File Offset: 0x00185EDC
		public unsafe MemberInfo MemberInfo
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1342104, XrefRangeEnd = 1342115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeNamedArgument.NativeMethodInfoPtr_get_MemberInfo_Public_get_MemberInfo_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr3) : null;
			}
		}

		// Token: 0x0600488C RID: 18572 RVA: 0x00187D38 File Offset: 0x00185F38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1342118, RefRangeEnd = 1342119, XrefRangeStart = 1342115, XrefRangeEnd = 1342118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeNamedArgument.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600488D RID: 18573 RVA: 0x00187DA4 File Offset: 0x00185FA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1342123, RefRangeEnd = 1342124, XrefRangeStart = 1342119, XrefRangeEnd = 1342123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeNamedArgument.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600488E RID: 18574 RVA: 0x00187DFC File Offset: 0x00185FFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1342124, XrefRangeEnd = 1342130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(CustomAttributeNamedArgument left, CustomAttributeNamedArgument right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(left));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(right));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeNamedArgument.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_CustomAttributeNamedArgument_CustomAttributeNamedArgument_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600488F RID: 18575 RVA: 0x00187E78 File Offset: 0x00186078
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1342130, XrefRangeEnd = 1342136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(CustomAttributeNamedArgument left, CustomAttributeNamedArgument right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(left));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(right));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeNamedArgument.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_CustomAttributeNamedArgument_CustomAttributeNamedArgument_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004890 RID: 18576 RVA: 0x00187EF4 File Offset: 0x001860F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1342175, RefRangeEnd = 1342176, XrefRangeStart = 1342136, XrefRangeEnd = 1342175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeNamedArgument.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06004891 RID: 18577 RVA: 0x00187F44 File Offset: 0x00186144
		// Note: this type is marked as 'beforefieldinit'.
		static CustomAttributeNamedArgument()
		{
			Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "CustomAttributeNamedArgument");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr);
			CustomAttributeNamedArgument.NativeFieldInfoPtr_field_Private_CustomAttributeTypedArgument_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr, "<TypedValue>k__BackingField");
			CustomAttributeNamedArgument.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr, "<IsField>k__BackingField");
			CustomAttributeNamedArgument.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr, "<MemberName>k__BackingField");
			CustomAttributeNamedArgument.NativeFieldInfoPtr__attributeType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr, "_attributeType");
			CustomAttributeNamedArgument.NativeFieldInfoPtr__lazyMemberInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr, "_lazyMemberInfo");
			CustomAttributeNamedArgument.NativeMethodInfoPtr__ctor_Internal_Void_Type_String_Boolean_CustomAttributeTypedArgument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr, 100672977);
			CustomAttributeNamedArgument.NativeMethodInfoPtr__ctor_Public_Void_MemberInfo_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr, 100672978);
			CustomAttributeNamedArgument.NativeMethodInfoPtr__ctor_Public_Void_MemberInfo_CustomAttributeTypedArgument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr, 100672979);
			CustomAttributeNamedArgument.NativeMethodInfoPtr_get_TypedValue_Public_get_CustomAttributeTypedArgument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr, 100672980);
			CustomAttributeNamedArgument.NativeMethodInfoPtr_get_IsField_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr, 100672981);
			CustomAttributeNamedArgument.NativeMethodInfoPtr_get_MemberName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr, 100672982);
			CustomAttributeNamedArgument.NativeMethodInfoPtr_get_MemberInfo_Public_get_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr, 100672983);
			CustomAttributeNamedArgument.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr, 100672984);
			CustomAttributeNamedArgument.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr, 100672985);
			CustomAttributeNamedArgument.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_CustomAttributeNamedArgument_CustomAttributeNamedArgument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr, 100672986);
			CustomAttributeNamedArgument.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_CustomAttributeNamedArgument_CustomAttributeNamedArgument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr, 100672987);
			CustomAttributeNamedArgument.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr, 100672988);
		}

		// Token: 0x06004892 RID: 18578 RVA: 0x00007B0B File Offset: 0x00005D0B
		public CustomAttributeNamedArgument(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06004893 RID: 18579 RVA: 0x001880C8 File Offset: 0x001862C8
		public CustomAttributeNamedArgument()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CustomAttributeNamedArgument>.NativeClassPtr))
		{
		}

		// Token: 0x1700114D RID: 4429
		// (get) Token: 0x06004894 RID: 18580 RVA: 0x001880DC File Offset: 0x001862DC
		// (set) Token: 0x06004895 RID: 18581 RVA: 0x0018810E File Offset: 0x0018630E
		public CustomAttributeTypedArgument field_Private_CustomAttributeTypedArgument_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeNamedArgument.NativeFieldInfoPtr_field_Private_CustomAttributeTypedArgument_0);
				return new CustomAttributeTypedArgument(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CustomAttributeTypedArgument>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeNamedArgument.NativeFieldInfoPtr_field_Private_CustomAttributeTypedArgument_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CustomAttributeTypedArgument>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700114E RID: 4430
		// (get) Token: 0x06004896 RID: 18582 RVA: 0x00188144 File Offset: 0x00186344
		// (set) Token: 0x06004897 RID: 18583 RVA: 0x0018816C File Offset: 0x0018636C
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeNamedArgument.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeNamedArgument.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x1700114F RID: 4431
		// (get) Token: 0x06004898 RID: 18584 RVA: 0x00188190 File Offset: 0x00186390
		// (set) Token: 0x06004899 RID: 18585 RVA: 0x001881B9 File Offset: 0x001863B9
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeNamedArgument.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeNamedArgument.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001150 RID: 4432
		// (get) Token: 0x0600489A RID: 18586 RVA: 0x001881E0 File Offset: 0x001863E0
		// (set) Token: 0x0600489B RID: 18587 RVA: 0x00188214 File Offset: 0x00186414
		public unsafe Type _attributeType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeNamedArgument.NativeFieldInfoPtr__attributeType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeNamedArgument.NativeFieldInfoPtr__attributeType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001151 RID: 4433
		// (get) Token: 0x0600489C RID: 18588 RVA: 0x0018823C File Offset: 0x0018643C
		// (set) Token: 0x0600489D RID: 18589 RVA: 0x00188270 File Offset: 0x00186470
		public unsafe MemberInfo _lazyMemberInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeNamedArgument.NativeFieldInfoPtr__lazyMemberInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeNamedArgument.NativeFieldInfoPtr__lazyMemberInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003CBF RID: 15551
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CustomAttributeTypedArgument_0;

		// Token: 0x04003CC0 RID: 15552
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04003CC1 RID: 15553
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04003CC2 RID: 15554
		private static readonly IntPtr NativeFieldInfoPtr__attributeType;

		// Token: 0x04003CC3 RID: 15555
		private static readonly IntPtr NativeFieldInfoPtr__lazyMemberInfo;

		// Token: 0x04003CC4 RID: 15556
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_String_Boolean_CustomAttributeTypedArgument_0;

		// Token: 0x04003CC5 RID: 15557
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MemberInfo_Object_0;

		// Token: 0x04003CC6 RID: 15558
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MemberInfo_CustomAttributeTypedArgument_0;

		// Token: 0x04003CC7 RID: 15559
		private static readonly IntPtr NativeMethodInfoPtr_get_TypedValue_Public_get_CustomAttributeTypedArgument_0;

		// Token: 0x04003CC8 RID: 15560
		private static readonly IntPtr NativeMethodInfoPtr_get_IsField_Public_get_Boolean_0;

		// Token: 0x04003CC9 RID: 15561
		private static readonly IntPtr NativeMethodInfoPtr_get_MemberName_Public_get_String_0;

		// Token: 0x04003CCA RID: 15562
		private static readonly IntPtr NativeMethodInfoPtr_get_MemberInfo_Public_get_MemberInfo_0;

		// Token: 0x04003CCB RID: 15563
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04003CCC RID: 15564
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04003CCD RID: 15565
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_CustomAttributeNamedArgument_CustomAttributeNamedArgument_0;

		// Token: 0x04003CCE RID: 15566
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_CustomAttributeNamedArgument_CustomAttributeNamedArgument_0;

		// Token: 0x04003CCF RID: 15567
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
