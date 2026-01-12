using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x0200028C RID: 652
	public class IContainer : Il2CppObjectBase
	{
		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x060026E8 RID: 9960 RVA: 0x000C1A38 File Offset: 0x000BFC38
		public unsafe virtual ComponentCollection Components
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IContainer.NativeMethodInfoPtr_get_Components_Public_Abstract_Virtual_New_get_ComponentCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComponentCollection>(intPtr3) : null;
			}
		}

		// Token: 0x060026E9 RID: 9961 RVA: 0x000C1A9C File Offset: 0x000BFC9C
		[CallerCount(0)]
		public unsafe virtual void Remove(IComponent component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IContainer.NativeMethodInfoPtr_Remove_Public_Abstract_Virtual_New_Void_IComponent_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060026EA RID: 9962 RVA: 0x000C1B00 File Offset: 0x000BFD00
		// Note: this type is marked as 'beforefieldinit'.
		static IContainer()
		{
			Il2CppClassPointerStore<IContainer>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "IContainer");
			IContainer.NativeMethodInfoPtr_get_Components_Public_Abstract_Virtual_New_get_ComponentCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IContainer>.NativeClassPtr, 100667904);
			IContainer.NativeMethodInfoPtr_Remove_Public_Abstract_Virtual_New_Void_IComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IContainer>.NativeClassPtr, 100667905);
		}

		// Token: 0x060026EB RID: 9963 RVA: 0x00014B1A File Offset: 0x00012D1A
		public IContainer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001EF7 RID: 7927
		private static readonly IntPtr NativeMethodInfoPtr_get_Components_Public_Abstract_Virtual_New_get_ComponentCollection_0;

		// Token: 0x04001EF8 RID: 7928
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Abstract_Virtual_New_Void_IComponent_0;
	}
}
