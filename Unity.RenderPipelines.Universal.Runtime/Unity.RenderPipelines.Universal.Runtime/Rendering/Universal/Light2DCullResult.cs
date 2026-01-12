using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000036 RID: 54
	public class Light2DCullResult : Object
	{
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000328 RID: 808 RVA: 0x0001172C File Offset: 0x0000F92C
		public unsafe virtual List<Light2D> visibleLights
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DCullResult.NativeMethodInfoPtr_get_visibleLights_Public_Virtual_Final_New_get_List_1_Light2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Light2D>>(intPtr3) : null;
			}
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00011784 File Offset: 0x0000F984
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 722980, XrefRangeEnd = 722988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsSceneLit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DCullResult.NativeMethodInfoPtr_IsSceneLit_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600032A RID: 810 RVA: 0x000117D4 File Offset: 0x0000F9D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 722988, XrefRangeEnd = 723003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual LightStats GetLightStatsByLayer(int layer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref layer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DCullResult.NativeMethodInfoPtr_GetLightStatsByLayer_Public_Virtual_Final_New_LightStats_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00011838 File Offset: 0x0000FA38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 723065, RefRangeEnd = 723066, XrefRangeStart = 723003, XrefRangeEnd = 723065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupCulling(ref ScriptableCullingParameters cullingParameters, Camera camera)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &cullingParameters;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DCullResult.NativeMethodInfoPtr_SetupCulling_Public_Void_byref_ScriptableCullingParameters_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600032C RID: 812 RVA: 0x000118A8 File Offset: 0x0000FAA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 723066, XrefRangeEnd = 723075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Light2DCullResult()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Light2DCullResult>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DCullResult.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600032D RID: 813 RVA: 0x000118F4 File Offset: 0x0000FAF4
		// Note: this type is marked as 'beforefieldinit'.
		static Light2DCullResult()
		{
			Il2CppClassPointerStore<Light2DCullResult>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "Light2DCullResult");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Light2DCullResult>.NativeClassPtr);
			Light2DCullResult.NativeFieldInfoPtr_m_VisibleLights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Light2DCullResult>.NativeClassPtr, "m_VisibleLights");
			Light2DCullResult.NativeMethodInfoPtr_get_visibleLights_Public_Virtual_Final_New_get_List_1_Light2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DCullResult>.NativeClassPtr, 100663662);
			Light2DCullResult.NativeMethodInfoPtr_IsSceneLit_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DCullResult>.NativeClassPtr, 100663663);
			Light2DCullResult.NativeMethodInfoPtr_GetLightStatsByLayer_Public_Virtual_Final_New_LightStats_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DCullResult>.NativeClassPtr, 100663664);
			Light2DCullResult.NativeMethodInfoPtr_SetupCulling_Public_Void_byref_ScriptableCullingParameters_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DCullResult>.NativeClassPtr, 100663665);
			Light2DCullResult.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DCullResult>.NativeClassPtr, 100663666);
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public Light2DCullResult(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600032F RID: 815 RVA: 0x0001199C File Offset: 0x0000FB9C
		// (set) Token: 0x06000330 RID: 816 RVA: 0x000119D0 File Offset: 0x0000FBD0
		public unsafe List<Light2D> m_VisibleLights
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Light2DCullResult.NativeFieldInfoPtr_m_VisibleLights);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Light2D>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Light2DCullResult.NativeFieldInfoPtr_m_VisibleLights), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002A3 RID: 675
		private static readonly IntPtr NativeFieldInfoPtr_m_VisibleLights;

		// Token: 0x040002A4 RID: 676
		private static readonly IntPtr NativeMethodInfoPtr_get_visibleLights_Public_Virtual_Final_New_get_List_1_Light2D_0;

		// Token: 0x040002A5 RID: 677
		private static readonly IntPtr NativeMethodInfoPtr_IsSceneLit_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x040002A6 RID: 678
		private static readonly IntPtr NativeMethodInfoPtr_GetLightStatsByLayer_Public_Virtual_Final_New_LightStats_Int32_0;

		// Token: 0x040002A7 RID: 679
		private static readonly IntPtr NativeMethodInfoPtr_SetupCulling_Public_Void_byref_ScriptableCullingParameters_Camera_0;

		// Token: 0x040002A8 RID: 680
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000037 RID: 55
		[ObfuscatedName("UnityEngine.Rendering.Universal.Light2DCullResult/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique : Object
		{
			// Token: 0x06000331 RID: 817 RVA: 0x000119F8 File Offset: 0x0000FBF8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Light2DCullResult.ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DCullResult.ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000332 RID: 818 RVA: 0x00011A44 File Offset: 0x0000FC44
			[CallerCount(0)]
			public unsafe int _SetupCulling_b__5_0(Light2D l1, Light2D l2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(l1);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(l2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DCullResult.ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique.NativeMethodInfoPtr__SetupCulling_b__5_0_Internal_Int32_Light2D_Light2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000333 RID: 819 RVA: 0x00011AC4 File Offset: 0x0000FCC4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique()
			{
				Il2CppClassPointerStore<Light2DCullResult.ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Light2DCullResult>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Light2DCullResult.ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique>.NativeClassPtr);
				Light2DCullResult.ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Light2DCullResult.ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique>.NativeClassPtr, "<>9");
				Light2DCullResult.ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique.NativeFieldInfoPtr___9__5_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Light2DCullResult.ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique>.NativeClassPtr, "<>9__5_0");
				Light2DCullResult.ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DCullResult.ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique>.NativeClassPtr, 100663668);
				Light2DCullResult.ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique.NativeMethodInfoPtr__SetupCulling_b__5_0_Internal_Int32_Light2D_Light2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DCullResult.ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique>.NativeClassPtr, 100663669);
			}

			// Token: 0x06000334 RID: 820 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000109 RID: 265
			// (get) Token: 0x06000335 RID: 821 RVA: 0x00011B40 File Offset: 0x0000FD40
			// (set) Token: 0x06000336 RID: 822 RVA: 0x00011B6B File Offset: 0x0000FD6B
			public unsafe static Light2DCullResult.ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Light2DCullResult.ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Light2DCullResult.ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Light2DCullResult.ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700010A RID: 266
			// (get) Token: 0x06000337 RID: 823 RVA: 0x00011B80 File Offset: 0x0000FD80
			// (set) Token: 0x06000338 RID: 824 RVA: 0x00011BAB File Offset: 0x0000FDAB
			public unsafe static Comparison<Light2D> __9__5_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Light2DCullResult.ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique.NativeFieldInfoPtr___9__5_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<Light2D>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Light2DCullResult.ObjectCompilerGeneratedNPrivateSealedObCo1LiUnique.NativeFieldInfoPtr___9__5_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002A9 RID: 681
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040002AA RID: 682
			private static readonly IntPtr NativeFieldInfoPtr___9__5_0;

			// Token: 0x040002AB RID: 683
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002AC RID: 684
			private static readonly IntPtr NativeMethodInfoPtr__SetupCulling_b__5_0_Internal_Int32_Light2D_Light2D_0;
		}
	}
}
