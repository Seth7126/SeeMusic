using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000B1 RID: 177
	public class ISubmitHandler : Il2CppObjectBase
	{
		// Token: 0x06000B8B RID: 2955 RVA: 0x0003B1B4 File Offset: 0x000393B4
		[CallerCount(0)]
		public unsafe virtual void OnSubmit(BaseEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISubmitHandler.NativeMethodInfoPtr_OnSubmit_Public_Abstract_Virtual_New_Void_BaseEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x0003B218 File Offset: 0x00039418
		// Note: this type is marked as 'beforefieldinit'.
		static ISubmitHandler()
		{
			Il2CppClassPointerStore<ISubmitHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.EventSystems", "ISubmitHandler");
			ISubmitHandler.NativeMethodInfoPtr_OnSubmit_Public_Abstract_Virtual_New_Void_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISubmitHandler>.NativeClassPtr, 100664890);
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x00003366 File Offset: 0x00001566
		public ISubmitHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000906 RID: 2310
		private static readonly IntPtr NativeMethodInfoPtr_OnSubmit_Public_Abstract_Virtual_New_Void_BaseEventData_0;
	}
}
