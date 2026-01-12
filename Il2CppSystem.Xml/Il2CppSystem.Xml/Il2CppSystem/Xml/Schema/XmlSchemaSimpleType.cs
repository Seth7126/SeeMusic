using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000245 RID: 581
	public class XmlSchemaSimpleType : XmlSchemaType
	{
		// Token: 0x06002C3B RID: 11323 RVA: 0x000ECB6C File Offset: 0x000EAD6C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 547739, RefRangeEnd = 547743, XrefRangeStart = 547732, XrefRangeEnd = 547739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaSimpleType()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaSimpleType>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSimpleType.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x06002C3C RID: 11324 RVA: 0x000ECBB8 File Offset: 0x000EADB8
		// (set) Token: 0x06002C3D RID: 11325 RVA: 0x000ECC10 File Offset: 0x000EAE10
		public unsafe XmlSchemaSimpleTypeContent Content
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSimpleType.NativeMethodInfoPtr_get_Content_Public_get_XmlSchemaSimpleTypeContent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleTypeContent>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSimpleType.NativeMethodInfoPtr_set_Content_Public_set_Void_XmlSchemaSimpleTypeContent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002C3E RID: 11326 RVA: 0x000ECC6C File Offset: 0x000EAE6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 547743, XrefRangeEnd = 547750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override XmlSchemaObject Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSchemaSimpleType.NativeMethodInfoPtr_Clone_Internal_Virtual_XmlSchemaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObject>(intPtr3) : null;
		}

		// Token: 0x06002C3F RID: 11327 RVA: 0x000ECCD0 File Offset: 0x000EAED0
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaSimpleType()
		{
			Il2CppClassPointerStore<XmlSchemaSimpleType>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaSimpleType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaSimpleType>.NativeClassPtr);
			XmlSchemaSimpleType.NativeFieldInfoPtr_content = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSimpleType>.NativeClassPtr, "content");
			XmlSchemaSimpleType.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSimpleType>.NativeClassPtr, 100669117);
			XmlSchemaSimpleType.NativeMethodInfoPtr_get_Content_Public_get_XmlSchemaSimpleTypeContent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSimpleType>.NativeClassPtr, 100669118);
			XmlSchemaSimpleType.NativeMethodInfoPtr_set_Content_Public_set_Void_XmlSchemaSimpleTypeContent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSimpleType>.NativeClassPtr, 100669119);
			XmlSchemaSimpleType.NativeMethodInfoPtr_Clone_Internal_Virtual_XmlSchemaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSimpleType>.NativeClassPtr, 100669120);
		}

		// Token: 0x06002C40 RID: 11328 RVA: 0x000DD85E File Offset: 0x000DBA5E
		public XmlSchemaSimpleType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x06002C41 RID: 11329 RVA: 0x000ECD64 File Offset: 0x000EAF64
		// (set) Token: 0x06002C42 RID: 11330 RVA: 0x000ECD98 File Offset: 0x000EAF98
		public unsafe XmlSchemaSimpleTypeContent content
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSimpleType.NativeFieldInfoPtr_content);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleTypeContent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSimpleType.NativeFieldInfoPtr_content), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002278 RID: 8824
		private static readonly IntPtr NativeFieldInfoPtr_content;

		// Token: 0x04002279 RID: 8825
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400227A RID: 8826
		private static readonly IntPtr NativeMethodInfoPtr_get_Content_Public_get_XmlSchemaSimpleTypeContent_0;

		// Token: 0x0400227B RID: 8827
		private static readonly IntPtr NativeMethodInfoPtr_set_Content_Public_set_Void_XmlSchemaSimpleTypeContent_0;

		// Token: 0x0400227C RID: 8828
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Internal_Virtual_XmlSchemaObject_0;
	}
}
