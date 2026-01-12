using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000A8 RID: 168
	public class IInitializePotentialDragHandler : Il2CppObjectBase
	{
		// Token: 0x06000B70 RID: 2928 RVA: 0x0003AC80 File Offset: 0x00038E80
		[CallerCount(0)]
		public unsafe virtual void OnInitializePotentialDrag(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInitializePotentialDragHandler.NativeMethodInfoPtr_OnInitializePotentialDrag_Public_Abstract_Virtual_New_Void_PointerEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x0003ACE4 File Offset: 0x00038EE4
		// Note: this type is marked as 'beforefieldinit'.
		static IInitializePotentialDragHandler()
		{
			Il2CppClassPointerStore<IInitializePotentialDragHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.EventSystems", "IInitializePotentialDragHandler");
			IInitializePotentialDragHandler.NativeMethodInfoPtr_OnInitializePotentialDrag_Public_Abstract_Virtual_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInitializePotentialDragHandler>.NativeClassPtr, 100664881);
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x00003366 File Offset: 0x00001566
		public IInitializePotentialDragHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040008FD RID: 2301
		private static readonly IntPtr NativeMethodInfoPtr_OnInitializePotentialDrag_Public_Abstract_Virtual_New_Void_PointerEventData_0;
	}
}
