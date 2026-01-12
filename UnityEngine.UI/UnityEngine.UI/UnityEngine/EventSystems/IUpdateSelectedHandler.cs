using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000AD RID: 173
	public class IUpdateSelectedHandler : Il2CppObjectBase
	{
		// Token: 0x06000B7F RID: 2943 RVA: 0x0003AF64 File Offset: 0x00039164
		[CallerCount(0)]
		public unsafe virtual void OnUpdateSelected(BaseEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IUpdateSelectedHandler.NativeMethodInfoPtr_OnUpdateSelected_Public_Abstract_Virtual_New_Void_BaseEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x0003AFC8 File Offset: 0x000391C8
		// Note: this type is marked as 'beforefieldinit'.
		static IUpdateSelectedHandler()
		{
			Il2CppClassPointerStore<IUpdateSelectedHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.EventSystems", "IUpdateSelectedHandler");
			IUpdateSelectedHandler.NativeMethodInfoPtr_OnUpdateSelected_Public_Abstract_Virtual_New_Void_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IUpdateSelectedHandler>.NativeClassPtr, 100664886);
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x00003366 File Offset: 0x00001566
		public IUpdateSelectedHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000902 RID: 2306
		private static readonly IntPtr NativeMethodInfoPtr_OnUpdateSelected_Public_Abstract_Virtual_New_Void_BaseEventData_0;
	}
}
