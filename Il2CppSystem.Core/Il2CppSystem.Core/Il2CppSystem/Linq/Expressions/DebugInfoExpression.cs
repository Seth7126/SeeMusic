using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x020000D4 RID: 212
	public class DebugInfoExpression : Expression
	{
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000702 RID: 1794 RVA: 0x0002EA34 File Offset: 0x0002CC34
		public unsafe virtual int StartLine
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856868, XrefRangeEnd = 856871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugInfoExpression.NativeMethodInfoPtr_get_StartLine_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000703 RID: 1795 RVA: 0x0002EA90 File Offset: 0x0002CC90
		public unsafe virtual int EndLine
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856871, XrefRangeEnd = 856874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugInfoExpression.NativeMethodInfoPtr_get_EndLine_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x0002EAEC File Offset: 0x0002CCEC
		public unsafe SymbolDocumentInfo Document
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugInfoExpression.NativeMethodInfoPtr_get_Document_Public_get_SymbolDocumentInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SymbolDocumentInfo>(intPtr3) : null;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000705 RID: 1797 RVA: 0x0002EB44 File Offset: 0x0002CD44
		public unsafe virtual bool IsClear
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856874, XrefRangeEnd = 856877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugInfoExpression.NativeMethodInfoPtr_get_IsClear_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x0002EBA0 File Offset: 0x0002CDA0
		// Note: this type is marked as 'beforefieldinit'.
		static DebugInfoExpression()
		{
			Il2CppClassPointerStore<DebugInfoExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "DebugInfoExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugInfoExpression>.NativeClassPtr);
			DebugInfoExpression.NativeFieldInfoPtr_field_Private_SymbolDocumentInfo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugInfoExpression>.NativeClassPtr, "<Document>k__BackingField");
			DebugInfoExpression.NativeMethodInfoPtr_get_StartLine_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugInfoExpression>.NativeClassPtr, 100664143);
			DebugInfoExpression.NativeMethodInfoPtr_get_EndLine_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugInfoExpression>.NativeClassPtr, 100664144);
			DebugInfoExpression.NativeMethodInfoPtr_get_Document_Public_get_SymbolDocumentInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugInfoExpression>.NativeClassPtr, 100664145);
			DebugInfoExpression.NativeMethodInfoPtr_get_IsClear_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugInfoExpression>.NativeClassPtr, 100664146);
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x0001F3C4 File Offset: 0x0001D5C4
		public DebugInfoExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x0002EC34 File Offset: 0x0002CE34
		// (set) Token: 0x06000709 RID: 1801 RVA: 0x0002EC68 File Offset: 0x0002CE68
		public unsafe SymbolDocumentInfo field_Private_SymbolDocumentInfo_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugInfoExpression.NativeFieldInfoPtr_field_Private_SymbolDocumentInfo_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SymbolDocumentInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugInfoExpression.NativeFieldInfoPtr_field_Private_SymbolDocumentInfo_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004DA RID: 1242
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_SymbolDocumentInfo_0;

		// Token: 0x040004DB RID: 1243
		private static readonly IntPtr NativeMethodInfoPtr_get_StartLine_Public_Virtual_New_get_Int32_0;

		// Token: 0x040004DC RID: 1244
		private static readonly IntPtr NativeMethodInfoPtr_get_EndLine_Public_Virtual_New_get_Int32_0;

		// Token: 0x040004DD RID: 1245
		private static readonly IntPtr NativeMethodInfoPtr_get_Document_Public_get_SymbolDocumentInfo_0;

		// Token: 0x040004DE RID: 1246
		private static readonly IntPtr NativeMethodInfoPtr_get_IsClear_Public_Virtual_New_get_Boolean_0;
	}
}
