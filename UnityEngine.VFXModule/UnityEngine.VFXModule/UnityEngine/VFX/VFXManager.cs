using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering;

namespace UnityEngine.VFX
{
	// Token: 0x02000021 RID: 33
	public static class VFXManager : Object
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00003AE4 File Offset: 0x00001CE4
		public unsafe static ScriptableObject runtimeResources
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1174397, RefRangeEnd = 1174398, XrefRangeStart = 1174395, XrefRangeEnd = 1174397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXManager.NativeMethodInfoPtr_get_runtimeResources_Internal_Static_get_ScriptableObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScriptableObject>(intPtr3) : null;
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00003B2C File Offset: 0x00001D2C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1174407, RefRangeEnd = 1174410, XrefRangeStart = 1174398, XrefRangeEnd = 1174407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PrepareCamera(Camera cam)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cam);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXManager.NativeMethodInfoPtr_PrepareCamera_Public_Static_Void_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00003B78 File Offset: 0x00001D78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174410, XrefRangeEnd = 1174415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PrepareCamera(Camera cam, VFXCameraXRSettings camXRSettings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cam);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref camXRSettings;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXManager.NativeMethodInfoPtr_PrepareCamera_Public_Static_Void_Camera_VFXCameraXRSettings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00003BD8 File Offset: 0x00001DD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1174424, RefRangeEnd = 1174425, XrefRangeStart = 1174415, XrefRangeEnd = 1174424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ProcessCameraCommand(Camera cam, CommandBuffer cmd)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cam);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXManager.NativeMethodInfoPtr_ProcessCameraCommand_Public_Static_Void_Camera_CommandBuffer_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00003C3C File Offset: 0x00001E3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174425, XrefRangeEnd = 1174430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ProcessCameraCommand(Camera cam, CommandBuffer cmd, VFXCameraXRSettings camXRSettings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cam);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref camXRSettings;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXManager.NativeMethodInfoPtr_ProcessCameraCommand_Public_Static_Void_Camera_CommandBuffer_VFXCameraXRSettings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00003CB4 File Offset: 0x00001EB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174430, XrefRangeEnd = 1174432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PrepareCamera_Injected(Camera cam, ref VFXCameraXRSettings camXRSettings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cam);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &camXRSettings;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXManager.NativeMethodInfoPtr_PrepareCamera_Injected_Private_Static_Void_Camera_byref_VFXCameraXRSettings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00003D14 File Offset: 0x00001F14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174432, XrefRangeEnd = 1174434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ProcessCameraCommand_Injected(Camera cam, CommandBuffer cmd, ref VFXCameraXRSettings camXRSettings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cam);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &camXRSettings;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXManager.NativeMethodInfoPtr_ProcessCameraCommand_Injected_Private_Static_Void_Camera_CommandBuffer_byref_VFXCameraXRSettings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00003D8C File Offset: 0x00001F8C
		// Note: this type is marked as 'beforefieldinit'.
		static VFXManager()
		{
			Il2CppClassPointerStore<VFXManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.VFXModule.dll", "UnityEngine.VFX", "VFXManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXManager>.NativeClassPtr);
			VFXManager.NativeFieldInfoPtr_kDefaultCameraXRSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXManager>.NativeClassPtr, "kDefaultCameraXRSettings");
			VFXManager.NativeMethodInfoPtr_get_runtimeResources_Internal_Static_get_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXManager>.NativeClassPtr, 100663330);
			VFXManager.NativeMethodInfoPtr_PrepareCamera_Public_Static_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXManager>.NativeClassPtr, 100663331);
			VFXManager.NativeMethodInfoPtr_PrepareCamera_Public_Static_Void_Camera_VFXCameraXRSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXManager>.NativeClassPtr, 100663332);
			VFXManager.NativeMethodInfoPtr_ProcessCameraCommand_Public_Static_Void_Camera_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXManager>.NativeClassPtr, 100663333);
			VFXManager.NativeMethodInfoPtr_ProcessCameraCommand_Public_Static_Void_Camera_CommandBuffer_VFXCameraXRSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXManager>.NativeClassPtr, 100663334);
			VFXManager.NativeMethodInfoPtr_PrepareCamera_Injected_Private_Static_Void_Camera_byref_VFXCameraXRSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXManager>.NativeClassPtr, 100663336);
			VFXManager.NativeMethodInfoPtr_ProcessCameraCommand_Injected_Private_Static_Void_Camera_CommandBuffer_byref_VFXCameraXRSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXManager>.NativeClassPtr, 100663337);
			VFXManager.GetComponentsDelegateField = IL2CPP.ResolveICall<VFXManager.GetComponentsDelegate>("UnityEngine.VFX.VFXManager::GetComponents");
			VFXManager.get_fixedTimeStepDelegateField = IL2CPP.ResolveICall<VFXManager.get_fixedTimeStepDelegate>("UnityEngine.VFX.VFXManager::get_fixedTimeStep");
			VFXManager.set_fixedTimeStepDelegateField = IL2CPP.ResolveICall<VFXManager.set_fixedTimeStepDelegate>("UnityEngine.VFX.VFXManager::set_fixedTimeStep");
			VFXManager.get_maxDeltaTimeDelegateField = IL2CPP.ResolveICall<VFXManager.get_maxDeltaTimeDelegate>("UnityEngine.VFX.VFXManager::get_maxDeltaTime");
			VFXManager.set_maxDeltaTimeDelegateField = IL2CPP.ResolveICall<VFXManager.set_maxDeltaTimeDelegate>("UnityEngine.VFX.VFXManager::set_maxDeltaTime");
			VFXManager.get_renderPipeSettingsPathDelegateField = IL2CPP.ResolveICall<VFXManager.get_renderPipeSettingsPathDelegate>("UnityEngine.VFX.VFXManager::get_renderPipeSettingsPath");
			VFXManager.IsCameraBufferNeededDelegateField = IL2CPP.ResolveICall<VFXManager.IsCameraBufferNeededDelegate>("UnityEngine.VFX.VFXManager::IsCameraBufferNeeded");
			VFXManager.SetCameraBufferDelegateField = IL2CPP.ResolveICall<VFXManager.SetCameraBufferDelegate>("UnityEngine.VFX.VFXManager::SetCameraBuffer");
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00002D11 File Offset: 0x00000F11
		public VFXManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00003ED4 File Offset: 0x000020D4
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00003EF2 File Offset: 0x000020F2
		public unsafe static VFXCameraXRSettings kDefaultCameraXRSettings
		{
			get
			{
				VFXCameraXRSettings vfxcameraXRSettings;
				IL2CPP.il2cpp_field_static_get_value(VFXManager.NativeFieldInfoPtr_kDefaultCameraXRSettings, (void*)(&vfxcameraXRSettings));
				return vfxcameraXRSettings;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VFXManager.NativeFieldInfoPtr_kDefaultCameraXRSettings, (void*)(&value));
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00003F04 File Offset: 0x00002104
		public static Il2CppReferenceArray<VisualEffect> GetComponents()
		{
			IntPtr intPtr = VFXManager.GetComponentsDelegateField();
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<VisualEffect>>(intPtr2) : null;
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00003F33 File Offset: 0x00002133
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00003F3F File Offset: 0x0000213F
		public static float fixedTimeStep
		{
			get
			{
				return VFXManager.get_fixedTimeStepDelegateField();
			}
			set
			{
				VFXManager.set_fixedTimeStepDelegateField(value);
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00003F4F File Offset: 0x0000214F
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00003F5B File Offset: 0x0000215B
		public static float maxDeltaTime
		{
			get
			{
				return VFXManager.get_maxDeltaTimeDelegateField();
			}
			set
			{
				VFXManager.set_maxDeltaTimeDelegateField(value);
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00003F6C File Offset: 0x0000216C
		public static string renderPipeSettingsPath
		{
			get
			{
				IntPtr intPtr = VFXManager.get_renderPipeSettingsPathDelegateField();
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00003F90 File Offset: 0x00002190
		public static void ProcessCamera(Camera cam)
		{
			VFXManager.PrepareCamera(cam, VFXManager.kDefaultCameraXRSettings);
			VFXManager.ProcessCameraCommand(cam, null, VFXManager.kDefaultCameraXRSettings);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00003FAC File Offset: 0x000021AC
		public static VFXCameraBufferTypes IsCameraBufferNeeded(Camera cam)
		{
			return VFXManager.IsCameraBufferNeededDelegateField(IL2CPP.Il2CppObjectBaseToPtr(cam));
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00003FC1 File Offset: 0x000021C1
		public static void SetCameraBuffer(Camera cam, VFXCameraBufferTypes type, Texture buffer, int x, int y, int width, int height)
		{
			VFXManager.SetCameraBufferDelegateField(IL2CPP.Il2CppObjectBaseToPtr(cam), type, IL2CPP.Il2CppObjectBaseToPtr(buffer), x, y, width, height);
		}

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeFieldInfoPtr_kDefaultCameraXRSettings;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_get_runtimeResources_Internal_Static_get_ScriptableObject_0;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeMethodInfoPtr_PrepareCamera_Public_Static_Void_Camera_0;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeMethodInfoPtr_PrepareCamera_Public_Static_Void_Camera_VFXCameraXRSettings_0;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeMethodInfoPtr_ProcessCameraCommand_Public_Static_Void_Camera_CommandBuffer_0;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeMethodInfoPtr_ProcessCameraCommand_Public_Static_Void_Camera_CommandBuffer_VFXCameraXRSettings_0;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeMethodInfoPtr_PrepareCamera_Injected_Private_Static_Void_Camera_byref_VFXCameraXRSettings_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr_ProcessCameraCommand_Injected_Private_Static_Void_Camera_CommandBuffer_byref_VFXCameraXRSettings_0;

		// Token: 0x0400004E RID: 78
		private static readonly VFXManager.GetComponentsDelegate GetComponentsDelegateField;

		// Token: 0x0400004F RID: 79
		private static readonly VFXManager.get_fixedTimeStepDelegate get_fixedTimeStepDelegateField;

		// Token: 0x04000050 RID: 80
		private static readonly VFXManager.set_fixedTimeStepDelegate set_fixedTimeStepDelegateField;

		// Token: 0x04000051 RID: 81
		private static readonly VFXManager.get_maxDeltaTimeDelegate get_maxDeltaTimeDelegateField;

		// Token: 0x04000052 RID: 82
		private static readonly VFXManager.set_maxDeltaTimeDelegate set_maxDeltaTimeDelegateField;

		// Token: 0x04000053 RID: 83
		private static readonly VFXManager.get_renderPipeSettingsPathDelegate get_renderPipeSettingsPathDelegateField;

		// Token: 0x04000054 RID: 84
		private static readonly VFXManager.IsCameraBufferNeededDelegate IsCameraBufferNeededDelegateField;

		// Token: 0x04000055 RID: 85
		private static readonly VFXManager.SetCameraBufferDelegate SetCameraBufferDelegateField;

		// Token: 0x02000022 RID: 34
		// (Invoke) Token: 0x060000C4 RID: 196
		private delegate IntPtr GetComponentsDelegate();

		// Token: 0x02000023 RID: 35
		// (Invoke) Token: 0x060000C6 RID: 198
		private delegate float get_fixedTimeStepDelegate();

		// Token: 0x02000024 RID: 36
		// (Invoke) Token: 0x060000C8 RID: 200
		private delegate void set_fixedTimeStepDelegate(float value);

		// Token: 0x02000025 RID: 37
		// (Invoke) Token: 0x060000CA RID: 202
		private delegate float get_maxDeltaTimeDelegate();

		// Token: 0x02000026 RID: 38
		// (Invoke) Token: 0x060000CC RID: 204
		private delegate void set_maxDeltaTimeDelegate(float value);

		// Token: 0x02000027 RID: 39
		// (Invoke) Token: 0x060000CE RID: 206
		private delegate IntPtr get_renderPipeSettingsPathDelegate();

		// Token: 0x02000028 RID: 40
		// (Invoke) Token: 0x060000D0 RID: 208
		private delegate VFXCameraBufferTypes IsCameraBufferNeededDelegate(IntPtr cam);

		// Token: 0x02000029 RID: 41
		// (Invoke) Token: 0x060000D2 RID: 210
		private delegate void SetCameraBufferDelegate(IntPtr cam, VFXCameraBufferTypes type, IntPtr buffer, int x, int y, int width, int height);
	}
}
