using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Permissions
{
	// Token: 0x0200038E RID: 910
	[Serializable]
	public class SecurityAttribute : Attribute
	{
		// Token: 0x06002C07 RID: 11271 RVA: 0x000FB940 File Offset: 0x000F9B40
		[CallerCount(0)]
		public unsafe virtual IPermission CreatePermission()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SecurityAttribute.NativeMethodInfoPtr_CreatePermission_Public_Abstract_Virtual_New_IPermission_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPermission>(intPtr3) : null;
		}

		// Token: 0x06002C08 RID: 11272 RVA: 0x000FB9A1 File Offset: 0x000F9BA1
		// Note: this type is marked as 'beforefieldinit'.
		static SecurityAttribute()
		{
			Il2CppClassPointerStore<SecurityAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Permissions", "SecurityAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SecurityAttribute>.NativeClassPtr);
			SecurityAttribute.NativeMethodInfoPtr_CreatePermission_Public_Abstract_Virtual_New_IPermission_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityAttribute>.NativeClassPtr, 100669626);
		}

		// Token: 0x06002C09 RID: 11273 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public SecurityAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002731 RID: 10033
		private static readonly IntPtr NativeMethodInfoPtr_CreatePermission_Public_Abstract_Virtual_New_IPermission_0;
	}
}
