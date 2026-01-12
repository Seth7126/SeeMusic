using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x02000130 RID: 304
	public class SymbolDocumentInfo : Object
	{
		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000B5E RID: 2910 RVA: 0x00048A4C File Offset: 0x00046C4C
		public unsafe string FileName
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolDocumentInfo.NativeMethodInfoPtr_get_FileName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x00048A98 File Offset: 0x00046C98
		// Note: this type is marked as 'beforefieldinit'.
		static SymbolDocumentInfo()
		{
			Il2CppClassPointerStore<SymbolDocumentInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "SymbolDocumentInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SymbolDocumentInfo>.NativeClassPtr);
			SymbolDocumentInfo.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolDocumentInfo>.NativeClassPtr, "<FileName>k__BackingField");
			SymbolDocumentInfo.NativeFieldInfoPtr_DocumentType_Text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolDocumentInfo>.NativeClassPtr, "DocumentType_Text");
			SymbolDocumentInfo.NativeMethodInfoPtr_get_FileName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolDocumentInfo>.NativeClassPtr, 100664850);
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x00002075 File Offset: 0x00000275
		public SymbolDocumentInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000B61 RID: 2913 RVA: 0x00048B04 File Offset: 0x00046D04
		// (set) Token: 0x06000B62 RID: 2914 RVA: 0x00048B2D File Offset: 0x00046D2D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolDocumentInfo.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolDocumentInfo.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000B63 RID: 2915 RVA: 0x00048B54 File Offset: 0x00046D54
		// (set) Token: 0x06000B64 RID: 2916 RVA: 0x00048B72 File Offset: 0x00046D72
		public unsafe static Guid DocumentType_Text
		{
			get
			{
				Guid guid;
				IL2CPP.il2cpp_field_static_get_value(SymbolDocumentInfo.NativeFieldInfoPtr_DocumentType_Text, (void*)(&guid));
				return guid;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SymbolDocumentInfo.NativeFieldInfoPtr_DocumentType_Text, (void*)(&value));
			}
		}

		// Token: 0x0400087C RID: 2172
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x0400087D RID: 2173
		private static readonly IntPtr NativeFieldInfoPtr_DocumentType_Text;

		// Token: 0x0400087E RID: 2174
		private static readonly IntPtr NativeMethodInfoPtr_get_FileName_Public_get_String_0;
	}
}
