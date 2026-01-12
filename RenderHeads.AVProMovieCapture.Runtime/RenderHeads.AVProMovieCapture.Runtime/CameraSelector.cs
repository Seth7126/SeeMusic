using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000005 RID: 5
	public class CameraSelector : MonoBehaviour
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00003638 File Offset: 0x00001838
		// (set) Token: 0x06000053 RID: 83 RVA: 0x00003690 File Offset: 0x00001890
		public unsafe Camera Camera
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_get_Camera_Public_get_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048167, XrefRangeEnd = 1048168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_set_Camera_Public_set_Void_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000054 RID: 84 RVA: 0x000036EC File Offset: 0x000018EC
		// (set) Token: 0x06000055 RID: 85 RVA: 0x0000373C File Offset: 0x0000193C
		public unsafe CameraSelector.SelectByMode SelectBy
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_get_SelectBy_Public_get_SelectByMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_set_SelectBy_Public_set_Void_SelectByMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00003790 File Offset: 0x00001990
		// (set) Token: 0x06000057 RID: 87 RVA: 0x000037E0 File Offset: 0x000019E0
		public unsafe CameraSelector.ScanFrequencyMode ScanFrequency
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_get_ScanFrequency_Public_get_ScanFrequencyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048168, XrefRangeEnd = 1048169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_set_ScanFrequency_Public_set_Void_ScanFrequencyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00003834 File Offset: 0x00001A34
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00003884 File Offset: 0x00001A84
		public unsafe bool ScanHiddenCameras
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_get_ScanHiddenCameras_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_set_ScanHiddenCameras_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600005A RID: 90 RVA: 0x000038D8 File Offset: 0x00001AD8
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00003924 File Offset: 0x00001B24
		public unsafe string SelectTag
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_get_SelectTag_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048169, XrefRangeEnd = 1048170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_set_SelectTag_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00003980 File Offset: 0x00001B80
		// (set) Token: 0x0600005D RID: 93 RVA: 0x000039CC File Offset: 0x00001BCC
		public unsafe string SelectName
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_get_SelectName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048170, XrefRangeEnd = 1048171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_set_SelectName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003A28 File Offset: 0x00001C28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048171, XrefRangeEnd = 1048172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003A6C File Offset: 0x00001C6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048172, XrefRangeEnd = 1048173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003AB0 File Offset: 0x00001CB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnValidate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_OnValidate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003AF4 File Offset: 0x00001CF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048173, XrefRangeEnd = 1048174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003B38 File Offset: 0x00001D38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048174, XrefRangeEnd = 1048185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003B7C File Offset: 0x00001D7C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1048202, RefRangeEnd = 1048205, XrefRangeStart = 1048185, XrefRangeEnd = 1048202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetSceneLoading()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_ResetSceneLoading_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003BC0 File Offset: 0x00001DC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048205, XrefRangeEnd = 1048206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_OnSceneLoaded_Private_Void_Scene_LoadSceneMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003C28 File Offset: 0x00001E28
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1048216, RefRangeEnd = 1048219, XrefRangeStart = 1048206, XrefRangeEnd = 1048216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ScanForCameraChange()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_ScanForCameraChange_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00003C78 File Offset: 0x00001E78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1048244, RefRangeEnd = 1048245, XrefRangeStart = 1048219, XrefRangeEnd = 1048244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Camera FindCamera()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_FindCamera_Private_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr3) : null;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003CD0 File Offset: 0x00001ED0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1048259, RefRangeEnd = 1048262, XrefRangeStart = 1048245, XrefRangeEnd = 1048259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateCameraCache(bool forceScanHiddenCameras = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref forceScanHiddenCameras;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_UpdateCameraCache_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003D24 File Offset: 0x00001F24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048262, XrefRangeEnd = 1048268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Camera FindCameraByHighestDepth(int cameraCount, Il2CppReferenceArray<Camera> cameras)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cameraCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cameras);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_FindCameraByHighestDepth_Private_Static_Camera_Int32_Il2CppReferenceArray_1_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr3) : null;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003D98 File Offset: 0x00001F98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048268, XrefRangeEnd = 1048269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Camera FindCameraByTag(int cameraCount, Il2CppReferenceArray<Camera> cameras, string tag)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cameraCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cameras);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(tag);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_FindCameraByTag_Private_Static_Camera_Int32_Il2CppReferenceArray_1_Camera_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr3) : null;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003E24 File Offset: 0x00002024
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048269, XrefRangeEnd = 1048271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Camera FindCameraByName(int cameraCount, Il2CppReferenceArray<Camera> cameras, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cameraCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cameras);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr_FindCameraByName_Private_Static_Camera_Int32_Il2CppReferenceArray_1_Camera_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr3) : null;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003EB0 File Offset: 0x000020B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048271, XrefRangeEnd = 1048284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CameraSelector()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSelector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003EFC File Offset: 0x000020FC
		// Note: this type is marked as 'beforefieldinit'.
		static CameraSelector()
		{
			Il2CppClassPointerStore<CameraSelector>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "CameraSelector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr);
			CameraSelector.NativeFieldInfoPtr__selectBy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, "_selectBy");
			CameraSelector.NativeFieldInfoPtr__scanFrequency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, "_scanFrequency");
			CameraSelector.NativeFieldInfoPtr__scanHiddenCameras = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, "_scanHiddenCameras");
			CameraSelector.NativeFieldInfoPtr__tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, "_tag");
			CameraSelector.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, "_name");
			CameraSelector.NativeFieldInfoPtr__camera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, "_camera");
			CameraSelector.NativeFieldInfoPtr__cameraCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, "_cameraCache");
			CameraSelector.NativeFieldInfoPtr__cameraCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, "_cameraCount");
			CameraSelector.NativeFieldInfoPtr__cameraCacheFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, "_cameraCacheFrame");
			CameraSelector.NativeFieldInfoPtr__selectionDirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, "_selectionDirty");
			CameraSelector.NativeMethodInfoPtr_get_Camera_Public_get_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663328);
			CameraSelector.NativeMethodInfoPtr_set_Camera_Public_set_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663329);
			CameraSelector.NativeMethodInfoPtr_get_SelectBy_Public_get_SelectByMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663330);
			CameraSelector.NativeMethodInfoPtr_set_SelectBy_Public_set_Void_SelectByMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663331);
			CameraSelector.NativeMethodInfoPtr_get_ScanFrequency_Public_get_ScanFrequencyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663332);
			CameraSelector.NativeMethodInfoPtr_set_ScanFrequency_Public_set_Void_ScanFrequencyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663333);
			CameraSelector.NativeMethodInfoPtr_get_ScanHiddenCameras_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663334);
			CameraSelector.NativeMethodInfoPtr_set_ScanHiddenCameras_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663335);
			CameraSelector.NativeMethodInfoPtr_get_SelectTag_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663336);
			CameraSelector.NativeMethodInfoPtr_set_SelectTag_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663337);
			CameraSelector.NativeMethodInfoPtr_get_SelectName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663338);
			CameraSelector.NativeMethodInfoPtr_set_SelectName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663339);
			CameraSelector.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663340);
			CameraSelector.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663341);
			CameraSelector.NativeMethodInfoPtr_OnValidate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663342);
			CameraSelector.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663343);
			CameraSelector.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663344);
			CameraSelector.NativeMethodInfoPtr_ResetSceneLoading_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663345);
			CameraSelector.NativeMethodInfoPtr_OnSceneLoaded_Private_Void_Scene_LoadSceneMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663346);
			CameraSelector.NativeMethodInfoPtr_ScanForCameraChange_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663347);
			CameraSelector.NativeMethodInfoPtr_FindCamera_Private_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663348);
			CameraSelector.NativeMethodInfoPtr_UpdateCameraCache_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663349);
			CameraSelector.NativeMethodInfoPtr_FindCameraByHighestDepth_Private_Static_Camera_Int32_Il2CppReferenceArray_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663350);
			CameraSelector.NativeMethodInfoPtr_FindCameraByTag_Private_Static_Camera_Int32_Il2CppReferenceArray_1_Camera_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663351);
			CameraSelector.NativeMethodInfoPtr_FindCameraByName_Private_Static_Camera_Int32_Il2CppReferenceArray_1_Camera_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663352);
			CameraSelector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSelector>.NativeClassPtr, 100663353);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002638 File Offset: 0x00000838
		public CameraSelector(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000041FC File Offset: 0x000023FC
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00004224 File Offset: 0x00002424
		public unsafe CameraSelector.SelectByMode _selectBy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSelector.NativeFieldInfoPtr__selectBy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSelector.NativeFieldInfoPtr__selectBy)) = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00004248 File Offset: 0x00002448
		// (set) Token: 0x06000071 RID: 113 RVA: 0x00004270 File Offset: 0x00002470
		public unsafe CameraSelector.ScanFrequencyMode _scanFrequency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSelector.NativeFieldInfoPtr__scanFrequency);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSelector.NativeFieldInfoPtr__scanFrequency)) = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00004294 File Offset: 0x00002494
		// (set) Token: 0x06000073 RID: 115 RVA: 0x000042BC File Offset: 0x000024BC
		public unsafe bool _scanHiddenCameras
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSelector.NativeFieldInfoPtr__scanHiddenCameras);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSelector.NativeFieldInfoPtr__scanHiddenCameras)) = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000074 RID: 116 RVA: 0x000042E0 File Offset: 0x000024E0
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00004309 File Offset: 0x00002509
		public unsafe string _tag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSelector.NativeFieldInfoPtr__tag);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSelector.NativeFieldInfoPtr__tag), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00004330 File Offset: 0x00002530
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00004359 File Offset: 0x00002559
		public unsafe string _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSelector.NativeFieldInfoPtr__name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSelector.NativeFieldInfoPtr__name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00004380 File Offset: 0x00002580
		// (set) Token: 0x06000079 RID: 121 RVA: 0x000043B4 File Offset: 0x000025B4
		public unsafe Camera _camera
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSelector.NativeFieldInfoPtr__camera);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSelector.NativeFieldInfoPtr__camera), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600007A RID: 122 RVA: 0x000043DC File Offset: 0x000025DC
		// (set) Token: 0x0600007B RID: 123 RVA: 0x00004410 File Offset: 0x00002610
		public unsafe Il2CppReferenceArray<Camera> _cameraCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSelector.NativeFieldInfoPtr__cameraCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Camera>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSelector.NativeFieldInfoPtr__cameraCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00004438 File Offset: 0x00002638
		// (set) Token: 0x0600007D RID: 125 RVA: 0x00004460 File Offset: 0x00002660
		public unsafe int _cameraCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSelector.NativeFieldInfoPtr__cameraCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSelector.NativeFieldInfoPtr__cameraCount)) = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00004484 File Offset: 0x00002684
		// (set) Token: 0x0600007F RID: 127 RVA: 0x000044AC File Offset: 0x000026AC
		public unsafe int _cameraCacheFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSelector.NativeFieldInfoPtr__cameraCacheFrame);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSelector.NativeFieldInfoPtr__cameraCacheFrame)) = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000080 RID: 128 RVA: 0x000044D0 File Offset: 0x000026D0
		// (set) Token: 0x06000081 RID: 129 RVA: 0x000044F8 File Offset: 0x000026F8
		public unsafe bool _selectionDirty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSelector.NativeFieldInfoPtr__selectionDirty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSelector.NativeFieldInfoPtr__selectionDirty)) = value;
			}
		}

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeFieldInfoPtr__selectBy;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeFieldInfoPtr__scanFrequency;

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeFieldInfoPtr__scanHiddenCameras;

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeFieldInfoPtr__tag;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeFieldInfoPtr__camera;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeFieldInfoPtr__cameraCache;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeFieldInfoPtr__cameraCount;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeFieldInfoPtr__cameraCacheFrame;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeFieldInfoPtr__selectionDirty;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeMethodInfoPtr_get_Camera_Public_get_Camera_0;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeMethodInfoPtr_set_Camera_Public_set_Void_Camera_0;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeMethodInfoPtr_get_SelectBy_Public_get_SelectByMode_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr_set_SelectBy_Public_set_Void_SelectByMode_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_get_ScanFrequency_Public_get_ScanFrequencyMode_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_set_ScanFrequency_Public_set_Void_ScanFrequencyMode_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_get_ScanHiddenCameras_Public_get_Boolean_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_set_ScanHiddenCameras_Public_set_Void_Boolean_0;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeMethodInfoPtr_get_SelectTag_Public_get_String_0;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeMethodInfoPtr_set_SelectTag_Public_set_Void_String_0;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeMethodInfoPtr_get_SelectName_Public_get_String_0;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeMethodInfoPtr_set_SelectName_Public_set_Void_String_0;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr_OnValidate_Private_Void_0;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeMethodInfoPtr_ResetSceneLoading_Private_Void_0;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeMethodInfoPtr_OnSceneLoaded_Private_Void_Scene_LoadSceneMode_0;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeMethodInfoPtr_ScanForCameraChange_Public_Boolean_0;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeMethodInfoPtr_FindCamera_Private_Camera_0;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCameraCache_Public_Void_Boolean_0;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeMethodInfoPtr_FindCameraByHighestDepth_Private_Static_Camera_Int32_Il2CppReferenceArray_1_Camera_0;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeMethodInfoPtr_FindCameraByTag_Private_Static_Camera_Int32_Il2CppReferenceArray_1_Camera_String_0;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeMethodInfoPtr_FindCameraByName_Private_Static_Camera_Int32_Il2CppReferenceArray_1_Camera_String_0;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000006 RID: 6
		public enum SelectByMode
		{
			// Token: 0x0400005B RID: 91
			HighestDepthCamera,
			// Token: 0x0400005C RID: 92
			MainCameraTag,
			// Token: 0x0400005D RID: 93
			EditorSceneView,
			// Token: 0x0400005E RID: 94
			Tag,
			// Token: 0x0400005F RID: 95
			Name,
			// Token: 0x04000060 RID: 96
			Manual
		}

		// Token: 0x02000007 RID: 7
		public enum ScanFrequencyMode
		{
			// Token: 0x04000062 RID: 98
			Manual,
			// Token: 0x04000063 RID: 99
			SceneLoad,
			// Token: 0x04000064 RID: 100
			Frame
		}
	}
}
