using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200002A RID: 42
	public class UpdateMultiPassStereo : MonoBehaviour
	{
		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x00014AC4 File Offset: 0x00012CC4
		// (set) Token: 0x0600041B RID: 1051 RVA: 0x00014B1C File Offset: 0x00012D1C
		public unsafe Camera Camera
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpdateMultiPassStereo.NativeMethodInfoPtr_get_Camera_Public_get_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpdateMultiPassStereo.NativeMethodInfoPtr_set_Camera_Public_set_Void_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00014B78 File Offset: 0x00012D78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057826, XrefRangeEnd = 1057836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpdateMultiPassStereo.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00014BBC File Offset: 0x00012DBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057836, XrefRangeEnd = 1057850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpdateMultiPassStereo.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00014C00 File Offset: 0x00012E00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1057906, RefRangeEnd = 1057907, XrefRangeStart = 1057850, XrefRangeEnd = 1057906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LogXRDeviceDetails()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpdateMultiPassStereo.NativeMethodInfoPtr_LogXRDeviceDetails_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00014C44 File Offset: 0x00012E44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057907, XrefRangeEnd = 1057909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsMultiPassVrEnabled()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpdateMultiPassStereo.NativeMethodInfoPtr_IsMultiPassVrEnabled_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00014C88 File Offset: 0x00012E88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057909, XrefRangeEnd = 1057964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpdateMultiPassStereo.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00014CCC File Offset: 0x00012ECC
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UpdateMultiPassStereo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UpdateMultiPassStereo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpdateMultiPassStereo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00014D18 File Offset: 0x00012F18
		// Note: this type is marked as 'beforefieldinit'.
		static UpdateMultiPassStereo()
		{
			Il2CppClassPointerStore<UpdateMultiPassStereo>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "UpdateMultiPassStereo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UpdateMultiPassStereo>.NativeClassPtr);
			UpdateMultiPassStereo.NativeFieldInfoPtr__camera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpdateMultiPassStereo>.NativeClassPtr, "_camera");
			UpdateMultiPassStereo.NativeFieldInfoPtr_PropWorldCameraPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpdateMultiPassStereo>.NativeClassPtr, "PropWorldCameraPosition");
			UpdateMultiPassStereo.NativeFieldInfoPtr_PropWorldCameraRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpdateMultiPassStereo>.NativeClassPtr, "PropWorldCameraRight");
			UpdateMultiPassStereo.NativeFieldInfoPtr__foundCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpdateMultiPassStereo>.NativeClassPtr, "_foundCamera");
			UpdateMultiPassStereo.NativeMethodInfoPtr_get_Camera_Public_get_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpdateMultiPassStereo>.NativeClassPtr, 100663742);
			UpdateMultiPassStereo.NativeMethodInfoPtr_set_Camera_Public_set_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpdateMultiPassStereo>.NativeClassPtr, 100663743);
			UpdateMultiPassStereo.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpdateMultiPassStereo>.NativeClassPtr, 100663744);
			UpdateMultiPassStereo.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpdateMultiPassStereo>.NativeClassPtr, 100663745);
			UpdateMultiPassStereo.NativeMethodInfoPtr_LogXRDeviceDetails_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpdateMultiPassStereo>.NativeClassPtr, 100663746);
			UpdateMultiPassStereo.NativeMethodInfoPtr_IsMultiPassVrEnabled_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpdateMultiPassStereo>.NativeClassPtr, 100663747);
			UpdateMultiPassStereo.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpdateMultiPassStereo>.NativeClassPtr, 100663748);
			UpdateMultiPassStereo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpdateMultiPassStereo>.NativeClassPtr, 100663749);
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x000041E8 File Offset: 0x000023E8
		public UpdateMultiPassStereo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x00014E38 File Offset: 0x00013038
		// (set) Token: 0x06000425 RID: 1061 RVA: 0x00014E6C File Offset: 0x0001306C
		public unsafe Camera _camera
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdateMultiPassStereo.NativeFieldInfoPtr__camera);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdateMultiPassStereo.NativeFieldInfoPtr__camera), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x00014E94 File Offset: 0x00013094
		// (set) Token: 0x06000427 RID: 1063 RVA: 0x00014ED7 File Offset: 0x000130D7
		public unsafe static LazyShaderProperty PropWorldCameraPosition
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(UpdateMultiPassStereo.NativeFieldInfoPtr_PropWorldCameraPosition, intPtr);
				return new LazyShaderProperty(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UpdateMultiPassStereo.NativeFieldInfoPtr_PropWorldCameraPosition, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x00014EF4 File Offset: 0x000130F4
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x00014F37 File Offset: 0x00013137
		public unsafe static LazyShaderProperty PropWorldCameraRight
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(UpdateMultiPassStereo.NativeFieldInfoPtr_PropWorldCameraRight, intPtr);
				return new LazyShaderProperty(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UpdateMultiPassStereo.NativeFieldInfoPtr_PropWorldCameraRight, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x00014F54 File Offset: 0x00013154
		// (set) Token: 0x0600042B RID: 1067 RVA: 0x00014F88 File Offset: 0x00013188
		public unsafe Camera _foundCamera
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdateMultiPassStereo.NativeFieldInfoPtr__foundCamera);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpdateMultiPassStereo.NativeFieldInfoPtr__foundCamera), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000347 RID: 839
		private static readonly IntPtr NativeFieldInfoPtr__camera;

		// Token: 0x04000348 RID: 840
		private static readonly IntPtr NativeFieldInfoPtr_PropWorldCameraPosition;

		// Token: 0x04000349 RID: 841
		private static readonly IntPtr NativeFieldInfoPtr_PropWorldCameraRight;

		// Token: 0x0400034A RID: 842
		private static readonly IntPtr NativeFieldInfoPtr__foundCamera;

		// Token: 0x0400034B RID: 843
		private static readonly IntPtr NativeMethodInfoPtr_get_Camera_Public_get_Camera_0;

		// Token: 0x0400034C RID: 844
		private static readonly IntPtr NativeMethodInfoPtr_set_Camera_Public_set_Void_Camera_0;

		// Token: 0x0400034D RID: 845
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400034E RID: 846
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x0400034F RID: 847
		private static readonly IntPtr NativeMethodInfoPtr_LogXRDeviceDetails_Private_Void_0;

		// Token: 0x04000350 RID: 848
		private static readonly IntPtr NativeMethodInfoPtr_IsMultiPassVrEnabled_Private_Static_Boolean_0;

		// Token: 0x04000351 RID: 849
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x04000352 RID: 850
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
