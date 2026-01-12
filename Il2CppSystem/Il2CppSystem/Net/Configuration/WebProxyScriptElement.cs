using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Configuration;

namespace Il2CppSystem.Net.Configuration
{
	// Token: 0x02000386 RID: 902
	public sealed class WebProxyScriptElement : ConfigurationElement
	{
		// Token: 0x0600330B RID: 13067 RVA: 0x00103468 File Offset: 0x00101668
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619876, XrefRangeEnd = 619879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebProxyScriptElement()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebProxyScriptElement>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxyScriptElement.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000FA0 RID: 4000
		// (get) Token: 0x0600330C RID: 13068 RVA: 0x001034B4 File Offset: 0x001016B4
		public unsafe override ConfigurationPropertyCollection Properties
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619879, XrefRangeEnd = 619882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxyScriptElement.NativeMethodInfoPtr_get_Properties_Protected_Virtual_get_ConfigurationPropertyCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConfigurationPropertyCollection>(intPtr3) : null;
			}
		}

		// Token: 0x0600330D RID: 13069 RVA: 0x0010350C File Offset: 0x0010170C
		// Note: this type is marked as 'beforefieldinit'.
		static WebProxyScriptElement()
		{
			Il2CppClassPointerStore<WebProxyScriptElement>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Configuration", "WebProxyScriptElement");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebProxyScriptElement>.NativeClassPtr);
			WebProxyScriptElement.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxyScriptElement>.NativeClassPtr, 100669585);
			WebProxyScriptElement.NativeMethodInfoPtr_get_Properties_Protected_Virtual_get_ConfigurationPropertyCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxyScriptElement>.NativeClassPtr, 100669586);
		}

		// Token: 0x0600330E RID: 13070 RVA: 0x0010293D File Offset: 0x00100B3D
		public WebProxyScriptElement(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002793 RID: 10131
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002794 RID: 10132
		private static readonly IntPtr NativeMethodInfoPtr_get_Properties_Protected_Virtual_get_ConfigurationPropertyCollection_0;
	}
}
