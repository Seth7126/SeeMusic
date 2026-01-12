using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000118 RID: 280
	public class CapturePass : ScriptableRenderPass
	{
		// Token: 0x06001058 RID: 4184 RVA: 0x0004AA34 File Offset: 0x00048C34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734309, XrefRangeEnd = 734317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CapturePass(RenderPassEvent evt)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CapturePass>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref evt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CapturePass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x0004AA94 File Offset: 0x00048C94
		[CallerCount(0)]
		public unsafe void Setup(RenderTargetHandle colorHandle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref colorHandle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CapturePass.NativeMethodInfoPtr_Setup_Public_Void_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600105A RID: 4186 RVA: 0x0004AAE8 File Offset: 0x00048CE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734317, XrefRangeEnd = 734352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CapturePass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600105B RID: 4187 RVA: 0x0004AB60 File Offset: 0x00048D60
		// Note: this type is marked as 'beforefieldinit'.
		static CapturePass()
		{
			Il2CppClassPointerStore<CapturePass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "CapturePass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CapturePass>.NativeClassPtr);
			CapturePass.NativeFieldInfoPtr_m_CameraColorHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CapturePass>.NativeClassPtr, "m_CameraColorHandle");
			CapturePass.NativeFieldInfoPtr_m_ProfilerTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CapturePass>.NativeClassPtr, "m_ProfilerTag");
			CapturePass.NativeFieldInfoPtr_m_ProfilingSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CapturePass>.NativeClassPtr, "m_ProfilingSampler");
			CapturePass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CapturePass>.NativeClassPtr, 100664878);
			CapturePass.NativeMethodInfoPtr_Setup_Public_Void_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CapturePass>.NativeClassPtr, 100664879);
			CapturePass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CapturePass>.NativeClassPtr, 100664880);
		}

		// Token: 0x0600105C RID: 4188 RVA: 0x00003854 File Offset: 0x00001A54
		public CapturePass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x0600105D RID: 4189 RVA: 0x0004AC08 File Offset: 0x00048E08
		// (set) Token: 0x0600105E RID: 4190 RVA: 0x0004AC30 File Offset: 0x00048E30
		public unsafe RenderTargetHandle m_CameraColorHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CapturePass.NativeFieldInfoPtr_m_CameraColorHandle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CapturePass.NativeFieldInfoPtr_m_CameraColorHandle)) = value;
			}
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x0600105F RID: 4191 RVA: 0x0004AC54 File Offset: 0x00048E54
		// (set) Token: 0x06001060 RID: 4192 RVA: 0x0004AC74 File Offset: 0x00048E74
		public unsafe static string m_ProfilerTag
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CapturePass.NativeFieldInfoPtr_m_ProfilerTag, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CapturePass.NativeFieldInfoPtr_m_ProfilerTag, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06001061 RID: 4193 RVA: 0x0004AC8C File Offset: 0x00048E8C
		// (set) Token: 0x06001062 RID: 4194 RVA: 0x0004ACB7 File Offset: 0x00048EB7
		public unsafe static ProfilingSampler m_ProfilingSampler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CapturePass.NativeFieldInfoPtr_m_ProfilingSampler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CapturePass.NativeFieldInfoPtr_m_ProfilingSampler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000BAD RID: 2989
		private static readonly IntPtr NativeFieldInfoPtr_m_CameraColorHandle;

		// Token: 0x04000BAE RID: 2990
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilerTag;

		// Token: 0x04000BAF RID: 2991
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSampler;

		// Token: 0x04000BB0 RID: 2992
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_0;

		// Token: 0x04000BB1 RID: 2993
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Public_Void_RenderTargetHandle_0;

		// Token: 0x04000BB2 RID: 2994
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;
	}
}
