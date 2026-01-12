using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel.Design
{
	// Token: 0x02000301 RID: 769
	public class IDesignerHost : Il2CppObjectBase
	{
		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x06002C69 RID: 11369 RVA: 0x000DEEFC File Offset: 0x000DD0FC
		public unsafe virtual IComponent RootComponent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDesignerHost.NativeMethodInfoPtr_get_RootComponent_Public_Abstract_Virtual_New_get_IComponent_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IComponent>(intPtr3) : null;
			}
		}

		// Token: 0x06002C6A RID: 11370 RVA: 0x000DEF60 File Offset: 0x000DD160
		[CallerCount(0)]
		public unsafe virtual IDesigner GetDesigner(IComponent component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDesignerHost.NativeMethodInfoPtr_GetDesigner_Public_Abstract_Virtual_New_IDesigner_IComponent_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDesigner>(intPtr3) : null;
			}
		}

		// Token: 0x06002C6B RID: 11371 RVA: 0x000DEFD8 File Offset: 0x000DD1D8
		// Note: this type is marked as 'beforefieldinit'.
		static IDesignerHost()
		{
			Il2CppClassPointerStore<IDesignerHost>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel.Design", "IDesignerHost");
			IDesignerHost.NativeMethodInfoPtr_get_RootComponent_Public_Abstract_Virtual_New_get_IComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDesignerHost>.NativeClassPtr, 100668644);
			IDesignerHost.NativeMethodInfoPtr_GetDesigner_Public_Abstract_Virtual_New_IDesigner_IComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDesignerHost>.NativeClassPtr, 100668645);
		}

		// Token: 0x06002C6C RID: 11372 RVA: 0x00014B1A File Offset: 0x00012D1A
		public IDesignerHost(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040022B3 RID: 8883
		private static readonly IntPtr NativeMethodInfoPtr_get_RootComponent_Public_Abstract_Virtual_New_get_IComponent_0;

		// Token: 0x040022B4 RID: 8884
		private static readonly IntPtr NativeMethodInfoPtr_GetDesigner_Public_Abstract_Virtual_New_IDesigner_IComponent_0;
	}
}
