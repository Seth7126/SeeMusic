using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Security
{
	// Token: 0x02000373 RID: 883
	public class IPermission : Il2CppObjectBase
	{
		// Token: 0x06002ACC RID: 10956 RVA: 0x000F5F60 File Offset: 0x000F4160
		[CallerCount(0)]
		public unsafe virtual void Demand()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPermission.NativeMethodInfoPtr_Demand_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002ACD RID: 10957 RVA: 0x000F5FB0 File Offset: 0x000F41B0
		[CallerCount(0)]
		public unsafe virtual bool IsSubsetOf(IPermission target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPermission.NativeMethodInfoPtr_IsSubsetOf_Public_Abstract_Virtual_New_Boolean_IPermission_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002ACE RID: 10958 RVA: 0x000F6024 File Offset: 0x000F4224
		// Note: this type is marked as 'beforefieldinit'.
		static IPermission()
		{
			Il2CppClassPointerStore<IPermission>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security", "IPermission");
			IPermission.NativeMethodInfoPtr_Demand_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPermission>.NativeClassPtr, 100669491);
			IPermission.NativeMethodInfoPtr_IsSubsetOf_Public_Abstract_Virtual_New_Boolean_IPermission_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPermission>.NativeClassPtr, 100669492);
		}

		// Token: 0x06002ACF RID: 10959 RVA: 0x000068BA File Offset: 0x00004ABA
		public IPermission(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400264F RID: 9807
		private static readonly IntPtr NativeMethodInfoPtr_Demand_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04002650 RID: 9808
		private static readonly IntPtr NativeMethodInfoPtr_IsSubsetOf_Public_Abstract_Virtual_New_Boolean_IPermission_0;
	}
}
