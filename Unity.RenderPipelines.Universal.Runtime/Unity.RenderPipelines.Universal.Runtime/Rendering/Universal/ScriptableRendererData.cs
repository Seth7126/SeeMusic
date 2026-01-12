using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200013B RID: 315
	public class ScriptableRendererData : ScriptableObject
	{
		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x0600122D RID: 4653 RVA: 0x00051EBC File Offset: 0x000500BC
		// (set) Token: 0x0600122E RID: 4654 RVA: 0x00051F0C File Offset: 0x0005010C
		public unsafe bool isInvalidated
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 517541, RefRangeEnd = 517542, XrefRangeStart = 517541, XrefRangeEnd = 517542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRendererData.NativeMethodInfoPtr_get_isInvalidated_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRendererData.NativeMethodInfoPtr_set_isInvalidated_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600122F RID: 4655 RVA: 0x00051F60 File Offset: 0x00050160
		[CallerCount(0)]
		public unsafe virtual ScriptableRenderer Create()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptableRendererData.NativeMethodInfoPtr_Create_Protected_Abstract_Virtual_New_ScriptableRenderer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScriptableRenderer>(intPtr3) : null;
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06001230 RID: 4656 RVA: 0x00051FC4 File Offset: 0x000501C4
		public unsafe List<ScriptableRendererFeature> rendererFeatures
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRendererData.NativeMethodInfoPtr_get_rendererFeatures_Public_get_List_1_ScriptableRendererFeature_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<ScriptableRendererFeature>>(intPtr3) : null;
			}
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x0005201C File Offset: 0x0005021C
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 736008, RefRangeEnd = 736022, XrefRangeStart = 736008, XrefRangeEnd = 736008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void SetDirty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRendererData.NativeMethodInfoPtr_SetDirty_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x00052060 File Offset: 0x00050260
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 736022, RefRangeEnd = 736024, XrefRangeStart = 736022, XrefRangeEnd = 736022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptableRenderer InternalCreateRenderer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRendererData.NativeMethodInfoPtr_InternalCreateRenderer_Internal_ScriptableRenderer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScriptableRenderer>(intPtr3) : null;
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x000520B8 File Offset: 0x000502B8
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 736008, RefRangeEnd = 736022, XrefRangeStart = 736008, XrefRangeEnd = 736022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnValidate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptableRendererData.NativeMethodInfoPtr_OnValidate_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x00052108 File Offset: 0x00050308
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 736008, RefRangeEnd = 736022, XrefRangeStart = 736008, XrefRangeEnd = 736022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptableRendererData.NativeMethodInfoPtr_OnEnable_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06001235 RID: 4661 RVA: 0x00052158 File Offset: 0x00050358
		// (set) Token: 0x06001236 RID: 4662 RVA: 0x000521A8 File Offset: 0x000503A8
		public unsafe bool useNativeRenderPass
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRendererData.NativeMethodInfoPtr_get_useNativeRenderPass_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRendererData.NativeMethodInfoPtr_set_useNativeRenderPass_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001237 RID: 4663 RVA: 0x000521FC File Offset: 0x000503FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 736024, XrefRangeEnd = 736050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetRendererFeature<T>(out T rendererFeature) where T : ScriptableRendererFeature
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				IntPtr intPtr2;
				if (!typeof(T).IsValueType)
				{
					intPtr = 0;
					intPtr2 = &intPtr;
				}
				else
				{
					intPtr2 = ref rendererFeature;
				}
				ptr2 = intPtr2;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ScriptableRendererData.MethodInfoStoreGeneric_TryGetRendererFeature_Internal_Boolean_byref_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				if (!typeof(T).IsValueType)
				{
					IntPtr intPtr5 = intPtr;
					rendererFeature = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
				}
				return *IL2CPP.il2cpp_object_unbox(intPtr3);
			}
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x000522B0 File Offset: 0x000504B0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 736066, RefRangeEnd = 736069, XrefRangeStart = 736050, XrefRangeEnd = 736066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptableRendererData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptableRendererData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRendererData.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x000522FC File Offset: 0x000504FC
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptableRendererData()
		{
			Il2CppClassPointerStore<ScriptableRendererData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ScriptableRendererData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptableRendererData>.NativeClassPtr);
			ScriptableRendererData.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRendererData>.NativeClassPtr, "<isInvalidated>k__BackingField");
			ScriptableRendererData.NativeFieldInfoPtr_debugShaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRendererData>.NativeClassPtr, "debugShaders");
			ScriptableRendererData.NativeFieldInfoPtr_m_RendererFeatures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRendererData>.NativeClassPtr, "m_RendererFeatures");
			ScriptableRendererData.NativeFieldInfoPtr_m_RendererFeatureMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRendererData>.NativeClassPtr, "m_RendererFeatureMap");
			ScriptableRendererData.NativeFieldInfoPtr_m_UseNativeRenderPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRendererData>.NativeClassPtr, "m_UseNativeRenderPass");
			ScriptableRendererData.NativeMethodInfoPtr_get_isInvalidated_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRendererData>.NativeClassPtr, 100665013);
			ScriptableRendererData.NativeMethodInfoPtr_set_isInvalidated_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRendererData>.NativeClassPtr, 100665014);
			ScriptableRendererData.NativeMethodInfoPtr_Create_Protected_Abstract_Virtual_New_ScriptableRenderer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRendererData>.NativeClassPtr, 100665015);
			ScriptableRendererData.NativeMethodInfoPtr_get_rendererFeatures_Public_get_List_1_ScriptableRendererFeature_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRendererData>.NativeClassPtr, 100665016);
			ScriptableRendererData.NativeMethodInfoPtr_SetDirty_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRendererData>.NativeClassPtr, 100665017);
			ScriptableRendererData.NativeMethodInfoPtr_InternalCreateRenderer_Internal_ScriptableRenderer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRendererData>.NativeClassPtr, 100665018);
			ScriptableRendererData.NativeMethodInfoPtr_OnValidate_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRendererData>.NativeClassPtr, 100665019);
			ScriptableRendererData.NativeMethodInfoPtr_OnEnable_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRendererData>.NativeClassPtr, 100665020);
			ScriptableRendererData.NativeMethodInfoPtr_get_useNativeRenderPass_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRendererData>.NativeClassPtr, 100665021);
			ScriptableRendererData.NativeMethodInfoPtr_set_useNativeRenderPass_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRendererData>.NativeClassPtr, 100665022);
			ScriptableRendererData.NativeMethodInfoPtr_TryGetRendererFeature_Internal_Boolean_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRendererData>.NativeClassPtr, 100665023);
			ScriptableRendererData.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRendererData>.NativeClassPtr, 100665024);
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x0001D0DC File Offset: 0x0001B2DC
		public ScriptableRendererData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x0600123B RID: 4667 RVA: 0x00052480 File Offset: 0x00050680
		// (set) Token: 0x0600123C RID: 4668 RVA: 0x000524A8 File Offset: 0x000506A8
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRendererData.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRendererData.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x0600123D RID: 4669 RVA: 0x000524CC File Offset: 0x000506CC
		// (set) Token: 0x0600123E RID: 4670 RVA: 0x00052500 File Offset: 0x00050700
		public unsafe ScriptableRendererData.DebugShaderResources debugShaders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRendererData.NativeFieldInfoPtr_debugShaders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptableRendererData.DebugShaderResources>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRendererData.NativeFieldInfoPtr_debugShaders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x0600123F RID: 4671 RVA: 0x00052528 File Offset: 0x00050728
		// (set) Token: 0x06001240 RID: 4672 RVA: 0x0005255C File Offset: 0x0005075C
		public unsafe List<ScriptableRendererFeature> m_RendererFeatures
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRendererData.NativeFieldInfoPtr_m_RendererFeatures);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ScriptableRendererFeature>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRendererData.NativeFieldInfoPtr_m_RendererFeatures), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06001241 RID: 4673 RVA: 0x00052584 File Offset: 0x00050784
		// (set) Token: 0x06001242 RID: 4674 RVA: 0x000525B8 File Offset: 0x000507B8
		public unsafe List<long> m_RendererFeatureMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRendererData.NativeFieldInfoPtr_m_RendererFeatureMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<long>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRendererData.NativeFieldInfoPtr_m_RendererFeatureMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06001243 RID: 4675 RVA: 0x000525E0 File Offset: 0x000507E0
		// (set) Token: 0x06001244 RID: 4676 RVA: 0x00052608 File Offset: 0x00050808
		public unsafe bool m_UseNativeRenderPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRendererData.NativeFieldInfoPtr_m_UseNativeRenderPass);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRendererData.NativeFieldInfoPtr_m_UseNativeRenderPass)) = value;
			}
		}

		// Token: 0x04000CFD RID: 3325
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000CFE RID: 3326
		private static readonly IntPtr NativeFieldInfoPtr_debugShaders;

		// Token: 0x04000CFF RID: 3327
		private static readonly IntPtr NativeFieldInfoPtr_m_RendererFeatures;

		// Token: 0x04000D00 RID: 3328
		private static readonly IntPtr NativeFieldInfoPtr_m_RendererFeatureMap;

		// Token: 0x04000D01 RID: 3329
		private static readonly IntPtr NativeFieldInfoPtr_m_UseNativeRenderPass;

		// Token: 0x04000D02 RID: 3330
		private static readonly IntPtr NativeMethodInfoPtr_get_isInvalidated_Internal_get_Boolean_0;

		// Token: 0x04000D03 RID: 3331
		private static readonly IntPtr NativeMethodInfoPtr_set_isInvalidated_Internal_set_Void_Boolean_0;

		// Token: 0x04000D04 RID: 3332
		private static readonly IntPtr NativeMethodInfoPtr_Create_Protected_Abstract_Virtual_New_ScriptableRenderer_0;

		// Token: 0x04000D05 RID: 3333
		private static readonly IntPtr NativeMethodInfoPtr_get_rendererFeatures_Public_get_List_1_ScriptableRendererFeature_0;

		// Token: 0x04000D06 RID: 3334
		private static readonly IntPtr NativeMethodInfoPtr_SetDirty_Public_Void_0;

		// Token: 0x04000D07 RID: 3335
		private static readonly IntPtr NativeMethodInfoPtr_InternalCreateRenderer_Internal_ScriptableRenderer_0;

		// Token: 0x04000D08 RID: 3336
		private static readonly IntPtr NativeMethodInfoPtr_OnValidate_Protected_Virtual_New_Void_0;

		// Token: 0x04000D09 RID: 3337
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_New_Void_0;

		// Token: 0x04000D0A RID: 3338
		private static readonly IntPtr NativeMethodInfoPtr_get_useNativeRenderPass_Public_get_Boolean_0;

		// Token: 0x04000D0B RID: 3339
		private static readonly IntPtr NativeMethodInfoPtr_set_useNativeRenderPass_Public_set_Void_Boolean_0;

		// Token: 0x04000D0C RID: 3340
		private static readonly IntPtr NativeMethodInfoPtr_TryGetRendererFeature_Internal_Boolean_byref_T_0;

		// Token: 0x04000D0D RID: 3341
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x0200013C RID: 316
		[Serializable]
		public sealed class DebugShaderResources : Object
		{
			// Token: 0x06001245 RID: 4677 RVA: 0x0005262C File Offset: 0x0005082C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DebugShaderResources()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptableRendererData.DebugShaderResources>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRendererData.DebugShaderResources.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001246 RID: 4678 RVA: 0x00052678 File Offset: 0x00050878
			// Note: this type is marked as 'beforefieldinit'.
			static DebugShaderResources()
			{
				Il2CppClassPointerStore<ScriptableRendererData.DebugShaderResources>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScriptableRendererData>.NativeClassPtr, "DebugShaderResources");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptableRendererData.DebugShaderResources>.NativeClassPtr);
				ScriptableRendererData.DebugShaderResources.NativeFieldInfoPtr_debugReplacementPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRendererData.DebugShaderResources>.NativeClassPtr, "debugReplacementPS");
				ScriptableRendererData.DebugShaderResources.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRendererData.DebugShaderResources>.NativeClassPtr, 100665025);
			}

			// Token: 0x06001247 RID: 4679 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public DebugShaderResources(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700065A RID: 1626
			// (get) Token: 0x06001248 RID: 4680 RVA: 0x000526CC File Offset: 0x000508CC
			// (set) Token: 0x06001249 RID: 4681 RVA: 0x00052700 File Offset: 0x00050900
			public unsafe Shader debugReplacementPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRendererData.DebugShaderResources.NativeFieldInfoPtr_debugReplacementPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRendererData.DebugShaderResources.NativeFieldInfoPtr_debugReplacementPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000D0E RID: 3342
			private static readonly IntPtr NativeFieldInfoPtr_debugReplacementPS;

			// Token: 0x04000D0F RID: 3343
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200013D RID: 317
		private sealed class MethodInfoStoreGeneric_TryGetRendererFeature_Internal_Boolean_byref_T_0<T>
		{
			// Token: 0x04000D10 RID: 3344
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ScriptableRendererData.NativeMethodInfoPtr_TryGetRendererFeature_Internal_Boolean_byref_T_0, Il2CppClassPointerStore<ScriptableRendererData>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
