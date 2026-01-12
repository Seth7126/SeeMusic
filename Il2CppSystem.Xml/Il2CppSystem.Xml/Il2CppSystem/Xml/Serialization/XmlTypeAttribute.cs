using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Text;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000138 RID: 312
	public class XmlTypeAttribute : Attribute
	{
		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x060018FB RID: 6395 RVA: 0x0008BDDC File Offset: 0x00089FDC
		public unsafe bool IncludeInSchema
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeAttribute.NativeMethodInfoPtr_get_IncludeInSchema_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x060018FC RID: 6396 RVA: 0x0008BE2C File Offset: 0x0008A02C
		public unsafe string Namespace
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeAttribute.NativeMethodInfoPtr_get_Namespace_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x060018FD RID: 6397 RVA: 0x0008BE78 File Offset: 0x0008A078
		public unsafe string TypeName
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 520881, RefRangeEnd = 520884, XrefRangeStart = 520879, XrefRangeEnd = 520881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeAttribute.NativeMethodInfoPtr_get_TypeName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x0008BEC4 File Offset: 0x0008A0C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 520892, RefRangeEnd = 520893, XrefRangeStart = 520884, XrefRangeEnd = 520892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddKeyHash(StringBuilder sb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeAttribute.NativeMethodInfoPtr_AddKeyHash_Internal_Void_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060018FF RID: 6399 RVA: 0x0008BF20 File Offset: 0x0008A120
		// Note: this type is marked as 'beforefieldinit'.
		static XmlTypeAttribute()
		{
			Il2CppClassPointerStore<XmlTypeAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlTypeAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTypeAttribute>.NativeClassPtr);
			XmlTypeAttribute.NativeFieldInfoPtr_includeInSchema = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeAttribute>.NativeClassPtr, "includeInSchema");
			XmlTypeAttribute.NativeFieldInfoPtr_ns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeAttribute>.NativeClassPtr, "ns");
			XmlTypeAttribute.NativeFieldInfoPtr_typeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeAttribute>.NativeClassPtr, "typeName");
			XmlTypeAttribute.NativeMethodInfoPtr_get_IncludeInSchema_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeAttribute>.NativeClassPtr, 100666843);
			XmlTypeAttribute.NativeMethodInfoPtr_get_Namespace_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeAttribute>.NativeClassPtr, 100666844);
			XmlTypeAttribute.NativeMethodInfoPtr_get_TypeName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeAttribute>.NativeClassPtr, 100666845);
			XmlTypeAttribute.NativeMethodInfoPtr_AddKeyHash_Internal_Void_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeAttribute>.NativeClassPtr, 100666846);
		}

		// Token: 0x06001900 RID: 6400 RVA: 0x00002428 File Offset: 0x00000628
		public XmlTypeAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06001901 RID: 6401 RVA: 0x0008BFDC File Offset: 0x0008A1DC
		// (set) Token: 0x06001902 RID: 6402 RVA: 0x0008C004 File Offset: 0x0008A204
		public unsafe bool includeInSchema
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeAttribute.NativeFieldInfoPtr_includeInSchema);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeAttribute.NativeFieldInfoPtr_includeInSchema)) = value;
			}
		}

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06001903 RID: 6403 RVA: 0x0008C028 File Offset: 0x0008A228
		// (set) Token: 0x06001904 RID: 6404 RVA: 0x0008C051 File Offset: 0x0008A251
		public unsafe string ns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeAttribute.NativeFieldInfoPtr_ns);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeAttribute.NativeFieldInfoPtr_ns), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06001905 RID: 6405 RVA: 0x0008C078 File Offset: 0x0008A278
		// (set) Token: 0x06001906 RID: 6406 RVA: 0x0008C0A1 File Offset: 0x0008A2A1
		public unsafe string typeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeAttribute.NativeFieldInfoPtr_typeName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeAttribute.NativeFieldInfoPtr_typeName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04001482 RID: 5250
		private static readonly IntPtr NativeFieldInfoPtr_includeInSchema;

		// Token: 0x04001483 RID: 5251
		private static readonly IntPtr NativeFieldInfoPtr_ns;

		// Token: 0x04001484 RID: 5252
		private static readonly IntPtr NativeFieldInfoPtr_typeName;

		// Token: 0x04001485 RID: 5253
		private static readonly IntPtr NativeMethodInfoPtr_get_IncludeInSchema_Public_get_Boolean_0;

		// Token: 0x04001486 RID: 5254
		private static readonly IntPtr NativeMethodInfoPtr_get_Namespace_Public_get_String_0;

		// Token: 0x04001487 RID: 5255
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeName_Public_get_String_0;

		// Token: 0x04001488 RID: 5256
		private static readonly IntPtr NativeMethodInfoPtr_AddKeyHash_Internal_Void_StringBuilder_0;
	}
}
