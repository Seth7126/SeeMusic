using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000145 RID: 325
	public class XmlSerializableMapping : XmlTypeMapping
	{
		// Token: 0x060019D8 RID: 6616 RVA: 0x0009000C File Offset: 0x0008E20C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 521372, RefRangeEnd = 521373, XrefRangeStart = 521280, XrefRangeEnd = 521372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializableMapping(XmlRootAttribute root, string elementName, string ns, TypeData typeData, string xmlType, string xmlTypeNamespace)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializableMapping>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(root);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(elementName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeData);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(xmlType);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(xmlTypeNamespace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializableMapping.NativeMethodInfoPtr__ctor_Internal_Void_XmlRootAttribute_String_String_TypeData_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019D9 RID: 6617 RVA: 0x000900E8 File Offset: 0x0008E2E8
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSerializableMapping()
		{
			Il2CppClassPointerStore<XmlSerializableMapping>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlSerializableMapping");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSerializableMapping>.NativeClassPtr);
			XmlSerializableMapping.NativeFieldInfoPtr__schema = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializableMapping>.NativeClassPtr, "_schema");
			XmlSerializableMapping.NativeFieldInfoPtr__schemaType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializableMapping>.NativeClassPtr, "_schemaType");
			XmlSerializableMapping.NativeFieldInfoPtr__schemaTypeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializableMapping>.NativeClassPtr, "_schemaTypeName");
			XmlSerializableMapping.NativeMethodInfoPtr__ctor_Internal_Void_XmlRootAttribute_String_String_TypeData_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializableMapping>.NativeClassPtr, 100666952);
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x00090168 File Offset: 0x0008E368
		public XmlSerializableMapping(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x060019DB RID: 6619 RVA: 0x00090174 File Offset: 0x0008E374
		// (set) Token: 0x060019DC RID: 6620 RVA: 0x000901A8 File Offset: 0x0008E3A8
		public unsafe XmlSchema _schema
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializableMapping.NativeFieldInfoPtr__schema);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializableMapping.NativeFieldInfoPtr__schema), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x060019DD RID: 6621 RVA: 0x000901D0 File Offset: 0x0008E3D0
		// (set) Token: 0x060019DE RID: 6622 RVA: 0x00090204 File Offset: 0x0008E404
		public unsafe XmlSchemaComplexType _schemaType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializableMapping.NativeFieldInfoPtr__schemaType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaComplexType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializableMapping.NativeFieldInfoPtr__schemaType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x060019DF RID: 6623 RVA: 0x0009022C File Offset: 0x0008E42C
		// (set) Token: 0x060019E0 RID: 6624 RVA: 0x00090260 File Offset: 0x0008E460
		public unsafe XmlQualifiedName _schemaTypeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializableMapping.NativeFieldInfoPtr__schemaTypeName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializableMapping.NativeFieldInfoPtr__schemaTypeName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400151A RID: 5402
		private static readonly IntPtr NativeFieldInfoPtr__schema;

		// Token: 0x0400151B RID: 5403
		private static readonly IntPtr NativeFieldInfoPtr__schemaType;

		// Token: 0x0400151C RID: 5404
		private static readonly IntPtr NativeFieldInfoPtr__schemaTypeName;

		// Token: 0x0400151D RID: 5405
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlRootAttribute_String_String_TypeData_String_String_0;
	}
}
