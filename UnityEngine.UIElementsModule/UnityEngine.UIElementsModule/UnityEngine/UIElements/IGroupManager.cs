using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.UIElements
{
	// Token: 0x02000039 RID: 57
	public class IGroupManager : Il2CppObjectBase
	{
		// Token: 0x06000272 RID: 626 RVA: 0x0000CEE8 File Offset: 0x0000B0E8
		[CallerCount(0)]
		public unsafe virtual void OnOptionSelectionChanged(IGroupBoxOption selectedOption)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(selectedOption);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGroupManager.NativeMethodInfoPtr_OnOptionSelectionChanged_Public_Abstract_Virtual_New_Void_IGroupBoxOption_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000CF4C File Offset: 0x0000B14C
		[CallerCount(0)]
		public unsafe virtual void RegisterOption(IGroupBoxOption option)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(option);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGroupManager.NativeMethodInfoPtr_RegisterOption_Public_Abstract_Virtual_New_Void_IGroupBoxOption_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000CFB0 File Offset: 0x0000B1B0
		[CallerCount(0)]
		public unsafe virtual void UnregisterOption(IGroupBoxOption option)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(option);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGroupManager.NativeMethodInfoPtr_UnregisterOption_Public_Abstract_Virtual_New_Void_IGroupBoxOption_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000D014 File Offset: 0x0000B214
		// Note: this type is marked as 'beforefieldinit'.
		static IGroupManager()
		{
			Il2CppClassPointerStore<IGroupManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IGroupManager");
			IGroupManager.NativeMethodInfoPtr_OnOptionSelectionChanged_Public_Abstract_Virtual_New_Void_IGroupBoxOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGroupManager>.NativeClassPtr, 100663559);
			IGroupManager.NativeMethodInfoPtr_RegisterOption_Public_Abstract_Virtual_New_Void_IGroupBoxOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGroupManager>.NativeClassPtr, 100663560);
			IGroupManager.NativeMethodInfoPtr_UnregisterOption_Public_Abstract_Virtual_New_Void_IGroupBoxOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGroupManager>.NativeClassPtr, 100663561);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IGroupManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000190 RID: 400
		private static readonly IntPtr NativeMethodInfoPtr_OnOptionSelectionChanged_Public_Abstract_Virtual_New_Void_IGroupBoxOption_0;

		// Token: 0x04000191 RID: 401
		private static readonly IntPtr NativeMethodInfoPtr_RegisterOption_Public_Abstract_Virtual_New_Void_IGroupBoxOption_0;

		// Token: 0x04000192 RID: 402
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterOption_Public_Abstract_Virtual_New_Void_IGroupBoxOption_0;
	}
}
