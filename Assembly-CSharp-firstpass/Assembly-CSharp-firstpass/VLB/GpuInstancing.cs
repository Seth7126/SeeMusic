using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace VLB
{
	// Token: 0x0200001C RID: 28
	public static class GpuInstancing : global::Il2CppSystem.Object
	{
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00008558 File Offset: 0x00006758
		public unsafe static bool forceEnableDepthBlend
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1030743, XrefRangeEnd = 1030744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GpuInstancing.NativeMethodInfoPtr_get_forceEnableDepthBlend_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000859C File Offset: 0x0000679C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1030744, XrefRangeEnd = 1030750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetMaterialProperties(Material material, bool enableInstancing)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enableInstancing;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GpuInstancing.NativeMethodInfoPtr_SetMaterialProperties_Public_Static_Void_Material_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x000085FC File Offset: 0x000067FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1030750, XrefRangeEnd = 1030765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CanBeBatched(VolumetricLightBeam beamA, VolumetricLightBeam beamB, ref string reasons)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(beamA);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(beamB);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(reasons);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(GpuInstancing.NativeMethodInfoPtr_CanBeBatched_Public_Static_Boolean_VolumetricLightBeam_VolumetricLightBeam_byref_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			reasons = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000869C File Offset: 0x0000689C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1030782, RefRangeEnd = 1030784, XrefRangeStart = 1030765, XrefRangeEnd = 1030782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CanBeBatched(VolumetricLightBeam beam, ref string reason)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(beam);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(reason);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(GpuInstancing.NativeMethodInfoPtr_CanBeBatched_Public_Static_Boolean_VolumetricLightBeam_byref_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			reason = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00008724 File Offset: 0x00006924
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1030795, RefRangeEnd = 1030801, XrefRangeStart = 1030784, XrefRangeEnd = 1030795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AppendErrorMessage(ref string message, string toAppend)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.ManagedStringToIl2Cpp(message);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(toAppend);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(GpuInstancing.NativeMethodInfoPtr_AppendErrorMessage_Private_Static_Void_byref_String_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			message = IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x000087A0 File Offset: 0x000069A0
		// Note: this type is marked as 'beforefieldinit'.
		static GpuInstancing()
		{
			Il2CppClassPointerStore<GpuInstancing>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "VLB", "GpuInstancing");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GpuInstancing>.NativeClassPtr);
			GpuInstancing.NativeFieldInfoPtr_isSupported = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GpuInstancing>.NativeClassPtr, "isSupported");
			GpuInstancing.NativeMethodInfoPtr_get_forceEnableDepthBlend_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GpuInstancing>.NativeClassPtr, 100663430);
			GpuInstancing.NativeMethodInfoPtr_SetMaterialProperties_Public_Static_Void_Material_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GpuInstancing>.NativeClassPtr, 100663431);
			GpuInstancing.NativeMethodInfoPtr_CanBeBatched_Public_Static_Boolean_VolumetricLightBeam_VolumetricLightBeam_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GpuInstancing>.NativeClassPtr, 100663432);
			GpuInstancing.NativeMethodInfoPtr_CanBeBatched_Public_Static_Boolean_VolumetricLightBeam_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GpuInstancing>.NativeClassPtr, 100663433);
			GpuInstancing.NativeMethodInfoPtr_AppendErrorMessage_Private_Static_Void_byref_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GpuInstancing>.NativeClassPtr, 100663434);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x000027A0 File Offset: 0x000009A0
		public GpuInstancing(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x00008848 File Offset: 0x00006A48
		// (set) Token: 0x060001B9 RID: 441 RVA: 0x00008866 File Offset: 0x00006A66
		public unsafe static bool isSupported
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(GpuInstancing.NativeFieldInfoPtr_isSupported, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GpuInstancing.NativeFieldInfoPtr_isSupported, (void*)(&value));
			}
		}

		// Token: 0x0400013B RID: 315
		private static readonly IntPtr NativeFieldInfoPtr_isSupported;

		// Token: 0x0400013C RID: 316
		private static readonly IntPtr NativeMethodInfoPtr_get_forceEnableDepthBlend_Public_Static_get_Boolean_0;

		// Token: 0x0400013D RID: 317
		private static readonly IntPtr NativeMethodInfoPtr_SetMaterialProperties_Public_Static_Void_Material_Boolean_0;

		// Token: 0x0400013E RID: 318
		private static readonly IntPtr NativeMethodInfoPtr_CanBeBatched_Public_Static_Boolean_VolumetricLightBeam_VolumetricLightBeam_byref_String_0;

		// Token: 0x0400013F RID: 319
		private static readonly IntPtr NativeMethodInfoPtr_CanBeBatched_Public_Static_Boolean_VolumetricLightBeam_byref_String_0;

		// Token: 0x04000140 RID: 320
		private static readonly IntPtr NativeMethodInfoPtr_AppendErrorMessage_Private_Static_Void_byref_String_String_0;
	}
}
