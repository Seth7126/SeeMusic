using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000028 RID: 40
	public class ProbeVolumeDebug : Object
	{
		// Token: 0x0600022F RID: 559 RVA: 0x0000B9C0 File Offset: 0x00009BC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923527, XrefRangeEnd = 923528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProbeVolumeDebug()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeVolumeDebug>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumeDebug.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000BA0C File Offset: 0x00009C0C
		// Note: this type is marked as 'beforefieldinit'.
		static ProbeVolumeDebug()
		{
			Il2CppClassPointerStore<ProbeVolumeDebug>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering", "ProbeVolumeDebug");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeVolumeDebug>.NativeClassPtr);
			ProbeVolumeDebug.NativeFieldInfoPtr_drawProbes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeDebug>.NativeClassPtr, "drawProbes");
			ProbeVolumeDebug.NativeFieldInfoPtr_drawBricks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeDebug>.NativeClassPtr, "drawBricks");
			ProbeVolumeDebug.NativeFieldInfoPtr_drawCells = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeDebug>.NativeClassPtr, "drawCells");
			ProbeVolumeDebug.NativeFieldInfoPtr_realtimeSubdivision = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeDebug>.NativeClassPtr, "realtimeSubdivision");
			ProbeVolumeDebug.NativeFieldInfoPtr_subdivisionCellUpdatePerFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeDebug>.NativeClassPtr, "subdivisionCellUpdatePerFrame");
			ProbeVolumeDebug.NativeFieldInfoPtr_subdivisionDelayInSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeDebug>.NativeClassPtr, "subdivisionDelayInSeconds");
			ProbeVolumeDebug.NativeFieldInfoPtr_probeShading = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeDebug>.NativeClassPtr, "probeShading");
			ProbeVolumeDebug.NativeFieldInfoPtr_probeSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeDebug>.NativeClassPtr, "probeSize");
			ProbeVolumeDebug.NativeFieldInfoPtr_subdivisionViewCullingDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeDebug>.NativeClassPtr, "subdivisionViewCullingDistance");
			ProbeVolumeDebug.NativeFieldInfoPtr_probeCullingDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeDebug>.NativeClassPtr, "probeCullingDistance");
			ProbeVolumeDebug.NativeFieldInfoPtr_maxSubdivToVisualize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeDebug>.NativeClassPtr, "maxSubdivToVisualize");
			ProbeVolumeDebug.NativeFieldInfoPtr_exposureCompensation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeDebug>.NativeClassPtr, "exposureCompensation");
			ProbeVolumeDebug.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumeDebug>.NativeClassPtr, 100663496);
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public ProbeVolumeDebug(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000232 RID: 562 RVA: 0x0000BB40 File Offset: 0x00009D40
		// (set) Token: 0x06000233 RID: 563 RVA: 0x0000BB68 File Offset: 0x00009D68
		public unsafe bool drawProbes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_drawProbes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_drawProbes)) = value;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000234 RID: 564 RVA: 0x0000BB8C File Offset: 0x00009D8C
		// (set) Token: 0x06000235 RID: 565 RVA: 0x0000BBB4 File Offset: 0x00009DB4
		public unsafe bool drawBricks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_drawBricks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_drawBricks)) = value;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000236 RID: 566 RVA: 0x0000BBD8 File Offset: 0x00009DD8
		// (set) Token: 0x06000237 RID: 567 RVA: 0x0000BC00 File Offset: 0x00009E00
		public unsafe bool drawCells
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_drawCells);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_drawCells)) = value;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000238 RID: 568 RVA: 0x0000BC24 File Offset: 0x00009E24
		// (set) Token: 0x06000239 RID: 569 RVA: 0x0000BC4C File Offset: 0x00009E4C
		public unsafe bool realtimeSubdivision
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_realtimeSubdivision);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_realtimeSubdivision)) = value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600023A RID: 570 RVA: 0x0000BC70 File Offset: 0x00009E70
		// (set) Token: 0x0600023B RID: 571 RVA: 0x0000BC98 File Offset: 0x00009E98
		public unsafe int subdivisionCellUpdatePerFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_subdivisionCellUpdatePerFrame);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_subdivisionCellUpdatePerFrame)) = value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600023C RID: 572 RVA: 0x0000BCBC File Offset: 0x00009EBC
		// (set) Token: 0x0600023D RID: 573 RVA: 0x0000BCE4 File Offset: 0x00009EE4
		public unsafe float subdivisionDelayInSeconds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_subdivisionDelayInSeconds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_subdivisionDelayInSeconds)) = value;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600023E RID: 574 RVA: 0x0000BD08 File Offset: 0x00009F08
		// (set) Token: 0x0600023F RID: 575 RVA: 0x0000BD30 File Offset: 0x00009F30
		public unsafe DebugProbeShadingMode probeShading
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_probeShading);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_probeShading)) = value;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000240 RID: 576 RVA: 0x0000BD54 File Offset: 0x00009F54
		// (set) Token: 0x06000241 RID: 577 RVA: 0x0000BD7C File Offset: 0x00009F7C
		public unsafe float probeSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_probeSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_probeSize)) = value;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000242 RID: 578 RVA: 0x0000BDA0 File Offset: 0x00009FA0
		// (set) Token: 0x06000243 RID: 579 RVA: 0x0000BDC8 File Offset: 0x00009FC8
		public unsafe float subdivisionViewCullingDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_subdivisionViewCullingDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_subdivisionViewCullingDistance)) = value;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000244 RID: 580 RVA: 0x0000BDEC File Offset: 0x00009FEC
		// (set) Token: 0x06000245 RID: 581 RVA: 0x0000BE14 File Offset: 0x0000A014
		public unsafe float probeCullingDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_probeCullingDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_probeCullingDistance)) = value;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000246 RID: 582 RVA: 0x0000BE38 File Offset: 0x0000A038
		// (set) Token: 0x06000247 RID: 583 RVA: 0x0000BE60 File Offset: 0x0000A060
		public unsafe int maxSubdivToVisualize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_maxSubdivToVisualize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_maxSubdivToVisualize)) = value;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000248 RID: 584 RVA: 0x0000BE84 File Offset: 0x0000A084
		// (set) Token: 0x06000249 RID: 585 RVA: 0x0000BEAC File Offset: 0x0000A0AC
		public unsafe float exposureCompensation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_exposureCompensation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeDebug.NativeFieldInfoPtr_exposureCompensation)) = value;
			}
		}

		// Token: 0x040001B2 RID: 434
		private static readonly IntPtr NativeFieldInfoPtr_drawProbes;

		// Token: 0x040001B3 RID: 435
		private static readonly IntPtr NativeFieldInfoPtr_drawBricks;

		// Token: 0x040001B4 RID: 436
		private static readonly IntPtr NativeFieldInfoPtr_drawCells;

		// Token: 0x040001B5 RID: 437
		private static readonly IntPtr NativeFieldInfoPtr_realtimeSubdivision;

		// Token: 0x040001B6 RID: 438
		private static readonly IntPtr NativeFieldInfoPtr_subdivisionCellUpdatePerFrame;

		// Token: 0x040001B7 RID: 439
		private static readonly IntPtr NativeFieldInfoPtr_subdivisionDelayInSeconds;

		// Token: 0x040001B8 RID: 440
		private static readonly IntPtr NativeFieldInfoPtr_probeShading;

		// Token: 0x040001B9 RID: 441
		private static readonly IntPtr NativeFieldInfoPtr_probeSize;

		// Token: 0x040001BA RID: 442
		private static readonly IntPtr NativeFieldInfoPtr_subdivisionViewCullingDistance;

		// Token: 0x040001BB RID: 443
		private static readonly IntPtr NativeFieldInfoPtr_probeCullingDistance;

		// Token: 0x040001BC RID: 444
		private static readonly IntPtr NativeFieldInfoPtr_maxSubdivToVisualize;

		// Token: 0x040001BD RID: 445
		private static readonly IntPtr NativeFieldInfoPtr_exposureCompensation;

		// Token: 0x040001BE RID: 446
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
