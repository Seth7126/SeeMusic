using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200020E RID: 526
	public class XmlSchemaContentModel : XmlSchemaAnnotated
	{
		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x0600294E RID: 10574 RVA: 0x000DDD70 File Offset: 0x000DBF70
		// (set) Token: 0x0600294F RID: 10575 RVA: 0x000DDDD4 File Offset: 0x000DBFD4
		public unsafe virtual XmlSchemaContent Content
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSchemaContentModel.NativeMethodInfoPtr_get_Content_Public_Abstract_Virtual_New_get_XmlSchemaContent_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaContent>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSchemaContentModel.NativeMethodInfoPtr_set_Content_Public_Abstract_Virtual_New_set_Void_XmlSchemaContent_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002950 RID: 10576 RVA: 0x000DDE38 File Offset: 0x000DC038
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaContentModel()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaContentModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaContentModel.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002951 RID: 10577 RVA: 0x000DDE84 File Offset: 0x000DC084
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaContentModel()
		{
			Il2CppClassPointerStore<XmlSchemaContentModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaContentModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaContentModel>.NativeClassPtr);
			XmlSchemaContentModel.NativeMethodInfoPtr_get_Content_Public_Abstract_Virtual_New_get_XmlSchemaContent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaContentModel>.NativeClassPtr, 100668723);
			XmlSchemaContentModel.NativeMethodInfoPtr_set_Content_Public_Abstract_Virtual_New_set_Void_XmlSchemaContent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaContentModel>.NativeClassPtr, 100668724);
			XmlSchemaContentModel.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaContentModel>.NativeClassPtr, 100668725);
		}

		// Token: 0x06002952 RID: 10578 RVA: 0x000D7E10 File Offset: 0x000D6010
		public XmlSchemaContentModel(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002041 RID: 8257
		private static readonly IntPtr NativeMethodInfoPtr_get_Content_Public_Abstract_Virtual_New_get_XmlSchemaContent_0;

		// Token: 0x04002042 RID: 8258
		private static readonly IntPtr NativeMethodInfoPtr_set_Content_Public_Abstract_Virtual_New_set_Void_XmlSchemaContent_0;

		// Token: 0x04002043 RID: 8259
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
