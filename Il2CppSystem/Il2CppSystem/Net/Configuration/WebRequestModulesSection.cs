using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Configuration;

namespace Il2CppSystem.Net.Configuration
{
	// Token: 0x02000387 RID: 903
	public sealed class WebRequestModulesSection : ConfigurationSection
	{
		// Token: 0x0600330F RID: 13071 RVA: 0x00103564 File Offset: 0x00101764
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619882, XrefRangeEnd = 619885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebRequestModulesSection()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebRequestModulesSection>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestModulesSection.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x06003310 RID: 13072 RVA: 0x001035B0 File Offset: 0x001017B0
		public unsafe override ConfigurationPropertyCollection Properties
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619885, XrefRangeEnd = 619888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestModulesSection.NativeMethodInfoPtr_get_Properties_Protected_Virtual_get_ConfigurationPropertyCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConfigurationPropertyCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06003311 RID: 13073 RVA: 0x00103608 File Offset: 0x00101808
		// Note: this type is marked as 'beforefieldinit'.
		static WebRequestModulesSection()
		{
			Il2CppClassPointerStore<WebRequestModulesSection>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Configuration", "WebRequestModulesSection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebRequestModulesSection>.NativeClassPtr);
			WebRequestModulesSection.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestModulesSection>.NativeClassPtr, 100669587);
			WebRequestModulesSection.NativeMethodInfoPtr_get_Properties_Protected_Virtual_get_ConfigurationPropertyCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestModulesSection>.NativeClassPtr, 100669588);
		}

		// Token: 0x06003312 RID: 13074 RVA: 0x00102B7C File Offset: 0x00100D7C
		public WebRequestModulesSection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002795 RID: 10133
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002796 RID: 10134
		private static readonly IntPtr NativeMethodInfoPtr_get_Properties_Protected_Virtual_get_ConfigurationPropertyCollection_0;
	}
}
