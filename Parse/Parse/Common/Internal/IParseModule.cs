using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Parse.Common.Internal
{
	// Token: 0x020000D6 RID: 214
	public class IParseModule : Il2CppObjectBase
	{
		// Token: 0x060007E9 RID: 2025 RVA: 0x0002A2D0 File Offset: 0x000284D0
		[CallerCount(0)]
		public unsafe virtual void OnModuleRegistered()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseModule.NativeMethodInfoPtr_OnModuleRegistered_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x0002A320 File Offset: 0x00028520
		[CallerCount(0)]
		public unsafe virtual void OnParseInitialized()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseModule.NativeMethodInfoPtr_OnParseInitialized_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x0002A370 File Offset: 0x00028570
		// Note: this type is marked as 'beforefieldinit'.
		static IParseModule()
		{
			Il2CppClassPointerStore<IParseModule>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Common.Internal", "IParseModule");
			IParseModule.NativeMethodInfoPtr_OnModuleRegistered_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseModule>.NativeClassPtr, 100664252);
			IParseModule.NativeMethodInfoPtr_OnParseInitialized_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseModule>.NativeClassPtr, 100664253);
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x000072A0 File Offset: 0x000054A0
		public IParseModule(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000582 RID: 1410
		private static readonly IntPtr NativeMethodInfoPtr_OnModuleRegistered_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000583 RID: 1411
		private static readonly IntPtr NativeMethodInfoPtr_OnParseInitialized_Public_Abstract_Virtual_New_Void_0;
	}
}
