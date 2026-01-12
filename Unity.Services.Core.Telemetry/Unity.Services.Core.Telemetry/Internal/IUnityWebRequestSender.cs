using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using UnityEngine.Networking;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x0200001D RID: 29
	public class IUnityWebRequestSender : Il2CppObjectBase
	{
		// Token: 0x060000EE RID: 238 RVA: 0x0000660C File Offset: 0x0000480C
		[CallerCount(0)]
		public unsafe virtual void SendRequest(UnityWebRequest request, Action<WebRequest> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IUnityWebRequestSender.NativeMethodInfoPtr_SendRequest_Public_Abstract_Virtual_New_Void_UnityWebRequest_Action_1_WebRequest_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00006688 File Offset: 0x00004888
		// Note: this type is marked as 'beforefieldinit'.
		static IUnityWebRequestSender()
		{
			Il2CppClassPointerStore<IUnityWebRequestSender>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "IUnityWebRequestSender");
			IUnityWebRequestSender.NativeMethodInfoPtr_SendRequest_Public_Abstract_Virtual_New_Void_UnityWebRequest_Action_1_WebRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IUnityWebRequestSender>.NativeClassPtr, 100663391);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00002B6D File Offset: 0x00000D6D
		public IUnityWebRequestSender(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeMethodInfoPtr_SendRequest_Public_Abstract_Virtual_New_Void_UnityWebRequest_Action_1_WebRequest_0;
	}
}
