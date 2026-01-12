using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Unity.Services.Core.Configuration.Internal
{
	// Token: 0x0200000B RID: 11
	public class ICloudProjectId : Il2CppObjectBase
	{
		// Token: 0x0600001E RID: 30 RVA: 0x0000278C File Offset: 0x0000098C
		[CallerCount(0)]
		public unsafe virtual string GetCloudProjectId()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICloudProjectId.NativeMethodInfoPtr_GetCloudProjectId_Public_Abstract_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000027E2 File Offset: 0x000009E2
		// Note: this type is marked as 'beforefieldinit'.
		static ICloudProjectId()
		{
			Il2CppClassPointerStore<ICloudProjectId>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Configuration.Internal", "ICloudProjectId");
			ICloudProjectId.NativeMethodInfoPtr_GetCloudProjectId_Public_Abstract_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICloudProjectId>.NativeClassPtr, 100663308);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x0000206B File Offset: 0x0000026B
		public ICloudProjectId(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_GetCloudProjectId_Public_Abstract_Virtual_New_String_0;
	}
}
