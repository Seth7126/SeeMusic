using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000208 RID: 520
	public sealed class XmlSchemaCompilationSettings : Object
	{
		// Token: 0x060028CC RID: 10444 RVA: 0x000DB590 File Offset: 0x000D9790
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 520118, RefRangeEnd = 520121, XrefRangeStart = 520118, XrefRangeEnd = 520121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaCompilationSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaCompilationSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaCompilationSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x060028CD RID: 10445 RVA: 0x000DB5DC File Offset: 0x000D97DC
		public unsafe bool EnableUpaCheck
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaCompilationSettings.NativeMethodInfoPtr_get_EnableUpaCheck_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060028CE RID: 10446 RVA: 0x000DB62C File Offset: 0x000D982C
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaCompilationSettings()
		{
			Il2CppClassPointerStore<XmlSchemaCompilationSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaCompilationSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaCompilationSettings>.NativeClassPtr);
			XmlSchemaCompilationSettings.NativeFieldInfoPtr_enableUpaCheck = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaCompilationSettings>.NativeClassPtr, "enableUpaCheck");
			XmlSchemaCompilationSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaCompilationSettings>.NativeClassPtr, 100668656);
			XmlSchemaCompilationSettings.NativeMethodInfoPtr_get_EnableUpaCheck_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaCompilationSettings>.NativeClassPtr, 100668657);
		}

		// Token: 0x060028CF RID: 10447 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlSchemaCompilationSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x060028D0 RID: 10448 RVA: 0x000DB698 File Offset: 0x000D9898
		// (set) Token: 0x060028D1 RID: 10449 RVA: 0x000DB6C0 File Offset: 0x000D98C0
		public unsafe bool enableUpaCheck
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaCompilationSettings.NativeFieldInfoPtr_enableUpaCheck);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaCompilationSettings.NativeFieldInfoPtr_enableUpaCheck)) = value;
			}
		}

		// Token: 0x04001FE5 RID: 8165
		private static readonly IntPtr NativeFieldInfoPtr_enableUpaCheck;

		// Token: 0x04001FE6 RID: 8166
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001FE7 RID: 8167
		private static readonly IntPtr NativeMethodInfoPtr_get_EnableUpaCheck_Public_get_Boolean_0;
	}
}
