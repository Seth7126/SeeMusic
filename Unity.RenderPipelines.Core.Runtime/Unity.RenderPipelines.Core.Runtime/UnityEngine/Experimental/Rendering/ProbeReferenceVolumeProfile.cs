using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000029 RID: 41
	public sealed class ProbeReferenceVolumeProfile : ScriptableObject
	{
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600024A RID: 586 RVA: 0x0000BED0 File Offset: 0x0000A0D0
		public unsafe int cellSizeInBricks
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923528, XrefRangeEnd = 923529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolumeProfile.NativeMethodInfoPtr_get_cellSizeInBricks_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600024B RID: 587 RVA: 0x0000BF20 File Offset: 0x0000A120
		public unsafe int maxSubdivision
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolumeProfile.NativeMethodInfoPtr_get_maxSubdivision_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600024C RID: 588 RVA: 0x0000BF70 File Offset: 0x0000A170
		public unsafe float minBrickSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolumeProfile.NativeMethodInfoPtr_get_minBrickSize_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600024D RID: 589 RVA: 0x0000BFC0 File Offset: 0x0000A1C0
		public unsafe float cellSizeInMeters
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923529, XrefRangeEnd = 923530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolumeProfile.NativeMethodInfoPtr_get_cellSizeInMeters_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000C010 File Offset: 0x0000A210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923530, XrefRangeEnd = 923536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolumeProfile.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000C054 File Offset: 0x0000A254
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923536, XrefRangeEnd = 923538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsEquivalent(ProbeReferenceVolumeProfile otherProfile)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(otherProfile);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolumeProfile.NativeMethodInfoPtr_IsEquivalent_Public_Boolean_ProbeReferenceVolumeProfile_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000C0BC File Offset: 0x0000A2BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923538, XrefRangeEnd = 923545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProbeReferenceVolumeProfile()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeReferenceVolumeProfile>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolumeProfile.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000C108 File Offset: 0x0000A308
		// Note: this type is marked as 'beforefieldinit'.
		static ProbeReferenceVolumeProfile()
		{
			Il2CppClassPointerStore<ProbeReferenceVolumeProfile>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering", "ProbeReferenceVolumeProfile");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeReferenceVolumeProfile>.NativeClassPtr);
			ProbeReferenceVolumeProfile.NativeFieldInfoPtr_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolumeProfile>.NativeClassPtr, "version");
			ProbeReferenceVolumeProfile.NativeFieldInfoPtr_simplificationLevels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolumeProfile>.NativeClassPtr, "simplificationLevels");
			ProbeReferenceVolumeProfile.NativeFieldInfoPtr_minDistanceBetweenProbes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolumeProfile>.NativeClassPtr, "minDistanceBetweenProbes");
			ProbeReferenceVolumeProfile.NativeMethodInfoPtr_get_cellSizeInBricks_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolumeProfile>.NativeClassPtr, 100663497);
			ProbeReferenceVolumeProfile.NativeMethodInfoPtr_get_maxSubdivision_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolumeProfile>.NativeClassPtr, 100663498);
			ProbeReferenceVolumeProfile.NativeMethodInfoPtr_get_minBrickSize_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolumeProfile>.NativeClassPtr, 100663499);
			ProbeReferenceVolumeProfile.NativeMethodInfoPtr_get_cellSizeInMeters_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolumeProfile>.NativeClassPtr, 100663500);
			ProbeReferenceVolumeProfile.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolumeProfile>.NativeClassPtr, 100663501);
			ProbeReferenceVolumeProfile.NativeMethodInfoPtr_IsEquivalent_Public_Boolean_ProbeReferenceVolumeProfile_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolumeProfile>.NativeClassPtr, 100663502);
			ProbeReferenceVolumeProfile.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolumeProfile>.NativeClassPtr, 100663503);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000C200 File Offset: 0x0000A400
		public ProbeReferenceVolumeProfile(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000253 RID: 595 RVA: 0x0000C20C File Offset: 0x0000A40C
		// (set) Token: 0x06000254 RID: 596 RVA: 0x0000C234 File Offset: 0x0000A434
		public unsafe ProbeReferenceVolumeProfile.Version version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolumeProfile.NativeFieldInfoPtr_version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolumeProfile.NativeFieldInfoPtr_version)) = value;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000255 RID: 597 RVA: 0x0000C258 File Offset: 0x0000A458
		// (set) Token: 0x06000256 RID: 598 RVA: 0x0000C280 File Offset: 0x0000A480
		public unsafe int simplificationLevels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolumeProfile.NativeFieldInfoPtr_simplificationLevels);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolumeProfile.NativeFieldInfoPtr_simplificationLevels)) = value;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000257 RID: 599 RVA: 0x0000C2A4 File Offset: 0x0000A4A4
		// (set) Token: 0x06000258 RID: 600 RVA: 0x0000C2CC File Offset: 0x0000A4CC
		public unsafe float minDistanceBetweenProbes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolumeProfile.NativeFieldInfoPtr_minDistanceBetweenProbes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolumeProfile.NativeFieldInfoPtr_minDistanceBetweenProbes)) = value;
			}
		}

		// Token: 0x040001BF RID: 447
		private static readonly IntPtr NativeFieldInfoPtr_version;

		// Token: 0x040001C0 RID: 448
		private static readonly IntPtr NativeFieldInfoPtr_simplificationLevels;

		// Token: 0x040001C1 RID: 449
		private static readonly IntPtr NativeFieldInfoPtr_minDistanceBetweenProbes;

		// Token: 0x040001C2 RID: 450
		private static readonly IntPtr NativeMethodInfoPtr_get_cellSizeInBricks_Public_get_Int32_0;

		// Token: 0x040001C3 RID: 451
		private static readonly IntPtr NativeMethodInfoPtr_get_maxSubdivision_Public_get_Int32_0;

		// Token: 0x040001C4 RID: 452
		private static readonly IntPtr NativeMethodInfoPtr_get_minBrickSize_Public_get_Single_0;

		// Token: 0x040001C5 RID: 453
		private static readonly IntPtr NativeMethodInfoPtr_get_cellSizeInMeters_Public_get_Single_0;

		// Token: 0x040001C6 RID: 454
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeMethodInfoPtr_IsEquivalent_Public_Boolean_ProbeReferenceVolumeProfile_0;

		// Token: 0x040001C8 RID: 456
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200002A RID: 42
		public enum Version
		{
			// Token: 0x040001CA RID: 458
			Initial
		}
	}
}
