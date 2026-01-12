using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x020001D3 RID: 467
	public class RedefineEntry : Object
	{
		// Token: 0x060021D1 RID: 8657 RVA: 0x000B8B4C File Offset: 0x000B6D4C
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RedefineEntry(XmlSchemaRedefine external, XmlSchema schema)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RedefineEntry>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(external);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schema);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RedefineEntry.NativeMethodInfoPtr__ctor_Public_Void_XmlSchemaRedefine_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060021D2 RID: 8658 RVA: 0x000B8BC8 File Offset: 0x000B6DC8
		// Note: this type is marked as 'beforefieldinit'.
		static RedefineEntry()
		{
			Il2CppClassPointerStore<RedefineEntry>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "RedefineEntry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RedefineEntry>.NativeClassPtr);
			RedefineEntry.NativeFieldInfoPtr_redefine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RedefineEntry>.NativeClassPtr, "redefine");
			RedefineEntry.NativeFieldInfoPtr_schemaToUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RedefineEntry>.NativeClassPtr, "schemaToUpdate");
			RedefineEntry.NativeMethodInfoPtr__ctor_Public_Void_XmlSchemaRedefine_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RedefineEntry>.NativeClassPtr, 100667894);
		}

		// Token: 0x060021D3 RID: 8659 RVA: 0x000021EC File Offset: 0x000003EC
		public RedefineEntry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x060021D4 RID: 8660 RVA: 0x000B8C34 File Offset: 0x000B6E34
		// (set) Token: 0x060021D5 RID: 8661 RVA: 0x000B8C68 File Offset: 0x000B6E68
		public unsafe XmlSchemaRedefine redefine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RedefineEntry.NativeFieldInfoPtr_redefine);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaRedefine>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RedefineEntry.NativeFieldInfoPtr_redefine), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x060021D6 RID: 8662 RVA: 0x000B8C90 File Offset: 0x000B6E90
		// (set) Token: 0x060021D7 RID: 8663 RVA: 0x000B8CC4 File Offset: 0x000B6EC4
		public unsafe XmlSchema schemaToUpdate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RedefineEntry.NativeFieldInfoPtr_schemaToUpdate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RedefineEntry.NativeFieldInfoPtr_schemaToUpdate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001A77 RID: 6775
		private static readonly IntPtr NativeFieldInfoPtr_redefine;

		// Token: 0x04001A78 RID: 6776
		private static readonly IntPtr NativeFieldInfoPtr_schemaToUpdate;

		// Token: 0x04001A79 RID: 6777
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlSchemaRedefine_XmlSchema_0;
	}
}
