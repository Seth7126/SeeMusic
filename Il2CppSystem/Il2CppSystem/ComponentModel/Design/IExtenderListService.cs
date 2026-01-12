using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel.Design
{
	// Token: 0x02000303 RID: 771
	public class IExtenderListService : Il2CppObjectBase
	{
		// Token: 0x06002C71 RID: 11377 RVA: 0x000DF16C File Offset: 0x000DD36C
		[CallerCount(0)]
		public unsafe virtual Il2CppReferenceArray<IExtenderProvider> GetExtenderProviders()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IExtenderListService.NativeMethodInfoPtr_GetExtenderProviders_Public_Abstract_Virtual_New_Il2CppReferenceArray_1_IExtenderProvider_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IExtenderProvider>>(intPtr3) : null;
		}

		// Token: 0x06002C72 RID: 11378 RVA: 0x000DF1CD File Offset: 0x000DD3CD
		// Note: this type is marked as 'beforefieldinit'.
		static IExtenderListService()
		{
			Il2CppClassPointerStore<IExtenderListService>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel.Design", "IExtenderListService");
			IExtenderListService.NativeMethodInfoPtr_GetExtenderProviders_Public_Abstract_Virtual_New_Il2CppReferenceArray_1_IExtenderProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExtenderListService>.NativeClassPtr, 100668648);
		}

		// Token: 0x06002C73 RID: 11379 RVA: 0x00014B1A File Offset: 0x00012D1A
		public IExtenderListService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040022B7 RID: 8887
		private static readonly IntPtr NativeMethodInfoPtr_GetExtenderProviders_Public_Abstract_Virtual_New_Il2CppReferenceArray_1_IExtenderProvider_0;
	}
}
