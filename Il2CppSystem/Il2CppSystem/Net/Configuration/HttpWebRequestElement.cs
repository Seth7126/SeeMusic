using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Configuration;

namespace Il2CppSystem.Net.Configuration
{
	// Token: 0x0200037F RID: 895
	public sealed class HttpWebRequestElement : ConfigurationElement
	{
		// Token: 0x060032F0 RID: 13040 RVA: 0x00102DF0 File Offset: 0x00100FF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619837, XrefRangeEnd = 619840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpWebRequestElement()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpWebRequestElement>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequestElement.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x060032F1 RID: 13041 RVA: 0x00102E3C File Offset: 0x0010103C
		public unsafe override ConfigurationPropertyCollection Properties
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619840, XrefRangeEnd = 619843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpWebRequestElement.NativeMethodInfoPtr_get_Properties_Protected_Virtual_get_ConfigurationPropertyCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConfigurationPropertyCollection>(intPtr3) : null;
			}
		}

		// Token: 0x060032F2 RID: 13042 RVA: 0x00102E94 File Offset: 0x00101094
		// Note: this type is marked as 'beforefieldinit'.
		static HttpWebRequestElement()
		{
			Il2CppClassPointerStore<HttpWebRequestElement>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Configuration", "HttpWebRequestElement");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpWebRequestElement>.NativeClassPtr);
			HttpWebRequestElement.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequestElement>.NativeClassPtr, 100669572);
			HttpWebRequestElement.NativeMethodInfoPtr_get_Properties_Protected_Virtual_get_ConfigurationPropertyCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpWebRequestElement>.NativeClassPtr, 100669573);
		}

		// Token: 0x060032F3 RID: 13043 RVA: 0x0010293D File Offset: 0x00100B3D
		public HttpWebRequestElement(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002786 RID: 10118
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002787 RID: 10119
		private static readonly IntPtr NativeMethodInfoPtr_get_Properties_Protected_Virtual_get_ConfigurationPropertyCollection_0;
	}
}
