using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Unity.Services.Core.Device
{
	// Token: 0x02000003 RID: 3
	public class IUserIdentifierProvider : Il2CppObjectBase
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002388 File Offset: 0x00000588
		// (set) Token: 0x0600000F RID: 15 RVA: 0x000023E0 File Offset: 0x000005E0
		public unsafe virtual string UserId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IUserIdentifierProvider.NativeMethodInfoPtr_get_UserId_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IUserIdentifierProvider.NativeMethodInfoPtr_set_UserId_Public_Abstract_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002444 File Offset: 0x00000644
		// Note: this type is marked as 'beforefieldinit'.
		static IUserIdentifierProvider()
		{
			Il2CppClassPointerStore<IUserIdentifierProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Device.dll", "Unity.Services.Core.Device", "IUserIdentifierProvider");
			IUserIdentifierProvider.NativeMethodInfoPtr_get_UserId_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IUserIdentifierProvider>.NativeClassPtr, 100663302);
			IUserIdentifierProvider.NativeMethodInfoPtr_set_UserId_Public_Abstract_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IUserIdentifierProvider>.NativeClassPtr, 100663303);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002492 File Offset: 0x00000692
		public IUserIdentifierProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr_get_UserId_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr_set_UserId_Public_Abstract_Virtual_New_set_Void_String_0;
	}
}
