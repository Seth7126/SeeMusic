using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200024B RID: 587
	public class XmlSchemaSubstitutionGroupV1Compat : XmlSchemaSubstitutionGroup
	{
		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x06002C7E RID: 11390 RVA: 0x000EDEEC File Offset: 0x000EC0EC
		public unsafe XmlSchemaChoice Choice
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSubstitutionGroupV1Compat.NativeMethodInfoPtr_get_Choice_Internal_get_XmlSchemaChoice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaChoice>(intPtr3) : null;
			}
		}

		// Token: 0x06002C7F RID: 11391 RVA: 0x000EDF44 File Offset: 0x000EC144
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 547877, RefRangeEnd = 547878, XrefRangeStart = 547860, XrefRangeEnd = 547877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaSubstitutionGroupV1Compat()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaSubstitutionGroupV1Compat>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSubstitutionGroupV1Compat.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C80 RID: 11392 RVA: 0x000EDF90 File Offset: 0x000EC190
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaSubstitutionGroupV1Compat()
		{
			Il2CppClassPointerStore<XmlSchemaSubstitutionGroupV1Compat>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaSubstitutionGroupV1Compat");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaSubstitutionGroupV1Compat>.NativeClassPtr);
			XmlSchemaSubstitutionGroupV1Compat.NativeFieldInfoPtr_choice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSubstitutionGroupV1Compat>.NativeClassPtr, "choice");
			XmlSchemaSubstitutionGroupV1Compat.NativeMethodInfoPtr_get_Choice_Internal_get_XmlSchemaChoice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSubstitutionGroupV1Compat>.NativeClassPtr, 100669148);
			XmlSchemaSubstitutionGroupV1Compat.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSubstitutionGroupV1Compat>.NativeClassPtr, 100669149);
		}

		// Token: 0x06002C81 RID: 11393 RVA: 0x000EDFFC File Offset: 0x000EC1FC
		public XmlSchemaSubstitutionGroupV1Compat(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x06002C82 RID: 11394 RVA: 0x000EE008 File Offset: 0x000EC208
		// (set) Token: 0x06002C83 RID: 11395 RVA: 0x000EE03C File Offset: 0x000EC23C
		public unsafe XmlSchemaChoice choice
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSubstitutionGroupV1Compat.NativeFieldInfoPtr_choice);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaChoice>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSubstitutionGroupV1Compat.NativeFieldInfoPtr_choice), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040022A3 RID: 8867
		private static readonly IntPtr NativeFieldInfoPtr_choice;

		// Token: 0x040022A4 RID: 8868
		private static readonly IntPtr NativeMethodInfoPtr_get_Choice_Internal_get_XmlSchemaChoice_0;

		// Token: 0x040022A5 RID: 8869
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
