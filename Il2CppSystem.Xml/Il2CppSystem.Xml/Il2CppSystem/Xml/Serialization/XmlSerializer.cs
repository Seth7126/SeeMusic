using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.CodeDom.Compiler;
using Il2CppSystem.Collections;
using Il2CppSystem.IO;
using Il2CppSystem.Reflection;
using Il2CppSystem.Security.Policy;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000132 RID: 306
	public class XmlSerializer : Object
	{
		// Token: 0x06001878 RID: 6264 RVA: 0x00088EF0 File Offset: 0x000870F0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 520118, RefRangeEnd = 520121, XrefRangeStart = 520117, XrefRangeEnd = 520118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001879 RID: 6265 RVA: 0x00088F3C File Offset: 0x0008713C
		[CallerCount(170)]
		[CachedScanResults(RefRangeStart = 520122, RefRangeEnd = 520292, XrefRangeStart = 520121, XrefRangeEnd = 520122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializer(Type type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600187A RID: 6266 RVA: 0x00088FA0 File Offset: 0x000871A0
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 52561, RefRangeEnd = 52573, XrefRangeStart = 52561, XrefRangeEnd = 52573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializer(XmlTypeMapping xmlTypeMapping)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlTypeMapping);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr__ctor_Public_Void_XmlTypeMapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600187B RID: 6267 RVA: 0x00089004 File Offset: 0x00087204
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 55844, RefRangeEnd = 55846, XrefRangeStart = 55844, XrefRangeEnd = 55846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializer(XmlMapping mapping, XmlSerializer.SerializerData data)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mapping);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr__ctor_Internal_Void_XmlMapping_SerializerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x00089080 File Offset: 0x00087280
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520292, XrefRangeEnd = 520293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializer(Type type, string defaultNamespace)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr__ctor_Public_Void_Type_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x000890FC File Offset: 0x000872FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520293, XrefRangeEnd = 520294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializer(Type type, Il2CppReferenceArray<Type> extraTypes)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extraTypes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr__ctor_Public_Void_Type_Il2CppReferenceArray_1_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x00089178 File Offset: 0x00087378
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializer(Type type, XmlAttributeOverrides overrides, Il2CppReferenceArray<Type> extraTypes, XmlRootAttribute root, string defaultNamespace, string location)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(overrides);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extraTypes);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(root);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(location);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr__ctor_Public_Void_Type_XmlAttributeOverrides_Il2CppReferenceArray_1_Type_XmlRootAttribute_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600187F RID: 6271 RVA: 0x00089254 File Offset: 0x00087454
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520294, XrefRangeEnd = 520295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializer(Type type, XmlAttributeOverrides overrides)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(overrides);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr__ctor_Public_Void_Type_XmlAttributeOverrides_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001880 RID: 6272 RVA: 0x000892D0 File Offset: 0x000874D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520295, XrefRangeEnd = 520296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializer(Type type, XmlRootAttribute root)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(root);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr__ctor_Public_Void_Type_XmlRootAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001881 RID: 6273 RVA: 0x0008934C File Offset: 0x0008754C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 520318, RefRangeEnd = 520325, XrefRangeStart = 520296, XrefRangeEnd = 520318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializer(Type type, XmlAttributeOverrides overrides, Il2CppReferenceArray<Type> extraTypes, XmlRootAttribute root, string defaultNamespace)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(overrides);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extraTypes);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(root);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr__ctor_Public_Void_Type_XmlAttributeOverrides_Il2CppReferenceArray_1_Type_XmlRootAttribute_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06001882 RID: 6274 RVA: 0x00089410 File Offset: 0x00087610
		public unsafe XmlMapping Mapping
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_get_Mapping_Internal_get_XmlMapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlMapping>(intPtr3) : null;
			}
		}

		// Token: 0x06001883 RID: 6275 RVA: 0x00089468 File Offset: 0x00087668
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializer(Type type, XmlAttributeOverrides overrides, Il2CppReferenceArray<Type> extraTypes, XmlRootAttribute root, string defaultNamespace, string location, Evidence evidence)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(overrides);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extraTypes);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(root);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(location);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(evidence);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr__ctor_Public_Void_Type_XmlAttributeOverrides_Il2CppReferenceArray_1_Type_XmlRootAttribute_String_String_Evidence_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001884 RID: 6276 RVA: 0x0008955C File Offset: 0x0008775C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520325, XrefRangeEnd = 520333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_UnknownAttribute(XmlAttributeEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_add_UnknownAttribute_Public_add_Void_XmlAttributeEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001885 RID: 6277 RVA: 0x000895B8 File Offset: 0x000877B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520333, XrefRangeEnd = 520341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_UnknownAttribute(XmlAttributeEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_remove_UnknownAttribute_Public_rem_Void_XmlAttributeEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001886 RID: 6278 RVA: 0x00089614 File Offset: 0x00087814
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520341, XrefRangeEnd = 520349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_UnknownElement(XmlElementEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_add_UnknownElement_Public_add_Void_XmlElementEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001887 RID: 6279 RVA: 0x00089670 File Offset: 0x00087870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520349, XrefRangeEnd = 520357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_UnknownElement(XmlElementEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_remove_UnknownElement_Public_rem_Void_XmlElementEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001888 RID: 6280 RVA: 0x000896CC File Offset: 0x000878CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520357, XrefRangeEnd = 520365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_UnknownNode(XmlNodeEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_add_UnknownNode_Public_add_Void_XmlNodeEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001889 RID: 6281 RVA: 0x00089728 File Offset: 0x00087928
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520365, XrefRangeEnd = 520373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_UnknownNode(XmlNodeEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_remove_UnknownNode_Public_rem_Void_XmlNodeEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600188A RID: 6282 RVA: 0x00089784 File Offset: 0x00087984
		[CallerCount(0)]
		public unsafe virtual void OnUnknownAttribute(XmlAttributeEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSerializer.NativeMethodInfoPtr_OnUnknownAttribute_Internal_Virtual_New_Void_XmlAttributeEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600188B RID: 6283 RVA: 0x000897E8 File Offset: 0x000879E8
		[CallerCount(0)]
		public unsafe virtual void OnUnknownElement(XmlElementEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSerializer.NativeMethodInfoPtr_OnUnknownElement_Internal_Virtual_New_Void_XmlElementEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600188C RID: 6284 RVA: 0x0008984C File Offset: 0x00087A4C
		[CallerCount(0)]
		public unsafe virtual void OnUnknownNode(XmlNodeEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSerializer.NativeMethodInfoPtr_OnUnknownNode_Internal_Virtual_New_Void_XmlNodeEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600188D RID: 6285 RVA: 0x000898B0 File Offset: 0x00087AB0
		[CallerCount(0)]
		public unsafe virtual void OnUnreferencedObject(UnreferencedObjectEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSerializer.NativeMethodInfoPtr_OnUnreferencedObject_Internal_Virtual_New_Void_UnreferencedObjectEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600188E RID: 6286 RVA: 0x00089914 File Offset: 0x00087B14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520373, XrefRangeEnd = 520381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_UnreferencedObject(UnreferencedObjectEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_add_UnreferencedObject_Public_add_Void_UnreferencedObjectEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x00089970 File Offset: 0x00087B70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520381, XrefRangeEnd = 520389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_UnreferencedObject(UnreferencedObjectEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_remove_UnreferencedObject_Public_rem_Void_UnreferencedObjectEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x000899CC File Offset: 0x00087BCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520389, XrefRangeEnd = 520392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool CanDeserialize(XmlReader xmlReader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlReader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSerializer.NativeMethodInfoPtr_CanDeserialize_Public_Virtual_New_Boolean_XmlReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001891 RID: 6289 RVA: 0x00089A40 File Offset: 0x00087C40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520392, XrefRangeEnd = 520398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual XmlSerializationReader CreateReader()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSerializer.NativeMethodInfoPtr_CreateReader_Protected_Virtual_New_XmlSerializationReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSerializationReader>(intPtr3) : null;
		}

		// Token: 0x06001892 RID: 6290 RVA: 0x00089AA4 File Offset: 0x00087CA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520398, XrefRangeEnd = 520404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual XmlSerializationWriter CreateWriter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSerializer.NativeMethodInfoPtr_CreateWriter_Protected_Virtual_New_XmlSerializationWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSerializationWriter>(intPtr3) : null;
		}

		// Token: 0x06001893 RID: 6291 RVA: 0x00089B08 File Offset: 0x00087D08
		[CallerCount(59)]
		[CachedScanResults(RefRangeStart = 520412, RefRangeEnd = 520471, XrefRangeStart = 520404, XrefRangeEnd = 520412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Deserialize(Stream stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_Deserialize_Public_Object_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06001894 RID: 6292 RVA: 0x00089B78 File Offset: 0x00087D78
		[CallerCount(32)]
		[CachedScanResults(RefRangeStart = 520479, RefRangeEnd = 520511, XrefRangeStart = 520471, XrefRangeEnd = 520479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Deserialize(TextReader textReader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(textReader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_Deserialize_Public_Object_TextReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06001895 RID: 6293 RVA: 0x00089BE8 File Offset: 0x00087DE8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 520518, RefRangeEnd = 520522, XrefRangeStart = 520511, XrefRangeEnd = 520518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Deserialize(XmlReader xmlReader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlReader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_Deserialize_Public_Object_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06001896 RID: 6294 RVA: 0x00089C58 File Offset: 0x00087E58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520522, XrefRangeEnd = 520527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object Deserialize(XmlSerializationReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSerializer.NativeMethodInfoPtr_Deserialize_Protected_Virtual_New_Object_XmlSerializationReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06001897 RID: 6295 RVA: 0x00089CD0 File Offset: 0x00087ED0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520527, XrefRangeEnd = 520553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<XmlSerializer> FromMappings(Il2CppReferenceArray<XmlMapping> mappings)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mappings);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_FromMappings_Public_Static_Il2CppReferenceArray_1_XmlSerializer_Il2CppReferenceArray_1_XmlMapping_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlSerializer>>(intPtr3) : null;
			}
		}

		// Token: 0x06001898 RID: 6296 RVA: 0x00089D30 File Offset: 0x00087F30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520553, XrefRangeEnd = 520563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<XmlSerializer> FromTypes(Il2CppReferenceArray<Type> types)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(types);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_FromTypes_Public_Static_Il2CppReferenceArray_1_XmlSerializer_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlSerializer>>(intPtr3) : null;
			}
		}

		// Token: 0x06001899 RID: 6297 RVA: 0x00089D90 File Offset: 0x00087F90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520563, XrefRangeEnd = 520567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Serialize(Object o, XmlSerializationWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSerializer.NativeMethodInfoPtr_Serialize_Protected_Virtual_New_Void_Object_XmlSerializationWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600189A RID: 6298 RVA: 0x00089E0C File Offset: 0x0008800C
		[CallerCount(80)]
		[CachedScanResults(RefRangeStart = 520574, RefRangeEnd = 520654, XrefRangeStart = 520567, XrefRangeEnd = 520574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Serialize(Stream stream, Object o)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(o);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_Serialize_Public_Void_Stream_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x00089E80 File Offset: 0x00088080
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 520660, RefRangeEnd = 520661, XrefRangeStart = 520654, XrefRangeEnd = 520660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Serialize(TextWriter textWriter, Object o)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(textWriter);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(o);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_Serialize_Public_Void_TextWriter_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x00089EF4 File Offset: 0x000880F4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 520662, RefRangeEnd = 520665, XrefRangeStart = 520661, XrefRangeEnd = 520662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Serialize(XmlWriter xmlWriter, Object o)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlWriter);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(o);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_Serialize_Public_Void_XmlWriter_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x00089F68 File Offset: 0x00088168
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520665, XrefRangeEnd = 520673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Serialize(Stream stream, Object o, XmlSerializerNamespaces namespaces)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(o);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(namespaces);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_Serialize_Public_Void_Stream_Object_XmlSerializerNamespaces_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x00089FF4 File Offset: 0x000881F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520673, XrefRangeEnd = 520695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Serialize(TextWriter textWriter, Object o, XmlSerializerNamespaces namespaces)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(textWriter);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(o);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(namespaces);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_Serialize_Public_Void_TextWriter_Object_XmlSerializerNamespaces_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x0008A080 File Offset: 0x00088280
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 520720, RefRangeEnd = 520725, XrefRangeStart = 520695, XrefRangeEnd = 520720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Serialize(XmlWriter xmlWriter, Object o, XmlSerializerNamespaces namespaces)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlWriter);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(o);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(namespaces);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_Serialize_Public_Void_XmlWriter_Object_XmlSerializerNamespaces_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018A0 RID: 6304 RVA: 0x0008A10C File Offset: 0x0008830C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520725, XrefRangeEnd = 520731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Deserialize(XmlReader xmlReader, string encodingStyle, XmlDeserializationEvents events)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlReader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(encodingStyle);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(events));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_Deserialize_Public_Object_XmlReader_String_XmlDeserializationEvents_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060018A1 RID: 6305 RVA: 0x0008A1B0 File Offset: 0x000883B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520731, XrefRangeEnd = 520737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Deserialize(XmlReader xmlReader, string encodingStyle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlReader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(encodingStyle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_Deserialize_Public_Object_XmlReader_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x0008A238 File Offset: 0x00088438
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520737, XrefRangeEnd = 520743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Deserialize(XmlReader xmlReader, XmlDeserializationEvents events)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlReader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(events));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_Deserialize_Public_Object_XmlReader_XmlDeserializationEvents_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060018A3 RID: 6307 RVA: 0x0008A2C4 File Offset: 0x000884C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520743, XrefRangeEnd = 520749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<XmlSerializer> FromMappings(Il2CppReferenceArray<XmlMapping> mappings, Evidence evidence)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mappings);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(evidence);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_FromMappings_Public_Static_Il2CppReferenceArray_1_XmlSerializer_Il2CppReferenceArray_1_XmlMapping_Evidence_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlSerializer>>(intPtr3) : null;
		}

		// Token: 0x060018A4 RID: 6308 RVA: 0x0008A33C File Offset: 0x0008853C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520749, XrefRangeEnd = 520755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<XmlSerializer> FromMappings(Il2CppReferenceArray<XmlMapping> mappings, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mappings);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_FromMappings_Public_Static_Il2CppReferenceArray_1_XmlSerializer_Il2CppReferenceArray_1_XmlMapping_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlSerializer>>(intPtr3) : null;
		}

		// Token: 0x060018A5 RID: 6309 RVA: 0x0008A3B4 File Offset: 0x000885B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520755, XrefRangeEnd = 520759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetXmlSerializerAssemblyName(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_GetXmlSerializerAssemblyName_Public_Static_String_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060018A6 RID: 6310 RVA: 0x0008A408 File Offset: 0x00088608
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520759, XrefRangeEnd = 520769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetXmlSerializerAssemblyName(Type type, string defaultNamespace)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_GetXmlSerializerAssemblyName_Public_Static_String_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060018A7 RID: 6311 RVA: 0x0008A474 File Offset: 0x00088674
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520769, XrefRangeEnd = 520775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Serialize(XmlWriter xmlWriter, Object o, XmlSerializerNamespaces namespaces, string encodingStyle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlWriter);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(o);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(namespaces);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(encodingStyle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_Serialize_Public_Void_XmlWriter_Object_XmlSerializerNamespaces_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x0008A518 File Offset: 0x00088718
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520775, XrefRangeEnd = 520781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Serialize(XmlWriter xmlWriter, Object o, XmlSerializerNamespaces namespaces, string encodingStyle, string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlWriter);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(o);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(namespaces);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(encodingStyle);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_Serialize_Public_Void_XmlWriter_Object_XmlSerializerNamespaces_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018A9 RID: 6313 RVA: 0x0008A5D4 File Offset: 0x000887D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 520804, RefRangeEnd = 520805, XrefRangeStart = 520781, XrefRangeEnd = 520804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializationWriter CreateWriter(XmlMapping typeMapping)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeMapping);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_CreateWriter_Private_XmlSerializationWriter_XmlMapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSerializationWriter>(intPtr3) : null;
			}
		}

		// Token: 0x060018AA RID: 6314 RVA: 0x0008A644 File Offset: 0x00088844
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520805, XrefRangeEnd = 520809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializationReader CreateReader(XmlMapping typeMapping)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeMapping);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_CreateReader_Private_XmlSerializationReader_XmlMapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSerializationReader>(intPtr3) : null;
			}
		}

		// Token: 0x060018AB RID: 6315 RVA: 0x0008A6B4 File Offset: 0x000888B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520809, XrefRangeEnd = 520815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckGeneratedTypes(XmlMapping typeMapping)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeMapping);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_CheckGeneratedTypes_Private_Void_XmlMapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060018AC RID: 6316 RVA: 0x0008A710 File Offset: 0x00088910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520815, XrefRangeEnd = 520821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateSerializersAsync(XmlSerializer.GenerationBatch batch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(batch);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_GenerateSerializersAsync_Private_Void_GenerationBatch_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060018AD RID: 6317 RVA: 0x0008A76C File Offset: 0x0008896C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520821, XrefRangeEnd = 520827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RunSerializerGeneration(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_RunSerializerGeneration_Private_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060018AE RID: 6318 RVA: 0x0008A7C8 File Offset: 0x000889C8
		[CallerCount(0)]
		public unsafe XmlSerializer.GenerationBatch LoadFromSatelliteAssembly(XmlSerializer.GenerationBatch batch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(batch);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_LoadFromSatelliteAssembly_Private_GenerationBatch_GenerationBatch_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSerializer.GenerationBatch>(intPtr3) : null;
			}
		}

		// Token: 0x060018AF RID: 6319 RVA: 0x0008A838 File Offset: 0x00088A38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520827, XrefRangeEnd = 520830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Assembly GenerateSerializer(Il2CppReferenceArray<Type> types, Il2CppReferenceArray<XmlMapping> mappings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(types);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mappings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_GenerateSerializer_Public_Static_Assembly_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_XmlMapping_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr3) : null;
		}

		// Token: 0x060018B0 RID: 6320 RVA: 0x0008A8B0 File Offset: 0x00088AB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520830, XrefRangeEnd = 520833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Assembly GenerateSerializer(Il2CppReferenceArray<Type> types, Il2CppReferenceArray<XmlMapping> mappings, CompilerParameters parameters)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(types);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mappings);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.NativeMethodInfoPtr_GenerateSerializer_Public_Static_Assembly_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_XmlMapping_CompilerParameters_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr3) : null;
		}

		// Token: 0x060018B1 RID: 6321 RVA: 0x0008A940 File Offset: 0x00088B40
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSerializer()
		{
			Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlSerializer");
			XmlSerializer.NativeFieldInfoPtr_WsdlNamespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, "WsdlNamespace");
			XmlSerializer.NativeFieldInfoPtr_EncodingNamespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, "EncodingNamespace");
			XmlSerializer.NativeFieldInfoPtr_WsdlTypesNamespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, "WsdlTypesNamespace");
			XmlSerializer.NativeFieldInfoPtr_generationThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, "generationThreshold");
			XmlSerializer.NativeFieldInfoPtr_backgroundGeneration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, "backgroundGeneration");
			XmlSerializer.NativeFieldInfoPtr_deleteTempFiles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, "deleteTempFiles");
			XmlSerializer.NativeFieldInfoPtr_generatorFallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, "generatorFallback");
			XmlSerializer.NativeFieldInfoPtr_customSerializer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, "customSerializer");
			XmlSerializer.NativeFieldInfoPtr_typeMapping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, "typeMapping");
			XmlSerializer.NativeFieldInfoPtr_serializerData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, "serializerData");
			XmlSerializer.NativeFieldInfoPtr_serializerTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, "serializerTypes");
			XmlSerializer.NativeFieldInfoPtr_onUnreferencedObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, "onUnreferencedObject");
			XmlSerializer.NativeFieldInfoPtr_onUnknownAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, "onUnknownAttribute");
			XmlSerializer.NativeFieldInfoPtr_onUnknownElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, "onUnknownElement");
			XmlSerializer.NativeFieldInfoPtr_onUnknownNode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, "onUnknownNode");
			XmlSerializer.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666773);
			XmlSerializer.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666774);
			XmlSerializer.NativeMethodInfoPtr__ctor_Public_Void_XmlTypeMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666775);
			XmlSerializer.NativeMethodInfoPtr__ctor_Internal_Void_XmlMapping_SerializerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666776);
			XmlSerializer.NativeMethodInfoPtr__ctor_Public_Void_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666777);
			XmlSerializer.NativeMethodInfoPtr__ctor_Public_Void_Type_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666778);
			XmlSerializer.NativeMethodInfoPtr__ctor_Public_Void_Type_XmlAttributeOverrides_Il2CppReferenceArray_1_Type_XmlRootAttribute_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666779);
			XmlSerializer.NativeMethodInfoPtr__ctor_Public_Void_Type_XmlAttributeOverrides_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666780);
			XmlSerializer.NativeMethodInfoPtr__ctor_Public_Void_Type_XmlRootAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666781);
			XmlSerializer.NativeMethodInfoPtr__ctor_Public_Void_Type_XmlAttributeOverrides_Il2CppReferenceArray_1_Type_XmlRootAttribute_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666782);
			XmlSerializer.NativeMethodInfoPtr_get_Mapping_Internal_get_XmlMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666783);
			XmlSerializer.NativeMethodInfoPtr__ctor_Public_Void_Type_XmlAttributeOverrides_Il2CppReferenceArray_1_Type_XmlRootAttribute_String_String_Evidence_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666784);
			XmlSerializer.NativeMethodInfoPtr_add_UnknownAttribute_Public_add_Void_XmlAttributeEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666785);
			XmlSerializer.NativeMethodInfoPtr_remove_UnknownAttribute_Public_rem_Void_XmlAttributeEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666786);
			XmlSerializer.NativeMethodInfoPtr_add_UnknownElement_Public_add_Void_XmlElementEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666787);
			XmlSerializer.NativeMethodInfoPtr_remove_UnknownElement_Public_rem_Void_XmlElementEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666788);
			XmlSerializer.NativeMethodInfoPtr_add_UnknownNode_Public_add_Void_XmlNodeEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666789);
			XmlSerializer.NativeMethodInfoPtr_remove_UnknownNode_Public_rem_Void_XmlNodeEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666790);
			XmlSerializer.NativeMethodInfoPtr_OnUnknownAttribute_Internal_Virtual_New_Void_XmlAttributeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666791);
			XmlSerializer.NativeMethodInfoPtr_OnUnknownElement_Internal_Virtual_New_Void_XmlElementEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666792);
			XmlSerializer.NativeMethodInfoPtr_OnUnknownNode_Internal_Virtual_New_Void_XmlNodeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666793);
			XmlSerializer.NativeMethodInfoPtr_OnUnreferencedObject_Internal_Virtual_New_Void_UnreferencedObjectEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666794);
			XmlSerializer.NativeMethodInfoPtr_add_UnreferencedObject_Public_add_Void_UnreferencedObjectEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666795);
			XmlSerializer.NativeMethodInfoPtr_remove_UnreferencedObject_Public_rem_Void_UnreferencedObjectEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666796);
			XmlSerializer.NativeMethodInfoPtr_CanDeserialize_Public_Virtual_New_Boolean_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666797);
			XmlSerializer.NativeMethodInfoPtr_CreateReader_Protected_Virtual_New_XmlSerializationReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666798);
			XmlSerializer.NativeMethodInfoPtr_CreateWriter_Protected_Virtual_New_XmlSerializationWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666799);
			XmlSerializer.NativeMethodInfoPtr_Deserialize_Public_Object_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666800);
			XmlSerializer.NativeMethodInfoPtr_Deserialize_Public_Object_TextReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666801);
			XmlSerializer.NativeMethodInfoPtr_Deserialize_Public_Object_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666802);
			XmlSerializer.NativeMethodInfoPtr_Deserialize_Protected_Virtual_New_Object_XmlSerializationReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666803);
			XmlSerializer.NativeMethodInfoPtr_FromMappings_Public_Static_Il2CppReferenceArray_1_XmlSerializer_Il2CppReferenceArray_1_XmlMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666804);
			XmlSerializer.NativeMethodInfoPtr_FromTypes_Public_Static_Il2CppReferenceArray_1_XmlSerializer_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666805);
			XmlSerializer.NativeMethodInfoPtr_Serialize_Protected_Virtual_New_Void_Object_XmlSerializationWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666806);
			XmlSerializer.NativeMethodInfoPtr_Serialize_Public_Void_Stream_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666807);
			XmlSerializer.NativeMethodInfoPtr_Serialize_Public_Void_TextWriter_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666808);
			XmlSerializer.NativeMethodInfoPtr_Serialize_Public_Void_XmlWriter_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666809);
			XmlSerializer.NativeMethodInfoPtr_Serialize_Public_Void_Stream_Object_XmlSerializerNamespaces_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666810);
			XmlSerializer.NativeMethodInfoPtr_Serialize_Public_Void_TextWriter_Object_XmlSerializerNamespaces_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666811);
			XmlSerializer.NativeMethodInfoPtr_Serialize_Public_Void_XmlWriter_Object_XmlSerializerNamespaces_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666812);
			XmlSerializer.NativeMethodInfoPtr_Deserialize_Public_Object_XmlReader_String_XmlDeserializationEvents_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666813);
			XmlSerializer.NativeMethodInfoPtr_Deserialize_Public_Object_XmlReader_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666814);
			XmlSerializer.NativeMethodInfoPtr_Deserialize_Public_Object_XmlReader_XmlDeserializationEvents_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666815);
			XmlSerializer.NativeMethodInfoPtr_FromMappings_Public_Static_Il2CppReferenceArray_1_XmlSerializer_Il2CppReferenceArray_1_XmlMapping_Evidence_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666816);
			XmlSerializer.NativeMethodInfoPtr_FromMappings_Public_Static_Il2CppReferenceArray_1_XmlSerializer_Il2CppReferenceArray_1_XmlMapping_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666817);
			XmlSerializer.NativeMethodInfoPtr_GetXmlSerializerAssemblyName_Public_Static_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666818);
			XmlSerializer.NativeMethodInfoPtr_GetXmlSerializerAssemblyName_Public_Static_String_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666819);
			XmlSerializer.NativeMethodInfoPtr_Serialize_Public_Void_XmlWriter_Object_XmlSerializerNamespaces_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666820);
			XmlSerializer.NativeMethodInfoPtr_Serialize_Public_Void_XmlWriter_Object_XmlSerializerNamespaces_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666821);
			XmlSerializer.NativeMethodInfoPtr_CreateWriter_Private_XmlSerializationWriter_XmlMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666822);
			XmlSerializer.NativeMethodInfoPtr_CreateReader_Private_XmlSerializationReader_XmlMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666823);
			XmlSerializer.NativeMethodInfoPtr_CheckGeneratedTypes_Private_Void_XmlMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666824);
			XmlSerializer.NativeMethodInfoPtr_GenerateSerializersAsync_Private_Void_GenerationBatch_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666825);
			XmlSerializer.NativeMethodInfoPtr_RunSerializerGeneration_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666826);
			XmlSerializer.NativeMethodInfoPtr_LoadFromSatelliteAssembly_Private_GenerationBatch_GenerationBatch_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666827);
			XmlSerializer.NativeMethodInfoPtr_GenerateSerializer_Public_Static_Assembly_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_XmlMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666828);
			XmlSerializer.NativeMethodInfoPtr_GenerateSerializer_Public_Static_Assembly_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_XmlMapping_CompilerParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, 100666829);
		}

		// Token: 0x060018B2 RID: 6322 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlSerializer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x060018B3 RID: 6323 RVA: 0x0008AF08 File Offset: 0x00089108
		// (set) Token: 0x060018B4 RID: 6324 RVA: 0x0008AF28 File Offset: 0x00089128
		public unsafe static string WsdlNamespace
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSerializer.NativeFieldInfoPtr_WsdlNamespace, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSerializer.NativeFieldInfoPtr_WsdlNamespace, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x060018B5 RID: 6325 RVA: 0x0008AF40 File Offset: 0x00089140
		// (set) Token: 0x060018B6 RID: 6326 RVA: 0x0008AF60 File Offset: 0x00089160
		public unsafe static string EncodingNamespace
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSerializer.NativeFieldInfoPtr_EncodingNamespace, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSerializer.NativeFieldInfoPtr_EncodingNamespace, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x060018B7 RID: 6327 RVA: 0x0008AF78 File Offset: 0x00089178
		// (set) Token: 0x060018B8 RID: 6328 RVA: 0x0008AF98 File Offset: 0x00089198
		public unsafe static string WsdlTypesNamespace
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSerializer.NativeFieldInfoPtr_WsdlTypesNamespace, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSerializer.NativeFieldInfoPtr_WsdlTypesNamespace, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x060018B9 RID: 6329 RVA: 0x0008AFB0 File Offset: 0x000891B0
		// (set) Token: 0x060018BA RID: 6330 RVA: 0x0008AFCE File Offset: 0x000891CE
		public unsafe static int generationThreshold
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XmlSerializer.NativeFieldInfoPtr_generationThreshold, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSerializer.NativeFieldInfoPtr_generationThreshold, (void*)(&value));
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x060018BB RID: 6331 RVA: 0x0008AFE0 File Offset: 0x000891E0
		// (set) Token: 0x060018BC RID: 6332 RVA: 0x0008AFFE File Offset: 0x000891FE
		public unsafe static bool backgroundGeneration
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(XmlSerializer.NativeFieldInfoPtr_backgroundGeneration, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSerializer.NativeFieldInfoPtr_backgroundGeneration, (void*)(&value));
			}
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x060018BD RID: 6333 RVA: 0x0008B010 File Offset: 0x00089210
		// (set) Token: 0x060018BE RID: 6334 RVA: 0x0008B02E File Offset: 0x0008922E
		public unsafe static bool deleteTempFiles
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(XmlSerializer.NativeFieldInfoPtr_deleteTempFiles, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSerializer.NativeFieldInfoPtr_deleteTempFiles, (void*)(&value));
			}
		}

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x060018BF RID: 6335 RVA: 0x0008B040 File Offset: 0x00089240
		// (set) Token: 0x060018C0 RID: 6336 RVA: 0x0008B05E File Offset: 0x0008925E
		public unsafe static bool generatorFallback
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(XmlSerializer.NativeFieldInfoPtr_generatorFallback, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSerializer.NativeFieldInfoPtr_generatorFallback, (void*)(&value));
			}
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x060018C1 RID: 6337 RVA: 0x0008B070 File Offset: 0x00089270
		// (set) Token: 0x060018C2 RID: 6338 RVA: 0x0008B098 File Offset: 0x00089298
		public unsafe bool customSerializer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.NativeFieldInfoPtr_customSerializer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.NativeFieldInfoPtr_customSerializer)) = value;
			}
		}

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x060018C3 RID: 6339 RVA: 0x0008B0BC File Offset: 0x000892BC
		// (set) Token: 0x060018C4 RID: 6340 RVA: 0x0008B0F0 File Offset: 0x000892F0
		public unsafe XmlMapping typeMapping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.NativeFieldInfoPtr_typeMapping);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlMapping>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.NativeFieldInfoPtr_typeMapping), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x060018C5 RID: 6341 RVA: 0x0008B118 File Offset: 0x00089318
		// (set) Token: 0x060018C6 RID: 6342 RVA: 0x0008B14C File Offset: 0x0008934C
		public unsafe XmlSerializer.SerializerData serializerData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.NativeFieldInfoPtr_serializerData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSerializer.SerializerData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.NativeFieldInfoPtr_serializerData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x060018C7 RID: 6343 RVA: 0x0008B174 File Offset: 0x00089374
		// (set) Token: 0x060018C8 RID: 6344 RVA: 0x0008B19F File Offset: 0x0008939F
		public unsafe static Hashtable serializerTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSerializer.NativeFieldInfoPtr_serializerTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSerializer.NativeFieldInfoPtr_serializerTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x060018C9 RID: 6345 RVA: 0x0008B1B4 File Offset: 0x000893B4
		// (set) Token: 0x060018CA RID: 6346 RVA: 0x0008B1E8 File Offset: 0x000893E8
		public unsafe UnreferencedObjectEventHandler onUnreferencedObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.NativeFieldInfoPtr_onUnreferencedObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnreferencedObjectEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.NativeFieldInfoPtr_onUnreferencedObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x060018CB RID: 6347 RVA: 0x0008B210 File Offset: 0x00089410
		// (set) Token: 0x060018CC RID: 6348 RVA: 0x0008B244 File Offset: 0x00089444
		public unsafe XmlAttributeEventHandler onUnknownAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.NativeFieldInfoPtr_onUnknownAttribute);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlAttributeEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.NativeFieldInfoPtr_onUnknownAttribute), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x060018CD RID: 6349 RVA: 0x0008B26C File Offset: 0x0008946C
		// (set) Token: 0x060018CE RID: 6350 RVA: 0x0008B2A0 File Offset: 0x000894A0
		public unsafe XmlElementEventHandler onUnknownElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.NativeFieldInfoPtr_onUnknownElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlElementEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.NativeFieldInfoPtr_onUnknownElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x060018CF RID: 6351 RVA: 0x0008B2C8 File Offset: 0x000894C8
		// (set) Token: 0x060018D0 RID: 6352 RVA: 0x0008B2FC File Offset: 0x000894FC
		public unsafe XmlNodeEventHandler onUnknownNode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.NativeFieldInfoPtr_onUnknownNode);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNodeEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.NativeFieldInfoPtr_onUnknownNode), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001424 RID: 5156
		private static readonly IntPtr NativeFieldInfoPtr_WsdlNamespace;

		// Token: 0x04001425 RID: 5157
		private static readonly IntPtr NativeFieldInfoPtr_EncodingNamespace;

		// Token: 0x04001426 RID: 5158
		private static readonly IntPtr NativeFieldInfoPtr_WsdlTypesNamespace;

		// Token: 0x04001427 RID: 5159
		private static readonly IntPtr NativeFieldInfoPtr_generationThreshold;

		// Token: 0x04001428 RID: 5160
		private static readonly IntPtr NativeFieldInfoPtr_backgroundGeneration;

		// Token: 0x04001429 RID: 5161
		private static readonly IntPtr NativeFieldInfoPtr_deleteTempFiles;

		// Token: 0x0400142A RID: 5162
		private static readonly IntPtr NativeFieldInfoPtr_generatorFallback;

		// Token: 0x0400142B RID: 5163
		private static readonly IntPtr NativeFieldInfoPtr_customSerializer;

		// Token: 0x0400142C RID: 5164
		private static readonly IntPtr NativeFieldInfoPtr_typeMapping;

		// Token: 0x0400142D RID: 5165
		private static readonly IntPtr NativeFieldInfoPtr_serializerData;

		// Token: 0x0400142E RID: 5166
		private static readonly IntPtr NativeFieldInfoPtr_serializerTypes;

		// Token: 0x0400142F RID: 5167
		private static readonly IntPtr NativeFieldInfoPtr_onUnreferencedObject;

		// Token: 0x04001430 RID: 5168
		private static readonly IntPtr NativeFieldInfoPtr_onUnknownAttribute;

		// Token: 0x04001431 RID: 5169
		private static readonly IntPtr NativeFieldInfoPtr_onUnknownElement;

		// Token: 0x04001432 RID: 5170
		private static readonly IntPtr NativeFieldInfoPtr_onUnknownNode;

		// Token: 0x04001433 RID: 5171
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04001434 RID: 5172
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;

		// Token: 0x04001435 RID: 5173
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlTypeMapping_0;

		// Token: 0x04001436 RID: 5174
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlMapping_SerializerData_0;

		// Token: 0x04001437 RID: 5175
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_String_0;

		// Token: 0x04001438 RID: 5176
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_Il2CppReferenceArray_1_Type_0;

		// Token: 0x04001439 RID: 5177
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_XmlAttributeOverrides_Il2CppReferenceArray_1_Type_XmlRootAttribute_String_String_0;

		// Token: 0x0400143A RID: 5178
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_XmlAttributeOverrides_0;

		// Token: 0x0400143B RID: 5179
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_XmlRootAttribute_0;

		// Token: 0x0400143C RID: 5180
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_XmlAttributeOverrides_Il2CppReferenceArray_1_Type_XmlRootAttribute_String_0;

		// Token: 0x0400143D RID: 5181
		private static readonly IntPtr NativeMethodInfoPtr_get_Mapping_Internal_get_XmlMapping_0;

		// Token: 0x0400143E RID: 5182
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_XmlAttributeOverrides_Il2CppReferenceArray_1_Type_XmlRootAttribute_String_String_Evidence_0;

		// Token: 0x0400143F RID: 5183
		private static readonly IntPtr NativeMethodInfoPtr_add_UnknownAttribute_Public_add_Void_XmlAttributeEventHandler_0;

		// Token: 0x04001440 RID: 5184
		private static readonly IntPtr NativeMethodInfoPtr_remove_UnknownAttribute_Public_rem_Void_XmlAttributeEventHandler_0;

		// Token: 0x04001441 RID: 5185
		private static readonly IntPtr NativeMethodInfoPtr_add_UnknownElement_Public_add_Void_XmlElementEventHandler_0;

		// Token: 0x04001442 RID: 5186
		private static readonly IntPtr NativeMethodInfoPtr_remove_UnknownElement_Public_rem_Void_XmlElementEventHandler_0;

		// Token: 0x04001443 RID: 5187
		private static readonly IntPtr NativeMethodInfoPtr_add_UnknownNode_Public_add_Void_XmlNodeEventHandler_0;

		// Token: 0x04001444 RID: 5188
		private static readonly IntPtr NativeMethodInfoPtr_remove_UnknownNode_Public_rem_Void_XmlNodeEventHandler_0;

		// Token: 0x04001445 RID: 5189
		private static readonly IntPtr NativeMethodInfoPtr_OnUnknownAttribute_Internal_Virtual_New_Void_XmlAttributeEventArgs_0;

		// Token: 0x04001446 RID: 5190
		private static readonly IntPtr NativeMethodInfoPtr_OnUnknownElement_Internal_Virtual_New_Void_XmlElementEventArgs_0;

		// Token: 0x04001447 RID: 5191
		private static readonly IntPtr NativeMethodInfoPtr_OnUnknownNode_Internal_Virtual_New_Void_XmlNodeEventArgs_0;

		// Token: 0x04001448 RID: 5192
		private static readonly IntPtr NativeMethodInfoPtr_OnUnreferencedObject_Internal_Virtual_New_Void_UnreferencedObjectEventArgs_0;

		// Token: 0x04001449 RID: 5193
		private static readonly IntPtr NativeMethodInfoPtr_add_UnreferencedObject_Public_add_Void_UnreferencedObjectEventHandler_0;

		// Token: 0x0400144A RID: 5194
		private static readonly IntPtr NativeMethodInfoPtr_remove_UnreferencedObject_Public_rem_Void_UnreferencedObjectEventHandler_0;

		// Token: 0x0400144B RID: 5195
		private static readonly IntPtr NativeMethodInfoPtr_CanDeserialize_Public_Virtual_New_Boolean_XmlReader_0;

		// Token: 0x0400144C RID: 5196
		private static readonly IntPtr NativeMethodInfoPtr_CreateReader_Protected_Virtual_New_XmlSerializationReader_0;

		// Token: 0x0400144D RID: 5197
		private static readonly IntPtr NativeMethodInfoPtr_CreateWriter_Protected_Virtual_New_XmlSerializationWriter_0;

		// Token: 0x0400144E RID: 5198
		private static readonly IntPtr NativeMethodInfoPtr_Deserialize_Public_Object_Stream_0;

		// Token: 0x0400144F RID: 5199
		private static readonly IntPtr NativeMethodInfoPtr_Deserialize_Public_Object_TextReader_0;

		// Token: 0x04001450 RID: 5200
		private static readonly IntPtr NativeMethodInfoPtr_Deserialize_Public_Object_XmlReader_0;

		// Token: 0x04001451 RID: 5201
		private static readonly IntPtr NativeMethodInfoPtr_Deserialize_Protected_Virtual_New_Object_XmlSerializationReader_0;

		// Token: 0x04001452 RID: 5202
		private static readonly IntPtr NativeMethodInfoPtr_FromMappings_Public_Static_Il2CppReferenceArray_1_XmlSerializer_Il2CppReferenceArray_1_XmlMapping_0;

		// Token: 0x04001453 RID: 5203
		private static readonly IntPtr NativeMethodInfoPtr_FromTypes_Public_Static_Il2CppReferenceArray_1_XmlSerializer_Il2CppReferenceArray_1_Type_0;

		// Token: 0x04001454 RID: 5204
		private static readonly IntPtr NativeMethodInfoPtr_Serialize_Protected_Virtual_New_Void_Object_XmlSerializationWriter_0;

		// Token: 0x04001455 RID: 5205
		private static readonly IntPtr NativeMethodInfoPtr_Serialize_Public_Void_Stream_Object_0;

		// Token: 0x04001456 RID: 5206
		private static readonly IntPtr NativeMethodInfoPtr_Serialize_Public_Void_TextWriter_Object_0;

		// Token: 0x04001457 RID: 5207
		private static readonly IntPtr NativeMethodInfoPtr_Serialize_Public_Void_XmlWriter_Object_0;

		// Token: 0x04001458 RID: 5208
		private static readonly IntPtr NativeMethodInfoPtr_Serialize_Public_Void_Stream_Object_XmlSerializerNamespaces_0;

		// Token: 0x04001459 RID: 5209
		private static readonly IntPtr NativeMethodInfoPtr_Serialize_Public_Void_TextWriter_Object_XmlSerializerNamespaces_0;

		// Token: 0x0400145A RID: 5210
		private static readonly IntPtr NativeMethodInfoPtr_Serialize_Public_Void_XmlWriter_Object_XmlSerializerNamespaces_0;

		// Token: 0x0400145B RID: 5211
		private static readonly IntPtr NativeMethodInfoPtr_Deserialize_Public_Object_XmlReader_String_XmlDeserializationEvents_0;

		// Token: 0x0400145C RID: 5212
		private static readonly IntPtr NativeMethodInfoPtr_Deserialize_Public_Object_XmlReader_String_0;

		// Token: 0x0400145D RID: 5213
		private static readonly IntPtr NativeMethodInfoPtr_Deserialize_Public_Object_XmlReader_XmlDeserializationEvents_0;

		// Token: 0x0400145E RID: 5214
		private static readonly IntPtr NativeMethodInfoPtr_FromMappings_Public_Static_Il2CppReferenceArray_1_XmlSerializer_Il2CppReferenceArray_1_XmlMapping_Evidence_0;

		// Token: 0x0400145F RID: 5215
		private static readonly IntPtr NativeMethodInfoPtr_FromMappings_Public_Static_Il2CppReferenceArray_1_XmlSerializer_Il2CppReferenceArray_1_XmlMapping_Type_0;

		// Token: 0x04001460 RID: 5216
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlSerializerAssemblyName_Public_Static_String_Type_0;

		// Token: 0x04001461 RID: 5217
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlSerializerAssemblyName_Public_Static_String_Type_String_0;

		// Token: 0x04001462 RID: 5218
		private static readonly IntPtr NativeMethodInfoPtr_Serialize_Public_Void_XmlWriter_Object_XmlSerializerNamespaces_String_0;

		// Token: 0x04001463 RID: 5219
		private static readonly IntPtr NativeMethodInfoPtr_Serialize_Public_Void_XmlWriter_Object_XmlSerializerNamespaces_String_String_0;

		// Token: 0x04001464 RID: 5220
		private static readonly IntPtr NativeMethodInfoPtr_CreateWriter_Private_XmlSerializationWriter_XmlMapping_0;

		// Token: 0x04001465 RID: 5221
		private static readonly IntPtr NativeMethodInfoPtr_CreateReader_Private_XmlSerializationReader_XmlMapping_0;

		// Token: 0x04001466 RID: 5222
		private static readonly IntPtr NativeMethodInfoPtr_CheckGeneratedTypes_Private_Void_XmlMapping_0;

		// Token: 0x04001467 RID: 5223
		private static readonly IntPtr NativeMethodInfoPtr_GenerateSerializersAsync_Private_Void_GenerationBatch_0;

		// Token: 0x04001468 RID: 5224
		private static readonly IntPtr NativeMethodInfoPtr_RunSerializerGeneration_Private_Void_Object_0;

		// Token: 0x04001469 RID: 5225
		private static readonly IntPtr NativeMethodInfoPtr_LoadFromSatelliteAssembly_Private_GenerationBatch_GenerationBatch_0;

		// Token: 0x0400146A RID: 5226
		private static readonly IntPtr NativeMethodInfoPtr_GenerateSerializer_Public_Static_Assembly_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_XmlMapping_0;

		// Token: 0x0400146B RID: 5227
		private static readonly IntPtr NativeMethodInfoPtr_GenerateSerializer_Public_Static_Assembly_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_XmlMapping_CompilerParameters_0;

		// Token: 0x02000133 RID: 307
		public class SerializerData : Object
		{
			// Token: 0x060018D1 RID: 6353 RVA: 0x0008B324 File Offset: 0x00089524
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520112, XrefRangeEnd = 520117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XmlSerializationWriter CreateWriter()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.SerializerData.NativeMethodInfoPtr_CreateWriter_Public_XmlSerializationWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSerializationWriter>(intPtr3) : null;
			}

			// Token: 0x060018D2 RID: 6354 RVA: 0x0008B37C File Offset: 0x0008957C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SerializerData()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializer.SerializerData>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.SerializerData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060018D3 RID: 6355 RVA: 0x0008B3C8 File Offset: 0x000895C8
			// Note: this type is marked as 'beforefieldinit'.
			static SerializerData()
			{
				Il2CppClassPointerStore<XmlSerializer.SerializerData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, "SerializerData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSerializer.SerializerData>.NativeClassPtr);
				XmlSerializer.SerializerData.NativeFieldInfoPtr_ReaderMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializer.SerializerData>.NativeClassPtr, "ReaderMethod");
				XmlSerializer.SerializerData.NativeFieldInfoPtr_WriterType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializer.SerializerData>.NativeClassPtr, "WriterType");
				XmlSerializer.SerializerData.NativeFieldInfoPtr_WriterMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializer.SerializerData>.NativeClassPtr, "WriterMethod");
				XmlSerializer.SerializerData.NativeFieldInfoPtr_Batch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializer.SerializerData>.NativeClassPtr, "Batch");
				XmlSerializer.SerializerData.NativeFieldInfoPtr_Implementation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializer.SerializerData>.NativeClassPtr, "Implementation");
				XmlSerializer.SerializerData.NativeMethodInfoPtr_CreateWriter_Public_XmlSerializationWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer.SerializerData>.NativeClassPtr, 100666830);
				XmlSerializer.SerializerData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer.SerializerData>.NativeClassPtr, 100666831);
			}

			// Token: 0x060018D4 RID: 6356 RVA: 0x000021EC File Offset: 0x000003EC
			public SerializerData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170007D6 RID: 2006
			// (get) Token: 0x060018D5 RID: 6357 RVA: 0x0008B480 File Offset: 0x00089680
			// (set) Token: 0x060018D6 RID: 6358 RVA: 0x0008B4B4 File Offset: 0x000896B4
			public unsafe MethodInfo ReaderMethod
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.SerializerData.NativeFieldInfoPtr_ReaderMethod);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.SerializerData.NativeFieldInfoPtr_ReaderMethod), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170007D7 RID: 2007
			// (get) Token: 0x060018D7 RID: 6359 RVA: 0x0008B4DC File Offset: 0x000896DC
			// (set) Token: 0x060018D8 RID: 6360 RVA: 0x0008B510 File Offset: 0x00089710
			public unsafe Type WriterType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.SerializerData.NativeFieldInfoPtr_WriterType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.SerializerData.NativeFieldInfoPtr_WriterType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170007D8 RID: 2008
			// (get) Token: 0x060018D9 RID: 6361 RVA: 0x0008B538 File Offset: 0x00089738
			// (set) Token: 0x060018DA RID: 6362 RVA: 0x0008B56C File Offset: 0x0008976C
			public unsafe MethodInfo WriterMethod
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.SerializerData.NativeFieldInfoPtr_WriterMethod);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.SerializerData.NativeFieldInfoPtr_WriterMethod), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170007D9 RID: 2009
			// (get) Token: 0x060018DB RID: 6363 RVA: 0x0008B594 File Offset: 0x00089794
			// (set) Token: 0x060018DC RID: 6364 RVA: 0x0008B5C8 File Offset: 0x000897C8
			public unsafe XmlSerializer.GenerationBatch Batch
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.SerializerData.NativeFieldInfoPtr_Batch);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSerializer.GenerationBatch>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.SerializerData.NativeFieldInfoPtr_Batch), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170007DA RID: 2010
			// (get) Token: 0x060018DD RID: 6365 RVA: 0x0008B5F0 File Offset: 0x000897F0
			// (set) Token: 0x060018DE RID: 6366 RVA: 0x0008B624 File Offset: 0x00089824
			public unsafe XmlSerializerImplementation Implementation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.SerializerData.NativeFieldInfoPtr_Implementation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSerializerImplementation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.SerializerData.NativeFieldInfoPtr_Implementation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400146C RID: 5228
			private static readonly IntPtr NativeFieldInfoPtr_ReaderMethod;

			// Token: 0x0400146D RID: 5229
			private static readonly IntPtr NativeFieldInfoPtr_WriterType;

			// Token: 0x0400146E RID: 5230
			private static readonly IntPtr NativeFieldInfoPtr_WriterMethod;

			// Token: 0x0400146F RID: 5231
			private static readonly IntPtr NativeFieldInfoPtr_Batch;

			// Token: 0x04001470 RID: 5232
			private static readonly IntPtr NativeFieldInfoPtr_Implementation;

			// Token: 0x04001471 RID: 5233
			private static readonly IntPtr NativeMethodInfoPtr_CreateWriter_Public_XmlSerializationWriter_0;

			// Token: 0x04001472 RID: 5234
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000134 RID: 308
		public class GenerationBatch : Object
		{
			// Token: 0x060018DF RID: 6367 RVA: 0x0008B64C File Offset: 0x0008984C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GenerationBatch()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializer.GenerationBatch>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializer.GenerationBatch.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060018E0 RID: 6368 RVA: 0x0008B698 File Offset: 0x00089898
			// Note: this type is marked as 'beforefieldinit'.
			static GenerationBatch()
			{
				Il2CppClassPointerStore<XmlSerializer.GenerationBatch>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlSerializer>.NativeClassPtr, "GenerationBatch");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSerializer.GenerationBatch>.NativeClassPtr);
				XmlSerializer.GenerationBatch.NativeFieldInfoPtr_Maps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializer.GenerationBatch>.NativeClassPtr, "Maps");
				XmlSerializer.GenerationBatch.NativeFieldInfoPtr_Datas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializer.GenerationBatch>.NativeClassPtr, "Datas");
				XmlSerializer.GenerationBatch.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializer.GenerationBatch>.NativeClassPtr, 100666832);
			}

			// Token: 0x060018E1 RID: 6369 RVA: 0x000021EC File Offset: 0x000003EC
			public GenerationBatch(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170007DB RID: 2011
			// (get) Token: 0x060018E2 RID: 6370 RVA: 0x0008B700 File Offset: 0x00089900
			// (set) Token: 0x060018E3 RID: 6371 RVA: 0x0008B734 File Offset: 0x00089934
			public unsafe Il2CppReferenceArray<XmlMapping> Maps
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.GenerationBatch.NativeFieldInfoPtr_Maps);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlMapping>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.GenerationBatch.NativeFieldInfoPtr_Maps), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170007DC RID: 2012
			// (get) Token: 0x060018E4 RID: 6372 RVA: 0x0008B75C File Offset: 0x0008995C
			// (set) Token: 0x060018E5 RID: 6373 RVA: 0x0008B790 File Offset: 0x00089990
			public unsafe Il2CppReferenceArray<XmlSerializer.SerializerData> Datas
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.GenerationBatch.NativeFieldInfoPtr_Datas);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlSerializer.SerializerData>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializer.GenerationBatch.NativeFieldInfoPtr_Datas), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001473 RID: 5235
			private static readonly IntPtr NativeFieldInfoPtr_Maps;

			// Token: 0x04001474 RID: 5236
			private static readonly IntPtr NativeFieldInfoPtr_Datas;

			// Token: 0x04001475 RID: 5237
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
