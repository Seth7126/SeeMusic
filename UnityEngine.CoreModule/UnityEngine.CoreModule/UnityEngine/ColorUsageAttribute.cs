using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x0200052D RID: 1325
	public sealed class ColorUsageAttribute : PropertyAttribute
	{
		// Token: 0x06001B7D RID: 7037 RVA: 0x000560CC File Offset: 0x000542CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 777143, XrefRangeEnd = 777144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ColorUsageAttribute(bool showAlpha)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ColorUsageAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref showAlpha;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorUsageAttribute.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001B7E RID: 7038 RVA: 0x0005612C File Offset: 0x0005432C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 777144, XrefRangeEnd = 777145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ColorUsageAttribute(bool showAlpha, bool hdr)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ColorUsageAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref showAlpha;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hdr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorUsageAttribute.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B7F RID: 7039 RVA: 0x0005619C File Offset: 0x0005439C
		// Note: this type is marked as 'beforefieldinit'.
		static ColorUsageAttribute()
		{
			Il2CppClassPointerStore<ColorUsageAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "ColorUsageAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ColorUsageAttribute>.NativeClassPtr);
			ColorUsageAttribute.NativeFieldInfoPtr_showAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorUsageAttribute>.NativeClassPtr, "showAlpha");
			ColorUsageAttribute.NativeFieldInfoPtr_hdr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorUsageAttribute>.NativeClassPtr, "hdr");
			ColorUsageAttribute.NativeFieldInfoPtr_minBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorUsageAttribute>.NativeClassPtr, "minBrightness");
			ColorUsageAttribute.NativeFieldInfoPtr_maxBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorUsageAttribute>.NativeClassPtr, "maxBrightness");
			ColorUsageAttribute.NativeFieldInfoPtr_minExposureValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorUsageAttribute>.NativeClassPtr, "minExposureValue");
			ColorUsageAttribute.NativeFieldInfoPtr_maxExposureValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorUsageAttribute>.NativeClassPtr, "maxExposureValue");
			ColorUsageAttribute.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorUsageAttribute>.NativeClassPtr, 100665244);
			ColorUsageAttribute.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorUsageAttribute>.NativeClassPtr, 100665245);
		}

		// Token: 0x06001B80 RID: 7040 RVA: 0x000557B8 File Offset: 0x000539B8
		public ColorUsageAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06001B81 RID: 7041 RVA: 0x0005626C File Offset: 0x0005446C
		// (set) Token: 0x06001B82 RID: 7042 RVA: 0x00056294 File Offset: 0x00054494
		public unsafe bool showAlpha
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorUsageAttribute.NativeFieldInfoPtr_showAlpha);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorUsageAttribute.NativeFieldInfoPtr_showAlpha)) = value;
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06001B83 RID: 7043 RVA: 0x000562B8 File Offset: 0x000544B8
		// (set) Token: 0x06001B84 RID: 7044 RVA: 0x000562E0 File Offset: 0x000544E0
		public unsafe bool hdr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorUsageAttribute.NativeFieldInfoPtr_hdr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorUsageAttribute.NativeFieldInfoPtr_hdr)) = value;
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06001B85 RID: 7045 RVA: 0x00056304 File Offset: 0x00054504
		// (set) Token: 0x06001B86 RID: 7046 RVA: 0x0005632C File Offset: 0x0005452C
		public unsafe float minBrightness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorUsageAttribute.NativeFieldInfoPtr_minBrightness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorUsageAttribute.NativeFieldInfoPtr_minBrightness)) = value;
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06001B87 RID: 7047 RVA: 0x00056350 File Offset: 0x00054550
		// (set) Token: 0x06001B88 RID: 7048 RVA: 0x00056378 File Offset: 0x00054578
		public unsafe float maxBrightness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorUsageAttribute.NativeFieldInfoPtr_maxBrightness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorUsageAttribute.NativeFieldInfoPtr_maxBrightness)) = value;
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06001B89 RID: 7049 RVA: 0x0005639C File Offset: 0x0005459C
		// (set) Token: 0x06001B8A RID: 7050 RVA: 0x000563C4 File Offset: 0x000545C4
		public unsafe float minExposureValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorUsageAttribute.NativeFieldInfoPtr_minExposureValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorUsageAttribute.NativeFieldInfoPtr_minExposureValue)) = value;
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06001B8B RID: 7051 RVA: 0x000563E8 File Offset: 0x000545E8
		// (set) Token: 0x06001B8C RID: 7052 RVA: 0x00056410 File Offset: 0x00054610
		public unsafe float maxExposureValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorUsageAttribute.NativeFieldInfoPtr_maxExposureValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorUsageAttribute.NativeFieldInfoPtr_maxExposureValue)) = value;
			}
		}

		// Token: 0x04001140 RID: 4416
		private static readonly IntPtr NativeFieldInfoPtr_showAlpha;

		// Token: 0x04001141 RID: 4417
		private static readonly IntPtr NativeFieldInfoPtr_hdr;

		// Token: 0x04001142 RID: 4418
		private static readonly IntPtr NativeFieldInfoPtr_minBrightness;

		// Token: 0x04001143 RID: 4419
		private static readonly IntPtr NativeFieldInfoPtr_maxBrightness;

		// Token: 0x04001144 RID: 4420
		private static readonly IntPtr NativeFieldInfoPtr_minExposureValue;

		// Token: 0x04001145 RID: 4421
		private static readonly IntPtr NativeFieldInfoPtr_maxExposureValue;

		// Token: 0x04001146 RID: 4422
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x04001147 RID: 4423
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_0;
	}
}
