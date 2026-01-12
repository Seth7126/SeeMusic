using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200020D RID: 525
	public class XmlSchemaContent : XmlSchemaAnnotated
	{
		// Token: 0x0600294B RID: 10571 RVA: 0x000DDCEC File Offset: 0x000DBEEC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaContent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaContent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaContent.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600294C RID: 10572 RVA: 0x000DDD37 File Offset: 0x000DBF37
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaContent()
		{
			Il2CppClassPointerStore<XmlSchemaContent>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaContent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaContent>.NativeClassPtr);
			XmlSchemaContent.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaContent>.NativeClassPtr, 100668722);
		}

		// Token: 0x0600294D RID: 10573 RVA: 0x000D7E10 File Offset: 0x000D6010
		public XmlSchemaContent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002040 RID: 8256
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
