using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x0200028B RID: 651
	public sealed class XPathNodePageInfo : Object
	{
		// Token: 0x170010F6 RID: 4342
		// (get) Token: 0x060032E5 RID: 13029 RVA: 0x0011072C File Offset: 0x0010E92C
		public unsafe int PageNumber
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNodePageInfo.NativeMethodInfoPtr_get_PageNumber_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010F7 RID: 4343
		// (get) Token: 0x060032E6 RID: 13030 RVA: 0x0011077C File Offset: 0x0010E97C
		public unsafe int NodeCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNodePageInfo.NativeMethodInfoPtr_get_NodeCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010F8 RID: 4344
		// (get) Token: 0x060032E7 RID: 13031 RVA: 0x001107CC File Offset: 0x0010E9CC
		public unsafe Il2CppReferenceArray<XPathNode> NextPage
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNodePageInfo.NativeMethodInfoPtr_get_NextPage_Public_get_Il2CppReferenceArray_1_XPathNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XPathNode>>(intPtr3) : null;
			}
		}

		// Token: 0x060032E8 RID: 13032 RVA: 0x00110824 File Offset: 0x0010EA24
		// Note: this type is marked as 'beforefieldinit'.
		static XPathNodePageInfo()
		{
			Il2CppClassPointerStore<XPathNodePageInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "MS.Internal.Xml.Cache", "XPathNodePageInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XPathNodePageInfo>.NativeClassPtr);
			XPathNodePageInfo.NativeFieldInfoPtr__pageNum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathNodePageInfo>.NativeClassPtr, "_pageNum");
			XPathNodePageInfo.NativeFieldInfoPtr__nodeCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathNodePageInfo>.NativeClassPtr, "_nodeCount");
			XPathNodePageInfo.NativeFieldInfoPtr__pageNext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathNodePageInfo>.NativeClassPtr, "_pageNext");
			XPathNodePageInfo.NativeMethodInfoPtr_get_PageNumber_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNodePageInfo>.NativeClassPtr, 100669999);
			XPathNodePageInfo.NativeMethodInfoPtr_get_NodeCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNodePageInfo>.NativeClassPtr, 100670000);
			XPathNodePageInfo.NativeMethodInfoPtr_get_NextPage_Public_get_Il2CppReferenceArray_1_XPathNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNodePageInfo>.NativeClassPtr, 100670001);
		}

		// Token: 0x060032E9 RID: 13033 RVA: 0x000021EC File Offset: 0x000003EC
		public XPathNodePageInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170010F3 RID: 4339
		// (get) Token: 0x060032EA RID: 13034 RVA: 0x001108CC File Offset: 0x0010EACC
		// (set) Token: 0x060032EB RID: 13035 RVA: 0x001108F4 File Offset: 0x0010EAF4
		public unsafe int _pageNum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodePageInfo.NativeFieldInfoPtr__pageNum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodePageInfo.NativeFieldInfoPtr__pageNum)) = value;
			}
		}

		// Token: 0x170010F4 RID: 4340
		// (get) Token: 0x060032EC RID: 13036 RVA: 0x00110918 File Offset: 0x0010EB18
		// (set) Token: 0x060032ED RID: 13037 RVA: 0x00110940 File Offset: 0x0010EB40
		public unsafe int _nodeCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodePageInfo.NativeFieldInfoPtr__nodeCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodePageInfo.NativeFieldInfoPtr__nodeCount)) = value;
			}
		}

		// Token: 0x170010F5 RID: 4341
		// (get) Token: 0x060032EE RID: 13038 RVA: 0x00110964 File Offset: 0x0010EB64
		// (set) Token: 0x060032EF RID: 13039 RVA: 0x00110998 File Offset: 0x0010EB98
		public unsafe Il2CppReferenceArray<XPathNode> _pageNext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodePageInfo.NativeFieldInfoPtr__pageNext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XPathNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodePageInfo.NativeFieldInfoPtr__pageNext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400286E RID: 10350
		private static readonly IntPtr NativeFieldInfoPtr__pageNum;

		// Token: 0x0400286F RID: 10351
		private static readonly IntPtr NativeFieldInfoPtr__nodeCount;

		// Token: 0x04002870 RID: 10352
		private static readonly IntPtr NativeFieldInfoPtr__pageNext;

		// Token: 0x04002871 RID: 10353
		private static readonly IntPtr NativeMethodInfoPtr_get_PageNumber_Public_get_Int32_0;

		// Token: 0x04002872 RID: 10354
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeCount_Public_get_Int32_0;

		// Token: 0x04002873 RID: 10355
		private static readonly IntPtr NativeMethodInfoPtr_get_NextPage_Public_get_Il2CppReferenceArray_1_XPathNode_0;
	}
}
