using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000246 RID: 582
	public class XmlSchemaSimpleTypeContent : XmlSchemaAnnotated
	{
		// Token: 0x06002C43 RID: 11331 RVA: 0x000ECDC0 File Offset: 0x000EAFC0
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaSimpleTypeContent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaSimpleTypeContent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSimpleTypeContent.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C44 RID: 11332 RVA: 0x000ECE0B File Offset: 0x000EB00B
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaSimpleTypeContent()
		{
			Il2CppClassPointerStore<XmlSchemaSimpleTypeContent>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaSimpleTypeContent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaSimpleTypeContent>.NativeClassPtr);
			XmlSchemaSimpleTypeContent.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSimpleTypeContent>.NativeClassPtr, 100669121);
		}

		// Token: 0x06002C45 RID: 11333 RVA: 0x000D7E10 File Offset: 0x000D6010
		public XmlSchemaSimpleTypeContent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400227D RID: 8829
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
