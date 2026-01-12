using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x0200016A RID: 362
	public sealed class ReflectionProbe : Behaviour
	{
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x000151AC File Offset: 0x000133AC
		// (set) Token: 0x06000686 RID: 1670 RVA: 0x000151FC File Offset: 0x000133FC
		public unsafe Vector3 size
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 755239, RefRangeEnd = 755243, XrefRangeStart = 755237, XrefRangeEnd = 755239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionProbe.NativeMethodInfoPtr_get_size_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 755245, RefRangeEnd = 755247, XrefRangeStart = 755243, XrefRangeEnd = 755245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionProbe.NativeMethodInfoPtr_set_size_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x00015D8E File Offset: 0x00013F8E
		// (set) Token: 0x06000687 RID: 1671 RVA: 0x00015250 File Offset: 0x00013450
		public unsafe int resolution
		{
			get
			{
				return ReflectionProbe.get_resolutionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 755249, RefRangeEnd = 755251, XrefRangeStart = 755247, XrefRangeEnd = 755249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionProbe.NativeMethodInfoPtr_set_resolution_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x00015EB0 File Offset: 0x000140B0
		// (set) Token: 0x06000688 RID: 1672 RVA: 0x000152A4 File Offset: 0x000134A4
		public unsafe UnityEngine.Rendering.ReflectionProbeRefreshMode refreshMode
		{
			get
			{
				return ReflectionProbe.get_refreshModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 755253, RefRangeEnd = 755255, XrefRangeStart = 755251, XrefRangeEnd = 755253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionProbe.NativeMethodInfoPtr_set_refreshMode_Public_set_Void_ReflectionProbeRefreshMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x000152F8 File Offset: 0x000134F8
		// (set) Token: 0x060006BE RID: 1726 RVA: 0x00015EC2 File Offset: 0x000140C2
		public unsafe UnityEngine.Rendering.ReflectionProbeTimeSlicingMode timeSlicingMode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755255, XrefRangeEnd = 755257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionProbe.NativeMethodInfoPtr_get_timeSlicingMode_Public_get_ReflectionProbeTimeSlicingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				ReflectionProbe.set_timeSlicingModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x00015348 File Offset: 0x00013548
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 755261, RefRangeEnd = 755263, XrefRangeStart = 755257, XrefRangeEnd = 755261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int RenderProbe()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionProbe.NativeMethodInfoPtr_RenderProbe_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x00015398 File Offset: 0x00013598
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755263, XrefRangeEnd = 755267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int RenderProbe(RenderTexture targetTexture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(targetTexture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionProbe.NativeMethodInfoPtr_RenderProbe_Public_Int32_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00015400 File Offset: 0x00013600
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 755269, RefRangeEnd = 755270, XrefRangeStart = 755267, XrefRangeEnd = 755269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsFinishedRendering(int renderId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref renderId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionProbe.NativeMethodInfoPtr_IsFinishedRendering_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x00015464 File Offset: 0x00013664
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755270, XrefRangeEnd = 755272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ScheduleRender(UnityEngine.Rendering.ReflectionProbeTimeSlicingMode timeSlicingMode, RenderTexture targetTexture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeSlicingMode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetTexture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionProbe.NativeMethodInfoPtr_ScheduleRender_Private_Int32_ReflectionProbeTimeSlicingMode_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x000154E0 File Offset: 0x000136E0
		public unsafe static Vector4 defaultTextureHDRDecodeValues
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 755274, RefRangeEnd = 755275, XrefRangeStart = 755272, XrefRangeEnd = 755274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionProbe.NativeMethodInfoPtr_get_defaultTextureHDRDecodeValues_Public_Static_get_Vector4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x00015524 File Offset: 0x00013724
		public unsafe static Texture defaultTexture
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 755277, RefRangeEnd = 755278, XrefRangeStart = 755275, XrefRangeEnd = 755277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionProbe.NativeMethodInfoPtr_get_defaultTexture_Public_Static_get_Texture_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x0001556C File Offset: 0x0001376C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755278, XrefRangeEnd = 755280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CallReflectionProbeEvent(ReflectionProbe probe, ReflectionProbe.ReflectionProbeEvent probeEvent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(probe);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref probeEvent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionProbe.NativeMethodInfoPtr_CallReflectionProbeEvent_Private_Static_Void_ReflectionProbe_ReflectionProbeEvent_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x000155CC File Offset: 0x000137CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755280, XrefRangeEnd = 755282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CallSetDefaultReflection(Texture defaultReflectionCubemap)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(defaultReflectionCubemap);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionProbe.NativeMethodInfoPtr_CallSetDefaultReflection_Private_Static_Void_Texture_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x00015618 File Offset: 0x00013818
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755282, XrefRangeEnd = 755284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_size_Injected(out Vector3 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionProbe.NativeMethodInfoPtr_get_size_Injected_Private_Void_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00015670 File Offset: 0x00013870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755284, XrefRangeEnd = 755286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_size_Injected(ref Vector3 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionProbe.NativeMethodInfoPtr_set_size_Injected_Private_Void_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x000156C8 File Offset: 0x000138C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755286, XrefRangeEnd = 755288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void get_defaultTextureHDRDecodeValues_Injected(out Vector4 ret)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionProbe.NativeMethodInfoPtr_get_defaultTextureHDRDecodeValues_Injected_Private_Static_Void_byref_Vector4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00015710 File Offset: 0x00013910
		// Note: this type is marked as 'beforefieldinit'.
		static ReflectionProbe()
		{
			Il2CppClassPointerStore<ReflectionProbe>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "ReflectionProbe");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectionProbe>.NativeClassPtr);
			ReflectionProbe.NativeFieldInfoPtr_reflectionProbeChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionProbe>.NativeClassPtr, "reflectionProbeChanged");
			ReflectionProbe.NativeFieldInfoPtr_defaultReflectionSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionProbe>.NativeClassPtr, "defaultReflectionSet");
			ReflectionProbe.NativeFieldInfoPtr_defaultReflectionTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionProbe>.NativeClassPtr, "defaultReflectionTexture");
			ReflectionProbe.NativeMethodInfoPtr_get_size_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionProbe>.NativeClassPtr, 100663731);
			ReflectionProbe.NativeMethodInfoPtr_set_size_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionProbe>.NativeClassPtr, 100663732);
			ReflectionProbe.NativeMethodInfoPtr_set_resolution_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionProbe>.NativeClassPtr, 100663733);
			ReflectionProbe.NativeMethodInfoPtr_set_refreshMode_Public_set_Void_ReflectionProbeRefreshMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionProbe>.NativeClassPtr, 100663734);
			ReflectionProbe.NativeMethodInfoPtr_get_timeSlicingMode_Public_get_ReflectionProbeTimeSlicingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionProbe>.NativeClassPtr, 100663735);
			ReflectionProbe.NativeMethodInfoPtr_RenderProbe_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionProbe>.NativeClassPtr, 100663736);
			ReflectionProbe.NativeMethodInfoPtr_RenderProbe_Public_Int32_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionProbe>.NativeClassPtr, 100663737);
			ReflectionProbe.NativeMethodInfoPtr_IsFinishedRendering_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionProbe>.NativeClassPtr, 100663738);
			ReflectionProbe.NativeMethodInfoPtr_ScheduleRender_Private_Int32_ReflectionProbeTimeSlicingMode_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionProbe>.NativeClassPtr, 100663739);
			ReflectionProbe.NativeMethodInfoPtr_get_defaultTextureHDRDecodeValues_Public_Static_get_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionProbe>.NativeClassPtr, 100663740);
			ReflectionProbe.NativeMethodInfoPtr_get_defaultTexture_Public_Static_get_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionProbe>.NativeClassPtr, 100663741);
			ReflectionProbe.NativeMethodInfoPtr_CallReflectionProbeEvent_Private_Static_Void_ReflectionProbe_ReflectionProbeEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionProbe>.NativeClassPtr, 100663742);
			ReflectionProbe.NativeMethodInfoPtr_CallSetDefaultReflection_Private_Static_Void_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionProbe>.NativeClassPtr, 100663743);
			ReflectionProbe.NativeMethodInfoPtr_get_size_Injected_Private_Void_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionProbe>.NativeClassPtr, 100663744);
			ReflectionProbe.NativeMethodInfoPtr_set_size_Injected_Private_Void_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionProbe>.NativeClassPtr, 100663745);
			ReflectionProbe.NativeMethodInfoPtr_get_defaultTextureHDRDecodeValues_Injected_Private_Static_Void_byref_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionProbe>.NativeClassPtr, 100663746);
			ReflectionProbe.get_typeDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_typeDelegate>("UnityEngine.ReflectionProbe::get_type");
			ReflectionProbe.set_typeDelegateField = IL2CPP.ResolveICall<ReflectionProbe.set_typeDelegate>("UnityEngine.ReflectionProbe::set_type");
			ReflectionProbe.get_nearClipPlaneDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_nearClipPlaneDelegate>("UnityEngine.ReflectionProbe::get_nearClipPlane");
			ReflectionProbe.set_nearClipPlaneDelegateField = IL2CPP.ResolveICall<ReflectionProbe.set_nearClipPlaneDelegate>("UnityEngine.ReflectionProbe::set_nearClipPlane");
			ReflectionProbe.get_farClipPlaneDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_farClipPlaneDelegate>("UnityEngine.ReflectionProbe::get_farClipPlane");
			ReflectionProbe.set_farClipPlaneDelegateField = IL2CPP.ResolveICall<ReflectionProbe.set_farClipPlaneDelegate>("UnityEngine.ReflectionProbe::set_farClipPlane");
			ReflectionProbe.get_intensityDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_intensityDelegate>("UnityEngine.ReflectionProbe::get_intensity");
			ReflectionProbe.set_intensityDelegateField = IL2CPP.ResolveICall<ReflectionProbe.set_intensityDelegate>("UnityEngine.ReflectionProbe::set_intensity");
			ReflectionProbe.get_hdrDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_hdrDelegate>("UnityEngine.ReflectionProbe::get_hdr");
			ReflectionProbe.set_hdrDelegateField = IL2CPP.ResolveICall<ReflectionProbe.set_hdrDelegate>("UnityEngine.ReflectionProbe::set_hdr");
			ReflectionProbe.get_renderDynamicObjectsDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_renderDynamicObjectsDelegate>("UnityEngine.ReflectionProbe::get_renderDynamicObjects");
			ReflectionProbe.set_renderDynamicObjectsDelegateField = IL2CPP.ResolveICall<ReflectionProbe.set_renderDynamicObjectsDelegate>("UnityEngine.ReflectionProbe::set_renderDynamicObjects");
			ReflectionProbe.get_shadowDistanceDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_shadowDistanceDelegate>("UnityEngine.ReflectionProbe::get_shadowDistance");
			ReflectionProbe.set_shadowDistanceDelegateField = IL2CPP.ResolveICall<ReflectionProbe.set_shadowDistanceDelegate>("UnityEngine.ReflectionProbe::set_shadowDistance");
			ReflectionProbe.get_resolutionDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_resolutionDelegate>("UnityEngine.ReflectionProbe::get_resolution");
			ReflectionProbe.get_cullingMaskDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_cullingMaskDelegate>("UnityEngine.ReflectionProbe::get_cullingMask");
			ReflectionProbe.set_cullingMaskDelegateField = IL2CPP.ResolveICall<ReflectionProbe.set_cullingMaskDelegate>("UnityEngine.ReflectionProbe::set_cullingMask");
			ReflectionProbe.get_clearFlagsDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_clearFlagsDelegate>("UnityEngine.ReflectionProbe::get_clearFlags");
			ReflectionProbe.set_clearFlagsDelegateField = IL2CPP.ResolveICall<ReflectionProbe.set_clearFlagsDelegate>("UnityEngine.ReflectionProbe::set_clearFlags");
			ReflectionProbe.get_blendDistanceDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_blendDistanceDelegate>("UnityEngine.ReflectionProbe::get_blendDistance");
			ReflectionProbe.set_blendDistanceDelegateField = IL2CPP.ResolveICall<ReflectionProbe.set_blendDistanceDelegate>("UnityEngine.ReflectionProbe::set_blendDistance");
			ReflectionProbe.get_boxProjectionDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_boxProjectionDelegate>("UnityEngine.ReflectionProbe::get_boxProjection");
			ReflectionProbe.set_boxProjectionDelegateField = IL2CPP.ResolveICall<ReflectionProbe.set_boxProjectionDelegate>("UnityEngine.ReflectionProbe::set_boxProjection");
			ReflectionProbe.get_modeDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_modeDelegate>("UnityEngine.ReflectionProbe::get_mode");
			ReflectionProbe.set_modeDelegateField = IL2CPP.ResolveICall<ReflectionProbe.set_modeDelegate>("UnityEngine.ReflectionProbe::set_mode");
			ReflectionProbe.get_importanceDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_importanceDelegate>("UnityEngine.ReflectionProbe::get_importance");
			ReflectionProbe.set_importanceDelegateField = IL2CPP.ResolveICall<ReflectionProbe.set_importanceDelegate>("UnityEngine.ReflectionProbe::set_importance");
			ReflectionProbe.get_refreshModeDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_refreshModeDelegate>("UnityEngine.ReflectionProbe::get_refreshMode");
			ReflectionProbe.set_timeSlicingModeDelegateField = IL2CPP.ResolveICall<ReflectionProbe.set_timeSlicingModeDelegate>("UnityEngine.ReflectionProbe::set_timeSlicingMode");
			ReflectionProbe.get_bakedTextureDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_bakedTextureDelegate>("UnityEngine.ReflectionProbe::get_bakedTexture");
			ReflectionProbe.set_bakedTextureDelegateField = IL2CPP.ResolveICall<ReflectionProbe.set_bakedTextureDelegate>("UnityEngine.ReflectionProbe::set_bakedTexture");
			ReflectionProbe.get_customBakedTextureDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_customBakedTextureDelegate>("UnityEngine.ReflectionProbe::get_customBakedTexture");
			ReflectionProbe.set_customBakedTextureDelegateField = IL2CPP.ResolveICall<ReflectionProbe.set_customBakedTextureDelegate>("UnityEngine.ReflectionProbe::set_customBakedTexture");
			ReflectionProbe.get_realtimeTextureDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_realtimeTextureDelegate>("UnityEngine.ReflectionProbe::get_realtimeTexture");
			ReflectionProbe.set_realtimeTextureDelegateField = IL2CPP.ResolveICall<ReflectionProbe.set_realtimeTextureDelegate>("UnityEngine.ReflectionProbe::set_realtimeTexture");
			ReflectionProbe.get_textureDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_textureDelegate>("UnityEngine.ReflectionProbe::get_texture");
			ReflectionProbe.ResetDelegateField = IL2CPP.ResolveICall<ReflectionProbe.ResetDelegate>("UnityEngine.ReflectionProbe::Reset");
			ReflectionProbe.BlendCubemapDelegateField = IL2CPP.ResolveICall<ReflectionProbe.BlendCubemapDelegate>("UnityEngine.ReflectionProbe::BlendCubemap");
			ReflectionProbe.UpdateCachedStateDelegateField = IL2CPP.ResolveICall<ReflectionProbe.UpdateCachedStateDelegate>("UnityEngine.ReflectionProbe::UpdateCachedState");
			ReflectionProbe.get_minBakedCubemapResolutionDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_minBakedCubemapResolutionDelegate>("UnityEngine.ReflectionProbe::get_minBakedCubemapResolution");
			ReflectionProbe.get_maxBakedCubemapResolutionDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_maxBakedCubemapResolutionDelegate>("UnityEngine.ReflectionProbe::get_maxBakedCubemapResolution");
			ReflectionProbe.get_center_InjectedDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_center_InjectedDelegate>("UnityEngine.ReflectionProbe::get_center_Injected");
			ReflectionProbe.set_center_InjectedDelegateField = IL2CPP.ResolveICall<ReflectionProbe.set_center_InjectedDelegate>("UnityEngine.ReflectionProbe::set_center_Injected");
			ReflectionProbe.get_bounds_InjectedDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_bounds_InjectedDelegate>("UnityEngine.ReflectionProbe::get_bounds_Injected");
			ReflectionProbe.get_backgroundColor_InjectedDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_backgroundColor_InjectedDelegate>("UnityEngine.ReflectionProbe::get_backgroundColor_Injected");
			ReflectionProbe.set_backgroundColor_InjectedDelegateField = IL2CPP.ResolveICall<ReflectionProbe.set_backgroundColor_InjectedDelegate>("UnityEngine.ReflectionProbe::set_backgroundColor_Injected");
			ReflectionProbe.get_textureHDRDecodeValues_InjectedDelegateField = IL2CPP.ResolveICall<ReflectionProbe.get_textureHDRDecodeValues_InjectedDelegate>("UnityEngine.ReflectionProbe::get_textureHDRDecodeValues_Injected");
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x000133D1 File Offset: 0x000115D1
		public ReflectionProbe(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000697 RID: 1687 RVA: 0x00015B80 File Offset: 0x00013D80
		// (set) Token: 0x06000698 RID: 1688 RVA: 0x00015BAB File Offset: 0x00013DAB
		public unsafe static Action<ReflectionProbe, ReflectionProbe.ReflectionProbeEvent> reflectionProbeChanged
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReflectionProbe.NativeFieldInfoPtr_reflectionProbeChanged, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ReflectionProbe, ReflectionProbe.ReflectionProbeEvent>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectionProbe.NativeFieldInfoPtr_reflectionProbeChanged, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000699 RID: 1689 RVA: 0x00015BC0 File Offset: 0x00013DC0
		// (set) Token: 0x0600069A RID: 1690 RVA: 0x00015BEB File Offset: 0x00013DEB
		public unsafe static Action<Cubemap> defaultReflectionSet
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReflectionProbe.NativeFieldInfoPtr_defaultReflectionSet, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Cubemap>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectionProbe.NativeFieldInfoPtr_defaultReflectionSet, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x00015C00 File Offset: 0x00013E00
		// (set) Token: 0x0600069C RID: 1692 RVA: 0x00015C2B File Offset: 0x00013E2B
		public unsafe static Action<Texture> defaultReflectionTexture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReflectionProbe.NativeFieldInfoPtr_defaultReflectionTexture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Texture>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectionProbe.NativeFieldInfoPtr_defaultReflectionTexture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x00015C40 File Offset: 0x00013E40
		// (set) Token: 0x0600069E RID: 1694 RVA: 0x00015C52 File Offset: 0x00013E52
		public UnityEngine.Rendering.ReflectionProbeType type
		{
			get
			{
				return ReflectionProbe.get_typeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ReflectionProbe.set_typeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x00015C68 File Offset: 0x00013E68
		// (set) Token: 0x060006A0 RID: 1696 RVA: 0x00015C7E File Offset: 0x00013E7E
		public Vector3 center
		{
			get
			{
				Vector3 vector;
				this.get_center_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_center_Injected(ref value);
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x00015C88 File Offset: 0x00013E88
		// (set) Token: 0x060006A2 RID: 1698 RVA: 0x00015C9A File Offset: 0x00013E9A
		public float nearClipPlane
		{
			get
			{
				return ReflectionProbe.get_nearClipPlaneDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ReflectionProbe.set_nearClipPlaneDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x00015CB0 File Offset: 0x00013EB0
		// (set) Token: 0x060006A4 RID: 1700 RVA: 0x00015CC2 File Offset: 0x00013EC2
		public float farClipPlane
		{
			get
			{
				return ReflectionProbe.get_farClipPlaneDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ReflectionProbe.set_farClipPlaneDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x00015CD8 File Offset: 0x00013ED8
		// (set) Token: 0x060006A6 RID: 1702 RVA: 0x00015CEA File Offset: 0x00013EEA
		public float intensity
		{
			get
			{
				return ReflectionProbe.get_intensityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ReflectionProbe.set_intensityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x00015D00 File Offset: 0x00013F00
		public Bounds bounds
		{
			get
			{
				Bounds bounds;
				this.get_bounds_Injected(out bounds);
				return bounds;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x00015D16 File Offset: 0x00013F16
		// (set) Token: 0x060006A9 RID: 1705 RVA: 0x00015D28 File Offset: 0x00013F28
		public bool hdr
		{
			get
			{
				return ReflectionProbe.get_hdrDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ReflectionProbe.set_hdrDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x00015D3E File Offset: 0x00013F3E
		// (set) Token: 0x060006AB RID: 1707 RVA: 0x00015D50 File Offset: 0x00013F50
		public bool renderDynamicObjects
		{
			get
			{
				return ReflectionProbe.get_renderDynamicObjectsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ReflectionProbe.set_renderDynamicObjectsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x00015D66 File Offset: 0x00013F66
		// (set) Token: 0x060006AD RID: 1709 RVA: 0x00015D78 File Offset: 0x00013F78
		public float shadowDistance
		{
			get
			{
				return ReflectionProbe.get_shadowDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ReflectionProbe.set_shadowDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060006AF RID: 1711 RVA: 0x00015DA0 File Offset: 0x00013FA0
		// (set) Token: 0x060006B0 RID: 1712 RVA: 0x00015DB2 File Offset: 0x00013FB2
		public int cullingMask
		{
			get
			{
				return ReflectionProbe.get_cullingMaskDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ReflectionProbe.set_cullingMaskDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060006B1 RID: 1713 RVA: 0x00015DC8 File Offset: 0x00013FC8
		// (set) Token: 0x060006B2 RID: 1714 RVA: 0x00015DDA File Offset: 0x00013FDA
		public UnityEngine.Rendering.ReflectionProbeClearFlags clearFlags
		{
			get
			{
				return ReflectionProbe.get_clearFlagsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ReflectionProbe.set_clearFlagsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060006B3 RID: 1715 RVA: 0x00015DF0 File Offset: 0x00013FF0
		// (set) Token: 0x060006B4 RID: 1716 RVA: 0x00015E06 File Offset: 0x00014006
		public Color backgroundColor
		{
			get
			{
				Color color;
				this.get_backgroundColor_Injected(out color);
				return color;
			}
			set
			{
				this.set_backgroundColor_Injected(ref value);
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x00015E10 File Offset: 0x00014010
		// (set) Token: 0x060006B6 RID: 1718 RVA: 0x00015E22 File Offset: 0x00014022
		public float blendDistance
		{
			get
			{
				return ReflectionProbe.get_blendDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ReflectionProbe.set_blendDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x00015E38 File Offset: 0x00014038
		// (set) Token: 0x060006B8 RID: 1720 RVA: 0x00015E4A File Offset: 0x0001404A
		public bool boxProjection
		{
			get
			{
				return ReflectionProbe.get_boxProjectionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ReflectionProbe.set_boxProjectionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060006B9 RID: 1721 RVA: 0x00015E60 File Offset: 0x00014060
		// (set) Token: 0x060006BA RID: 1722 RVA: 0x00015E72 File Offset: 0x00014072
		public UnityEngine.Rendering.ReflectionProbeMode mode
		{
			get
			{
				return ReflectionProbe.get_modeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ReflectionProbe.set_modeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x00015E88 File Offset: 0x00014088
		// (set) Token: 0x060006BC RID: 1724 RVA: 0x00015E9A File Offset: 0x0001409A
		public int importance
		{
			get
			{
				return ReflectionProbe.get_importanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ReflectionProbe.set_importanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x00015ED8 File Offset: 0x000140D8
		// (set) Token: 0x060006C0 RID: 1728 RVA: 0x00015F0D File Offset: 0x0001410D
		public Texture bakedTexture
		{
			get
			{
				IntPtr intPtr = ReflectionProbe.get_bakedTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				ReflectionProbe.set_bakedTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x00015F28 File Offset: 0x00014128
		// (set) Token: 0x060006C2 RID: 1730 RVA: 0x00015F5D File Offset: 0x0001415D
		public Texture customBakedTexture
		{
			get
			{
				IntPtr intPtr = ReflectionProbe.get_customBakedTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				ReflectionProbe.set_customBakedTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x00015F78 File Offset: 0x00014178
		// (set) Token: 0x060006C4 RID: 1732 RVA: 0x00015FAD File Offset: 0x000141AD
		public RenderTexture realtimeTexture
		{
			get
			{
				IntPtr intPtr = ReflectionProbe.get_realtimeTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				ReflectionProbe.set_realtimeTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x00015FC8 File Offset: 0x000141C8
		public Texture texture
		{
			get
			{
				IntPtr intPtr = ReflectionProbe.get_textureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x00016000 File Offset: 0x00014200
		public Vector4 textureHDRDecodeValues
		{
			get
			{
				Vector4 vector;
				this.get_textureHDRDecodeValues_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x00016016 File Offset: 0x00014216
		public void Reset()
		{
			ReflectionProbe.ResetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x00016028 File Offset: 0x00014228
		public static bool BlendCubemap(Texture src, Texture dst, float blend, RenderTexture target)
		{
			return ReflectionProbe.BlendCubemapDelegateField(IL2CPP.Il2CppObjectBaseToPtr(src), IL2CPP.Il2CppObjectBaseToPtr(dst), blend, IL2CPP.Il2CppObjectBaseToPtr(target));
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00016053 File Offset: 0x00014253
		public static void UpdateCachedState()
		{
			ReflectionProbe.UpdateCachedStateDelegateField();
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x0001605F File Offset: 0x0001425F
		public static int minBakedCubemapResolution
		{
			get
			{
				return ReflectionProbe.get_minBakedCubemapResolutionDelegateField();
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x0001606B File Offset: 0x0001426B
		public static int maxBakedCubemapResolution
		{
			get
			{
				return ReflectionProbe.get_maxBakedCubemapResolutionDelegateField();
			}
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void add_defaultReflectionSet(Action<Cubemap> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void remove_defaultReflectionSet(Action<Cubemap> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void add_defaultReflectionTexture(Action<Texture> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void remove_defaultReflectionTexture(Action<Texture> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00016077 File Offset: 0x00014277
		public void get_center_Injected(out Vector3 ret)
		{
			ReflectionProbe.get_center_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0001608D File Offset: 0x0001428D
		public void set_center_Injected(ref Vector3 value)
		{
			ReflectionProbe.set_center_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x000160A3 File Offset: 0x000142A3
		public void get_bounds_Injected(out Bounds ret)
		{
			ReflectionProbe.get_bounds_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x000160B9 File Offset: 0x000142B9
		public void get_backgroundColor_Injected(out Color ret)
		{
			ReflectionProbe.get_backgroundColor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x000160CF File Offset: 0x000142CF
		public void set_backgroundColor_Injected(ref Color value)
		{
			ReflectionProbe.set_backgroundColor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x000160E5 File Offset: 0x000142E5
		public void get_textureHDRDecodeValues_Injected(out Vector4 ret)
		{
			ReflectionProbe.get_textureHDRDecodeValues_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x04000463 RID: 1123
		private static readonly IntPtr NativeFieldInfoPtr_reflectionProbeChanged;

		// Token: 0x04000464 RID: 1124
		private static readonly IntPtr NativeFieldInfoPtr_defaultReflectionSet;

		// Token: 0x04000465 RID: 1125
		private static readonly IntPtr NativeFieldInfoPtr_defaultReflectionTexture;

		// Token: 0x04000466 RID: 1126
		private static readonly IntPtr NativeMethodInfoPtr_get_size_Public_get_Vector3_0;

		// Token: 0x04000467 RID: 1127
		private static readonly IntPtr NativeMethodInfoPtr_set_size_Public_set_Void_Vector3_0;

		// Token: 0x04000468 RID: 1128
		private static readonly IntPtr NativeMethodInfoPtr_set_resolution_Public_set_Void_Int32_0;

		// Token: 0x04000469 RID: 1129
		private static readonly IntPtr NativeMethodInfoPtr_set_refreshMode_Public_set_Void_ReflectionProbeRefreshMode_0;

		// Token: 0x0400046A RID: 1130
		private static readonly IntPtr NativeMethodInfoPtr_get_timeSlicingMode_Public_get_ReflectionProbeTimeSlicingMode_0;

		// Token: 0x0400046B RID: 1131
		private static readonly IntPtr NativeMethodInfoPtr_RenderProbe_Public_Int32_0;

		// Token: 0x0400046C RID: 1132
		private static readonly IntPtr NativeMethodInfoPtr_RenderProbe_Public_Int32_RenderTexture_0;

		// Token: 0x0400046D RID: 1133
		private static readonly IntPtr NativeMethodInfoPtr_IsFinishedRendering_Public_Boolean_Int32_0;

		// Token: 0x0400046E RID: 1134
		private static readonly IntPtr NativeMethodInfoPtr_ScheduleRender_Private_Int32_ReflectionProbeTimeSlicingMode_RenderTexture_0;

		// Token: 0x0400046F RID: 1135
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultTextureHDRDecodeValues_Public_Static_get_Vector4_0;

		// Token: 0x04000470 RID: 1136
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultTexture_Public_Static_get_Texture_0;

		// Token: 0x04000471 RID: 1137
		private static readonly IntPtr NativeMethodInfoPtr_CallReflectionProbeEvent_Private_Static_Void_ReflectionProbe_ReflectionProbeEvent_0;

		// Token: 0x04000472 RID: 1138
		private static readonly IntPtr NativeMethodInfoPtr_CallSetDefaultReflection_Private_Static_Void_Texture_0;

		// Token: 0x04000473 RID: 1139
		private static readonly IntPtr NativeMethodInfoPtr_get_size_Injected_Private_Void_byref_Vector3_0;

		// Token: 0x04000474 RID: 1140
		private static readonly IntPtr NativeMethodInfoPtr_set_size_Injected_Private_Void_byref_Vector3_0;

		// Token: 0x04000475 RID: 1141
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultTextureHDRDecodeValues_Injected_Private_Static_Void_byref_Vector4_0;

		// Token: 0x04000476 RID: 1142
		private static readonly ReflectionProbe.get_typeDelegate get_typeDelegateField;

		// Token: 0x04000477 RID: 1143
		private static readonly ReflectionProbe.set_typeDelegate set_typeDelegateField;

		// Token: 0x04000478 RID: 1144
		private static readonly ReflectionProbe.get_nearClipPlaneDelegate get_nearClipPlaneDelegateField;

		// Token: 0x04000479 RID: 1145
		private static readonly ReflectionProbe.set_nearClipPlaneDelegate set_nearClipPlaneDelegateField;

		// Token: 0x0400047A RID: 1146
		private static readonly ReflectionProbe.get_farClipPlaneDelegate get_farClipPlaneDelegateField;

		// Token: 0x0400047B RID: 1147
		private static readonly ReflectionProbe.set_farClipPlaneDelegate set_farClipPlaneDelegateField;

		// Token: 0x0400047C RID: 1148
		private static readonly ReflectionProbe.get_intensityDelegate get_intensityDelegateField;

		// Token: 0x0400047D RID: 1149
		private static readonly ReflectionProbe.set_intensityDelegate set_intensityDelegateField;

		// Token: 0x0400047E RID: 1150
		private static readonly ReflectionProbe.get_hdrDelegate get_hdrDelegateField;

		// Token: 0x0400047F RID: 1151
		private static readonly ReflectionProbe.set_hdrDelegate set_hdrDelegateField;

		// Token: 0x04000480 RID: 1152
		private static readonly ReflectionProbe.get_renderDynamicObjectsDelegate get_renderDynamicObjectsDelegateField;

		// Token: 0x04000481 RID: 1153
		private static readonly ReflectionProbe.set_renderDynamicObjectsDelegate set_renderDynamicObjectsDelegateField;

		// Token: 0x04000482 RID: 1154
		private static readonly ReflectionProbe.get_shadowDistanceDelegate get_shadowDistanceDelegateField;

		// Token: 0x04000483 RID: 1155
		private static readonly ReflectionProbe.set_shadowDistanceDelegate set_shadowDistanceDelegateField;

		// Token: 0x04000484 RID: 1156
		private static readonly ReflectionProbe.get_resolutionDelegate get_resolutionDelegateField;

		// Token: 0x04000485 RID: 1157
		private static readonly ReflectionProbe.get_cullingMaskDelegate get_cullingMaskDelegateField;

		// Token: 0x04000486 RID: 1158
		private static readonly ReflectionProbe.set_cullingMaskDelegate set_cullingMaskDelegateField;

		// Token: 0x04000487 RID: 1159
		private static readonly ReflectionProbe.get_clearFlagsDelegate get_clearFlagsDelegateField;

		// Token: 0x04000488 RID: 1160
		private static readonly ReflectionProbe.set_clearFlagsDelegate set_clearFlagsDelegateField;

		// Token: 0x04000489 RID: 1161
		private static readonly ReflectionProbe.get_blendDistanceDelegate get_blendDistanceDelegateField;

		// Token: 0x0400048A RID: 1162
		private static readonly ReflectionProbe.set_blendDistanceDelegate set_blendDistanceDelegateField;

		// Token: 0x0400048B RID: 1163
		private static readonly ReflectionProbe.get_boxProjectionDelegate get_boxProjectionDelegateField;

		// Token: 0x0400048C RID: 1164
		private static readonly ReflectionProbe.set_boxProjectionDelegate set_boxProjectionDelegateField;

		// Token: 0x0400048D RID: 1165
		private static readonly ReflectionProbe.get_modeDelegate get_modeDelegateField;

		// Token: 0x0400048E RID: 1166
		private static readonly ReflectionProbe.set_modeDelegate set_modeDelegateField;

		// Token: 0x0400048F RID: 1167
		private static readonly ReflectionProbe.get_importanceDelegate get_importanceDelegateField;

		// Token: 0x04000490 RID: 1168
		private static readonly ReflectionProbe.set_importanceDelegate set_importanceDelegateField;

		// Token: 0x04000491 RID: 1169
		private static readonly ReflectionProbe.get_refreshModeDelegate get_refreshModeDelegateField;

		// Token: 0x04000492 RID: 1170
		private static readonly ReflectionProbe.set_timeSlicingModeDelegate set_timeSlicingModeDelegateField;

		// Token: 0x04000493 RID: 1171
		private static readonly ReflectionProbe.get_bakedTextureDelegate get_bakedTextureDelegateField;

		// Token: 0x04000494 RID: 1172
		private static readonly ReflectionProbe.set_bakedTextureDelegate set_bakedTextureDelegateField;

		// Token: 0x04000495 RID: 1173
		private static readonly ReflectionProbe.get_customBakedTextureDelegate get_customBakedTextureDelegateField;

		// Token: 0x04000496 RID: 1174
		private static readonly ReflectionProbe.set_customBakedTextureDelegate set_customBakedTextureDelegateField;

		// Token: 0x04000497 RID: 1175
		private static readonly ReflectionProbe.get_realtimeTextureDelegate get_realtimeTextureDelegateField;

		// Token: 0x04000498 RID: 1176
		private static readonly ReflectionProbe.set_realtimeTextureDelegate set_realtimeTextureDelegateField;

		// Token: 0x04000499 RID: 1177
		private static readonly ReflectionProbe.get_textureDelegate get_textureDelegateField;

		// Token: 0x0400049A RID: 1178
		private static readonly ReflectionProbe.ResetDelegate ResetDelegateField;

		// Token: 0x0400049B RID: 1179
		private static readonly ReflectionProbe.BlendCubemapDelegate BlendCubemapDelegateField;

		// Token: 0x0400049C RID: 1180
		private static readonly ReflectionProbe.UpdateCachedStateDelegate UpdateCachedStateDelegateField;

		// Token: 0x0400049D RID: 1181
		private static readonly ReflectionProbe.get_minBakedCubemapResolutionDelegate get_minBakedCubemapResolutionDelegateField;

		// Token: 0x0400049E RID: 1182
		private static readonly ReflectionProbe.get_maxBakedCubemapResolutionDelegate get_maxBakedCubemapResolutionDelegateField;

		// Token: 0x0400049F RID: 1183
		private static readonly ReflectionProbe.get_center_InjectedDelegate get_center_InjectedDelegateField;

		// Token: 0x040004A0 RID: 1184
		private static readonly ReflectionProbe.set_center_InjectedDelegate set_center_InjectedDelegateField;

		// Token: 0x040004A1 RID: 1185
		private static readonly ReflectionProbe.get_bounds_InjectedDelegate get_bounds_InjectedDelegateField;

		// Token: 0x040004A2 RID: 1186
		private static readonly ReflectionProbe.get_backgroundColor_InjectedDelegate get_backgroundColor_InjectedDelegateField;

		// Token: 0x040004A3 RID: 1187
		private static readonly ReflectionProbe.set_backgroundColor_InjectedDelegate set_backgroundColor_InjectedDelegateField;

		// Token: 0x040004A4 RID: 1188
		private static readonly ReflectionProbe.get_textureHDRDecodeValues_InjectedDelegate get_textureHDRDecodeValues_InjectedDelegateField;

		// Token: 0x0200016B RID: 363
		public enum ReflectionProbeEvent
		{
			// Token: 0x040004A6 RID: 1190
			ReflectionProbeAdded,
			// Token: 0x040004A7 RID: 1191
			ReflectionProbeRemoved
		}

		// Token: 0x0200016C RID: 364
		// (Invoke) Token: 0x060006D7 RID: 1751
		private delegate UnityEngine.Rendering.ReflectionProbeType get_typeDelegate(IntPtr @this);

		// Token: 0x0200016D RID: 365
		// (Invoke) Token: 0x060006D9 RID: 1753
		private delegate void set_typeDelegate(IntPtr @this, UnityEngine.Rendering.ReflectionProbeType value);

		// Token: 0x0200016E RID: 366
		// (Invoke) Token: 0x060006DB RID: 1755
		private delegate float get_nearClipPlaneDelegate(IntPtr @this);

		// Token: 0x0200016F RID: 367
		// (Invoke) Token: 0x060006DD RID: 1757
		private delegate void set_nearClipPlaneDelegate(IntPtr @this, float value);

		// Token: 0x02000170 RID: 368
		// (Invoke) Token: 0x060006DF RID: 1759
		private delegate float get_farClipPlaneDelegate(IntPtr @this);

		// Token: 0x02000171 RID: 369
		// (Invoke) Token: 0x060006E1 RID: 1761
		private delegate void set_farClipPlaneDelegate(IntPtr @this, float value);

		// Token: 0x02000172 RID: 370
		// (Invoke) Token: 0x060006E3 RID: 1763
		private delegate float get_intensityDelegate(IntPtr @this);

		// Token: 0x02000173 RID: 371
		// (Invoke) Token: 0x060006E5 RID: 1765
		private delegate void set_intensityDelegate(IntPtr @this, float value);

		// Token: 0x02000174 RID: 372
		// (Invoke) Token: 0x060006E7 RID: 1767
		private delegate bool get_hdrDelegate(IntPtr @this);

		// Token: 0x02000175 RID: 373
		// (Invoke) Token: 0x060006E9 RID: 1769
		private delegate void set_hdrDelegate(IntPtr @this, bool value);

		// Token: 0x02000176 RID: 374
		// (Invoke) Token: 0x060006EB RID: 1771
		private delegate bool get_renderDynamicObjectsDelegate(IntPtr @this);

		// Token: 0x02000177 RID: 375
		// (Invoke) Token: 0x060006ED RID: 1773
		private delegate void set_renderDynamicObjectsDelegate(IntPtr @this, bool value);

		// Token: 0x02000178 RID: 376
		// (Invoke) Token: 0x060006EF RID: 1775
		private delegate float get_shadowDistanceDelegate(IntPtr @this);

		// Token: 0x02000179 RID: 377
		// (Invoke) Token: 0x060006F1 RID: 1777
		private delegate void set_shadowDistanceDelegate(IntPtr @this, float value);

		// Token: 0x0200017A RID: 378
		// (Invoke) Token: 0x060006F3 RID: 1779
		private delegate int get_resolutionDelegate(IntPtr @this);

		// Token: 0x0200017B RID: 379
		// (Invoke) Token: 0x060006F5 RID: 1781
		private delegate int get_cullingMaskDelegate(IntPtr @this);

		// Token: 0x0200017C RID: 380
		// (Invoke) Token: 0x060006F7 RID: 1783
		private delegate void set_cullingMaskDelegate(IntPtr @this, int value);

		// Token: 0x0200017D RID: 381
		// (Invoke) Token: 0x060006F9 RID: 1785
		private delegate UnityEngine.Rendering.ReflectionProbeClearFlags get_clearFlagsDelegate(IntPtr @this);

		// Token: 0x0200017E RID: 382
		// (Invoke) Token: 0x060006FB RID: 1787
		private delegate void set_clearFlagsDelegate(IntPtr @this, UnityEngine.Rendering.ReflectionProbeClearFlags value);

		// Token: 0x0200017F RID: 383
		// (Invoke) Token: 0x060006FD RID: 1789
		private delegate float get_blendDistanceDelegate(IntPtr @this);

		// Token: 0x02000180 RID: 384
		// (Invoke) Token: 0x060006FF RID: 1791
		private delegate void set_blendDistanceDelegate(IntPtr @this, float value);

		// Token: 0x02000181 RID: 385
		// (Invoke) Token: 0x06000701 RID: 1793
		private delegate bool get_boxProjectionDelegate(IntPtr @this);

		// Token: 0x02000182 RID: 386
		// (Invoke) Token: 0x06000703 RID: 1795
		private delegate void set_boxProjectionDelegate(IntPtr @this, bool value);

		// Token: 0x02000183 RID: 387
		// (Invoke) Token: 0x06000705 RID: 1797
		private delegate UnityEngine.Rendering.ReflectionProbeMode get_modeDelegate(IntPtr @this);

		// Token: 0x02000184 RID: 388
		// (Invoke) Token: 0x06000707 RID: 1799
		private delegate void set_modeDelegate(IntPtr @this, UnityEngine.Rendering.ReflectionProbeMode value);

		// Token: 0x02000185 RID: 389
		// (Invoke) Token: 0x06000709 RID: 1801
		private delegate int get_importanceDelegate(IntPtr @this);

		// Token: 0x02000186 RID: 390
		// (Invoke) Token: 0x0600070B RID: 1803
		private delegate void set_importanceDelegate(IntPtr @this, int value);

		// Token: 0x02000187 RID: 391
		// (Invoke) Token: 0x0600070D RID: 1805
		private delegate UnityEngine.Rendering.ReflectionProbeRefreshMode get_refreshModeDelegate(IntPtr @this);

		// Token: 0x02000188 RID: 392
		// (Invoke) Token: 0x0600070F RID: 1807
		private delegate void set_timeSlicingModeDelegate(IntPtr @this, UnityEngine.Rendering.ReflectionProbeTimeSlicingMode value);

		// Token: 0x02000189 RID: 393
		// (Invoke) Token: 0x06000711 RID: 1809
		private delegate IntPtr get_bakedTextureDelegate(IntPtr @this);

		// Token: 0x0200018A RID: 394
		// (Invoke) Token: 0x06000713 RID: 1811
		private delegate void set_bakedTextureDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200018B RID: 395
		// (Invoke) Token: 0x06000715 RID: 1813
		private delegate IntPtr get_customBakedTextureDelegate(IntPtr @this);

		// Token: 0x0200018C RID: 396
		// (Invoke) Token: 0x06000717 RID: 1815
		private delegate void set_customBakedTextureDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200018D RID: 397
		// (Invoke) Token: 0x06000719 RID: 1817
		private delegate IntPtr get_realtimeTextureDelegate(IntPtr @this);

		// Token: 0x0200018E RID: 398
		// (Invoke) Token: 0x0600071B RID: 1819
		private delegate void set_realtimeTextureDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200018F RID: 399
		// (Invoke) Token: 0x0600071D RID: 1821
		private delegate IntPtr get_textureDelegate(IntPtr @this);

		// Token: 0x02000190 RID: 400
		// (Invoke) Token: 0x0600071F RID: 1823
		private delegate void ResetDelegate(IntPtr @this);

		// Token: 0x02000191 RID: 401
		// (Invoke) Token: 0x06000721 RID: 1825
		private delegate bool BlendCubemapDelegate(IntPtr src, IntPtr dst, float blend, IntPtr target);

		// Token: 0x02000192 RID: 402
		// (Invoke) Token: 0x06000723 RID: 1827
		private delegate void UpdateCachedStateDelegate();

		// Token: 0x02000193 RID: 403
		// (Invoke) Token: 0x06000725 RID: 1829
		private delegate int get_minBakedCubemapResolutionDelegate();

		// Token: 0x02000194 RID: 404
		// (Invoke) Token: 0x06000727 RID: 1831
		private delegate int get_maxBakedCubemapResolutionDelegate();

		// Token: 0x02000195 RID: 405
		// (Invoke) Token: 0x06000729 RID: 1833
		private delegate void get_center_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000196 RID: 406
		// (Invoke) Token: 0x0600072B RID: 1835
		private delegate void set_center_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000197 RID: 407
		// (Invoke) Token: 0x0600072D RID: 1837
		private delegate void get_bounds_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000198 RID: 408
		// (Invoke) Token: 0x0600072F RID: 1839
		private delegate void get_backgroundColor_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000199 RID: 409
		// (Invoke) Token: 0x06000731 RID: 1841
		private delegate void set_backgroundColor_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200019A RID: 410
		// (Invoke) Token: 0x06000733 RID: 1843
		private delegate void get_textureHDRDecodeValues_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);
	}
}
