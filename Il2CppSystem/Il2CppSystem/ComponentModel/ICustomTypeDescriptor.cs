using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002B5 RID: 693
	public class ICustomTypeDescriptor : Il2CppObjectBase
	{
		// Token: 0x06002887 RID: 10375 RVA: 0x000CA204 File Offset: 0x000C8404
		[CallerCount(0)]
		public unsafe virtual AttributeCollection GetAttributes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICustomTypeDescriptor.NativeMethodInfoPtr_GetAttributes_Public_Abstract_Virtual_New_AttributeCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AttributeCollection>(intPtr3) : null;
		}

		// Token: 0x06002888 RID: 10376 RVA: 0x000CA268 File Offset: 0x000C8468
		[CallerCount(0)]
		public unsafe virtual TypeConverter GetConverter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICustomTypeDescriptor.NativeMethodInfoPtr_GetConverter_Public_Abstract_Virtual_New_TypeConverter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeConverter>(intPtr3) : null;
		}

		// Token: 0x06002889 RID: 10377 RVA: 0x000CA2CC File Offset: 0x000C84CC
		[CallerCount(0)]
		public unsafe virtual PropertyDescriptorCollection GetProperties()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICustomTypeDescriptor.NativeMethodInfoPtr_GetProperties_Public_Abstract_Virtual_New_PropertyDescriptorCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
		}

		// Token: 0x0600288A RID: 10378 RVA: 0x000CA330 File Offset: 0x000C8530
		[CallerCount(0)]
		public unsafe virtual PropertyDescriptorCollection GetProperties(Il2CppReferenceArray<Attribute> attributes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICustomTypeDescriptor.NativeMethodInfoPtr_GetProperties_Public_Abstract_Virtual_New_PropertyDescriptorCollection_Il2CppReferenceArray_1_Attribute_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
			}
		}

		// Token: 0x0600288B RID: 10379 RVA: 0x000CA3A8 File Offset: 0x000C85A8
		[CallerCount(0)]
		public unsafe virtual Object GetPropertyOwner(PropertyDescriptor pd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICustomTypeDescriptor.NativeMethodInfoPtr_GetPropertyOwner_Public_Abstract_Virtual_New_Object_PropertyDescriptor_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600288C RID: 10380 RVA: 0x000CA420 File Offset: 0x000C8620
		// Note: this type is marked as 'beforefieldinit'.
		static ICustomTypeDescriptor()
		{
			Il2CppClassPointerStore<ICustomTypeDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "ICustomTypeDescriptor");
			ICustomTypeDescriptor.NativeMethodInfoPtr_GetAttributes_Public_Abstract_Virtual_New_AttributeCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICustomTypeDescriptor>.NativeClassPtr, 100668125);
			ICustomTypeDescriptor.NativeMethodInfoPtr_GetConverter_Public_Abstract_Virtual_New_TypeConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICustomTypeDescriptor>.NativeClassPtr, 100668126);
			ICustomTypeDescriptor.NativeMethodInfoPtr_GetProperties_Public_Abstract_Virtual_New_PropertyDescriptorCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICustomTypeDescriptor>.NativeClassPtr, 100668127);
			ICustomTypeDescriptor.NativeMethodInfoPtr_GetProperties_Public_Abstract_Virtual_New_PropertyDescriptorCollection_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICustomTypeDescriptor>.NativeClassPtr, 100668128);
			ICustomTypeDescriptor.NativeMethodInfoPtr_GetPropertyOwner_Public_Abstract_Virtual_New_Object_PropertyDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICustomTypeDescriptor>.NativeClassPtr, 100668129);
		}

		// Token: 0x0600288D RID: 10381 RVA: 0x00014B1A File Offset: 0x00012D1A
		public ICustomTypeDescriptor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400200A RID: 8202
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributes_Public_Abstract_Virtual_New_AttributeCollection_0;

		// Token: 0x0400200B RID: 8203
		private static readonly IntPtr NativeMethodInfoPtr_GetConverter_Public_Abstract_Virtual_New_TypeConverter_0;

		// Token: 0x0400200C RID: 8204
		private static readonly IntPtr NativeMethodInfoPtr_GetProperties_Public_Abstract_Virtual_New_PropertyDescriptorCollection_0;

		// Token: 0x0400200D RID: 8205
		private static readonly IntPtr NativeMethodInfoPtr_GetProperties_Public_Abstract_Virtual_New_PropertyDescriptorCollection_Il2CppReferenceArray_1_Attribute_0;

		// Token: 0x0400200E RID: 8206
		private static readonly IntPtr NativeMethodInfoPtr_GetPropertyOwner_Public_Abstract_Virtual_New_Object_PropertyDescriptor_0;
	}
}
