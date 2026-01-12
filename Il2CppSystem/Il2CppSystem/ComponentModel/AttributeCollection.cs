using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x02000296 RID: 662
	public class AttributeCollection : Object
	{
		// Token: 0x0600272E RID: 10030 RVA: 0x000C2E78 File Offset: 0x000C1078
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 606445, RefRangeEnd = 606453, XrefRangeStart = 606439, XrefRangeEnd = 606445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AttributeCollection(Il2CppReferenceArray<Attribute> attributes = null)
		{
			if (attributes == null)
			{
				attributes = new Il2CppReferenceArray<Attribute>(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AttributeCollection>.NativeClassPtr));
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributeCollection.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x0600272F RID: 10031 RVA: 0x000C2EF0 File Offset: 0x000C10F0
		public unsafe virtual Il2CppReferenceArray<Attribute> Attributes
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AttributeCollection.NativeMethodInfoPtr_get_Attributes_Protected_Virtual_New_get_Il2CppReferenceArray_1_Attribute_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Attribute>>(intPtr3) : null;
			}
		}

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x06002730 RID: 10032 RVA: 0x000C2F54 File Offset: 0x000C1154
		public unsafe int Count
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 606453, RefRangeEnd = 606458, XrefRangeStart = 606453, XrefRangeEnd = 606453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributeCollection.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000C61 RID: 3169
		public unsafe virtual Attribute this[Type attributeType]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 606458, XrefRangeEnd = 606495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AttributeCollection.NativeMethodInfoPtr_get_Item_Public_Virtual_New_get_Attribute_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Attribute>(intPtr3) : null;
				}
			}
		}

		// Token: 0x06002732 RID: 10034 RVA: 0x000C301C File Offset: 0x000C121C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 606496, RefRangeEnd = 606498, XrefRangeStart = 606495, XrefRangeEnd = 606496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Contains(Attribute attribute)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attribute);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributeCollection.NativeMethodInfoPtr_Contains_Public_Boolean_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002733 RID: 10035 RVA: 0x000C3084 File Offset: 0x000C1284
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 606555, RefRangeEnd = 606557, XrefRangeStart = 606498, XrefRangeEnd = 606555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Attribute GetDefaultAttribute(Type attributeType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributeCollection.NativeMethodInfoPtr_GetDefaultAttribute_Protected_Attribute_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Attribute>(intPtr3) : null;
			}
		}

		// Token: 0x06002734 RID: 10036 RVA: 0x000C30F4 File Offset: 0x000C12F4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 606559, RefRangeEnd = 606562, XrefRangeStart = 606557, XrefRangeEnd = 606559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributeCollection.NativeMethodInfoPtr_GetEnumerator_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x06002735 RID: 10037 RVA: 0x000C314C File Offset: 0x000C134C
		public unsafe virtual bool System.Collections.ICollection.IsSynchronized
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributeCollection.NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x06002736 RID: 10038 RVA: 0x000C319C File Offset: 0x000C139C
		public unsafe virtual Object System.Collections.ICollection.SyncRoot
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributeCollection.NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x06002737 RID: 10039 RVA: 0x000C31F4 File Offset: 0x000C13F4
		public unsafe virtual int System.Collections.ICollection.Count
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 606453, RefRangeEnd = 606458, XrefRangeStart = 606453, XrefRangeEnd = 606458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributeCollection.NativeMethodInfoPtr_System_Collections_ICollection_get_Count_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002738 RID: 10040 RVA: 0x000C3244 File Offset: 0x000C1444
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 606559, RefRangeEnd = 606562, XrefRangeStart = 606559, XrefRangeEnd = 606562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributeCollection.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06002739 RID: 10041 RVA: 0x000C329C File Offset: 0x000C149C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 606563, RefRangeEnd = 606565, XrefRangeStart = 606562, XrefRangeEnd = 606563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CopyTo(Array array, int index)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributeCollection.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Array_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600273A RID: 10042 RVA: 0x000C3308 File Offset: 0x000C1508
		public AttributeCollection(params Attribute[] attributes)
			: this(new Il2CppReferenceArray<Attribute>(attributes))
		{
		}

		// Token: 0x0600273B RID: 10043 RVA: 0x000C331C File Offset: 0x000C151C
		// Note: this type is marked as 'beforefieldinit'.
		static AttributeCollection()
		{
			Il2CppClassPointerStore<AttributeCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "AttributeCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AttributeCollection>.NativeClassPtr);
			AttributeCollection.NativeFieldInfoPtr_Empty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttributeCollection>.NativeClassPtr, "Empty");
			AttributeCollection.NativeFieldInfoPtr_s_defaultAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttributeCollection>.NativeClassPtr, "s_defaultAttributes");
			AttributeCollection.NativeFieldInfoPtr__attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttributeCollection>.NativeClassPtr, "_attributes");
			AttributeCollection.NativeFieldInfoPtr_s_internalSyncObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttributeCollection>.NativeClassPtr, "s_internalSyncObject");
			AttributeCollection.NativeFieldInfoPtr__foundAttributeTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttributeCollection>.NativeClassPtr, "_foundAttributeTypes");
			AttributeCollection.NativeFieldInfoPtr__index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttributeCollection>.NativeClassPtr, "_index");
			AttributeCollection.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributeCollection>.NativeClassPtr, 100667936);
			AttributeCollection.NativeMethodInfoPtr_get_Attributes_Protected_Virtual_New_get_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributeCollection>.NativeClassPtr, 100667937);
			AttributeCollection.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributeCollection>.NativeClassPtr, 100667938);
			AttributeCollection.NativeMethodInfoPtr_get_Item_Public_Virtual_New_get_Attribute_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributeCollection>.NativeClassPtr, 100667939);
			AttributeCollection.NativeMethodInfoPtr_Contains_Public_Boolean_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributeCollection>.NativeClassPtr, 100667940);
			AttributeCollection.NativeMethodInfoPtr_GetDefaultAttribute_Protected_Attribute_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributeCollection>.NativeClassPtr, 100667941);
			AttributeCollection.NativeMethodInfoPtr_GetEnumerator_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributeCollection>.NativeClassPtr, 100667942);
			AttributeCollection.NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributeCollection>.NativeClassPtr, 100667943);
			AttributeCollection.NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributeCollection>.NativeClassPtr, 100667944);
			AttributeCollection.NativeMethodInfoPtr_System_Collections_ICollection_get_Count_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributeCollection>.NativeClassPtr, 100667945);
			AttributeCollection.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributeCollection>.NativeClassPtr, 100667946);
			AttributeCollection.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributeCollection>.NativeClassPtr, 100667947);
		}

		// Token: 0x0600273C RID: 10044 RVA: 0x0000257C File Offset: 0x0000077C
		public AttributeCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x0600273D RID: 10045 RVA: 0x000C34B4 File Offset: 0x000C16B4
		// (set) Token: 0x0600273E RID: 10046 RVA: 0x000C34DF File Offset: 0x000C16DF
		public unsafe static AttributeCollection Empty
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AttributeCollection.NativeFieldInfoPtr_Empty, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AttributeCollection>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AttributeCollection.NativeFieldInfoPtr_Empty, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x0600273F RID: 10047 RVA: 0x000C34F4 File Offset: 0x000C16F4
		// (set) Token: 0x06002740 RID: 10048 RVA: 0x000C351F File Offset: 0x000C171F
		public unsafe static Hashtable s_defaultAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AttributeCollection.NativeFieldInfoPtr_s_defaultAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AttributeCollection.NativeFieldInfoPtr_s_defaultAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x06002741 RID: 10049 RVA: 0x000C3534 File Offset: 0x000C1734
		// (set) Token: 0x06002742 RID: 10050 RVA: 0x000C3568 File Offset: 0x000C1768
		public unsafe Il2CppReferenceArray<Attribute> _attributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributeCollection.NativeFieldInfoPtr__attributes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Attribute>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributeCollection.NativeFieldInfoPtr__attributes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x06002743 RID: 10051 RVA: 0x000C3590 File Offset: 0x000C1790
		// (set) Token: 0x06002744 RID: 10052 RVA: 0x000C35BB File Offset: 0x000C17BB
		public unsafe static Object s_internalSyncObject
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AttributeCollection.NativeFieldInfoPtr_s_internalSyncObject, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AttributeCollection.NativeFieldInfoPtr_s_internalSyncObject, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x06002745 RID: 10053 RVA: 0x000C35D0 File Offset: 0x000C17D0
		// (set) Token: 0x06002746 RID: 10054 RVA: 0x000C3604 File Offset: 0x000C1804
		public unsafe Il2CppReferenceArray<AttributeCollection.AttributeEntry> _foundAttributeTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributeCollection.NativeFieldInfoPtr__foundAttributeTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AttributeCollection.AttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributeCollection.NativeFieldInfoPtr__foundAttributeTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x06002747 RID: 10055 RVA: 0x000C362C File Offset: 0x000C182C
		// (set) Token: 0x06002748 RID: 10056 RVA: 0x000C3654 File Offset: 0x000C1854
		public unsafe int _index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributeCollection.NativeFieldInfoPtr__index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributeCollection.NativeFieldInfoPtr__index)) = value;
			}
		}

		// Token: 0x04001F1F RID: 7967
		private static readonly IntPtr NativeFieldInfoPtr_Empty;

		// Token: 0x04001F20 RID: 7968
		private static readonly IntPtr NativeFieldInfoPtr_s_defaultAttributes;

		// Token: 0x04001F21 RID: 7969
		private static readonly IntPtr NativeFieldInfoPtr__attributes;

		// Token: 0x04001F22 RID: 7970
		private static readonly IntPtr NativeFieldInfoPtr_s_internalSyncObject;

		// Token: 0x04001F23 RID: 7971
		private static readonly IntPtr NativeFieldInfoPtr__foundAttributeTypes;

		// Token: 0x04001F24 RID: 7972
		private static readonly IntPtr NativeFieldInfoPtr__index;

		// Token: 0x04001F25 RID: 7973
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_Attribute_0;

		// Token: 0x04001F26 RID: 7974
		private static readonly IntPtr NativeMethodInfoPtr_get_Attributes_Protected_Virtual_New_get_Il2CppReferenceArray_1_Attribute_0;

		// Token: 0x04001F27 RID: 7975
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x04001F28 RID: 7976
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Virtual_New_get_Attribute_Type_0;

		// Token: 0x04001F29 RID: 7977
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Boolean_Attribute_0;

		// Token: 0x04001F2A RID: 7978
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultAttribute_Protected_Attribute_Type_0;

		// Token: 0x04001F2B RID: 7979
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_IEnumerator_0;

		// Token: 0x04001F2C RID: 7980
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04001F2D RID: 7981
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04001F2E RID: 7982
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_get_Count_Private_Virtual_Final_New_get_Int32_0;

		// Token: 0x04001F2F RID: 7983
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x04001F30 RID: 7984
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Array_Int32_0;

		// Token: 0x02000297 RID: 663
		public sealed class AttributeEntry : ValueType
		{
			// Token: 0x06002749 RID: 10057 RVA: 0x000C3678 File Offset: 0x000C1878
			// Note: this type is marked as 'beforefieldinit'.
			static AttributeEntry()
			{
				Il2CppClassPointerStore<AttributeCollection.AttributeEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AttributeCollection>.NativeClassPtr, "AttributeEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AttributeCollection.AttributeEntry>.NativeClassPtr);
				AttributeCollection.AttributeEntry.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttributeCollection.AttributeEntry>.NativeClassPtr, "type");
				AttributeCollection.AttributeEntry.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttributeCollection.AttributeEntry>.NativeClassPtr, "index");
			}

			// Token: 0x0600274A RID: 10058 RVA: 0x000042F3 File Offset: 0x000024F3
			public AttributeEntry(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600274B RID: 10059 RVA: 0x000C36CB File Offset: 0x000C18CB
			public AttributeEntry()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AttributeCollection.AttributeEntry>.NativeClassPtr))
			{
			}

			// Token: 0x17000C65 RID: 3173
			// (get) Token: 0x0600274C RID: 10060 RVA: 0x000C36E0 File Offset: 0x000C18E0
			// (set) Token: 0x0600274D RID: 10061 RVA: 0x000C3714 File Offset: 0x000C1914
			public unsafe Type type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributeCollection.AttributeEntry.NativeFieldInfoPtr_type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributeCollection.AttributeEntry.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C66 RID: 3174
			// (get) Token: 0x0600274E RID: 10062 RVA: 0x000C373C File Offset: 0x000C193C
			// (set) Token: 0x0600274F RID: 10063 RVA: 0x000C3764 File Offset: 0x000C1964
			public unsafe int index
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributeCollection.AttributeEntry.NativeFieldInfoPtr_index);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributeCollection.AttributeEntry.NativeFieldInfoPtr_index)) = value;
				}
			}

			// Token: 0x04001F31 RID: 7985
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x04001F32 RID: 7986
			private static readonly IntPtr NativeFieldInfoPtr_index;
		}
	}
}
