using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections;

namespace Il2CppSystem.ComponentModel.Design
{
	// Token: 0x02000305 RID: 773
	public class ITypeDescriptorFilterService : Il2CppObjectBase
	{
		// Token: 0x06002C79 RID: 11385 RVA: 0x000DF3C0 File Offset: 0x000DD5C0
		[CallerCount(0)]
		public unsafe virtual bool FilterAttributes(IComponent component, IDictionary attributes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITypeDescriptorFilterService.NativeMethodInfoPtr_FilterAttributes_Public_Abstract_Virtual_New_Boolean_IComponent_IDictionary_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002C7A RID: 11386 RVA: 0x000DF44C File Offset: 0x000DD64C
		[CallerCount(0)]
		public unsafe virtual bool FilterEvents(IComponent component, IDictionary events)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(events);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITypeDescriptorFilterService.NativeMethodInfoPtr_FilterEvents_Public_Abstract_Virtual_New_Boolean_IComponent_IDictionary_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002C7B RID: 11387 RVA: 0x000DF4D8 File Offset: 0x000DD6D8
		[CallerCount(0)]
		public unsafe virtual bool FilterProperties(IComponent component, IDictionary properties)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITypeDescriptorFilterService.NativeMethodInfoPtr_FilterProperties_Public_Abstract_Virtual_New_Boolean_IComponent_IDictionary_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002C7C RID: 11388 RVA: 0x000DF564 File Offset: 0x000DD764
		// Note: this type is marked as 'beforefieldinit'.
		static ITypeDescriptorFilterService()
		{
			Il2CppClassPointerStore<ITypeDescriptorFilterService>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel.Design", "ITypeDescriptorFilterService");
			ITypeDescriptorFilterService.NativeMethodInfoPtr_FilterAttributes_Public_Abstract_Virtual_New_Boolean_IComponent_IDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITypeDescriptorFilterService>.NativeClassPtr, 100668652);
			ITypeDescriptorFilterService.NativeMethodInfoPtr_FilterEvents_Public_Abstract_Virtual_New_Boolean_IComponent_IDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITypeDescriptorFilterService>.NativeClassPtr, 100668653);
			ITypeDescriptorFilterService.NativeMethodInfoPtr_FilterProperties_Public_Abstract_Virtual_New_Boolean_IComponent_IDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITypeDescriptorFilterService>.NativeClassPtr, 100668654);
		}

		// Token: 0x06002C7D RID: 11389 RVA: 0x00014B1A File Offset: 0x00012D1A
		public ITypeDescriptorFilterService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040022BB RID: 8891
		private static readonly IntPtr NativeMethodInfoPtr_FilterAttributes_Public_Abstract_Virtual_New_Boolean_IComponent_IDictionary_0;

		// Token: 0x040022BC RID: 8892
		private static readonly IntPtr NativeMethodInfoPtr_FilterEvents_Public_Abstract_Virtual_New_Boolean_IComponent_IDictionary_0;

		// Token: 0x040022BD RID: 8893
		private static readonly IntPtr NativeMethodInfoPtr_FilterProperties_Public_Abstract_Virtual_New_Boolean_IComponent_IDictionary_0;
	}
}
