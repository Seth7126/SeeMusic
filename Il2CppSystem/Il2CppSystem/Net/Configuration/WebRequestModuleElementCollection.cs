using System;
using System.Reflection;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Configuration;

namespace Il2CppSystem.Net.Configuration
{
	// Token: 0x02000388 RID: 904
	[DefaultMember("Item")]
	public sealed class WebRequestModuleElementCollection : ConfigurationElementCollection
	{
		// Token: 0x06003313 RID: 13075 RVA: 0x00103660 File Offset: 0x00101860
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619888, XrefRangeEnd = 619891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebRequestModuleElementCollection()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebRequestModuleElementCollection>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestModuleElementCollection.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003314 RID: 13076 RVA: 0x001036AB File Offset: 0x001018AB
		// Note: this type is marked as 'beforefieldinit'.
		static WebRequestModuleElementCollection()
		{
			Il2CppClassPointerStore<WebRequestModuleElementCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Configuration", "WebRequestModuleElementCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebRequestModuleElementCollection>.NativeClassPtr);
			WebRequestModuleElementCollection.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestModuleElementCollection>.NativeClassPtr, 100669589);
		}

		// Token: 0x06003315 RID: 13077 RVA: 0x001029CC File Offset: 0x00100BCC
		public WebRequestModuleElementCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002797 RID: 10135
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
