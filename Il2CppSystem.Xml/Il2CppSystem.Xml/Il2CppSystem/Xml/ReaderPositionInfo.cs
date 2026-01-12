using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml
{
	// Token: 0x020000B6 RID: 182
	public class ReaderPositionInfo : PositionInfo
	{
		// Token: 0x06001161 RID: 4449 RVA: 0x000628F4 File Offset: 0x00060AF4
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReaderPositionInfo(IXmlLineInfo lineInfo)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReaderPositionInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lineInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderPositionInfo.NativeMethodInfoPtr__ctor_Public_Void_IXmlLineInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x00062958 File Offset: 0x00060B58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 506537, XrefRangeEnd = 506541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool HasLineInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ReaderPositionInfo.NativeMethodInfoPtr_HasLineInfo_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001163 RID: 4451 RVA: 0x000629B4 File Offset: 0x00060BB4
		public unsafe override int LineNumber
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 506541, XrefRangeEnd = 506545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ReaderPositionInfo.NativeMethodInfoPtr_get_LineNumber_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001164 RID: 4452 RVA: 0x00062A10 File Offset: 0x00060C10
		public unsafe override int LinePosition
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 506545, XrefRangeEnd = 506549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ReaderPositionInfo.NativeMethodInfoPtr_get_LinePosition_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x00062A6C File Offset: 0x00060C6C
		// Note: this type is marked as 'beforefieldinit'.
		static ReaderPositionInfo()
		{
			Il2CppClassPointerStore<ReaderPositionInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "ReaderPositionInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReaderPositionInfo>.NativeClassPtr);
			ReaderPositionInfo.NativeFieldInfoPtr_lineInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderPositionInfo>.NativeClassPtr, "lineInfo");
			ReaderPositionInfo.NativeMethodInfoPtr__ctor_Public_Void_IXmlLineInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderPositionInfo>.NativeClassPtr, 100665834);
			ReaderPositionInfo.NativeMethodInfoPtr_HasLineInfo_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderPositionInfo>.NativeClassPtr, 100665835);
			ReaderPositionInfo.NativeMethodInfoPtr_get_LineNumber_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderPositionInfo>.NativeClassPtr, 100665836);
			ReaderPositionInfo.NativeMethodInfoPtr_get_LinePosition_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderPositionInfo>.NativeClassPtr, 100665837);
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x00062B00 File Offset: 0x00060D00
		public ReaderPositionInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06001167 RID: 4455 RVA: 0x00062B0C File Offset: 0x00060D0C
		// (set) Token: 0x06001168 RID: 4456 RVA: 0x00062B40 File Offset: 0x00060D40
		public unsafe IXmlLineInfo lineInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderPositionInfo.NativeFieldInfoPtr_lineInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IXmlLineInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderPositionInfo.NativeFieldInfoPtr_lineInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000E9D RID: 3741
		private static readonly IntPtr NativeFieldInfoPtr_lineInfo;

		// Token: 0x04000E9E RID: 3742
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IXmlLineInfo_0;

		// Token: 0x04000E9F RID: 3743
		private static readonly IntPtr NativeMethodInfoPtr_HasLineInfo_Public_Virtual_Boolean_0;

		// Token: 0x04000EA0 RID: 3744
		private static readonly IntPtr NativeMethodInfoPtr_get_LineNumber_Public_Virtual_get_Int32_0;

		// Token: 0x04000EA1 RID: 3745
		private static readonly IntPtr NativeMethodInfoPtr_get_LinePosition_Public_Virtual_get_Int32_0;
	}
}
