using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.UI
{
	// Token: 0x02000022 RID: 34
	public class IGraphicEnabledDisabled : Il2CppObjectBase
	{
		// Token: 0x0600026A RID: 618 RVA: 0x0000D774 File Offset: 0x0000B974
		[CallerCount(0)]
		public unsafe virtual void OnSiblingGraphicEnabledDisabled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGraphicEnabledDisabled.NativeMethodInfoPtr_OnSiblingGraphicEnabledDisabled_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000D7C1 File Offset: 0x0000B9C1
		// Note: this type is marked as 'beforefieldinit'.
		static IGraphicEnabledDisabled()
		{
			Il2CppClassPointerStore<IGraphicEnabledDisabled>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "IGraphicEnabledDisabled");
			IGraphicEnabledDisabled.NativeMethodInfoPtr_OnSiblingGraphicEnabledDisabled_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGraphicEnabledDisabled>.NativeClassPtr, 100663610);
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00003366 File Offset: 0x00001566
		public IGraphicEnabledDisabled(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001C8 RID: 456
		private static readonly IntPtr NativeMethodInfoPtr_OnSiblingGraphicEnabledDisabled_Public_Abstract_Virtual_New_Void_0;
	}
}
