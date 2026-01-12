using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000135 RID: 309
	public class XmlSerializerFactory : Object
	{
		// Token: 0x060018E6 RID: 6374 RVA: 0x0008B7B8 File Offset: 0x000899B8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializerFactory()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializerFactory>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializerFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018E7 RID: 6375 RVA: 0x0008B804 File Offset: 0x00089A04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 520834, RefRangeEnd = 520835, XrefRangeStart = 520833, XrefRangeEnd = 520834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializer CreateSerializer(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializerFactory.NativeMethodInfoPtr_CreateSerializer_Public_XmlSerializer_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSerializer>(intPtr3) : null;
			}
		}

		// Token: 0x060018E8 RID: 6376 RVA: 0x0008B874 File Offset: 0x00089A74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 520836, RefRangeEnd = 520837, XrefRangeStart = 520835, XrefRangeEnd = 520836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializer CreateSerializer(Type type, XmlRootAttribute root)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(root);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializerFactory.NativeMethodInfoPtr_CreateSerializer_Public_XmlSerializer_Type_XmlRootAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSerializer>(intPtr3) : null;
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x0008B8FC File Offset: 0x00089AFC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 520860, RefRangeEnd = 520862, XrefRangeStart = 520837, XrefRangeEnd = 520860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializer CreateSerializer(Type type, XmlAttributeOverrides overrides, Il2CppReferenceArray<Type> extraTypes, XmlRootAttribute root, string defaultNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializerFactory.NativeMethodInfoPtr_CreateSerializer_Public_XmlSerializer_Type_XmlAttributeOverrides_Il2CppReferenceArray_1_Type_XmlRootAttribute_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSerializer>(intPtr3) : null;
		}

		// Token: 0x060018EA RID: 6378 RVA: 0x0008B9CC File Offset: 0x00089BCC
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSerializerFactory()
		{
			Il2CppClassPointerStore<XmlSerializerFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlSerializerFactory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSerializerFactory>.NativeClassPtr);
			XmlSerializerFactory.NativeFieldInfoPtr_serializersBySource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializerFactory>.NativeClassPtr, "serializersBySource");
			XmlSerializerFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializerFactory>.NativeClassPtr, 100666833);
			XmlSerializerFactory.NativeMethodInfoPtr_CreateSerializer_Public_XmlSerializer_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializerFactory>.NativeClassPtr, 100666834);
			XmlSerializerFactory.NativeMethodInfoPtr_CreateSerializer_Public_XmlSerializer_Type_XmlRootAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializerFactory>.NativeClassPtr, 100666835);
			XmlSerializerFactory.NativeMethodInfoPtr_CreateSerializer_Public_XmlSerializer_Type_XmlAttributeOverrides_Il2CppReferenceArray_1_Type_XmlRootAttribute_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializerFactory>.NativeClassPtr, 100666836);
		}

		// Token: 0x060018EB RID: 6379 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlSerializerFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x060018EC RID: 6380 RVA: 0x0008BA60 File Offset: 0x00089C60
		// (set) Token: 0x060018ED RID: 6381 RVA: 0x0008BA8B File Offset: 0x00089C8B
		public unsafe static Hashtable serializersBySource
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSerializerFactory.NativeFieldInfoPtr_serializersBySource, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSerializerFactory.NativeFieldInfoPtr_serializersBySource, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001476 RID: 5238
		private static readonly IntPtr NativeFieldInfoPtr_serializersBySource;

		// Token: 0x04001477 RID: 5239
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001478 RID: 5240
		private static readonly IntPtr NativeMethodInfoPtr_CreateSerializer_Public_XmlSerializer_Type_0;

		// Token: 0x04001479 RID: 5241
		private static readonly IntPtr NativeMethodInfoPtr_CreateSerializer_Public_XmlSerializer_Type_XmlRootAttribute_0;

		// Token: 0x0400147A RID: 5242
		private static readonly IntPtr NativeMethodInfoPtr_CreateSerializer_Public_XmlSerializer_Type_XmlAttributeOverrides_Il2CppReferenceArray_1_Type_XmlRootAttribute_String_0;
	}
}
