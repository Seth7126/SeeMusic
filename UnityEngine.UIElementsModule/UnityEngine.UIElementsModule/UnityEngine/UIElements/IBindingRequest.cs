using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.UIElements
{
	// Token: 0x0200010B RID: 267
	public class IBindingRequest : Il2CppObjectBase
	{
		// Token: 0x06000C7A RID: 3194 RVA: 0x0003EF30 File Offset: 0x0003D130
		[CallerCount(0)]
		public unsafe virtual void Bind(VisualElement element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IBindingRequest.NativeMethodInfoPtr_Bind_Public_Abstract_Virtual_New_Void_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x0003EF94 File Offset: 0x0003D194
		// Note: this type is marked as 'beforefieldinit'.
		static IBindingRequest()
		{
			Il2CppClassPointerStore<IBindingRequest>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IBindingRequest");
			IBindingRequest.NativeMethodInfoPtr_Bind_Public_Abstract_Virtual_New_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IBindingRequest>.NativeClassPtr, 100664837);
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IBindingRequest(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400090E RID: 2318
		private static readonly IntPtr NativeMethodInfoPtr_Bind_Public_Abstract_Virtual_New_Void_VisualElement_0;
	}
}
