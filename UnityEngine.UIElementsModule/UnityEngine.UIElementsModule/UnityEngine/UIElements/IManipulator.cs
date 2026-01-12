using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.UIElements
{
	// Token: 0x0200004A RID: 74
	public class IManipulator : Il2CppObjectBase
	{
		// Token: 0x170000DB RID: 219
		// (set) Token: 0x06000324 RID: 804 RVA: 0x000102B0 File Offset: 0x0000E4B0
		public unsafe virtual VisualElement target
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IManipulator.NativeMethodInfoPtr_set_target_Public_Abstract_Virtual_New_set_Void_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00010314 File Offset: 0x0000E514
		// Note: this type is marked as 'beforefieldinit'.
		static IManipulator()
		{
			Il2CppClassPointerStore<IManipulator>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IManipulator");
			IManipulator.NativeMethodInfoPtr_set_target_Public_Abstract_Virtual_New_set_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IManipulator>.NativeClassPtr, 100663640);
		}

		// Token: 0x06000326 RID: 806 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IManipulator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000223 RID: 547
		private static readonly IntPtr NativeMethodInfoPtr_set_target_Public_Abstract_Virtual_New_set_Void_VisualElement_0;
	}
}
