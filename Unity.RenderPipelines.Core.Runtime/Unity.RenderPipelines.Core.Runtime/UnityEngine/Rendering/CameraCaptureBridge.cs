using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering
{
	// Token: 0x02000141 RID: 321
	public static class CameraCaptureBridge : Object
	{
		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000FB5 RID: 4021 RVA: 0x0004CC38 File Offset: 0x0004AE38
		// (set) Token: 0x06000FB6 RID: 4022 RVA: 0x0004CC7C File Offset: 0x0004AE7C
		public unsafe static bool enabled
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935843, XrefRangeEnd = 935847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraCaptureBridge.NativeMethodInfoPtr_get_enabled_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935847, XrefRangeEnd = 935851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraCaptureBridge.NativeMethodInfoPtr_set_enabled_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x0004CCC4 File Offset: 0x0004AEC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 935865, RefRangeEnd = 935866, XrefRangeStart = 935851, XrefRangeEnd = 935865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerator<Action<RenderTargetIdentifier, CommandBuffer>> GetCaptureActions(Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraCaptureBridge.NativeMethodInfoPtr_GetCaptureActions_Public_Static_IEnumerator_1_Action_2_RenderTargetIdentifier_CommandBuffer_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<Action<RenderTargetIdentifier, CommandBuffer>>>(intPtr3) : null;
			}
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x0004CD24 File Offset: 0x0004AF24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935866, XrefRangeEnd = 935888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddCaptureAction(Camera camera, Action<RenderTargetIdentifier, CommandBuffer> action)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraCaptureBridge.NativeMethodInfoPtr_AddCaptureAction_Public_Static_Void_Camera_Action_2_RenderTargetIdentifier_CommandBuffer_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x0004CD88 File Offset: 0x0004AF88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935888, XrefRangeEnd = 935902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveCaptureAction(Camera camera, Action<RenderTargetIdentifier, CommandBuffer> action)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraCaptureBridge.NativeMethodInfoPtr_RemoveCaptureAction_Public_Static_Void_Camera_Action_2_RenderTargetIdentifier_CommandBuffer_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x0004CDEC File Offset: 0x0004AFEC
		// Note: this type is marked as 'beforefieldinit'.
		static CameraCaptureBridge()
		{
			Il2CppClassPointerStore<CameraCaptureBridge>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "CameraCaptureBridge");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraCaptureBridge>.NativeClassPtr);
			CameraCaptureBridge.NativeFieldInfoPtr_actionDict = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraCaptureBridge>.NativeClassPtr, "actionDict");
			CameraCaptureBridge.NativeFieldInfoPtr__enabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraCaptureBridge>.NativeClassPtr, "_enabled");
			CameraCaptureBridge.NativeMethodInfoPtr_get_enabled_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraCaptureBridge>.NativeClassPtr, 100664971);
			CameraCaptureBridge.NativeMethodInfoPtr_set_enabled_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraCaptureBridge>.NativeClassPtr, 100664972);
			CameraCaptureBridge.NativeMethodInfoPtr_GetCaptureActions_Public_Static_IEnumerator_1_Action_2_RenderTargetIdentifier_CommandBuffer_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraCaptureBridge>.NativeClassPtr, 100664973);
			CameraCaptureBridge.NativeMethodInfoPtr_AddCaptureAction_Public_Static_Void_Camera_Action_2_RenderTargetIdentifier_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraCaptureBridge>.NativeClassPtr, 100664974);
			CameraCaptureBridge.NativeMethodInfoPtr_RemoveCaptureAction_Public_Static_Void_Camera_Action_2_RenderTargetIdentifier_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraCaptureBridge>.NativeClassPtr, 100664975);
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public CameraCaptureBridge(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06000FBC RID: 4028 RVA: 0x0004CEA8 File Offset: 0x0004B0A8
		// (set) Token: 0x06000FBD RID: 4029 RVA: 0x0004CED3 File Offset: 0x0004B0D3
		public unsafe static Dictionary<Camera, HashSet<Action<RenderTargetIdentifier, CommandBuffer>>> actionDict
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CameraCaptureBridge.NativeFieldInfoPtr_actionDict, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Camera, HashSet<Action<RenderTargetIdentifier, CommandBuffer>>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CameraCaptureBridge.NativeFieldInfoPtr_actionDict, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06000FBE RID: 4030 RVA: 0x0004CEE8 File Offset: 0x0004B0E8
		// (set) Token: 0x06000FBF RID: 4031 RVA: 0x0004CF06 File Offset: 0x0004B106
		public unsafe static bool _enabled
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(CameraCaptureBridge.NativeFieldInfoPtr__enabled, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CameraCaptureBridge.NativeFieldInfoPtr__enabled, (void*)(&value));
			}
		}

		// Token: 0x04000BAB RID: 2987
		private static readonly IntPtr NativeFieldInfoPtr_actionDict;

		// Token: 0x04000BAC RID: 2988
		private static readonly IntPtr NativeFieldInfoPtr__enabled;

		// Token: 0x04000BAD RID: 2989
		private static readonly IntPtr NativeMethodInfoPtr_get_enabled_Public_Static_get_Boolean_0;

		// Token: 0x04000BAE RID: 2990
		private static readonly IntPtr NativeMethodInfoPtr_set_enabled_Public_Static_set_Void_Boolean_0;

		// Token: 0x04000BAF RID: 2991
		private static readonly IntPtr NativeMethodInfoPtr_GetCaptureActions_Public_Static_IEnumerator_1_Action_2_RenderTargetIdentifier_CommandBuffer_Camera_0;

		// Token: 0x04000BB0 RID: 2992
		private static readonly IntPtr NativeMethodInfoPtr_AddCaptureAction_Public_Static_Void_Camera_Action_2_RenderTargetIdentifier_CommandBuffer_0;

		// Token: 0x04000BB1 RID: 2993
		private static readonly IntPtr NativeMethodInfoPtr_RemoveCaptureAction_Public_Static_Void_Camera_Action_2_RenderTargetIdentifier_CommandBuffer_0;
	}
}
