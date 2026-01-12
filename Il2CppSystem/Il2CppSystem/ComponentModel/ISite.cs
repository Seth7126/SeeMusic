using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x0200028D RID: 653
	public class ISite : Il2CppObjectBase
	{
		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x060026EC RID: 9964 RVA: 0x000C1B50 File Offset: 0x000BFD50
		public unsafe virtual IContainer Container
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISite.NativeMethodInfoPtr_get_Container_Public_Abstract_Virtual_New_get_IContainer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IContainer>(intPtr3) : null;
			}
		}

		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x060026ED RID: 9965 RVA: 0x000C1BB4 File Offset: 0x000BFDB4
		public unsafe virtual bool DesignMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISite.NativeMethodInfoPtr_get_DesignMode_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x060026EE RID: 9966 RVA: 0x000C1C10 File Offset: 0x000BFE10
		public unsafe virtual string Name
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISite.NativeMethodInfoPtr_get_Name_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060026EF RID: 9967 RVA: 0x000C1C68 File Offset: 0x000BFE68
		// Note: this type is marked as 'beforefieldinit'.
		static ISite()
		{
			Il2CppClassPointerStore<ISite>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "ISite");
			ISite.NativeMethodInfoPtr_get_Container_Public_Abstract_Virtual_New_get_IContainer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISite>.NativeClassPtr, 100667906);
			ISite.NativeMethodInfoPtr_get_DesignMode_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISite>.NativeClassPtr, 100667907);
			ISite.NativeMethodInfoPtr_get_Name_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISite>.NativeClassPtr, 100667908);
		}

		// Token: 0x060026F0 RID: 9968 RVA: 0x00014B1A File Offset: 0x00012D1A
		public ISite(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001EF9 RID: 7929
		private static readonly IntPtr NativeMethodInfoPtr_get_Container_Public_Abstract_Virtual_New_get_IContainer_0;

		// Token: 0x04001EFA RID: 7930
		private static readonly IntPtr NativeMethodInfoPtr_get_DesignMode_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04001EFB RID: 7931
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Abstract_Virtual_New_get_String_0;
	}
}
