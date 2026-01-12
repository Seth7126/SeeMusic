using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngineInternal;

namespace UnityEngine
{
	// Token: 0x02000295 RID: 661
	public class Renderer : Component
	{
		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000D3B RID: 3387 RVA: 0x00027234 File Offset: 0x00025434
		// (set) Token: 0x06000D5D RID: 3421 RVA: 0x00028298 File Offset: 0x00026498
		public unsafe Bounds bounds
		{
			[CallerCount(34)]
			[CachedScanResults(RefRangeStart = 763778, RefRangeEnd = 763812, XrefRangeStart = 763776, XrefRangeEnd = 763778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.set_bounds_Injected(ref value);
			}
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x00027284 File Offset: 0x00025484
		[CallerCount(356)]
		[CachedScanResults(RefRangeStart = 763814, RefRangeEnd = 764170, XrefRangeStart = 763812, XrefRangeEnd = 763814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Material GetMaterial()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_GetMaterial_Private_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x000272DC File Offset: 0x000254DC
		[CallerCount(99)]
		[CachedScanResults(RefRangeStart = 764172, RefRangeEnd = 764271, XrefRangeStart = 764170, XrefRangeEnd = 764172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Material GetSharedMaterial()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_GetSharedMaterial_Private_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x00027334 File Offset: 0x00025534
		[CallerCount(112)]
		[CachedScanResults(RefRangeStart = 764273, RefRangeEnd = 764385, XrefRangeStart = 764271, XrefRangeEnd = 764273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMaterial(Material m)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_SetMaterial_Private_Void_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x00027390 File Offset: 0x00025590
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 764387, RefRangeEnd = 764392, XrefRangeStart = 764385, XrefRangeEnd = 764387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Material> GetMaterialArray()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_GetMaterialArray_Private_Il2CppReferenceArray_1_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr3) : null;
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x000273E8 File Offset: 0x000255E8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 764394, RefRangeEnd = 764398, XrefRangeStart = 764392, XrefRangeEnd = 764394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMaterialArray(Il2CppReferenceArray<Material> m)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_SetMaterialArray_Private_Void_Il2CppReferenceArray_1_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x00027444 File Offset: 0x00025644
		[CallerCount(83)]
		[CachedScanResults(RefRangeStart = 764400, RefRangeEnd = 764483, XrefRangeStart = 764398, XrefRangeEnd = 764400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_SetPropertyBlock(MaterialPropertyBlock properties)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(properties);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_Internal_SetPropertyBlock_Internal_Void_MaterialPropertyBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x000274A0 File Offset: 0x000256A0
		[CallerCount(87)]
		[CachedScanResults(RefRangeStart = 764485, RefRangeEnd = 764572, XrefRangeStart = 764483, XrefRangeEnd = 764485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_GetPropertyBlock(MaterialPropertyBlock dest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_Internal_GetPropertyBlock_Internal_Void_MaterialPropertyBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x000274FC File Offset: 0x000256FC
		[CallerCount(83)]
		[CachedScanResults(RefRangeStart = 764400, RefRangeEnd = 764483, XrefRangeStart = 764400, XrefRangeEnd = 764483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPropertyBlock(MaterialPropertyBlock properties)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(properties);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_SetPropertyBlock_Public_Void_MaterialPropertyBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x00027558 File Offset: 0x00025758
		[CallerCount(87)]
		[CachedScanResults(RefRangeStart = 764485, RefRangeEnd = 764572, XrefRangeStart = 764485, XrefRangeEnd = 764572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetPropertyBlock(MaterialPropertyBlock properties)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(properties);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_GetPropertyBlock_Public_Void_MaterialPropertyBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000D45 RID: 3397 RVA: 0x000275B4 File Offset: 0x000257B4
		// (set) Token: 0x06000D46 RID: 3398 RVA: 0x00027604 File Offset: 0x00025804
		public unsafe bool enabled
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 764574, RefRangeEnd = 764583, XrefRangeStart = 764572, XrefRangeEnd = 764574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_get_enabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(35)]
			[CachedScanResults(RefRangeStart = 764585, RefRangeEnd = 764620, XrefRangeStart = 764583, XrefRangeEnd = 764585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_set_enabled_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000D6C RID: 3436 RVA: 0x000283BD File Offset: 0x000265BD
		// (set) Token: 0x06000D47 RID: 3399 RVA: 0x00027658 File Offset: 0x00025858
		public unsafe UnityEngine.Rendering.ShadowCastingMode shadowCastingMode
		{
			get
			{
				return Renderer.get_shadowCastingModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 764622, RefRangeEnd = 764629, XrefRangeStart = 764620, XrefRangeEnd = 764622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_set_shadowCastingMode_Public_set_Void_ShadowCastingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000D6D RID: 3437 RVA: 0x000283CF File Offset: 0x000265CF
		// (set) Token: 0x06000D48 RID: 3400 RVA: 0x000276AC File Offset: 0x000258AC
		public unsafe bool receiveShadows
		{
			get
			{
				return Renderer.get_receiveShadowsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 764631, RefRangeEnd = 764636, XrefRangeStart = 764629, XrefRangeEnd = 764631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_set_receiveShadows_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000D6E RID: 3438 RVA: 0x000283E1 File Offset: 0x000265E1
		// (set) Token: 0x06000D49 RID: 3401 RVA: 0x00027700 File Offset: 0x00025900
		public unsafe bool forceRenderingOff
		{
			get
			{
				return Renderer.get_forceRenderingOffDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 764638, RefRangeEnd = 764639, XrefRangeStart = 764636, XrefRangeEnd = 764638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_set_forceRenderingOff_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000D75 RID: 3445 RVA: 0x00028467 File Offset: 0x00026667
		// (set) Token: 0x06000D4A RID: 3402 RVA: 0x00027754 File Offset: 0x00025954
		public unsafe UnityEngine.Rendering.LightProbeUsage lightProbeUsage
		{
			get
			{
				return Renderer.get_lightProbeUsageDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 764641, RefRangeEnd = 764643, XrefRangeStart = 764639, XrefRangeEnd = 764641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_set_lightProbeUsage_Public_set_Void_LightProbeUsage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000D76 RID: 3446 RVA: 0x00028479 File Offset: 0x00026679
		// (set) Token: 0x06000D4B RID: 3403 RVA: 0x000277A8 File Offset: 0x000259A8
		public unsafe UnityEngine.Rendering.ReflectionProbeUsage reflectionProbeUsage
		{
			get
			{
				return Renderer.get_reflectionProbeUsageDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 764645, RefRangeEnd = 764654, XrefRangeStart = 764643, XrefRangeEnd = 764645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_set_reflectionProbeUsage_Public_set_Void_ReflectionProbeUsage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000D77 RID: 3447 RVA: 0x0002848B File Offset: 0x0002668B
		// (set) Token: 0x06000D4C RID: 3404 RVA: 0x000277FC File Offset: 0x000259FC
		public unsafe uint renderingLayerMask
		{
			get
			{
				return Renderer.get_renderingLayerMaskDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 764656, RefRangeEnd = 764657, XrefRangeStart = 764654, XrefRangeEnd = 764656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_set_renderingLayerMask_Public_set_Void_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000D4D RID: 3405 RVA: 0x00027850 File Offset: 0x00025A50
		// (set) Token: 0x06000D4E RID: 3406 RVA: 0x000278A0 File Offset: 0x00025AA0
		public unsafe int sortingLayerID
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 764659, RefRangeEnd = 764663, XrefRangeStart = 764657, XrefRangeEnd = 764659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_get_sortingLayerID_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 764665, RefRangeEnd = 764674, XrefRangeStart = 764663, XrefRangeEnd = 764665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_set_sortingLayerID_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000D4F RID: 3407 RVA: 0x000278F4 File Offset: 0x00025AF4
		// (set) Token: 0x06000D50 RID: 3408 RVA: 0x00027944 File Offset: 0x00025B44
		public unsafe int sortingOrder
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 764676, RefRangeEnd = 764680, XrefRangeStart = 764674, XrefRangeEnd = 764676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_get_sortingOrder_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 764682, RefRangeEnd = 764690, XrefRangeStart = 764680, XrefRangeEnd = 764682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_set_sortingOrder_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000D51 RID: 3409 RVA: 0x00027998 File Offset: 0x00025B98
		// (set) Token: 0x06000D7E RID: 3454 RVA: 0x00028535 File Offset: 0x00026735
		public unsafe int sortingGroupID
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 764692, RefRangeEnd = 764694, XrefRangeStart = 764690, XrefRangeEnd = 764692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_get_sortingGroupID_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Renderer.set_sortingGroupIDDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000D52 RID: 3410 RVA: 0x000279E8 File Offset: 0x00025BE8
		// (set) Token: 0x06000D7F RID: 3455 RVA: 0x0002854B File Offset: 0x0002674B
		public unsafe int sortingGroupOrder
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 764696, RefRangeEnd = 764697, XrefRangeStart = 764694, XrefRangeEnd = 764696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_get_sortingGroupOrder_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Renderer.set_sortingGroupOrderDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000D80 RID: 3456 RVA: 0x00028561 File Offset: 0x00026761
		// (set) Token: 0x06000D53 RID: 3411 RVA: 0x00027A38 File Offset: 0x00025C38
		public unsafe bool allowOcclusionWhenDynamic
		{
			get
			{
				return Renderer.get_allowOcclusionWhenDynamicDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 764699, RefRangeEnd = 764700, XrefRangeStart = 764697, XrefRangeEnd = 764699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_set_allowOcclusionWhenDynamic_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000D54 RID: 3412 RVA: 0x00027A8C File Offset: 0x00025C8C
		// (set) Token: 0x06000D9A RID: 3482 RVA: 0x00028809 File Offset: 0x00026A09
		public unsafe Il2CppReferenceArray<Material> materials
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 764387, RefRangeEnd = 764392, XrefRangeStart = 764387, XrefRangeEnd = 764392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_get_materials_Public_get_Il2CppReferenceArray_1_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr3) : null;
			}
			set
			{
				this.SetMaterialArray(value);
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000D55 RID: 3413 RVA: 0x00027AE4 File Offset: 0x00025CE4
		// (set) Token: 0x06000D56 RID: 3414 RVA: 0x00027B3C File Offset: 0x00025D3C
		public unsafe Material material
		{
			[CallerCount(356)]
			[CachedScanResults(RefRangeStart = 763814, RefRangeEnd = 764170, XrefRangeStart = 763814, XrefRangeEnd = 764170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_get_material_Public_get_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
			[CallerCount(112)]
			[CachedScanResults(RefRangeStart = 764273, RefRangeEnd = 764385, XrefRangeStart = 764273, XrefRangeEnd = 764385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_set_material_Public_set_Void_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000D57 RID: 3415 RVA: 0x00027B98 File Offset: 0x00025D98
		// (set) Token: 0x06000D58 RID: 3416 RVA: 0x00027BF0 File Offset: 0x00025DF0
		public unsafe Material sharedMaterial
		{
			[CallerCount(99)]
			[CachedScanResults(RefRangeStart = 764172, RefRangeEnd = 764271, XrefRangeStart = 764172, XrefRangeEnd = 764271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_get_sharedMaterial_Public_get_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
			[CallerCount(112)]
			[CachedScanResults(RefRangeStart = 764273, RefRangeEnd = 764385, XrefRangeStart = 764273, XrefRangeEnd = 764385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_set_sharedMaterial_Public_set_Void_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000D9B RID: 3483 RVA: 0x00028814 File Offset: 0x00026A14
		// (set) Token: 0x06000D59 RID: 3417 RVA: 0x00027C4C File Offset: 0x00025E4C
		public unsafe Il2CppReferenceArray<Material> sharedMaterials
		{
			get
			{
				return this.GetSharedMaterialArray();
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 764394, RefRangeEnd = 764398, XrefRangeStart = 764394, XrefRangeEnd = 764398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_set_sharedMaterials_Public_set_Void_Il2CppReferenceArray_1_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x00027CA8 File Offset: 0x00025EA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 764700, XrefRangeEnd = 764702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_bounds_Injected(out Bounds ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer.NativeMethodInfoPtr_get_bounds_Injected_Private_Void_byref_Bounds_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x00027D00 File Offset: 0x00025F00
		// Note: this type is marked as 'beforefieldinit'.
		static Renderer()
		{
			Il2CppClassPointerStore<Renderer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "Renderer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Renderer>.NativeClassPtr);
			Renderer.NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664112);
			Renderer.NativeMethodInfoPtr_GetMaterial_Private_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664113);
			Renderer.NativeMethodInfoPtr_GetSharedMaterial_Private_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664114);
			Renderer.NativeMethodInfoPtr_SetMaterial_Private_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664115);
			Renderer.NativeMethodInfoPtr_GetMaterialArray_Private_Il2CppReferenceArray_1_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664116);
			Renderer.NativeMethodInfoPtr_SetMaterialArray_Private_Void_Il2CppReferenceArray_1_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664117);
			Renderer.NativeMethodInfoPtr_Internal_SetPropertyBlock_Internal_Void_MaterialPropertyBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664118);
			Renderer.NativeMethodInfoPtr_Internal_GetPropertyBlock_Internal_Void_MaterialPropertyBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664119);
			Renderer.NativeMethodInfoPtr_SetPropertyBlock_Public_Void_MaterialPropertyBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664120);
			Renderer.NativeMethodInfoPtr_GetPropertyBlock_Public_Void_MaterialPropertyBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664121);
			Renderer.NativeMethodInfoPtr_get_enabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664122);
			Renderer.NativeMethodInfoPtr_set_enabled_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664123);
			Renderer.NativeMethodInfoPtr_set_shadowCastingMode_Public_set_Void_ShadowCastingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664124);
			Renderer.NativeMethodInfoPtr_set_receiveShadows_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664125);
			Renderer.NativeMethodInfoPtr_set_forceRenderingOff_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664126);
			Renderer.NativeMethodInfoPtr_set_lightProbeUsage_Public_set_Void_LightProbeUsage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664127);
			Renderer.NativeMethodInfoPtr_set_reflectionProbeUsage_Public_set_Void_ReflectionProbeUsage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664128);
			Renderer.NativeMethodInfoPtr_set_renderingLayerMask_Public_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664129);
			Renderer.NativeMethodInfoPtr_get_sortingLayerID_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664130);
			Renderer.NativeMethodInfoPtr_set_sortingLayerID_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664131);
			Renderer.NativeMethodInfoPtr_get_sortingOrder_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664132);
			Renderer.NativeMethodInfoPtr_set_sortingOrder_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664133);
			Renderer.NativeMethodInfoPtr_get_sortingGroupID_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664134);
			Renderer.NativeMethodInfoPtr_get_sortingGroupOrder_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664135);
			Renderer.NativeMethodInfoPtr_set_allowOcclusionWhenDynamic_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664136);
			Renderer.NativeMethodInfoPtr_get_materials_Public_get_Il2CppReferenceArray_1_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664137);
			Renderer.NativeMethodInfoPtr_get_material_Public_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664138);
			Renderer.NativeMethodInfoPtr_set_material_Public_set_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664139);
			Renderer.NativeMethodInfoPtr_get_sharedMaterial_Public_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664140);
			Renderer.NativeMethodInfoPtr_set_sharedMaterial_Public_set_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664141);
			Renderer.NativeMethodInfoPtr_set_sharedMaterials_Public_set_Void_Il2CppReferenceArray_1_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664142);
			Renderer.NativeMethodInfoPtr_get_bounds_Injected_Private_Void_byref_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer>.NativeClassPtr, 100664143);
			Renderer.ResetBoundsDelegateField = IL2CPP.ResolveICall<Renderer.ResetBoundsDelegate>("UnityEngine.Renderer::ResetBounds");
			Renderer.ResetLocalBoundsDelegateField = IL2CPP.ResolveICall<Renderer.ResetLocalBoundsDelegate>("UnityEngine.Renderer::ResetLocalBounds");
			Renderer.CopyMaterialArrayDelegateField = IL2CPP.ResolveICall<Renderer.CopyMaterialArrayDelegate>("UnityEngine.Renderer::CopyMaterialArray");
			Renderer.CopySharedMaterialArrayDelegateField = IL2CPP.ResolveICall<Renderer.CopySharedMaterialArrayDelegate>("UnityEngine.Renderer::CopySharedMaterialArray");
			Renderer.Internal_SetPropertyBlockMaterialIndexDelegateField = IL2CPP.ResolveICall<Renderer.Internal_SetPropertyBlockMaterialIndexDelegate>("UnityEngine.Renderer::Internal_SetPropertyBlockMaterialIndex");
			Renderer.Internal_GetPropertyBlockMaterialIndexDelegateField = IL2CPP.ResolveICall<Renderer.Internal_GetPropertyBlockMaterialIndexDelegate>("UnityEngine.Renderer::Internal_GetPropertyBlockMaterialIndex");
			Renderer.HasPropertyBlockDelegateField = IL2CPP.ResolveICall<Renderer.HasPropertyBlockDelegate>("UnityEngine.Renderer::HasPropertyBlock");
			Renderer.GetClosestReflectionProbesInternalDelegateField = IL2CPP.ResolveICall<Renderer.GetClosestReflectionProbesInternalDelegate>("UnityEngine.Renderer::GetClosestReflectionProbesInternal");
			Renderer.get_isVisibleDelegateField = IL2CPP.ResolveICall<Renderer.get_isVisibleDelegate>("UnityEngine.Renderer::get_isVisible");
			Renderer.get_shadowCastingModeDelegateField = IL2CPP.ResolveICall<Renderer.get_shadowCastingModeDelegate>("UnityEngine.Renderer::get_shadowCastingMode");
			Renderer.get_receiveShadowsDelegateField = IL2CPP.ResolveICall<Renderer.get_receiveShadowsDelegate>("UnityEngine.Renderer::get_receiveShadows");
			Renderer.get_forceRenderingOffDelegateField = IL2CPP.ResolveICall<Renderer.get_forceRenderingOffDelegate>("UnityEngine.Renderer::get_forceRenderingOff");
			Renderer.GetIsStaticShadowCasterDelegateField = IL2CPP.ResolveICall<Renderer.GetIsStaticShadowCasterDelegate>("UnityEngine.Renderer::GetIsStaticShadowCaster");
			Renderer.SetIsStaticShadowCasterDelegateField = IL2CPP.ResolveICall<Renderer.SetIsStaticShadowCasterDelegate>("UnityEngine.Renderer::SetIsStaticShadowCaster");
			Renderer.get_motionVectorGenerationModeDelegateField = IL2CPP.ResolveICall<Renderer.get_motionVectorGenerationModeDelegate>("UnityEngine.Renderer::get_motionVectorGenerationMode");
			Renderer.set_motionVectorGenerationModeDelegateField = IL2CPP.ResolveICall<Renderer.set_motionVectorGenerationModeDelegate>("UnityEngine.Renderer::set_motionVectorGenerationMode");
			Renderer.get_lightProbeUsageDelegateField = IL2CPP.ResolveICall<Renderer.get_lightProbeUsageDelegate>("UnityEngine.Renderer::get_lightProbeUsage");
			Renderer.get_reflectionProbeUsageDelegateField = IL2CPP.ResolveICall<Renderer.get_reflectionProbeUsageDelegate>("UnityEngine.Renderer::get_reflectionProbeUsage");
			Renderer.get_renderingLayerMaskDelegateField = IL2CPP.ResolveICall<Renderer.get_renderingLayerMaskDelegate>("UnityEngine.Renderer::get_renderingLayerMask");
			Renderer.get_rendererPriorityDelegateField = IL2CPP.ResolveICall<Renderer.get_rendererPriorityDelegate>("UnityEngine.Renderer::get_rendererPriority");
			Renderer.set_rendererPriorityDelegateField = IL2CPP.ResolveICall<Renderer.set_rendererPriorityDelegate>("UnityEngine.Renderer::set_rendererPriority");
			Renderer.get_rayTracingModeDelegateField = IL2CPP.ResolveICall<Renderer.get_rayTracingModeDelegate>("UnityEngine.Renderer::get_rayTracingMode");
			Renderer.set_rayTracingModeDelegateField = IL2CPP.ResolveICall<Renderer.set_rayTracingModeDelegate>("UnityEngine.Renderer::set_rayTracingMode");
			Renderer.get_sortingLayerNameDelegateField = IL2CPP.ResolveICall<Renderer.get_sortingLayerNameDelegate>("UnityEngine.Renderer::get_sortingLayerName");
			Renderer.set_sortingLayerNameDelegateField = IL2CPP.ResolveICall<Renderer.set_sortingLayerNameDelegate>("UnityEngine.Renderer::set_sortingLayerName");
			Renderer.set_sortingGroupIDDelegateField = IL2CPP.ResolveICall<Renderer.set_sortingGroupIDDelegate>("UnityEngine.Renderer::set_sortingGroupID");
			Renderer.set_sortingGroupOrderDelegateField = IL2CPP.ResolveICall<Renderer.set_sortingGroupOrderDelegate>("UnityEngine.Renderer::set_sortingGroupOrder");
			Renderer.get_allowOcclusionWhenDynamicDelegateField = IL2CPP.ResolveICall<Renderer.get_allowOcclusionWhenDynamicDelegate>("UnityEngine.Renderer::get_allowOcclusionWhenDynamic");
			Renderer.get_staticBatchRootTransformDelegateField = IL2CPP.ResolveICall<Renderer.get_staticBatchRootTransformDelegate>("UnityEngine.Renderer::get_staticBatchRootTransform");
			Renderer.set_staticBatchRootTransformDelegateField = IL2CPP.ResolveICall<Renderer.set_staticBatchRootTransformDelegate>("UnityEngine.Renderer::set_staticBatchRootTransform");
			Renderer.get_staticBatchIndexDelegateField = IL2CPP.ResolveICall<Renderer.get_staticBatchIndexDelegate>("UnityEngine.Renderer::get_staticBatchIndex");
			Renderer.SetStaticBatchInfoDelegateField = IL2CPP.ResolveICall<Renderer.SetStaticBatchInfoDelegate>("UnityEngine.Renderer::SetStaticBatchInfo");
			Renderer.get_isPartOfStaticBatchDelegateField = IL2CPP.ResolveICall<Renderer.get_isPartOfStaticBatchDelegate>("UnityEngine.Renderer::get_isPartOfStaticBatch");
			Renderer.get_lightProbeProxyVolumeOverrideDelegateField = IL2CPP.ResolveICall<Renderer.get_lightProbeProxyVolumeOverrideDelegate>("UnityEngine.Renderer::get_lightProbeProxyVolumeOverride");
			Renderer.set_lightProbeProxyVolumeOverrideDelegateField = IL2CPP.ResolveICall<Renderer.set_lightProbeProxyVolumeOverrideDelegate>("UnityEngine.Renderer::set_lightProbeProxyVolumeOverride");
			Renderer.get_probeAnchorDelegateField = IL2CPP.ResolveICall<Renderer.get_probeAnchorDelegate>("UnityEngine.Renderer::get_probeAnchor");
			Renderer.set_probeAnchorDelegateField = IL2CPP.ResolveICall<Renderer.set_probeAnchorDelegate>("UnityEngine.Renderer::set_probeAnchor");
			Renderer.GetLightmapIndexDelegateField = IL2CPP.ResolveICall<Renderer.GetLightmapIndexDelegate>("UnityEngine.Renderer::GetLightmapIndex");
			Renderer.SetLightmapIndexDelegateField = IL2CPP.ResolveICall<Renderer.SetLightmapIndexDelegate>("UnityEngine.Renderer::SetLightmapIndex");
			Renderer.GetMaterialCountDelegateField = IL2CPP.ResolveICall<Renderer.GetMaterialCountDelegate>("UnityEngine.Renderer::GetMaterialCount");
			Renderer.GetSharedMaterialArrayDelegateField = IL2CPP.ResolveICall<Renderer.GetSharedMaterialArrayDelegate>("UnityEngine.Renderer::GetSharedMaterialArray");
			Renderer.set_bounds_InjectedDelegateField = IL2CPP.ResolveICall<Renderer.set_bounds_InjectedDelegate>("UnityEngine.Renderer::set_bounds_Injected");
			Renderer.get_localBounds_InjectedDelegateField = IL2CPP.ResolveICall<Renderer.get_localBounds_InjectedDelegate>("UnityEngine.Renderer::get_localBounds_Injected");
			Renderer.set_localBounds_InjectedDelegateField = IL2CPP.ResolveICall<Renderer.set_localBounds_InjectedDelegate>("UnityEngine.Renderer::set_localBounds_Injected");
			Renderer.SetStaticLightmapST_InjectedDelegateField = IL2CPP.ResolveICall<Renderer.SetStaticLightmapST_InjectedDelegate>("UnityEngine.Renderer::SetStaticLightmapST_Injected");
			Renderer.get_worldToLocalMatrix_InjectedDelegateField = IL2CPP.ResolveICall<Renderer.get_worldToLocalMatrix_InjectedDelegate>("UnityEngine.Renderer::get_worldToLocalMatrix_Injected");
			Renderer.get_localToWorldMatrix_InjectedDelegateField = IL2CPP.ResolveICall<Renderer.get_localToWorldMatrix_InjectedDelegate>("UnityEngine.Renderer::get_localToWorldMatrix_Injected");
			Renderer.GetLightmapST_InjectedDelegateField = IL2CPP.ResolveICall<Renderer.GetLightmapST_InjectedDelegate>("UnityEngine.Renderer::GetLightmapST_Injected");
			Renderer.SetLightmapST_InjectedDelegateField = IL2CPP.ResolveICall<Renderer.SetLightmapST_InjectedDelegate>("UnityEngine.Renderer::SetLightmapST_Injected");
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x0002828F File Offset: 0x0002648F
		public Renderer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000D5E RID: 3422 RVA: 0x000282A4 File Offset: 0x000264A4
		// (set) Token: 0x06000D5F RID: 3423 RVA: 0x000282BA File Offset: 0x000264BA
		public Bounds localBounds
		{
			get
			{
				Bounds bounds;
				this.get_localBounds_Injected(out bounds);
				return bounds;
			}
			set
			{
				this.set_localBounds_Injected(ref value);
			}
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x000282C4 File Offset: 0x000264C4
		public void ResetBounds()
		{
			Renderer.ResetBoundsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x000282D6 File Offset: 0x000264D6
		public void ResetLocalBounds()
		{
			Renderer.ResetLocalBoundsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x000282E8 File Offset: 0x000264E8
		public void SetStaticLightmapST(Vector4 st)
		{
			this.SetStaticLightmapST_Injected(ref st);
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x000282F2 File Offset: 0x000264F2
		public void CopyMaterialArray([Out] Il2CppReferenceArray<Material> m)
		{
			Renderer.CopyMaterialArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(m));
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x0002830D File Offset: 0x0002650D
		public void CopySharedMaterialArray([Out] Il2CppReferenceArray<Material> m)
		{
			Renderer.CopySharedMaterialArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(m));
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x00028328 File Offset: 0x00026528
		public void Internal_SetPropertyBlockMaterialIndex(MaterialPropertyBlock properties, int materialIndex)
		{
			Renderer.Internal_SetPropertyBlockMaterialIndexDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(properties), materialIndex);
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x00028347 File Offset: 0x00026547
		public void Internal_GetPropertyBlockMaterialIndex(MaterialPropertyBlock dest, int materialIndex)
		{
			Renderer.Internal_GetPropertyBlockMaterialIndexDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(dest), materialIndex);
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x00028366 File Offset: 0x00026566
		public bool HasPropertyBlock()
		{
			return Renderer.HasPropertyBlockDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x00028378 File Offset: 0x00026578
		public void SetPropertyBlock(MaterialPropertyBlock properties, int materialIndex)
		{
			this.Internal_SetPropertyBlockMaterialIndex(properties, materialIndex);
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x00028384 File Offset: 0x00026584
		public void GetPropertyBlock(MaterialPropertyBlock properties, int materialIndex)
		{
			this.Internal_GetPropertyBlockMaterialIndex(properties, materialIndex);
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x00028390 File Offset: 0x00026590
		public void GetClosestReflectionProbesInternal(Object result)
		{
			Renderer.GetClosestReflectionProbesInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(result));
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000D6B RID: 3435 RVA: 0x000283AB File Offset: 0x000265AB
		public bool isVisible
		{
			get
			{
				return Renderer.get_isVisibleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x000283F3 File Offset: 0x000265F3
		public bool GetIsStaticShadowCaster()
		{
			return Renderer.GetIsStaticShadowCasterDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x00028405 File Offset: 0x00026605
		public void SetIsStaticShadowCaster(bool value)
		{
			Renderer.SetIsStaticShadowCasterDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000D71 RID: 3441 RVA: 0x0002841C File Offset: 0x0002661C
		// (set) Token: 0x06000D72 RID: 3442 RVA: 0x00028434 File Offset: 0x00026634
		public bool staticShadowCaster
		{
			get
			{
				return this.GetIsStaticShadowCaster();
			}
			set
			{
				this.SetIsStaticShadowCaster(value);
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000D73 RID: 3443 RVA: 0x0002843F File Offset: 0x0002663F
		// (set) Token: 0x06000D74 RID: 3444 RVA: 0x00028451 File Offset: 0x00026651
		public MotionVectorGenerationMode motionVectorGenerationMode
		{
			get
			{
				return Renderer.get_motionVectorGenerationModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Renderer.set_motionVectorGenerationModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000D78 RID: 3448 RVA: 0x0002849D File Offset: 0x0002669D
		// (set) Token: 0x06000D79 RID: 3449 RVA: 0x000284AF File Offset: 0x000266AF
		public int rendererPriority
		{
			get
			{
				return Renderer.get_rendererPriorityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Renderer.set_rendererPriorityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000D7A RID: 3450 RVA: 0x000284C5 File Offset: 0x000266C5
		// (set) Token: 0x06000D7B RID: 3451 RVA: 0x000284D7 File Offset: 0x000266D7
		public UnityEngine.Experimental.Rendering.RayTracingMode rayTracingMode
		{
			get
			{
				return Renderer.get_rayTracingModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Renderer.set_rayTracingModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000D7C RID: 3452 RVA: 0x000284F0 File Offset: 0x000266F0
		// (set) Token: 0x06000D7D RID: 3453 RVA: 0x0002851A File Offset: 0x0002671A
		public string sortingLayerName
		{
			get
			{
				IntPtr intPtr = Renderer.get_sortingLayerNameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				Renderer.set_sortingLayerNameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000D81 RID: 3457 RVA: 0x00028574 File Offset: 0x00026774
		// (set) Token: 0x06000D82 RID: 3458 RVA: 0x000285A9 File Offset: 0x000267A9
		public Transform staticBatchRootTransform
		{
			get
			{
				IntPtr intPtr = Renderer.get_staticBatchRootTransformDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				Renderer.set_staticBatchRootTransformDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000D83 RID: 3459 RVA: 0x000285C4 File Offset: 0x000267C4
		public int staticBatchIndex
		{
			get
			{
				return Renderer.get_staticBatchIndexDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x000285D6 File Offset: 0x000267D6
		public void SetStaticBatchInfo(int firstSubMesh, int subMeshCount)
		{
			Renderer.SetStaticBatchInfoDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), firstSubMesh, subMeshCount);
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000D85 RID: 3461 RVA: 0x000285F0 File Offset: 0x000267F0
		public bool isPartOfStaticBatch
		{
			get
			{
				return Renderer.get_isPartOfStaticBatchDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000D86 RID: 3462 RVA: 0x00028604 File Offset: 0x00026804
		public Matrix4x4 worldToLocalMatrix
		{
			get
			{
				Matrix4x4 matrix4x;
				this.get_worldToLocalMatrix_Injected(out matrix4x);
				return matrix4x;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000D87 RID: 3463 RVA: 0x0002861C File Offset: 0x0002681C
		public Matrix4x4 localToWorldMatrix
		{
			get
			{
				Matrix4x4 matrix4x;
				this.get_localToWorldMatrix_Injected(out matrix4x);
				return matrix4x;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000D88 RID: 3464 RVA: 0x00028634 File Offset: 0x00026834
		// (set) Token: 0x06000D89 RID: 3465 RVA: 0x00028669 File Offset: 0x00026869
		public GameObject lightProbeProxyVolumeOverride
		{
			get
			{
				IntPtr intPtr = Renderer.get_lightProbeProxyVolumeOverrideDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				Renderer.set_lightProbeProxyVolumeOverrideDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000D8A RID: 3466 RVA: 0x00028684 File Offset: 0x00026884
		// (set) Token: 0x06000D8B RID: 3467 RVA: 0x000286B9 File Offset: 0x000268B9
		public Transform probeAnchor
		{
			get
			{
				IntPtr intPtr = Renderer.get_probeAnchorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				Renderer.set_probeAnchorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x000286D4 File Offset: 0x000268D4
		public int GetLightmapIndex(global::UnityEngineInternal.LightmapType lt)
		{
			return Renderer.GetLightmapIndexDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), lt);
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x000286EA File Offset: 0x000268EA
		public void SetLightmapIndex(int index, global::UnityEngineInternal.LightmapType lt)
		{
			Renderer.SetLightmapIndexDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, lt);
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x00028704 File Offset: 0x00026904
		public Vector4 GetLightmapST(global::UnityEngineInternal.LightmapType lt)
		{
			Vector4 vector;
			this.GetLightmapST_Injected(lt, out vector);
			return vector;
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x0002871B File Offset: 0x0002691B
		public void SetLightmapST(Vector4 st, global::UnityEngineInternal.LightmapType lt)
		{
			this.SetLightmapST_Injected(ref st, lt);
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000D90 RID: 3472 RVA: 0x00028728 File Offset: 0x00026928
		// (set) Token: 0x06000D91 RID: 3473 RVA: 0x00028741 File Offset: 0x00026941
		public int lightmapIndex
		{
			get
			{
				return this.GetLightmapIndex(global::UnityEngineInternal.LightmapType.StaticLightmap);
			}
			set
			{
				this.SetLightmapIndex(value, global::UnityEngineInternal.LightmapType.StaticLightmap);
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000D92 RID: 3474 RVA: 0x00028750 File Offset: 0x00026950
		// (set) Token: 0x06000D93 RID: 3475 RVA: 0x00028769 File Offset: 0x00026969
		public int realtimeLightmapIndex
		{
			get
			{
				return this.GetLightmapIndex(global::UnityEngineInternal.LightmapType.DynamicLightmap);
			}
			set
			{
				this.SetLightmapIndex(value, global::UnityEngineInternal.LightmapType.DynamicLightmap);
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000D94 RID: 3476 RVA: 0x00028778 File Offset: 0x00026978
		// (set) Token: 0x06000D95 RID: 3477 RVA: 0x00028791 File Offset: 0x00026991
		public Vector4 lightmapScaleOffset
		{
			get
			{
				return this.GetLightmapST(global::UnityEngineInternal.LightmapType.StaticLightmap);
			}
			set
			{
				this.SetStaticLightmapST(value);
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x0002879C File Offset: 0x0002699C
		// (set) Token: 0x06000D97 RID: 3479 RVA: 0x000287B5 File Offset: 0x000269B5
		public Vector4 realtimeLightmapScaleOffset
		{
			get
			{
				return this.GetLightmapST(global::UnityEngineInternal.LightmapType.DynamicLightmap);
			}
			set
			{
				this.SetLightmapST(value, global::UnityEngineInternal.LightmapType.DynamicLightmap);
			}
		}

		// Token: 0x06000D98 RID: 3480 RVA: 0x000287C1 File Offset: 0x000269C1
		public int GetMaterialCount()
		{
			return Renderer.GetMaterialCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x000287D4 File Offset: 0x000269D4
		public Il2CppReferenceArray<Material> GetSharedMaterialArray()
		{
			IntPtr intPtr = Renderer.GetSharedMaterialArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr2) : null;
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x0000386C File Offset: 0x00001A6C
		public void GetMaterials(List<Material> m)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x0000386C File Offset: 0x00001A6C
		public void GetSharedMaterials(List<Material> m)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000D9E RID: 3486 RVA: 0x0002882C File Offset: 0x00026A2C
		// (set) Token: 0x06000D9F RID: 3487 RVA: 0x00028847 File Offset: 0x00026A47
		public bool castShadows
		{
			get
			{
				return this.shadowCastingMode > UnityEngine.Rendering.ShadowCastingMode.Off;
			}
			set
			{
				this.shadowCastingMode = (value ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off);
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x00028858 File Offset: 0x00026A58
		// (set) Token: 0x06000DA1 RID: 3489 RVA: 0x00028873 File Offset: 0x00026A73
		public bool motionVectors
		{
			get
			{
				return this.motionVectorGenerationMode == MotionVectorGenerationMode.Object;
			}
			set
			{
				this.motionVectorGenerationMode = (value ? MotionVectorGenerationMode.Object : MotionVectorGenerationMode.Camera);
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x00028884 File Offset: 0x00026A84
		// (set) Token: 0x06000DA3 RID: 3491 RVA: 0x0002889F File Offset: 0x00026A9F
		public bool useLightProbes
		{
			get
			{
				return this.lightProbeUsage > UnityEngine.Rendering.LightProbeUsage.Off;
			}
			set
			{
				this.lightProbeUsage = (value ? UnityEngine.Rendering.LightProbeUsage.BlendProbes : UnityEngine.Rendering.LightProbeUsage.Off);
			}
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x000288B0 File Offset: 0x00026AB0
		public void set_bounds_Injected(ref Bounds value)
		{
			Renderer.set_bounds_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x000288C6 File Offset: 0x00026AC6
		public void get_localBounds_Injected(out Bounds ret)
		{
			Renderer.get_localBounds_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x000288DC File Offset: 0x00026ADC
		public void set_localBounds_Injected(ref Bounds value)
		{
			Renderer.set_localBounds_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x000288F2 File Offset: 0x00026AF2
		public void SetStaticLightmapST_Injected(ref Vector4 st)
		{
			Renderer.SetStaticLightmapST_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref st);
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x00028908 File Offset: 0x00026B08
		public void get_worldToLocalMatrix_Injected(out Matrix4x4 ret)
		{
			Renderer.get_worldToLocalMatrix_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x0002891E File Offset: 0x00026B1E
		public void get_localToWorldMatrix_Injected(out Matrix4x4 ret)
		{
			Renderer.get_localToWorldMatrix_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x00028934 File Offset: 0x00026B34
		public void GetLightmapST_Injected(global::UnityEngineInternal.LightmapType lt, out Vector4 ret)
		{
			Renderer.GetLightmapST_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), lt, out ret);
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x0002894E File Offset: 0x00026B4E
		public void SetLightmapST_Injected(ref Vector4 st, global::UnityEngineInternal.LightmapType lt)
		{
			Renderer.SetLightmapST_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref st, lt);
		}

		// Token: 0x04000748 RID: 1864
		private static readonly IntPtr NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0;

		// Token: 0x04000749 RID: 1865
		private static readonly IntPtr NativeMethodInfoPtr_GetMaterial_Private_Material_0;

		// Token: 0x0400074A RID: 1866
		private static readonly IntPtr NativeMethodInfoPtr_GetSharedMaterial_Private_Material_0;

		// Token: 0x0400074B RID: 1867
		private static readonly IntPtr NativeMethodInfoPtr_SetMaterial_Private_Void_Material_0;

		// Token: 0x0400074C RID: 1868
		private static readonly IntPtr NativeMethodInfoPtr_GetMaterialArray_Private_Il2CppReferenceArray_1_Material_0;

		// Token: 0x0400074D RID: 1869
		private static readonly IntPtr NativeMethodInfoPtr_SetMaterialArray_Private_Void_Il2CppReferenceArray_1_Material_0;

		// Token: 0x0400074E RID: 1870
		private static readonly IntPtr NativeMethodInfoPtr_Internal_SetPropertyBlock_Internal_Void_MaterialPropertyBlock_0;

		// Token: 0x0400074F RID: 1871
		private static readonly IntPtr NativeMethodInfoPtr_Internal_GetPropertyBlock_Internal_Void_MaterialPropertyBlock_0;

		// Token: 0x04000750 RID: 1872
		private static readonly IntPtr NativeMethodInfoPtr_SetPropertyBlock_Public_Void_MaterialPropertyBlock_0;

		// Token: 0x04000751 RID: 1873
		private static readonly IntPtr NativeMethodInfoPtr_GetPropertyBlock_Public_Void_MaterialPropertyBlock_0;

		// Token: 0x04000752 RID: 1874
		private static readonly IntPtr NativeMethodInfoPtr_get_enabled_Public_get_Boolean_0;

		// Token: 0x04000753 RID: 1875
		private static readonly IntPtr NativeMethodInfoPtr_set_enabled_Public_set_Void_Boolean_0;

		// Token: 0x04000754 RID: 1876
		private static readonly IntPtr NativeMethodInfoPtr_set_shadowCastingMode_Public_set_Void_ShadowCastingMode_0;

		// Token: 0x04000755 RID: 1877
		private static readonly IntPtr NativeMethodInfoPtr_set_receiveShadows_Public_set_Void_Boolean_0;

		// Token: 0x04000756 RID: 1878
		private static readonly IntPtr NativeMethodInfoPtr_set_forceRenderingOff_Public_set_Void_Boolean_0;

		// Token: 0x04000757 RID: 1879
		private static readonly IntPtr NativeMethodInfoPtr_set_lightProbeUsage_Public_set_Void_LightProbeUsage_0;

		// Token: 0x04000758 RID: 1880
		private static readonly IntPtr NativeMethodInfoPtr_set_reflectionProbeUsage_Public_set_Void_ReflectionProbeUsage_0;

		// Token: 0x04000759 RID: 1881
		private static readonly IntPtr NativeMethodInfoPtr_set_renderingLayerMask_Public_set_Void_UInt32_0;

		// Token: 0x0400075A RID: 1882
		private static readonly IntPtr NativeMethodInfoPtr_get_sortingLayerID_Public_get_Int32_0;

		// Token: 0x0400075B RID: 1883
		private static readonly IntPtr NativeMethodInfoPtr_set_sortingLayerID_Public_set_Void_Int32_0;

		// Token: 0x0400075C RID: 1884
		private static readonly IntPtr NativeMethodInfoPtr_get_sortingOrder_Public_get_Int32_0;

		// Token: 0x0400075D RID: 1885
		private static readonly IntPtr NativeMethodInfoPtr_set_sortingOrder_Public_set_Void_Int32_0;

		// Token: 0x0400075E RID: 1886
		private static readonly IntPtr NativeMethodInfoPtr_get_sortingGroupID_Internal_get_Int32_0;

		// Token: 0x0400075F RID: 1887
		private static readonly IntPtr NativeMethodInfoPtr_get_sortingGroupOrder_Internal_get_Int32_0;

		// Token: 0x04000760 RID: 1888
		private static readonly IntPtr NativeMethodInfoPtr_set_allowOcclusionWhenDynamic_Public_set_Void_Boolean_0;

		// Token: 0x04000761 RID: 1889
		private static readonly IntPtr NativeMethodInfoPtr_get_materials_Public_get_Il2CppReferenceArray_1_Material_0;

		// Token: 0x04000762 RID: 1890
		private static readonly IntPtr NativeMethodInfoPtr_get_material_Public_get_Material_0;

		// Token: 0x04000763 RID: 1891
		private static readonly IntPtr NativeMethodInfoPtr_set_material_Public_set_Void_Material_0;

		// Token: 0x04000764 RID: 1892
		private static readonly IntPtr NativeMethodInfoPtr_get_sharedMaterial_Public_get_Material_0;

		// Token: 0x04000765 RID: 1893
		private static readonly IntPtr NativeMethodInfoPtr_set_sharedMaterial_Public_set_Void_Material_0;

		// Token: 0x04000766 RID: 1894
		private static readonly IntPtr NativeMethodInfoPtr_set_sharedMaterials_Public_set_Void_Il2CppReferenceArray_1_Material_0;

		// Token: 0x04000767 RID: 1895
		private static readonly IntPtr NativeMethodInfoPtr_get_bounds_Injected_Private_Void_byref_Bounds_0;

		// Token: 0x04000768 RID: 1896
		private static readonly Renderer.ResetBoundsDelegate ResetBoundsDelegateField;

		// Token: 0x04000769 RID: 1897
		private static readonly Renderer.ResetLocalBoundsDelegate ResetLocalBoundsDelegateField;

		// Token: 0x0400076A RID: 1898
		private static readonly Renderer.CopyMaterialArrayDelegate CopyMaterialArrayDelegateField;

		// Token: 0x0400076B RID: 1899
		private static readonly Renderer.CopySharedMaterialArrayDelegate CopySharedMaterialArrayDelegateField;

		// Token: 0x0400076C RID: 1900
		private static readonly Renderer.Internal_SetPropertyBlockMaterialIndexDelegate Internal_SetPropertyBlockMaterialIndexDelegateField;

		// Token: 0x0400076D RID: 1901
		private static readonly Renderer.Internal_GetPropertyBlockMaterialIndexDelegate Internal_GetPropertyBlockMaterialIndexDelegateField;

		// Token: 0x0400076E RID: 1902
		private static readonly Renderer.HasPropertyBlockDelegate HasPropertyBlockDelegateField;

		// Token: 0x0400076F RID: 1903
		private static readonly Renderer.GetClosestReflectionProbesInternalDelegate GetClosestReflectionProbesInternalDelegateField;

		// Token: 0x04000770 RID: 1904
		private static readonly Renderer.get_isVisibleDelegate get_isVisibleDelegateField;

		// Token: 0x04000771 RID: 1905
		private static readonly Renderer.get_shadowCastingModeDelegate get_shadowCastingModeDelegateField;

		// Token: 0x04000772 RID: 1906
		private static readonly Renderer.get_receiveShadowsDelegate get_receiveShadowsDelegateField;

		// Token: 0x04000773 RID: 1907
		private static readonly Renderer.get_forceRenderingOffDelegate get_forceRenderingOffDelegateField;

		// Token: 0x04000774 RID: 1908
		private static readonly Renderer.GetIsStaticShadowCasterDelegate GetIsStaticShadowCasterDelegateField;

		// Token: 0x04000775 RID: 1909
		private static readonly Renderer.SetIsStaticShadowCasterDelegate SetIsStaticShadowCasterDelegateField;

		// Token: 0x04000776 RID: 1910
		private static readonly Renderer.get_motionVectorGenerationModeDelegate get_motionVectorGenerationModeDelegateField;

		// Token: 0x04000777 RID: 1911
		private static readonly Renderer.set_motionVectorGenerationModeDelegate set_motionVectorGenerationModeDelegateField;

		// Token: 0x04000778 RID: 1912
		private static readonly Renderer.get_lightProbeUsageDelegate get_lightProbeUsageDelegateField;

		// Token: 0x04000779 RID: 1913
		private static readonly Renderer.get_reflectionProbeUsageDelegate get_reflectionProbeUsageDelegateField;

		// Token: 0x0400077A RID: 1914
		private static readonly Renderer.get_renderingLayerMaskDelegate get_renderingLayerMaskDelegateField;

		// Token: 0x0400077B RID: 1915
		private static readonly Renderer.get_rendererPriorityDelegate get_rendererPriorityDelegateField;

		// Token: 0x0400077C RID: 1916
		private static readonly Renderer.set_rendererPriorityDelegate set_rendererPriorityDelegateField;

		// Token: 0x0400077D RID: 1917
		private static readonly Renderer.get_rayTracingModeDelegate get_rayTracingModeDelegateField;

		// Token: 0x0400077E RID: 1918
		private static readonly Renderer.set_rayTracingModeDelegate set_rayTracingModeDelegateField;

		// Token: 0x0400077F RID: 1919
		private static readonly Renderer.get_sortingLayerNameDelegate get_sortingLayerNameDelegateField;

		// Token: 0x04000780 RID: 1920
		private static readonly Renderer.set_sortingLayerNameDelegate set_sortingLayerNameDelegateField;

		// Token: 0x04000781 RID: 1921
		private static readonly Renderer.set_sortingGroupIDDelegate set_sortingGroupIDDelegateField;

		// Token: 0x04000782 RID: 1922
		private static readonly Renderer.set_sortingGroupOrderDelegate set_sortingGroupOrderDelegateField;

		// Token: 0x04000783 RID: 1923
		private static readonly Renderer.get_allowOcclusionWhenDynamicDelegate get_allowOcclusionWhenDynamicDelegateField;

		// Token: 0x04000784 RID: 1924
		private static readonly Renderer.get_staticBatchRootTransformDelegate get_staticBatchRootTransformDelegateField;

		// Token: 0x04000785 RID: 1925
		private static readonly Renderer.set_staticBatchRootTransformDelegate set_staticBatchRootTransformDelegateField;

		// Token: 0x04000786 RID: 1926
		private static readonly Renderer.get_staticBatchIndexDelegate get_staticBatchIndexDelegateField;

		// Token: 0x04000787 RID: 1927
		private static readonly Renderer.SetStaticBatchInfoDelegate SetStaticBatchInfoDelegateField;

		// Token: 0x04000788 RID: 1928
		private static readonly Renderer.get_isPartOfStaticBatchDelegate get_isPartOfStaticBatchDelegateField;

		// Token: 0x04000789 RID: 1929
		private static readonly Renderer.get_lightProbeProxyVolumeOverrideDelegate get_lightProbeProxyVolumeOverrideDelegateField;

		// Token: 0x0400078A RID: 1930
		private static readonly Renderer.set_lightProbeProxyVolumeOverrideDelegate set_lightProbeProxyVolumeOverrideDelegateField;

		// Token: 0x0400078B RID: 1931
		private static readonly Renderer.get_probeAnchorDelegate get_probeAnchorDelegateField;

		// Token: 0x0400078C RID: 1932
		private static readonly Renderer.set_probeAnchorDelegate set_probeAnchorDelegateField;

		// Token: 0x0400078D RID: 1933
		private static readonly Renderer.GetLightmapIndexDelegate GetLightmapIndexDelegateField;

		// Token: 0x0400078E RID: 1934
		private static readonly Renderer.SetLightmapIndexDelegate SetLightmapIndexDelegateField;

		// Token: 0x0400078F RID: 1935
		private static readonly Renderer.GetMaterialCountDelegate GetMaterialCountDelegateField;

		// Token: 0x04000790 RID: 1936
		private static readonly Renderer.GetSharedMaterialArrayDelegate GetSharedMaterialArrayDelegateField;

		// Token: 0x04000791 RID: 1937
		private static readonly Renderer.set_bounds_InjectedDelegate set_bounds_InjectedDelegateField;

		// Token: 0x04000792 RID: 1938
		private static readonly Renderer.get_localBounds_InjectedDelegate get_localBounds_InjectedDelegateField;

		// Token: 0x04000793 RID: 1939
		private static readonly Renderer.set_localBounds_InjectedDelegate set_localBounds_InjectedDelegateField;

		// Token: 0x04000794 RID: 1940
		private static readonly Renderer.SetStaticLightmapST_InjectedDelegate SetStaticLightmapST_InjectedDelegateField;

		// Token: 0x04000795 RID: 1941
		private static readonly Renderer.get_worldToLocalMatrix_InjectedDelegate get_worldToLocalMatrix_InjectedDelegateField;

		// Token: 0x04000796 RID: 1942
		private static readonly Renderer.get_localToWorldMatrix_InjectedDelegate get_localToWorldMatrix_InjectedDelegateField;

		// Token: 0x04000797 RID: 1943
		private static readonly Renderer.GetLightmapST_InjectedDelegate GetLightmapST_InjectedDelegateField;

		// Token: 0x04000798 RID: 1944
		private static readonly Renderer.SetLightmapST_InjectedDelegate SetLightmapST_InjectedDelegateField;

		// Token: 0x02000296 RID: 662
		// (Invoke) Token: 0x06000DAD RID: 3501
		private delegate void ResetBoundsDelegate(IntPtr @this);

		// Token: 0x02000297 RID: 663
		// (Invoke) Token: 0x06000DAF RID: 3503
		private delegate void ResetLocalBoundsDelegate(IntPtr @this);

		// Token: 0x02000298 RID: 664
		// (Invoke) Token: 0x06000DB1 RID: 3505
		private delegate void CopyMaterialArrayDelegate(IntPtr @this, [Out] IntPtr m);

		// Token: 0x02000299 RID: 665
		// (Invoke) Token: 0x06000DB3 RID: 3507
		private delegate void CopySharedMaterialArrayDelegate(IntPtr @this, [Out] IntPtr m);

		// Token: 0x0200029A RID: 666
		// (Invoke) Token: 0x06000DB5 RID: 3509
		private delegate void Internal_SetPropertyBlockMaterialIndexDelegate(IntPtr @this, IntPtr properties, int materialIndex);

		// Token: 0x0200029B RID: 667
		// (Invoke) Token: 0x06000DB7 RID: 3511
		private delegate void Internal_GetPropertyBlockMaterialIndexDelegate(IntPtr @this, IntPtr dest, int materialIndex);

		// Token: 0x0200029C RID: 668
		// (Invoke) Token: 0x06000DB9 RID: 3513
		private delegate bool HasPropertyBlockDelegate(IntPtr @this);

		// Token: 0x0200029D RID: 669
		// (Invoke) Token: 0x06000DBB RID: 3515
		private delegate void GetClosestReflectionProbesInternalDelegate(IntPtr @this, IntPtr result);

		// Token: 0x0200029E RID: 670
		// (Invoke) Token: 0x06000DBD RID: 3517
		private delegate bool get_isVisibleDelegate(IntPtr @this);

		// Token: 0x0200029F RID: 671
		// (Invoke) Token: 0x06000DBF RID: 3519
		private delegate UnityEngine.Rendering.ShadowCastingMode get_shadowCastingModeDelegate(IntPtr @this);

		// Token: 0x020002A0 RID: 672
		// (Invoke) Token: 0x06000DC1 RID: 3521
		private delegate bool get_receiveShadowsDelegate(IntPtr @this);

		// Token: 0x020002A1 RID: 673
		// (Invoke) Token: 0x06000DC3 RID: 3523
		private delegate bool get_forceRenderingOffDelegate(IntPtr @this);

		// Token: 0x020002A2 RID: 674
		// (Invoke) Token: 0x06000DC5 RID: 3525
		private delegate bool GetIsStaticShadowCasterDelegate(IntPtr @this);

		// Token: 0x020002A3 RID: 675
		// (Invoke) Token: 0x06000DC7 RID: 3527
		private delegate void SetIsStaticShadowCasterDelegate(IntPtr @this, bool value);

		// Token: 0x020002A4 RID: 676
		// (Invoke) Token: 0x06000DC9 RID: 3529
		private delegate MotionVectorGenerationMode get_motionVectorGenerationModeDelegate(IntPtr @this);

		// Token: 0x020002A5 RID: 677
		// (Invoke) Token: 0x06000DCB RID: 3531
		private delegate void set_motionVectorGenerationModeDelegate(IntPtr @this, MotionVectorGenerationMode value);

		// Token: 0x020002A6 RID: 678
		// (Invoke) Token: 0x06000DCD RID: 3533
		private delegate UnityEngine.Rendering.LightProbeUsage get_lightProbeUsageDelegate(IntPtr @this);

		// Token: 0x020002A7 RID: 679
		// (Invoke) Token: 0x06000DCF RID: 3535
		private delegate UnityEngine.Rendering.ReflectionProbeUsage get_reflectionProbeUsageDelegate(IntPtr @this);

		// Token: 0x020002A8 RID: 680
		// (Invoke) Token: 0x06000DD1 RID: 3537
		private delegate uint get_renderingLayerMaskDelegate(IntPtr @this);

		// Token: 0x020002A9 RID: 681
		// (Invoke) Token: 0x06000DD3 RID: 3539
		private delegate int get_rendererPriorityDelegate(IntPtr @this);

		// Token: 0x020002AA RID: 682
		// (Invoke) Token: 0x06000DD5 RID: 3541
		private delegate void set_rendererPriorityDelegate(IntPtr @this, int value);

		// Token: 0x020002AB RID: 683
		// (Invoke) Token: 0x06000DD7 RID: 3543
		private delegate UnityEngine.Experimental.Rendering.RayTracingMode get_rayTracingModeDelegate(IntPtr @this);

		// Token: 0x020002AC RID: 684
		// (Invoke) Token: 0x06000DD9 RID: 3545
		private delegate void set_rayTracingModeDelegate(IntPtr @this, UnityEngine.Experimental.Rendering.RayTracingMode value);

		// Token: 0x020002AD RID: 685
		// (Invoke) Token: 0x06000DDB RID: 3547
		private delegate IntPtr get_sortingLayerNameDelegate(IntPtr @this);

		// Token: 0x020002AE RID: 686
		// (Invoke) Token: 0x06000DDD RID: 3549
		private delegate void set_sortingLayerNameDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020002AF RID: 687
		// (Invoke) Token: 0x06000DDF RID: 3551
		private delegate void set_sortingGroupIDDelegate(IntPtr @this, int value);

		// Token: 0x020002B0 RID: 688
		// (Invoke) Token: 0x06000DE1 RID: 3553
		private delegate void set_sortingGroupOrderDelegate(IntPtr @this, int value);

		// Token: 0x020002B1 RID: 689
		// (Invoke) Token: 0x06000DE3 RID: 3555
		private delegate bool get_allowOcclusionWhenDynamicDelegate(IntPtr @this);

		// Token: 0x020002B2 RID: 690
		// (Invoke) Token: 0x06000DE5 RID: 3557
		private delegate IntPtr get_staticBatchRootTransformDelegate(IntPtr @this);

		// Token: 0x020002B3 RID: 691
		// (Invoke) Token: 0x06000DE7 RID: 3559
		private delegate void set_staticBatchRootTransformDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020002B4 RID: 692
		// (Invoke) Token: 0x06000DE9 RID: 3561
		private delegate int get_staticBatchIndexDelegate(IntPtr @this);

		// Token: 0x020002B5 RID: 693
		// (Invoke) Token: 0x06000DEB RID: 3563
		private delegate void SetStaticBatchInfoDelegate(IntPtr @this, int firstSubMesh, int subMeshCount);

		// Token: 0x020002B6 RID: 694
		// (Invoke) Token: 0x06000DED RID: 3565
		private delegate bool get_isPartOfStaticBatchDelegate(IntPtr @this);

		// Token: 0x020002B7 RID: 695
		// (Invoke) Token: 0x06000DEF RID: 3567
		private delegate IntPtr get_lightProbeProxyVolumeOverrideDelegate(IntPtr @this);

		// Token: 0x020002B8 RID: 696
		// (Invoke) Token: 0x06000DF1 RID: 3569
		private delegate void set_lightProbeProxyVolumeOverrideDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020002B9 RID: 697
		// (Invoke) Token: 0x06000DF3 RID: 3571
		private delegate IntPtr get_probeAnchorDelegate(IntPtr @this);

		// Token: 0x020002BA RID: 698
		// (Invoke) Token: 0x06000DF5 RID: 3573
		private delegate void set_probeAnchorDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020002BB RID: 699
		// (Invoke) Token: 0x06000DF7 RID: 3575
		private delegate int GetLightmapIndexDelegate(IntPtr @this, global::UnityEngineInternal.LightmapType lt);

		// Token: 0x020002BC RID: 700
		// (Invoke) Token: 0x06000DF9 RID: 3577
		private delegate void SetLightmapIndexDelegate(IntPtr @this, int index, global::UnityEngineInternal.LightmapType lt);

		// Token: 0x020002BD RID: 701
		// (Invoke) Token: 0x06000DFB RID: 3579
		private delegate int GetMaterialCountDelegate(IntPtr @this);

		// Token: 0x020002BE RID: 702
		// (Invoke) Token: 0x06000DFD RID: 3581
		private delegate IntPtr GetSharedMaterialArrayDelegate(IntPtr @this);

		// Token: 0x020002BF RID: 703
		// (Invoke) Token: 0x06000DFF RID: 3583
		private delegate void set_bounds_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020002C0 RID: 704
		// (Invoke) Token: 0x06000E01 RID: 3585
		private delegate void get_localBounds_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020002C1 RID: 705
		// (Invoke) Token: 0x06000E03 RID: 3587
		private delegate void set_localBounds_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020002C2 RID: 706
		// (Invoke) Token: 0x06000E05 RID: 3589
		private delegate void SetStaticLightmapST_InjectedDelegate(IntPtr @this, IntPtr st);

		// Token: 0x020002C3 RID: 707
		// (Invoke) Token: 0x06000E07 RID: 3591
		private delegate void get_worldToLocalMatrix_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020002C4 RID: 708
		// (Invoke) Token: 0x06000E09 RID: 3593
		private delegate void get_localToWorldMatrix_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020002C5 RID: 709
		// (Invoke) Token: 0x06000E0B RID: 3595
		private delegate void GetLightmapST_InjectedDelegate(IntPtr @this, global::UnityEngineInternal.LightmapType lt, [Out] IntPtr ret);

		// Token: 0x020002C6 RID: 710
		// (Invoke) Token: 0x06000E0D RID: 3597
		private delegate void SetLightmapST_InjectedDelegate(IntPtr @this, IntPtr st, global::UnityEngineInternal.LightmapType lt);
	}
}
