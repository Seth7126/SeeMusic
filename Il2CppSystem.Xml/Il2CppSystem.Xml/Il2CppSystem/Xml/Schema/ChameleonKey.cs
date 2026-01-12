using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000156 RID: 342
	public class ChameleonKey : Object
	{
		// Token: 0x06001B3E RID: 6974 RVA: 0x00097490 File Offset: 0x00095690
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 523264, RefRangeEnd = 523266, XrefRangeStart = 523259, XrefRangeEnd = 523264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ChameleonKey(string ns, XmlSchema originalSchema)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ChameleonKey>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(ns);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(originalSchema);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChameleonKey.NativeMethodInfoPtr__ctor_Public_Void_String_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B3F RID: 6975 RVA: 0x0009750C File Offset: 0x0009570C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 523266, XrefRangeEnd = 523267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ChameleonKey.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B40 RID: 6976 RVA: 0x00097568 File Offset: 0x00095768
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 523267, XrefRangeEnd = 523270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ChameleonKey.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001B41 RID: 6977 RVA: 0x000975DC File Offset: 0x000957DC
		// Note: this type is marked as 'beforefieldinit'.
		static ChameleonKey()
		{
			Il2CppClassPointerStore<ChameleonKey>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "ChameleonKey");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ChameleonKey>.NativeClassPtr);
			ChameleonKey.NativeFieldInfoPtr_targetNS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChameleonKey>.NativeClassPtr, "targetNS");
			ChameleonKey.NativeFieldInfoPtr_chameleonLocation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChameleonKey>.NativeClassPtr, "chameleonLocation");
			ChameleonKey.NativeFieldInfoPtr_originalSchema = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChameleonKey>.NativeClassPtr, "originalSchema");
			ChameleonKey.NativeFieldInfoPtr_hashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChameleonKey>.NativeClassPtr, "hashCode");
			ChameleonKey.NativeMethodInfoPtr__ctor_Public_Void_String_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChameleonKey>.NativeClassPtr, 100667115);
			ChameleonKey.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChameleonKey>.NativeClassPtr, 100667116);
			ChameleonKey.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChameleonKey>.NativeClassPtr, 100667117);
		}

		// Token: 0x06001B42 RID: 6978 RVA: 0x000021EC File Offset: 0x000003EC
		public ChameleonKey(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06001B43 RID: 6979 RVA: 0x00097698 File Offset: 0x00095898
		// (set) Token: 0x06001B44 RID: 6980 RVA: 0x000976C1 File Offset: 0x000958C1
		public unsafe string targetNS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChameleonKey.NativeFieldInfoPtr_targetNS);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChameleonKey.NativeFieldInfoPtr_targetNS), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06001B45 RID: 6981 RVA: 0x000976E8 File Offset: 0x000958E8
		// (set) Token: 0x06001B46 RID: 6982 RVA: 0x0009771C File Offset: 0x0009591C
		public unsafe Uri chameleonLocation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChameleonKey.NativeFieldInfoPtr_chameleonLocation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChameleonKey.NativeFieldInfoPtr_chameleonLocation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06001B47 RID: 6983 RVA: 0x00097744 File Offset: 0x00095944
		// (set) Token: 0x06001B48 RID: 6984 RVA: 0x00097778 File Offset: 0x00095978
		public unsafe XmlSchema originalSchema
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChameleonKey.NativeFieldInfoPtr_originalSchema);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChameleonKey.NativeFieldInfoPtr_originalSchema), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06001B49 RID: 6985 RVA: 0x000977A0 File Offset: 0x000959A0
		// (set) Token: 0x06001B4A RID: 6986 RVA: 0x000977C8 File Offset: 0x000959C8
		public unsafe int hashCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChameleonKey.NativeFieldInfoPtr_hashCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChameleonKey.NativeFieldInfoPtr_hashCode)) = value;
			}
		}

		// Token: 0x0400160D RID: 5645
		private static readonly IntPtr NativeFieldInfoPtr_targetNS;

		// Token: 0x0400160E RID: 5646
		private static readonly IntPtr NativeFieldInfoPtr_chameleonLocation;

		// Token: 0x0400160F RID: 5647
		private static readonly IntPtr NativeFieldInfoPtr_originalSchema;

		// Token: 0x04001610 RID: 5648
		private static readonly IntPtr NativeFieldInfoPtr_hashCode;

		// Token: 0x04001611 RID: 5649
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_XmlSchema_0;

		// Token: 0x04001612 RID: 5650
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001613 RID: 5651
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;
	}
}
