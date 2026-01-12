using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Unity.Services.Core.Environments.Internal
{
	// Token: 0x02000009 RID: 9
	public class IEnvironments : Il2CppObjectBase
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000026EC File Offset: 0x000008EC
		public unsafe virtual string Current
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IEnvironments.NativeMethodInfoPtr_get_Current_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002742 File Offset: 0x00000942
		// Note: this type is marked as 'beforefieldinit'.
		static IEnvironments()
		{
			Il2CppClassPointerStore<IEnvironments>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Environments.Internal", "IEnvironments");
			IEnvironments.NativeMethodInfoPtr_get_Current_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IEnvironments>.NativeClassPtr, 100663307);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x0000206B File Offset: 0x0000026B
		public IEnvironments(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_Abstract_Virtual_New_get_String_0;
	}
}
