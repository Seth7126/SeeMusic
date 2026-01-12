using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.UIElements
{
	// Token: 0x02000036 RID: 54
	public class IGroupBoxOption : Il2CppObjectBase
	{
		// Token: 0x0600026B RID: 619 RVA: 0x0000CDD8 File Offset: 0x0000AFD8
		[CallerCount(0)]
		public unsafe virtual void SetSelected(bool selected)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref selected;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGroupBoxOption.NativeMethodInfoPtr_SetSelected_Public_Abstract_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000CE37 File Offset: 0x0000B037
		// Note: this type is marked as 'beforefieldinit'.
		static IGroupBoxOption()
		{
			Il2CppClassPointerStore<IGroupBoxOption>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IGroupBoxOption");
			IGroupBoxOption.NativeMethodInfoPtr_SetSelected_Public_Abstract_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGroupBoxOption>.NativeClassPtr, 100663558);
		}

		// Token: 0x0600026D RID: 621 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IGroupBoxOption(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400018F RID: 399
		private static readonly IntPtr NativeMethodInfoPtr_SetSelected_Public_Abstract_Virtual_New_Void_Boolean_0;
	}
}
