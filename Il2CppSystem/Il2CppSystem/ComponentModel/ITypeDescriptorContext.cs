using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002B7 RID: 695
	public class ITypeDescriptorContext : Il2CppObjectBase
	{
		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x06002891 RID: 10385 RVA: 0x000CA550 File Offset: 0x000C8750
		public unsafe virtual IContainer Container
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITypeDescriptorContext.NativeMethodInfoPtr_get_Container_Public_Abstract_Virtual_New_get_IContainer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IContainer>(intPtr3) : null;
			}
		}

		// Token: 0x06002892 RID: 10386 RVA: 0x000CA5B1 File Offset: 0x000C87B1
		// Note: this type is marked as 'beforefieldinit'.
		static ITypeDescriptorContext()
		{
			Il2CppClassPointerStore<ITypeDescriptorContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "ITypeDescriptorContext");
			ITypeDescriptorContext.NativeMethodInfoPtr_get_Container_Public_Abstract_Virtual_New_get_IContainer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITypeDescriptorContext>.NativeClassPtr, 100668131);
		}

		// Token: 0x06002893 RID: 10387 RVA: 0x00014B1A File Offset: 0x00012D1A
		public ITypeDescriptorContext(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002010 RID: 8208
		private static readonly IntPtr NativeMethodInfoPtr_get_Container_Public_Abstract_Virtual_New_get_IContainer_0;
	}
}
