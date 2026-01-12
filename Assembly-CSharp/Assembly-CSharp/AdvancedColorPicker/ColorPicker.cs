using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.Events;

namespace AdvancedColorPicker
{
	// Token: 0x02000050 RID: 80
	public class ColorPicker : MonoBehaviour
	{
		// Token: 0x06000EED RID: 3821 RVA: 0x00058DA8 File Offset: 0x00056FA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 49417, RefRangeEnd = 49419, XrefRangeStart = 49411, XrefRangeEnd = 49417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_PDM_0(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x00058DFC File Offset: 0x00056FFC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 49423, RefRangeEnd = 49431, XrefRangeStart = 49419, XrefRangeEnd = 49423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000F35 RID: 3893 RVA: 0x0005A6F0 File Offset: 0x000588F0
		// (set) Token: 0x06000EEF RID: 3823 RVA: 0x00058E40 File Offset: 0x00057040
		public unsafe RGBColor prop_RGBColor_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_get_rgb_Public_get_RGBColor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 49431, XrefRangeEnd = 49433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_set_rgb_Public_set_Void_RGBColor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x00058E94 File Offset: 0x00057094
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 49433, RefRangeEnd = 49435, XrefRangeStart = 49433, XrefRangeEnd = 49433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x00058EE4 File Offset: 0x000570E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 49435, XrefRangeEnd = 49437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_HSLColor_PDM_0(HSLColor param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_HSLColor_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x00058F38 File Offset: 0x00057138
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 49440, RefRangeEnd = 49462, XrefRangeStart = 49437, XrefRangeEnd = 49440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x00058F7C File Offset: 0x0005717C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 49462, XrefRangeEnd = 49464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_HSLColor_0(HSLColor param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_HSLColor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x00058FD0 File Offset: 0x000571D0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 49465, RefRangeEnd = 49468, XrefRangeStart = 49464, XrefRangeEnd = 49465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_0(EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x00059034 File Offset: 0x00057234
		[CallerCount(0)]
		public unsafe HSVColor Method_Public_HSVColor_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_HSVColor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x00059084 File Offset: 0x00057284
		[CallerCount(0)]
		public unsafe HSLColor Method_Public_HSLColor_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_HSLColor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x000590D4 File Offset: 0x000572D4
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 49469, RefRangeEnd = 49492, XrefRangeStart = 49468, XrefRangeEnd = 49469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_PDM_0(EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique param_1, float param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x0005913C File Offset: 0x0005733C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 49492, XrefRangeEnd = 49493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Byte_PDM_0(byte param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_Byte_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x00059190 File Offset: 0x00057390
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 49499, RefRangeEnd = 49501, XrefRangeStart = 49493, XrefRangeEnd = 49499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_0(EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x000591F4 File Offset: 0x000573F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_HSLColor_PDM_1(HSLColor param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_HSLColor_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x00059248 File Offset: 0x00057448
		[CallerCount(0)]
		public unsafe HSVColor Method_Public_HSVColor_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_HSVColor_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x00059298 File Offset: 0x00057498
		[CallerCount(0)]
		public unsafe HSVColor Method_Public_HSVColor_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_HSVColor_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x000592E8 File Offset: 0x000574E8
		[CallerCount(0)]
		public unsafe HSVColor Method_Public_HSVColor_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_HSVColor_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x00059338 File Offset: 0x00057538
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 49501, XrefRangeEnd = 49507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_1(EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x0005939C File Offset: 0x0005759C
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 49469, RefRangeEnd = 49492, XrefRangeStart = 49469, XrefRangeEnd = 49492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_PDM_1(EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique param_1, float param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000F03 RID: 3843 RVA: 0x000594FC File Offset: 0x000576FC
		// (set) Token: 0x06000F00 RID: 3840 RVA: 0x00059404 File Offset: 0x00057604
		public unsafe byte prop_Byte_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_get_Alpha_Public_get_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 49507, XrefRangeEnd = 49508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_set_Alpha_Public_set_Void_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x00059458 File Offset: 0x00057658
		[CallerCount(0)]
		public unsafe HSVColor Method_Public_HSVColor_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_HSVColor_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000F1D RID: 3869 RVA: 0x00059E84 File Offset: 0x00058084
		// (set) Token: 0x06000F02 RID: 3842 RVA: 0x000594A8 File Offset: 0x000576A8
		public unsafe HSLColor prop_HSLColor_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_get_hsl_Public_get_HSLColor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_set_hsl_Public_set_Void_HSLColor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x0005954C File Offset: 0x0005774C
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 49527, RefRangeEnd = 49582, XrefRangeStart = 49508, XrefRangeEnd = 49527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetValueNormalized(EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique param_1, float param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_SetValueNormalized_Public_Void_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x000595B4 File Offset: 0x000577B4
		[CallerCount(0)]
		public unsafe HSVColor Method_Public_HSVColor_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_HSVColor_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x00059604 File Offset: 0x00057804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 49582, XrefRangeEnd = 49583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Byte_PDM_1(byte param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_Byte_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x00059658 File Offset: 0x00057858
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 49589, RefRangeEnd = 49605, XrefRangeStart = 49583, XrefRangeEnd = 49589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Color_PDM_0(Color param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_Color_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x000596AC File Offset: 0x000578AC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 49606, RefRangeEnd = 49614, XrefRangeStart = 49605, XrefRangeEnd = 49606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetValueNormalized(EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_GetValueNormalized_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x00059710 File Offset: 0x00057910
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 49615, RefRangeEnd = 49616, XrefRangeStart = 49614, XrefRangeEnd = 49615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_1(EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x00059774 File Offset: 0x00057974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_RGBColor_0(RGBColor param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_RGBColor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x000597C8 File Offset: 0x000579C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 49616, XrefRangeEnd = 49622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_2(EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x0005982C File Offset: 0x00057A2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 49622, XrefRangeEnd = 49625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x00059870 File Offset: 0x00057A70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Byte_PDM_2(byte param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_Byte_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x000598C4 File Offset: 0x00057AC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 49628, RefRangeEnd = 49629, XrefRangeStart = 49625, XrefRangeEnd = 49628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color32 GetValue(EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique param_0, float param_1, EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique param_2, float param_3, EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique param_4, float param_5, byte param_6)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_GetValue_Public_Static_Color32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000F2F RID: 3887 RVA: 0x0005A4E8 File Offset: 0x000586E8
		// (set) Token: 0x06000F0F RID: 3855 RVA: 0x0005998C File Offset: 0x00057B8C
		public unsafe HSVColor prop_HSVColor_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_get_hsv_Public_get_HSVColor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 49633, RefRangeEnd = 49638, XrefRangeStart = 49629, XrefRangeEnd = 49633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_set_hsv_Public_set_Void_HSVColor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x000599E0 File Offset: 0x00057BE0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 49639, RefRangeEnd = 49641, XrefRangeStart = 49638, XrefRangeEnd = 49639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_2(EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000F11 RID: 3857 RVA: 0x00059A44 File Offset: 0x00057C44
		// (set) Token: 0x06000F4B RID: 3915 RVA: 0x0005AE34 File Offset: 0x00059034
		public unsafe float prop_Single_0
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 49641, RefRangeEnd = 49650, XrefRangeStart = 49641, XrefRangeEnd = 49641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_get_AlphaNormalized_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 50326, RefRangeEnd = 50329, XrefRangeStart = 50320, XrefRangeEnd = 50326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_set_AlphaNormalized_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000F12 RID: 3858 RVA: 0x00059A94 File Offset: 0x00057C94
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 49650, RefRangeEnd = 49660, XrefRangeStart = 49650, XrefRangeEnd = 49650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F13 RID: 3859 RVA: 0x00059AE4 File Offset: 0x00057CE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 49662, RefRangeEnd = 49663, XrefRangeStart = 49660, XrefRangeEnd = 49662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color32 Method_Public_Static_Color32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_Byte_PDM_0(EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique param_0, float param_1, EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique param_2, float param_3, EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique param_4, float param_5, byte param_6)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Static_Color32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_Byte_PDM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F14 RID: 3860 RVA: 0x00059BAC File Offset: 0x00057DAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 49663, XrefRangeEnd = 49665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_RGBColor_PDM_0(RGBColor param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_RGBColor_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x00059C00 File Offset: 0x00057E00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 49665, XrefRangeEnd = 49668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x00059C44 File Offset: 0x00057E44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 49668, XrefRangeEnd = 49670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_HSLColor_PDM_2(HSLColor param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_HSLColor_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x00059C98 File Offset: 0x00057E98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 49670, XrefRangeEnd = 49672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_HSVColor_PDM_0(HSVColor param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_HSVColor_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x00059CEC File Offset: 0x00057EEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 49672, XrefRangeEnd = 49674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_RGBColor_PDM_1(RGBColor param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_RGBColor_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F19 RID: 3865 RVA: 0x00059D40 File Offset: 0x00057F40
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 49680, RefRangeEnd = 49691, XrefRangeStart = 49674, XrefRangeEnd = 49680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Color_PDM_1(Color param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_Color_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F1A RID: 3866 RVA: 0x00059D94 File Offset: 0x00057F94
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 49724, RefRangeEnd = 49742, XrefRangeStart = 49691, XrefRangeEnd = 49724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_Single_PDM_0(EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique param_1, float param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F1B RID: 3867 RVA: 0x00059DFC File Offset: 0x00057FFC
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 49745, RefRangeEnd = 49757, XrefRangeStart = 49742, XrefRangeEnd = 49745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Private_Void_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x00059E40 File Offset: 0x00058040
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 49760, RefRangeEnd = 49766, XrefRangeStart = 49757, XrefRangeEnd = 49760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x00059ED4 File Offset: 0x000580D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 49766, XrefRangeEnd = 49768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_HSVColor_PDM_1(HSVColor param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_HSVColor_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F1F RID: 3871 RVA: 0x00059F28 File Offset: 0x00058128
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 49801, RefRangeEnd = 49810, XrefRangeStart = 49768, XrefRangeEnd = 49801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_Single_PDM_1(EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique param_1, float param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x00059F90 File Offset: 0x00058190
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 49812, RefRangeEnd = 49813, XrefRangeStart = 49810, XrefRangeEnd = 49812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color32 Method_Public_Static_Color32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_Byte_PDM_1(EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique param_0, float param_1, EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique param_2, float param_3, EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique param_4, float param_5, byte param_6)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Static_Color32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_Byte_PDM_1, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F21 RID: 3873 RVA: 0x0005A058 File Offset: 0x00058258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 49813, XrefRangeEnd = 49815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_HSLColor_PDM_3(HSLColor param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_HSLColor_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x0005A0AC File Offset: 0x000582AC
		[CallerCount(51)]
		[CachedScanResults(RefRangeStart = 49816, RefRangeEnd = 49867, XrefRangeStart = 49815, XrefRangeEnd = 49816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetValueNormalized(EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique param_1, float param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_SetValueNormalized_Public_Void_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x0005A114 File Offset: 0x00058314
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 49869, RefRangeEnd = 49870, XrefRangeStart = 49867, XrefRangeEnd = 49869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_3(EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x0005A178 File Offset: 0x00058378
		[CallerCount(0)]
		public unsafe byte Method_Public_Byte_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x0005A1C8 File Offset: 0x000583C8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 49870, RefRangeEnd = 49875, XrefRangeStart = 49870, XrefRangeEnd = 49870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Single_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x0005A218 File Offset: 0x00058418
		[CallerCount(0)]
		public unsafe byte Method_Public_Byte_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Byte_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x0005A268 File Offset: 0x00058468
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 49875, RefRangeEnd = 49880, XrefRangeStart = 49875, XrefRangeEnd = 49875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Single_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x0005A2B8 File Offset: 0x000584B8
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 49440, RefRangeEnd = 49462, XrefRangeStart = 49440, XrefRangeEnd = 49462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Private_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x0005A2FC File Offset: 0x000584FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 49880, XrefRangeEnd = 49886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_3(EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x0005A360 File Offset: 0x00058560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 49886, XrefRangeEnd = 49897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ColorPicker()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000F3B RID: 3899 RVA: 0x0005A8D4 File Offset: 0x00058AD4
		// (set) Token: 0x06000F2B RID: 3883 RVA: 0x0005A3AC File Offset: 0x000585AC
		public unsafe Color prop_Color_0
		{
			[CallerCount(65)]
			[CachedScanResults(RefRangeStart = 49999, RefRangeEnd = 50064, XrefRangeStart = 49998, XrefRangeEnd = 49999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_get_CurrentColor_Public_get_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(26)]
			[CachedScanResults(RefRangeStart = 49903, RefRangeEnd = 49929, XrefRangeStart = 49897, XrefRangeEnd = 49903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_set_CurrentColor_Public_set_Void_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x0005A400 File Offset: 0x00058600
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 49933, RefRangeEnd = 49937, XrefRangeStart = 49929, XrefRangeEnd = 49933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Private_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x0005A444 File Offset: 0x00058644
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_RGBColor_PDM_2(RGBColor param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_RGBColor_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x0005A498 File Offset: 0x00058698
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 49937, RefRangeEnd = 49943, XrefRangeStart = 49937, XrefRangeEnd = 49937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Single_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x0005A538 File Offset: 0x00058738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Byte_PDM_3(byte param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_Byte_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x0005A58C File Offset: 0x0005878C
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 49949, RefRangeEnd = 49960, XrefRangeStart = 49943, XrefRangeEnd = 49949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Color_PDM_2(Color param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_Color_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x0005A5E0 File Offset: 0x000587E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Private_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x0005A624 File Offset: 0x00058824
		[CallerCount(51)]
		[CachedScanResults(RefRangeStart = 49816, RefRangeEnd = 49867, XrefRangeStart = 49816, XrefRangeEnd = 49867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_0(EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique param_1, float param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x0005A68C File Offset: 0x0005888C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 49966, RefRangeEnd = 49972, XrefRangeStart = 49960, XrefRangeEnd = 49966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetValueNormalized(EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_GetValueNormalized_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x0005A740 File Offset: 0x00058940
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Byte_PDM_4(byte param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_Byte_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x0005A794 File Offset: 0x00058994
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 49975, RefRangeEnd = 49984, XrefRangeStart = 49972, XrefRangeEnd = 49975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Private_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x0005A7D8 File Offset: 0x000589D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_HSVColor_PDM_2(HSVColor param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_HSVColor_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x0005A82C File Offset: 0x00058A2C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 49990, RefRangeEnd = 49998, XrefRangeStart = 49984, XrefRangeEnd = 49990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Color_PDM_3(Color param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_Color_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x0005A880 File Offset: 0x00058A80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_RGBColor_PDM_3(RGBColor param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_RGBColor_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x0005A924 File Offset: 0x00058B24
		[CallerCount(0)]
		public unsafe byte Method_Public_Byte_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Byte_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x0005A974 File Offset: 0x00058B74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 50064, XrefRangeEnd = 50070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_4(EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x0005A9D8 File Offset: 0x00058BD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_HSVColor_PDM_3(HSVColor param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_HSVColor_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x0005AA2C File Offset: 0x00058C2C
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 50103, RefRangeEnd = 50121, XrefRangeStart = 50070, XrefRangeEnd = 50103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_Single_PDM_2(EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique param_1, float param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_Single_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x0005AA94 File Offset: 0x00058C94
		[CallerCount(58)]
		[CachedScanResults(RefRangeStart = 50152, RefRangeEnd = 50210, XrefRangeStart = 50121, XrefRangeEnd = 50152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_Single_PDM_3(EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique param_1, float param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_Single_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x0005AAFC File Offset: 0x00058CFC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 50213, RefRangeEnd = 50216, XrefRangeStart = 50210, XrefRangeEnd = 50213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Private_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x0005AB40 File Offset: 0x00058D40
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 49465, RefRangeEnd = 49468, XrefRangeStart = 49465, XrefRangeEnd = 49468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_4(EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x0005ABA4 File Offset: 0x00058DA4
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 50222, RefRangeEnd = 50236, XrefRangeStart = 50216, XrefRangeEnd = 50222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Color_PDM_4(Color param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_Color_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x0005ABF8 File Offset: 0x00058DF8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 50236, RefRangeEnd = 50242, XrefRangeStart = 50236, XrefRangeEnd = 50236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Single_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x0005AC48 File Offset: 0x00058E48
		[CallerCount(60)]
		[CachedScanResults(RefRangeStart = 50243, RefRangeEnd = 50303, XrefRangeStart = 50242, XrefRangeEnd = 50243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color Method_Public_Color_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Color_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x0005AC98 File Offset: 0x00058E98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_RGBColor_PDM_4(RGBColor param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Void_RGBColor_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x0005ACEC File Offset: 0x00058EEC
		[CallerCount(0)]
		public unsafe HSLColor Method_Public_HSLColor_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_HSLColor_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x0005AD3C File Offset: 0x00058F3C
		[CallerCount(0)]
		public unsafe HSLColor Method_Public_HSLColor_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_HSLColor_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x0005AD8C File Offset: 0x00058F8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 50309, RefRangeEnd = 50310, XrefRangeStart = 50303, XrefRangeEnd = 50309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_5(EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x0005ADF0 File Offset: 0x00058FF0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 50314, RefRangeEnd = 50320, XrefRangeStart = 50310, XrefRangeEnd = 50314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.NativeMethodInfoPtr_Method_Private_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x0005AE88 File Offset: 0x00059088
		// Note: this type is marked as 'beforefieldinit'.
		static ColorPicker()
		{
			Il2CppClassPointerStore<ColorPicker>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "AdvancedColorPicker", "ColorPicker");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr);
			ColorPicker.NativeFieldInfoPtr_rgbColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, "rgbColor");
			ColorPicker.NativeFieldInfoPtr_hsvColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, "hsvColor");
			ColorPicker.NativeFieldInfoPtr_hslColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, "hslColor");
			ColorPicker.NativeFieldInfoPtr__alpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, "_alpha");
			ColorPicker.NativeFieldInfoPtr_OnColorChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, "OnColorChanged");
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666038);
			ColorPicker.NativeMethodInfoPtr_Method_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666039);
			ColorPicker.NativeMethodInfoPtr_set_rgb_Public_set_Void_RGBColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666040);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666041);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_HSLColor_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666042);
			ColorPicker.NativeMethodInfoPtr_Method_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666043);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_HSLColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666044);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666045);
			ColorPicker.NativeMethodInfoPtr_Method_Public_HSVColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666046);
			ColorPicker.NativeMethodInfoPtr_Method_Public_HSLColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666047);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666048);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_Byte_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666049);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666050);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_HSLColor_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666051);
			ColorPicker.NativeMethodInfoPtr_Method_Public_HSVColor_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666052);
			ColorPicker.NativeMethodInfoPtr_Method_Public_HSVColor_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666053);
			ColorPicker.NativeMethodInfoPtr_Method_Public_HSVColor_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666054);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666055);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666056);
			ColorPicker.NativeMethodInfoPtr_set_Alpha_Public_set_Void_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666057);
			ColorPicker.NativeMethodInfoPtr_Method_Public_HSVColor_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666058);
			ColorPicker.NativeMethodInfoPtr_set_hsl_Public_set_Void_HSLColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666059);
			ColorPicker.NativeMethodInfoPtr_get_Alpha_Public_get_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666060);
			ColorPicker.NativeMethodInfoPtr_SetValueNormalized_Public_Void_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666061);
			ColorPicker.NativeMethodInfoPtr_Method_Public_HSVColor_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666062);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_Byte_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666063);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_Color_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666064);
			ColorPicker.NativeMethodInfoPtr_GetValueNormalized_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666065);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666066);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_RGBColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666067);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666068);
			ColorPicker.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666069);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_Byte_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666070);
			ColorPicker.NativeMethodInfoPtr_GetValue_Public_Static_Color32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666071);
			ColorPicker.NativeMethodInfoPtr_set_hsv_Public_set_Void_HSVColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666072);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666073);
			ColorPicker.NativeMethodInfoPtr_get_AlphaNormalized_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666074);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666075);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Static_Color32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_Byte_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666076);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_RGBColor_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666077);
			ColorPicker.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666078);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_HSLColor_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666079);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_HSVColor_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666080);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_RGBColor_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666081);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_Color_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666082);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666083);
			ColorPicker.NativeMethodInfoPtr_Method_Private_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666084);
			ColorPicker.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666085);
			ColorPicker.NativeMethodInfoPtr_get_hsl_Public_get_HSLColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666086);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_HSVColor_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666087);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666088);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Static_Color32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_Byte_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666089);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_HSLColor_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666090);
			ColorPicker.NativeMethodInfoPtr_SetValueNormalized_Public_Void_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666091);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666092);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666093);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666094);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Byte_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666095);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666096);
			ColorPicker.NativeMethodInfoPtr_Method_Private_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666097);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666098);
			ColorPicker.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666099);
			ColorPicker.NativeMethodInfoPtr_set_CurrentColor_Public_set_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666100);
			ColorPicker.NativeMethodInfoPtr_Method_Private_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666101);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_RGBColor_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666102);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Single_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666103);
			ColorPicker.NativeMethodInfoPtr_get_hsv_Public_get_HSVColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666104);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_Byte_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666105);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_Color_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666106);
			ColorPicker.NativeMethodInfoPtr_Method_Private_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666107);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666108);
			ColorPicker.NativeMethodInfoPtr_GetValueNormalized_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666109);
			ColorPicker.NativeMethodInfoPtr_get_rgb_Public_get_RGBColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666110);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_Byte_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666111);
			ColorPicker.NativeMethodInfoPtr_Method_Private_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666112);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_HSVColor_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666113);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_Color_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666114);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_RGBColor_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666115);
			ColorPicker.NativeMethodInfoPtr_get_CurrentColor_Public_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666116);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Byte_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666117);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666118);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_HSVColor_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666119);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666120);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666121);
			ColorPicker.NativeMethodInfoPtr_Method_Private_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666122);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666123);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_Color_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666124);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Single_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666125);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Color_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666126);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Void_RGBColor_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666127);
			ColorPicker.NativeMethodInfoPtr_Method_Public_HSLColor_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666128);
			ColorPicker.NativeMethodInfoPtr_Method_Public_HSLColor_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666129);
			ColorPicker.NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666130);
			ColorPicker.NativeMethodInfoPtr_Method_Private_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666131);
			ColorPicker.NativeMethodInfoPtr_set_AlphaNormalized_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, 100666132);
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x000057FC File Offset: 0x000039FC
		public ColorPicker(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000F4E RID: 3918 RVA: 0x0005B688 File Offset: 0x00059888
		// (set) Token: 0x06000F4F RID: 3919 RVA: 0x0005B6B0 File Offset: 0x000598B0
		public unsafe RGBColor rgbColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPicker.NativeFieldInfoPtr_rgbColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPicker.NativeFieldInfoPtr_rgbColor)) = value;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000F50 RID: 3920 RVA: 0x0005B6D4 File Offset: 0x000598D4
		// (set) Token: 0x06000F51 RID: 3921 RVA: 0x0005B6FC File Offset: 0x000598FC
		public unsafe HSVColor hsvColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPicker.NativeFieldInfoPtr_hsvColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPicker.NativeFieldInfoPtr_hsvColor)) = value;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000F52 RID: 3922 RVA: 0x0005B720 File Offset: 0x00059920
		// (set) Token: 0x06000F53 RID: 3923 RVA: 0x0005B748 File Offset: 0x00059948
		public unsafe HSLColor hslColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPicker.NativeFieldInfoPtr_hslColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPicker.NativeFieldInfoPtr_hslColor)) = value;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000F54 RID: 3924 RVA: 0x0005B76C File Offset: 0x0005996C
		// (set) Token: 0x06000F55 RID: 3925 RVA: 0x0005B794 File Offset: 0x00059994
		public unsafe byte _alpha
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPicker.NativeFieldInfoPtr__alpha);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPicker.NativeFieldInfoPtr__alpha)) = value;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000F56 RID: 3926 RVA: 0x0005B7B8 File Offset: 0x000599B8
		// (set) Token: 0x06000F57 RID: 3927 RVA: 0x0005B7EC File Offset: 0x000599EC
		public unsafe ColorPicker.ColorChangedEvent OnColorChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPicker.NativeFieldInfoPtr_OnColorChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ColorPicker.ColorChangedEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPicker.NativeFieldInfoPtr_OnColorChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000CA6 RID: 3238
		private static readonly IntPtr NativeFieldInfoPtr_rgbColor;

		// Token: 0x04000CA7 RID: 3239
		private static readonly IntPtr NativeFieldInfoPtr_hsvColor;

		// Token: 0x04000CA8 RID: 3240
		private static readonly IntPtr NativeFieldInfoPtr_hslColor;

		// Token: 0x04000CA9 RID: 3241
		private static readonly IntPtr NativeFieldInfoPtr__alpha;

		// Token: 0x04000CAA RID: 3242
		private static readonly IntPtr NativeFieldInfoPtr_OnColorChanged;

		// Token: 0x04000CAB RID: 3243
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0;

		// Token: 0x04000CAC RID: 3244
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_0;

		// Token: 0x04000CAD RID: 3245
		private static readonly IntPtr NativeMethodInfoPtr_set_rgb_Public_set_Void_RGBColor_0;

		// Token: 0x04000CAE RID: 3246
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_0;

		// Token: 0x04000CAF RID: 3247
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_HSLColor_PDM_0;

		// Token: 0x04000CB0 RID: 3248
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_1;

		// Token: 0x04000CB1 RID: 3249
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_HSLColor_0;

		// Token: 0x04000CB2 RID: 3250
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_0;

		// Token: 0x04000CB3 RID: 3251
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_HSVColor_0;

		// Token: 0x04000CB4 RID: 3252
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_HSLColor_0;

		// Token: 0x04000CB5 RID: 3253
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_PDM_0;

		// Token: 0x04000CB6 RID: 3254
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Byte_PDM_0;

		// Token: 0x04000CB7 RID: 3255
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_0;

		// Token: 0x04000CB8 RID: 3256
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_HSLColor_PDM_1;

		// Token: 0x04000CB9 RID: 3257
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_HSVColor_1;

		// Token: 0x04000CBA RID: 3258
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_HSVColor_2;

		// Token: 0x04000CBB RID: 3259
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_HSVColor_3;

		// Token: 0x04000CBC RID: 3260
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_1;

		// Token: 0x04000CBD RID: 3261
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_PDM_1;

		// Token: 0x04000CBE RID: 3262
		private static readonly IntPtr NativeMethodInfoPtr_set_Alpha_Public_set_Void_Byte_0;

		// Token: 0x04000CBF RID: 3263
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_HSVColor_4;

		// Token: 0x04000CC0 RID: 3264
		private static readonly IntPtr NativeMethodInfoPtr_set_hsl_Public_set_Void_HSLColor_0;

		// Token: 0x04000CC1 RID: 3265
		private static readonly IntPtr NativeMethodInfoPtr_get_Alpha_Public_get_Byte_0;

		// Token: 0x04000CC2 RID: 3266
		private static readonly IntPtr NativeMethodInfoPtr_SetValueNormalized_Public_Void_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_Single_0;

		// Token: 0x04000CC3 RID: 3267
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_HSVColor_5;

		// Token: 0x04000CC4 RID: 3268
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Byte_PDM_1;

		// Token: 0x04000CC5 RID: 3269
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Color_PDM_0;

		// Token: 0x04000CC6 RID: 3270
		private static readonly IntPtr NativeMethodInfoPtr_GetValueNormalized_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_0;

		// Token: 0x04000CC7 RID: 3271
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_1;

		// Token: 0x04000CC8 RID: 3272
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_RGBColor_0;

		// Token: 0x04000CC9 RID: 3273
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_2;

		// Token: 0x04000CCA RID: 3274
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

		// Token: 0x04000CCB RID: 3275
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Byte_PDM_2;

		// Token: 0x04000CCC RID: 3276
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Static_Color32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_Byte_0;

		// Token: 0x04000CCD RID: 3277
		private static readonly IntPtr NativeMethodInfoPtr_set_hsv_Public_set_Void_HSVColor_0;

		// Token: 0x04000CCE RID: 3278
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_2;

		// Token: 0x04000CCF RID: 3279
		private static readonly IntPtr NativeMethodInfoPtr_get_AlphaNormalized_Public_get_Single_0;

		// Token: 0x04000CD0 RID: 3280
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_1;

		// Token: 0x04000CD1 RID: 3281
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Color32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_Byte_PDM_0;

		// Token: 0x04000CD2 RID: 3282
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_RGBColor_PDM_0;

		// Token: 0x04000CD3 RID: 3283
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

		// Token: 0x04000CD4 RID: 3284
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_HSLColor_PDM_2;

		// Token: 0x04000CD5 RID: 3285
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_HSVColor_PDM_0;

		// Token: 0x04000CD6 RID: 3286
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_RGBColor_PDM_1;

		// Token: 0x04000CD7 RID: 3287
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Color_PDM_1;

		// Token: 0x04000CD8 RID: 3288
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_Single_PDM_0;

		// Token: 0x04000CD9 RID: 3289
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_2;

		// Token: 0x04000CDA RID: 3290
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

		// Token: 0x04000CDB RID: 3291
		private static readonly IntPtr NativeMethodInfoPtr_get_hsl_Public_get_HSLColor_0;

		// Token: 0x04000CDC RID: 3292
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_HSVColor_PDM_1;

		// Token: 0x04000CDD RID: 3293
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_Single_PDM_1;

		// Token: 0x04000CDE RID: 3294
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Color32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_Byte_PDM_1;

		// Token: 0x04000CDF RID: 3295
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_HSLColor_PDM_3;

		// Token: 0x04000CE0 RID: 3296
		private static readonly IntPtr NativeMethodInfoPtr_SetValueNormalized_Public_Void_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_1;

		// Token: 0x04000CE1 RID: 3297
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_3;

		// Token: 0x04000CE2 RID: 3298
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Byte_0;

		// Token: 0x04000CE3 RID: 3299
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_2;

		// Token: 0x04000CE4 RID: 3300
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Byte_1;

		// Token: 0x04000CE5 RID: 3301
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_3;

		// Token: 0x04000CE6 RID: 3302
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_3;

		// Token: 0x04000CE7 RID: 3303
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_3;

		// Token: 0x04000CE8 RID: 3304
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000CE9 RID: 3305
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentColor_Public_set_Void_Color_0;

		// Token: 0x04000CEA RID: 3306
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_3;

		// Token: 0x04000CEB RID: 3307
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_RGBColor_PDM_2;

		// Token: 0x04000CEC RID: 3308
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_4;

		// Token: 0x04000CED RID: 3309
		private static readonly IntPtr NativeMethodInfoPtr_get_hsv_Public_get_HSVColor_0;

		// Token: 0x04000CEE RID: 3310
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Byte_PDM_3;

		// Token: 0x04000CEF RID: 3311
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Color_PDM_2;

		// Token: 0x04000CF0 RID: 3312
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_4;

		// Token: 0x04000CF1 RID: 3313
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_Single_0;

		// Token: 0x04000CF2 RID: 3314
		private static readonly IntPtr NativeMethodInfoPtr_GetValueNormalized_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_0;

		// Token: 0x04000CF3 RID: 3315
		private static readonly IntPtr NativeMethodInfoPtr_get_rgb_Public_get_RGBColor_0;

		// Token: 0x04000CF4 RID: 3316
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Byte_PDM_4;

		// Token: 0x04000CF5 RID: 3317
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_5;

		// Token: 0x04000CF6 RID: 3318
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_HSVColor_PDM_2;

		// Token: 0x04000CF7 RID: 3319
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Color_PDM_3;

		// Token: 0x04000CF8 RID: 3320
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_RGBColor_PDM_3;

		// Token: 0x04000CF9 RID: 3321
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentColor_Public_get_Color_0;

		// Token: 0x04000CFA RID: 3322
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Byte_2;

		// Token: 0x04000CFB RID: 3323
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_4;

		// Token: 0x04000CFC RID: 3324
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_HSVColor_PDM_3;

		// Token: 0x04000CFD RID: 3325
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_Single_PDM_2;

		// Token: 0x04000CFE RID: 3326
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_Single_PDM_3;

		// Token: 0x04000CFF RID: 3327
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_6;

		// Token: 0x04000D00 RID: 3328
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_4;

		// Token: 0x04000D01 RID: 3329
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Color_PDM_4;

		// Token: 0x04000D02 RID: 3330
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_5;

		// Token: 0x04000D03 RID: 3331
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color_PDM_0;

		// Token: 0x04000D04 RID: 3332
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_RGBColor_PDM_4;

		// Token: 0x04000D05 RID: 3333
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_HSLColor_1;

		// Token: 0x04000D06 RID: 3334
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_HSLColor_2;

		// Token: 0x04000D07 RID: 3335
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_PDM_5;

		// Token: 0x04000D08 RID: 3336
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_7;

		// Token: 0x04000D09 RID: 3337
		private static readonly IntPtr NativeMethodInfoPtr_set_AlphaNormalized_Public_set_Void_Single_0;

		// Token: 0x02000051 RID: 81
		[Serializable]
		public class ColorChangedEvent : UnityEvent<Color>
		{
			// Token: 0x06000F58 RID: 3928 RVA: 0x0005B814 File Offset: 0x00059A14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 49408, XrefRangeEnd = 49411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ColorChangedEvent()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ColorPicker.ColorChangedEvent>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPicker.ColorChangedEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000F59 RID: 3929 RVA: 0x0005B85F File Offset: 0x00059A5F
			// Note: this type is marked as 'beforefieldinit'.
			static ColorChangedEvent()
			{
				Il2CppClassPointerStore<ColorPicker.ColorChangedEvent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ColorPicker>.NativeClassPtr, "ColorChangedEvent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ColorPicker.ColorChangedEvent>.NativeClassPtr);
				ColorPicker.ColorChangedEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPicker.ColorChangedEvent>.NativeClassPtr, 100666133);
			}

			// Token: 0x06000F5A RID: 3930 RVA: 0x0005B893 File Offset: 0x00059A93
			public ColorChangedEvent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000D0A RID: 3338
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
