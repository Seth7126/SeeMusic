using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.ComponentModel.Design
{
	// Token: 0x020002FF RID: 767
	public class IComponentChangeService : Il2CppObjectBase
	{
		// Token: 0x06002C63 RID: 11363 RVA: 0x000DED68 File Offset: 0x000DCF68
		[CallerCount(0)]
		public unsafe virtual void OnComponentChanged(Object component, MemberDescriptor member, Object oldValue, Object newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(oldValue);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IComponentChangeService.NativeMethodInfoPtr_OnComponentChanged_Public_Abstract_Virtual_New_Void_Object_MemberDescriptor_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C64 RID: 11364 RVA: 0x000DEE14 File Offset: 0x000DD014
		[CallerCount(0)]
		public unsafe virtual void OnComponentChanging(Object component, MemberDescriptor member)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IComponentChangeService.NativeMethodInfoPtr_OnComponentChanging_Public_Abstract_Virtual_New_Void_Object_MemberDescriptor_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C65 RID: 11365 RVA: 0x000DEE90 File Offset: 0x000DD090
		// Note: this type is marked as 'beforefieldinit'.
		static IComponentChangeService()
		{
			Il2CppClassPointerStore<IComponentChangeService>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel.Design", "IComponentChangeService");
			IComponentChangeService.NativeMethodInfoPtr_OnComponentChanged_Public_Abstract_Virtual_New_Void_Object_MemberDescriptor_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IComponentChangeService>.NativeClassPtr, 100668642);
			IComponentChangeService.NativeMethodInfoPtr_OnComponentChanging_Public_Abstract_Virtual_New_Void_Object_MemberDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IComponentChangeService>.NativeClassPtr, 100668643);
		}

		// Token: 0x06002C66 RID: 11366 RVA: 0x00014B1A File Offset: 0x00012D1A
		public IComponentChangeService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040022B1 RID: 8881
		private static readonly IntPtr NativeMethodInfoPtr_OnComponentChanged_Public_Abstract_Virtual_New_Void_Object_MemberDescriptor_Object_Object_0;

		// Token: 0x040022B2 RID: 8882
		private static readonly IntPtr NativeMethodInfoPtr_OnComponentChanging_Public_Abstract_Virtual_New_Void_Object_MemberDescriptor_0;
	}
}
