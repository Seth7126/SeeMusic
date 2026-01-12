using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000110 RID: 272
	public class SurfaceDataAttributes : Attribute
	{
		// Token: 0x06000CE6 RID: 3302 RVA: 0x0003D244 File Offset: 0x0003B444
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932153, XrefRangeEnd = 932165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SurfaceDataAttributes(string displayName = "", bool isDirection = false, bool sRGBDisplay = false, FieldPrecision precision = FieldPrecision.Default, bool checkIsNormalized = false, string preprocessor = "")
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SurfaceDataAttributes>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(displayName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDirection;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sRGBDisplay;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref precision;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkIsNormalized;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(preprocessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SurfaceDataAttributes.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_Boolean_FieldPrecision_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x0003D30C File Offset: 0x0003B50C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932165, XrefRangeEnd = 932168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SurfaceDataAttributes(Il2CppStringArray displayNames, bool isDirection = false, bool sRGBDisplay = false, FieldPrecision precision = FieldPrecision.Default, bool checkIsNormalized = false, string preprocessor = "")
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SurfaceDataAttributes>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(displayNames);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDirection;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sRGBDisplay;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref precision;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkIsNormalized;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(preprocessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SurfaceDataAttributes.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_Boolean_Boolean_FieldPrecision_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x0003D3D4 File Offset: 0x0003B5D4
		// Note: this type is marked as 'beforefieldinit'.
		static SurfaceDataAttributes()
		{
			Il2CppClassPointerStore<SurfaceDataAttributes>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "SurfaceDataAttributes");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SurfaceDataAttributes>.NativeClassPtr);
			SurfaceDataAttributes.NativeFieldInfoPtr_displayNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SurfaceDataAttributes>.NativeClassPtr, "displayNames");
			SurfaceDataAttributes.NativeFieldInfoPtr_isDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SurfaceDataAttributes>.NativeClassPtr, "isDirection");
			SurfaceDataAttributes.NativeFieldInfoPtr_sRGBDisplay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SurfaceDataAttributes>.NativeClassPtr, "sRGBDisplay");
			SurfaceDataAttributes.NativeFieldInfoPtr_precision = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SurfaceDataAttributes>.NativeClassPtr, "precision");
			SurfaceDataAttributes.NativeFieldInfoPtr_checkIsNormalized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SurfaceDataAttributes>.NativeClassPtr, "checkIsNormalized");
			SurfaceDataAttributes.NativeFieldInfoPtr_preprocessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SurfaceDataAttributes>.NativeClassPtr, "preprocessor");
			SurfaceDataAttributes.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_Boolean_FieldPrecision_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SurfaceDataAttributes>.NativeClassPtr, 100664597);
			SurfaceDataAttributes.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_Boolean_Boolean_FieldPrecision_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SurfaceDataAttributes>.NativeClassPtr, 100664598);
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x000020D4 File Offset: 0x000002D4
		public SurfaceDataAttributes(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000CEA RID: 3306 RVA: 0x0003D4A4 File Offset: 0x0003B6A4
		// (set) Token: 0x06000CEB RID: 3307 RVA: 0x0003D4D8 File Offset: 0x0003B6D8
		public unsafe Il2CppStringArray displayNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SurfaceDataAttributes.NativeFieldInfoPtr_displayNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SurfaceDataAttributes.NativeFieldInfoPtr_displayNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000CEC RID: 3308 RVA: 0x0003D500 File Offset: 0x0003B700
		// (set) Token: 0x06000CED RID: 3309 RVA: 0x0003D528 File Offset: 0x0003B728
		public unsafe bool isDirection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SurfaceDataAttributes.NativeFieldInfoPtr_isDirection);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SurfaceDataAttributes.NativeFieldInfoPtr_isDirection)) = value;
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000CEE RID: 3310 RVA: 0x0003D54C File Offset: 0x0003B74C
		// (set) Token: 0x06000CEF RID: 3311 RVA: 0x0003D574 File Offset: 0x0003B774
		public unsafe bool sRGBDisplay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SurfaceDataAttributes.NativeFieldInfoPtr_sRGBDisplay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SurfaceDataAttributes.NativeFieldInfoPtr_sRGBDisplay)) = value;
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x0003D598 File Offset: 0x0003B798
		// (set) Token: 0x06000CF1 RID: 3313 RVA: 0x0003D5C0 File Offset: 0x0003B7C0
		public unsafe FieldPrecision precision
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SurfaceDataAttributes.NativeFieldInfoPtr_precision);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SurfaceDataAttributes.NativeFieldInfoPtr_precision)) = value;
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x0003D5E4 File Offset: 0x0003B7E4
		// (set) Token: 0x06000CF3 RID: 3315 RVA: 0x0003D60C File Offset: 0x0003B80C
		public unsafe bool checkIsNormalized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SurfaceDataAttributes.NativeFieldInfoPtr_checkIsNormalized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SurfaceDataAttributes.NativeFieldInfoPtr_checkIsNormalized)) = value;
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000CF4 RID: 3316 RVA: 0x0003D630 File Offset: 0x0003B830
		// (set) Token: 0x06000CF5 RID: 3317 RVA: 0x0003D659 File Offset: 0x0003B859
		public unsafe string preprocessor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SurfaceDataAttributes.NativeFieldInfoPtr_preprocessor);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SurfaceDataAttributes.NativeFieldInfoPtr_preprocessor), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000960 RID: 2400
		private static readonly IntPtr NativeFieldInfoPtr_displayNames;

		// Token: 0x04000961 RID: 2401
		private static readonly IntPtr NativeFieldInfoPtr_isDirection;

		// Token: 0x04000962 RID: 2402
		private static readonly IntPtr NativeFieldInfoPtr_sRGBDisplay;

		// Token: 0x04000963 RID: 2403
		private static readonly IntPtr NativeFieldInfoPtr_precision;

		// Token: 0x04000964 RID: 2404
		private static readonly IntPtr NativeFieldInfoPtr_checkIsNormalized;

		// Token: 0x04000965 RID: 2405
		private static readonly IntPtr NativeFieldInfoPtr_preprocessor;

		// Token: 0x04000966 RID: 2406
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_Boolean_FieldPrecision_Boolean_String_0;

		// Token: 0x04000967 RID: 2407
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_Boolean_Boolean_FieldPrecision_Boolean_String_0;
	}
}
