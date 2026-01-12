using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace NatML.Features
{
	// Token: 0x02000037 RID: 55
	public sealed class MLStringFeature : MLFeature
	{
		// Token: 0x060002A1 RID: 673 RVA: 0x0000EDD8 File Offset: 0x0000CFD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122246, XrefRangeEnd = 1122254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLStringFeature(string text)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLStringFeature>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLStringFeature.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000EE3C File Offset: 0x0000D03C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122254, XrefRangeEnd = 1122271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLStringFeature(MLCloudFeature feature)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLStringFeature>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(feature));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLStringFeature.NativeMethodInfoPtr__ctor_Public_Void_MLCloudFeature_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000EEA4 File Offset: 0x0000D0A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122271, XrefRangeEnd = 1122281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLCloudFeature NatML_Features_IMLCloudFeature_Create(MLFeatureType _)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLStringFeature.NativeMethodInfoPtr_NatML_Features_IMLCloudFeature_Create_Private_Virtual_Final_New_MLCloudFeature_MLFeatureType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new MLCloudFeature(intPtr);
			}
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000EF08 File Offset: 0x0000D108
		[CallerCount(42)]
		[CachedScanResults(RefRangeStart = 524847, RefRangeEnd = 524889, XrefRangeStart = 524847, XrefRangeEnd = 524889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator string(MLStringFeature feature)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(feature);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLStringFeature.NativeMethodInfoPtr_op_Implicit_Public_Static_String_MLStringFeature_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000EF5C File Offset: 0x0000D15C
		// Note: this type is marked as 'beforefieldinit'.
		static MLStringFeature()
		{
			Il2CppClassPointerStore<MLStringFeature>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.Features", "MLStringFeature");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLStringFeature>.NativeClassPtr);
			MLStringFeature.NativeFieldInfoPtr_text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLStringFeature>.NativeClassPtr, "text");
			MLStringFeature.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLStringFeature>.NativeClassPtr, 100663588);
			MLStringFeature.NativeMethodInfoPtr__ctor_Public_Void_MLCloudFeature_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLStringFeature>.NativeClassPtr, 100663589);
			MLStringFeature.NativeMethodInfoPtr_NatML_Features_IMLCloudFeature_Create_Private_Virtual_Final_New_MLCloudFeature_MLFeatureType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLStringFeature>.NativeClassPtr, 100663590);
			MLStringFeature.NativeMethodInfoPtr_op_Implicit_Public_Static_String_MLStringFeature_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLStringFeature>.NativeClassPtr, 100663591);
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000BB9B File Offset: 0x00009D9B
		public MLStringFeature(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x0000EFF0 File Offset: 0x0000D1F0
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x0000F019 File Offset: 0x0000D219
		public unsafe string text
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLStringFeature.NativeFieldInfoPtr_text);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLStringFeature.NativeFieldInfoPtr_text), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040001AD RID: 429
		private static readonly IntPtr NativeFieldInfoPtr_text;

		// Token: 0x040001AE RID: 430
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040001AF RID: 431
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MLCloudFeature_0;

		// Token: 0x040001B0 RID: 432
		private static readonly IntPtr NativeMethodInfoPtr_NatML_Features_IMLCloudFeature_Create_Private_Virtual_Final_New_MLCloudFeature_MLFeatureType_0;

		// Token: 0x040001B1 RID: 433
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_String_MLStringFeature_0;
	}
}
