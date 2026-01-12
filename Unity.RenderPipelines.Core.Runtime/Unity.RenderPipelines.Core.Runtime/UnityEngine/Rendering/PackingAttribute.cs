using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000112 RID: 274
	public class PackingAttribute : Attribute
	{
		// Token: 0x06000CFD RID: 3325 RVA: 0x0003D80C File Offset: 0x0003BA0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932168, XrefRangeEnd = 932177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PackingAttribute(Il2CppStringArray displayNames, FieldPacking packingScheme = FieldPacking.NoPacking, int bitSize = 32, int offsetInSource = 0, float minValue = 0f, float maxValue = 1f, bool isDirection = false, bool sRGBDisplay = false, bool checkIsNormalized = false, string preprocessor = "")
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PackingAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(displayNames);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref packingScheme;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitSize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offsetInSource;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minValue;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxValue;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDirection;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sRGBDisplay;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkIsNormalized;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(preprocessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PackingAttribute.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_FieldPacking_Int32_Int32_Single_Single_Boolean_Boolean_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x0003D920 File Offset: 0x0003BB20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932177, XrefRangeEnd = 932193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PackingAttribute(string displayName = "", FieldPacking packingScheme = FieldPacking.NoPacking, int bitSize = 0, int offsetInSource = 0, float minValue = 0f, float maxValue = 1f, bool isDirection = false, bool sRGBDisplay = false, bool checkIsNormalized = false, string preprocessor = "")
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PackingAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(displayName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref packingScheme;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitSize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offsetInSource;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minValue;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxValue;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDirection;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sRGBDisplay;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkIsNormalized;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(preprocessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PackingAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_FieldPacking_Int32_Int32_Single_Single_Boolean_Boolean_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x0003DA34 File Offset: 0x0003BC34
		// Note: this type is marked as 'beforefieldinit'.
		static PackingAttribute()
		{
			Il2CppClassPointerStore<PackingAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "PackingAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PackingAttribute>.NativeClassPtr);
			PackingAttribute.NativeFieldInfoPtr_displayNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PackingAttribute>.NativeClassPtr, "displayNames");
			PackingAttribute.NativeFieldInfoPtr_range = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PackingAttribute>.NativeClassPtr, "range");
			PackingAttribute.NativeFieldInfoPtr_packingScheme = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PackingAttribute>.NativeClassPtr, "packingScheme");
			PackingAttribute.NativeFieldInfoPtr_offsetInSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PackingAttribute>.NativeClassPtr, "offsetInSource");
			PackingAttribute.NativeFieldInfoPtr_sizeInBits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PackingAttribute>.NativeClassPtr, "sizeInBits");
			PackingAttribute.NativeFieldInfoPtr_isDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PackingAttribute>.NativeClassPtr, "isDirection");
			PackingAttribute.NativeFieldInfoPtr_sRGBDisplay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PackingAttribute>.NativeClassPtr, "sRGBDisplay");
			PackingAttribute.NativeFieldInfoPtr_checkIsNormalized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PackingAttribute>.NativeClassPtr, "checkIsNormalized");
			PackingAttribute.NativeFieldInfoPtr_preprocessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PackingAttribute>.NativeClassPtr, "preprocessor");
			PackingAttribute.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_FieldPacking_Int32_Int32_Single_Single_Boolean_Boolean_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PackingAttribute>.NativeClassPtr, 100664600);
			PackingAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_FieldPacking_Int32_Int32_Single_Single_Boolean_Boolean_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PackingAttribute>.NativeClassPtr, 100664601);
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x000020D4 File Offset: 0x000002D4
		public PackingAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000D01 RID: 3329 RVA: 0x0003DB40 File Offset: 0x0003BD40
		// (set) Token: 0x06000D02 RID: 3330 RVA: 0x0003DB74 File Offset: 0x0003BD74
		public unsafe Il2CppStringArray displayNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackingAttribute.NativeFieldInfoPtr_displayNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackingAttribute.NativeFieldInfoPtr_displayNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000D03 RID: 3331 RVA: 0x0003DB9C File Offset: 0x0003BD9C
		// (set) Token: 0x06000D04 RID: 3332 RVA: 0x0003DBD0 File Offset: 0x0003BDD0
		public unsafe Il2CppStructArray<float> range
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackingAttribute.NativeFieldInfoPtr_range);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackingAttribute.NativeFieldInfoPtr_range), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000D05 RID: 3333 RVA: 0x0003DBF8 File Offset: 0x0003BDF8
		// (set) Token: 0x06000D06 RID: 3334 RVA: 0x0003DC20 File Offset: 0x0003BE20
		public unsafe FieldPacking packingScheme
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackingAttribute.NativeFieldInfoPtr_packingScheme);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackingAttribute.NativeFieldInfoPtr_packingScheme)) = value;
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000D07 RID: 3335 RVA: 0x0003DC44 File Offset: 0x0003BE44
		// (set) Token: 0x06000D08 RID: 3336 RVA: 0x0003DC6C File Offset: 0x0003BE6C
		public unsafe int offsetInSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackingAttribute.NativeFieldInfoPtr_offsetInSource);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackingAttribute.NativeFieldInfoPtr_offsetInSource)) = value;
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000D09 RID: 3337 RVA: 0x0003DC90 File Offset: 0x0003BE90
		// (set) Token: 0x06000D0A RID: 3338 RVA: 0x0003DCB8 File Offset: 0x0003BEB8
		public unsafe int sizeInBits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackingAttribute.NativeFieldInfoPtr_sizeInBits);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackingAttribute.NativeFieldInfoPtr_sizeInBits)) = value;
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000D0B RID: 3339 RVA: 0x0003DCDC File Offset: 0x0003BEDC
		// (set) Token: 0x06000D0C RID: 3340 RVA: 0x0003DD04 File Offset: 0x0003BF04
		public unsafe bool isDirection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackingAttribute.NativeFieldInfoPtr_isDirection);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackingAttribute.NativeFieldInfoPtr_isDirection)) = value;
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000D0D RID: 3341 RVA: 0x0003DD28 File Offset: 0x0003BF28
		// (set) Token: 0x06000D0E RID: 3342 RVA: 0x0003DD50 File Offset: 0x0003BF50
		public unsafe bool sRGBDisplay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackingAttribute.NativeFieldInfoPtr_sRGBDisplay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackingAttribute.NativeFieldInfoPtr_sRGBDisplay)) = value;
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000D0F RID: 3343 RVA: 0x0003DD74 File Offset: 0x0003BF74
		// (set) Token: 0x06000D10 RID: 3344 RVA: 0x0003DD9C File Offset: 0x0003BF9C
		public unsafe bool checkIsNormalized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackingAttribute.NativeFieldInfoPtr_checkIsNormalized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackingAttribute.NativeFieldInfoPtr_checkIsNormalized)) = value;
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000D11 RID: 3345 RVA: 0x0003DDC0 File Offset: 0x0003BFC0
		// (set) Token: 0x06000D12 RID: 3346 RVA: 0x0003DDE9 File Offset: 0x0003BFE9
		public unsafe string preprocessor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackingAttribute.NativeFieldInfoPtr_preprocessor);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackingAttribute.NativeFieldInfoPtr_preprocessor), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400096B RID: 2411
		private static readonly IntPtr NativeFieldInfoPtr_displayNames;

		// Token: 0x0400096C RID: 2412
		private static readonly IntPtr NativeFieldInfoPtr_range;

		// Token: 0x0400096D RID: 2413
		private static readonly IntPtr NativeFieldInfoPtr_packingScheme;

		// Token: 0x0400096E RID: 2414
		private static readonly IntPtr NativeFieldInfoPtr_offsetInSource;

		// Token: 0x0400096F RID: 2415
		private static readonly IntPtr NativeFieldInfoPtr_sizeInBits;

		// Token: 0x04000970 RID: 2416
		private static readonly IntPtr NativeFieldInfoPtr_isDirection;

		// Token: 0x04000971 RID: 2417
		private static readonly IntPtr NativeFieldInfoPtr_sRGBDisplay;

		// Token: 0x04000972 RID: 2418
		private static readonly IntPtr NativeFieldInfoPtr_checkIsNormalized;

		// Token: 0x04000973 RID: 2419
		private static readonly IntPtr NativeFieldInfoPtr_preprocessor;

		// Token: 0x04000974 RID: 2420
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_FieldPacking_Int32_Int32_Single_Single_Boolean_Boolean_Boolean_String_0;

		// Token: 0x04000975 RID: 2421
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_FieldPacking_Int32_Int32_Single_Single_Boolean_Boolean_Boolean_String_0;
	}
}
