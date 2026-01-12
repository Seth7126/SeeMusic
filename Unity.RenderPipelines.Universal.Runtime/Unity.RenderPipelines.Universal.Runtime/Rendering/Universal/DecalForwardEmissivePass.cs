using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000B2 RID: 178
	public class DecalForwardEmissivePass : ScriptableRenderPass
	{
		// Token: 0x06000A5E RID: 2654 RVA: 0x00030890 File Offset: 0x0002EA90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 729305, RefRangeEnd = 729306, XrefRangeStart = 729276, XrefRangeEnd = 729305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecalForwardEmissivePass(DecalDrawFowardEmissiveSystem drawSystem)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecalForwardEmissivePass>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(drawSystem);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalForwardEmissivePass.NativeMethodInfoPtr__ctor_Public_Void_DecalDrawFowardEmissiveSystem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x000308F4 File Offset: 0x0002EAF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 729306, XrefRangeEnd = 729328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecalForwardEmissivePass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x0003096C File Offset: 0x0002EB6C
		// Note: this type is marked as 'beforefieldinit'.
		static DecalForwardEmissivePass()
		{
			Il2CppClassPointerStore<DecalForwardEmissivePass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DecalForwardEmissivePass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecalForwardEmissivePass>.NativeClassPtr);
			DecalForwardEmissivePass.NativeFieldInfoPtr_m_FilteringSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalForwardEmissivePass>.NativeClassPtr, "m_FilteringSettings");
			DecalForwardEmissivePass.NativeFieldInfoPtr_m_ProfilingSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalForwardEmissivePass>.NativeClassPtr, "m_ProfilingSampler");
			DecalForwardEmissivePass.NativeFieldInfoPtr_m_ShaderTagIdList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalForwardEmissivePass>.NativeClassPtr, "m_ShaderTagIdList");
			DecalForwardEmissivePass.NativeFieldInfoPtr_m_DrawSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalForwardEmissivePass>.NativeClassPtr, "m_DrawSystem");
			DecalForwardEmissivePass.NativeMethodInfoPtr__ctor_Public_Void_DecalDrawFowardEmissiveSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalForwardEmissivePass>.NativeClassPtr, 100664374);
			DecalForwardEmissivePass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalForwardEmissivePass>.NativeClassPtr, 100664375);
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x00003854 File Offset: 0x00001A54
		public DecalForwardEmissivePass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000A62 RID: 2658 RVA: 0x00030A14 File Offset: 0x0002EC14
		// (set) Token: 0x06000A63 RID: 2659 RVA: 0x00030A3C File Offset: 0x0002EC3C
		public unsafe FilteringSettings m_FilteringSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalForwardEmissivePass.NativeFieldInfoPtr_m_FilteringSettings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalForwardEmissivePass.NativeFieldInfoPtr_m_FilteringSettings)) = value;
			}
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x00030A60 File Offset: 0x0002EC60
		// (set) Token: 0x06000A65 RID: 2661 RVA: 0x00030A94 File Offset: 0x0002EC94
		public unsafe ProfilingSampler m_ProfilingSampler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalForwardEmissivePass.NativeFieldInfoPtr_m_ProfilingSampler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalForwardEmissivePass.NativeFieldInfoPtr_m_ProfilingSampler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x00030ABC File Offset: 0x0002ECBC
		// (set) Token: 0x06000A67 RID: 2663 RVA: 0x00030AF0 File Offset: 0x0002ECF0
		public unsafe List<ShaderTagId> m_ShaderTagIdList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalForwardEmissivePass.NativeFieldInfoPtr_m_ShaderTagIdList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ShaderTagId>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalForwardEmissivePass.NativeFieldInfoPtr_m_ShaderTagIdList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x00030B18 File Offset: 0x0002ED18
		// (set) Token: 0x06000A69 RID: 2665 RVA: 0x00030B4C File Offset: 0x0002ED4C
		public unsafe DecalDrawFowardEmissiveSystem m_DrawSystem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalForwardEmissivePass.NativeFieldInfoPtr_m_DrawSystem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalDrawFowardEmissiveSystem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalForwardEmissivePass.NativeFieldInfoPtr_m_DrawSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007B6 RID: 1974
		private static readonly IntPtr NativeFieldInfoPtr_m_FilteringSettings;

		// Token: 0x040007B7 RID: 1975
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSampler;

		// Token: 0x040007B8 RID: 1976
		private static readonly IntPtr NativeFieldInfoPtr_m_ShaderTagIdList;

		// Token: 0x040007B9 RID: 1977
		private static readonly IntPtr NativeFieldInfoPtr_m_DrawSystem;

		// Token: 0x040007BA RID: 1978
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DecalDrawFowardEmissiveSystem_0;

		// Token: 0x040007BB RID: 1979
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;
	}
}
