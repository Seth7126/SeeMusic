using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.UIElements.Experimental
{
	// Token: 0x0200037C RID: 892
	public class IValueAnimationUpdate : Il2CppObjectBase
	{
		// Token: 0x06003038 RID: 12344 RVA: 0x000E2624 File Offset: 0x000E0824
		[CallerCount(0)]
		public unsafe virtual void Tick(long currentTimeMs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref currentTimeMs;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IValueAnimationUpdate.NativeMethodInfoPtr_Tick_Public_Abstract_Virtual_New_Void_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003039 RID: 12345 RVA: 0x000E2683 File Offset: 0x000E0883
		// Note: this type is marked as 'beforefieldinit'.
		static IValueAnimationUpdate()
		{
			Il2CppClassPointerStore<IValueAnimationUpdate>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.Experimental", "IValueAnimationUpdate");
			IValueAnimationUpdate.NativeMethodInfoPtr_Tick_Public_Abstract_Virtual_New_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IValueAnimationUpdate>.NativeClassPtr, 100668755);
		}

		// Token: 0x0600303A RID: 12346 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IValueAnimationUpdate(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002264 RID: 8804
		private static readonly IntPtr NativeMethodInfoPtr_Tick_Public_Abstract_Virtual_New_Void_Int64_0;
	}
}
