using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements.Experimental
{
	// Token: 0x0200037A RID: 890
	public class ITransitionAnimations : Il2CppObjectBase
	{
		// Token: 0x0600302B RID: 12331 RVA: 0x000E2298 File Offset: 0x000E0498
		[CallerCount(0)]
		public unsafe virtual ValueAnimation<StyleValues> Start(StyleValues to, int durationMs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(to));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITransitionAnimations.NativeMethodInfoPtr_Start_Public_Abstract_Virtual_New_ValueAnimation_1_StyleValues_StyleValues_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ValueAnimation<StyleValues>>(intPtr3) : null;
		}

		// Token: 0x0600302C RID: 12332 RVA: 0x000E2328 File Offset: 0x000E0528
		// Note: this type is marked as 'beforefieldinit'.
		static ITransitionAnimations()
		{
			Il2CppClassPointerStore<ITransitionAnimations>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.Experimental", "ITransitionAnimations");
			ITransitionAnimations.NativeMethodInfoPtr_Start_Public_Abstract_Virtual_New_ValueAnimation_1_StyleValues_StyleValues_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITransitionAnimations>.NativeClassPtr, 100668751);
		}

		// Token: 0x0600302D RID: 12333 RVA: 0x000069D2 File Offset: 0x00004BD2
		public ITransitionAnimations(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002260 RID: 8800
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Abstract_Virtual_New_ValueAnimation_1_StyleValues_StyleValues_Int32_0;
	}
}
