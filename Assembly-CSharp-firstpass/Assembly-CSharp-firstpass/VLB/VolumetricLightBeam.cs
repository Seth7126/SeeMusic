using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using UnityEngine;

namespace VLB
{
	// Token: 0x02000033 RID: 51
	public class VolumetricLightBeam : MonoBehaviour
	{
		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600029B RID: 667 RVA: 0x0000BC60 File Offset: 0x00009E60
		// (set) Token: 0x0600029C RID: 668 RVA: 0x0000BCB0 File Offset: 0x00009EB0
		public unsafe float alphaInside
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_alphaInside_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 485546, RefRangeEnd = 485547, XrefRangeStart = 485546, XrefRangeEnd = 485547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_set_alphaInside_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600029D RID: 669 RVA: 0x0000BD04 File Offset: 0x00009F04
		// (set) Token: 0x0600029E RID: 670 RVA: 0x0000BD54 File Offset: 0x00009F54
		public unsafe float alphaOutside
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_alphaOutside_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 394899, RefRangeEnd = 394900, XrefRangeStart = 394899, XrefRangeEnd = 394900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_set_alphaOutside_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600029F RID: 671 RVA: 0x0000BDA8 File Offset: 0x00009FA8
		// (set) Token: 0x060002A0 RID: 672 RVA: 0x0000BDF8 File Offset: 0x00009FF8
		public unsafe float intensityGlobal
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_intensityGlobal_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_set_intensityGlobal_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x0000BE4C File Offset: 0x0000A04C
		public unsafe float coneAngle
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031466, XrefRangeEnd = 1031468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_coneAngle_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0000BE9C File Offset: 0x0000A09C
		public unsafe float coneRadiusEnd
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031468, XrefRangeEnd = 1031469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_coneRadiusEnd_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x0000BEEC File Offset: 0x0000A0EC
		public unsafe float coneVolume
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031469, XrefRangeEnd = 1031470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_coneVolume_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x0000BF3C File Offset: 0x0000A13C
		public unsafe float coneApexOffsetZ
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1031471, RefRangeEnd = 1031474, XrefRangeStart = 1031470, XrefRangeEnd = 1031471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_coneApexOffsetZ_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x0000BF8C File Offset: 0x0000A18C
		// (set) Token: 0x060002A6 RID: 678 RVA: 0x0000BFDC File Offset: 0x0000A1DC
		public unsafe int geomSides
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_geomSides_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031474, XrefRangeEnd = 1031480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_set_geomSides_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x0000C030 File Offset: 0x0000A230
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x0000C080 File Offset: 0x0000A280
		public unsafe int geomSegments
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_geomSegments_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031480, XrefRangeEnd = 1031486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_set_geomSegments_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0000C0D4 File Offset: 0x0000A2D4
		// (set) Token: 0x060002AA RID: 682 RVA: 0x0000C124 File Offset: 0x0000A324
		public unsafe bool fadeEndFromLight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_fadeEndFromLight_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_set_fadeEndFromLight_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0000C178 File Offset: 0x0000A378
		public unsafe float attenuationLerpLinearQuad
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_attenuationLerpLinearQuad_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060002AC RID: 684 RVA: 0x0000C1C8 File Offset: 0x0000A3C8
		// (set) Token: 0x060002AD RID: 685 RVA: 0x0000C218 File Offset: 0x0000A418
		public unsafe float fadeStart
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_fadeStart_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_set_fadeStart_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060002AE RID: 686 RVA: 0x0000C26C File Offset: 0x0000A46C
		// (set) Token: 0x060002AF RID: 687 RVA: 0x0000C2BC File Offset: 0x0000A4BC
		public unsafe float fadeEnd
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_fadeEnd_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_set_fadeEnd_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x0000C310 File Offset: 0x0000A510
		public unsafe bool isNoiseEnabled
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_isNoiseEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x0000C360 File Offset: 0x0000A560
		// (set) Token: 0x060002B2 RID: 690 RVA: 0x0000C3B0 File Offset: 0x0000A5B0
		public unsafe bool noiseEnabled
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_noiseEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_set_noiseEnabled_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x0000C404 File Offset: 0x0000A604
		public unsafe bool isFadeOutEnabled
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_isFadeOutEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x0000C454 File Offset: 0x0000A654
		// (set) Token: 0x060002B5 RID: 693 RVA: 0x0000C4A4 File Offset: 0x0000A6A4
		public unsafe int sortingLayerID
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_sortingLayerID_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031486, XrefRangeEnd = 1031491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_set_sortingLayerID_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x0000C4F8 File Offset: 0x0000A6F8
		// (set) Token: 0x060002B7 RID: 695 RVA: 0x0000C544 File Offset: 0x0000A744
		public unsafe string sortingLayerName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031491, XrefRangeEnd = 1031492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_sortingLayerName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031492, XrefRangeEnd = 1031498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_set_sortingLayerName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x0000C5A0 File Offset: 0x0000A7A0
		// (set) Token: 0x060002B9 RID: 697 RVA: 0x0000C5F0 File Offset: 0x0000A7F0
		public unsafe int sortingOrder
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_sortingOrder_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1031503, RefRangeEnd = 1031508, XrefRangeStart = 1031498, XrefRangeEnd = 1031503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_set_sortingOrder_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060002BA RID: 698 RVA: 0x0000C644 File Offset: 0x0000A844
		// (set) Token: 0x060002BB RID: 699 RVA: 0x0000C694 File Offset: 0x0000A894
		public unsafe bool trackChangesDuringPlaytime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_trackChangesDuringPlaytime_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031508, XrefRangeEnd = 1031519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_set_trackChangesDuringPlaytime_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060002BC RID: 700 RVA: 0x0000C6E8 File Offset: 0x0000A8E8
		public unsafe bool isCurrentlyTrackingChanges
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_isCurrentlyTrackingChanges_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060002BD RID: 701 RVA: 0x0000C738 File Offset: 0x0000A938
		public unsafe bool hasGeometry
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031519, XrefRangeEnd = 1031523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_hasGeometry_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060002BE RID: 702 RVA: 0x0000C788 File Offset: 0x0000A988
		public unsafe Bounds bounds
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031523, XrefRangeEnd = 1031528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000C7D8 File Offset: 0x0000A9D8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1031539, RefRangeEnd = 1031544, XrefRangeStart = 1031528, XrefRangeEnd = 1031539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDynamicOcclusion(DynamicOcclusion dynamicOcclusion)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dynamicOcclusion);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_SetDynamicOcclusion_Public_Void_DynamicOcclusion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000C834 File Offset: 0x0000AA34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031544, XrefRangeEnd = 1031557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsColliderHiddenByDynamicOccluder(Collider collider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_IsColliderHiddenByDynamicOccluder_Public_Boolean_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x0000C89C File Offset: 0x0000AA9C
		public unsafe int blendingModeAsInt
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031557, XrefRangeEnd = 1031568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_blendingModeAsInt_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x0000C8EC File Offset: 0x0000AAEC
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x0000C93C File Offset: 0x0000AB3C
		public unsafe uint _INTERNAL_InstancedMaterialGroupID
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get__INTERNAL_InstancedMaterialGroupID_Public_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_set__INTERNAL_InstancedMaterialGroupID_Protected_set_Void_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x0000C990 File Offset: 0x0000AB90
		public unsafe string meshStats
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031568, XrefRangeEnd = 1031581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_meshStats_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x0000C9DC File Offset: 0x0000ABDC
		public unsafe int meshVerticesCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031581, XrefRangeEnd = 1031589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_meshVerticesCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x0000CA2C File Offset: 0x0000AC2C
		public unsafe int meshTrianglesCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031589, XrefRangeEnd = 1031597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_meshTrianglesCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x0000CA7C File Offset: 0x0000AC7C
		public unsafe Light lightSpotAttached
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031597, XrefRangeEnd = 1031609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_get_lightSpotAttached_Private_get_Light_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Light>(intPtr3) : null;
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000CAD4 File Offset: 0x0000ACD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031609, XrefRangeEnd = 1031612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetInsideBeamFactor(Vector3 posWS)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref posWS;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_GetInsideBeamFactor_Public_Single_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000CB38 File Offset: 0x0000AD38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1031629, RefRangeEnd = 1031631, XrefRangeStart = 1031612, XrefRangeEnd = 1031629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetInsideBeamFactorFromObjectSpacePos(Vector3 posOS)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref posOS;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_GetInsideBeamFactorFromObjectSpacePos_Public_Single_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000CB9C File Offset: 0x0000AD9C
		[CallerCount(0)]
		public unsafe void Generate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_Generate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0000CBE0 File Offset: 0x0000ADE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031631, XrefRangeEnd = 1031652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GenerateGeometry()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VolumetricLightBeam.NativeMethodInfoPtr_GenerateGeometry_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0000CC30 File Offset: 0x0000AE30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031652, XrefRangeEnd = 1031658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UpdateAfterManualPropertyChange()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VolumetricLightBeam.NativeMethodInfoPtr_UpdateAfterManualPropertyChange_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000CC80 File Offset: 0x0000AE80
		[CallerCount(0)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000CCC4 File Offset: 0x0000AEC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031658, XrefRangeEnd = 1031665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000CD08 File Offset: 0x0000AF08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031665, XrefRangeEnd = 1031672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000CD4C File Offset: 0x0000AF4C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1031680, RefRangeEnd = 1031682, XrefRangeStart = 1031672, XrefRangeEnd = 1031680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartPlaytimeUpdateIfNeeded()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_StartPlaytimeUpdateIfNeeded_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000CD90 File Offset: 0x0000AF90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031682, XrefRangeEnd = 1031687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator CoPlaytimeUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_CoPlaytimeUpdate_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000CDE8 File Offset: 0x0000AFE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031687, XrefRangeEnd = 1031697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000CE2C File Offset: 0x0000B02C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyBeam()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_DestroyBeam_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000CE70 File Offset: 0x0000B070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031697, XrefRangeEnd = 1031706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AssignPropertiesFromSpotLight(Light lightSpot)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lightSpot);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_AssignPropertiesFromSpotLight_Private_Void_Light_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000CECC File Offset: 0x0000B0CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1031714, RefRangeEnd = 1031715, XrefRangeStart = 1031706, XrefRangeEnd = 1031714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClampProperties()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_ClampProperties_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0000CF10 File Offset: 0x0000B110
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1031739, RefRangeEnd = 1031741, XrefRangeStart = 1031715, XrefRangeEnd = 1031739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidateProperties()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_ValidateProperties_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000CF54 File Offset: 0x0000B154
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031741, XrefRangeEnd = 1031746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleBackwardCompatibility(int serializedVersion, int newVersion)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref serializedVersion;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newVersion;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr_HandleBackwardCompatibility_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000CFBC File Offset: 0x0000B1BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031746, XrefRangeEnd = 1031752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VolumetricLightBeam()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000D008 File Offset: 0x0000B208
		// Note: this type is marked as 'beforefieldinit'.
		static VolumetricLightBeam()
		{
			Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "VLB", "VolumetricLightBeam");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr);
			VolumetricLightBeam.NativeFieldInfoPtr_colorFromLight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "colorFromLight");
			VolumetricLightBeam.NativeFieldInfoPtr_colorMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "colorMode");
			VolumetricLightBeam.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "color");
			VolumetricLightBeam.NativeFieldInfoPtr_colorGradient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "colorGradient");
			VolumetricLightBeam.NativeFieldInfoPtr_intensityFromLight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "intensityFromLight");
			VolumetricLightBeam.NativeFieldInfoPtr_intensityModeAdvanced = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "intensityModeAdvanced");
			VolumetricLightBeam.NativeFieldInfoPtr_intensityInside = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "intensityInside");
			VolumetricLightBeam.NativeFieldInfoPtr_intensityOutside = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "intensityOutside");
			VolumetricLightBeam.NativeFieldInfoPtr_blendingMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "blendingMode");
			VolumetricLightBeam.NativeFieldInfoPtr_spotAngleFromLight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "spotAngleFromLight");
			VolumetricLightBeam.NativeFieldInfoPtr_spotAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "spotAngle");
			VolumetricLightBeam.NativeFieldInfoPtr_coneRadiusStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "coneRadiusStart");
			VolumetricLightBeam.NativeFieldInfoPtr_geomMeshType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "geomMeshType");
			VolumetricLightBeam.NativeFieldInfoPtr_geomCustomSides = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "geomCustomSides");
			VolumetricLightBeam.NativeFieldInfoPtr_geomCustomSegments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "geomCustomSegments");
			VolumetricLightBeam.NativeFieldInfoPtr_geomCap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "geomCap");
			VolumetricLightBeam.NativeFieldInfoPtr_fallOffEndFromLight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "fallOffEndFromLight");
			VolumetricLightBeam.NativeFieldInfoPtr_attenuationEquation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "attenuationEquation");
			VolumetricLightBeam.NativeFieldInfoPtr_attenuationCustomBlending = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "attenuationCustomBlending");
			VolumetricLightBeam.NativeFieldInfoPtr_fallOffStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "fallOffStart");
			VolumetricLightBeam.NativeFieldInfoPtr_fallOffEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "fallOffEnd");
			VolumetricLightBeam.NativeFieldInfoPtr_depthBlendDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "depthBlendDistance");
			VolumetricLightBeam.NativeFieldInfoPtr_cameraClippingDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "cameraClippingDistance");
			VolumetricLightBeam.NativeFieldInfoPtr_glareFrontal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "glareFrontal");
			VolumetricLightBeam.NativeFieldInfoPtr_glareBehind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "glareBehind");
			VolumetricLightBeam.NativeFieldInfoPtr_fresnelPow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "fresnelPow");
			VolumetricLightBeam.NativeFieldInfoPtr_noiseMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "noiseMode");
			VolumetricLightBeam.NativeFieldInfoPtr__DEPRECATED_NoiseEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "_DEPRECATED_NoiseEnabled");
			VolumetricLightBeam.NativeFieldInfoPtr_noiseIntensity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "noiseIntensity");
			VolumetricLightBeam.NativeFieldInfoPtr_noiseScaleUseGlobal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "noiseScaleUseGlobal");
			VolumetricLightBeam.NativeFieldInfoPtr_noiseScaleLocal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "noiseScaleLocal");
			VolumetricLightBeam.NativeFieldInfoPtr_noiseVelocityUseGlobal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "noiseVelocityUseGlobal");
			VolumetricLightBeam.NativeFieldInfoPtr_noiseVelocityLocal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "noiseVelocityLocal");
			VolumetricLightBeam.NativeFieldInfoPtr_fadeOutBegin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "fadeOutBegin");
			VolumetricLightBeam.NativeFieldInfoPtr_fadeOutEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "fadeOutEnd");
			VolumetricLightBeam.NativeFieldInfoPtr_pluginVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "pluginVersion");
			VolumetricLightBeam.NativeFieldInfoPtr__TrackChangesDuringPlaytime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "_TrackChangesDuringPlaytime");
			VolumetricLightBeam.NativeFieldInfoPtr__SortingLayerID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "_SortingLayerID");
			VolumetricLightBeam.NativeFieldInfoPtr__SortingOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "_SortingOrder");
			VolumetricLightBeam.NativeFieldInfoPtr_field_Private_UInt32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "<_INTERNAL_InstancedMaterialGroupID>k__BackingField");
			VolumetricLightBeam.NativeFieldInfoPtr_m_BeamGeom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "m_BeamGeom");
			VolumetricLightBeam.NativeFieldInfoPtr_m_CoPlaytimeUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "m_CoPlaytimeUpdate");
			VolumetricLightBeam.NativeFieldInfoPtr__CachedLight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "_CachedLight");
			VolumetricLightBeam.NativeMethodInfoPtr_get_alphaInside_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663504);
			VolumetricLightBeam.NativeMethodInfoPtr_set_alphaInside_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663505);
			VolumetricLightBeam.NativeMethodInfoPtr_get_alphaOutside_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663506);
			VolumetricLightBeam.NativeMethodInfoPtr_set_alphaOutside_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663507);
			VolumetricLightBeam.NativeMethodInfoPtr_get_intensityGlobal_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663508);
			VolumetricLightBeam.NativeMethodInfoPtr_set_intensityGlobal_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663509);
			VolumetricLightBeam.NativeMethodInfoPtr_get_coneAngle_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663510);
			VolumetricLightBeam.NativeMethodInfoPtr_get_coneRadiusEnd_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663511);
			VolumetricLightBeam.NativeMethodInfoPtr_get_coneVolume_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663512);
			VolumetricLightBeam.NativeMethodInfoPtr_get_coneApexOffsetZ_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663513);
			VolumetricLightBeam.NativeMethodInfoPtr_get_geomSides_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663514);
			VolumetricLightBeam.NativeMethodInfoPtr_set_geomSides_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663515);
			VolumetricLightBeam.NativeMethodInfoPtr_get_geomSegments_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663516);
			VolumetricLightBeam.NativeMethodInfoPtr_set_geomSegments_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663517);
			VolumetricLightBeam.NativeMethodInfoPtr_get_fadeEndFromLight_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663518);
			VolumetricLightBeam.NativeMethodInfoPtr_set_fadeEndFromLight_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663519);
			VolumetricLightBeam.NativeMethodInfoPtr_get_attenuationLerpLinearQuad_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663520);
			VolumetricLightBeam.NativeMethodInfoPtr_get_fadeStart_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663521);
			VolumetricLightBeam.NativeMethodInfoPtr_set_fadeStart_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663522);
			VolumetricLightBeam.NativeMethodInfoPtr_get_fadeEnd_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663523);
			VolumetricLightBeam.NativeMethodInfoPtr_set_fadeEnd_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663524);
			VolumetricLightBeam.NativeMethodInfoPtr_get_isNoiseEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663525);
			VolumetricLightBeam.NativeMethodInfoPtr_get_noiseEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663526);
			VolumetricLightBeam.NativeMethodInfoPtr_set_noiseEnabled_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663527);
			VolumetricLightBeam.NativeMethodInfoPtr_get_isFadeOutEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663528);
			VolumetricLightBeam.NativeMethodInfoPtr_get_sortingLayerID_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663529);
			VolumetricLightBeam.NativeMethodInfoPtr_set_sortingLayerID_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663530);
			VolumetricLightBeam.NativeMethodInfoPtr_get_sortingLayerName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663531);
			VolumetricLightBeam.NativeMethodInfoPtr_set_sortingLayerName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663532);
			VolumetricLightBeam.NativeMethodInfoPtr_get_sortingOrder_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663533);
			VolumetricLightBeam.NativeMethodInfoPtr_set_sortingOrder_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663534);
			VolumetricLightBeam.NativeMethodInfoPtr_get_trackChangesDuringPlaytime_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663535);
			VolumetricLightBeam.NativeMethodInfoPtr_set_trackChangesDuringPlaytime_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663536);
			VolumetricLightBeam.NativeMethodInfoPtr_get_isCurrentlyTrackingChanges_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663537);
			VolumetricLightBeam.NativeMethodInfoPtr_get_hasGeometry_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663538);
			VolumetricLightBeam.NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663539);
			VolumetricLightBeam.NativeMethodInfoPtr_SetDynamicOcclusion_Public_Void_DynamicOcclusion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663540);
			VolumetricLightBeam.NativeMethodInfoPtr_IsColliderHiddenByDynamicOccluder_Public_Boolean_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663541);
			VolumetricLightBeam.NativeMethodInfoPtr_get_blendingModeAsInt_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663542);
			VolumetricLightBeam.NativeMethodInfoPtr_get__INTERNAL_InstancedMaterialGroupID_Public_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663543);
			VolumetricLightBeam.NativeMethodInfoPtr_set__INTERNAL_InstancedMaterialGroupID_Protected_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663544);
			VolumetricLightBeam.NativeMethodInfoPtr_get_meshStats_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663545);
			VolumetricLightBeam.NativeMethodInfoPtr_get_meshVerticesCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663546);
			VolumetricLightBeam.NativeMethodInfoPtr_get_meshTrianglesCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663547);
			VolumetricLightBeam.NativeMethodInfoPtr_get_lightSpotAttached_Private_get_Light_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663548);
			VolumetricLightBeam.NativeMethodInfoPtr_GetInsideBeamFactor_Public_Single_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663549);
			VolumetricLightBeam.NativeMethodInfoPtr_GetInsideBeamFactorFromObjectSpacePos_Public_Single_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663550);
			VolumetricLightBeam.NativeMethodInfoPtr_Generate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663551);
			VolumetricLightBeam.NativeMethodInfoPtr_GenerateGeometry_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663552);
			VolumetricLightBeam.NativeMethodInfoPtr_UpdateAfterManualPropertyChange_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663553);
			VolumetricLightBeam.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663554);
			VolumetricLightBeam.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663555);
			VolumetricLightBeam.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663556);
			VolumetricLightBeam.NativeMethodInfoPtr_StartPlaytimeUpdateIfNeeded_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663557);
			VolumetricLightBeam.NativeMethodInfoPtr_CoPlaytimeUpdate_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663558);
			VolumetricLightBeam.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663559);
			VolumetricLightBeam.NativeMethodInfoPtr_DestroyBeam_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663560);
			VolumetricLightBeam.NativeMethodInfoPtr_AssignPropertiesFromSpotLight_Private_Void_Light_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663561);
			VolumetricLightBeam.NativeMethodInfoPtr_ClampProperties_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663562);
			VolumetricLightBeam.NativeMethodInfoPtr_ValidateProperties_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663563);
			VolumetricLightBeam.NativeMethodInfoPtr_HandleBackwardCompatibility_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663564);
			VolumetricLightBeam.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, 100663565);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00002F80 File Offset: 0x00001180
		public VolumetricLightBeam(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060002DB RID: 731 RVA: 0x0000D86C File Offset: 0x0000BA6C
		// (set) Token: 0x060002DC RID: 732 RVA: 0x0000D894 File Offset: 0x0000BA94
		public unsafe bool colorFromLight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_colorFromLight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_colorFromLight)) = value;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060002DD RID: 733 RVA: 0x0000D8B8 File Offset: 0x0000BAB8
		// (set) Token: 0x060002DE RID: 734 RVA: 0x0000D8E0 File Offset: 0x0000BAE0
		public unsafe ColorMode colorMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_colorMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_colorMode)) = value;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060002DF RID: 735 RVA: 0x0000D904 File Offset: 0x0000BB04
		// (set) Token: 0x060002E0 RID: 736 RVA: 0x0000D92C File Offset: 0x0000BB2C
		public unsafe Color color
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_color);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_color)) = value;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x0000D950 File Offset: 0x0000BB50
		// (set) Token: 0x060002E2 RID: 738 RVA: 0x0000D984 File Offset: 0x0000BB84
		public unsafe Gradient colorGradient
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_colorGradient);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Gradient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_colorGradient), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x0000D9AC File Offset: 0x0000BBAC
		// (set) Token: 0x060002E4 RID: 740 RVA: 0x0000D9D4 File Offset: 0x0000BBD4
		public unsafe bool intensityFromLight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_intensityFromLight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_intensityFromLight)) = value;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x0000D9F8 File Offset: 0x0000BBF8
		// (set) Token: 0x060002E6 RID: 742 RVA: 0x0000DA20 File Offset: 0x0000BC20
		public unsafe bool intensityModeAdvanced
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_intensityModeAdvanced);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_intensityModeAdvanced)) = value;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x0000DA44 File Offset: 0x0000BC44
		// (set) Token: 0x060002E8 RID: 744 RVA: 0x0000DA6C File Offset: 0x0000BC6C
		public unsafe float intensityInside
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_intensityInside);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_intensityInside)) = value;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x0000DA90 File Offset: 0x0000BC90
		// (set) Token: 0x060002EA RID: 746 RVA: 0x0000DAB8 File Offset: 0x0000BCB8
		public unsafe float intensityOutside
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_intensityOutside);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_intensityOutside)) = value;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060002EB RID: 747 RVA: 0x0000DADC File Offset: 0x0000BCDC
		// (set) Token: 0x060002EC RID: 748 RVA: 0x0000DB04 File Offset: 0x0000BD04
		public unsafe BlendingMode blendingMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_blendingMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_blendingMode)) = value;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060002ED RID: 749 RVA: 0x0000DB28 File Offset: 0x0000BD28
		// (set) Token: 0x060002EE RID: 750 RVA: 0x0000DB50 File Offset: 0x0000BD50
		public unsafe bool spotAngleFromLight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_spotAngleFromLight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_spotAngleFromLight)) = value;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060002EF RID: 751 RVA: 0x0000DB74 File Offset: 0x0000BD74
		// (set) Token: 0x060002F0 RID: 752 RVA: 0x0000DB9C File Offset: 0x0000BD9C
		public unsafe float spotAngle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_spotAngle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_spotAngle)) = value;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x0000DBC0 File Offset: 0x0000BDC0
		// (set) Token: 0x060002F2 RID: 754 RVA: 0x0000DBE8 File Offset: 0x0000BDE8
		public unsafe float coneRadiusStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_coneRadiusStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_coneRadiusStart)) = value;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x0000DC0C File Offset: 0x0000BE0C
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x0000DC34 File Offset: 0x0000BE34
		public unsafe MeshType geomMeshType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_geomMeshType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_geomMeshType)) = value;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x0000DC58 File Offset: 0x0000BE58
		// (set) Token: 0x060002F6 RID: 758 RVA: 0x0000DC80 File Offset: 0x0000BE80
		public unsafe int geomCustomSides
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_geomCustomSides);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_geomCustomSides)) = value;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x0000DCA4 File Offset: 0x0000BEA4
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x0000DCCC File Offset: 0x0000BECC
		public unsafe int geomCustomSegments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_geomCustomSegments);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_geomCustomSegments)) = value;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x0000DCF0 File Offset: 0x0000BEF0
		// (set) Token: 0x060002FA RID: 762 RVA: 0x0000DD18 File Offset: 0x0000BF18
		public unsafe bool geomCap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_geomCap);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_geomCap)) = value;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060002FB RID: 763 RVA: 0x0000DD3C File Offset: 0x0000BF3C
		// (set) Token: 0x060002FC RID: 764 RVA: 0x0000DD64 File Offset: 0x0000BF64
		public unsafe bool fallOffEndFromLight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_fallOffEndFromLight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_fallOffEndFromLight)) = value;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060002FD RID: 765 RVA: 0x0000DD88 File Offset: 0x0000BF88
		// (set) Token: 0x060002FE RID: 766 RVA: 0x0000DDB0 File Offset: 0x0000BFB0
		public unsafe AttenuationEquation attenuationEquation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_attenuationEquation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_attenuationEquation)) = value;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060002FF RID: 767 RVA: 0x0000DDD4 File Offset: 0x0000BFD4
		// (set) Token: 0x06000300 RID: 768 RVA: 0x0000DDFC File Offset: 0x0000BFFC
		public unsafe float attenuationCustomBlending
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_attenuationCustomBlending);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_attenuationCustomBlending)) = value;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000301 RID: 769 RVA: 0x0000DE20 File Offset: 0x0000C020
		// (set) Token: 0x06000302 RID: 770 RVA: 0x0000DE48 File Offset: 0x0000C048
		public unsafe float fallOffStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_fallOffStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_fallOffStart)) = value;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000303 RID: 771 RVA: 0x0000DE6C File Offset: 0x0000C06C
		// (set) Token: 0x06000304 RID: 772 RVA: 0x0000DE94 File Offset: 0x0000C094
		public unsafe float fallOffEnd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_fallOffEnd);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_fallOffEnd)) = value;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000305 RID: 773 RVA: 0x0000DEB8 File Offset: 0x0000C0B8
		// (set) Token: 0x06000306 RID: 774 RVA: 0x0000DEE0 File Offset: 0x0000C0E0
		public unsafe float depthBlendDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_depthBlendDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_depthBlendDistance)) = value;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0000DF04 File Offset: 0x0000C104
		// (set) Token: 0x06000308 RID: 776 RVA: 0x0000DF2C File Offset: 0x0000C12C
		public unsafe float cameraClippingDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_cameraClippingDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_cameraClippingDistance)) = value;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0000DF50 File Offset: 0x0000C150
		// (set) Token: 0x0600030A RID: 778 RVA: 0x0000DF78 File Offset: 0x0000C178
		public unsafe float glareFrontal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_glareFrontal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_glareFrontal)) = value;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600030B RID: 779 RVA: 0x0000DF9C File Offset: 0x0000C19C
		// (set) Token: 0x0600030C RID: 780 RVA: 0x0000DFC4 File Offset: 0x0000C1C4
		public unsafe float glareBehind
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_glareBehind);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_glareBehind)) = value;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600030D RID: 781 RVA: 0x0000DFE8 File Offset: 0x0000C1E8
		// (set) Token: 0x0600030E RID: 782 RVA: 0x0000E010 File Offset: 0x0000C210
		public unsafe float fresnelPow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_fresnelPow);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_fresnelPow)) = value;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600030F RID: 783 RVA: 0x0000E034 File Offset: 0x0000C234
		// (set) Token: 0x06000310 RID: 784 RVA: 0x0000E05C File Offset: 0x0000C25C
		public unsafe NoiseMode noiseMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_noiseMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_noiseMode)) = value;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000311 RID: 785 RVA: 0x0000E080 File Offset: 0x0000C280
		// (set) Token: 0x06000312 RID: 786 RVA: 0x0000E0A8 File Offset: 0x0000C2A8
		public unsafe bool _DEPRECATED_NoiseEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr__DEPRECATED_NoiseEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr__DEPRECATED_NoiseEnabled)) = value;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000313 RID: 787 RVA: 0x0000E0CC File Offset: 0x0000C2CC
		// (set) Token: 0x06000314 RID: 788 RVA: 0x0000E0F4 File Offset: 0x0000C2F4
		public unsafe float noiseIntensity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_noiseIntensity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_noiseIntensity)) = value;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000315 RID: 789 RVA: 0x0000E118 File Offset: 0x0000C318
		// (set) Token: 0x06000316 RID: 790 RVA: 0x0000E140 File Offset: 0x0000C340
		public unsafe bool noiseScaleUseGlobal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_noiseScaleUseGlobal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_noiseScaleUseGlobal)) = value;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000317 RID: 791 RVA: 0x0000E164 File Offset: 0x0000C364
		// (set) Token: 0x06000318 RID: 792 RVA: 0x0000E18C File Offset: 0x0000C38C
		public unsafe float noiseScaleLocal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_noiseScaleLocal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_noiseScaleLocal)) = value;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000319 RID: 793 RVA: 0x0000E1B0 File Offset: 0x0000C3B0
		// (set) Token: 0x0600031A RID: 794 RVA: 0x0000E1D8 File Offset: 0x0000C3D8
		public unsafe bool noiseVelocityUseGlobal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_noiseVelocityUseGlobal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_noiseVelocityUseGlobal)) = value;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600031B RID: 795 RVA: 0x0000E1FC File Offset: 0x0000C3FC
		// (set) Token: 0x0600031C RID: 796 RVA: 0x0000E224 File Offset: 0x0000C424
		public unsafe Vector3 noiseVelocityLocal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_noiseVelocityLocal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_noiseVelocityLocal)) = value;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600031D RID: 797 RVA: 0x0000E248 File Offset: 0x0000C448
		// (set) Token: 0x0600031E RID: 798 RVA: 0x0000E270 File Offset: 0x0000C470
		public unsafe float fadeOutBegin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_fadeOutBegin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_fadeOutBegin)) = value;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600031F RID: 799 RVA: 0x0000E294 File Offset: 0x0000C494
		// (set) Token: 0x06000320 RID: 800 RVA: 0x0000E2BC File Offset: 0x0000C4BC
		public unsafe float fadeOutEnd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_fadeOutEnd);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_fadeOutEnd)) = value;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000321 RID: 801 RVA: 0x0000E2E0 File Offset: 0x0000C4E0
		// (set) Token: 0x06000322 RID: 802 RVA: 0x0000E308 File Offset: 0x0000C508
		public unsafe int pluginVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_pluginVersion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_pluginVersion)) = value;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000323 RID: 803 RVA: 0x0000E32C File Offset: 0x0000C52C
		// (set) Token: 0x06000324 RID: 804 RVA: 0x0000E354 File Offset: 0x0000C554
		public unsafe bool _TrackChangesDuringPlaytime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr__TrackChangesDuringPlaytime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr__TrackChangesDuringPlaytime)) = value;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000325 RID: 805 RVA: 0x0000E378 File Offset: 0x0000C578
		// (set) Token: 0x06000326 RID: 806 RVA: 0x0000E3A0 File Offset: 0x0000C5A0
		public unsafe int _SortingLayerID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr__SortingLayerID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr__SortingLayerID)) = value;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000327 RID: 807 RVA: 0x0000E3C4 File Offset: 0x0000C5C4
		// (set) Token: 0x06000328 RID: 808 RVA: 0x0000E3EC File Offset: 0x0000C5EC
		public unsafe int _SortingOrder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr__SortingOrder);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr__SortingOrder)) = value;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000329 RID: 809 RVA: 0x0000E410 File Offset: 0x0000C610
		// (set) Token: 0x0600032A RID: 810 RVA: 0x0000E438 File Offset: 0x0000C638
		public unsafe uint field_Private_UInt32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_field_Private_UInt32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_field_Private_UInt32_0)) = value;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600032B RID: 811 RVA: 0x0000E45C File Offset: 0x0000C65C
		// (set) Token: 0x0600032C RID: 812 RVA: 0x0000E490 File Offset: 0x0000C690
		public unsafe BeamGeometry m_BeamGeom
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_m_BeamGeom);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BeamGeometry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_m_BeamGeom), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x0600032D RID: 813 RVA: 0x0000E4B8 File Offset: 0x0000C6B8
		// (set) Token: 0x0600032E RID: 814 RVA: 0x0000E4EC File Offset: 0x0000C6EC
		public unsafe Coroutine m_CoPlaytimeUpdate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_m_CoPlaytimeUpdate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Coroutine>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr_m_CoPlaytimeUpdate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600032F RID: 815 RVA: 0x0000E514 File Offset: 0x0000C714
		// (set) Token: 0x06000330 RID: 816 RVA: 0x0000E548 File Offset: 0x0000C748
		public unsafe Light _CachedLight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr__CachedLight);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Light>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam.NativeFieldInfoPtr__CachedLight), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001E5 RID: 485
		private static readonly IntPtr NativeFieldInfoPtr_colorFromLight;

		// Token: 0x040001E6 RID: 486
		private static readonly IntPtr NativeFieldInfoPtr_colorMode;

		// Token: 0x040001E7 RID: 487
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x040001E8 RID: 488
		private static readonly IntPtr NativeFieldInfoPtr_colorGradient;

		// Token: 0x040001E9 RID: 489
		private static readonly IntPtr NativeFieldInfoPtr_intensityFromLight;

		// Token: 0x040001EA RID: 490
		private static readonly IntPtr NativeFieldInfoPtr_intensityModeAdvanced;

		// Token: 0x040001EB RID: 491
		private static readonly IntPtr NativeFieldInfoPtr_intensityInside;

		// Token: 0x040001EC RID: 492
		private static readonly IntPtr NativeFieldInfoPtr_intensityOutside;

		// Token: 0x040001ED RID: 493
		private static readonly IntPtr NativeFieldInfoPtr_blendingMode;

		// Token: 0x040001EE RID: 494
		private static readonly IntPtr NativeFieldInfoPtr_spotAngleFromLight;

		// Token: 0x040001EF RID: 495
		private static readonly IntPtr NativeFieldInfoPtr_spotAngle;

		// Token: 0x040001F0 RID: 496
		private static readonly IntPtr NativeFieldInfoPtr_coneRadiusStart;

		// Token: 0x040001F1 RID: 497
		private static readonly IntPtr NativeFieldInfoPtr_geomMeshType;

		// Token: 0x040001F2 RID: 498
		private static readonly IntPtr NativeFieldInfoPtr_geomCustomSides;

		// Token: 0x040001F3 RID: 499
		private static readonly IntPtr NativeFieldInfoPtr_geomCustomSegments;

		// Token: 0x040001F4 RID: 500
		private static readonly IntPtr NativeFieldInfoPtr_geomCap;

		// Token: 0x040001F5 RID: 501
		private static readonly IntPtr NativeFieldInfoPtr_fallOffEndFromLight;

		// Token: 0x040001F6 RID: 502
		private static readonly IntPtr NativeFieldInfoPtr_attenuationEquation;

		// Token: 0x040001F7 RID: 503
		private static readonly IntPtr NativeFieldInfoPtr_attenuationCustomBlending;

		// Token: 0x040001F8 RID: 504
		private static readonly IntPtr NativeFieldInfoPtr_fallOffStart;

		// Token: 0x040001F9 RID: 505
		private static readonly IntPtr NativeFieldInfoPtr_fallOffEnd;

		// Token: 0x040001FA RID: 506
		private static readonly IntPtr NativeFieldInfoPtr_depthBlendDistance;

		// Token: 0x040001FB RID: 507
		private static readonly IntPtr NativeFieldInfoPtr_cameraClippingDistance;

		// Token: 0x040001FC RID: 508
		private static readonly IntPtr NativeFieldInfoPtr_glareFrontal;

		// Token: 0x040001FD RID: 509
		private static readonly IntPtr NativeFieldInfoPtr_glareBehind;

		// Token: 0x040001FE RID: 510
		private static readonly IntPtr NativeFieldInfoPtr_fresnelPow;

		// Token: 0x040001FF RID: 511
		private static readonly IntPtr NativeFieldInfoPtr_noiseMode;

		// Token: 0x04000200 RID: 512
		private static readonly IntPtr NativeFieldInfoPtr__DEPRECATED_NoiseEnabled;

		// Token: 0x04000201 RID: 513
		private static readonly IntPtr NativeFieldInfoPtr_noiseIntensity;

		// Token: 0x04000202 RID: 514
		private static readonly IntPtr NativeFieldInfoPtr_noiseScaleUseGlobal;

		// Token: 0x04000203 RID: 515
		private static readonly IntPtr NativeFieldInfoPtr_noiseScaleLocal;

		// Token: 0x04000204 RID: 516
		private static readonly IntPtr NativeFieldInfoPtr_noiseVelocityUseGlobal;

		// Token: 0x04000205 RID: 517
		private static readonly IntPtr NativeFieldInfoPtr_noiseVelocityLocal;

		// Token: 0x04000206 RID: 518
		private static readonly IntPtr NativeFieldInfoPtr_fadeOutBegin;

		// Token: 0x04000207 RID: 519
		private static readonly IntPtr NativeFieldInfoPtr_fadeOutEnd;

		// Token: 0x04000208 RID: 520
		private static readonly IntPtr NativeFieldInfoPtr_pluginVersion;

		// Token: 0x04000209 RID: 521
		private static readonly IntPtr NativeFieldInfoPtr__TrackChangesDuringPlaytime;

		// Token: 0x0400020A RID: 522
		private static readonly IntPtr NativeFieldInfoPtr__SortingLayerID;

		// Token: 0x0400020B RID: 523
		private static readonly IntPtr NativeFieldInfoPtr__SortingOrder;

		// Token: 0x0400020C RID: 524
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_UInt32_0;

		// Token: 0x0400020D RID: 525
		private static readonly IntPtr NativeFieldInfoPtr_m_BeamGeom;

		// Token: 0x0400020E RID: 526
		private static readonly IntPtr NativeFieldInfoPtr_m_CoPlaytimeUpdate;

		// Token: 0x0400020F RID: 527
		private static readonly IntPtr NativeFieldInfoPtr__CachedLight;

		// Token: 0x04000210 RID: 528
		private static readonly IntPtr NativeMethodInfoPtr_get_alphaInside_Public_get_Single_0;

		// Token: 0x04000211 RID: 529
		private static readonly IntPtr NativeMethodInfoPtr_set_alphaInside_Public_set_Void_Single_0;

		// Token: 0x04000212 RID: 530
		private static readonly IntPtr NativeMethodInfoPtr_get_alphaOutside_Public_get_Single_0;

		// Token: 0x04000213 RID: 531
		private static readonly IntPtr NativeMethodInfoPtr_set_alphaOutside_Public_set_Void_Single_0;

		// Token: 0x04000214 RID: 532
		private static readonly IntPtr NativeMethodInfoPtr_get_intensityGlobal_Public_get_Single_0;

		// Token: 0x04000215 RID: 533
		private static readonly IntPtr NativeMethodInfoPtr_set_intensityGlobal_Public_set_Void_Single_0;

		// Token: 0x04000216 RID: 534
		private static readonly IntPtr NativeMethodInfoPtr_get_coneAngle_Public_get_Single_0;

		// Token: 0x04000217 RID: 535
		private static readonly IntPtr NativeMethodInfoPtr_get_coneRadiusEnd_Public_get_Single_0;

		// Token: 0x04000218 RID: 536
		private static readonly IntPtr NativeMethodInfoPtr_get_coneVolume_Public_get_Single_0;

		// Token: 0x04000219 RID: 537
		private static readonly IntPtr NativeMethodInfoPtr_get_coneApexOffsetZ_Public_get_Single_0;

		// Token: 0x0400021A RID: 538
		private static readonly IntPtr NativeMethodInfoPtr_get_geomSides_Public_get_Int32_0;

		// Token: 0x0400021B RID: 539
		private static readonly IntPtr NativeMethodInfoPtr_set_geomSides_Public_set_Void_Int32_0;

		// Token: 0x0400021C RID: 540
		private static readonly IntPtr NativeMethodInfoPtr_get_geomSegments_Public_get_Int32_0;

		// Token: 0x0400021D RID: 541
		private static readonly IntPtr NativeMethodInfoPtr_set_geomSegments_Public_set_Void_Int32_0;

		// Token: 0x0400021E RID: 542
		private static readonly IntPtr NativeMethodInfoPtr_get_fadeEndFromLight_Public_get_Boolean_0;

		// Token: 0x0400021F RID: 543
		private static readonly IntPtr NativeMethodInfoPtr_set_fadeEndFromLight_Public_set_Void_Boolean_0;

		// Token: 0x04000220 RID: 544
		private static readonly IntPtr NativeMethodInfoPtr_get_attenuationLerpLinearQuad_Public_get_Single_0;

		// Token: 0x04000221 RID: 545
		private static readonly IntPtr NativeMethodInfoPtr_get_fadeStart_Public_get_Single_0;

		// Token: 0x04000222 RID: 546
		private static readonly IntPtr NativeMethodInfoPtr_set_fadeStart_Public_set_Void_Single_0;

		// Token: 0x04000223 RID: 547
		private static readonly IntPtr NativeMethodInfoPtr_get_fadeEnd_Public_get_Single_0;

		// Token: 0x04000224 RID: 548
		private static readonly IntPtr NativeMethodInfoPtr_set_fadeEnd_Public_set_Void_Single_0;

		// Token: 0x04000225 RID: 549
		private static readonly IntPtr NativeMethodInfoPtr_get_isNoiseEnabled_Public_get_Boolean_0;

		// Token: 0x04000226 RID: 550
		private static readonly IntPtr NativeMethodInfoPtr_get_noiseEnabled_Public_get_Boolean_0;

		// Token: 0x04000227 RID: 551
		private static readonly IntPtr NativeMethodInfoPtr_set_noiseEnabled_Public_set_Void_Boolean_0;

		// Token: 0x04000228 RID: 552
		private static readonly IntPtr NativeMethodInfoPtr_get_isFadeOutEnabled_Public_get_Boolean_0;

		// Token: 0x04000229 RID: 553
		private static readonly IntPtr NativeMethodInfoPtr_get_sortingLayerID_Public_get_Int32_0;

		// Token: 0x0400022A RID: 554
		private static readonly IntPtr NativeMethodInfoPtr_set_sortingLayerID_Public_set_Void_Int32_0;

		// Token: 0x0400022B RID: 555
		private static readonly IntPtr NativeMethodInfoPtr_get_sortingLayerName_Public_get_String_0;

		// Token: 0x0400022C RID: 556
		private static readonly IntPtr NativeMethodInfoPtr_set_sortingLayerName_Public_set_Void_String_0;

		// Token: 0x0400022D RID: 557
		private static readonly IntPtr NativeMethodInfoPtr_get_sortingOrder_Public_get_Int32_0;

		// Token: 0x0400022E RID: 558
		private static readonly IntPtr NativeMethodInfoPtr_set_sortingOrder_Public_set_Void_Int32_0;

		// Token: 0x0400022F RID: 559
		private static readonly IntPtr NativeMethodInfoPtr_get_trackChangesDuringPlaytime_Public_get_Boolean_0;

		// Token: 0x04000230 RID: 560
		private static readonly IntPtr NativeMethodInfoPtr_set_trackChangesDuringPlaytime_Public_set_Void_Boolean_0;

		// Token: 0x04000231 RID: 561
		private static readonly IntPtr NativeMethodInfoPtr_get_isCurrentlyTrackingChanges_Public_get_Boolean_0;

		// Token: 0x04000232 RID: 562
		private static readonly IntPtr NativeMethodInfoPtr_get_hasGeometry_Public_get_Boolean_0;

		// Token: 0x04000233 RID: 563
		private static readonly IntPtr NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0;

		// Token: 0x04000234 RID: 564
		private static readonly IntPtr NativeMethodInfoPtr_SetDynamicOcclusion_Public_Void_DynamicOcclusion_0;

		// Token: 0x04000235 RID: 565
		private static readonly IntPtr NativeMethodInfoPtr_IsColliderHiddenByDynamicOccluder_Public_Boolean_Collider_0;

		// Token: 0x04000236 RID: 566
		private static readonly IntPtr NativeMethodInfoPtr_get_blendingModeAsInt_Public_get_Int32_0;

		// Token: 0x04000237 RID: 567
		private static readonly IntPtr NativeMethodInfoPtr_get__INTERNAL_InstancedMaterialGroupID_Public_get_UInt32_0;

		// Token: 0x04000238 RID: 568
		private static readonly IntPtr NativeMethodInfoPtr_set__INTERNAL_InstancedMaterialGroupID_Protected_set_Void_UInt32_0;

		// Token: 0x04000239 RID: 569
		private static readonly IntPtr NativeMethodInfoPtr_get_meshStats_Public_get_String_0;

		// Token: 0x0400023A RID: 570
		private static readonly IntPtr NativeMethodInfoPtr_get_meshVerticesCount_Public_get_Int32_0;

		// Token: 0x0400023B RID: 571
		private static readonly IntPtr NativeMethodInfoPtr_get_meshTrianglesCount_Public_get_Int32_0;

		// Token: 0x0400023C RID: 572
		private static readonly IntPtr NativeMethodInfoPtr_get_lightSpotAttached_Private_get_Light_0;

		// Token: 0x0400023D RID: 573
		private static readonly IntPtr NativeMethodInfoPtr_GetInsideBeamFactor_Public_Single_Vector3_0;

		// Token: 0x0400023E RID: 574
		private static readonly IntPtr NativeMethodInfoPtr_GetInsideBeamFactorFromObjectSpacePos_Public_Single_Vector3_0;

		// Token: 0x0400023F RID: 575
		private static readonly IntPtr NativeMethodInfoPtr_Generate_Public_Void_0;

		// Token: 0x04000240 RID: 576
		private static readonly IntPtr NativeMethodInfoPtr_GenerateGeometry_Public_Virtual_New_Void_0;

		// Token: 0x04000241 RID: 577
		private static readonly IntPtr NativeMethodInfoPtr_UpdateAfterManualPropertyChange_Public_Virtual_New_Void_0;

		// Token: 0x04000242 RID: 578
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04000243 RID: 579
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04000244 RID: 580
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04000245 RID: 581
		private static readonly IntPtr NativeMethodInfoPtr_StartPlaytimeUpdateIfNeeded_Private_Void_0;

		// Token: 0x04000246 RID: 582
		private static readonly IntPtr NativeMethodInfoPtr_CoPlaytimeUpdate_Private_IEnumerator_0;

		// Token: 0x04000247 RID: 583
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04000248 RID: 584
		private static readonly IntPtr NativeMethodInfoPtr_DestroyBeam_Private_Void_0;

		// Token: 0x04000249 RID: 585
		private static readonly IntPtr NativeMethodInfoPtr_AssignPropertiesFromSpotLight_Private_Void_Light_0;

		// Token: 0x0400024A RID: 586
		private static readonly IntPtr NativeMethodInfoPtr_ClampProperties_Private_Void_0;

		// Token: 0x0400024B RID: 587
		private static readonly IntPtr NativeMethodInfoPtr_ValidateProperties_Private_Void_0;

		// Token: 0x0400024C RID: 588
		private static readonly IntPtr NativeMethodInfoPtr_HandleBackwardCompatibility_Private_Void_Int32_Int32_0;

		// Token: 0x0400024D RID: 589
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000034 RID: 52
		[ObfuscatedName("VLB.VolumetricLightBeam/<CoPlaytimeUpdate>d__126")]
		public sealed class _CoPlaytimeUpdate_d__126 : global::Il2CppSystem.Object
		{
			// Token: 0x06000331 RID: 817 RVA: 0x0000E570 File Offset: 0x0000C770
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _CoPlaytimeUpdate_d__126(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VolumetricLightBeam._CoPlaytimeUpdate_d__126>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam._CoPlaytimeUpdate_d__126.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000332 RID: 818 RVA: 0x0000E5D0 File Offset: 0x0000C7D0
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam._CoPlaytimeUpdate_d__126.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000333 RID: 819 RVA: 0x0000E614 File Offset: 0x0000C814
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031458, XrefRangeEnd = 1031460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam._CoPlaytimeUpdate_d__126.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700013D RID: 317
			// (get) Token: 0x06000334 RID: 820 RVA: 0x0000E664 File Offset: 0x0000C864
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam._CoPlaytimeUpdate_d__126.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000335 RID: 821 RVA: 0x0000E6BC File Offset: 0x0000C8BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031460, XrefRangeEnd = 1031466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam._CoPlaytimeUpdate_d__126.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700013E RID: 318
			// (get) Token: 0x06000336 RID: 822 RVA: 0x0000E700 File Offset: 0x0000C900
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumetricLightBeam._CoPlaytimeUpdate_d__126.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000337 RID: 823 RVA: 0x0000E758 File Offset: 0x0000C958
			// Note: this type is marked as 'beforefieldinit'.
			static _CoPlaytimeUpdate_d__126()
			{
				Il2CppClassPointerStore<VolumetricLightBeam._CoPlaytimeUpdate_d__126>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VolumetricLightBeam>.NativeClassPtr, "<CoPlaytimeUpdate>d__126");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VolumetricLightBeam._CoPlaytimeUpdate_d__126>.NativeClassPtr);
				VolumetricLightBeam._CoPlaytimeUpdate_d__126.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam._CoPlaytimeUpdate_d__126>.NativeClassPtr, "<>1__state");
				VolumetricLightBeam._CoPlaytimeUpdate_d__126.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam._CoPlaytimeUpdate_d__126>.NativeClassPtr, "<>2__current");
				VolumetricLightBeam._CoPlaytimeUpdate_d__126.NativeFieldInfoPtr_field_Public_VolumetricLightBeam_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumetricLightBeam._CoPlaytimeUpdate_d__126>.NativeClassPtr, "<>4__this");
				VolumetricLightBeam._CoPlaytimeUpdate_d__126.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam._CoPlaytimeUpdate_d__126>.NativeClassPtr, 100663566);
				VolumetricLightBeam._CoPlaytimeUpdate_d__126.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam._CoPlaytimeUpdate_d__126>.NativeClassPtr, 100663567);
				VolumetricLightBeam._CoPlaytimeUpdate_d__126.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam._CoPlaytimeUpdate_d__126>.NativeClassPtr, 100663568);
				VolumetricLightBeam._CoPlaytimeUpdate_d__126.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam._CoPlaytimeUpdate_d__126>.NativeClassPtr, 100663569);
				VolumetricLightBeam._CoPlaytimeUpdate_d__126.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam._CoPlaytimeUpdate_d__126>.NativeClassPtr, 100663570);
				VolumetricLightBeam._CoPlaytimeUpdate_d__126.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumetricLightBeam._CoPlaytimeUpdate_d__126>.NativeClassPtr, 100663571);
			}

			// Token: 0x06000338 RID: 824 RVA: 0x000027A0 File Offset: 0x000009A0
			public _CoPlaytimeUpdate_d__126(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700013A RID: 314
			// (get) Token: 0x06000339 RID: 825 RVA: 0x0000E838 File Offset: 0x0000CA38
			// (set) Token: 0x0600033A RID: 826 RVA: 0x0000E860 File Offset: 0x0000CA60
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam._CoPlaytimeUpdate_d__126.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam._CoPlaytimeUpdate_d__126.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700013B RID: 315
			// (get) Token: 0x0600033B RID: 827 RVA: 0x0000E884 File Offset: 0x0000CA84
			// (set) Token: 0x0600033C RID: 828 RVA: 0x0000E8B8 File Offset: 0x0000CAB8
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam._CoPlaytimeUpdate_d__126.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam._CoPlaytimeUpdate_d__126.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700013C RID: 316
			// (get) Token: 0x0600033D RID: 829 RVA: 0x0000E8E0 File Offset: 0x0000CAE0
			// (set) Token: 0x0600033E RID: 830 RVA: 0x0000E914 File Offset: 0x0000CB14
			public unsafe VolumetricLightBeam field_Public_VolumetricLightBeam_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam._CoPlaytimeUpdate_d__126.NativeFieldInfoPtr_field_Public_VolumetricLightBeam_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VolumetricLightBeam>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumetricLightBeam._CoPlaytimeUpdate_d__126.NativeFieldInfoPtr_field_Public_VolumetricLightBeam_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400024E RID: 590
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400024F RID: 591
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x04000250 RID: 592
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VolumetricLightBeam_0;

			// Token: 0x04000251 RID: 593
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000252 RID: 594
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000253 RID: 595
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000254 RID: 596
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000255 RID: 597
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000256 RID: 598
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
