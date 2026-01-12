using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x0200002B RID: 43
	public class ProbeVolume : MonoBehaviour
	{
		// Token: 0x06000259 RID: 601 RVA: 0x0000C2F0 File Offset: 0x0000A4F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923545, XrefRangeEnd = 923547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProbeVolume()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeVolume>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolume.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000C33C File Offset: 0x0000A53C
		// Note: this type is marked as 'beforefieldinit'.
		static ProbeVolume()
		{
			Il2CppClassPointerStore<ProbeVolume>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering", "ProbeVolume");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeVolume>.NativeClassPtr);
			ProbeVolume.NativeFieldInfoPtr_globalVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolume>.NativeClassPtr, "globalVolume");
			ProbeVolume.NativeFieldInfoPtr_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolume>.NativeClassPtr, "size");
			ProbeVolume.NativeFieldInfoPtr_geometryDistanceOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolume>.NativeClassPtr, "geometryDistanceOffset");
			ProbeVolume.NativeFieldInfoPtr_objectLayerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolume>.NativeClassPtr, "objectLayerMask");
			ProbeVolume.NativeFieldInfoPtr_lowestSubdivLevelOverride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolume>.NativeClassPtr, "lowestSubdivLevelOverride");
			ProbeVolume.NativeFieldInfoPtr_highestSubdivLevelOverride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolume>.NativeClassPtr, "highestSubdivLevelOverride");
			ProbeVolume.NativeFieldInfoPtr_overridesSubdivLevels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolume>.NativeClassPtr, "overridesSubdivLevels");
			ProbeVolume.NativeFieldInfoPtr_mightNeedRebaking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolume>.NativeClassPtr, "mightNeedRebaking");
			ProbeVolume.NativeFieldInfoPtr_cachedTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolume>.NativeClassPtr, "cachedTransform");
			ProbeVolume.NativeFieldInfoPtr_cachedHashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolume>.NativeClassPtr, "cachedHashCode");
			ProbeVolume.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolume>.NativeClassPtr, 100663504);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x000022B8 File Offset: 0x000004B8
		public ProbeVolume(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600025C RID: 604 RVA: 0x0000C448 File Offset: 0x0000A648
		// (set) Token: 0x0600025D RID: 605 RVA: 0x0000C470 File Offset: 0x0000A670
		public unsafe bool globalVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolume.NativeFieldInfoPtr_globalVolume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolume.NativeFieldInfoPtr_globalVolume)) = value;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600025E RID: 606 RVA: 0x0000C494 File Offset: 0x0000A694
		// (set) Token: 0x0600025F RID: 607 RVA: 0x0000C4BC File Offset: 0x0000A6BC
		public unsafe Vector3 size
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolume.NativeFieldInfoPtr_size);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolume.NativeFieldInfoPtr_size)) = value;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000260 RID: 608 RVA: 0x0000C4E0 File Offset: 0x0000A6E0
		// (set) Token: 0x06000261 RID: 609 RVA: 0x0000C508 File Offset: 0x0000A708
		public unsafe float geometryDistanceOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolume.NativeFieldInfoPtr_geometryDistanceOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolume.NativeFieldInfoPtr_geometryDistanceOffset)) = value;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000262 RID: 610 RVA: 0x0000C52C File Offset: 0x0000A72C
		// (set) Token: 0x06000263 RID: 611 RVA: 0x0000C554 File Offset: 0x0000A754
		public unsafe LayerMask objectLayerMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolume.NativeFieldInfoPtr_objectLayerMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolume.NativeFieldInfoPtr_objectLayerMask)) = value;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000264 RID: 612 RVA: 0x0000C578 File Offset: 0x0000A778
		// (set) Token: 0x06000265 RID: 613 RVA: 0x0000C5A0 File Offset: 0x0000A7A0
		public unsafe int lowestSubdivLevelOverride
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolume.NativeFieldInfoPtr_lowestSubdivLevelOverride);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolume.NativeFieldInfoPtr_lowestSubdivLevelOverride)) = value;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000266 RID: 614 RVA: 0x0000C5C4 File Offset: 0x0000A7C4
		// (set) Token: 0x06000267 RID: 615 RVA: 0x0000C5EC File Offset: 0x0000A7EC
		public unsafe int highestSubdivLevelOverride
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolume.NativeFieldInfoPtr_highestSubdivLevelOverride);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolume.NativeFieldInfoPtr_highestSubdivLevelOverride)) = value;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000268 RID: 616 RVA: 0x0000C610 File Offset: 0x0000A810
		// (set) Token: 0x06000269 RID: 617 RVA: 0x0000C638 File Offset: 0x0000A838
		public unsafe bool overridesSubdivLevels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolume.NativeFieldInfoPtr_overridesSubdivLevels);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolume.NativeFieldInfoPtr_overridesSubdivLevels)) = value;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600026A RID: 618 RVA: 0x0000C65C File Offset: 0x0000A85C
		// (set) Token: 0x0600026B RID: 619 RVA: 0x0000C684 File Offset: 0x0000A884
		public unsafe bool mightNeedRebaking
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolume.NativeFieldInfoPtr_mightNeedRebaking);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolume.NativeFieldInfoPtr_mightNeedRebaking)) = value;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0000C6A8 File Offset: 0x0000A8A8
		// (set) Token: 0x0600026D RID: 621 RVA: 0x0000C6D0 File Offset: 0x0000A8D0
		public unsafe Matrix4x4 cachedTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolume.NativeFieldInfoPtr_cachedTransform);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolume.NativeFieldInfoPtr_cachedTransform)) = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0000C6F4 File Offset: 0x0000A8F4
		// (set) Token: 0x0600026F RID: 623 RVA: 0x0000C71C File Offset: 0x0000A91C
		public unsafe int cachedHashCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolume.NativeFieldInfoPtr_cachedHashCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolume.NativeFieldInfoPtr_cachedHashCode)) = value;
			}
		}

		// Token: 0x040001CB RID: 459
		private static readonly IntPtr NativeFieldInfoPtr_globalVolume;

		// Token: 0x040001CC RID: 460
		private static readonly IntPtr NativeFieldInfoPtr_size;

		// Token: 0x040001CD RID: 461
		private static readonly IntPtr NativeFieldInfoPtr_geometryDistanceOffset;

		// Token: 0x040001CE RID: 462
		private static readonly IntPtr NativeFieldInfoPtr_objectLayerMask;

		// Token: 0x040001CF RID: 463
		private static readonly IntPtr NativeFieldInfoPtr_lowestSubdivLevelOverride;

		// Token: 0x040001D0 RID: 464
		private static readonly IntPtr NativeFieldInfoPtr_highestSubdivLevelOverride;

		// Token: 0x040001D1 RID: 465
		private static readonly IntPtr NativeFieldInfoPtr_overridesSubdivLevels;

		// Token: 0x040001D2 RID: 466
		private static readonly IntPtr NativeFieldInfoPtr_mightNeedRebaking;

		// Token: 0x040001D3 RID: 467
		private static readonly IntPtr NativeFieldInfoPtr_cachedTransform;

		// Token: 0x040001D4 RID: 468
		private static readonly IntPtr NativeFieldInfoPtr_cachedHashCode;

		// Token: 0x040001D5 RID: 469
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
