using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002B2 RID: 690
	public sealed class ExtenderProvidedPropertyAttribute : Attribute
	{
		// Token: 0x0600286B RID: 10347 RVA: 0x000C982C File Offset: 0x000C7A2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 609231, XrefRangeEnd = 609238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExtenderProvidedPropertyAttribute Create(PropertyDescriptor extenderProperty, Type receiverType, IExtenderProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(extenderProperty);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(receiverType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtenderProvidedPropertyAttribute.NativeMethodInfoPtr_Create_Internal_Static_ExtenderProvidedPropertyAttribute_PropertyDescriptor_Type_IExtenderProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExtenderProvidedPropertyAttribute>(intPtr3) : null;
		}

		// Token: 0x0600286C RID: 10348 RVA: 0x000C98BC File Offset: 0x000C7ABC
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExtenderProvidedPropertyAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExtenderProvidedPropertyAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtenderProvidedPropertyAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x0600286D RID: 10349 RVA: 0x000C9908 File Offset: 0x000C7B08
		// (set) Token: 0x0600286E RID: 10350 RVA: 0x000C9960 File Offset: 0x000C7B60
		public unsafe PropertyDescriptor ExtenderProperty
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtenderProvidedPropertyAttribute.NativeMethodInfoPtr_get_ExtenderProperty_Public_get_PropertyDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptor>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtenderProvidedPropertyAttribute.NativeMethodInfoPtr_set_ExtenderProperty_Private_set_Void_PropertyDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x0600286F RID: 10351 RVA: 0x000C99BC File Offset: 0x000C7BBC
		// (set) Token: 0x06002870 RID: 10352 RVA: 0x000C9A14 File Offset: 0x000C7C14
		public unsafe IExtenderProvider Provider
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtenderProvidedPropertyAttribute.NativeMethodInfoPtr_get_Provider_Public_get_IExtenderProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IExtenderProvider>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtenderProvidedPropertyAttribute.NativeMethodInfoPtr_set_Provider_Private_set_Void_IExtenderProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x06002871 RID: 10353 RVA: 0x000C9A70 File Offset: 0x000C7C70
		// (set) Token: 0x06002872 RID: 10354 RVA: 0x000C9AC8 File Offset: 0x000C7CC8
		public unsafe Type ReceiverType
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtenderProvidedPropertyAttribute.NativeMethodInfoPtr_get_ReceiverType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtenderProvidedPropertyAttribute.NativeMethodInfoPtr_set_ReceiverType_Private_set_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002873 RID: 10355 RVA: 0x000C9B24 File Offset: 0x000C7D24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 609238, XrefRangeEnd = 609240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtenderProvidedPropertyAttribute.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002874 RID: 10356 RVA: 0x000C9B8C File Offset: 0x000C7D8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtenderProvidedPropertyAttribute.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002875 RID: 10357 RVA: 0x000C9BDC File Offset: 0x000C7DDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 609240, XrefRangeEnd = 609244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsDefaultAttribute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtenderProvidedPropertyAttribute.NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002876 RID: 10358 RVA: 0x000C9C2C File Offset: 0x000C7E2C
		// Note: this type is marked as 'beforefieldinit'.
		static ExtenderProvidedPropertyAttribute()
		{
			Il2CppClassPointerStore<ExtenderProvidedPropertyAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "ExtenderProvidedPropertyAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExtenderProvidedPropertyAttribute>.NativeClassPtr);
			ExtenderProvidedPropertyAttribute.NativeFieldInfoPtr_field_Private_PropertyDescriptor_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExtenderProvidedPropertyAttribute>.NativeClassPtr, "<ExtenderProperty>k__BackingField");
			ExtenderProvidedPropertyAttribute.NativeFieldInfoPtr_field_Private_IExtenderProvider_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExtenderProvidedPropertyAttribute>.NativeClassPtr, "<Provider>k__BackingField");
			ExtenderProvidedPropertyAttribute.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExtenderProvidedPropertyAttribute>.NativeClassPtr, "<ReceiverType>k__BackingField");
			ExtenderProvidedPropertyAttribute.NativeMethodInfoPtr_Create_Internal_Static_ExtenderProvidedPropertyAttribute_PropertyDescriptor_Type_IExtenderProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtenderProvidedPropertyAttribute>.NativeClassPtr, 100668109);
			ExtenderProvidedPropertyAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtenderProvidedPropertyAttribute>.NativeClassPtr, 100668110);
			ExtenderProvidedPropertyAttribute.NativeMethodInfoPtr_get_ExtenderProperty_Public_get_PropertyDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtenderProvidedPropertyAttribute>.NativeClassPtr, 100668111);
			ExtenderProvidedPropertyAttribute.NativeMethodInfoPtr_set_ExtenderProperty_Private_set_Void_PropertyDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtenderProvidedPropertyAttribute>.NativeClassPtr, 100668112);
			ExtenderProvidedPropertyAttribute.NativeMethodInfoPtr_get_Provider_Public_get_IExtenderProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtenderProvidedPropertyAttribute>.NativeClassPtr, 100668113);
			ExtenderProvidedPropertyAttribute.NativeMethodInfoPtr_set_Provider_Private_set_Void_IExtenderProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtenderProvidedPropertyAttribute>.NativeClassPtr, 100668114);
			ExtenderProvidedPropertyAttribute.NativeMethodInfoPtr_get_ReceiverType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtenderProvidedPropertyAttribute>.NativeClassPtr, 100668115);
			ExtenderProvidedPropertyAttribute.NativeMethodInfoPtr_set_ReceiverType_Private_set_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtenderProvidedPropertyAttribute>.NativeClassPtr, 100668116);
			ExtenderProvidedPropertyAttribute.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtenderProvidedPropertyAttribute>.NativeClassPtr, 100668117);
			ExtenderProvidedPropertyAttribute.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtenderProvidedPropertyAttribute>.NativeClassPtr, 100668118);
			ExtenderProvidedPropertyAttribute.NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtenderProvidedPropertyAttribute>.NativeClassPtr, 100668119);
		}

		// Token: 0x06002877 RID: 10359 RVA: 0x00003353 File Offset: 0x00001553
		public ExtenderProvidedPropertyAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x06002878 RID: 10360 RVA: 0x000C9D74 File Offset: 0x000C7F74
		// (set) Token: 0x06002879 RID: 10361 RVA: 0x000C9DA8 File Offset: 0x000C7FA8
		public unsafe PropertyDescriptor field_Private_PropertyDescriptor_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtenderProvidedPropertyAttribute.NativeFieldInfoPtr_field_Private_PropertyDescriptor_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtenderProvidedPropertyAttribute.NativeFieldInfoPtr_field_Private_PropertyDescriptor_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x0600287A RID: 10362 RVA: 0x000C9DD0 File Offset: 0x000C7FD0
		// (set) Token: 0x0600287B RID: 10363 RVA: 0x000C9E04 File Offset: 0x000C8004
		public unsafe IExtenderProvider field_Private_IExtenderProvider_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtenderProvidedPropertyAttribute.NativeFieldInfoPtr_field_Private_IExtenderProvider_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IExtenderProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtenderProvidedPropertyAttribute.NativeFieldInfoPtr_field_Private_IExtenderProvider_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x0600287C RID: 10364 RVA: 0x000C9E2C File Offset: 0x000C802C
		// (set) Token: 0x0600287D RID: 10365 RVA: 0x000C9E60 File Offset: 0x000C8060
		public unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtenderProvidedPropertyAttribute.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtenderProvidedPropertyAttribute.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001FF7 RID: 8183
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_PropertyDescriptor_0;

		// Token: 0x04001FF8 RID: 8184
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IExtenderProvider_0;

		// Token: 0x04001FF9 RID: 8185
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x04001FFA RID: 8186
		private static readonly IntPtr NativeMethodInfoPtr_Create_Internal_Static_ExtenderProvidedPropertyAttribute_PropertyDescriptor_Type_IExtenderProvider_0;

		// Token: 0x04001FFB RID: 8187
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001FFC RID: 8188
		private static readonly IntPtr NativeMethodInfoPtr_get_ExtenderProperty_Public_get_PropertyDescriptor_0;

		// Token: 0x04001FFD RID: 8189
		private static readonly IntPtr NativeMethodInfoPtr_set_ExtenderProperty_Private_set_Void_PropertyDescriptor_0;

		// Token: 0x04001FFE RID: 8190
		private static readonly IntPtr NativeMethodInfoPtr_get_Provider_Public_get_IExtenderProvider_0;

		// Token: 0x04001FFF RID: 8191
		private static readonly IntPtr NativeMethodInfoPtr_set_Provider_Private_set_Void_IExtenderProvider_0;

		// Token: 0x04002000 RID: 8192
		private static readonly IntPtr NativeMethodInfoPtr_get_ReceiverType_Public_get_Type_0;

		// Token: 0x04002001 RID: 8193
		private static readonly IntPtr NativeMethodInfoPtr_set_ReceiverType_Private_set_Void_Type_0;

		// Token: 0x04002002 RID: 8194
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04002003 RID: 8195
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04002004 RID: 8196
		private static readonly IntPtr NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0;
	}
}
