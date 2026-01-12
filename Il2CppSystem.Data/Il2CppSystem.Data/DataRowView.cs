using System;
using System.Reflection;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.ComponentModel;

namespace Il2CppSystem.Data
{
	// Token: 0x02000040 RID: 64
	[DefaultMember("Item")]
	public class DataRowView : Object
	{
		// Token: 0x060004BC RID: 1212 RVA: 0x0001E134 File Offset: 0x0001C334
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRowView(DataView dataView, DataRow row)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataRowView>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataView);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(row);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowView.NativeMethodInfoPtr__ctor_Internal_Void_DataView_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0001E1B0 File Offset: 0x0001C3B0
		[CallerCount(1835)]
		[CachedScanResults(RefRangeStart = 506673, RefRangeEnd = 508508, XrefRangeStart = 506673, XrefRangeEnd = 508508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataRowView.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0001E224 File Offset: 0x0001C424
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685340, XrefRangeEnd = 685341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataRowView.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x0001E280 File Offset: 0x0001C480
		public unsafe DataView DataView
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowView.NativeMethodInfoPtr_get_DataView_Public_get_DataView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataView>(intPtr3) : null;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x0001E2D8 File Offset: 0x0001C4D8
		public unsafe DataRowVersion RowVersionDefault
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowView.NativeMethodInfoPtr_get_RowVersionDefault_Private_get_DataRowVersion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x0001E328 File Offset: 0x0001C528
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 685345, RefRangeEnd = 685346, XrefRangeStart = 685341, XrefRangeEnd = 685345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetRecord()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowView.NativeMethodInfoPtr_GetRecord_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x0001E378 File Offset: 0x0001C578
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 685350, RefRangeEnd = 685351, XrefRangeStart = 685346, XrefRangeEnd = 685350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasRecord()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowView.NativeMethodInfoPtr_HasRecord_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x0001E3C8 File Offset: 0x0001C5C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 685367, RefRangeEnd = 685369, XrefRangeStart = 685351, XrefRangeEnd = 685367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetColumnValue(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowView.NativeMethodInfoPtr_GetColumnValue_Internal_Object_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0001E438 File Offset: 0x0001C638
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 685377, RefRangeEnd = 685379, XrefRangeStart = 685369, XrefRangeEnd = 685377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetColumnValue(DataColumn column, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowView.NativeMethodInfoPtr_SetColumnValue_Internal_Void_DataColumn_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0001E4AC File Offset: 0x0001C6AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 685400, RefRangeEnd = 685402, XrefRangeStart = 685379, XrefRangeEnd = 685400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataView CreateChildView(DataRelation relation, bool followParent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(relation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref followParent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowView.NativeMethodInfoPtr_CreateChildView_Public_DataView_DataRelation_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataView>(intPtr3) : null;
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0001E52C File Offset: 0x0001C72C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685402, XrefRangeEnd = 685403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataView CreateChildView(DataRelation relation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(relation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowView.NativeMethodInfoPtr_CreateChildView_Public_DataView_DataRelation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataView>(intPtr3) : null;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x0001E59C File Offset: 0x0001C79C
		public unsafe DataRow Row
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowView.NativeMethodInfoPtr_get_Row_Public_get_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr3) : null;
			}
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0001E5F4 File Offset: 0x0001C7F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685403, XrefRangeEnd = 685404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void EndEdit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowView.NativeMethodInfoPtr_EndEdit_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x0001E638 File Offset: 0x0001C838
		public unsafe bool IsNew
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowView.NativeMethodInfoPtr_get_IsNew_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0001E688 File Offset: 0x0001C888
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685404, XrefRangeEnd = 685408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RaisePropertyChangedEvent(string propName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(propName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowView.NativeMethodInfoPtr_RaisePropertyChangedEvent_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x0001E6E4 File Offset: 0x0001C8E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685408, XrefRangeEnd = 685412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual AttributeCollection System_ComponentModel_ICustomTypeDescriptor_GetAttributes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowView.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetAttributes_Private_Virtual_Final_New_AttributeCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AttributeCollection>(intPtr3) : null;
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x0001E73C File Offset: 0x0001C93C
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual TypeConverter System_ComponentModel_ICustomTypeDescriptor_GetConverter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowView.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetConverter_Private_Virtual_Final_New_TypeConverter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeConverter>(intPtr3) : null;
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0001E794 File Offset: 0x0001C994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685412, XrefRangeEnd = 685425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual PropertyDescriptorCollection System_ComponentModel_ICustomTypeDescriptor_GetProperties()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowView.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x0001E7EC File Offset: 0x0001C9EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685425, XrefRangeEnd = 685430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual PropertyDescriptorCollection System_ComponentModel_ICustomTypeDescriptor_GetProperties(Il2CppReferenceArray<Attribute> attributes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowView.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_Il2CppReferenceArray_1_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
			}
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x0001E85C File Offset: 0x0001CA5C
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object System_ComponentModel_ICustomTypeDescriptor_GetPropertyOwner(PropertyDescriptor pd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowView.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetPropertyOwner_Private_Virtual_Final_New_Object_PropertyDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0001E8CC File Offset: 0x0001CACC
		// Note: this type is marked as 'beforefieldinit'.
		static DataRowView()
		{
			Il2CppClassPointerStore<DataRowView>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataRowView");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataRowView>.NativeClassPtr);
			DataRowView.NativeFieldInfoPtr__dataView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, "_dataView");
			DataRowView.NativeFieldInfoPtr__row = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, "_row");
			DataRowView.NativeFieldInfoPtr__delayBeginEdit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, "_delayBeginEdit");
			DataRowView.NativeFieldInfoPtr_s_zeroPropertyDescriptorCollection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, "s_zeroPropertyDescriptorCollection");
			DataRowView.NativeFieldInfoPtr_PropertyChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, "PropertyChanged");
			DataRowView.NativeMethodInfoPtr__ctor_Internal_Void_DataView_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, 100664111);
			DataRowView.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, 100664112);
			DataRowView.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, 100664113);
			DataRowView.NativeMethodInfoPtr_get_DataView_Public_get_DataView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, 100664114);
			DataRowView.NativeMethodInfoPtr_get_RowVersionDefault_Private_get_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, 100664115);
			DataRowView.NativeMethodInfoPtr_GetRecord_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, 100664116);
			DataRowView.NativeMethodInfoPtr_HasRecord_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, 100664117);
			DataRowView.NativeMethodInfoPtr_GetColumnValue_Internal_Object_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, 100664118);
			DataRowView.NativeMethodInfoPtr_SetColumnValue_Internal_Void_DataColumn_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, 100664119);
			DataRowView.NativeMethodInfoPtr_CreateChildView_Public_DataView_DataRelation_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, 100664120);
			DataRowView.NativeMethodInfoPtr_CreateChildView_Public_DataView_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, 100664121);
			DataRowView.NativeMethodInfoPtr_get_Row_Public_get_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, 100664122);
			DataRowView.NativeMethodInfoPtr_EndEdit_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, 100664123);
			DataRowView.NativeMethodInfoPtr_get_IsNew_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, 100664124);
			DataRowView.NativeMethodInfoPtr_RaisePropertyChangedEvent_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, 100664125);
			DataRowView.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetAttributes_Private_Virtual_Final_New_AttributeCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, 100664126);
			DataRowView.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetConverter_Private_Virtual_Final_New_TypeConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, 100664127);
			DataRowView.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, 100664128);
			DataRowView.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, 100664129);
			DataRowView.NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetPropertyOwner_Private_Virtual_Final_New_Object_PropertyDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowView>.NativeClassPtr, 100664130);
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x000022B0 File Offset: 0x000004B0
		public DataRowView(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x0001EAF0 File Offset: 0x0001CCF0
		// (set) Token: 0x060004D3 RID: 1235 RVA: 0x0001EB24 File Offset: 0x0001CD24
		public unsafe DataView _dataView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRowView.NativeFieldInfoPtr__dataView);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataView>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRowView.NativeFieldInfoPtr__dataView), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x0001EB4C File Offset: 0x0001CD4C
		// (set) Token: 0x060004D5 RID: 1237 RVA: 0x0001EB80 File Offset: 0x0001CD80
		public unsafe DataRow _row
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRowView.NativeFieldInfoPtr__row);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRowView.NativeFieldInfoPtr__row), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x0001EBA8 File Offset: 0x0001CDA8
		// (set) Token: 0x060004D7 RID: 1239 RVA: 0x0001EBD0 File Offset: 0x0001CDD0
		public unsafe bool _delayBeginEdit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRowView.NativeFieldInfoPtr__delayBeginEdit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRowView.NativeFieldInfoPtr__delayBeginEdit)) = value;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x0001EBF4 File Offset: 0x0001CDF4
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x0001EC1F File Offset: 0x0001CE1F
		public unsafe static PropertyDescriptorCollection s_zeroPropertyDescriptorCollection
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DataRowView.NativeFieldInfoPtr_s_zeroPropertyDescriptorCollection, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DataRowView.NativeFieldInfoPtr_s_zeroPropertyDescriptorCollection, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x0001EC34 File Offset: 0x0001CE34
		// (set) Token: 0x060004DB RID: 1243 RVA: 0x0001EC68 File Offset: 0x0001CE68
		public unsafe PropertyChangedEventHandler PropertyChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRowView.NativeFieldInfoPtr_PropertyChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyChangedEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRowView.NativeFieldInfoPtr_PropertyChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040003E5 RID: 997
		private static readonly IntPtr NativeFieldInfoPtr__dataView;

		// Token: 0x040003E6 RID: 998
		private static readonly IntPtr NativeFieldInfoPtr__row;

		// Token: 0x040003E7 RID: 999
		private static readonly IntPtr NativeFieldInfoPtr__delayBeginEdit;

		// Token: 0x040003E8 RID: 1000
		private static readonly IntPtr NativeFieldInfoPtr_s_zeroPropertyDescriptorCollection;

		// Token: 0x040003E9 RID: 1001
		private static readonly IntPtr NativeFieldInfoPtr_PropertyChanged;

		// Token: 0x040003EA RID: 1002
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataView_DataRow_0;

		// Token: 0x040003EB RID: 1003
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040003EC RID: 1004
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040003ED RID: 1005
		private static readonly IntPtr NativeMethodInfoPtr_get_DataView_Public_get_DataView_0;

		// Token: 0x040003EE RID: 1006
		private static readonly IntPtr NativeMethodInfoPtr_get_RowVersionDefault_Private_get_DataRowVersion_0;

		// Token: 0x040003EF RID: 1007
		private static readonly IntPtr NativeMethodInfoPtr_GetRecord_Internal_Int32_0;

		// Token: 0x040003F0 RID: 1008
		private static readonly IntPtr NativeMethodInfoPtr_HasRecord_Internal_Boolean_0;

		// Token: 0x040003F1 RID: 1009
		private static readonly IntPtr NativeMethodInfoPtr_GetColumnValue_Internal_Object_DataColumn_0;

		// Token: 0x040003F2 RID: 1010
		private static readonly IntPtr NativeMethodInfoPtr_SetColumnValue_Internal_Void_DataColumn_Object_0;

		// Token: 0x040003F3 RID: 1011
		private static readonly IntPtr NativeMethodInfoPtr_CreateChildView_Public_DataView_DataRelation_Boolean_0;

		// Token: 0x040003F4 RID: 1012
		private static readonly IntPtr NativeMethodInfoPtr_CreateChildView_Public_DataView_DataRelation_0;

		// Token: 0x040003F5 RID: 1013
		private static readonly IntPtr NativeMethodInfoPtr_get_Row_Public_get_DataRow_0;

		// Token: 0x040003F6 RID: 1014
		private static readonly IntPtr NativeMethodInfoPtr_EndEdit_Public_Virtual_Final_New_Void_0;

		// Token: 0x040003F7 RID: 1015
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNew_Public_get_Boolean_0;

		// Token: 0x040003F8 RID: 1016
		private static readonly IntPtr NativeMethodInfoPtr_RaisePropertyChangedEvent_Internal_Void_String_0;

		// Token: 0x040003F9 RID: 1017
		private static readonly IntPtr NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetAttributes_Private_Virtual_Final_New_AttributeCollection_0;

		// Token: 0x040003FA RID: 1018
		private static readonly IntPtr NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetConverter_Private_Virtual_Final_New_TypeConverter_0;

		// Token: 0x040003FB RID: 1019
		private static readonly IntPtr NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_0;

		// Token: 0x040003FC RID: 1020
		private static readonly IntPtr NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetProperties_Private_Virtual_Final_New_PropertyDescriptorCollection_Il2CppReferenceArray_1_Attribute_0;

		// Token: 0x040003FD RID: 1021
		private static readonly IntPtr NativeMethodInfoPtr_System_ComponentModel_ICustomTypeDescriptor_GetPropertyOwner_Private_Virtual_Final_New_Object_PropertyDescriptor_0;
	}
}
