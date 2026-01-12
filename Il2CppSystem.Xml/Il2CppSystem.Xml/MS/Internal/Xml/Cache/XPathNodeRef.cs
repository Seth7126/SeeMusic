using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x02000289 RID: 649
	public sealed class XPathNodeRef : ValueType
	{
		// Token: 0x060032D2 RID: 13010 RVA: 0x0011007C File Offset: 0x0010E27C
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 560081, RefRangeEnd = 560105, XrefRangeStart = 560080, XrefRangeEnd = 560081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XPathNodeRef(Il2CppReferenceArray<XPathNode> page, int idx)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XPathNodeRef>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(page);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNodeRef.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_XPathNode_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170010F1 RID: 4337
		// (get) Token: 0x060032D3 RID: 13011 RVA: 0x001100F8 File Offset: 0x0010E2F8
		public unsafe Il2CppReferenceArray<XPathNode> Page
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNodeRef.NativeMethodInfoPtr_get_Page_Public_get_Il2CppReferenceArray_1_XPathNode_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XPathNode>>(intPtr3) : null;
			}
		}

		// Token: 0x170010F2 RID: 4338
		// (get) Token: 0x060032D4 RID: 13012 RVA: 0x00110154 File Offset: 0x0010E354
		public unsafe int Index
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNodeRef.NativeMethodInfoPtr_get_Index_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060032D5 RID: 13013 RVA: 0x001101AC File Offset: 0x0010E3AC
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNodeRef.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032D6 RID: 13014 RVA: 0x00110204 File Offset: 0x0010E404
		// Note: this type is marked as 'beforefieldinit'.
		static XPathNodeRef()
		{
			Il2CppClassPointerStore<XPathNodeRef>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "MS.Internal.Xml.Cache", "XPathNodeRef");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XPathNodeRef>.NativeClassPtr);
			XPathNodeRef.NativeFieldInfoPtr__page = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathNodeRef>.NativeClassPtr, "_page");
			XPathNodeRef.NativeFieldInfoPtr__idx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathNodeRef>.NativeClassPtr, "_idx");
			XPathNodeRef.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_XPathNode_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNodeRef>.NativeClassPtr, 100669989);
			XPathNodeRef.NativeMethodInfoPtr_get_Page_Public_get_Il2CppReferenceArray_1_XPathNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNodeRef>.NativeClassPtr, 100669990);
			XPathNodeRef.NativeMethodInfoPtr_get_Index_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNodeRef>.NativeClassPtr, 100669991);
			XPathNodeRef.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNodeRef>.NativeClassPtr, 100669992);
		}

		// Token: 0x060032D7 RID: 13015 RVA: 0x0000A113 File Offset: 0x00008313
		public XPathNodeRef(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060032D8 RID: 13016 RVA: 0x001102AC File Offset: 0x0010E4AC
		public XPathNodeRef()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XPathNodeRef>.NativeClassPtr))
		{
		}

		// Token: 0x170010EF RID: 4335
		// (get) Token: 0x060032D9 RID: 13017 RVA: 0x001102C0 File Offset: 0x0010E4C0
		// (set) Token: 0x060032DA RID: 13018 RVA: 0x001102F4 File Offset: 0x0010E4F4
		public unsafe Il2CppReferenceArray<XPathNode> _page
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodeRef.NativeFieldInfoPtr__page);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XPathNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodeRef.NativeFieldInfoPtr__page), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010F0 RID: 4336
		// (get) Token: 0x060032DB RID: 13019 RVA: 0x0011031C File Offset: 0x0010E51C
		// (set) Token: 0x060032DC RID: 13020 RVA: 0x00110344 File Offset: 0x0010E544
		public unsafe int _idx
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodeRef.NativeFieldInfoPtr__idx);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodeRef.NativeFieldInfoPtr__idx)) = value;
			}
		}

		// Token: 0x04002862 RID: 10338
		private static readonly IntPtr NativeFieldInfoPtr__page;

		// Token: 0x04002863 RID: 10339
		private static readonly IntPtr NativeFieldInfoPtr__idx;

		// Token: 0x04002864 RID: 10340
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_XPathNode_Int32_0;

		// Token: 0x04002865 RID: 10341
		private static readonly IntPtr NativeMethodInfoPtr_get_Page_Public_get_Il2CppReferenceArray_1_XPathNode_0;

		// Token: 0x04002866 RID: 10342
		private static readonly IntPtr NativeMethodInfoPtr_get_Index_Public_get_Int32_0;

		// Token: 0x04002867 RID: 10343
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
