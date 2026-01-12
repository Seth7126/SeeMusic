using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Namotion.Reflection;

namespace NJsonSchema.Generation
{
	// Token: 0x0200004E RID: 78
	public class IXmlDocsSettings : Il2CppObjectBase
	{
		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000378 RID: 888 RVA: 0x000111EC File Offset: 0x0000F3EC
		public unsafe virtual bool UseXmlDocumentation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDocsSettings.NativeMethodInfoPtr_get_UseXmlDocumentation_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000379 RID: 889 RVA: 0x00011248 File Offset: 0x0000F448
		public unsafe virtual bool ResolveExternalXmlDocumentation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDocsSettings.NativeMethodInfoPtr_get_ResolveExternalXmlDocumentation_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600037A RID: 890 RVA: 0x000112A4 File Offset: 0x0000F4A4
		public unsafe virtual XmlDocsFormattingMode XmlDocumentationFormatting
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDocsSettings.NativeMethodInfoPtr_get_XmlDocumentationFormatting_Public_Abstract_Virtual_New_get_XmlDocsFormattingMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00011300 File Offset: 0x0000F500
		// Note: this type is marked as 'beforefieldinit'.
		static IXmlDocsSettings()
		{
			Il2CppClassPointerStore<IXmlDocsSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Generation", "IXmlDocsSettings");
			IXmlDocsSettings.NativeMethodInfoPtr_get_UseXmlDocumentation_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDocsSettings>.NativeClassPtr, 100663623);
			IXmlDocsSettings.NativeMethodInfoPtr_get_ResolveExternalXmlDocumentation_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDocsSettings>.NativeClassPtr, 100663624);
			IXmlDocsSettings.NativeMethodInfoPtr_get_XmlDocumentationFormatting_Public_Abstract_Virtual_New_get_XmlDocsFormattingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDocsSettings>.NativeClassPtr, 100663625);
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00002EE1 File Offset: 0x000010E1
		public IXmlDocsSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000233 RID: 563
		private static readonly IntPtr NativeMethodInfoPtr_get_UseXmlDocumentation_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000234 RID: 564
		private static readonly IntPtr NativeMethodInfoPtr_get_ResolveExternalXmlDocumentation_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000235 RID: 565
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlDocumentationFormatting_Public_Abstract_Virtual_New_get_XmlDocsFormattingMode_0;
	}
}
