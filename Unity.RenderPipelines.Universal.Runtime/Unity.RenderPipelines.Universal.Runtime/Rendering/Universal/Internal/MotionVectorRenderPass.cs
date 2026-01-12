using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001C4 RID: 452
	public sealed class MotionVectorRenderPass : ScriptableRenderPass
	{
		// Token: 0x06001DCE RID: 7630 RVA: 0x00080E38 File Offset: 0x0007F038
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 745518, RefRangeEnd = 745519, XrefRangeStart = 745511, XrefRangeEnd = 745518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MotionVectorRenderPass(Material cameraMaterial, Material objectMaterial)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MotionVectorRenderPass>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cameraMaterial);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectMaterial);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorRenderPass.NativeMethodInfoPtr__ctor_Internal_Void_Material_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DCF RID: 7631 RVA: 0x00080EB4 File Offset: 0x0007F0B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Setup(PreviousFrameData frameData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frameData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorRenderPass.NativeMethodInfoPtr_Setup_Internal_Void_PreviousFrameData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001DD0 RID: 7632 RVA: 0x00080F10 File Offset: 0x0007F110
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745519, XrefRangeEnd = 745530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cameraTextureDescriptor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorRenderPass.NativeMethodInfoPtr_Configure_Public_Virtual_Void_CommandBuffer_RenderTextureDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DD1 RID: 7633 RVA: 0x00080F7C File Offset: 0x0007F17C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745530, XrefRangeEnd = 745599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorRenderPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DD2 RID: 7634 RVA: 0x00080FEC File Offset: 0x0007F1EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 745627, RefRangeEnd = 745629, XrefRangeStart = 745599, XrefRangeEnd = 745627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DrawingSettings GetDrawingSettings(ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorRenderPass.NativeMethodInfoPtr_GetDrawingSettings_Private_DrawingSettings_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001DD3 RID: 7635 RVA: 0x00081054 File Offset: 0x0007F254
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745629, XrefRangeEnd = 745637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawCameraMotionVectors(ScriptableRenderContext context, CommandBuffer cmd, Camera camera)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorRenderPass.NativeMethodInfoPtr_DrawCameraMotionVectors_Private_Void_ScriptableRenderContext_CommandBuffer_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DD4 RID: 7636 RVA: 0x000810D8 File Offset: 0x0007F2D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745637, XrefRangeEnd = 745652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawObjectMotionVectors(ScriptableRenderContext context, ref RenderingData renderingData, Camera camera)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorRenderPass.NativeMethodInfoPtr_DrawObjectMotionVectors_Private_Void_ScriptableRenderContext_byref_RenderingData_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DD5 RID: 7637 RVA: 0x00081160 File Offset: 0x0007F360
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745652, XrefRangeEnd = 745661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void FrameCleanup(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorRenderPass.NativeMethodInfoPtr_FrameCleanup_Public_Virtual_Void_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001DD6 RID: 7638 RVA: 0x000811BC File Offset: 0x0007F3BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745661, XrefRangeEnd = 745666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExecuteCommand(ScriptableRenderContext context, CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorRenderPass.NativeMethodInfoPtr_ExecuteCommand_Private_Void_ScriptableRenderContext_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DD7 RID: 7639 RVA: 0x00081228 File Offset: 0x0007F428
		// Note: this type is marked as 'beforefieldinit'.
		static MotionVectorRenderPass()
		{
			Il2CppClassPointerStore<MotionVectorRenderPass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "MotionVectorRenderPass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MotionVectorRenderPass>.NativeClassPtr);
			MotionVectorRenderPass.NativeFieldInfoPtr_kPreviousViewProjectionMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MotionVectorRenderPass>.NativeClassPtr, "kPreviousViewProjectionMatrix");
			MotionVectorRenderPass.NativeFieldInfoPtr_kPreviousViewProjectionMatrixStero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MotionVectorRenderPass>.NativeClassPtr, "kPreviousViewProjectionMatrixStero");
			MotionVectorRenderPass.NativeFieldInfoPtr_kMotionVectorTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MotionVectorRenderPass>.NativeClassPtr, "kMotionVectorTexture");
			MotionVectorRenderPass.NativeFieldInfoPtr_m_TargetFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MotionVectorRenderPass>.NativeClassPtr, "m_TargetFormat");
			MotionVectorRenderPass.NativeFieldInfoPtr_s_ShaderTags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MotionVectorRenderPass>.NativeClassPtr, "s_ShaderTags");
			MotionVectorRenderPass.NativeFieldInfoPtr_m_MotionVectorHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MotionVectorRenderPass>.NativeClassPtr, "m_MotionVectorHandle");
			MotionVectorRenderPass.NativeFieldInfoPtr_m_CameraMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MotionVectorRenderPass>.NativeClassPtr, "m_CameraMaterial");
			MotionVectorRenderPass.NativeFieldInfoPtr_m_ObjectMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MotionVectorRenderPass>.NativeClassPtr, "m_ObjectMaterial");
			MotionVectorRenderPass.NativeFieldInfoPtr_m_MotionData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MotionVectorRenderPass>.NativeClassPtr, "m_MotionData");
			MotionVectorRenderPass.NativeFieldInfoPtr_m_ProfilingSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MotionVectorRenderPass>.NativeClassPtr, "m_ProfilingSampler");
			MotionVectorRenderPass.NativeMethodInfoPtr__ctor_Internal_Void_Material_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorRenderPass>.NativeClassPtr, 100665854);
			MotionVectorRenderPass.NativeMethodInfoPtr_Setup_Internal_Void_PreviousFrameData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorRenderPass>.NativeClassPtr, 100665855);
			MotionVectorRenderPass.NativeMethodInfoPtr_Configure_Public_Virtual_Void_CommandBuffer_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorRenderPass>.NativeClassPtr, 100665856);
			MotionVectorRenderPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorRenderPass>.NativeClassPtr, 100665857);
			MotionVectorRenderPass.NativeMethodInfoPtr_GetDrawingSettings_Private_DrawingSettings_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorRenderPass>.NativeClassPtr, 100665858);
			MotionVectorRenderPass.NativeMethodInfoPtr_DrawCameraMotionVectors_Private_Void_ScriptableRenderContext_CommandBuffer_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorRenderPass>.NativeClassPtr, 100665859);
			MotionVectorRenderPass.NativeMethodInfoPtr_DrawObjectMotionVectors_Private_Void_ScriptableRenderContext_byref_RenderingData_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorRenderPass>.NativeClassPtr, 100665860);
			MotionVectorRenderPass.NativeMethodInfoPtr_FrameCleanup_Public_Virtual_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorRenderPass>.NativeClassPtr, 100665861);
			MotionVectorRenderPass.NativeMethodInfoPtr_ExecuteCommand_Private_Void_ScriptableRenderContext_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorRenderPass>.NativeClassPtr, 100665862);
		}

		// Token: 0x06001DD8 RID: 7640 RVA: 0x00003854 File Offset: 0x00001A54
		public MotionVectorRenderPass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x06001DD9 RID: 7641 RVA: 0x000813D4 File Offset: 0x0007F5D4
		// (set) Token: 0x06001DDA RID: 7642 RVA: 0x000813F4 File Offset: 0x0007F5F4
		public unsafe static string kPreviousViewProjectionMatrix
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MotionVectorRenderPass.NativeFieldInfoPtr_kPreviousViewProjectionMatrix, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MotionVectorRenderPass.NativeFieldInfoPtr_kPreviousViewProjectionMatrix, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x06001DDB RID: 7643 RVA: 0x0008140C File Offset: 0x0007F60C
		// (set) Token: 0x06001DDC RID: 7644 RVA: 0x0008142C File Offset: 0x0007F62C
		public unsafe static string kPreviousViewProjectionMatrixStero
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MotionVectorRenderPass.NativeFieldInfoPtr_kPreviousViewProjectionMatrixStero, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MotionVectorRenderPass.NativeFieldInfoPtr_kPreviousViewProjectionMatrixStero, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x06001DDD RID: 7645 RVA: 0x00081444 File Offset: 0x0007F644
		// (set) Token: 0x06001DDE RID: 7646 RVA: 0x00081464 File Offset: 0x0007F664
		public unsafe static string kMotionVectorTexture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MotionVectorRenderPass.NativeFieldInfoPtr_kMotionVectorTexture, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MotionVectorRenderPass.NativeFieldInfoPtr_kMotionVectorTexture, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x06001DDF RID: 7647 RVA: 0x0008147C File Offset: 0x0007F67C
		// (set) Token: 0x06001DE0 RID: 7648 RVA: 0x0008149A File Offset: 0x0007F69A
		public unsafe static GraphicsFormat m_TargetFormat
		{
			get
			{
				GraphicsFormat graphicsFormat;
				IL2CPP.il2cpp_field_static_get_value(MotionVectorRenderPass.NativeFieldInfoPtr_m_TargetFormat, (void*)(&graphicsFormat));
				return graphicsFormat;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MotionVectorRenderPass.NativeFieldInfoPtr_m_TargetFormat, (void*)(&value));
			}
		}

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x06001DE1 RID: 7649 RVA: 0x000814AC File Offset: 0x0007F6AC
		// (set) Token: 0x06001DE2 RID: 7650 RVA: 0x000814D7 File Offset: 0x0007F6D7
		public unsafe static Il2CppStringArray s_ShaderTags
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MotionVectorRenderPass.NativeFieldInfoPtr_s_ShaderTags, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MotionVectorRenderPass.NativeFieldInfoPtr_s_ShaderTags, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x06001DE3 RID: 7651 RVA: 0x000814EC File Offset: 0x0007F6EC
		// (set) Token: 0x06001DE4 RID: 7652 RVA: 0x00081514 File Offset: 0x0007F714
		public unsafe RenderTargetHandle m_MotionVectorHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorRenderPass.NativeFieldInfoPtr_m_MotionVectorHandle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorRenderPass.NativeFieldInfoPtr_m_MotionVectorHandle)) = value;
			}
		}

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x06001DE5 RID: 7653 RVA: 0x00081538 File Offset: 0x0007F738
		// (set) Token: 0x06001DE6 RID: 7654 RVA: 0x0008156C File Offset: 0x0007F76C
		public unsafe Material m_CameraMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorRenderPass.NativeFieldInfoPtr_m_CameraMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorRenderPass.NativeFieldInfoPtr_m_CameraMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x06001DE7 RID: 7655 RVA: 0x00081594 File Offset: 0x0007F794
		// (set) Token: 0x06001DE8 RID: 7656 RVA: 0x000815C8 File Offset: 0x0007F7C8
		public unsafe Material m_ObjectMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorRenderPass.NativeFieldInfoPtr_m_ObjectMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorRenderPass.NativeFieldInfoPtr_m_ObjectMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x06001DE9 RID: 7657 RVA: 0x000815F0 File Offset: 0x0007F7F0
		// (set) Token: 0x06001DEA RID: 7658 RVA: 0x00081624 File Offset: 0x0007F824
		public unsafe PreviousFrameData m_MotionData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorRenderPass.NativeFieldInfoPtr_m_MotionData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PreviousFrameData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorRenderPass.NativeFieldInfoPtr_m_MotionData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x06001DEB RID: 7659 RVA: 0x0008164C File Offset: 0x0007F84C
		// (set) Token: 0x06001DEC RID: 7660 RVA: 0x00081680 File Offset: 0x0007F880
		public unsafe ProfilingSampler m_ProfilingSampler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorRenderPass.NativeFieldInfoPtr_m_ProfilingSampler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorRenderPass.NativeFieldInfoPtr_m_ProfilingSampler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040014E5 RID: 5349
		private static readonly IntPtr NativeFieldInfoPtr_kPreviousViewProjectionMatrix;

		// Token: 0x040014E6 RID: 5350
		private static readonly IntPtr NativeFieldInfoPtr_kPreviousViewProjectionMatrixStero;

		// Token: 0x040014E7 RID: 5351
		private static readonly IntPtr NativeFieldInfoPtr_kMotionVectorTexture;

		// Token: 0x040014E8 RID: 5352
		private static readonly IntPtr NativeFieldInfoPtr_m_TargetFormat;

		// Token: 0x040014E9 RID: 5353
		private static readonly IntPtr NativeFieldInfoPtr_s_ShaderTags;

		// Token: 0x040014EA RID: 5354
		private static readonly IntPtr NativeFieldInfoPtr_m_MotionVectorHandle;

		// Token: 0x040014EB RID: 5355
		private static readonly IntPtr NativeFieldInfoPtr_m_CameraMaterial;

		// Token: 0x040014EC RID: 5356
		private static readonly IntPtr NativeFieldInfoPtr_m_ObjectMaterial;

		// Token: 0x040014ED RID: 5357
		private static readonly IntPtr NativeFieldInfoPtr_m_MotionData;

		// Token: 0x040014EE RID: 5358
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSampler;

		// Token: 0x040014EF RID: 5359
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Material_Material_0;

		// Token: 0x040014F0 RID: 5360
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Internal_Void_PreviousFrameData_0;

		// Token: 0x040014F1 RID: 5361
		private static readonly IntPtr NativeMethodInfoPtr_Configure_Public_Virtual_Void_CommandBuffer_RenderTextureDescriptor_0;

		// Token: 0x040014F2 RID: 5362
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x040014F3 RID: 5363
		private static readonly IntPtr NativeMethodInfoPtr_GetDrawingSettings_Private_DrawingSettings_byref_RenderingData_0;

		// Token: 0x040014F4 RID: 5364
		private static readonly IntPtr NativeMethodInfoPtr_DrawCameraMotionVectors_Private_Void_ScriptableRenderContext_CommandBuffer_Camera_0;

		// Token: 0x040014F5 RID: 5365
		private static readonly IntPtr NativeMethodInfoPtr_DrawObjectMotionVectors_Private_Void_ScriptableRenderContext_byref_RenderingData_Camera_0;

		// Token: 0x040014F6 RID: 5366
		private static readonly IntPtr NativeMethodInfoPtr_FrameCleanup_Public_Virtual_Void_CommandBuffer_0;

		// Token: 0x040014F7 RID: 5367
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteCommand_Private_Void_ScriptableRenderContext_CommandBuffer_0;
	}
}
