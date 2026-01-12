using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200011E RID: 286
	public class TransparentSettingsPass : ScriptableRenderPass
	{
		// Token: 0x0600106F RID: 4207 RVA: 0x0004B034 File Offset: 0x00049234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734380, XrefRangeEnd = 734388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TransparentSettingsPass(RenderPassEvent evt, bool shadowReceiveSupported)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TransparentSettingsPass>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref evt;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowReceiveSupported;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransparentSettingsPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001070 RID: 4208 RVA: 0x0004B0A4 File Offset: 0x000492A4
		[CallerCount(0)]
		public unsafe bool Setup(ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransparentSettingsPass.NativeMethodInfoPtr_Setup_Public_Boolean_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x0004B10C File Offset: 0x0004930C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734388, XrefRangeEnd = 734419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TransparentSettingsPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x0004B184 File Offset: 0x00049384
		// Note: this type is marked as 'beforefieldinit'.
		static TransparentSettingsPass()
		{
			Il2CppClassPointerStore<TransparentSettingsPass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "TransparentSettingsPass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TransparentSettingsPass>.NativeClassPtr);
			TransparentSettingsPass.NativeFieldInfoPtr_m_shouldReceiveShadows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransparentSettingsPass>.NativeClassPtr, "m_shouldReceiveShadows");
			TransparentSettingsPass.NativeFieldInfoPtr_m_ProfilerTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransparentSettingsPass>.NativeClassPtr, "m_ProfilerTag");
			TransparentSettingsPass.NativeFieldInfoPtr_m_ProfilingSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransparentSettingsPass>.NativeClassPtr, "m_ProfilingSampler");
			TransparentSettingsPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransparentSettingsPass>.NativeClassPtr, 100664888);
			TransparentSettingsPass.NativeMethodInfoPtr_Setup_Public_Boolean_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransparentSettingsPass>.NativeClassPtr, 100664889);
			TransparentSettingsPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransparentSettingsPass>.NativeClassPtr, 100664890);
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x00003854 File Offset: 0x00001A54
		public TransparentSettingsPass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06001074 RID: 4212 RVA: 0x0004B22C File Offset: 0x0004942C
		// (set) Token: 0x06001075 RID: 4213 RVA: 0x0004B254 File Offset: 0x00049454
		public unsafe bool m_shouldReceiveShadows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransparentSettingsPass.NativeFieldInfoPtr_m_shouldReceiveShadows);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransparentSettingsPass.NativeFieldInfoPtr_m_shouldReceiveShadows)) = value;
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06001076 RID: 4214 RVA: 0x0004B278 File Offset: 0x00049478
		// (set) Token: 0x06001077 RID: 4215 RVA: 0x0004B298 File Offset: 0x00049498
		public unsafe static string m_ProfilerTag
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TransparentSettingsPass.NativeFieldInfoPtr_m_ProfilerTag, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TransparentSettingsPass.NativeFieldInfoPtr_m_ProfilerTag, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06001078 RID: 4216 RVA: 0x0004B2B0 File Offset: 0x000494B0
		// (set) Token: 0x06001079 RID: 4217 RVA: 0x0004B2DB File Offset: 0x000494DB
		public unsafe static ProfilingSampler m_ProfilingSampler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TransparentSettingsPass.NativeFieldInfoPtr_m_ProfilingSampler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TransparentSettingsPass.NativeFieldInfoPtr_m_ProfilingSampler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000BD3 RID: 3027
		private static readonly IntPtr NativeFieldInfoPtr_m_shouldReceiveShadows;

		// Token: 0x04000BD4 RID: 3028
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilerTag;

		// Token: 0x04000BD5 RID: 3029
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSampler;

		// Token: 0x04000BD6 RID: 3030
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_Boolean_0;

		// Token: 0x04000BD7 RID: 3031
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Public_Boolean_byref_RenderingData_0;

		// Token: 0x04000BD8 RID: 3032
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;
	}
}
