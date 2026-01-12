using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Parse.Core.Internal;

namespace Parse.Analytics.Internal
{
	// Token: 0x02000166 RID: 358
	public class IParseAnalyticsPlugins : Il2CppObjectBase
	{
		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000D72 RID: 3442 RVA: 0x00046F18 File Offset: 0x00045118
		public unsafe virtual IParseCorePlugins CorePlugins
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseAnalyticsPlugins.NativeMethodInfoPtr_get_CorePlugins_Public_Abstract_Virtual_New_get_IParseCorePlugins_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseCorePlugins>(intPtr3) : null;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000D73 RID: 3443 RVA: 0x00046F7C File Offset: 0x0004517C
		public unsafe virtual IParseAnalyticsController AnalyticsController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseAnalyticsPlugins.NativeMethodInfoPtr_get_AnalyticsController_Public_Abstract_Virtual_New_get_IParseAnalyticsController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseAnalyticsController>(intPtr3) : null;
			}
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x00046FE0 File Offset: 0x000451E0
		// Note: this type is marked as 'beforefieldinit'.
		static IParseAnalyticsPlugins()
		{
			Il2CppClassPointerStore<IParseAnalyticsPlugins>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Analytics.Internal", "IParseAnalyticsPlugins");
			IParseAnalyticsPlugins.NativeMethodInfoPtr_get_CorePlugins_Public_Abstract_Virtual_New_get_IParseCorePlugins_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseAnalyticsPlugins>.NativeClassPtr, 100664933);
			IParseAnalyticsPlugins.NativeMethodInfoPtr_get_AnalyticsController_Public_Abstract_Virtual_New_get_IParseAnalyticsController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseAnalyticsPlugins>.NativeClassPtr, 100664934);
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x000072A0 File Offset: 0x000054A0
		public IParseAnalyticsPlugins(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000914 RID: 2324
		private static readonly IntPtr NativeMethodInfoPtr_get_CorePlugins_Public_Abstract_Virtual_New_get_IParseCorePlugins_0;

		// Token: 0x04000915 RID: 2325
		private static readonly IntPtr NativeMethodInfoPtr_get_AnalyticsController_Public_Abstract_Virtual_New_get_IParseAnalyticsController_0;
	}
}
