using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.ComponentModel;
using Il2CppSystem.Xml;

namespace Il2CppSystem.Data
{
	// Token: 0x02000095 RID: 149
	public class XMLSchema : Object
	{
		// Token: 0x06000C14 RID: 3092 RVA: 0x000472E4 File Offset: 0x000454E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 698953, RefRangeEnd = 698955, XrefRangeStart = 698949, XrefRangeEnd = 698953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeConverter GetConverter(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XMLSchema.NativeMethodInfoPtr_GetConverter_Internal_Static_TypeConverter_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeConverter>(intPtr3) : null;
			}
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x00047344 File Offset: 0x00045544
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 699008, RefRangeEnd = 699012, XrefRangeStart = 698955, XrefRangeEnd = 699008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetProperties(Object instance, XmlAttributeCollection attrs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attrs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XMLSchema.NativeMethodInfoPtr_SetProperties_Internal_Static_Void_Object_XmlAttributeCollection_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x000473A8 File Offset: 0x000455A8
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 699014, RefRangeEnd = 699026, XrefRangeStart = 699012, XrefRangeEnd = 699014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool FEqualIdentity(XmlNode node, string name, string ns)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XMLSchema.NativeMethodInfoPtr_FEqualIdentity_Internal_Static_Boolean_XmlNode_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x00047430 File Offset: 0x00045630
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 699038, RefRangeEnd = 699040, XrefRangeStart = 699026, XrefRangeEnd = 699038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetBooleanAttribute(XmlElement element, string attrName, string attrNS, bool defVal)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(attrName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(attrNS);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defVal;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XMLSchema.NativeMethodInfoPtr_GetBooleanAttribute_Internal_Static_Boolean_XmlElement_String_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x000474CC File Offset: 0x000456CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 699051, RefRangeEnd = 699053, XrefRangeStart = 699040, XrefRangeEnd = 699051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GenUniqueColumnName(string proposedName, DataTable table)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(proposedName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(table);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XMLSchema.NativeMethodInfoPtr_GenUniqueColumnName_Internal_Static_String_String_DataTable_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x00047538 File Offset: 0x00045738
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XMLSchema()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XMLSchema>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XMLSchema.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x00047584 File Offset: 0x00045784
		// Note: this type is marked as 'beforefieldinit'.
		static XMLSchema()
		{
			Il2CppClassPointerStore<XMLSchema>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "XMLSchema");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XMLSchema>.NativeClassPtr);
			XMLSchema.NativeMethodInfoPtr_GetConverter_Internal_Static_TypeConverter_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XMLSchema>.NativeClassPtr, 100665153);
			XMLSchema.NativeMethodInfoPtr_SetProperties_Internal_Static_Void_Object_XmlAttributeCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XMLSchema>.NativeClassPtr, 100665154);
			XMLSchema.NativeMethodInfoPtr_FEqualIdentity_Internal_Static_Boolean_XmlNode_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XMLSchema>.NativeClassPtr, 100665155);
			XMLSchema.NativeMethodInfoPtr_GetBooleanAttribute_Internal_Static_Boolean_XmlElement_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XMLSchema>.NativeClassPtr, 100665156);
			XMLSchema.NativeMethodInfoPtr_GenUniqueColumnName_Internal_Static_String_String_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XMLSchema>.NativeClassPtr, 100665157);
			XMLSchema.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XMLSchema>.NativeClassPtr, 100665158);
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x000022B0 File Offset: 0x000004B0
		public XMLSchema(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000A08 RID: 2568
		private static readonly IntPtr NativeMethodInfoPtr_GetConverter_Internal_Static_TypeConverter_Type_0;

		// Token: 0x04000A09 RID: 2569
		private static readonly IntPtr NativeMethodInfoPtr_SetProperties_Internal_Static_Void_Object_XmlAttributeCollection_0;

		// Token: 0x04000A0A RID: 2570
		private static readonly IntPtr NativeMethodInfoPtr_FEqualIdentity_Internal_Static_Boolean_XmlNode_String_String_0;

		// Token: 0x04000A0B RID: 2571
		private static readonly IntPtr NativeMethodInfoPtr_GetBooleanAttribute_Internal_Static_Boolean_XmlElement_String_String_Boolean_0;

		// Token: 0x04000A0C RID: 2572
		private static readonly IntPtr NativeMethodInfoPtr_GenUniqueColumnName_Internal_Static_String_String_DataTable_0;

		// Token: 0x04000A0D RID: 2573
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
