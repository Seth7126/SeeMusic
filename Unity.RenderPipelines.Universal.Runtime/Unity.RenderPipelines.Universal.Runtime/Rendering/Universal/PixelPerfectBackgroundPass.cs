using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200003D RID: 61
	public class PixelPerfectBackgroundPass : ScriptableRenderPass
	{
		// Token: 0x0600035D RID: 861 RVA: 0x000128D8 File Offset: 0x00010AD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 723615, XrefRangeEnd = 723616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PixelPerfectBackgroundPass(RenderPassEvent evt)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PixelPerfectBackgroundPass>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref evt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelPerfectBackgroundPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00012938 File Offset: 0x00010B38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 723616, XrefRangeEnd = 723640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PixelPerfectBackgroundPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600035F RID: 863 RVA: 0x000129B0 File Offset: 0x00010BB0
		// Note: this type is marked as 'beforefieldinit'.
		static PixelPerfectBackgroundPass()
		{
			Il2CppClassPointerStore<PixelPerfectBackgroundPass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "PixelPerfectBackgroundPass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PixelPerfectBackgroundPass>.NativeClassPtr);
			PixelPerfectBackgroundPass.NativeFieldInfoPtr_m_ProfilingScope = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectBackgroundPass>.NativeClassPtr, "m_ProfilingScope");
			PixelPerfectBackgroundPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectBackgroundPass>.NativeClassPtr, 100663694);
			PixelPerfectBackgroundPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectBackgroundPass>.NativeClassPtr, 100663695);
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00003854 File Offset: 0x00001A54
		public PixelPerfectBackgroundPass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000361 RID: 865 RVA: 0x00012A1C File Offset: 0x00010C1C
		// (set) Token: 0x06000362 RID: 866 RVA: 0x00012A47 File Offset: 0x00010C47
		public unsafe static ProfilingSampler m_ProfilingScope
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PixelPerfectBackgroundPass.NativeFieldInfoPtr_m_ProfilingScope, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PixelPerfectBackgroundPass.NativeFieldInfoPtr_m_ProfilingScope, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002D2 RID: 722
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingScope;

		// Token: 0x040002D3 RID: 723
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_0;

		// Token: 0x040002D4 RID: 724
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;
	}
}
