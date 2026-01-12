using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000078 RID: 120
	public sealed class PredefinedPropertyInfo : Object
	{
		// Token: 0x06000578 RID: 1400 RVA: 0x00023548 File Offset: 0x00021748
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 694237, RefRangeEnd = 694245, XrefRangeStart = 694237, XrefRangeEnd = 694245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PredefinedPropertyInfo(EnumPrivateSealedvaPP3vPPUnique property, PredefinedName name, EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique getter)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredefinedPropertyInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref property;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref name;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref getter;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedPropertyInfo.NativeMethodInfoPtr__ctor_Public_Void_EnumPrivateSealedvaPP3vPPUnique_PredefinedName_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x000235CC File Offset: 0x000217CC
		// Note: this type is marked as 'beforefieldinit'.
		static PredefinedPropertyInfo()
		{
			Il2CppClassPointerStore<PredefinedPropertyInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "PredefinedPropertyInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredefinedPropertyInfo>.NativeClassPtr);
			PredefinedPropertyInfo.NativeFieldInfoPtr_property = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredefinedPropertyInfo>.NativeClassPtr, "property");
			PredefinedPropertyInfo.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredefinedPropertyInfo>.NativeClassPtr, "name");
			PredefinedPropertyInfo.NativeFieldInfoPtr_getter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredefinedPropertyInfo>.NativeClassPtr, "getter");
			PredefinedPropertyInfo.NativeMethodInfoPtr__ctor_Public_Void_EnumPrivateSealedvaPP3vPPUnique_PredefinedName_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedPropertyInfo>.NativeClassPtr, 100664075);
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x000020F4 File Offset: 0x000002F4
		public PredefinedPropertyInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x0002364C File Offset: 0x0002184C
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x00023674 File Offset: 0x00021874
		public unsafe EnumPrivateSealedvaPP3vPPUnique property
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedPropertyInfo.NativeFieldInfoPtr_property);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedPropertyInfo.NativeFieldInfoPtr_property)) = value;
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x00023698 File Offset: 0x00021898
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x000236C0 File Offset: 0x000218C0
		public unsafe PredefinedName name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedPropertyInfo.NativeFieldInfoPtr_name);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedPropertyInfo.NativeFieldInfoPtr_name)) = value;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x000236E4 File Offset: 0x000218E4
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x0002370C File Offset: 0x0002190C
		public unsafe EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique getter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedPropertyInfo.NativeFieldInfoPtr_getter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedPropertyInfo.NativeFieldInfoPtr_getter)) = value;
			}
		}

		// Token: 0x040006F8 RID: 1784
		private static readonly IntPtr NativeFieldInfoPtr_property;

		// Token: 0x040006F9 RID: 1785
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x040006FA RID: 1786
		private static readonly IntPtr NativeFieldInfoPtr_getter;

		// Token: 0x040006FB RID: 1787
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_EnumPrivateSealedvaPP3vPPUnique_PredefinedName_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0;
	}
}
