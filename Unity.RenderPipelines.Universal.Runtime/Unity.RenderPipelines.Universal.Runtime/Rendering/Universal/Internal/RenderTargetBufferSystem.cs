using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001CD RID: 461
	public sealed class RenderTargetBufferSystem : Object
	{
		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x06001F44 RID: 8004 RVA: 0x00086854 File Offset: 0x00084A54
		public unsafe RenderTargetBufferSystem.SwapBuffer backBuffer
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 747079, XrefRangeEnd = 747084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetBufferSystem.NativeMethodInfoPtr_get_backBuffer_Private_get_SwapBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x06001F45 RID: 8005 RVA: 0x000868A4 File Offset: 0x00084AA4
		public unsafe RenderTargetBufferSystem.SwapBuffer frontBuffer
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 747089, RefRangeEnd = 747091, XrefRangeStart = 747084, XrefRangeEnd = 747089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetBufferSystem.NativeMethodInfoPtr_get_frontBuffer_Private_get_SwapBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F46 RID: 8006 RVA: 0x000868F4 File Offset: 0x00084AF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747109, RefRangeEnd = 747110, XrefRangeStart = 747091, XrefRangeEnd = 747109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderTargetBufferSystem(string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetBufferSystem.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001F47 RID: 8007 RVA: 0x00086958 File Offset: 0x00084B58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747115, RefRangeEnd = 747116, XrefRangeStart = 747110, XrefRangeEnd = 747115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderTargetHandle GetBackBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetBufferSystem.NativeMethodInfoPtr_GetBackBuffer_Public_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F48 RID: 8008 RVA: 0x000869A8 File Offset: 0x00084BA8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 747122, RefRangeEnd = 747127, XrefRangeStart = 747116, XrefRangeEnd = 747122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderTargetHandle GetBackBuffer(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetBufferSystem.NativeMethodInfoPtr_GetBackBuffer_Public_RenderTargetHandle_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F49 RID: 8009 RVA: 0x00086A10 File Offset: 0x00084C10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747174, RefRangeEnd = 747175, XrefRangeStart = 747127, XrefRangeEnd = 747174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderTargetHandle GetFrontBuffer(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetBufferSystem.NativeMethodInfoPtr_GetFrontBuffer_Public_RenderTargetHandle_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F4A RID: 8010 RVA: 0x00086A78 File Offset: 0x00084C78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747179, RefRangeEnd = 747180, XrefRangeStart = 747175, XrefRangeEnd = 747179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Swap()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetBufferSystem.NativeMethodInfoPtr_Swap_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F4B RID: 8011 RVA: 0x00086ABC File Offset: 0x00084CBC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 747189, RefRangeEnd = 747192, XrefRangeStart = 747180, XrefRangeEnd = 747189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetBufferSystem.NativeMethodInfoPtr_Initialize_Private_Void_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001F4C RID: 8012 RVA: 0x00086B18 File Offset: 0x00084D18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747198, RefRangeEnd = 747199, XrefRangeStart = 747192, XrefRangeEnd = 747198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetBufferSystem.NativeMethodInfoPtr_Clear_Public_Void_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001F4D RID: 8013 RVA: 0x00086B74 File Offset: 0x00084D74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747211, RefRangeEnd = 747212, XrefRangeStart = 747199, XrefRangeEnd = 747211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCameraSettings(CommandBuffer cmd, RenderTextureDescriptor desc, FilterMode filterMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref desc;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref filterMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetBufferSystem.NativeMethodInfoPtr_SetCameraSettings_Public_Void_CommandBuffer_RenderTextureDescriptor_FilterMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F4E RID: 8014 RVA: 0x00086BF4 File Offset: 0x00084DF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 747212, XrefRangeEnd = 747216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCameraSettings(RenderTextureDescriptor desc, FilterMode filterMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref desc;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref filterMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetBufferSystem.NativeMethodInfoPtr_SetCameraSettings_Public_Void_RenderTextureDescriptor_FilterMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F4F RID: 8015 RVA: 0x00086C5C File Offset: 0x00084E5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 747216, RefRangeEnd = 747218, XrefRangeStart = 747216, XrefRangeEnd = 747216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderTargetHandle GetBufferA()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetBufferSystem.NativeMethodInfoPtr_GetBufferA_Public_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F50 RID: 8016 RVA: 0x00086CAC File Offset: 0x00084EAC
		[CallerCount(0)]
		public unsafe void EnableMSAA(bool enable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enable;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetBufferSystem.NativeMethodInfoPtr_EnableMSAA_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001F51 RID: 8017 RVA: 0x00086D00 File Offset: 0x00084F00
		// Note: this type is marked as 'beforefieldinit'.
		static RenderTargetBufferSystem()
		{
			Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "RenderTargetBufferSystem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr);
			RenderTargetBufferSystem.NativeFieldInfoPtr_m_A = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr, "m_A");
			RenderTargetBufferSystem.NativeFieldInfoPtr_m_B = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr, "m_B");
			RenderTargetBufferSystem.NativeFieldInfoPtr_m_AisBackBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr, "m_AisBackBuffer");
			RenderTargetBufferSystem.NativeFieldInfoPtr_m_Desc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr, "m_Desc");
			RenderTargetBufferSystem.NativeFieldInfoPtr_m_FilterMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr, "m_FilterMode");
			RenderTargetBufferSystem.NativeFieldInfoPtr_m_AllowMSAA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr, "m_AllowMSAA");
			RenderTargetBufferSystem.NativeFieldInfoPtr_m_RTisAllocated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr, "m_RTisAllocated");
			RenderTargetBufferSystem.NativeMethodInfoPtr_get_backBuffer_Private_get_SwapBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr, 100665935);
			RenderTargetBufferSystem.NativeMethodInfoPtr_get_frontBuffer_Private_get_SwapBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr, 100665936);
			RenderTargetBufferSystem.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr, 100665937);
			RenderTargetBufferSystem.NativeMethodInfoPtr_GetBackBuffer_Public_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr, 100665938);
			RenderTargetBufferSystem.NativeMethodInfoPtr_GetBackBuffer_Public_RenderTargetHandle_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr, 100665939);
			RenderTargetBufferSystem.NativeMethodInfoPtr_GetFrontBuffer_Public_RenderTargetHandle_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr, 100665940);
			RenderTargetBufferSystem.NativeMethodInfoPtr_Swap_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr, 100665941);
			RenderTargetBufferSystem.NativeMethodInfoPtr_Initialize_Private_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr, 100665942);
			RenderTargetBufferSystem.NativeMethodInfoPtr_Clear_Public_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr, 100665943);
			RenderTargetBufferSystem.NativeMethodInfoPtr_SetCameraSettings_Public_Void_CommandBuffer_RenderTextureDescriptor_FilterMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr, 100665944);
			RenderTargetBufferSystem.NativeMethodInfoPtr_SetCameraSettings_Public_Void_RenderTextureDescriptor_FilterMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr, 100665945);
			RenderTargetBufferSystem.NativeMethodInfoPtr_GetBufferA_Public_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr, 100665946);
			RenderTargetBufferSystem.NativeMethodInfoPtr_EnableMSAA_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr, 100665947);
		}

		// Token: 0x06001F52 RID: 8018 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public RenderTargetBufferSystem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x06001F53 RID: 8019 RVA: 0x00086EC0 File Offset: 0x000850C0
		// (set) Token: 0x06001F54 RID: 8020 RVA: 0x00086EE8 File Offset: 0x000850E8
		public unsafe RenderTargetBufferSystem.SwapBuffer m_A
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTargetBufferSystem.NativeFieldInfoPtr_m_A);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTargetBufferSystem.NativeFieldInfoPtr_m_A)) = value;
			}
		}

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x06001F55 RID: 8021 RVA: 0x00086F0C File Offset: 0x0008510C
		// (set) Token: 0x06001F56 RID: 8022 RVA: 0x00086F34 File Offset: 0x00085134
		public unsafe RenderTargetBufferSystem.SwapBuffer m_B
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTargetBufferSystem.NativeFieldInfoPtr_m_B);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTargetBufferSystem.NativeFieldInfoPtr_m_B)) = value;
			}
		}

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x06001F57 RID: 8023 RVA: 0x00086F58 File Offset: 0x00085158
		// (set) Token: 0x06001F58 RID: 8024 RVA: 0x00086F76 File Offset: 0x00085176
		public unsafe static bool m_AisBackBuffer
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(RenderTargetBufferSystem.NativeFieldInfoPtr_m_AisBackBuffer, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderTargetBufferSystem.NativeFieldInfoPtr_m_AisBackBuffer, (void*)(&value));
			}
		}

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x06001F59 RID: 8025 RVA: 0x00086F88 File Offset: 0x00085188
		// (set) Token: 0x06001F5A RID: 8026 RVA: 0x00086FA6 File Offset: 0x000851A6
		public unsafe static RenderTextureDescriptor m_Desc
		{
			get
			{
				RenderTextureDescriptor renderTextureDescriptor;
				IL2CPP.il2cpp_field_static_get_value(RenderTargetBufferSystem.NativeFieldInfoPtr_m_Desc, (void*)(&renderTextureDescriptor));
				return renderTextureDescriptor;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderTargetBufferSystem.NativeFieldInfoPtr_m_Desc, (void*)(&value));
			}
		}

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x06001F5B RID: 8027 RVA: 0x00086FB8 File Offset: 0x000851B8
		// (set) Token: 0x06001F5C RID: 8028 RVA: 0x00086FE0 File Offset: 0x000851E0
		public unsafe FilterMode m_FilterMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTargetBufferSystem.NativeFieldInfoPtr_m_FilterMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTargetBufferSystem.NativeFieldInfoPtr_m_FilterMode)) = value;
			}
		}

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x06001F5D RID: 8029 RVA: 0x00087004 File Offset: 0x00085204
		// (set) Token: 0x06001F5E RID: 8030 RVA: 0x0008702C File Offset: 0x0008522C
		public unsafe bool m_AllowMSAA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTargetBufferSystem.NativeFieldInfoPtr_m_AllowMSAA);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTargetBufferSystem.NativeFieldInfoPtr_m_AllowMSAA)) = value;
			}
		}

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x06001F5F RID: 8031 RVA: 0x00087050 File Offset: 0x00085250
		// (set) Token: 0x06001F60 RID: 8032 RVA: 0x00087078 File Offset: 0x00085278
		public unsafe bool m_RTisAllocated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTargetBufferSystem.NativeFieldInfoPtr_m_RTisAllocated);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderTargetBufferSystem.NativeFieldInfoPtr_m_RTisAllocated)) = value;
			}
		}

		// Token: 0x040015BD RID: 5565
		private static readonly IntPtr NativeFieldInfoPtr_m_A;

		// Token: 0x040015BE RID: 5566
		private static readonly IntPtr NativeFieldInfoPtr_m_B;

		// Token: 0x040015BF RID: 5567
		private static readonly IntPtr NativeFieldInfoPtr_m_AisBackBuffer;

		// Token: 0x040015C0 RID: 5568
		private static readonly IntPtr NativeFieldInfoPtr_m_Desc;

		// Token: 0x040015C1 RID: 5569
		private static readonly IntPtr NativeFieldInfoPtr_m_FilterMode;

		// Token: 0x040015C2 RID: 5570
		private static readonly IntPtr NativeFieldInfoPtr_m_AllowMSAA;

		// Token: 0x040015C3 RID: 5571
		private static readonly IntPtr NativeFieldInfoPtr_m_RTisAllocated;

		// Token: 0x040015C4 RID: 5572
		private static readonly IntPtr NativeMethodInfoPtr_get_backBuffer_Private_get_SwapBuffer_0;

		// Token: 0x040015C5 RID: 5573
		private static readonly IntPtr NativeMethodInfoPtr_get_frontBuffer_Private_get_SwapBuffer_0;

		// Token: 0x040015C6 RID: 5574
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040015C7 RID: 5575
		private static readonly IntPtr NativeMethodInfoPtr_GetBackBuffer_Public_RenderTargetHandle_0;

		// Token: 0x040015C8 RID: 5576
		private static readonly IntPtr NativeMethodInfoPtr_GetBackBuffer_Public_RenderTargetHandle_CommandBuffer_0;

		// Token: 0x040015C9 RID: 5577
		private static readonly IntPtr NativeMethodInfoPtr_GetFrontBuffer_Public_RenderTargetHandle_CommandBuffer_0;

		// Token: 0x040015CA RID: 5578
		private static readonly IntPtr NativeMethodInfoPtr_Swap_Public_Void_0;

		// Token: 0x040015CB RID: 5579
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Void_CommandBuffer_0;

		// Token: 0x040015CC RID: 5580
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_CommandBuffer_0;

		// Token: 0x040015CD RID: 5581
		private static readonly IntPtr NativeMethodInfoPtr_SetCameraSettings_Public_Void_CommandBuffer_RenderTextureDescriptor_FilterMode_0;

		// Token: 0x040015CE RID: 5582
		private static readonly IntPtr NativeMethodInfoPtr_SetCameraSettings_Public_Void_RenderTextureDescriptor_FilterMode_0;

		// Token: 0x040015CF RID: 5583
		private static readonly IntPtr NativeMethodInfoPtr_GetBufferA_Public_RenderTargetHandle_0;

		// Token: 0x040015D0 RID: 5584
		private static readonly IntPtr NativeMethodInfoPtr_EnableMSAA_Public_Void_Boolean_0;

		// Token: 0x020001CE RID: 462
		[StructLayout(2)]
		public struct SwapBuffer
		{
			// Token: 0x06001F61 RID: 8033 RVA: 0x0008709C File Offset: 0x0008529C
			// Note: this type is marked as 'beforefieldinit'.
			static SwapBuffer()
			{
				Il2CppClassPointerStore<RenderTargetBufferSystem.SwapBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderTargetBufferSystem>.NativeClassPtr, "SwapBuffer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderTargetBufferSystem.SwapBuffer>.NativeClassPtr);
				RenderTargetBufferSystem.SwapBuffer.NativeFieldInfoPtr_rt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetBufferSystem.SwapBuffer>.NativeClassPtr, "rt");
				RenderTargetBufferSystem.SwapBuffer.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetBufferSystem.SwapBuffer>.NativeClassPtr, "name");
				RenderTargetBufferSystem.SwapBuffer.NativeFieldInfoPtr_msaa = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetBufferSystem.SwapBuffer>.NativeClassPtr, "msaa");
			}

			// Token: 0x06001F62 RID: 8034 RVA: 0x00087103 File Offset: 0x00085303
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RenderTargetBufferSystem.SwapBuffer>.NativeClassPtr, ref this));
			}

			// Token: 0x040015D1 RID: 5585
			private static readonly IntPtr NativeFieldInfoPtr_rt;

			// Token: 0x040015D2 RID: 5586
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x040015D3 RID: 5587
			private static readonly IntPtr NativeFieldInfoPtr_msaa;

			// Token: 0x040015D4 RID: 5588
			[FieldOffset(0)]
			public RenderTargetHandle rt;

			// Token: 0x040015D5 RID: 5589
			[FieldOffset(48)]
			public int name;

			// Token: 0x040015D6 RID: 5590
			[FieldOffset(52)]
			public int msaa;
		}
	}
}
