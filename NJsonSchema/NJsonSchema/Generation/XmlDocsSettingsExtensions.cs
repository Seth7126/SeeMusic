using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Namotion.Reflection;

namespace NJsonSchema.Generation
{
	// Token: 0x0200007C RID: 124
	public static class XmlDocsSettingsExtensions : Object
	{
		// Token: 0x06000652 RID: 1618 RVA: 0x0001C0DC File Offset: 0x0001A2DC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1080332, RefRangeEnd = 1080337, XrefRangeStart = 1080323, XrefRangeEnd = 1080332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlDocsOptions GetXmlDocsOptions(this IXmlDocsSettings settings)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(settings);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocsSettingsExtensions.NativeMethodInfoPtr_GetXmlDocsOptions_Internal_Static_XmlDocsOptions_IXmlDocsSettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlDocsOptions>(intPtr3) : null;
			}
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x0001C13A File Offset: 0x0001A33A
		// Note: this type is marked as 'beforefieldinit'.
		static XmlDocsSettingsExtensions()
		{
			Il2CppClassPointerStore<XmlDocsSettingsExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Generation", "XmlDocsSettingsExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlDocsSettingsExtensions>.NativeClassPtr);
			XmlDocsSettingsExtensions.NativeMethodInfoPtr_GetXmlDocsOptions_Internal_Static_XmlDocsOptions_IXmlDocsSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocsSettingsExtensions>.NativeClassPtr, 100663783);
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00002344 File Offset: 0x00000544
		public XmlDocsSettingsExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040003DC RID: 988
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlDocsOptions_Internal_Static_XmlDocsOptions_IXmlDocsSettings_0;
	}
}
